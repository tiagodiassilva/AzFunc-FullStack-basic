using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace fnGetMoviesUI;

public class fnGetMoviesUI
{
    private readonly ILogger<fnGetMoviesUI> _logger;
    private readonly HttpClient _httpClient;

    public fnGetMoviesUI(ILogger<fnGetMoviesUI> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    [Function("fnGetMoviesUI")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
    {
        _logger.LogInformation("Renderizando a interface com Player de Vídeo.");

        // Consome sua API de dados
        var apiUrl = "http://localhost:7071/api/fnGetAllMovies";
        var movies = await _httpClient.GetFromJsonAsync<List<MovieResult>>(apiUrl);

        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "text/html; charset=utf-8");

        var html = BuildPlayerUI(movies ?? new List<MovieResult>());
        await response.WriteStringAsync(html);
        
        return response;
    }

    private string BuildPlayerUI(List<MovieResult> movies)
    {
        var sb = new StringBuilder();
        sb.Append("<!DOCTYPE html><html lang='pt-br'><head><meta charset='UTF-8'>");
        sb.Append("<title>MyFlix - Player</title>");
        sb.Append("<style>");
        // Estilos inspirados no fnGetMoviesUI.cs.bak (Netflix Style)
        sb.Append("body { background: #141414; color: white; font-family: 'Helvetica Neue', Helvetica, Arial, sans-serif; margin: 0; padding: 40px; }");
        sb.Append("h1 { color: #E50914; text-align: center; font-size: 2.5rem; margin-bottom: 40px; }");
        sb.Append(".grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); gap: 30px; }");
        sb.Append(".movie-card { position: relative; transition: transform 0.3s; border-radius: 4px; overflow: hidden; cursor: pointer; }");
        sb.Append(".movie-card:hover { transform: scale(1.1); z-index: 10; }");
        sb.Append(".movie-card img { width: 100%; aspect-ratio: 2/3; object-fit: cover; box-shadow: 0 10px 20px rgba(0,0,0,0.5); }");
        sb.Append(".movie-info { padding: 10px 0; }");
        sb.Append(".movie-title { font-weight: bold; font-size: 1rem; margin: 5px 0; }");
        sb.Append(".movie-meta { color: #808080; font-size: 0.8rem; }");
        
        // Estilos do Modal (Player) - Mantidos para funcionalidade
        sb.Append(".modal { display: none; position: fixed; z-index: 100; left: 0; top: 0; width: 100%; height: 100%; background: rgba(0,0,0,0.9); }");
        sb.Append(".modal-content { position: relative; margin: auto; top: 10%; width: 80%; max-width: 900px; }");
        sb.Append(".close { position: absolute; right: -40px; top: -40px; color: #fff; font-size: 40px; cursor: pointer; }");
        sb.Append("video { width: 100%; border: 2px solid #333; box-shadow: 0 0 50px #000; }");
        sb.Append("</style></head><body>");

        sb.Append("<h1>MyFlix Catalog</h1>");
        sb.Append("<div class='grid'>");

        foreach (var m in movies)
        {
            // O clique agora chama a função JavaScript 'openPlayer'
            sb.Append($"<div class='movie-card' onclick=\"openPlayer('{m.video}', '{m.title}')\">");
            sb.Append($"<img src='{m.image}' alt='{m.title}'>");
            sb.Append("<div class='movie-info'>");
            sb.Append($"<div class='movie-title'>{m.title}</div>");
            sb.Append($"<div class='movie-meta'>{m.year} | {m.genre}</div>");
            sb.Append("</div></div>");
        }
        sb.Append("</div>");

        // Estrutura do Modal
        sb.Append("<div id='videoModal' class='modal'>");
        sb.Append("<div class='modal-content'>");
        sb.Append("<span class='close' onclick='closePlayer()'>&times;</span>");
        sb.Append("<h2 id='videoTitle'></h2>");
        sb.Append("<video id='mainPlayer' controls autocomplete='off'><source src='' type='video/mp4'>Seu navegador não suporta vídeos.</video>");
        sb.Append("</div></div>");

        // JavaScript para controlar o Player
        sb.Append("<script>");
        sb.Append("function openPlayer(url, title) {");
        sb.Append("  const modal = document.getElementById('videoModal');");
        sb.Append("  const video = document.getElementById('mainPlayer');");
        sb.Append("  document.getElementById('videoTitle').innerText = title;");
        sb.Append("  video.src = url;");
        sb.Append("  modal.style.display = 'block';");
        sb.Append("  video.play();");
        sb.Append("}");
        sb.Append("function closePlayer() {");
        sb.Append("  const modal = document.getElementById('videoModal');");
        sb.Append("  const video = document.getElementById('mainPlayer');");
        sb.Append("  video.pause();");
        sb.Append("  modal.style.display = 'none';");
        sb.Append("}");
        // Fechar ao clicar fora do vídeo
        sb.Append("window.onclick = function(event) { if (event.target.className == 'modal') closePlayer(); }");
        sb.Append("</script>");

        sb.Append("</body></html>");
        return sb.ToString();
    }
}

public class MovieResult {
    public string id { get; set; }
    public string title { get; set; }
    public int year { get; set; }
    public string genre { get; set; }
    public string image { get; set; }
    public string video { get; set; }
}
