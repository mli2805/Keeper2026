using Microsoft.EntityFrameworkCore;

namespace KeeperInfrastructure;

[ExportRepository]
public class UtilityMeterRepository(IDbContextFactory<KeeperDbContext> factory)
{
    public async Task<List<UtilityMeterPayment>> GetAll(UtilityMeterType meterType)
    {
        await using var context = await factory.CreateDbContextAsync();
        var entities = await GetSet(context, meterType).AsNoTracking()
            .OrderBy(p => p.ReadingsDate).ThenBy(p => p.Id).ToListAsync();
        return entities.Select(p => p.ToModel()).ToList();
    }

    public async Task<UtilityMeterPayment> Add(UtilityMeterType meterType, UtilityMeterPayment model)
    {
        ArgumentNullException.ThrowIfNull(model);
        await using var context = await factory.CreateDbContextAsync();
        var entity = model.ToEf();
        await GetSet(context, meterType).AddAsync(entity);
        await context.SaveChangesAsync();
        return entity.ToModel();
    }

    public async Task Update(UtilityMeterType meterType, UtilityMeterPayment model)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(model.Id);
        await using var context = await factory.CreateDbContextAsync();
        GetSet(context, meterType).Update(model.ToEf());
        await context.SaveChangesAsync();
    }

    public async Task Delete(UtilityMeterType meterType, int id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        await using var context = await factory.CreateDbContextAsync();
        await GetSet(context, meterType).Where(p => p.Id == id).ExecuteDeleteAsync();
    }

    private static DbSet<UtilityMeterPaymentEf> GetSet(KeeperDbContext context, UtilityMeterType meterType)
    {
        return meterType switch
        {
            UtilityMeterType.MinskElectricity => context.MinskElectricity,
            UtilityMeterType.MinskGas => context.MinskGas,
            _ => throw new ArgumentOutOfRangeException(nameof(meterType), meterType, "Unknown utility meter.")
        };
    }
}
