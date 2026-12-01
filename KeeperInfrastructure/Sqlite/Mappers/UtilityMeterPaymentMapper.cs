namespace KeeperInfrastructure;

public static class UtilityMeterPaymentMapper
{
    public static UtilityMeterPaymentEf ToEf(this UtilityMeterPayment model)
    {
        return new UtilityMeterPaymentEf
        {
            Id = model.Id,
            ReadingsDate = model.ReadingsDate,
            From = model.From,
            To = model.To,
            Volume = model.Volume,
            Amount = model.Amount,
            Tariff = model.Tariff,
            Comment = model.Comment
        };
    }

    public static UtilityMeterPayment ToModel(this UtilityMeterPaymentEf ef)
    {
        return new UtilityMeterPayment
        {
            Id = ef.Id,
            ReadingsDate = ef.ReadingsDate,
            From = ef.From,
            To = ef.To,
            Volume = ef.Volume,
            Amount = ef.Amount,
            Tariff = ef.Tariff,
            Comment = ef.Comment
        };
    }
}
