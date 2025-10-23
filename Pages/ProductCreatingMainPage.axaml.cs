using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Mozaika.Model.Database;
using Mozaika.Service;

namespace Mozaika;

public partial class ProductCreatingMainPage : UserControl
{
    public ProductCreatingMainPage(Product product)
    {
        InitializeComponent();
        ProductTypeCb.ItemsSource = DbService.GetProductTypes();
        if (product == null) return;

        NameTb.Text = product.Name;
        ProductTypeCb.SelectedIndex = product.ProductTypeId;
        WidthNum.Value = product.Width;
    }
}