using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Printing;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Shoe.Service
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Supplier { get; set; }
        public string Manufacturer { get; set; }
        public string Unit { get; set; }
        public double Price { get; set; }
        public double Discount { get; set; }
        public Int16 Amount { get; set; }
        public ImageSource ProductImage { get; set; }

        public double FinalPrice => Price - ((Price * Discount) / 100);
        public bool HasDiscount => Discount > 0;
        public bool IsHighDiscount => Discount > 15;
        public bool IsOutOfStock => Amount <= 0;

        public Brush BackGroundColor
        {
            get
            {
                if (IsOutOfStock)
                    return Brushes.Cyan;
                if (IsHighDiscount)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
                return Brushes.White;
            }
        }

        public void LoadImage(string imagePath)
        {
            try
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string fullPath = Path.Combine(baseDirectory, imagePath);

                if (File.Exists(fullPath))
                {
                    ProductImage = new BitmapImage(new Uri(fullPath));
                }
                else
                {
                    ProductImage = LoadDefaultImage();
                }
            }
            catch
            {
                ProductImage = LoadDefaultImage();
            }
        }
        private ImageSource LoadDefaultImage()
        {
            return new BitmapImage(new Uri($"{AppDomain.CurrentDomain.BaseDirectory}icon.jpg", UriKind.RelativeOrAbsolute));
        }
    }

    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string SecondName { get; set; }

        public bool CanEdit => RoleId == 1 || RoleId == 2;
        public bool CanSort => RoleId == 1 || RoleId == 2;
        public bool CanDelete => RoleId == 1;
    }

    public class ComboboxItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
