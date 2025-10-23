using Avalonia.Controls;
using Mozaika.Model.Database;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Mozaika
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainUserControl.Content = new ProductsPage();
        }

        private void MaterialsTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var page = new MaterialsPage();
            MainUserControl.Content = page;
            MaterialsTab.IsEnabled = false;
            ProductsTab.IsEnabled = true;
        }

        private void ProductsTab_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var page = new ProductsPage();
            MainUserControl.Content = page;
            MaterialsTab.IsEnabled = true;
            ProductsTab.IsEnabled = false;
        }
    }
}