using Caliburn.Micro;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace KeeperWpf;

[ExportViewModel]
public class OneMonthReadingsViewModel(KeeperDataModel dataModel,
    HouseholdRepository householdRepository, UtilityMeterRepository utilityMeterRepository) : Screen
{
    public UtilityMetersModel UtilityMetersInWork { get; private set; } = null!;
    public UtilityMeterModel ElectricityInWork { get; private set; } = new();
    public UtilityMeterModel GasInWork { get; private set; } = new();

    private int _electricityId;
    private int _gasId;

    protected override void OnViewLoaded(object view)
    {
        DisplayName = $"Показания за {UtilityMetersInWork.ReadingsDate : MMMM yyyy}";
    }

    public void Initialize()
    {
        UnsubscribeMeters();
        var water = dataModel.GetLastOrNew();
        UtilityMetersInWork = new UtilityMetersModel
        {
            Id = water.Id,
            ReadingsDate = water.ReadingsDate,
            ColdWater = CopyMeter(water.ColdWater),
            HotWater = CopyMeter(water.HotWater)
        };

        var electricity = dataModel.MinskElectricity.GetLastOrNew(UtilityMetersInWork.ReadingsDate);
        var gas = dataModel.MinskGas.GetLastOrNew(UtilityMetersInWork.ReadingsDate);
        _electricityId = electricity.Id;
        _gasId = gas.Id;
        ElectricityInWork = CreateMeter(electricity);
        GasInWork = CreateMeter(gas);

        UtilityMetersInWork.ColdWater.PropertyChanged += UtilityMeter_PropertyChanged;
        UtilityMetersInWork.HotWater.PropertyChanged += UtilityMeter_PropertyChanged;
        ElectricityInWork.PropertyChanged += UtilityMeter_PropertyChanged;
        GasInWork.PropertyChanged += UtilityMeter_PropertyChanged;

        NotifyOfPropertyChange(nameof(UtilityMetersInWork));
        NotifyOfPropertyChange(nameof(ElectricityInWork));
        NotifyOfPropertyChange(nameof(GasInWork));
    }

    private static UtilityMeterModel CopyMeter(UtilityMeterModel meter)
    {
        return new UtilityMeterModel
        {
            From = meter.From,
            To = meter.To,
            Volume = meter.Volume,
            Amount = meter.Amount,
            Tariff = meter.Tariff,
            Comment = meter.Comment
        };
    }

    private static UtilityMeterModel CreateMeter(UtilityMeterPayment payment)
    {
        return new UtilityMeterModel
        {
            From = payment.From,
            To = payment.To,
            Volume = payment.Volume,
            Amount = payment.Amount,
            Tariff = payment.Tariff,
            Comment = payment.Comment
        };
    }

    private void UnsubscribeMeters()
    {
        if (UtilityMetersInWork != null)
        {
            UtilityMetersInWork.ColdWater.PropertyChanged -= UtilityMeter_PropertyChanged;
            UtilityMetersInWork.HotWater.PropertyChanged -= UtilityMeter_PropertyChanged;
        }

        ElectricityInWork.PropertyChanged -= UtilityMeter_PropertyChanged;
        GasInWork.PropertyChanged -= UtilityMeter_PropertyChanged;
    }

    private void UtilityMeter_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not UtilityMeterModel utilityMeter)
            return;

        if (e.PropertyName == nameof(UtilityMeterModel.Volume))
            utilityMeter.To = utilityMeter.From + utilityMeter.Volume;
        else if (e.PropertyName == nameof(UtilityMeterModel.To))
            utilityMeter.Volume = utilityMeter.To - utilityMeter.From;
    }

    public async Task Save()
    {
        if (UtilityMetersInWork.Id == 0)
        {
            var savedReadings = await householdRepository.AddUtilityMeters(UtilityMetersInWork);
            UtilityMetersInWork.Id = savedReadings.Id;
            dataModel.UtilityMeters.Add(UtilityMetersInWork);
        }
        else
        {
            await householdRepository.UpdateUtilityMeters(UtilityMetersInWork);
            var index = dataModel.UtilityMeters.FindIndex(m => m.Id == UtilityMetersInWork.Id);
            dataModel.UtilityMeters[index] = UtilityMetersInWork;
        }

        _electricityId = await SavePayment(UtilityMeterType.MinskElectricity, _electricityId,
            ElectricityInWork, dataModel.MinskElectricity);
        _gasId = await SavePayment(UtilityMeterType.MinskGas, _gasId, GasInWork, dataModel.MinskGas);

        await TryCloseAsync(true);
    }

    private async Task<int> SavePayment(UtilityMeterType meterType, int id,
        UtilityMeterModel meter, List<UtilityMeterPayment> payments)
    {
        var payment = new UtilityMeterPayment
        {
            Id = id,
            ReadingsDate = UtilityMetersInWork.ReadingsDate,
            From = meter.From,
            To = meter.To,
            Volume = meter.Volume,
            Amount = meter.Amount,
            Tariff = meter.Tariff,
            Comment = meter.Comment
        };

        if (id == 0)
        {
            payment = await utilityMeterRepository.Add(meterType, payment);
            payments.Add(payment);
        }
        else
        {
            await utilityMeterRepository.Update(meterType, payment);
            var index = payments.FindIndex(p => p.Id == id);
            payments[index] = payment;
        }

        return payment.Id;
    }

    public async Task Cancel()
    {
        await TryCloseAsync(false);
    }

    protected override async Task OnDeactivateAsync(bool close, CancellationToken cancellationToken)
    {
        if (close)
            UnsubscribeMeters();

        await base.OnDeactivateAsync(close, cancellationToken);
    }
}
