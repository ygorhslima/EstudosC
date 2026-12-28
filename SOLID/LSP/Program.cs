/*
using LSP.Bad;

void NotifyCustomer(INotificationSender sender, string contact)
{
    // Quem chama espera conseguir notificar usando o contrato genérico
    sender.Send(contact, "Seu pedido foi aprovado.");
}

// Funciona
NotifyCustomer(new EmailSender(), "ana@empresa.com");

// Estoura exceção em runtime: a substituição quebrou o fluxo
NotifyCustomer(new SmsSender(), "ana@empresa.com");
*/

using LSP.Good;

INotificationChannel[] channels = [
    new EmailChannel(),
    new SmsChannel()
];


NotificationTarget[] targets = [
    new EmailTarget("ana@empresa.com"),
    new PhoneTarget("+55999999999")
];

foreach (var target in targets)
{
    var channel = channels.FirstOrDefault(c => c.CanHandle(target));

    if(channel is null)
    {
        Console.WriteLine($"Sem canal para {target}");
        continue;
    }

    var result = channel.Send(target, "Seu pedido foi aprovado");
    Console.WriteLine($"Resultado: {result.Sent} ({result.Reason})");
}