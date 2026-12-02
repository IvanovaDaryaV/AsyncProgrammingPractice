/// <summary>
/// DTO, объединяет данные и callback, который будет вызван.
/// </summary>
internal class Message
{
    /// <summary>
    /// Хранит делегат, который мы передаем на выполнение.
    /// </summary>
    public SendOrPostCallback Callback { get; }
    public object State { get; }
    public Message(SendOrPostCallback callback, object state)
    {
        Callback = callback;
        State = state;
    }
}
