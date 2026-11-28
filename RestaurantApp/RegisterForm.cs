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

namespace RestaurantApp
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, name FROM roles";
                using (var adapter = new MySqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbRole.DataSource = dt;
                    cmbRole.DisplayMember = "name";
                    cmbRole.ValueMember = "id";
                }
            }
        }

        private void btnDoRegister_Click(object sender, EventArgs e)
        {
            string login = txtRegLogin.Text.Trim();
            string password = txtRegPassword.Text.Trim();
            string fullName = txtRegFullName.Text.Trim(); // Обычное ФИО

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }
            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Выберите роль.");
                return;
            }

            string passwordHash = PasswordHelper.ComputeSha256Hash(password);
            int roleId = (int)cmbRole.SelectedValue;

            // --- ШИФРОВАНИЕ ФИО (СДВИГ 3) ---
            string encryptedFullName = CaesarCipher.Encrypt(fullName, 3);

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO users (login, password_hash, full_name, role_id)
                             VALUES (@login, @pass, @name, @role)";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@pass", passwordHash);
                        cmd.Parameters.AddWithValue("@name", encryptedFullName); // Отправляем ШИФР
                        cmd.Parameters.AddWithValue("@role", roleId);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Пользователь зарегистрирован!");
                        this.Close();
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    MessageBox.Show("Пользователь с таким логином уже существует.");
                else
                    MessageBox.Show($"Ошибка БД (код {ex.Number}): {ex.Message}");
            }
        }
    }
}
