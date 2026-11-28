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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            btnAdminPanel.Visible = UserSession.HasAccess("Администратор");
            btnKitchen.Visible = UserSession.CanViewKitchen();
            btnOrders.Visible = UserSession.CanManageOrders();

            lblUserName.Text = UserSession.FullName + " (" + UserSession.Role + ")";

            this.Text = $"Ресторан «Вкусный дом» — {UserSession.FullName} ({UserSession.Role})";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.UserId = 0;
            UserSession.FullName = null;
            UserSession.Role = null;

            var login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            var ordersForm = new OrdersForm();
            ordersForm.ShowDialog();
        }

        private void btnKitchen_Click(object sender, EventArgs e)
        {
            var kitchenForm = new KitchenForm();
            kitchenForm.ShowDialog();
        }

        private void btnAdminPanel_Click(object sender, EventArgs e)
        {
            // Проверка на всякий случай (защита в глубину)
            if (!UserSession.HasAccess("Администратор") && !UserSession.HasAccess("Менеджер"))
            {
                MessageBox.Show("У вас нет прав!");
                return;
            }
            var adminForm = new AdminForm();
            adminForm.ShowDialog(); // ShowDialog блокирует главное окно, пока не закроют это
        }
    }
}
