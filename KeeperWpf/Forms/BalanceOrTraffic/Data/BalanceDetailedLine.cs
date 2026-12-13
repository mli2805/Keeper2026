namespace KeeperWpf;

public class BalanceDetailedLine
{
    public CurrencyCode Currency { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountInUsd { get; set; }
    public decimal PercentOfBalance { get; set; }
}