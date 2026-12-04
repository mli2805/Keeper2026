using System;
using System.Diagnostics;
using System.Linq;

namespace KeeperWpf;

public static class DepositReportModelExt
{
    public static void SummarizeFacts(this DepositReportModel model, KeeperDataModel dataModel)
    {
        foreach (var reportLine in model.Traffic.Where(t => t.Type == DepositOperationType.Contribution))
        {
            model.Contribution.AddBalance(reportLine.Income);
            model.ContributionUsd += dataModel.BalanceInUsd(reportLine.Date, reportLine.Income);
        }

        foreach (var reportLine in model.Traffic.Where(t => t.Type == DepositOperationType.Revenue))
        {
            model.Revenue.AddBalance(reportLine.Income);
            model.RevenueUsd += dataModel.BalanceInUsd(reportLine.Date, reportLine.Income);
        }

        foreach (var reportLine in model.Traffic.Where(t => t.Type == DepositOperationType.Consumption))
        {
            model.Сonsumption.AddBalance(reportLine.Outcome);
            model.ConsumptionUsd += dataModel.BalanceInUsd(reportLine.Date, reportLine.Outcome);
        }

        model.DevaluationUsd = dataModel.BalanceInUsd(DateTime.Today.GetEndOfDate(), model.Balance)
                               - model.ContributionUsd - model.RevenueUsd + model.ConsumptionUsd;
        model.FinResultUsd = model.RevenueUsd + model.DevaluationUsd;
    }

    public static void Foresee(this DepositReportModel model, KeeperDataModel dataModel)
    {
        ForeseeRate(model, dataModel);
        ForeseeRevenue(model, dataModel);

        model.BalanceAtEndUsd = model.IsInUsd
            ? model.Balance.Currencies[CurrencyCode.USD]
            : model.Balance.Currencies[model.BankAccount.MainCurrency]
              / (decimal)model.RateForecast.Value;
        model.ForecastUsd = model.BalanceAtEndUsd + model.MoreRevenueUsd - model.ContributionUsd + model.ConsumptionUsd;

        var procent = model.ForecastUsd / model.ContributionUsd * 100;
        var yearProcent = procent / (model.BankAccount.FinishDate - model.BankAccount.StartDate).Days * 365;
        model.Forecast2 = $"( {procent:0.00}%  ({yearProcent:0.00}% годовых )";
    }

    private static void ForeseeRevenue(DepositReportModel model, KeeperDataModel dataModel)
    {
        var lastRevenue = model.Traffic.LastOrDefault(t => t.Type == DepositOperationType.Revenue);
        var lastRevenueDate = lastRevenue?.Date ?? model.BankAccount.StartDate;

        var depositOffer = dataModel.DepositOffers.First(o => o.Id == model.BankAccount.DepositOfferId);
        model.MoreRevenue = GetRevenueUptoDepoFinish(model.BankAccount, depositOffer, lastRevenueDate,
            model.Balance.Currencies[model.BankAccount.MainCurrency]);
        model.MoreRevenueUsd = model.IsInUsd
            ? model.MoreRevenue
            : model.MoreRevenue / (decimal)((model.RateNow.Value + model.RateForecast.Value) / 2);
    }

    private static decimal GetRevenueUptoDepoFinish
        (BankAccountModel bankAccount, DepositOfferModel depositOffer, DateTime lastReceivedRevenueDate,
        decimal currentAmount)
    {
        DepoCondsModel conditions = depositOffer.CondsList
            .OrderBy(c => c.DateFrom)
            .Last(c => c.DateFrom <= bankAccount.StartDate);

        // бывает, что ставка зависит от суммы - здесь неправильно,
        // т.к. сумма может меняться в течение срока депозита
        // (доп взносы предсказать нельзя, а вот капитализацию процентов можно) - надо исправить.
        // Кроме того, ставка может меняться, причем, если ставка прявязана к СР, то новой строки не будет,
        // надо проверять нет ли новой строки в таблице СР
        // (о изменении ставки по вкладу или СР могут объявить заранее, поэтому проверяем это при прогнозе по вкладу) - надо учесть


        decimal totalInterest = 0;
        while (true)
        {
            var nextRevenueDate = GetNextRevenueDate(bankAccount, depositOffer, lastReceivedRevenueDate);
            var interestForPeriod = GetInterestForPeriod(
                conditions, lastReceivedRevenueDate, nextRevenueDate, currentAmount);
            totalInterest += interestForPeriod;
            if (conditions.IsCapitalized)
                currentAmount += interestForPeriod;
            lastReceivedRevenueDate = nextRevenueDate;

            Debug.WriteLine($"{nextRevenueDate}: + {interestForPeriod:N2} (%%) = {currentAmount:N2}");
            Console.WriteLine($"{nextRevenueDate}: + {interestForPeriod:N2} (%%) = {currentAmount:N2}");

            if (nextRevenueDate == bankAccount.FinishDate) break;
        }

        return totalInterest;
    }

