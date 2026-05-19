using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private string _currentRole;
        public ProductPage() : this(null) { }
        public ProductPage(string role)
        {
            _currentRole = role;
            InitializeComponent();
            LoadProducts();
            SetUserRole(role);
        }

        private void LoadProducts()
        {
            try
            {
                var products = Entities.GetContext().Products.ToList();
                ProductListBox.ItemsSource = products;
                SortComboBox.Items.Add("По умолчанию");
                SortComboBox.Items.Add("По возрастанию");
                SortComboBox.Items.Add("По убыванию");
                SortComboBox.SelectedIndex = 0;

                FilterComboBox.Items.Add("Все типы");
                foreach (var type in Entities.GetContext().Type_product.ToList())
                {
                    FilterComboBox.Items.Add(type.Type_product1);
                }
                FilterComboBox.SelectedIndex = 0;

            }
            catch 
            {
                MessageBox.Show("Проблемы загрузки данных");
            }
            
        }
        public void SetUserRole(string role)
        {
            _currentRole = role;
            AddProductButton.Visibility = Visibility.Collapsed;
            SortComboBox.Visibility = Visibility.Collapsed;
            FilterComboBox.Visibility = Visibility.Collapsed;
            SearchText.Visibility = Visibility.Collapsed;
            UpdateVisibleDelete(role);
            switch (role)
            {
                case "Администратор":
                    AddProductButton.Visibility = Visibility.Visible;
                    SortComboBox.Visibility = Visibility.Visible;
                    FilterComboBox.Visibility = Visibility.Visible;
                    SearchText.Visibility = Visibility.Visible;
                    break;
                case "Менеджер":
                    AddProductButton.Visibility = Visibility.Collapsed;
                    SortComboBox.Visibility = Visibility.Visible;
                    FilterComboBox.Visibility = Visibility.Visible;
                    SearchText.Visibility = Visibility.Visible;
                    break;
                case "Агент":
                    AddProductButton.Visibility = Visibility.Collapsed;
                    SortComboBox.Visibility = Visibility.Visible;
                    FilterComboBox.Visibility = Visibility.Visible;
                    SearchText.Visibility = Visibility.Visible;
                    break;
                default:
                    break;
            }
        }
        private void AppFilterSort()
        {
            var products = Entities.GetContext().Products.ToList();

            var searchText = SearchText.Text.ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                products = products.Where(p => p.Name_Product.ToLower().Contains(searchText)
                || (p.Articul != null && p.Articul.ToString().Contains(searchText))).ToList();
            }

            var selectType = FilterComboBox.SelectedItem as string;
            if (selectType != null && selectType != "Все типы")
            {
                products = products.Where(p => p.Type_product1.Type_product1 == selectType).ToList();
            }
            if (SortComboBox.SelectedIndex == 1)
                ProductListBox.ItemsSource = products.OrderBy(p => p.Min_cost).ToList();
            else if (SortComboBox.SelectedIndex == 2)
                ProductListBox.ItemsSource = products.OrderByDescending(p => p.Min_cost).ToList();
            else
                ProductListBox.ItemsSource = products;
        }

        private void SearchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            AppFilterSort();            
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AppFilterSort();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AppFilterSort();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            AddEditProductWindow addEditProduct = new AddEditProductWindow();
            addEditProduct.EditProduct = null;
            addEditProduct.ShowDialog();
            LoadProducts();
        }

        private void UpdateVisibleDelete(string role)
        {
            if(ProductListBox.ItemsSource != null)
            {
                ProductListBox.Items.Refresh();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if(_currentRole !="Администратор")
            {
                MessageBox.Show("У вас нет прав");
                return;
            }
            var button = sender as Button;
            var product = button?.DataContext as Products;
            if (product != null) 
            {
                var result = MessageBox.Show($"Удалить товар{product.Name_Product}?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes) 
                {
                    Entities.GetContext().Products.Remove(product);
                    Entities.GetContext().SaveChanges();
                    LoadProducts();
                }
            }
        }

        private void ProductPage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_currentRole != "Администратор")
            {
                MessageBox.Show("У вас нет прав");
                return;
            }
            var border = sender as Border;
            var product = border?.DataContext as Products;
            if (product != null)
            {
                AddEditProductWindow addEditProduct = new AddEditProductWindow();
                addEditProduct.EditProduct = product;
                addEditProduct.ShowDialog();
                LoadProducts();
            }
        }
    }
}
