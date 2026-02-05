using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace FnPostDataStorage;

public class fnPostDataStorage
{
    private readonly ILogger<fnPostDataStorage> _logger;

    public fnPostDataStorage(ILogger<fnPostDataStorage> logger)
    {
        _logger = logger;
    }

    [Function("fnPostDataStorage")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("Processando a imagem no Storage");

        try
        {
            // Verifica header obrigatório
            if (!req.Headers.TryGetValue("file-type", out var fileTypeHeader))
            {
                return new BadRequestObjectResult("O Header 'file-type' é obrigatório");
            }
            var fileType = fileTypeHeader.ToString();

            // Lê o formulário corretamente
            var formCollection = await req.ReadFormAsync();
            var file = formCollection.Files.FirstOrDefault();

            if (file == null || file.Length == 0)
            {
                return new BadRequestObjectResult("Arquivo não encontrado");
            }

            // Conexão com o Storage
            string? connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            if (string.IsNullOrEmpty(connectionString))
            {
                return new BadRequestObjectResult("Connection string não configurada");
            }

            string containerName = fileType;
            BlobContainerClient containerClient = new BlobContainerClient(connectionString, containerName);

            await containerClient.CreateIfNotExistsAsync();
            await containerClient.SetAccessPolicyAsync(PublicAccessType.Blob);

            string blobName = file.FileName;
            BlobClient blob = containerClient.GetBlobClient(blobName);

            using (var stream = file.OpenReadStream())
            {
                await blob.UploadAsync(stream, overwrite: true);
            }

            _logger.LogInformation($"Arquivo {file.FileName} armazenado com sucesso.");
            return new OkObjectResult(new
            {
                Message = "Arquivo armazenado com sucesso",
                BlobUri = blob.Uri.ToString()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar upload");
            return new StatusCodeResult(StatusCodes.Status500InternalServerError);
        }
    }
}
