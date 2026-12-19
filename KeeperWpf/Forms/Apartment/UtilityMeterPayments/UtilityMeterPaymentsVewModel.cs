using Caliburn.Micro;
using System.Threading.Tasks;

namespace KeeperWpf;

[ExportViewModel]
public class UtilityMeterPaymentsViewModel(KeeperDataModel keeperDataModel) : Screen
{
    public UtilityMeterTabViewModel ElectricityPaymentsVm { get; set; } = new UtilityMeterTabViewModel();
    public UtilityMeterTabViewModel GasPaymentsVm { get; set; } = new UtilityMeterTabViewModel();

    public void Initialize()
    {
        ElectricityPaymentsVm.InitializeRows(keeperDataModel.MinskElectricity);
        GasPaymentsVm.InitializeRows(keeperDataModel.MinskGas);
    }

    protected override void OnViewLoaded(object view)
    {
        DisplayName = "Платежи за электроэнергию и газ";
    }

    public async Task Close()
    {
        await TryCloseAsync();
    }
}
