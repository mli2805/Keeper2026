using System.Windows;
using System.Windows.Media;

namespace KeeperWpf;
/// <summary>
/// Interaction logic for MoneyAvailabilityCardView.xaml
/// </summary>
public partial class MoneyAvailabilityCardView
{
    public static readonly DependencyProperty CardBackgroundProperty = DependencyProperty.Register(
        nameof(CardBackground), typeof(Brush), typeof(MoneyAvailabilityCardView),
        new PropertyMetadata(Brushes.Transparent));

    public Brush CardBackground
    {
        get => (Brush)GetValue(CardBackgroundProperty);
        set => SetValue(CardBackgroundProperty, value);
    }

    public MoneyAvailabilityCardView()
    {
        InitializeComponent();
    }
}
