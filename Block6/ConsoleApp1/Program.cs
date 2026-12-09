SynchronizationContext.SetSynchronizationContext(new MySynchronizationContext());

/* 
 * Если после задания контекста синхронизации будет код инициализации приложения,
 * он будет выполнен синхронно и за пределами контекста синхронизации. 
 * Поэтому оборачиваем точку входа как сообщение.
*/
//var message = new Message(ApplicationMain, null);

// Передаем управление в контекст синхронизации
//MessageListener.AddMessage(message);
//new MessageListener().Listen();

await ApplicationMain();

Console.ReadKey();

async Task ApplicationMain()
{
    Console.WriteLine($"Метод Main начал свою работу в потоке {Thread.CurrentThread.ManagedThreadId}");

    Console.WriteLine($"Код до оператора await выполнен в потоке {Thread.CurrentThread.ManagedThreadId}, " +
        $"имя: \"{Thread.CurrentThread.Name}\", " +
        $"является потоком из пула: {Thread.CurrentThread.IsThreadPoolThread}");

    // Засчет ConfigureAwait(false) продолжаем выполнение в рабочем потоке пула потоков
    var factorial = await Task.Run(() => GetFactorial(10));
    Console.WriteLine($"Вычесленный факториал: {factorial}");

    Console.WriteLine($"Код после оператора await выполнен в потоке {Thread.CurrentThread.ManagedThreadId}, " +
        $"имя: \"{Thread.CurrentThread.Name}\", " +
        $"является потоком из пула: {Thread.CurrentThread.IsThreadPoolThread}");

    Console.WriteLine($"Метод Main закончил свою работу в потоке {Thread.CurrentThread.ManagedThreadId}");
}

long GetFactorial(int number)
{
    long result = 1;
    
    for (int i = 2; i <= number; i++){
        result *= i;
    }

    return result;
}