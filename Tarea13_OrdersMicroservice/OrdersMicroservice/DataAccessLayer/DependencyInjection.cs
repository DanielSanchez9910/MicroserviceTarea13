using DataAccessLayer.Repositories;
using DataAccessLayer.RepositoryContracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace DataAccessLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        // appsettings.json trae $MONGO_HOST y $MONGO_PORT; aquí se reemplazan
        // con las variables de entorno (o con localhost:27017 si no existen).
        string template = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'MongoDB'.");

        string connectionString = template
            .Replace("$MONGO_HOST", Environment.GetEnvironmentVariable("MONGO_HOST") ?? "localhost")
            .Replace("$MONGO_PORT", Environment.GetEnvironmentVariable("MONGO_PORT") ?? "27017");

        string databaseName = configuration["MongoDatabase"] ?? "OrdersDatabase";

        services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
        services.AddScoped(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));
        services.AddScoped<IOrdersRepository, OrdersRepository>();

        return services;
    }
}
