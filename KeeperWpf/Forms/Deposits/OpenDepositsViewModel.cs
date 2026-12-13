using System;
using System.Collections.Generic;
using System.Linq;
using Caliburn.Micro;

namespace KeeperWpf;

[ExportViewModel]
public class OpenDepositsViewModel(
    KeeperDataModel keeperDataModel, MoneyAvailabilityViewModel moneyAvailabilityViewModel) : Screen
{
    public List<OpenDepositVm> Rows { get; private set; } = null!;
    public MoneyAvailabilityViewModel MoneyAvailabilityViewModel { get; } = moneyAvailabilityViewModel;

    protected override void OnViewLoaded(object view)
    {
        DisplayName = "Действующие депозиты";
    }

    public void Initialize()
    {
        Rows = keeperDataModel.GetOpenDepositsOrderedByFinishDate().Select(Convert).ToList();
        MoneyAvailabilityViewModel.Initialize();
    }

    private OpenDepositVm Convert(AccountItemModel accountItemModel)
    {
        var depoOffer = keeperDataModel.DepositOffers
            .First(o => o.Id == accountItemModel.BankAccount!.DepositOfferId);
        var calc = new TrafficOfAccountCalculator(keeperDataModel, accountItemModel,
            new Period(accountItemModel.BankAccount!.StartDate, DateTime.Now));
        var isAddOpen = IsAddOpen(accountItemModel.BankAccount, depoOffer, out var addLimitStr);
        var rate = depoOffer.GetCurrentRate(accountItemModel.BankAccount.StartDate, out string formula);
        return new OpenDepositVm()
        {
            Id = accountItemModel.Id,
            BankName = depoOffer.Bank.Name,
            MainCurrency = depoOffer.MainCurrency,
            DepoName = accountItemModel.Name,
            RateType = depoOffer.RateType,
            Rate = Math.Round(rate, 2),
            RateFormula = formula,
            AdditionsStr = addLimitStr,
            IsAddOpen = isAddOpen,
            StartDate = accountItemModel.BankAccount.StartDate,
            FinishDate = accountItemModel.BankAccount.FinishDate,
            Balance = calc.EvaluateBalance(),
        };
    }

    private bool IsAddOpen(BankAccountModel bankAccountModel, DepositOfferModel depositOffer, out string addLimitString)
    {
        if (bankAccountModel.Deposit!.IsAdditionsBanned) // по условия можно, но банк закрыл досрочно
        {
            addLimitString = "банк закрыл досрочно";
            return false;
        }

        if (!depositOffer.IsAddLimited)  // допы не ограничены (карточка, тек счет)
        {
            addLimitString = "без ограничений";
            return true;
        }

        if (depositOffer.AddLimitInDays == 0) // допы не были предусмотренны вообще
        {
            addLimitString = "не предусмотрены";
            return false;
        }

        // допы ограничены по сроку
        var addLimit = bankAccountModel.StartDate.AddDays(depositOffer.AddLimitInDays);
        if (addLimit > DateTime.Today)  // срок еще не вышел
        {
            addLimitString = $"открыты до {addLimit:dd/MM/yyyy}";
            return true;
        }

        // срок истек
        addLimitString = $"закрыты с {addLimit:dd/MM/yyyy}";
        return false;
    }

}
