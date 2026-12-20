using Caliburn.Micro;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace KeeperWpf;

[ExportViewModel]
public class ApartmentBillViewModel(PathFinder pathFinder) : Screen
{
    public OneBillViewModel CurrentBill { get; set; } = new OneBillViewModel();

    public BindableCollection<string> Periods { get; } = new();
    private string _selectedPeriod = null!;
    public string SelectedPeriod
    {
        get => _selectedPeriod;
        set
        {
            if (_selectedPeriod == value) return;
            _selectedPeriod = value;
            SelectBill(value);
            NotifyOfPropertyChange(nameof(SelectedPeriod));
            NotifyOfPropertyChange(nameof(CanPreviousBill));
            NotifyOfPropertyChange(nameof(CanNextBill));
        }
    }

    protected override void OnViewLoaded(object view)
    {
        DisplayName = "Просмотр квитанции";
    }

    public void Initialize()
    {
        var folder = pathFinder.GetBillsFolder();
        var files = Directory.GetFiles(folder, "*.json");
        if (files == null || files.Length == 0)
            return;
        Periods.Clear();
        foreach (var file in files)
        {
            var period = Path.GetFileNameWithoutExtension(file);
            Periods.Add(period);
        }
        _selectedPeriod = Periods.First();

        ApartmentBill apartmentBill =
            JsonConvert.DeserializeObject<ApartmentBill>(File.ReadAllText(files.First()))!;
        CurrentBill.Initialize(apartmentBill);
    }

    public void SelectBill(string period)
    {
        var folder = pathFinder.GetBillsFolder();
        var filePath = Path.Combine(folder, period + ".json");
        if (!File.Exists(filePath))
            return;
        ApartmentBill apartmentBill =
            JsonConvert.DeserializeObject<ApartmentBill>(File.ReadAllText(filePath))!;
        CurrentBill.Initialize(apartmentBill);
    }

    public bool CanPreviousBill => Periods.IndexOf(_selectedPeriod) > 0;
    public bool CanNextBill => Periods.IndexOf(_selectedPeriod) < Periods.Count - 1;
    public void PreviousBill()
    {
        var index = Periods.IndexOf(_selectedPeriod);
        if (index > 0)
            SelectedPeriod = Periods[index - 1];
    }

    public void NextBill()
    {
        var index = Periods.IndexOf(_selectedPeriod);
        if (index < Periods.Count - 1)
            SelectedPeriod = Periods[index + 1];
    }


    public async Task Close()
    {
        await TryCloseAsync();
    }



    private BillMonthDocument Deserialize(string json, DateTime period)
    {
        var document = JsonConvert.DeserializeObject<BillMonthDocument>(json)
            ?? throw new InvalidDataException("Пустой файл месячного счета.");
        if (document.Rows is not null)
            document = document with
            {
                SourceFile = document.SourceFile,
                Rows = document.Rows.Select(row => row is null ? row! : row with
                {
                    Period = row.Period == default ? document.Period : row.Period,
                    SourceFile = string.Empty
                }).ToArray()
            };
        if (document.Period != period)
            throw new InvalidDataException("Период файла не совпадает с выбранным месяцем.");
        return document;
    }

    private ApartmentBill Convert(BillMonthDocument bill)
    {
        var apartmentBill = new ApartmentBill
        {
            Header = new ApartmentBillHeader
            {
                Address = bill.Address ?? string.Empty,
                AccountNumber = bill.AccountNumber ?? string.Empty,
                Period = bill.Period,
                SourceFile = bill.SourceFile ?? string.Empty
            },
            Rows = bill.Rows?.Select(row => new ApartmentBillRow
            {
                ServiceName = row.ServiceName,
                Unit = row.Unit,
                Volume = row.Volume,
                Tariff = row.Tariff,
                Charged = row.Charged ?? 0,
                Recalculation = row.Recalculation,
                Total = row.Total ?? 0
            }).ToList() ?? new List<ApartmentBillRow>(),
            Footer = new ApartmentBillFooter
            {
                TotalAccrued = bill.Footer?.TotalAccrued ?? 0,
                Carryover = bill.Footer?.Carryover ?? 0,
                Penalty = bill.Footer?.Penalty ?? 0,
                LandTax = bill.Footer?.LandTax ?? 0,
                TotalDue = bill.Footer?.TotalDue ?? 0
            }
        };
        return apartmentBill;
    }
}
