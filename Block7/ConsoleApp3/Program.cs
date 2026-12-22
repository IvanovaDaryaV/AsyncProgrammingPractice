using System.Text.RegularExpressions;

var path = "https://www.burservis.ru";

var html = await GetHTMLAsync(path);
var count = await CountWordsAsync(html);

Console.WriteLine($"Количество упоминаний \"БурСервис\" на главной странице: {count}");

async Task<string> GetHTMLAsync(string path)
{
    try
    {
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");

        return await httpClient.GetStringAsync(path);
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Возникло исключение при попытке получить текст с главной страницы {path}: {ex.Message}");
        return string.Empty;
    }
}

async Task<int> CountWordsAsync(string html)
{
    return await Task.Run(() => Regex.Count(html, "БурСервис", RegexOptions.IgnoreCase));
}