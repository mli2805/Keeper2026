using System.IO;
using System.Text.Json;
using KeeperModels;

namespace KeeperInfrastructure;

public static class KeeperDataModelFromJsonLoader
{
    public static async Task<KeeperDataModel> LoadAllFromJsonFiles(string backupFolder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(backupFolder);
        var keeperDataModel = new KeeperDataModel();
        var serialization = new KeeperDataModelJsonSerialization(keeperDataModel);

        foreach (var property in KeeperDataModelJsonSerialization.CollectionProperties)
        {
            var filePath = Path.Combine(backupFolder, property.Name + ".json");
            await using var stream = File.OpenRead(filePath);
            var collection = await JsonSerializer.DeserializeAsync(stream, property.PropertyType, serialization.Options)
                ?? throw new JsonException($"Expected a JSON collection in '{filePath}', but found null.");
            property.SetValue(keeperDataModel, collection);
            serialization.CollectionLoaded(property.Name);
        }

        return keeperDataModel;
    }
}
