using DecoratorDI.Interfaces;

namespace DecoratorDI.Senders;

public class SMSSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"[SMS] : {message}");
    }
}