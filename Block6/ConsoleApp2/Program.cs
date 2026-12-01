SynchronizationContext.SetSynchronizationContext(new MySynchronizationContext());

await ApplicationMain();

Console.ReadKey();

async Task ApplicationMain()
{
    Console.WriteLine($"Метод Main начал свою работу в потоке {Thread.CurrentThread.ManagedThreadId}");

    Console.WriteLine($"Код до оператора await выполнен в потоке {Thread.CurrentThread.ManagedThreadId}, " +
        $"имя: \"{Thread.CurrentThread.Name}\", " +
        $"является потоком из пула: {Thread.CurrentThread.IsThreadPoolThread}");

    var factorial = await Task.Run(() => GetFactorial(10)).ConfigureAwait(false);
    Console.WriteLine($"Вычесленный факториал: {factorial}");

    Console.WriteLine($"Код после оператора await выполнен в потоке {Thread.CurrentThread.ManagedThreadId}, " +
        $"имя: \"{Thread.CurrentThread.Name}\", " +
        $"является потоком из пула: {Thread.CurrentThread.IsThreadPoolThread}");

    Console.WriteLine($"Метод Main закончил свою работу в потоке {Thread.CurrentThread.ManagedThreadId}");
}

long GetFactorial(int number)
{
    long result = 1;

    for (int i = 2; i <= number; i++)
    {
        result *= i;
    }

    return result;
}
