using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PokerNoSql.Web.Models;

namespace PokerNoSql.Web.Data;

public sealed class MongoContext
{
    private readonly IMongoDatabase _database;

    public MongoContext(IOptions<MongoDbSettings> options)
    {
        var settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.ConnectionString) ||
            settings.ConnectionString.Contains("CONNECTION_STRING", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Configure MongoDb:ConnectionString no appsettings.json ou por User Secrets.");
        }

        if (string.IsNullOrWhiteSpace(settings.DatabaseName))
        {
            throw new InvalidOperationException("Configure MongoDb:DatabaseName.");
        }

        var clientSettings = MongoClientSettings.FromConnectionString(settings.ConnectionString);
        clientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(15);

        var client = new MongoClient(clientSettings);
        _database = client.GetDatabase(settings.DatabaseName);
    }

    public IMongoCollection<Jogador> Jogadores => _database.GetCollection<Jogador>("jogadores");
    public IMongoCollection<Mesa> Mesas => _database.GetCollection<Mesa>("mesas");
    public IMongoCollection<Mao> Maos => _database.GetCollection<Mao>("maos");
    public IMongoCollection<Transacao> Transacoes => _database.GetCollection<Transacao>("transacoes");
}
