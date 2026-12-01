namespace KeeperDataModels;

public class UtilityMeterPayment
{
    public int Id { get; set; } //PK
    public DateTime ReadingsDate { get; set; }
    public double From { get; set; }
    public double To { get; set; }
    public double Volume { get; set; }
    public double Amount { get; set; }
    public double Tariff { get; set; }
    public string Comment { get; set; } = string.Empty;
}