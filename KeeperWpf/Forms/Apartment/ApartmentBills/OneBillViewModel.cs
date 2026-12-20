using Caliburn.Micro;

namespace KeeperWpf;

public class OneBillViewModel : PropertyChangedBase
{
    public ApartmentBill Bill { get; private set; } = null!;

    public void Initialize(ApartmentBill bill)
    {
        Bill = bill;
        NotifyOfPropertyChange(nameof(Bill));
    }
}
