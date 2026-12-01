namespace KeeperInfrastructure;

public class UtilityMetersEf
{
    public int Id { get; set; } //PK
    public DateOnly ReadingsDate { get; set; }

    public double ColdWaterFrom { get; set; }
    public double ColdWaterTo { get; set; }
    public double ColdWaterVolume { get; set; }
    public double ColdWaterAmount { get; set; }
    public double ColdWaterTariff { get; set; }
    public string ColdWaterComment { get; set; } = string.Empty;

    public double HotWaterFrom { get; set; }
    public double HotWaterTo { get; set; }
    public double HotWaterVolume { get; set; }
    public double HotWaterAmount { get; set; }
    public double HotWaterTariff { get; set; }
    public string HotWaterComment { get; set; } = string.Empty;
}
