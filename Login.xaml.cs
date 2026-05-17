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
using Shoe.Service;

namespace Shoe
{
    /// <summary>
    /// Логика взаимодействия для Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = txtBoxLogin.Text;
            string password = txtBoxPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Все поля должны быть заполнены!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            User user = DataAccess.GetUser(login, password);

            if (user != null )
            {
                OpenMain(user);
            }
            else
            {
                MessageBox.Show("Неверно введён логин или пароль", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                txtBoxPassword.Text = "";
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            OpenMain(null);
        }

        void OpenMain(User user)
        {
            if (user == null)
            {
                user = new User { Id = 0 };
            }

            MainWindow window = new MainWindow(user);
            Application.Current.MainWindow = window;
            window.Show();

            this.Close();
        }
    }
}
