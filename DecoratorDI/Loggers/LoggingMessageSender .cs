using DecoratorDI.Interfaces;

namespace DecoratorDI.Loggers;

public class LoggingMessageSender : IMessageSender
{
    private readonly IMessageSender _messageSender;

    public LoggingMessageSender(IMessageSender messageSender)
    {
        _messageSender = messageSender;
    }

    public void Send(string message)
    {
        Console.WriteLine("[LOG] sent a message");
        _messageSender.Send(message);
    }
}