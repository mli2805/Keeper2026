namespace KeeperDataModels;

public static class UtilityMeterPaymentExt
{
    public static UtilityMeterPayment GetLastOrNew(
        this IEnumerable<UtilityMeterPayment> payments, DateTime readingsDate)
    {
        var nextMonth = new DateTime(readingsDate.Year, readingsDate.Month, 1).AddMonths(1);
        var last = payments.Where(p => p.ReadingsDate < nextMonth)
            .OrderByDescending(p => p.ReadingsDate).ThenByDescending(p => p.Id).FirstOrDefault();
        if (last != null && last.ReadingsDate.Year == readingsDate.Year && last.ReadingsDate.Month == readingsDate.Month)
            return last;

        return new UtilityMeterPayment
        {
            ReadingsDate = readingsDate,
            From = last?.To ?? 0,
            To = last?.To ?? 0,
            Tariff = last?.Tariff ?? 0
        };
    }
}
