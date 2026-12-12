using System;
using System.Collections.Generic;

namespace KeeperWpf;

public class CarReportTableRow
{
    public DateTime Date;
    public KeyValuePair<CurrencyCode, decimal> TransactionAmount;
    public string AmountInCurrency = string.Empty;
    public decimal AmountInUsd;
    public int Mileage;
    public string Comment = string.Empty;
}