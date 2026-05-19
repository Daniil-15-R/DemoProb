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
    /// Логика взаимодействия для MaterialPage.xaml
    /// </summary>
    public partial class MaterialPage : Page
    {
        public MaterialPage()
        {
            InitializeComponent();
            LoadMaterial();
        }

        private void LoadMaterial()
        {
            try
            {
                MaterialListBox.ItemsSource = Entities.GetContext().Material.ToList();
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки");
            }
        }

        private void AddMaterialButton_Click(object sender, RoutedEventArgs e)
        {
            AddEditMaterialWindow addEditMaterialWindow = new AddEditMaterialWindow();
            addEditMaterialWindow.EditMaterial = null;
            addEditMaterialWindow.ShowDialog();
            LoadMaterial();
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var material = button?.DataContext as Material;
            if (material != null)
            {
                var result = MessageBox.Show($"Удалить товар{material.Name_materials}?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    Entities.GetContext().Material.Remove(material);
                    Entities.GetContext().SaveChanges();
                    LoadMaterial();
                }
            }
        }

        private void MaterialPage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var material = border?.DataContext as Material;
            if (material != null)
            {
                AddEditMaterialWindow addEditMaterialWindow = new AddEditMaterialWindow();
                addEditMaterialWindow.EditMaterial = material;
                addEditMaterialWindow.ShowDialog();
                LoadMaterial();
            }
        }
    }
}
