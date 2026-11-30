namespace KeeperInfrastructure;

public static class InvestmentsMapper
{
    public static TrustAssetEf ToEf(this TrustAssetModel asset)
    {
        return new TrustAssetEf
        {
            Id = asset.Id,
            TrustAccountId = asset.TrustAccount.Id,
            Ticker = asset.Ticker,
            Title = asset.Title,
            StockMarket = asset.StockMarket,
            AssetType = asset.AssetType,
            Nominal = asset.AssetType == AssetType.Bond ? asset.Nominal : null,
            BondCouponDurationValue = asset.AssetType == AssetType.Bond ? asset.BondCouponPeriod.Value : null,
            BondCouponDuration = asset.AssetType == AssetType.Bond ? asset.BondCouponPeriod.Scale : null,
            CouponRate = asset.AssetType == AssetType.Bond ? asset.CouponRate : null,
            PreviousCouponDate = asset.AssetType == AssetType.Bond ? asset.PreviousCouponDate : null,
            BondExpirationDate = asset.AssetType == AssetType.Bond ? asset.BondExpirationDate : null,
            Comment = asset.Comment
        };
    }

    public static TrustTransactionEf ToEf(this TrustTranModel transaction)
    {
        return new TrustTransactionEf
        {
            Id = transaction.Id,
            InvestOperationType = transaction.InvestOperationType,
            Timestamp = transaction.Timestamp,
            AccountId = transaction.AccountItemModel?.Id ?? 0,
            TrustAccountId = transaction.TrustAccount.Id,
            CurrencyAmount = transaction.CurrencyAmount,
            CouponAmount = transaction.CouponAmount,
            Currency = transaction.Currency,
            AssetAmount = transaction.AssetAmount,
            AssetId = transaction.Asset.Id,
            PurchaseFee = transaction.BuySellFee,
            PurchaseFeeCurrency = transaction.BuySellFeeCurrency,
            FeePaymentOperationId = transaction.FeePaymentOperationId,
            Comment = transaction.Comment
        };
    }

    public static TrustAccountEf ToEf(this TrustAccount trustAccount)
    {
        return new TrustAccountEf
        {
            Id = trustAccount.Id,
            Title = trustAccount.Title,
            StockMarket = trustAccount.StockMarket,
            Number = trustAccount.Number,
            Currency = trustAccount.Currency,
            AccountId = trustAccount.AccountId,
            Comment = trustAccount.Comment
        };
    }

    public static TrustAccount FromEf(this TrustAccountEf trustAccountEf)
    {
        return new TrustAccount
        {
            Id = trustAccountEf.Id,
            Title = trustAccountEf.Title,
            StockMarket = trustAccountEf.StockMarket,
            Number = trustAccountEf.Number,
            Currency = trustAccountEf.Currency,
            AccountId = trustAccountEf.AccountId,
            Comment = trustAccountEf.Comment
        };
    }

    public static TrustAssetRateEf ToEf(this TrustAssetRate trustAssetRate)
    {
        return new TrustAssetRateEf
        {
            TrustAssetId = trustAssetRate.TrustAssetId,
            Date = trustAssetRate.Date,
            Value = trustAssetRate.Value,
            Unit = trustAssetRate.Unit,
            Currency = trustAssetRate.Currency
        };
    }

    public static TrustAssetRate FromEf(this TrustAssetRateEf trustAssetRateEf)
    {
        return new TrustAssetRate
        {
            Id = trustAssetRateEf.Id,
            TrustAssetId = trustAssetRateEf.TrustAssetId,
            Date = trustAssetRateEf.Date,
            Value = trustAssetRateEf.Value,
            Unit = trustAssetRateEf.Unit,
            Currency = trustAssetRateEf.Currency
        };
    }
}
