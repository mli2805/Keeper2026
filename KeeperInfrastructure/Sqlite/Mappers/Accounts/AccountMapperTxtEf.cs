namespace KeeperInfrastructure;

public static class AccountMapperTxtEf
{
    public static DepositEf ToEf(this Deposit deposit)
    {
        return new DepositEf
        {
            Id = deposit.Id,
            IsAdditionsBanned = deposit.IsAdditionsBanned
        };
    }

    public static Deposit FromEf(this DepositEf depositEf)
    {
        return new Deposit
        {
            Id = depositEf.Id,
            IsAdditionsBanned = depositEf.IsAdditionsBanned
        };
    }

    public static PayCardEf ToEf(this PayCard payCard)
    {
        return new PayCardEf
        {
            Id = payCard.Id,
            CardNumber = payCard.CardNumber,
            CardHolder = payCard.CardHolder,
            PaymentSystem = payCard.PaymentSystem,
            IsVirtual = payCard.IsVirtual,
            IsPayPass = payCard.IsPayPass
        };
    }

    public static PayCard FromEf(this PayCardEf payCardEf)
    {
        return new PayCard
        {
            Id = payCardEf.Id,
            CardNumber = payCardEf.CardNumber,
            CardHolder = payCardEf.CardHolder,
            PaymentSystem = payCardEf.PaymentSystem,
            IsVirtual = payCardEf.IsVirtual,
            IsPayPass = payCardEf.IsPayPass
        };
    }

    public static void UpdateFromModel(this DepositEf depositEf, Deposit deposit)
    {
        depositEf.IsAdditionsBanned = deposit.IsAdditionsBanned;
    }

    public static void UpdateFromModel(this PayCardEf payCardEf, PayCard payCard)
    {
        payCardEf.CardNumber = payCard.CardNumber;
        payCardEf.CardHolder = payCard.CardHolder;
        payCardEf.PaymentSystem = payCard.PaymentSystem;
        payCardEf.IsVirtual = payCard.IsVirtual;
        payCardEf.IsPayPass = payCard.IsPayPass;
    }
}