    private static DateTime GetNextRevenueDate
        (BankAccountModel bankAccount, DepositOfferModel depositOffer, DateTime lastReceivedRevenueDate)
    {
        DepoCondsModel conditions = depositOffer.CondsList
            .OrderBy(c => c.DateFrom)
            .Last(c => c.DateFrom <= bankAccount.StartDate);

        if (conditions.EveryStartDay)
            return lastReceivedRevenueDate.AddMonths(1).NotLaterThan(bankAccount.FinishDate);
        if (conditions.EveryFirstDayOfMonth)
            return new DateTime(lastReceivedRevenueDate.Year, lastReceivedRevenueDate.Month, 1)
                .AddMonths(1).NotLaterThan(bankAccount.FinishDate);
        if (conditions.EveryLastDayOfMonth)
            return new DateTime(lastReceivedRevenueDate.Year, lastReceivedRevenueDate.Month, 1)
                .AddMonths(2).AddDays(-1).NotLaterThan(bankAccount.FinishDate);
        if (conditions.EveryNDays)
            return lastReceivedRevenueDate
                .AddDays(conditions.NDays).NotLaterThan(bankAccount.FinishDate);

        throw new InvalidOperationException("Не выбрана дата начисления процентов.");
    }

    private static DateTime NotLaterThan(this DateTime date, DateTime maxDate)
    {
        return date > maxDate ? maxDate : date;
    }

    // за период между начислениями процентов ставка может меняться
    private static decimal GetInterestForPeriod(DepoCondsModel conditions,
        DateTime startDate, DateTime endDate, decimal amount)
    {
        var interestForPeriod = 0.0m;
        for (var date = startDate; date < endDate; date = date.AddDays(1))
        {
            var rate = GetInterestRateForDate(conditions, amount, date);
            var daysInYear = conditions.IsFactDays 
                ? DateTime.IsLeapYear(date.Year) ? 366 : 365
                : 360;
            interestForPeriod += amount * rate / 100 / daysInYear;
        }
        return Math.Round(interestForPeriod, 2);
    }

    private static decimal GetInterestRateForDate(DepoCondsModel conditions, decimal amount, DateTime date)
    {
        var rateLine = conditions.RateLines
            .Where(l => l.AmountFrom <= amount && l.AmountTo >= amount)
            .OrderBy(l => l.DateFrom)
            .LastOrDefault(l => l.DateFrom <= date);
        if (rateLine == null)
            throw new InvalidOperationException($"Не найдена ставка по депозиту на дату {date:dd.MM.yyyy} для суммы {amount:0.00}.");
        return rateLine.Rate;
    }

    // линейная экстраполяция курса доллара на конец срока депозита
    private static void ForeseeRate(DepositReportModel model, KeeperDataModel dataModel)
    {
        if (model.IsInUsd) return;

        if (model.BankAccount.MainCurrency == CurrencyCode.BYN ||
            model.BankAccount.MainCurrency == CurrencyCode.BYR)
        {
            model.RateStart = dataModel.GetRate(model.BankAccount.StartDate, model.BankAccount.MainCurrency)!;
            if (model.BankAccount.StartDate < new DateTime(2016, 7, 1))
                model.RateStart.Value /= 10000;
            model.RateNow = dataModel.GetRate(DateTime.Today, model.BankAccount.MainCurrency)!;
        }
        else
        {
            model.RateStart = dataModel.GetRate(model.BankAccount.StartDate, model.BankAccount.MainCurrency, true)!;
            model.RateNow = dataModel.GetRate(DateTime.Today, model.BankAccount.MainCurrency, true)!;
        }

        model.RateForecast = new OneRate();
        model.RateForecast.Unit = model.RateNow.Unit;
        var k = (model.RateNow.Value - model.RateStart.Value) / (DateTime.Today - model.BankAccount.StartDate).Days;
        if (model.BankAccount.MainCurrency == CurrencyCode.RUB && k < 0) k = 0;
        model.RateForecast.Value = model.RateStart.Value + k * (model.BankAccount.FinishDate - model.BankAccount.StartDate).Days;

        model.RateStr1 = model.BankAccount.MainCurrency == CurrencyCode.RUB
            ? $"Курс $:  {model.RateStart.Value:0.0#} => {model.RateNow.Value:0.0#} => {model.RateForecast.Value:0.0#}"
            : $"Курс $:  {model.RateStart.Value:0.0000} => {model.RateNow.Value:0.0000} => {model.RateForecast.Value:0.0000}";

        var nowDeltaRate = model.RateNow.Value - model.RateStart.Value;
        var nowProcent = nowDeltaRate / model.RateStart.Value * 100;

        var deltaRate = model.RateForecast.Value - model.RateStart.Value;
        var procent = deltaRate / model.RateStart.Value * 100;

        var yearProcent = procent / (model.BankAccount.FinishDate - model.BankAccount.StartDate).Days * 365;
        model.RateStr2 = $"( уже {nowProcent:0.00}%;  к концу {procent:0.00}%  ( {yearProcent:0.00}% годовых )";
    }
}