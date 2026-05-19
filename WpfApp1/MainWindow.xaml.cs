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
using WpfApp1.Pages;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string _currentUserName;
        private string _currentRole;
        public MainWindow()
        {
            InitializeComponent();
            ShowAuthPage();
        }
        public void ShowAuthPage()
        {
            MainFrame.Navigate(new AuthPage());
        }

        public void SetUserName(string username)
        {
            _currentUserName = username;
            UserText.Text = username;
        }
        public void SetUserRole(string role, string username)
        {
            _currentRole = role;
            SetUserName(username);
            ProductButton.Visibility = Visibility.Collapsed;
            MaterialButton.Visibility = Visibility.Collapsed;
            AuthButton.Visibility = Visibility.Collapsed;
            switch (role)
            {
                case "Администратор":
                    ProductButton.Visibility = Visibility.Visible;
                    MaterialButton.Visibility = Visibility.Visible;
                    break;
                case "Менеджер":
                    ProductButton.Visibility = Visibility.Visible;
                    MaterialButton.Visibility = Visibility.Visible;
                    break;
                case "Агент":
                    ProductButton.Visibility = Visibility.Visible;
                    MaterialButton.Visibility = Visibility.Visible;
                    break;
                default:
                    ProductButton.Visibility = Visibility.Visible;
                    AuthButton.Visibility = Visibility.Visible;
                    ExitButton.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        public void ShowMainPage(string UserRole, string UserName)
        {
            SetUserRole(UserRole, UserName);
            MainFrame.Content = null;
            AuthButton.Visibility = Visibility.Collapsed;
            ExitButton.Visibility = Visibility.Visible;
        }
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AuthPage());
            UserText.Text = "";
            AuthButton.Visibility = Visibility.Visible;
            ExitButton.Visibility = Visibility.Collapsed;
        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AuthPage());
        }

        private void ProductButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate (new ProductPage(_currentRole));
        }

        private void MaterialButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate (new MaterialPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
            else
            {
                MessageBox.Show("Невозможно вернуться");
            }
        }
    }
}
