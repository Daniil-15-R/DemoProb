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
using System.Windows.Shapes;

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditProductWindow.xaml
    /// </summary>
    public partial class AddEditProductWindow : Window
    {
        public Products EditProduct { get; set; }
        public AddEditProductWindow()
        {
            InitializeComponent();
            LoadProducts();
            this.Loaded += (s,e) => LoadDataProduct();
        }

        private void LoadProducts()
        {
            try
            {
                var products = Entities.GetContext().Products.ToList();

                CategoryComboBox.Items.Add("Все типы");
                foreach (var type in Entities.GetContext().Type_product.ToList())
                {
                    CategoryComboBox.Items.Add(type.Type_product1);
                }
                CategoryComboBox.SelectedIndex = 0;
            }
            catch
            {
                MessageBox.Show("Проблемы загрузки данных");
            }

        }
        private void LoadDataProduct()
        {
            if(EditProduct != null)
            {
                ArticulTextBox.Text = EditProduct.Articul?.ToString();
                NameTextBox.Text = EditProduct.Name_Product;
                CostTextBox.Text = EditProduct.Min_cost?.ToString();
                if (EditProduct.Type_product1 != null)
                {
                    CategoryComboBox.SelectedItem = EditProduct.Type_product1.Type_product1;
                }
                this.Title = "Редактирование товара";
            }
            else
            {
                this.Title = "Добавление товара";
            }
        }
        private void LoadImageButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemoveImageButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(ArticulTextBox.Text))
                {
                    MessageBox.Show("Укажите артикул");
                    return;
                }
                if (string.IsNullOrEmpty(NameTextBox.Text))
                {
                    MessageBox.Show("Введите название товара");
                    return;
                }
                if(string.IsNullOrEmpty(CostTextBox.Text))
                {
                    MessageBox.Show("Укажите цену товара");
                    return;
                }
                if(CategoryComboBox.SelectedItem == null || CategoryComboBox.SelectedIndex == 0)
                {
                    MessageBox.Show("Укажите тип продукции");
                    return;
                }
                if(EditProduct != null)
                {
                    EditProduct.Articul = Convert.ToInt32(ArticulTextBox.Text);
                    EditProduct.Min_cost = Convert.ToInt32(CostTextBox.Text);
                    EditProduct.Name_Product = NameTextBox.Text;

                    string selectType = CategoryComboBox.SelectedItem.ToString();
                    var type = Entities.GetContext().Type_product.FirstOrDefault(t => t.Type_product1 == selectType);

                    if (type != null)
                    {
                        EditProduct.Type_product = type.ID;
                    }
                }
                else
                {
                    Products newProduct = new Products();
                    newProduct.Articul = Convert.ToInt32(ArticulTextBox.Text);
                    newProduct.Min_cost = Convert.ToInt32(CostTextBox.Text);
                    newProduct.Name_Product = NameTextBox.Text;

                    string selectType = CategoryComboBox.SelectedItem.ToString();
                    var type = Entities.GetContext().Type_product.FirstOrDefault(t=>t.Type_product1 == selectType);

                    if(type != null)
                    {
                        newProduct.Type_product = type.ID;
                    } 
                    Entities.GetContext().Products.Add(newProduct);
                    MessageBox.Show("Товар добавлен!");
                }
                    
              
                Entities.GetContext().SaveChanges();
                
                DialogResult = true;
                Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении:{ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
