namespace KeeperDataModels;

public class ApartmentBillHeader
{
    public string Address { get; set; } = "";
    public string AccountNumber { get; set; } = "";
    public DateTime Period { get; set; }
    public string SourceFile { get; set; } = "";
}

public class ApartmentBillRow
{
    public string ServiceName { get; set; } = null!;
    public string Unit { get; set; } = null!;
    public decimal? Volume { get; set; }
    public decimal? Tariff { get; set; }
    public decimal Charged { get; set; }
    public decimal? Recalculation { get; set; } = null;
    public decimal Total { get; set; }
}

public class ApartmentBillFooter
{
    public decimal? TotalAccrued { get; set; } = null; // Итого начислено
    public decimal? Carryover { get; set; } = null; // Переходящий остаток
    public decimal? Penalty { get; set; } = null; // Пеня
    public decimal? LandTax { get; set; } = null; // Земельный налог
    public decimal? TotalDue { get; set; } = null; // Всего к оплате
}

public class ApartmentBill
{
    public ApartmentBillHeader Header { get; set; } = new();
    public List<ApartmentBillRow> Rows { get; set; } = new();
    public ApartmentBillFooter Footer { get; set; } = new();
}
