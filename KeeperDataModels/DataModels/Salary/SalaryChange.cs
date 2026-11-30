namespace KeeperDataModels;

public class SalaryChange
{
    public int Id { get; set; }
    public int EmployerId { get; set; }
    public DateTime FirstReceived { get; set; } = new DateTime(2008, 6, 1);
    public decimal Amount { get; set; }
    public string Comment { get; set; } = string.Empty;
}
