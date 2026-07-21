using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MySocialApp.Controllers
{
<<<<<<< HEAD
    [Route("proxy/media")]
    public class MediaProxyController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;

        // هاست‌های مجاز — هاست جدید به لیست اضافه شد
        private static readonly string[] AllowedHosts = new[]
        {
            "bing.com", "aparat.com", "cdn.pixabay.com",
            "cdn.jsdelivr.net", "picsum.photos",
            "images.pexels.com", "upload.wikimedia.org",
            "i.ibb.co" // هاست جدید برای تصاویر شما اضافه شد
=======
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
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
        };

        public MediaProxyController(IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
        }

<<<<<<< HEAD
        [HttpGet("image")]
        public async Task<IActionResult> Image(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return BadRequest("Missing URL");

            // 1. دیکد کردن پارامتر URL که از کوئری استرینگ می‌آید
            url = Uri.UnescapeDataString(url);

            // جلوگیری از Proxy-to-Proxy
            if (url.Contains("/proxy/media/image", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Proxy loop detected");

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return BadRequest("Invalid URL format after decoding: " + url);

            // 2. بررسی هاست مجاز (بدون www.)
            var host = uri.Host.Replace("www.", "", StringComparison.OrdinalIgnoreCase);
            if (!AllowedHosts.Any(h => host.Equals(h.Replace("www.", ""), StringComparison.OrdinalIgnoreCase)))
            {
                // پیام خطای واضح‌تر در صورت مجاز نبودن هاست
                return BadRequest($"Host not allowed: '{host}'. Please add it to AllowedHosts in MediaProxyController.");
            }

            try
            {
                // 3. تنظیمات پیشرفته HttpClient برای سازگاری بیشتر
                var handler = new HttpClientHandler
                {
                    AllowAutoRedirect = true, // اجازه ریدایرکت خودکار
                    AutomaticDecompression = System.Net.DecompressionMethods.GZip |
                                             System.Net.DecompressionMethods.Deflate |
                                             System.Net.DecompressionMethods.Brotli // پشتیبانی از فشرده‌سازی
                };

                using var client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(30); // افزایش زمان انتظار
                // برخی سرورها درخواست‌های بدون User-Agent مرورگر را رد می‌کنند
                client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent",
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

                // استفاده از ResponseHeadersRead برای جلوگیری از بارگذاری کل پاسخ در حافظه
                using var resp = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);

                // 4. مدیریت بهتر کدهای وضعیت خطا از سرور مقصد
                if (!resp.IsSuccessStatusCode)
                {
                    var errorContent = await resp.Content.ReadAsStringAsync();
                    // برگرداندن کد وضعیت و پیام خطای سرور اصلی
                    return StatusCode((int)resp.StatusCode, $"Upstream server returned an error: {errorContent}");
                }

                var contentType = resp.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
                var data = await resp.Content.ReadAsByteArrayAsync();

                Response.Headers["Cache-Control"] = "public, max-age=3600"; // کش کردن نتیجه برای یک ساعت
                return File(data, contentType);
            }
            catch (Exception ex)
            {
                // 5. لاگ کردن کامل خطا در کنسول سرور برای دیباگ آسان‌تر
                Console.WriteLine($"[MediaProxy Error] Failed to proxy URL '{url}'. Exception: {ex}");
                return StatusCode(500, $"Proxy error: {ex.Message}. Check the server logs for more details.");
            }
        }
    }
}
=======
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

>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
