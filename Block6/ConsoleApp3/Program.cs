SynchronizationContext.SetSynchronizationContext(new MySynchronizationContext());

var message = new Message(ApplicationMain, null);
MessageListener.AddMessage(message);

new MessageListener().Listen();

Console.ReadKey();

async void ApplicationMain(object _)
{
    Console.WriteLine($"Метод Main начал свою работу в потоке {Thread.CurrentThread.ManagedThreadId}");

    Console.WriteLine($"Код до оператора await выполнен в потоке {Thread.CurrentThread.ManagedThreadId}, " +
        $"имя: \"{Thread.CurrentThread.Name}\", " +
        $"является потоком из пула: {Thread.CurrentThread.IsThreadPoolThread}");

    var factorial = await Task.Run(() => GetFactorial(10));
    Console.WriteLine($"Вычесленный факториал: {factorial}");

    Console.WriteLine($"Код после оператора await выполнен в потоке {Thread.CurrentThread.ManagedThreadId}, " +
        $"имя: \"{Thread.CurrentThread.Name}\", " +
        $"является потоком из пула: {Thread.CurrentThread.IsThreadPoolThread}");

    Console.WriteLine($"Метод Main закончил свою работу в потоке {Thread.CurrentThread.ManagedThreadId}");
}

long GetFactorial(int number)
{
    throw new Exception("Test exception");
}
