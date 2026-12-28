using System;

namespace DIP.Good;

public interface IEmailService
{
    void Send();
}

public class EmailServiceGood : IEmailService
{
    public void Send()
    {
        
    }
}

public class FakeEmailService : IEmailService
{
    public void Send()
    {
        
    }
}

public class UserService(IEmailService service)
{
    public readonly IEmailService _service = service;
}
