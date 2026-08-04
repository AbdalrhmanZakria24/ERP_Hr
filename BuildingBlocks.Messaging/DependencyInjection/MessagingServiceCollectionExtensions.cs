using BuildingBlocks.Messaging.Abstractions;
using BuildingBlocks.Messaging.RabbitMQ;
using BuildingBlocks.Messaging.RabbitMQ.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.DependencyInjection
{
    public static class MessagingServiceCollectionExtensions
    {
        public static IServiceCollection AddMessaging(
       this IServiceCollection services,
       IConfiguration configuration)
        {
            services.Configure<RabbitMqSettings>(
                configuration.GetSection(RabbitMqSettings.SectionName));

            services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();

            services.AddSingleton<IEventBus, RabbitMqEventBus>();

            return services;
        }
    }
}
