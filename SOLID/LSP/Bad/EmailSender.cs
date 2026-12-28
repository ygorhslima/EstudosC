using System;

namespace LSP.Bad;

public interface INotificationSender
{
    bool Send(string recipient, string message);
}

public sealed class EmailSender : INotificationSender
{
    public bool Send(string recipient, string message)
    {
        Console.WriteLine($"[EMAIL] para {recipient}: {message}");
        return true;
    }
}

public sealed class SmsSender : INotificationSender
{
    public bool Send(string recipient, string message)
    {
        if(!recipient.StartsWith("+"))
            throw new ArgumentException("SMS exige telefone no formato internacional");
        
        Console.WriteLine($"[SMS] Para {recipient}: {message}");
        return true;
    }
}