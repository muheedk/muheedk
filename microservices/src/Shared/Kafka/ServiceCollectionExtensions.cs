using Microsoft.Extensions.DependencyInjection;

namespace Shared.Kafka;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKafkaProducer(this IServiceCollection services)
    {
        services.AddSingleton<IKafkaProducer, KafkaProducer>();
        return services;
    }

    public static IServiceCollection AddKafkaConsumer(this IServiceCollection services)
    {
        services.AddSingleton<IKafkaConsumer, KafkaConsumer>();
        return services;
    }
}
