using Caliburn.Micro;
using System;
using System.Collections.Generic;

namespace KeeperWpf;

[ExportViewModel]
public class MoneyAvailabilityViewModel(KeeperDataModel keeperDataModel) : PropertyChangedBase
{
    public List<DepoTotalVm> Totals { get; private set; } = null!;

    public MoneyAvailabilityVm Parts { get; private set; } = new MoneyAvailabilityVm();

    public void Initialize()
    {
        var allTimePeriod = new Period() { FinishMoment = DateTime.Now };

        var allMine = EvaluateBalance(158, allTimePeriod);
        Parts.AllMine = new MoneyAvailabilityCardViewModel(
           "Все мои средства", 
           "Включая долг, счета на сайтах и т.п.", allMine.EvaluateDetails(keeperDataModel, DateTime.Now));

        var cash = EvaluateBalance(160, allTimePeriod);
        Parts.Cash = new MoneyAvailabilityCardViewModel(
            "Наличные", "", cash.EvaluateDetails(keeperDataModel, DateTime.Now),
            Parts.AllMine.Balance.TotalInUsd);

        // счета и карточки во всех валютах
        var accountsAndCards = EvaluateBalance(161, allTimePeriod);
        // это нал + счета и карточки во всех валютах
        var cashAndAccounts = cash.GetSum(accountsAndCards);
        Parts.CashAndAccounts = new MoneyAvailabilityCardViewModel(
          "Наличные, карты и счета",
          "Для крупных сумм в валюте может потребоваться предзаказ для снятия",
          cashAndAccounts.EvaluateDetails(keeperDataModel, DateTime.Now),
          Parts.AllMine.Balance.TotalInUsd);

        // только счета и карточки в BYN
        var bynAccounts = new Balance(CurrencyCode.BYN, accountsAndCards.Currencies[CurrencyCode.BYN]);
        // это нал + счета и карточки в BYN
        var cashAndBynAccounts = cash.GetSum(bynAccounts);
        Parts.CashAndBynAccounts = new MoneyAvailabilityCardViewModel(
          "Наличные во всех валютах, карты и счета в BYN",  "",
          cashAndBynAccounts.EvaluateDetails(keeperDataModel, DateTime.Now),
          Parts.AllMine.Balance.TotalInUsd);


        var deposits = EvaluateBalance(166, allTimePeriod); // мои депозиты
        Parts.OpenDeposits = new MoneyAvailabilityCardViewModel(
            "Действующие депозиты", 
            "На данный момент все депозиты безотзывные, есть пару старинных отзывных закладок, " +
            "но и по ним при расторжении потеря процентов", 
            deposits.EvaluateDetails(keeperDataModel, DateTime.Now), 
            Parts.AllMine.Balance.TotalInUsd);
      
    }

    private Balance EvaluateBalance(int folderId, Period period)
    {
        var folder = keeperDataModel.AcMoDict[folderId];
        var calc = new TrafficOfAccountBranchCalculator(keeperDataModel, folder, period);
        return calc.Evaluate();
    }
}
