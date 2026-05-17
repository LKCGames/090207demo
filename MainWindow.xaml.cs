using Shoe.Service;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Shoe
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window
    {
        private List<Product> productList;
        private List<Product> filtred;
        public User _user;
        public MainWindow(User user)
        {
            InitializeComponent();
            _user = user;
            productList = DataAccess.GetProducts();
            filtred = productList;
            LoadProducts();
            LoadUser();
        }

        void LoadProducts()
        {
            DataProductGrid.ItemsSource = filtred;
        }

        void RefreshProducts()
        {
            productList = DataAccess.GetProducts();
            filtred = productList;

            LoadProducts();
        }

        void LoadUser()
        {
            if (_user.Id == 0)
            {
                lblFullName.Content = "Гость";
                lblRole.Content = "Гость";
            }
            else
            {
                lblFullName.Content = _user.LastName + " " + _user.FirstName + " " + _user.SecondName;
                lblRole.Content = _user.RoleName;
            }

            if(_user.CanSort)
            {
                DataProductGrid.CanUserSortColumns = true;
                cmbSortSupplier.Items.Add("Все поставщики");
                cmbSortSupplier.Items.Add("Kari");
                cmbSortSupplier.Items.Add("Обувь для вас");
                cmbSortSupplier.SelectedIndex = 0;
            }
            else
            {
                DataProductGrid.CanUserSortColumns = false;
                cmbSortSupplier.Visibility = Visibility.Collapsed;
                txtSearch.Visibility = Visibility.Collapsed;
            }

            if(!_user.CanEdit)
            {
                btnAdd.Visibility = Visibility.Collapsed;
            }
        }

        void Filter()
        {
            IEnumerable<Product> products = productList;

            if(cmbSortSupplier.SelectedIndex > 0)
            {
                string text = cmbSortSupplier.SelectedValue.ToString();
                products = products.Where(p => p.Supplier == text);
            }

            string searchText = txtSearch.Text;

            if(!string.IsNullOrWhiteSpace(searchText))
            {
                string[] searchWords = searchText.Split(' ');

                products = products.Where(p => { return searchWords.All(w =>
                (p.Name?.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (p.Manufacturer?.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (p.Description?.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (p.Supplier?.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0) ||
                (p.Category?.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0)
                ); });
            }

            filtred = products.ToList();
            LoadProducts();
        }

        private void cmbSortSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Filter();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Filter();
        }

        private void btnLogOut_Click(object sender, RoutedEventArgs e)
        {
            Login login = new Login();
            Application.Current.MainWindow = login;
            login.Show();
            this.Close();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            var nulProd = new Product { Id = 0 };
            var add = new Add(this, nulProd, false);
            add.ShowDialog();
            RefreshProducts();
            this.Show();
        }

        private void DataProductGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!_user.CanEdit)
                return;

            var product = DataProductGrid.SelectedItem as Product;

            if (product == null)
                return;

            this.Hide();
            var add = new Add(this, product, _user.CanDelete);
            add.ShowDialog();
            RefreshProducts();
            this.Show();
        }
    }
}