namespace KeeperDataModels;

public class Deposit
{
    public int Id { get; set; } // совпадает с ID Account'a и BankAccount'a

    public bool IsAdditionsBanned { get; set; }

    public Deposit Clone()
    {
        return (Deposit)MemberwiseClone();
    }
}
