using Microsoft.EntityFrameworkCore;

namespace KeeperInfrastructure;

public class KeeperDataModelToSqliteSaver(IDbContextFactory<KeeperDbContext> factory)
{
    public async Task SaveModelToDb(KeeperDataModel keeperDataModel)
    {
        ArgumentNullException.ThrowIfNull(keeperDataModel);
        await using var keeperDbContext = await factory.CreateDbContextAsync();
        await keeperDbContext.Database.EnsureCreatedAsync();

        var autoDetectChangesEnabled = keeperDbContext.ChangeTracker.AutoDetectChangesEnabled;
        keeperDbContext.ChangeTracker.AutoDetectChangesEnabled = false;
        try
        {
            var accounts = keeperDataModel.AcMoDict.Values;
            keeperDbContext.Accounts.AddRange(accounts.Select(a => a.FromModel()));
            keeperDbContext.BankAccounts.AddRange(accounts.Where(a => a.IsBankAccount)
                .Select(a => a.BankAccount!.FromModel()));
            keeperDbContext.Deposits.AddRange(accounts.Where(a => a.IsDeposit)
                .Select(a => a.BankAccount!.Deposit!.ToEf()));
            keeperDbContext.PayCards.AddRange(accounts.Where(a => a.IsCard)
                .Select(a => a.BankAccount!.PayCard!.ToEf()));

            keeperDbContext.TrustAccounts.AddRange(keeperDataModel.TrustAccounts.Select(a => a.ToEf()));
            keeperDbContext.TrustAssets.AddRange(keeperDataModel.InvestmentAssets.Select(a => a.ToEf()));
            keeperDbContext.TrustAssetRates.AddRange(keeperDataModel.AssetRates.Select(r => r.ToEf()));
            keeperDbContext.TrustTransactions.AddRange(keeperDataModel.InvestTranModels.Select(t => t.ToEf()));

            keeperDbContext.OfficialRates.AddRange(keeperDataModel.OfficialRates.Values.Select(r => r.ToEf()));
            keeperDbContext.ExchangeRates.AddRange(keeperDataModel.ExchangeRates.Values.Select(r => r.ToEf()));
            keeperDbContext.RefinancingRates.AddRange(keeperDataModel.RefinancingRates.Select(r => r.ToEf()));
            keeperDbContext.MetalRates.AddRange(keeperDataModel.MetalRates.Select(r => r.ToEf()));

            keeperDbContext.Cars.AddRange(keeperDataModel.Cars.Select(c => c.ToEf()));
            keeperDbContext.UtilityMeters.AddRange(keeperDataModel.UtilityMeters.Select(m => m.ToEf()));
            keeperDbContext.MinskElectricity.AddRange(keeperDataModel.MinskElectricity.Select(p => p.ToEf()));
            keeperDbContext.MinskGas.AddRange(keeperDataModel.MinskGas.Select(p => p.ToEf()));
            keeperDbContext.TodoTasks.AddRange(keeperDataModel.TodoTasks.Select(t => t.ToEf()));
            keeperDbContext.DepositOffers.AddRange(keeperDataModel.DepositOffers.Select(o => o.FromModel()));

            keeperDbContext.Transactions.AddRange(keeperDataModel.Transactions.Values.Select(t => t.ToEf()));
            keeperDbContext.Fuellings.AddRange(keeperDataModel.FuellingVms.Select(f => f.ToEf()));

            keeperDbContext.SalaryChanges.AddRange(keeperDataModel.SalaryChanges.Select(s => s.ToEf()));
            keeperDbContext.SalaryPayments.AddRange(keeperDataModel.SalaryPayments.Select(s => s.ToEf()));
            keeperDbContext.LargeExpenseThresholds.AddRange(keeperDataModel.LargeExpenseThresholds.Select(t => t.ToEf()));
            keeperDbContext.BankAccountMemos.AddRange(keeperDataModel.BankAccountMemoModels.Select(m => m.ToEf()));
            keeperDbContext.CustomReminders.AddRange(keeperDataModel.CustomReminderModels.Select(r => r.ToEf()));
            keeperDbContext.ButtonCollections.AddRange(keeperDataModel.ButtonCollections.Select(b => b.ToEf()));

            await keeperDbContext.SaveChangesAsync();
        }
        finally
        {
            keeperDbContext.ChangeTracker.AutoDetectChangesEnabled = autoDetectChangesEnabled;
        }
    }
}
