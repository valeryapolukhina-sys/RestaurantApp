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
    public partial class OrdersForm : Form
    {
        public OrdersForm()
        {
            InitializeComponent();
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = @"
            SELECT o.id, o.order_number, o.total_sum, o.status, u.full_name AS waiter_name, o.created_at
            FROM orders o
            LEFT JOIN users u ON o.waiter_id = u.id
            ORDER BY o.id DESC";

                using (var adapter = new MySqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvOrders.DataSource = dt;
                }
            }

            // --- ДОБАВЛЯЕМ ЭТОТ БЛОК ---
            // Переводим статусы на русский язык
            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if (row.Cells["status"].Value != null)
                {
                    string currentStatus = row.Cells["status"].Value.ToString();
                    switch (currentStatus)
                    {
                        case "open":
                            row.Cells["status"].Value = "Открыт";
                            break;
                        case "closed":
                            row.Cells["status"].Value = "Закрыт";
                            break;
                        case "ready":
                            row.Cells["status"].Value = "Готов";
                            break;
                        case "cooking":
                            row.Cells["status"].Value = "Готовится";
                            break;
                    }
                }
            }
        }

        private void btnRefreshOrders_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnSetReady_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["id"].Value);

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE orders SET status = 'ready' WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadOrders();
        }
    }
}
