using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    public class HomeController(IHttpClientFactory httpClientFactory) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var client = httpClientFactory.CreateClient();
            var url = $"{Request.Scheme}://{Request.Host}/api/news";

            var news = await client.GetFromJsonAsync<News>(url, cancellationToken);

            return View("Index", news);
        }
    }
}
