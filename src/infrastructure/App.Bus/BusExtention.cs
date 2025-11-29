using App.Application.Contracts.ServiceBus;
using App.Bus.Consumers;
using App.Domain.Const;
using App.Domain.Options;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace App.Bus
{
    public static class BusExtention
    {
        public static IServiceCollection AddBusServices(this IServiceCollection services, IConfiguration configuration)
        {
            var serviceBusOptions = configuration.GetSection(nameof(ServiceBusOptions)).Get<ServiceBusOptions>();

            services.AddScoped<IServiceBus, ServiceBus>();
            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(new Uri(serviceBusOptions.ServiceBusConnectionString), rabbit =>
                    {
                        rabbit.Username(serviceBusOptions.UserName);
                        rabbit.Password(serviceBusOptions.Password);
                    });

                    cfg.ReceiveEndpoint(ServiceBusConst.ProductAddedQueue, rabbit =>
                    {
                        rabbit.ConfigureConsumer<ProductAddedConsumer>(context);
                       
                        rabbit.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(4)));
                    });
                });
            });
            return services;
        }
    }
}
