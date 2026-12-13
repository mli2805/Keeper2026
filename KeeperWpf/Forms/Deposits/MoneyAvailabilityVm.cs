namespace KeeperWpf;

public class MoneyAvailabilityVm
{
    public MoneyAvailabilityCardViewModel Cash { get; set; } = null!;
    public MoneyAvailabilityCardViewModel CashAndBynAccounts { get; set; } = null!;
    public MoneyAvailabilityCardViewModel CashAndAccounts { get; set; } = null!;
    public MoneyAvailabilityCardViewModel OpenDeposits { get; set; } = null!;
    public MoneyAvailabilityCardViewModel AllMine { get; set; } = null!;

}

