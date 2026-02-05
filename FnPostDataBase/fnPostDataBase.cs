using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http; // Importante para tipos HTTP no Isolated
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace FnPostDataBase;

// Classe para gerenciar múltiplos retornos (HTTP e Cosmos DB)
public class MultiResponse
{
    [CosmosDBOutput(
        databaseName: "%DatabaseName%",
        containerName: "filmes",
        Connection = "CosmoDBConnection",
        CreateIfNotExists = true,
        PartitionKey = "/id")]
    public MovieRequest? Movie { get; set; }

    // O atributo abaixo resolve o erro AZFW0015
    [HttpResult] 
    public IActionResult HttpResponse { get; set; } = null!;
}

public class fnPostDataBase
{
    private readonly ILogger<fnPostDataBase> _logger;

    public fnPostDataBase(ILogger<fnPostDataBase> logger)
    {
        _logger = logger;
    }

    [Function("fnPostDataBase")]
    public async Task<MultiResponse> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("Processando requisição para Cosmos DB.");

        var content = await new StreamReader(req.Body).ReadToEndAsync();
        
        try
        {
            var movie = JsonConvert.DeserializeObject<MovieRequest>(content);

            if (movie == null || string.IsNullOrEmpty(movie.Title))
            {
                return new MultiResponse
                {
                    Movie = null,
                    HttpResponse = new BadRequestObjectResult("Dados do filme inválidos.")
                };
            }

            // Garante que o ID esteja presente (Chave de Partição)
            if (string.IsNullOrEmpty(movie.Id))
            {
                movie.Id = Guid.NewGuid().ToString();
            }

            return new MultiResponse
            {
                Movie = movie,
                HttpResponse = new OkObjectResult(movie)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar o JSON.");
            return new MultiResponse
            {
                Movie = null,
                HttpResponse = new BadRequestObjectResult("Erro na formatação do JSON.")
            };
        }
    }
}

public class MovieRequest
{
    // O Cosmos DB exige obrigatoriamente o campo "id" minúsculo
    [JsonProperty("id")]
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonProperty("title")]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("year")]
    [JsonPropertyName("year")]
    public int Year { get; set; }

    [JsonProperty("genre")]
    [JsonPropertyName("genre")]
    public string Genre { get; set; } = string.Empty;

    [JsonProperty("image")]
    [JsonPropertyName("image")]
    public string? Image { get; set; }

    [JsonProperty("video")]
    [JsonPropertyName("video")]
    public string? Video { get; set; }
}