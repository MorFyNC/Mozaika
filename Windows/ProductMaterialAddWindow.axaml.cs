using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Mozaika.Model.Database;
using Mozaika.Service;
using System;

namespace Mozaika;

public partial class ProductMaterialAddWindow : Window
{
    public Action<MaterialProduct>? DoneEvent;
    public ProductMaterialAddWindow()
    {
        InitializeComponent();
        MaterialCb.ItemsSource = DbService.GetMaterials();
    }

    private void OkBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if(MaterialCb.SelectedItem == null || QuantityNum.Value == 0)
        {
            ErrorMessageService.ShowError("Заполните все поля корректными данными");
            return;
        }
        DoneEvent?.Invoke(new MaterialProduct() { MaterialId = (MaterialCb.SelectedItem as Material)!.Id, Quantity = QuantityNum.Value!.Value, Material = (MaterialCb.SelectedItem as Material)!});
        Close();
    }

    private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}