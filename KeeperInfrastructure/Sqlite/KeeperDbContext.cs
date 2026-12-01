
using Microsoft.EntityFrameworkCore;

namespace KeeperInfrastructure;

public class KeeperDbContext : DbContext
{
    public DbSet<AccountEf> Accounts { get; set; }
    public DbSet<BankAccountEf> BankAccounts { get; set; }
    public DbSet<DepositEf> Deposits { get; set; }
    public DbSet<PayCardEf> PayCards { get; set; }

    public DbSet<TrustAccountEf> TrustAccounts { get; set; }
    public DbSet<TrustAssetEf> TrustAssets { get; set; }
    public DbSet<TrustAssetRateEf> TrustAssetRates { get; set; }
    public DbSet<TrustTransactionEf> TrustTransactions { get; set; }

    public DbSet<OfficialRatesEf> OfficialRates { get; set; }
    public DbSet<ExchangeRatesEf> ExchangeRates { get; set; }
    public DbSet<RefinancingRateEf> RefinancingRates { get; set; }
    public DbSet<MetalRateEf> MetalRates { get; set; }

    public DbSet<CarEf> Cars { get; set; }
    public DbSet<CarYearMileageEf> CarYearMileages { get; set; }

    public DbSet<UtilityMetersEf> UtilityMeters { get; set; }
    public DbSet<UtilityMeterPaymentEf> MinskElectricity => Set<UtilityMeterPaymentEf>(nameof(MinskElectricity));
    public DbSet<UtilityMeterPaymentEf> MinskGas => Set<UtilityMeterPaymentEf>(nameof(MinskGas));



    public DbSet<TodoTaskEf> TodoTasks { get; set; }
    public DbSet<TodoSubtaskEf> TodoSubtasks { get; set; }

    public DbSet<DepositOfferEf> DepositOffers { get; set; }
    public DbSet<DepositConditionsEf> DepositConditions { get; set; }
    public DbSet<DepositRateLineEf> DepositRateLines { get; set; }
    public DbSet<MoneyBackRulesEf> MoneyBackRules { get; set; }
    public DbSet<MoneyBackCategoryEf> MoneyBackCategories { get; set; }
    public DbSet<MoneyBackPartnerEf> MoneyBackPartners { get; set; }

    public DbSet<TransactionEf> Transactions { get; set; }
    public DbSet<FuellingEf> Fuellings { get; set; }

    public DbSet<SalaryChangeEf> SalaryChanges { get; set; }
    public DbSet<SalaryPaymentEf> SalaryPayments { get; set; }
    public DbSet<BankAccountMemoEf> BankAccountMemos { get; set; }
    public DbSet<CustomReminderEf> CustomReminders { get; set; }
    public DbSet<LargeExpenseThresholdEf> LargeExpenseThresholds { get; set; }
    public DbSet<ButtonCollectionEf> ButtonCollections { get; set; }


    public KeeperDbContext(DbContextOptions<KeeperDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.SharedTypeEntity<UtilityMeterPaymentEf>(nameof(MinskElectricity), entity =>
        {
            entity.ToTable(nameof(MinskElectricity));
            entity.HasKey(p => p.Id);
        });

        modelBuilder.SharedTypeEntity<UtilityMeterPaymentEf>(nameof(MinskGas), entity =>
        {
            entity.ToTable(nameof(MinskGas));
            entity.HasKey(p => p.Id);
        });

        modelBuilder.Entity<CarEf>()
            .HasMany(c => c.YearMileages)
            .WithOne(m => m.Car)
            .HasForeignKey(m => m.CarId);

        modelBuilder.Entity<TodoTaskEf>()
            .HasMany(t => t.Subtasks)
            .WithOne(s => s.TodoTask)
            .HasForeignKey(s => s.TodoTaskId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DepositOfferEf>()
            .HasMany(o => o.Conditions)
            .WithOne(c => c.DepositOffer)
            .HasForeignKey(c => c.DepositOfferId);

        modelBuilder.Entity<DepositOfferEf>()
            .HasMany(o => o.MoneyBackRules)
            .WithOne(m => m.DepositOffer)
            .HasForeignKey(m => m.DepositOfferId);

        modelBuilder.Entity<DepositConditionsEf>()
            .HasMany(c => c.RateLines)
            .WithOne(rl => rl.DepositConditions)
            .HasForeignKey(rl => rl.DepositOfferConditionsId);

        modelBuilder.Entity<MoneyBackRulesEf>()
            .HasMany(c => c.SpecificCategories)
            .WithOne(sc => sc.MoneyBackRules)
            .HasForeignKey(sc => sc.MoneyBackRulesId);

        modelBuilder.Entity<MoneyBackRulesEf>()
           .HasMany(c => c.Partners)
           .WithOne(p => p.MoneyBackRules)
           .HasForeignKey(p => p.MoneyBackRulesId);

        modelBuilder.Entity<TrustAssetEf>()
            .HasMany(a => a.Rates)
            .WithOne()
            .HasForeignKey(r => r.TrustAssetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TransactionEf>()
            .HasIndex(t => t.Timestamp);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var enumType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (enumType.IsEnum && Attribute.IsDefined(enumType, typeof(StoreEnumAsStringAttribute)))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(property.Name)
                        .HasConversion(typeof(string));
                }
            }
        }
    }
}
