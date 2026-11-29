using KeeperDomain;
using KeeperModels;

namespace KeeperInfrastructure;

public static class FuellingsMapper
{
    public static FuellingEf ToEf(this FuellingModel fuellingModel)
    {
        return new FuellingEf
        {
            Id = fuellingModel.Id,
            TransactionId = fuellingModel.Transaction.Id,
            CarAccountId = fuellingModel.CarAccountId,
            Volume = fuellingModel.Volume,
            FuelType = fuellingModel.FuelType,
        };
    }
}
