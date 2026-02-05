using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace fnGetAllMovies;

public class fnGetAllMovies
{
    private readonly ILogger<fnGetAllMovies> _logger;
    private readonly CosmosClient _cosmosClient;

    public fnGetAllMovies(ILogger<fnGetAllMovies> logger, CosmosClient cosmosClient)
    {
        _logger = logger;
        _cosmosClient = cosmosClient;
    }

    [Function("fnGetAllMovies")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
    {
        _logger.LogInformation("Lista todos os filmes.");

        var container = _cosmosClient.GetContainer("MyFlixDB", "filmes");
        
        // 2. Query no Cosmos DB
        var query = "SELECT * FROM c";
        var queryDefinition = new QueryDefinition(query);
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
        var movie = results;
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