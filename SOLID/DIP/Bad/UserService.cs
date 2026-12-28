using System;

namespace DIP.Bad;

public class UserService(EmailService service)
{
    public EmailService _service = service;
}