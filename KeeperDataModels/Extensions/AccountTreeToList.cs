namespace KeeperDataModels;

// теперь это нужно только после drag'n'drop
// чтобы актуализировать порядковый номер дочернего счета в списке детей у родителя
public static class AccountTreeToList
{
    public static List<AccountItemModel> FlattenAccountTree(this KeeperDataModel dataModel)
    {
        var cN = 0;
        return dataModel.AccountsTree.SelectMany(a => FlattenBranch(a, ++cN)).ToList();
    }

    private static List<AccountItemModel> FlattenBranch(AccountItemModel accountItemModel, int childNumber)
    {
        accountItemModel.ChildNumber = childNumber;
        var result = new List<AccountItemModel> { accountItemModel };

        var cN = 0;
        foreach (var child in accountItemModel.Children)
        {
            result.AddRange(FlattenBranch((AccountItemModel)child, ++cN));
        }
        return result;
    }
}