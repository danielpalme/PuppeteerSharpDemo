using Microsoft.AspNetCore.Mvc;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace PuppeteerSharpDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PdfController : ControllerBase
    {
        private static readonly string[] ChromePaths = [
            "C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe",
            "/usr/bin/google-chrome",
            "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"];

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            string html = @"
                <html>
                    <head>
                        <style>
                            body { font-family: Arial, sans-serif; }
                            h1 { color: #333; }
                        </style>
                    </head>
                    <body>
                        <h1>Hello world</h1>
                        <p>This is a PDF generated using PuppeteerSharp.</p>
                    </body>
                </html>";

            using var browser = await Puppeteer.LaunchAsync(new()
            {
                Headless = true,
                ExecutablePath = GetChromePath(),
                Args = [
                    "--no-sandbox", // Required when running Chromium as a non-root user inside Docker
                    "--disable-setuid-sandbox", // Disables the setuid-specific sandbox mechanism
                    "--disable-dev-shm-usage", // Docker limits /dev/shm to 64 MB by default; this tells Chrome to use /tmp instead, preventing crashes
                    "--disable-gpu"
                ]
            });
            using var page = await browser.NewPageAsync();
            await page.SetContentAsync(html);
            byte[] pdf = await page.PdfDataAsync(new PdfOptions { Format = PaperFormat.A4, PrintBackground = true });
            return this.File(pdf, "application/pdf", "sample.pdf");
        }

        private static string GetChromePath()
        {
            foreach (var path in ChromePaths)
            {
                if (System.IO.File.Exists(path))
                {
                    return path;
                }
            }

            throw new FileNotFoundException("Google Chrome or Chromium executable not found.");
        }
    }
}
