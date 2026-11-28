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
    public partial class KitchenForm : Form
    {
        public KitchenForm()
        {
            InitializeComponent();
        }

        private void KitchenForm_Load(object sender, EventArgs e)
        {
            LoadKitchenOrders();
        }

        private void LoadKitchenOrders()
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                // Повар видит только заказы в статусе 'open' или 'cooking'
                string query = @"
            SELECT o.id, o.order_number, o.status, o.created_at,
                   (SELECT GROUP_CONCAT(d.name SEPARATOR ', ') 
                    FROM order_items oi 
                    JOIN dishes d ON oi.dish_id = d.id 
                    WHERE oi.order_id = o.id) AS dishes_list
            FROM orders o
            WHERE o.status IN ('open', 'cooking')
            ORDER BY o.id ASC";

                using (var adapter = new MySqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvKitchen.DataSource = dt;
                    foreach (DataGridViewRow row in dgvKitchen.Rows)
                    {
                        if (row.Cells["status"].Value != null)
                        {
                            string currentStatus = row.Cells["status"].Value.ToString();
                            switch (currentStatus)
                            {
                                case "open":
                                    row.Cells["status"].Value = "Открыт";
                                    break;
                                case "cooking":
                                    row.Cells["status"].Value = "Готовится";
                                    break;
                                case "ready":
                                    row.Cells["status"].Value = "Готов";
                                    break;
                            }
                        }
                    }
                }
            }
        }

        private void btnRefreshKitchen_Click(object sender, EventArgs e)
        {
            LoadKitchenOrders();
        }
    }
}
