using System.Collections.ObjectModel;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Windows.Media;
using KeeperDomain;
using KeeperModels;

namespace KeeperInfrastructure;

internal sealed class KeeperDataModelJsonSerialization
{
    internal static readonly PropertyInfo[] CollectionProperties = typeof(KeeperDataModel).GetProperties()
        .Where(p => p.Name != nameof(KeeperDataModel.AccountsTree) && p.PropertyType.IsGenericType &&
                    (p.PropertyType.GetGenericTypeDefinition() == typeof(List<>) ||
                     p.PropertyType.GetGenericTypeDefinition() == typeof(Dictionary<,>)))
        .OrderBy(p => LoadOrder(p.Name))
        .ThenBy(p => p.Name)
        .ToArray();

    private readonly KeeperDataModel _model;
    private readonly Dictionary<AccountItemModel, int?> _parentIds = new();
    private Dictionary<int, TrustAccount> _trustAccounts = new();
    private Dictionary<int, TrustAssetModel> _assets = new();

    internal JsonSerializerOptions Options { get; }

    internal KeeperDataModelJsonSerialization(KeeperDataModel model)
    {
        _model = model;
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(ConfigureContract);
        Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            TypeInfoResolver = resolver
        };
    }

    private static int LoadOrder(string name) => name switch
    {
        nameof(KeeperDataModel.AcMoDict) => 0,
        nameof(KeeperDataModel.TrustAccounts) => 1,
        nameof(KeeperDataModel.InvestmentAssets) => 2,
        nameof(KeeperDataModel.Transactions) => 3,
        _ => 4
    };

    internal void CollectionLoaded(string name)
    {
        switch (name)
        {
            case nameof(KeeperDataModel.AcMoDict):
                ValidateKeys(_model.AcMoDict, a => a.Id);
                RestoreAccountsTree();
                break;
            case nameof(KeeperDataModel.TrustAccounts):
                _trustAccounts = Index(_model.TrustAccounts, a => a.Id);
                break;
            case nameof(KeeperDataModel.InvestmentAssets):
                _assets = Index(_model.InvestmentAssets, a => a.Id);
                break;
            case nameof(KeeperDataModel.Transactions):
                ValidateKeys(_model.Transactions, t => t.Id);
                break;
        }
    }

    internal void ValidateForSave()
    {
        foreach (var property in CollectionProperties)
        {
            if (property.GetValue(_model) == null)
                throw new JsonException($"Collection '{property.Name}' must not be null.");
        }

        ValidateKeys(_model.AcMoDict, a => a.Id);
        ValidateKeys(_model.Transactions, t => t.Id);
        _trustAccounts = Index(_model.TrustAccounts, a => a.Id);
        _assets = Index(_model.InvestmentAssets, a => a.Id);
        foreach (var account in _model.AcMoDict.Values)
            _parentIds.Add(account, account.Parent?.Id);
        ValidateParents();
    }

    private void ConfigureContract(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object ||
            (typeInfo.Type.Namespace != "KeeperModels" && typeInfo.Type.Namespace != "KeeperDomain"))
            return;

        for (var i = typeInfo.Properties.Count - 1; i >= 0; i--)
        {
            var property = typeInfo.Properties[i];
            if (property.Set == null || property.Name is "IsNotifying" or "IsSelected" ||
                typeof(Brush).IsAssignableFrom(property.PropertyType) ||
                (typeInfo.Type == typeof(AccountItemModel) && property.Name == nameof(TreeViewItemModel.Parent)) ||
                (typeInfo.Type == typeof(BankAccountMemoModel) &&
                 property.Name is nameof(BankAccountMemoModel.CurrentBalance) or nameof(BankAccountMemoModel.CurrentMonthPayments)) ||
                (typeInfo.Type == typeof(TrustTranModel) && property.Name == nameof(TrustTranModel.Rate)))
            {
                typeInfo.Properties.RemoveAt(i);
                continue;
            }

            if (property.PropertyType == typeof(AccountItemModel))
            {
                property.CustomConverter = AccountReference();
                property.Name += "Id";
            }
            else if (property.PropertyType == typeof(List<AccountItemModel>))
            {
                property.CustomConverter = new ReferenceListConverter<AccountItemModel>(AccountReference());
                property.Name = property.Name == nameof(TransactionModel.Tags) ? "TagIds" : "AccountIds";
            }
            else if (property.PropertyType == typeof(TransactionModel))
            {
                property.CustomConverter = new ReferenceConverter<TransactionModel>(t => t.Id, () => _model.Transactions);
                property.Name += "Id";
            }
            else if (property.PropertyType == typeof(TrustAccount))
            {
                property.CustomConverter = new ReferenceConverter<TrustAccount>(a => a.Id, () => _trustAccounts);
                property.Name += "Id";
            }
            else if (property.PropertyType == typeof(TrustAssetModel))
            {
                property.CustomConverter = new ReferenceConverter<TrustAssetModel>(a => a.Id, () => _assets);
                property.Name += "Id";
            }
        }

        if (typeInfo.Type == typeof(AccountItemModel))
        {
            typeInfo.CreateObject = () => new AccountItemModel(0, string.Empty, null);
            var parentId = typeInfo.CreateJsonPropertyInfo(typeof(int?), "ParentId");
            parentId.Get = account => ((AccountItemModel)account).Parent?.Id;
            parentId.Set = (account, value) => _parentIds[(AccountItemModel)account] = (int?)value;
            parentId.IsRequired = true;
            typeInfo.Properties.Add(parentId);
        }
    }

    private ReferenceConverter<AccountItemModel> AccountReference() => new(a => a.Id, () => _model.AcMoDict);

    private static Dictionary<int, T> Index<T>(IEnumerable<T> values, Func<T, int> getId) where T : class
    {
        var result = new Dictionary<int, T>();
        foreach (var value in values)
        {
            if (value == null || !result.TryAdd(getId(value), value))
                throw new JsonException($"Null or duplicate entry in '{typeof(T).Name}' collection.");
        }
        return result;
    }

    private static void ValidateKeys<T>(Dictionary<int, T> values, Func<T, int> getId) where T : class
    {
        foreach (var (id, value) in values)
        {
            if (value == null || id != getId(value))
                throw new JsonException($"Invalid key '{id}' in '{typeof(T).Name}' dictionary.");
        }
    }

    private void ValidateParents()
    {
        var validated = new HashSet<int>();
        foreach (var account in _model.AcMoDict.Values)
        {
            var path = new HashSet<int>();
            var current = account;
            while (!validated.Contains(current.Id))
            {
                if (!path.Add(current.Id))
                    throw new JsonException($"Cycle in account hierarchy at account '{current.Id}'.");
                if (!_parentIds.TryGetValue(current, out var parentId))
                    throw new JsonException($"Missing ParentId for account '{current.Id}'.");
                if (parentId == null)
                    break;
                if (!_model.AcMoDict.TryGetValue(parentId.Value, out current!))
                    throw new JsonException($"Unknown parent account '{parentId}'.");
            }
            validated.UnionWith(path);
        }
    }

    private void RestoreAccountsTree()
    {
        ValidateParents();
        var roots = new ObservableCollection<AccountItemModel>();
        foreach (var account in _model.AcMoDict.Values.OrderBy(a => a.ChildNumber))
        {
            var parentId = _parentIds[account];
            if (parentId == null)
            {
                roots.Add(account);
            }
            else
            {
                var parent = _model.AcMoDict[parentId.Value];
                account.Parent = parent;
                parent.Children.Add(account);
            }
        }
        _model.AccountsTree = roots;
    }

    private sealed class ReferenceConverter<T>(Func<T, int> getId, Func<Dictionary<int, T>> getIndex)
        : JsonConverter<T> where T : class
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.Number || !reader.TryGetInt32(out var id))
                throw new JsonException($"Expected an integer ID for '{typeof(T).Name}'.");
            return Resolve(id);
        }

        private T Resolve(int id)
        {
            if (!getIndex().TryGetValue(id, out var value))
                throw new JsonException($"Unknown '{typeof(T).Name}' reference '{id}'.");
            return value;
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            var id = getId(value);
            Resolve(id);
            writer.WriteNumberValue(id);
        }
    }

    private sealed class ReferenceListConverter<T>(ReferenceConverter<T> referenceConverter)
        : JsonConverter<List<T>> where T : class
    {
        public override List<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartArray)
                throw new JsonException($"Expected an array of '{typeof(T).Name}' IDs.");
            var result = new List<T>();
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                    return result;
                result.Add(referenceConverter.Read(ref reader, typeof(T), options));
            }
            throw new JsonException("Unexpected end of reference array.");
        }

        public override void Write(Utf8JsonWriter writer, List<T> value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            foreach (var item in value)
            {
                if (item == null)
                    throw new JsonException($"Null entry in '{typeof(T).Name}' reference array.");
                referenceConverter.Write(writer, item, options);
            }
            writer.WriteEndArray();
        }
    }
}
