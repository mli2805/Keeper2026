using Caliburn.Micro;

namespace KeeperWpf;

public class MoneyAvailabilityCardViewModel : PropertyChangedBase
{
    public string Title { get; set; }
    public string Description { get; set; }
    public BalanceWithDetails Balance { get; set; }
    public double ProcentOfTotal { get; set; }

    public MoneyAvailabilityCardViewModel(
        string title, string description, BalanceWithDetails balance, decimal totalInUsd = -1)
    {
        Title = title;
        Description = description;
        Balance = balance;

        // для AllMine totalInUsd = -1, чтобы не выводить очевидные 100%
        // для остальных - это сумма в usd из AllMine
        if (totalInUsd > 0)
            ProcentOfTotal = (double)(balance.TotalInUsd / totalInUsd * 100);
    }
}
