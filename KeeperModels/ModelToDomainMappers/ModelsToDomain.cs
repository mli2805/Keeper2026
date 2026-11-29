namespace KeeperModels;

public static class ModelsToDomain
{
    public static Account FromModel(this AccountItemModel model)
    {
        return new Account()
        {
            Id = model.Id,
            ParentId = model.Parent?.Id ?? 0,
            ChildNumber = model.ChildNumber,
            Name = model.Name,
            IsFolder = model.IsFolder,
            IsExpanded = model.IsExpanded,
            AssociatedIncomeId = model.AssociatedIncomeId,
            AssociatedExpenseId = model.AssociatedExpenseId,
            AssociatedExternalId = model.AssociatedExternalId,
            AssociatedTagId = model.AssociatedTagId,
            MCC = model.MCC,
            ShortName = model.ShortName,
            ButtonName = model.ButtonName,
            Comment = model.Comment,
        };
    }

    public static BankAccount FromModel(this BankAccountModel bankAccountModel)
    {
        return new BankAccount()
        {
            Id = bankAccountModel.Id,
            BankId = bankAccountModel.BankId,
            MainCurrency = bankAccountModel.MainCurrency,
            DepositOfferId = bankAccountModel.DepositOfferId,   
            AgreementNumber = bankAccountModel.AgreementNumber,
            ReplenishDetails = bankAccountModel.ReplenishDetails,
            StartDate = bankAccountModel.StartDate,
            FinishDate = bankAccountModel.FinishDate,
            IsMine = bankAccountModel.IsMine,
        };
    }

    public static DepositOffer FromModel(this DepositOfferModel depositOfferModel)
    {
        return new DepositOffer()
        {
            Id = depositOfferModel.Id,
            BankId = depositOfferModel.Bank.Id,
            Title = depositOfferModel.Title,
            IsNotRevocable = depositOfferModel.IsNotRevocable,
            RateType = depositOfferModel.RateType,
            IsAddLimited = depositOfferModel.IsAddLimited,
            AddLimitInDays = depositOfferModel.AddLimitInDays,
            MainCurrency = depositOfferModel.MainCurrency,
            DepositTerm = depositOfferModel.DepositTerm.FromModel(),
            Comment = depositOfferModel.Comment,
        };
    }

    public static DepositConditions FromModel(this DepoCondsModel depoCondsModel)
    {
        return new DepositConditions()
        {
            Id = depoCondsModel.Id,
            DepositOfferId = depoCondsModel.DepositOfferId,
            DateFrom = depoCondsModel.DateFrom,
            RateFormula = depoCondsModel.RateFormula,
            IsFactDays = depoCondsModel.IsFactDays,
            EveryStartDay = depoCondsModel.EveryStartDay,
            EveryFirstDayOfMonth = depoCondsModel.EveryFirstDayOfMonth,
            EveryLastDayOfMonth = depoCondsModel.EveryLastDayOfMonth,
            EveryNDays = depoCondsModel.EveryNDays,
            NDays = depoCondsModel.NDays,
            IsCapitalized = depoCondsModel.IsCapitalized,

            HasAdditionalPercent = depoCondsModel.HasAdditionalPercent,
            AdditionalPercent = depoCondsModel.AdditionalPercent,
            Comment = depoCondsModel.Comment,
        };
    }

    private static Duration FromModel(this DurationModel durationModel)
    {
        return durationModel.IsPerpetual ? new Duration() : new Duration(durationModel.Value, durationModel.Scale);
    }

    public static UtilityMeters FromModel(this UtilityMetersModel model)
    {
        return new UtilityMeters
        {
            Id = model.Id,
            ReadingsDate = DateOnly.FromDateTime(model.ReadingsDate),
            ColdWater = model.ColdWater.FromModel(),
            HotWater = model.HotWater.FromModel(),
            Electricity = model.Electricity.FromModel(),
            Gas = model.Gas.FromModel(),
        };
    }

    private static UtilityMeter FromModel(this UtilityMeterModel model)
    {
        return new UtilityMeter
        {
            From = model.From,
            To = model.To,
            Volume = model.Volume,
            Tariff = model.Tariff,
        };
    }

    public static TrustAsset FromModel(this TrustAssetModel asset)
    {
        return new TrustAsset()
        {
            Id = asset.Id,
            TrustAccountId = asset.TrustAccount.Id,
            Ticker = asset.Ticker,
            Title = asset.Title,
            StockMarket = asset.StockMarket,
            AssetType = asset.AssetType,
            Nominal = asset.Nominal,
            BondCouponPeriod = asset.BondCouponPeriod.FromModel(),
            CouponRate = asset.CouponRate,
            PreviousCouponDate = asset.PreviousCouponDate,
            BondExpirationDate = asset.BondExpirationDate,
            Comment = asset.Comment,
        };
    }

    public static TrustTransaction FromModel(this TrustTranModel transaction)
    {
        return new TrustTransaction()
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
            Comment = transaction.Comment,
        };
    }

}