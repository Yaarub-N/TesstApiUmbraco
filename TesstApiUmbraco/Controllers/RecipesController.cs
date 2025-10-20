using Domain.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace TesstApiUmbraco.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _cfg;

        public RecipesController(IHttpClientFactory httpFactory, IConfiguration cfg)
        {
            _httpFactory = httpFactory;
            _cfg = cfg;
        }

        // GET /api/recipes/simple
        [HttpGet("simple")]
        public async Task<IActionResult> GetSimple()
        {
            var url = _cfg["Umbraco:ListUrl"];
            if (string.IsNullOrWhiteSpace(url)) return BadRequest("Missing Umbraco:ListUrl");

            // Bas-URL för att göra relativa media-URL:er absoluta
            var baseUri = new Uri(url);
            var siteBase = $"{baseUri.Scheme}://{baseUri.Host}{(baseUri.IsDefaultPort ? "" : $":{baseUri.Port}")}";

            var http = _httpFactory.CreateClient();
            var resp = await http.GetAsync(url);
            var json = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode) return StatusCode((int)resp.StatusCode, json);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var list = new List<SimpleRecipeDto>();

            if (root.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Array)
            {
                // gå igenom ALLA sidor, inte bara första
                foreach (var page in items.EnumerateArray())
                {
                    if (!page.TryGetProperty("properties", out var props)) continue;
                    if (!props.TryGetProperty("blocks", out var blocks)) continue;
                    if (!blocks.TryGetProperty("items", out var blockItems) || blockItems.ValueKind != JsonValueKind.Array) continue;

                    foreach (var bi in blockItems.EnumerateArray())
                    {
                        if (!bi.TryGetProperty("content", out var content)) continue;
                        if (!content.TryGetProperty("properties", out var cprops)) continue;

                        var title = cprops.TryGetProperty("title", out var t) ? (t.GetString() ?? "") : "";

                        // Bild: array eller objekt eller sträng
                        string? imageUrl = null;
                        if (cprops.TryGetProperty("image", out var img))
                        {
                            if (img.ValueKind == JsonValueKind.Array)
                            {
                                var firstImg = img.EnumerateArray().FirstOrDefault();
                                if (firstImg.ValueKind == JsonValueKind.Object &&
                                    firstImg.TryGetProperty("url", out var u) && u.ValueKind == JsonValueKind.String)
                                    imageUrl = u.GetString();
                                else if (firstImg.ValueKind == JsonValueKind.String)
                                    imageUrl = firstImg.GetString();
                            }
                            else if (img.ValueKind == JsonValueKind.Object &&
                                     img.TryGetProperty("url", out var uo) && uo.ValueKind == JsonValueKind.String)
                            {
                                imageUrl = uo.GetString();
                            }
                            else if (img.ValueKind == JsonValueKind.String)
                            {
                                imageUrl = img.GetString();
                            }
                        }

                        // Gör relativ URL absolut (som i din React-kod)
                        if (!string.IsNullOrWhiteSpace(imageUrl) && !imageUrl!.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                            imageUrl = siteBase + imageUrl;

                        // Text kan vara ren sträng eller ett objekt med markup
                        string? textHtml = null;
                        if (cprops.TryGetProperty("text", out var tx))
                        {
                            if (tx.ValueKind == JsonValueKind.String) textHtml = tx.GetString();
                            else if (tx.ValueKind == JsonValueKind.Object &&
                                     tx.TryGetProperty("markup", out var m) && m.ValueKind == JsonValueKind.String)
                                textHtml = m.GetString();
                        }

                        // ✅ LÄGG TILL I LISTAN
                        list.Add(new SimpleRecipeDto { Title = title, ImageUrl = imageUrl, Text = textHtml });
                    }
                }
            }

            return Ok(list);
        }

    }
}
