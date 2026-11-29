using System.IO;
using System.Text.Json;
using KeeperDomain;
using KeeperInfrastructure;
using KeeperModels;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Tests.Keeper;

public static class DbTestHelper
{
    private static SqliteConnection? _templateConnection;
    private static readonly object _lock = new();

    public static Dictionary<int, AccountItemModel> AcMoDict { get; private set; } = new();

 

    public static IDbContextFactory<KeeperDbContext> CreateIsolatedFactory()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        _templateConnection!.BackupDatabase(connection);

        var options = new DbContextOptionsBuilder<KeeperDbContext>()
            .UseSqlite(connection)
            .Options;

        return new TestDbContextFactory(options);
    }

    private class TestDbContextFactory : IDbContextFactory<KeeperDbContext>
    {
        private readonly DbContextOptions<KeeperDbContext> _options;

        public TestDbContextFactory(DbContextOptions<KeeperDbContext> options)
        {
            _options = options;
        }

        public KeeperDbContext CreateDbContext()
        {
            return new KeeperDbContext(_options);
        }
    }
}
