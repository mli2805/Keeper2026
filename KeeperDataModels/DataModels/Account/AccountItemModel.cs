namespace KeeperDataModels;

public class AccountItemModel : TreeViewItemModel
{
    public int ChildNumber { get; set; } // какой по счету ребенок у родителя

    //public string Img => this.GetIconPath();
    public bool IsFolder { get; set; }

    public BankAccountModel? BankAccount { get; set; }
    public bool IsBankAccount => BankAccount != null;

    public bool IsDeposit => BankAccount != null && BankAccount.Deposit != null;
    public bool IsCard => BankAccount != null && BankAccount.PayCard != null; // in XAML

    // my accounts do not use associations
    public int AssociatedIncomeId { get; set; } // for counterparty
    public int AssociatedExpenseId { get; set; } // for counterparty
    public int AssociatedExternalId { get; set; } // for category
    public int AssociatedTagId { get; set; } // for counterparty or category
    public int MCC { get; set; } // for counterparty

    public string ShortName { get; set; } = string.Empty;
    public string ButtonName { get; set; } = string.Empty; // face of shortcut button (if exists)
    public string Comment { get; set; } = string.Empty;

    public override string ToString() => Name;

    public string? ToolTip => GetToolTip();
    public bool IsTooltipEnabled => !string.IsNullOrEmpty(ToolTip);
    private string? GetToolTip()
    {
        if (!IsCard) return !string.IsNullOrEmpty(Comment) ? Comment : null;

        var result = BankAccount!.PayCard!.CardNumber;
        if (!string.IsNullOrEmpty(Comment)) result += Environment.NewLine + Comment;
        return result;
    }

    public AccountItemModel(int id, string name, TreeViewItemModel? parent) : base(id, name, parent)
    {
    }
}