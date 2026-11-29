namespace KeeperModels;

public enum InvestOperationType
{
    TopUpTrustAccount,

    BuyBonds,
    BuyStocks,

    PayBuySellFee,
    PayBaseCommission,

    SellBonds,
    SellStocks,

    EnrollCouponOrDividends,

    WithdrawFromTrustAccount,
    PayWithdrawalTax,
}
