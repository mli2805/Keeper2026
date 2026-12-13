namespace KeeperWpf;

/// <summary>
/// Interaction logic for OpenDepositsView.xaml
/// </summary>
public partial class OpenDepositsView
{
    public OpenDepositsView()
    {
        InitializeComponent();

        // Окно подбирает размер под 0-й таб при открытии,
        // и после первой отрисовки SizeToContent переключается в Manual, так что размер фиксируется.
        // При переходе на 1-й таб форма больше не сжимается
        ContentRendered += (_, _) => SizeToContent = System.Windows.SizeToContent.Manual;
    }
}
