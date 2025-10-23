using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Mozaika.Model.Database;
using Mozaika.Service;
using System.Linq;

namespace Mozaika;

public partial class ProductsPage : UserControl
{
    public ProductsPage()
    {
        InitializeComponent();

        FetchData();
    }

    private void FetchData()
    {
        Dispatcher.UIThread.Post(() =>
        {
            ProductsDg.ItemsSource = DbService
                .GetProducts()
                .Select(x => new
                {
                    ProductTypeName = x.ProductType.Name,
                    x.Name,
                    x.Width,
                    x.Sum
                });
        });
    }

    private void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new ProductCreatingWindow();
        win.NonParamEvent += FetchData;
        win.ParamEvent += DbService.AddProduct;
        win.Show();
    }

    private void EditBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        dynamic selected = ProductsDg.SelectedItem;
        var win = new ProductCreatingWindow(DbService.GetProductByName(selected.Name));
        win.NonParamEvent += FetchData;
        win.ParamEvent += DbService.UpdateProduct;
        win.Show();
    }
}