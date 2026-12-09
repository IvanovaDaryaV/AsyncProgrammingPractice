using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        [HttpGet]
        public async Task<News> GetNewsAsync(CancellationToken cancellationToken)
        {
            await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);

            var news = new News
            {
                Name = "Google в очередной раз убивает фотошоп: вышла Nano Banana 3",
                Description = "Теперь модель еще больше похожа на полноценный редактор изображений. " +
            "Добавили и/или улучшили: Слои и экспорт в SVG. Точечные правки. Апскейл до 8K. НО все картинки получают водяной знак.",
                Date = new DateOnly(2026, 12, 8)
            };

            return news;
        }
    }
}
