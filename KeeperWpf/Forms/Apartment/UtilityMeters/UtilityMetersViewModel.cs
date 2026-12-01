using Caliburn.Micro;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KeeperWpf;

[ExportViewModel]
public class UtilityMetersViewModel(KeeperDataModel dataModel,
     HouseholdRepository householdRepository) : Screen
{
    public IReadOnlyList<UtilityMetersModel> Rows => dataModel.UtilityMeters;

    protected override void OnViewLoaded(object view)
    {
        DisplayName = "Показания счетчиков воды";
    }

    public async Task SaveManualCorrections()
    {
        foreach (var row in dataModel.UtilityMeters)
            await householdRepository.UpdateUtilityMeters(row);
    }
}
