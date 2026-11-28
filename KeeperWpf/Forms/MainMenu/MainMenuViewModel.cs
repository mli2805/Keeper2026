using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Caliburn.Micro;

namespace KeeperWpf;

[ExportViewModel(ViewModelLifetime.SingleInstance)]
public class MainMenuViewModel(IWindowManager windowManager, PathFinder pathFinder, 
    KeeperDataModel keeperDataModel, ShellPartsBinder shellPartsBinder,
    TransactionsViewModel transactionsViewModel, RatesViewModel ratesViewModel,
    MonthAnalysisViewModel monthAnalysisViewModel, BankOffersViewModel bankOffersViewModel,
    // charts:
    BalancesAndSaldosViewModel balancesAndSaldosViewModel, 
    DepoCurrResultViewModel depoCurrResultViewModel,
    //
    MortgagePaymentsViewModel mortgagePaymentsViewModel, BillsParsingViewModel billsParsingViewModel,
    UtilityMetersViewModel utilityMetersViewModel, HouseholdTransactionsViewModel householdTransactionsViewModel, 
    CarsViewModel carsViewModel,
    OpenDepositsViewModel openDepositsViewModel, CardsAndAccountsViewModel cardsAndAccountsViewModel,
    // trust:
    InvestmentAssetsViewModel investmentAssetsViewModel, AssetRatesViewModel assetRatesViewModel,
    TrustAccountsViewModel trustAccountsViewModel, InvestmentTransactionsViewModel investmentTransactionsViewModel,
    InvestmentAnalysisViewModel investmentAnalysisViewModel,
    //
    BankAccountMemoViewModel bankAccountMemoViewModel, CustomRemindersViewModel customReminderViewModel,
    LargeExpenseThresholdViewModel largeExpenseThresholdViewModel,
    ToDoViewModel toDoViewModel, NotesViewModel notesViewModel,
    ButtonCollectionBuilderViewModel buttonCollectionBuilderViewModel)
    : PropertyChangedBase
{

    #region Exchange icon
    private Visibility _exchangeWaitIconVisibility = Visibility.Collapsed;
    public Visibility ExchangeWaitIconVisibility
    {
        get => _exchangeWaitIconVisibility;
        set
        {
            if (value == _exchangeWaitIconVisibility) return;
            _exchangeWaitIconVisibility = value;
            NotifyOfPropertyChange();
        }
    }

    private Visibility _exchangeIconVisibility = Visibility.Visible;

    public Visibility ExchangeIconVisibility
    {
        get => _exchangeIconVisibility;
        set
        {
            if (value == _exchangeIconVisibility) return;
            _exchangeIconVisibility = value;
            NotifyOfPropertyChange();
        }
    }

    public void SetExchangeIcon()
    {
        ExchangeWaitIconVisibility = Visibility.Collapsed;
        ExchangeIconVisibility = Visibility.Visible;
    }

    #endregion

    #region Accounts With Limit Exceeded
    private int _accountsWithLimitExceededCount;
    public int AccountsWithLimitExceededCount
    {
        get => _accountsWithLimitExceededCount;
        set
        {
            if (value == _accountsWithLimitExceededCount) return;
            _accountsWithLimitExceededCount = value;
            NotifyOfPropertyChange();
            NotifyOfPropertyChange(nameof(AccountsWithLimitExceededBadgeVisibility));
        }
    }

    public Visibility AccountsWithLimitExceededBadgeVisibility =>
        _accountsWithLimitExceededCount > 0 ? Visibility.Visible : Visibility.Collapsed;

    public void SetAccountsWithLimitExceededCount()
    {
        AccountsWithLimitExceededCount = keeperDataModel.AccountsWithLimitExceeded();
    }
    #endregion

    #region Reminders
    private int _triggeredRemindersCount;
    public int TriggeredRemindersCount
    {
        get => _triggeredRemindersCount;
        set
        {
            if (value == _triggeredRemindersCount) return;
            _triggeredRemindersCount = value;
            NotifyOfPropertyChange();
            NotifyOfPropertyChange(nameof(TriggeredRemindersBadgeVisibility));
        }
    }

    public Visibility TriggeredRemindersBadgeVisibility =>
        _triggeredRemindersCount > 0 ? Visibility.Visible : Visibility.Collapsed;

    public void SetRemindersCount()
    {
        TriggeredRemindersCount = keeperDataModel.TriggeredRemindersCount();
    }
    #endregion

    public void Initialize()
    {
        SetAccountsWithLimitExceededCount();
        SetRemindersCount();
    }

    // UserControl должен быть Focusable="True" чтобы шорткаты работали
    public async Task OnPreviewKeyDown(KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.O:
                await ShowTransactionsForm();
                break;
            case Key.C:
                await ShowRatesForm();
                break;
            case Key.A:
                await ShowMonthAnalysisForm();
                break;
            case Key.B:
                await ShowDepositOffersForm();
                break;
            case Key.D:
                await ShowDepositsForm();
                break;
            case Key.P:
                await ShowPayCardsForm();
                break;
            case Key.S:
                await SaveDataModelInBackupFiles();
                break;
            case Key.E:
                break;
        }
        // to prevent beeping on Enter key
        if (e.Key == Key.Enter)
            e.Handled = true;
    }

    public async Task ShowTransactionsForm()
    {
        try
        {
            transactionsViewModel.Initialize();

            // после добавления переносов в поле комента стала криво рассчитывать отрисовку
            // поэтому говорим диспетчеру, что когда он будет абсолютно свободен (т.е. отрисует форму)
            // надо изменить ширину формы -  это заставит wpf перерисовать форму, на этот раз правильно
            await Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new System.Action(() =>
            {
                transactionsViewModel.Width -= 1;
            }));
            await windowManager.ShowDialogAsync(transactionsViewModel);
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message);
            return;
        }

        if (transactionsViewModel.Model.IsCollectionChanged)
        {
            shellPartsBinder.JustToForceBalanceRecalculation = DateTime.Now;
            await bankAccountMemoViewModel.Initialize(); // вот здесь считаются остатки и обороты по счетам
            SetAccountsWithLimitExceededCount();
            await SaveDataModelInBackupFiles();
        }
    }

    public async Task ShowRatesForm()
    {
        await ratesViewModel.Initialize();
        await windowManager.ShowDialogAsync(ratesViewModel);

        //_shellPartsBinder.JustToForceBalanceRecalculation = DateTime.Now;
        await SaveDataModelInBackupFiles();
    }

    public async Task ShowMonthAnalysisForm()
    {
        monthAnalysisViewModel.Initialize();
        await windowManager.ShowDialogAsync(monthAnalysisViewModel);
    }

    public async Task ShowDepositOffersForm()
    {
        bankOffersViewModel.Initialize();
        await windowManager.ShowDialogAsync(bankOffersViewModel);
    }

    public async Task ShowBalancesAndSaldosChart()
    {
        balancesAndSaldosViewModel.Initialize(keeperDataModel);
        await windowManager.ShowWindowAsync(balancesAndSaldosViewModel);
    }

    public async Task ShowExpensesChart()
    {
        // некоторые формы c OxyPlot (например, balancesAndSaldosViewModel) стабильно работают и в single instance режиме,
        // а эта, даже без CanCloseAsync не всегда открывается во второй раз, не знаю почему.
        var vm = IoC.Get<ExpenseByCategoriesViewModel>();
        vm.Initialize();
        await windowManager.ShowDialogAsync(vm);
    }

    public async Task ShowDepoPlusCurrenciesChart()
    {
        depoCurrResultViewModel.Initialize();
        await windowManager.ShowDialogAsync(depoCurrResultViewModel);
    }

    public async Task ShowSalaryForm()
    {
        // наличие OxyPlot и CanCloseAsync в SalaryViewModel делает невозможным повторное открытие формы, не знаю почему.
        // CanCloseAsync нужен чтобы сохранять изменения при закрытии формы.
        // Поэтому для SalaryViewModel мы будем каждый раз создавать новый экземпляр.
        var vm = IoC.Get<SalaryViewModel>();
        vm.Initialize();
        await windowManager.ShowDialogAsync(vm);
    }

    public async Task ShowMortgagePaymentsForm()
    {
        mortgagePaymentsViewModel.Initialize();
        await windowManager.ShowDialogAsync(mortgagePaymentsViewModel);
    }

    public async Task ShowHouseholdPaymentsForm()
    {
        var vm = IoC.Get<HouseholdPaymentsViewModel>();
        vm.Initialize();
        await windowManager.ShowDialogAsync(vm);
    }

    public async Task ShowHouseholdBillsForm()
    {
        var vm = IoC.Get<HouseholdBillsViewModel>();
        //vm.Initialize();
        await windowManager.ShowDialogAsync(vm);
    }

    public async Task ShowUtilityMetersForm()
    {
        await windowManager.ShowDialogAsync(utilityMetersViewModel);
    }

    public async Task ShowBillsParsingForm()
    {
        await windowManager.ShowDialogAsync(billsParsingViewModel);
    }

    public async Task ShowHouseholdTransactionsForm()
    {
        householdTransactionsViewModel.Initialize();
        await windowManager.ShowDialogAsync(householdTransactionsViewModel);
    }

    public async Task ShowCarForm()
    {
        carsViewModel.Initialize();
        await windowManager.ShowDialogAsync(carsViewModel);
    }

    public async Task ShowDepositsForm()
    {
        openDepositsViewModel.Initialize();
        await windowManager.ShowWindowAsync(openDepositsViewModel);
    }

    public async Task ShowPayCardsForm()
    {
        cardsAndAccountsViewModel.Initialize();
        await windowManager.ShowDialogAsync(cardsAndAccountsViewModel);
    }

    #region Investments
    public async Task ShowTrustAccountsForm()
    {
        trustAccountsViewModel.Initialize();
        await windowManager.ShowWindowAsync(trustAccountsViewModel);
    }

    public async Task ShowInvestmentAssetsForm()
    {
        investmentAssetsViewModel.Initialize();
        await windowManager.ShowWindowAsync(investmentAssetsViewModel);
    }

    public async Task ShowAssetRatesForm()
    {
        assetRatesViewModel.Initialize();
        await windowManager.ShowWindowAsync(assetRatesViewModel);
    }

    public async Task ShowInvestmentTransactionsForm()
    {
        investmentTransactionsViewModel.Initialize();
        await windowManager.ShowWindowAsync(investmentTransactionsViewModel);
        shellPartsBinder.JustToForceBalanceRecalculation = DateTime.Now;
        await SaveDataModelInBackupFiles();
    }

    public async Task ShowInvestmentAnalysisForm()
    {
        investmentAnalysisViewModel.Initialize();
        await windowManager.ShowWindowAsync(investmentAnalysisViewModel);
    }
    #endregion

    public async Task ShowBankAccountMemoForm()
    {
        // перед входом в форму пересобираем список карт (могли добавить, перенести в закрытие)
        // и считаем остатки/обороты по карточкам (могли зачислить/списать ср-ва)
        await bankAccountMemoViewModel.Initialize(); 

        await windowManager.ShowDialogAsync(bankAccountMemoViewModel);
        // вышли
        // в этой форме мы не могли изменить остатки/обороты по карточкам,
        // можно не пересчитывать остатки/обороты, только лимиты могли измениться
        SetAccountsWithLimitExceededCount();
    }

    public async Task ShowCustomReminderForm()
    {
        customReminderViewModel.Initialize();
        await windowManager.ShowDialogAsync(customReminderViewModel);
        SetRemindersCount();
    }

    public async Task ShowToDoCountryHouseForm()
    {
        toDoViewModel.Initialize(TodoCategory.CountryHouse);
        await windowManager.ShowDialogAsync(toDoViewModel);
    }

    public async Task ShowToDoCommonForm()
    {
        toDoViewModel.Initialize(TodoCategory.Common);
        await windowManager.ShowDialogAsync(toDoViewModel);
    }

    public async Task ShowNotesForm()
    {
        await windowManager.ShowDialogAsync(notesViewModel);
    }

    public async Task ShowLargeExpenseThreholdsForm()
    {
        await windowManager.ShowDialogAsync(largeExpenseThresholdViewModel);
    }

    public async Task ShowButtonCollectionBuilder()
    {
        buttonCollectionBuilderViewModel.Initialize();
        await windowManager.ShowDialogAsync(buttonCollectionBuilderViewModel);
    }

    public async Task SaveDataModelInBackupFiles()
    {
        shellPartsBinder.FooterVisibility = Visibility.Visible;
        try
        {
            var jsonBackupFolder = pathFinder.GetModelJsonBackupFolder();
            var exception = await keeperDataModel.SaveToJsonFiles(jsonBackupFolder);
            if (exception != null)
            {
                MessageBox.Show("Ошибка при сохранении резервной копии в JSON файлы: " + exception.Message);
                return;
            }

            var zipException = await BackupZipper.ZipFiles(jsonBackupFolder, "*.json");
            if (zipException != null)
            {
                MessageBox.Show("Ошибка при архивировании JSON файлов резервной копии: " + zipException.Message);
                return;
            }

            var deleteException = await BackupZipper.DeleteFiles(jsonBackupFolder, "*.json");
            if (deleteException != null)
            {
                MessageBox.Show("Ошибка при удалении JSON файлов резервной копии: " + deleteException.Message);
            }
        }
        finally
        {
            shellPartsBinder.FooterVisibility = Visibility.Hidden;
        }
    }

    //public async Task SaveDomainInBackupFiles()
    //{
    //    shellPartsBinder.FooterVisibility = Visibility.Visible;
    //    try
    //    {
    //        var keeperDomainModel = keeperDataModel.FromModel();
    //        var jsonBackupFolder = pathFinder.GetJsonBackupFolder();
    //        var exception = await keeperDomainModel.SaveToJsonFiles(jsonBackupFolder);
    //        if (exception != null)
    //        {
    //            MessageBox.Show("Ошибка при сохранении резервной копии в JSON файлы: " + exception.Message);
    //            return;
    //        }

    //        var zipException = await BackupZipper.ZipFiles(jsonBackupFolder, "*.json");
    //        if (zipException != null)
    //        {
    //            MessageBox.Show("Ошибка при архивировании JSON файлов резервной копии: " + zipException.Message);
    //            return;
    //        }

    //        var deleteException = await BackupZipper.DeleteFiles(jsonBackupFolder, "*.json");
    //        if (deleteException != null)
    //        {
    //            MessageBox.Show("Ошибка при удалении JSON файлов резервной копии: " + deleteException.Message);
    //        }
    //    }
    //    finally
    //    {
    //        shellPartsBinder.FooterVisibility = Visibility.Hidden;
    //    }
    //}

    public void Calculator()
    {
        System.Diagnostics.Process.Start("calc");
    }
}
