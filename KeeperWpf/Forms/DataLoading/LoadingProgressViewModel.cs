using Caliburn.Micro;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace KeeperWpf;

[ExportViewModel(ViewModelLifetime.SingleInstance)]
public class LoadingProgressViewModel(PathFinder pathFinder, 
    KeeperDataModelToSqliteSaver keeperDataModelToSqliteSaver) : Screen
{
    private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();


    private string _writingToDbMessage = null!;
    public string WritingToDbMessage
    {
        get => _writingToDbMessage;
        set
        {
            if (Equals(_writingToDbMessage, value)) return;
            _writingToDbMessage = value;
            NotifyOfPropertyChange();
        }
    }


    protected async override void OnViewLoaded(object view)
    {
        DisplayName = "Загрузка...";
        bool s = await Task.Run(Load);

        await TryCloseAsync(s);
    }

    private async Task<bool> Load()
    {
        var keeperDataModel = await TryLoadDataModelFromBackupFiles();
        if (keeperDataModel == null) return false;

        WritingToDbMessage = "Запись в базу данных...";
        await keeperDataModelToSqliteSaver.SaveModelToDb(keeperDataModel);
        return true;
    }

    
    private async Task<KeeperDataModel?> TryLoadDataModelFromBackupFiles()
    {
        var backupFolder = pathFinder.GetModelJsonBackupFolder();

        KeeperDataModel? keeperDataModel;
        try
        {
            keeperDataModel = await KeeperDataModelFromJsonLoader.LoadAllFromJsonFiles(backupFolder);
            if (keeperDataModel is null)
            {
                MessageBox.Show("Ошибка при загрузке данных из JSON файлов.");
                return null;
            }
        }
        catch (IOException ex)
        {
            MessageBox.Show($"Ошибка при загрузке данных из JSON файлов: {ex.Message}");
            return null;
        }

        return keeperDataModel;
    }

    public async Task Cancel()
    {
        await _cancellationTokenSource.CancelAsync();
        await TryCloseAsync(false);
    }
}
