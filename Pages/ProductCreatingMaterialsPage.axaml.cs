using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Mozaika.Model.Database;
using Mozaika.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Mozaika;

public partial class ProductCreatingMaterialsPage : UserControl
{
    public List<MaterialProduct> Materials;
    public Action<MaterialProduct>? EditEvent;
    public ProductCreatingMaterialsPage(List<MaterialProduct> materials)
    {
        InitializeComponent();
        Materials = materials ?? new List<MaterialProduct>();
        FetchData();
    }

    private void FetchData()
    {
        Dispatcher.UIThread.Post(() =>
        {
            MaterialsDg.ItemsSource = Materials.Select(x => new
            {
                x.Material.Name,
                x.Quantity
            });
        });
    }

    private void AddBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new ProductMaterialAddWindow();
        win.DoneEvent += AddToList;
        win.Show();
    }

    private void RemoveBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = MaterialsDg.SelectedItem as MaterialProduct;
        if (selected == null)
        {
            ErrorMessageService.ShowError("Выберите материал");
            return;
        }
        Materials.Remove(selected);
        FetchData();
    }

    private void AddToList(MaterialProduct materialProduct)
    {
        Materials.Add(materialProduct);
        EditEvent?.Invoke(materialProduct);
        FetchData();
    }
}