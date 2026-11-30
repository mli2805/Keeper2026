namespace KeeperDataModels;

public static class ModelsToDomain
{
    public static UtilityMeters FromModel(this UtilityMetersModel model)
    {
        return new UtilityMeters
        {
            Id = model.Id,
            ReadingsDate = DateOnly.FromDateTime(model.ReadingsDate),
            ColdWater = model.ColdWater.FromModel(),
            HotWater = model.HotWater.FromModel(),
            Electricity = model.Electricity.FromModel(),
            Gas = model.Gas.FromModel(),
        };
    }

    private static UtilityMeter FromModel(this UtilityMeterModel model)
    {
        return new UtilityMeter
        {
            From = model.From,
            To = model.To,
            Volume = model.Volume,
            Tariff = model.Tariff,
        };
    }
}