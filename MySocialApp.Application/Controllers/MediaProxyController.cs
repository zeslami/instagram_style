using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MySocialApp.Controllers
{
    // می‌گذاریم از Default routing استفاده کند:
    public class MediaProxyController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private static readonly string[] AllowedHosts = new[]
        {
            "bing.com",
            "www.bing.com",
            "example.com"
            // دامنه‌های مجاز دیگر را اینجا اضافه کن
        };

        public MediaProxyController(IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
        }

        // GET /MediaProxy/Image?url={originalUrl}
        [HttpGet]
        public async Task<IActionResult> Image(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return BadRequest("آدرس نامعتبر است.");

            if (!AllowedHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase))
                return BadRequest("دامنه‌ی این URL مجاز نیست.");

            var client = _httpFactory.CreateClient();
            var resp = await client.GetAsync(uri);
            if (!resp.IsSuccessStatusCode)
                return StatusCode((int)resp.StatusCode);

            var contentType = resp.Content.Headers.ContentType?.MediaType
                              ?? "application/octet-stream";

            var bytes = await resp.Content.ReadAsByteArrayAsync();
            Response.Headers["Cache-Control"] = "public,max-age=3600";
            return File(bytes, contentType);
        }
    }
}

