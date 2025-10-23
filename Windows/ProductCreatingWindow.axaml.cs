using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Mozaika.Model.Database;
using Mozaika.Service;
using System;
using System.Collections.Generic;

namespace Mozaika;

public partial class ProductCreatingWindow : Window
{
    private Product _product;
    private List<MaterialProduct> _productMaterials;
    private ProductCreatingMainPage _mainPage;
    private ProductCreatingMaterialsPage _materialsPage;

    public Action<Product, List<MaterialProduct>>? ParamEvent;
    public Action? NonParamEvent;
    public ProductCreatingWindow()
    {
        InitializeComponent();
        _product = new Product();
        _productMaterials = new List<MaterialProduct>();
        Init();
    }

    private void Init()
    {
        _mainPage = new ProductCreatingMainPage(_product);
        _materialsPage = new ProductCreatingMaterialsPage(_productMaterials);
        _materialsPage.EditEvent += (MaterialProduct prod) => _productMaterials.Add(prod);
        MainContentControl.Content = _mainPage;
    }
    public ProductCreatingWindow(Product product)
    {
        InitializeComponent();
        _productMaterials = DbService.GetMaterialProducts(product.Id);
        _product = product;
        Init();
    }

    private void OkBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var id = _product.Id;
        _product = new Product() { Id = id, Name = _mainPage.NameTb.Text!, Width = _mainPage.WidthNum.Value!.Value, ProductTypeId = (_mainPage.ProductTypeCb.SelectedItem as ProductType)!.Id };
        if(string.IsNullOrWhiteSpace(_product.Name) || _product.Width <= 0 || _product.ProductTypeId == 0)
        {
            ErrorMessageService.ShowError("Заполните все поля корректными данными");
            return;
        }
        if(_materialsPage.Materials.Count == 0)
        {
            ErrorMessageService.ShowError("Добавьте материалы");
        }
        ParamEvent?.Invoke(_product, _productMaterials);
        NonParamEvent?.Invoke();
        Close();
    }

    private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void MainTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainContentControl.Content = _mainPage;
        MainTab.IsEnabled = false;
        MaterialsTab.IsEnabled = true;
    }

    private void MaterialsTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainContentControl.Content = _materialsPage;
        MainTab.IsEnabled = true;
        MaterialsTab.IsEnabled = false;
    }
}