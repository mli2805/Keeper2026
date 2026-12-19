using Caliburn.Micro;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace KeeperWpf;

[ExportViewModel]
public class UtilityMeterTabViewModel() : PropertyChangedBase
{
    public ObservableCollection<UtilityMeterPayment> Rows { get; set; } = 
        new ObservableCollection<UtilityMeterPayment>();

    public void InitializeRows(List<UtilityMeterPayment> payments)
    {
        Rows.Clear();
        foreach (var payment in payments)
            Rows.Add(payment);
    }

   
}
