using DecoratorDI.Interfaces;

namespace DecoratorDI.Senders;

public class EmailSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"[Email] : {message}");
    }
}