

namespace KeeperInfrastructure;

public static class OthersMapper
{
    public static LargeExpenseThresholdEf ToEf(this LargeExpenseThreshold domain)
    {
        return new LargeExpenseThresholdEf
        {
            Id = domain.Id,
            FromDate = domain.FromDate,
            Amount = domain.Amount,
            AmountForYearAnalysis = domain.AmountForYearAnalysis
        };
    }

    public static LargeExpenseThreshold FromEf(this LargeExpenseThresholdEf ef)
    {
        return new LargeExpenseThreshold
        {
            Id = ef.Id,
            FromDate = ef.FromDate,
            Amount = ef.Amount,
            AmountForYearAnalysis = ef.AmountForYearAnalysis
        };
    }

    public static SalaryChangeEf ToEf(this SalaryChange domain)
    {
        return new SalaryChangeEf
        {
            Id = domain.Id,
            EmployerId = domain.EmployerId,
            FirstReceived = domain.FirstReceived,
            Amount = domain.Amount,
            Comment = domain.Comment
        };
    }

    public static SalaryChange FromEf(this SalaryChangeEf ef)
    {
        return new SalaryChange
        {
            Id = ef.Id,
            EmployerId = ef.EmployerId,
            FirstReceived = ef.FirstReceived,
            Amount = ef.Amount,
            Comment = ef.Comment
        };
    }

    public static SalaryPaymentEf ToEf(this SalaryPayment domain)
    {
        return new SalaryPaymentEf
        {
            Id = domain.Id,
            EmployerId = domain.EmployerId,
            Day = domain.Day,
            Category = domain.Category,
            Amount = domain.Amount
        };
    }

    public static SalaryPayment FromEf(this SalaryPaymentEf ef)
    {
        return new SalaryPayment
        {
            Id = ef.Id,
            EmployerId = ef.EmployerId,
            Day = ef.Day,
            Category = ef.Category,
            Amount = ef.Amount
        };
    }

    public static ButtonCollectionEf ToEf(this ButtonCollectionModel bcm)
    {
        return new ButtonCollectionEf
        {
            Id = bcm.Id,
            Name = bcm.Name,
            AccountIdsString = bcm.AccountModels.Count > 0 ? string.Join(";", bcm.AccountModels.Select(am => am.Id)) : ""
        };
    }

    public static UtilityMetersEf ToEf(this UtilityMetersModel model)
    {
        return new UtilityMetersEf
        {
            Id = model.Id,
            ReadingsDate = DateOnly.FromDateTime(model.ReadingsDate),
            ColdWaterFrom = model.ColdWater.From,
            ColdWaterTo = model.ColdWater.To,
            ColdWaterVolume = model.ColdWater.Volume,
            ColdWaterAmount = model.ColdWater.Amount,
            ColdWaterTariff = model.ColdWater.Tariff,
            HotWaterFrom = model.HotWater.From,
            HotWaterTo = model.HotWater.To,
            HotWaterVolume = model.HotWater.Volume,
            HotWaterAmount = model.HotWater.Amount,
            HotWaterTariff = model.HotWater.Tariff,
            ElectricityFrom = model.Electricity.From,
            ElectricityTo = model.Electricity.To,
            ElectricityVolume = model.Electricity.Volume,
            ElectricityAmount = model.Electricity.Amount,
            ElectricityTariff = model.Electricity.Tariff,
            GasFrom = model.Gas.From,
            GasTo = model.Gas.To,
            GasVolume = model.Gas.Volume,
            GasAmount = model.Gas.Amount,
            GasTariff = model.Gas.Tariff
        };
    }

    public static UtilityMetersModel ToModel(this UtilityMetersEf ef)
    {
        return new UtilityMetersModel
        {
            Id = ef.Id,
            ReadingsDate = ef.ReadingsDate.ToDateTime(TimeOnly.MinValue),
            ColdWater = new UtilityMeterModel
            {
                From = ef.ColdWaterFrom,
                To = ef.ColdWaterTo,
                Volume = ef.ColdWaterVolume,
                Amount = ef.ColdWaterAmount,
                Tariff = ef.ColdWaterTariff
            },
            HotWater = new UtilityMeterModel
            {
                From = ef.HotWaterFrom,
                To = ef.HotWaterTo,
                Volume = ef.HotWaterVolume,
                Amount = ef.HotWaterAmount,
                Tariff = ef.HotWaterTariff
            },
            Electricity = new UtilityMeterModel
            {
                From = ef.ElectricityFrom,
                To = ef.ElectricityTo,
                Volume = ef.ElectricityVolume,
                Amount = ef.ElectricityAmount,
                Tariff = ef.ElectricityTariff
            },
            Gas = new UtilityMeterModel
            {
                From = ef.GasFrom,
                To = ef.GasTo,
                Volume = ef.GasVolume,
                Amount = ef.GasAmount,
                Tariff = ef.GasTariff
            }
        };
    }
}