namespace KeeperDataModels;

public enum UtilityMeterType
{
    MinskElectricity,
    MinskGas,

    GaischiElectricity
}

public static class UtilityMeterTypeExtensions
{
    public static UtilityMeterType FromCategoryId(int categoryId)
    {
        return categoryId switch
        {
            280 => UtilityMeterType.MinskElectricity,
            281 => UtilityMeterType.MinskGas,
            364 => UtilityMeterType.GaischiElectricity,
            _ => throw new ArgumentOutOfRangeException(nameof(categoryId), $"Unknown category ID: {categoryId}")
        };
    }

    public static int ToCategoryId(this UtilityMeterType meterType)
    {
        return meterType switch
        {
            UtilityMeterType.MinskElectricity => 280,
            UtilityMeterType.MinskGas => 281,
            UtilityMeterType.GaischiElectricity => 364,
            _ => throw new ArgumentOutOfRangeException(nameof(meterType), $"Unknown utility meter type: {meterType}")
        };
    }

    public static List<UtilityMeterPayment> GetListByType(
        this KeeperDataModel dataModel, UtilityMeterType meterType)
    {
        return meterType switch
        {
            UtilityMeterType.MinskElectricity => dataModel.MinskElectricity,
            UtilityMeterType.MinskGas => dataModel.MinskGas,
            //UtilityMeterType.GaischiElectricity => dataModel.GaischiElectricity,
            _ => throw new ArgumentOutOfRangeException(nameof(meterType), $"Unknown utility meter type: {meterType}")
        };
    }
}
