using System;
namespace LSP.Good;

public abstract record NotificationTarget;
public sealed record NotificationResult(bool Sent, string Reason);

public sealed record EmailTarget(string Address) : NotificationTarget;
public sealed record PhoneTarget(string E164Number) : NotificationTarget;

public interface INotificationChannel
{
    bool CanHandle(NotificationTarget target);
    NotificationResult Send(NotificationTarget target, string message);
}

public class EmailChannel : INotificationChannel
{
    public bool CanHandle(NotificationTarget target) => target is EmailTarget;

    public NotificationResult Send(NotificationTarget target, string message)
    {
        if (target is not EmailTarget email)
            return new(false, "Destino não é um email");
        
        Console.WriteLine($"[Email] para {email.Address}: {message}");
        return new(true, "Enviado");
    }
}


public sealed class SmsChannel : INotificationChannel
{
    public bool CanHandle(NotificationTarget target) => target is PhoneTarget;

    public NotificationResult Send(NotificationTarget target, string message)
    {
        if (target is not PhoneTarget phone)
            return new(false, "Destino não é um telefone.");

        Console.WriteLine($"[SMS] Para {phone.E164Number}: {message}");
        return new(true, "Enviado");
    }
}