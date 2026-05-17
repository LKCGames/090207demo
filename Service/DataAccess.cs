using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Shoe.Service
{
    public class DataAccess
    {
        static string _connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=test_2.accdb";

        public static List<Product> GetProducts()
        {
            var products = new List<Product>();

            using(var conn = new OleDbConnection(_connString))
            {
                conn.Open();

                string query = @"SELECT p.id,
                                t.name,
                                p.description,
                                c.name,
                                s.name,
                                m.name,
                                u.name,
                                p.price,
                                p.discount,
                                p.amount,
                                p.photo
                                FROM ((((products AS p
                                LEFT JOIN type AS t ON p.type_id = t.id)
                                LEFT JOIN category AS c ON p.category_id = c.id)
                                LEFT JOIN suppliers AS s ON p.supplier_id = s.id)
                                LEFT JOIN manufacturers AS m ON p.manufacturer_id = m.id)
                                LEFT JOIN uof AS u ON p.uof_id = u.id
                                ORDER BY p.id";

                using (var cmd = new OleDbCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = new Product
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.GetString(2),
                            Category = reader.GetString(3),
                            Supplier = reader.GetString(4),
                            Manufacturer = reader.GetString(5),
                            Unit = reader.GetString(6),
                            Price = reader.GetDouble(7),
                            Discount = reader.GetDouble(8),
                            Amount = reader.GetInt16(9),
                        };
                        string imagePath = reader.IsDBNull(10) ? "" : reader.GetString(10);
                        product.LoadImage(imagePath);

                        products.Add(product);
                    }
                }
            }
            return products;
        }

        public static User GetUser(string login, string password)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();

                string query = @"SELECT 
                                u.id,
                                u.first_name,
                                u.last_name,
                                u.middle_name,
                                r.id,
                                r.name
                                FROM users AS u 
                                LEFT JOIN roles AS r ON u.role_id = r.id
                                WHERE u.login = @l AND u.password = @p";
                using (var cmd = new OleDbCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@l", login);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            User user = new User
                            {
                                Id = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                SecondName = reader.GetString(3),
                                RoleId = reader.GetInt32(4),
                                RoleName = reader.GetString(5),
                            };
                            return user;
                        }
                    }
                }
            }
            return null;
        }

        public static void AddProduct(int unit, double price, double discount, Int16 amount, string description, string photo, int type, int category, int manufacturer, int supplier)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();

                string query = @"INSERT INTO products(uof_id, price, discount, amount, description, photo, type_id, category_id, manufacturer_id, supplier_id )
                                VALUES(@u, @p, @d, @a, @de, @ph, @ti, @ci, @mi, @si)";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.Add("@u", OleDbType.Integer).Value = unit;
                    cmd.Parameters.Add("@p", OleDbType.Double).Value = price;
                    cmd.Parameters.Add("@d", OleDbType.Double).Value = discount;
                    cmd.Parameters.Add("@a", OleDbType.SmallInt).Value = amount;
                    cmd.Parameters.Add("@de", OleDbType.VarChar).Value = description;
                    cmd.Parameters.Add("@ph", OleDbType.VarChar).Value = photo;
                    cmd.Parameters.Add("@ti", OleDbType.Integer).Value = type;
                    cmd.Parameters.Add("@ci", OleDbType.Integer).Value = category;
                    cmd.Parameters.Add("@mi", OleDbType.Integer).Value = manufacturer;
                    cmd.Parameters.Add("@si", OleDbType.Integer).Value = supplier;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateProduct(int unit, double price, double discount, Int16 amount, string description, string photo, int type, int category, int manufacturer, int supplier, int id)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();
                string query = @"UPDATE products AS p
                                 SET 
                                 p.uof_id = ?,
                                 p.price = ?,
                                 p.discount = ?,
                                 p.amount = ?,
                                 p.description = ?,
                                 p.photo = ?,
                                 p.type_id = ?,
                                 p.category_id = ?,
                                 p.manufacturer_id = ?,
                                 p.supplier_id = ?
                                 WHERE p.id = ?";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.Parameters.Add("@u", OleDbType.Integer).Value = unit;
                    cmd.Parameters.Add("@p", OleDbType.Double).Value = price;
                    cmd.Parameters.Add("@d", OleDbType.Double).Value = discount;
                    cmd.Parameters.Add("@a", OleDbType.SmallInt).Value = amount;
                    cmd.Parameters.Add("@de", OleDbType.VarChar).Value = description;
                    cmd.Parameters.Add("@ph", OleDbType.VarChar).Value = photo;
                    cmd.Parameters.Add("@ti", OleDbType.Integer).Value = type;
                    cmd.Parameters.Add("@ci", OleDbType.Integer).Value = category;
                    cmd.Parameters.Add("@mi", OleDbType.Integer).Value = manufacturer;
                    cmd.Parameters.Add("@si", OleDbType.Integer).Value = supplier;
                    cmd.Parameters.Add("@id", OleDbType.Integer).Value = id;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<ComboboxItem> GetCombobxItems(string table)
        {
            List<ComboboxItem> items = new List<ComboboxItem>();

            try
            {
                using (var conn = new OleDbConnection(_connString))
                {
                    conn.Open();

                    string query = $@"SELECT t.id, t.name
                                  FROM {table} AS t";

                    using (var cmd = new OleDbCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new ComboboxItem
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                            };
                            items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return items;
        }

        public static bool CanDeleteProduct(int id)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();

                string query = @$"SELECT COUNT(*) AS orders
                                FROM order_details
                                WHERE product_id = {id}";
                using (var cmd = new OleDbCommand(query, conn))
                {
                    int orders = Convert.ToInt32(cmd.ExecuteScalar());

                    if (orders > 0)
                        return false;
                }
            }
            return true;
        }

        public static void DeleteProduct(int id)
        {
            using (var conn = new OleDbConnection(_connString))
            {
                conn.Open();

                string query = $@"DELETE FROM products WHERE id = {id}";

                using (var cmd = new OleDbCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

        }

    }
}
