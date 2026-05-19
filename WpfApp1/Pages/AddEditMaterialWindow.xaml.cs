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
    /// Логика взаимодействия для AddEditMaterialWindow.xaml
    /// </summary>
    public partial class AddEditMaterialWindow : Window
    {
        public Material EditMaterial { get; set; }
        public AddEditMaterialWindow()
        {
            InitializeComponent();
            LoadMaterials();
            this.Loaded += (s, e) => LoadDataMaterial();
        }

        private void LoadMaterials()
        {
            try
            {
                var products = Entities.GetContext().Products.ToList();

                CategoryComboBox.Items.Add("Все типы");
                foreach (var type in Entities.GetContext().Type_material.ToList())
                {
                    CategoryComboBox.Items.Add(type.Type_material1);
                }
                CategoryComboBox.SelectedIndex = 0;
                UnitComboBox.Items.Add("Все измерения");
                foreach (var unit in Entities.GetContext().Unit.ToList())
                {
                    UnitComboBox.Items.Add(unit.Unit1);
                }
                UnitComboBox.SelectedIndex = 0;

            }
            catch
            {
                MessageBox.Show("Проблемы загрузки данных");
            }

        }
        private void LoadDataMaterial()
        {
            if(EditMaterial != null)
            {
                NameTextBox.Text = EditMaterial.Name_materials;
                CostTextBox.Text = EditMaterial.Cost.ToString();
                QuantityTextBox.Text = EditMaterial.Quantity_store.ToString();
                BalanctTextBox.Text = EditMaterial.Min_balance.ToString();
                if(EditMaterial.Type_material1 != null)
                {
                    CategoryComboBox.SelectedItem = EditMaterial.Type_material1;
                }
                if(EditMaterial.Unit1 != null)
                {
                    CategoryComboBox.SelectedItem = EditMaterial.Unit1;
                }
                this.Title = "Редактирование материалов";
            }
            else
            {
                this.Title = "Добавление товара";
            }
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(NameTextBox.Text))
                {
                    MessageBox.Show("Введите название материала");
                    return;
                }
                if( string.IsNullOrEmpty(CostTextBox.Text))
                {
                    MessageBox.Show("Введите стоимость");
                    return;
                }
                if(string.IsNullOrEmpty(QuantityTextBox.Text))
                {
                    MessageBox.Show("Введите количество");
                    return;
                }
                if(string.IsNullOrEmpty(BalanctTextBox.Text))
                {
                    MessageBox.Show("Введите минимальный баланс");
                    return;
                }
                if(EditMaterial != null)
                {
                    EditMaterial.Name_materials = NameTextBox.Text;
                    EditMaterial.Cost = Convert.ToInt32(CostTextBox.Text);
                    EditMaterial.Quantity_store = Convert.ToInt32(QuantityTextBox.Text);
                    EditMaterial.Min_balance = Convert.ToInt32(BalanctTextBox.Text);
                    string selectType = CategoryComboBox.SelectedItem.ToString();
                    var type = Entities.GetContext().Type_material.FirstOrDefault(t =>t.Type_material1 == selectType);
                    if(type != null)
                    {
                        EditMaterial.Type_material = type.ID;
                    }
                    var unit = Entities.GetContext().Unit.FirstOrDefault(u => u.Unit1 == selectType);
                    if(unit != null)
                    {
                        EditMaterial.Unit = unit.ID;
                    }
                }
                else
                {
                    Material newMaterial = new Material();
                    newMaterial.Name_materials = NameTextBox.Text;
                    newMaterial.Quantity_store = Convert.ToInt32(QuantityTextBox.Text);
                    newMaterial.Min_balance = Convert.ToInt32(BalanctTextBox.Text);
                    newMaterial.Cost = Convert.ToInt32(CostTextBox.Text);
                    string selectType = CategoryComboBox.SelectedItem.ToString();
                    var type = Entities.GetContext().Type_material.FirstOrDefault(t =>t.Type_material1 == selectType);
                    if(type != null)
                    {
                        newMaterial.Type_material = type.ID;
                    }
                    var unit = Entities.GetContext().Unit.FirstOrDefault(u=>u.Unit1 == selectType);
                    if(unit != null)
                    {
                        EditMaterial.Unit = unit.ID;
                    }
                    Entities.GetContext().Material.Add(newMaterial);
                    MessageBox.Show("Материал добавлен!");
                }
                Entities.GetContext().SaveChanges();
                DialogResult = true;
                Close();
            }
            catch(Exception ex)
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
