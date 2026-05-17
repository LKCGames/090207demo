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
using System.IO;
using Microsoft.Win32;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace Shoe
{
    /// <summary>
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public partial class Add : Window
    {
        static string _currentPath;
        static string _currentName;
        static MainWindow _mainWindow;
        static Product _product;
        static bool _isEditing;
        static bool _canDelete;
        public Add(MainWindow main, Product product, bool canDelete)
        {
            InitializeComponent();

            _mainWindow = main;
            _product = product;
            _canDelete = canDelete;

            LoadComboboxData(cmbType, "type");
            LoadComboboxData(cmbCategory, "category");
            LoadComboboxData(cmbSupplier, "suppliers");
            LoadComboboxData(cmbManufacturer, "manufacturers");
            LoadComboboxData(cmbUnit, "uof");

            if(_product.Id != 0)
            {
                _isEditing = true;
            }

            if (_isEditing)
            {
                LoadProduct();
                btnConfirm.Content = "Изменить";
            }
            else
            {
                LoadDefaultImage();
                btnConfirm.Content = "Добавить";
            }

            if(_canDelete && _isEditing)
            {
                btnDelete.Visibility = Visibility.Visible;
            }
            else
            {
                btnDelete.Visibility = Visibility.Collapsed;
            }
        }

        void LoadComboboxData(ComboBox comboBox, string table)
        {
            comboBox.ItemsSource = DataAccess.GetCombobxItems(table);
            comboBox.DisplayMemberPath = "Name";
            comboBox.SelectedValuePath = "Id";
            comboBox.SelectedIndex = 0;
        }

        void LoadProduct()
        {
            foreach(ComboboxItem item in cmbType.Items)
            {
                if(item.Name == _product.Name)
                {
                    cmbType.SelectedItem = item;
                    break;
                }
            }

            foreach (ComboboxItem item in cmbSupplier.Items)
            {
                if (item.Name == _product.Supplier)
                {
                    cmbType.SelectedItem = item;
                    break;
                }
            }

            foreach (ComboboxItem item in cmbCategory.Items)
            {
                if (item.Name == _product.Category)
                {
                    cmbType.SelectedItem = item;
                    break;
                }
            }

            foreach (ComboboxItem item in cmbManufacturer.Items)
            {
                if (item.Name == _product.Manufacturer)
                {
                    cmbType.SelectedItem = item;
                    break;
                }
            }

            foreach (ComboboxItem item in cmbUnit.Items)
            {
                if (item.Name == _product.Unit)
                {
                    cmbType.SelectedItem = item;
                    break;
                }
            }

            txtDescription.Text = _product.Description;
            txtPrice.Text = _product.Price.ToString("F2");
            txtAmount.Text = _product.Amount.ToString();
            txtDiscount.Text = _product.Discount.ToString("F2");

            imgProduct.Source = _product.ProductImage;
            BitmapImage bitmapImage = _product.ProductImage as BitmapImage;
            Uri uri = bitmapImage.UriSource;

            string filePath = uri.LocalPath;
            _currentPath = filePath;
            _currentName = System.IO.Path.GetFileName(_currentPath);
        }

        void LoadDefaultImage()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = System.IO.Path.Combine(baseDirectory, "icon.jpg");

            imgProduct.Source = new BitmapImage(new Uri(fullPath));
            _currentPath = fullPath;
            _currentName = "";
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            if(isValidDesc() && isValidAmount() && isValidDouble(txtPrice, "Цена") && isValidDiscount())
            {
                if(_isEditing)
                {
                    MessageBoxResult edit = MessageBox.Show("Вы действительно хотите изменить товар?", "Изменение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (edit == MessageBoxResult.Yes)
                    {
                        AddProduct();
                        MessageBox.Show("Успешно изменение продукта!", "Успех!", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.Close();

                    }
                }

                MessageBoxResult result = MessageBox.Show("Вы действительно хотите добавить новый товар?", "Добавление", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if(result == MessageBoxResult.Yes)
                {
                    AddProduct();
                    MessageBox.Show("Успешно добавление продукта!", "Успех!", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();

                }
            }
        }

        bool isValidDesc()
        {
            if(string.IsNullOrEmpty(txtDescription.Text))
            {
                MessageBox.Show("Описание не может быть пустым!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        bool isValidDouble(TextBox box, string name)
        {
            if (string.IsNullOrEmpty(box.Text))
            {
                MessageBox.Show($"{name} не может быть пустой!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            string price = box.Text.Replace('.', ',');
            price = price.Trim();

            if(!double.TryParse(price, out double value))
            {
                MessageBox.Show($"{name} должна быть цифрой!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if(value < 0)
            {
                MessageBox.Show($"{name} не можеть быть меньше нуля!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            int index = price.IndexOf(",");
            if(index > 0)
            {
                int decimals = price.Length - index - 1;
                if(decimals > 2)
                {
                    MessageBox.Show("Не более двух знаков после запятой!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }

            return true;
        }

        bool isValidAmount()
        {
            if (string.IsNullOrEmpty(txtAmount.Text))
            {
                MessageBox.Show("Количество не может быть пустым!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if(!long.TryParse(txtAmount.Text.ToString(), out long value))
            {
                MessageBox.Show("Количество должно быть числом!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if(value > Int16.MaxValue)
            {
                MessageBox.Show($"Количество должно быть меньше {Int16.MaxValue}!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (value < 0)
            {
                MessageBox.Show("Количество не можеть быть меньше нуля!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        bool isValidDiscount()
        {
            if (!isValidDouble(txtDiscount, "Скидка"))
                return false;

            double discount = double.Parse(txtDiscount.Text.ToString());

            if(discount > 100)
            {
                MessageBox.Show("Скидка не можеть быть больше 100%!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        void AddProduct()
        {
            int type = (int)cmbType.SelectedValue;
            int category = (int)cmbCategory.SelectedValue;
            string desc = txtDescription.Text.ToString();
            int manufacturer = (int)cmbManufacturer.SelectedValue;
            int supplier = (int)cmbSupplier.SelectedValue;
            double price = double.Parse(txtPrice.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
            int unit = (int)cmbUnit.SelectedValue;
            double discount = double.Parse(txtDiscount.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
            Int16 amount = Int16.Parse(txtAmount.Text);
            int id; 

            if(_isEditing)
            {
                id = _product.Id;
                DataAccess.UpdateProduct(unit, price, discount, amount, desc, _currentName, type, category, manufacturer, supplier, id);
            }
            else
                DataAccess.AddProduct(unit, price, discount, amount, desc, _currentName, type, category, manufacturer, supplier);
        }

        private void btnAddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Изображения|*.png; *.jpeg; *.jpg";

            if(openFileDialog.ShowDialog() == true)
            {
                BitmapImage bitmap = new BitmapImage(new Uri(openFileDialog.FileName));

                SaveImage(openFileDialog.FileName);
            }
        }

        void SaveImage(string sourcePath)
        {
            try
            {
                if (File.Exists(_currentPath) &&
                   !_currentPath.EndsWith("icon.jpg"))
                {
                    File.Delete(_currentPath);
                }

                _currentName = Guid.NewGuid().ToString() +
                                  System.IO.Path.GetExtension(_currentPath);

                string imagesFolder = AppDomain.CurrentDomain.BaseDirectory;

                string destinationPath = System.IO.Path.Combine(imagesFolder, _currentName);

                ResizeAndSave (sourcePath, destinationPath);

                _currentPath = destinationPath;

                imgProduct.Source = new BitmapImage(new Uri(destinationPath));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void ResizeAndSave(string sourcePath, string destinationPath)
        {
            BitmapImage original = new BitmapImage();
            original.BeginInit();
            original.UriSource = new Uri(sourcePath);
            original.CacheOption = BitmapCacheOption.OnLoad;
            original.EndInit();

            double scaleX = 300.0 / original.PixelWidth;
            double scaleY = 200.0 / original.PixelHeight;

            double scale = Math.Min(scaleX, scaleY);

            int newWidth =
                (int)(original.PixelWidth * scale);

            int newHeight =
                (int)(original.PixelHeight * scale);

            TransformedBitmap resized =
                new TransformedBitmap(
                    original,
                    new ScaleTransform(scale, scale));

            PngBitmapEncoder encoder =
                new PngBitmapEncoder();

            encoder.Frames.Add(
                BitmapFrame.Create(resized));

            using (FileStream stream =
                   new FileStream(destinationPath,
                   FileMode.Create))
            {
                encoder.Save(stream);
            }
        }

        private void btnDeleteImage_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить картинку?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                return;
            }

            try
            {
                if (File.Exists(_currentPath) &&
                   !_currentPath.EndsWith("picture.png"))
                {
                    File.Delete(_currentPath);
                }

                LoadDefaultImage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить товар?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                return;
            }

            if (_isEditing && _canDelete)
            {
                bool canDeleteProduct = DataAccess.CanDeleteProduct(_product.Id);

                if (canDeleteProduct)
                {
                    DataAccess.DeleteProduct(_product.Id);
                    MessageBox.Show("Успешно удалён товар");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Товар не может быть удалён так как содержиться в заказе!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Товар не существует или у вас нет прав на его удаление!", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
