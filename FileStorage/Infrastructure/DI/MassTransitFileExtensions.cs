using FileStorage.Application.Contracts.EventHandlers;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileStorage.Infrastructure.DI
{
    public static class MassTransitFileExtensions
    {
        public static class FileMassTransitConfig
        {
            public static void RegisterConsumers(IBusRegistrationConfigurator x)
            {
                x.AddConsumer<DeleteFilesIntegrationEventConsumer>();
                //x.AddConsumer<RestoreFilesIntegrationEventConsumer>(); // لو عندك استرجاع من السلة
            }

            public static void ConfigureEndpoints(IRabbitMqBusFactoryConfigurator cfg, IBusRegistrationContext context)
            {
                cfg.ReceiveEndpoint("delete-files", e =>
                {
                    e.ConfigureConsumer<DeleteFilesIntegrationEventConsumer>(context);
                });

                //cfg.ReceiveEndpoint("restore-files", e =>
                //{
                //    e.ConfigureConsumer<RestoreFilesIntegrationEventConsumer>(context);
                //});
            }
        }

    }

}
