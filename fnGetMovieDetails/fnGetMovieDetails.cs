using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace fnGetMovieDetails;

public class fnGetMovieDetails
{
    private readonly ILogger<fnGetMovieDetails> _logger;
    private readonly CosmosClient _cosmosClient;

    public fnGetMovieDetails(ILogger<fnGetMovieDetails> logger, CosmosClient cosmosClient)
    {
        _logger = logger;
        _cosmosClient = cosmosClient;
    }

    [Function("fnGetMovieDetails")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
    {
        _logger.LogInformation("Lista filmes por ID.");

        // 1. Pega o ID da QueryString
        var queryDictionary = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
        var id = queryDictionary["id"];

        if (string.IsNullOrEmpty(id))
        {
            var errorResponse = req.CreateResponse(HttpStatusCode.BadRequest);
            await errorResponse.WriteStringAsync("Por favor, informe o id do filme.");
            return errorResponse;
        }

        var container = _cosmosClient.GetContainer("MyFlixDB", "filmes");
        
        // 2. Query no Cosmos DB
        var query = "SELECT * FROM c WHERE c.id = @id";
        var queryDefinition = new QueryDefinition(query).WithParameter("@id", id);
        var iterator = container.GetItemQueryIterator<MovieResult>(queryDefinition);
        
        var results = new List<MovieResult>();
        while (iterator.HasMoreResults)
        {
            foreach (var item in await iterator.ReadNextAsync())
            {
                results.Add(item);
            }
        }

        // 3. Monta a Resposta
        var movie = results.FirstOrDefault();
        if (movie == null)
        {
            return req.CreateResponse(HttpStatusCode.NotFound);
        }

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(movie);
        
        return response;
    }
}

// Classe de modelo para o resultado
public class MovieResult
{
    public string id { get; set; }
    public string title { get; set; }
    public int year { get; set; }
    public string genre { get; set; }
    public string image { get; set; }
    public string video { get; set; }
}