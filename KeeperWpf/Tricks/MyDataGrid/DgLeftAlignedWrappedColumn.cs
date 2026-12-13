using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace KeeperWpf;

// по умолчанию переносит текст, но можно отключить через свойство TextWrapping
public class DgLeftAlignedWrappedColumn : DataGridTextColumn
{
    public DgLeftAlignedWrappedColumn()
    {
        HeaderStyle = new Style(typeof(DataGridColumnHeader))
        {
            Setters =
            {
                new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Left),
                new Setter(TextBlock.PaddingProperty, new Thickness(5, 0, 0, 0)),
            }
        };
        ElementStyle = CreateElementStyle(TextWrapping.Wrap);
    }

    public TextWrapping TextWrapping
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            ElementStyle = CreateElementStyle(value);
        }
    } = TextWrapping.Wrap;

    private static Style CreateElementStyle(TextWrapping textWrapping)
    {
        return new Style(typeof(TextBlock))
        {
            Setters =
            {
                new Setter(TextBlock.TextWrappingProperty, textWrapping),
                new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Left),
                new Setter(TextBlock.PaddingProperty, new Thickness(5, 0, 0, 0)),
                new Setter(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center)
            }
        };
    }
}