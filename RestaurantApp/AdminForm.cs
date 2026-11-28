using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace RestaurantApp
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadDishes(); // Загружаем данные при открытии формы
        }

        // Метод для загрузки всех блюд
        private void LoadDishes()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, category_id, name, price, is_available FROM dishes ORDER BY id";
                using (var adapter = new MySqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvDishes.DataSource = dt;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDishes();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                // Ищем по названию блюда (LIKE %текст%)
                string query = "SELECT id, category_id, name, price, is_available FROM dishes WHERE name LIKE @search ORDER BY id";
                using (var adapter = new MySqlDataAdapter(query, conn))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvDishes.DataSource = dt;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Для простоты используем диалоговые окна ввода
            string name = Microsoft.VisualBasic.Interaction.InputBox("Введите название блюда:", "Добавление блюда");
            if (string.IsNullOrEmpty(name)) return; // Если нажали отмену

            string priceStr = Microsoft.VisualBasic.Interaction.InputBox("Введите цену:", "Добавление блюда");
            if (string.IsNullOrEmpty(priceStr)) return;

            // Превращаем в число. Заменяем запятую на точку для базы данных.
            priceStr = priceStr.Replace(",", ".");
            if (!decimal.TryParse(priceStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
            {
                MessageBox.Show("Неверный формат цены!");
                return;
            }

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                // Ставим 1 (true) для is_available и 1 для category_id (по умолчанию)
                string query = "INSERT INTO dishes (category_id, name, price, is_available) VALUES (1, @name, @price, 1)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadDishes(); // Обновляем таблицу
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDishes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите блюдо для удаления!");
                return;
            }

            // Берем ID выделенной строки
            int id = Convert.ToInt32(dgvDishes.SelectedRows[0].Cells["id"].Value);

            DialogResult dialogResult = MessageBox.Show("Вы уверены, что хотите удалить это блюдо?", "Подтверждение", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM dishes WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadDishes(); // Обновляем таблицу
            }
        }

        private void dgvDishes_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Получаем ID строки, которую редактировали
            int id = Convert.ToInt32(dgvDishes.Rows[e.RowIndex].Cells["id"].Value);

            // Получаем новое название и новую цену
            string newName = dgvDishes.Rows[e.RowIndex].Cells["name"].Value?.ToString();
            string newPriceStr = dgvDishes.Rows[e.RowIndex].Cells["price"].Value?.ToString();

            if (string.IsNullOrEmpty(newName) || string.IsNullOrEmpty(newPriceStr)) return;

            newPriceStr = newPriceStr.Replace(",", ".");
            decimal newPrice = decimal.Parse(newPriceStr, System.Globalization.CultureInfo.InvariantCulture);

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE dishes SET name = @name, price = @price WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", newName);
                    cmd.Parameters.AddWithValue("@price", newPrice);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
