using TL.Application.Common.Interfaces;
using TL.Domain.Interfaces;
using TL.Infrastructure.ExternalServices;
using TL.Infrastructure.Persistence.Context;
using TL.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Refit;

namespace TL.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddMongoDB(configuration)
            .AddRepositories()
            .AddExternalServices();

        return services;
    }

    private static IServiceCollection AddMongoDB(this IServiceCollection services, IConfiguration configuration)
    {
        var conventionPack = new ConventionPack
        {
            new CamelCaseElementNameConvention(),
            new IgnoreExtraElementsConvention(true),
            new EnumRepresentationConvention(BsonType.String)
        };
        ConventionRegistry.Register("CleanArchConventions", conventionPack, _ => true);

        BsonSerializer.RegisterSerializer(new GuidSerializer(BsonType.String));

        var settings = configuration
            .GetSection(MongoDbSettings.SectionName)
            .Get<MongoDbSettings>()
            ?? throw new InvalidOperationException("MongoDB settings não configuradas.");

        services.AddSingleton(settings);

        // IMongoClient como Singleton: thread-safe, gerencia pool de conexões internamente
        services.AddSingleton<IMongoClient>(_ => new MongoClient(settings.ConnectionString));
        services.AddSingleton<MongoDbContext>();

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IEmpresaRepository, EmpresaRepository>();

        // IUnitOfWork: Scoped para garantir ciclo de vida por requisição
        services.AddScoped<IUnitOfWork, MongoUnitOfWork>();

        return services;
    }

    private static IServiceCollection AddExternalServices(this IServiceCollection services)
    {
        // ViaCEP com resiliência: retry exponencial + circuit breaker via Microsoft.Extensions.Http.Resilience
        services
            .AddRefitClient<IViaCepClient>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri("https://viacep.com.br");
                c.Timeout = TimeSpan.FromSeconds(10);
            })
            .AddStandardResilienceHandler();

        services
            .AddRefitClient<IExchangeRateClient>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri("https://v6.exchangerate-api.com");
                c.Timeout = TimeSpan.FromSeconds(10);
            })
            .AddStandardResilienceHandler();

        // IAddressService: interface em Application, implementação em Infrastructure
        services.AddScoped<IAddressService, AddressService>();

        return services;
    }
}
