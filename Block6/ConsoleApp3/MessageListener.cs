/// <summary>
/// Отвечает за выполнение единиц работы.
/// </summary>
internal class MessageListener
{
    /// <summary>
    /// Очередь задач, которые необходимо выполнить.
    /// </summary>
    private static readonly LinkedList<Message> messageList = new();

    /// <summary>
    /// Добавляет задачу в очередь на выполнение.
    /// </summary>
    /// <param name="message"></param>
    public static void AddMessage(Message message)
    {
        messageList.AddLast(message);
    }

    /// <summary>
    /// Выполнение задач из списка.
    /// </summary>
    /// <remarks>
    /// При реализации на проде использовать Publisher-consumer или др.
    /// Цикл while (true) создает большую нагрузку, даже если задач нет.
    /// </remarks>
    public void Listen()
    {
        while (true)
        {
            if (messageList.Count > 0)
            {
                var message = messageList.FirstOrDefault();

                if (message != null)
                {
                    messageList.Remove(message);
                    DispatchMessage(message);
                }
            }
        }
    }

    private void DispatchMessage(Message message)
    {
        var callback = message.Callback;
        object state = message.State;

        try
        {
            callback.Invoke(state);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{new string('-', 80)}");

            Console.WriteLine($"Ошибка - {ex.GetType()}");
            Console.WriteLine($"Сообщение:");
            Console.WriteLine($"{ex.Message}");

            Console.WriteLine($"{new string('-', 80)}");
        }
    }
}
