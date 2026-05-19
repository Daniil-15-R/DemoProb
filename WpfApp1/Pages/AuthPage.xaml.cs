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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void LogginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginText.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login)|| string.IsNullOrEmpty(password)) 
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }
            try
            {
                using (var db = new Entities())
                {
                    var user = db.Users
                        .FirstOrDefault(u => u.Login == login && u.Password == password);
                    if (user != null)
                    {
                        string roleName = "Пользователь";
                        if (user.Role1 != null)
                        {
                            roleName = user.Role1.Role1 ?? "Пользователь";
                        }

                        MessageBox.Show($"Добро пожаловать,{user.User_name}");

                        if (Window.GetWindow(this) is MainWindow mainWindow)
                        {
                            mainWindow.ShowMainPage(roleName, user.User_name);
                        }

                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!");
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Ошибка подключения");
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {

            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.ShowMainPage("Гость", "Гость");
            }
        }
    }
}
