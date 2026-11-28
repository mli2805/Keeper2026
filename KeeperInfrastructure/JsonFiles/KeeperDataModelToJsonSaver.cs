using System.IO;
using System.Text.Json;
using KeeperModels;

namespace KeeperInfrastructure;

public static class KeeperDataModelToJsonSaver
{
    public static async Task<Exception?> SaveToJsonFiles(this KeeperDataModel keeperDataModel, string backupFolder)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(keeperDataModel);
            ArgumentException.ThrowIfNullOrWhiteSpace(backupFolder);
            var serialization = new KeeperDataModelJsonSerialization(keeperDataModel);
            serialization.ValidateForSave();
            Directory.CreateDirectory(backupFolder);

            foreach (var property in KeeperDataModelJsonSerialization.CollectionProperties)
            {
                var filePath = Path.Combine(backupFolder, property.Name + ".json");
                var temporaryPath = filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    await using (var stream = File.Create(temporaryPath))
                    {
                        await JsonSerializer.SerializeAsync(stream, property.GetValue(keeperDataModel),
                            property.PropertyType, serialization.Options);
                    }
                    File.Move(temporaryPath, filePath, true);
                }
                finally
                {
                    if (File.Exists(temporaryPath))
                        File.Delete(temporaryPath);
                }
            }

            return null;
        }
        catch (Exception e)
        {
            return e;
        }
    }
}
