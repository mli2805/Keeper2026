namespace KeeperDataModels;

public class ButtonCollectionModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public List<AccountItemModel> AccountModels { get; set; } = new List<AccountItemModel>();

    public override string ToString()
    {
        return Name;
    }

    public Dictionary<string, int> ToButtonsDictionary()
    {
        return AccountModels.ToDictionary(account => account.ButtonName, account => account.Id);
    }
}