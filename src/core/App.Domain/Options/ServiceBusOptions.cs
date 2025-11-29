namespace App.Domain.Options;

public class ServiceBusOptions
{
    public string ServiceBusConnectionString { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}

