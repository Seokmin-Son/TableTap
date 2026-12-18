using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TableTap.Models;
using TableTap.Services;

namespace TableTap.Controllers
{
    public class TranslationController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly IConfiguration _config;

        public TranslationController(IHttpClientFactory http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        // Called from customer-menu.js when the customer selects French.
        [HttpPost]
        public async Task<IActionResult> Translate([FromBody] TranslateRequest req)
        {
            if (req.Texts == null || req.Texts.Count == 0)
                return BadRequest(new { error = "No menu text to translate." });

            var key = _config["GoogleTranslate:ApiKey"];
            if (string.IsNullOrEmpty(key))
                return StatusCode(500, new { error = "Google Translate API key is not configured." });

            try
            {
                var texts = await new TranslationService().TranslateAsync(_http.CreateClient(), key, req.Texts);
                if (texts == null)
                    return StatusCode(500, new { error = "Translation request failed." });

                return Ok(new { texts });
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException)
            {
                return StatusCode(500, new { error = "Error translating the menu." });
            }
        }
    }
}
