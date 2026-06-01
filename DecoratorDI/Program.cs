using DecoratorDI.Interfaces;
using DecoratorDI.Loggers;
using DecoratorDI.Senders;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine("Notification Center");


var services = new ServiceCollection();

services.AddTransient<EmailSender>();

services.AddTransient<IMessageSender>(sp => 
    new LoggingMessageSender(sp.GetRequiredService<EmailSender>()));


using var serviceProvider = services.BuildServiceProvider();

var sender = serviceProvider.GetRequiredService<IMessageSender>();

sender.Send("Ahmed wanna talk to you");