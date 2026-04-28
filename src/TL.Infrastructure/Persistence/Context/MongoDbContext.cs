using MongoDB.Driver;

namespace TL.Infrastructure.Persistence.Context;

/// <summary>
/// Contexto MongoDB. Recebe IMongoClient via injeção (registrado como Singleton em DI),
/// garantindo reuso correto do pool de conexões.
/// </summary>
public class MongoDbContext(IMongoClient mongoClient, MongoDbSettings settings)
{
    private readonly IMongoDatabase _database = mongoClient.GetDatabase(settings.DatabaseName);

    public IMongoCollection<T> GetCollection<T>(string collectionName) =>
        _database.GetCollection<T>(collectionName);
}
