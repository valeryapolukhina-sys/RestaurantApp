using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace RestaurantApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        // --- КНОПКА ВОЙТИ ---
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите логин и пароль.";
                return;
            }

            string inputHash = PasswordHelper.ComputeSha256Hash(password);

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT u.id, u.full_name, r.name AS role_name
                                     FROM users u
                                     JOIN roles r ON u.role_id = r.id
                                     WHERE u.login = @login AND u.password_hash = @password";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", inputHash);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                UserSession.UserId = reader.GetInt32("id");
                                string encryptedName = reader.GetString("full_name");
                                UserSession.FullName = CaesarCipher.Decrypt(encryptedName, 3);
                                UserSession.Role = reader.GetString("role_name");

                                var mainForm = new MainForm();
                                mainForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                lblError.Text = "Неверный логин или пароль.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        // --- КНОПКА РЕГИСТРАЦИЯ ---
        private void btnRegister_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnEye_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '*')
            {
                txtPassword.PasswordChar = '\0'; // Показываем пароль
                btnEye.Text = "🙈"; // Меняем смайлик на "закрыть глаза"
            }
            else
            {
                txtPassword.PasswordChar = '*'; // Скрываем пароль
                btnEye.Text = "👁"; // Меняем смайлик на "открыть глаза"
            }
        }
    }
}