internal class MySynchronizationContext : SynchronizationContext
{
    /// <summary>
    /// Отвечает за уведомление о начале операции.
    /// </summary>
    /// <remarks>
    /// Контекст синхронизации вызывает этот метод автоматически
    /// только для методов async void.
    /// </remarks>
    public override void OperationStarted()
    {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Операция начата");
        Console.ResetColor();
    }

    /// <summary>
    /// Отвечает за уведомление о завершении операции.
    /// </summary>
    /// <remarks>
    /// Контекст синхронизации вызывает этот метод автоматически
    /// только для методов async void.
    /// </remarks>
    public override void OperationCompleted()
    {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Операция завершена");
        Console.ResetColor();
    }

    /// <summary>
    /// Отправляет асинхронное сообщение в контекст синхронизации.
    /// </summary>
    /// <remarks>
    /// Не ждет окончания работы делегата для собственного 
    /// завершения, в отличие от Send.
    /// Продолжение планируется через этот метод.
    /// </remarks>
    public override void Post(SendOrPostCallback d, object? state)
    {
        // Отправляем задачу через отдельный поток
        ThreadPool.QueueUserWorkItem(_ =>
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Post выполнился");
            Console.ResetColor();

            Message message = new Message(d, state);
            MessageListener.AddMessage(message);
        }, null);
    }

    /// <summary>
    /// Отправляет синхронное сообщение в контекст синхронизации.
    /// </summary>
    public override void Send(SendOrPostCallback d, object? state)
    {
        Console.BackgroundColor = ConsoleColor.Red;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"Send выполнился");
        Console.ResetColor();
    }
}
