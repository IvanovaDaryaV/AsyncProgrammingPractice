using System.Text;

var path = "C:\\Projects\\other projects\\AsyncProgrammingCource\\Block7\\ConsoleApp1\\text.txt";

Console.WriteLine("Введите текст для асинхронной записи в файл:");
var text = Console.ReadLine();

await WriteToFileAsync(text);

Console.WriteLine("Текст записан в файл");

async Task WriteToFileAsync(string text)
{
    await File.WriteAllTextAsync(path, text, Encoding.UTF8);
}