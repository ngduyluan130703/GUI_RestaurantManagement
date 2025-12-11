using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_RestaurantManagement
{
    public partial class MainMenu_ForAdminGUI : Form
    {
        string id;
        string name;
        string role = "Admin";
        LogInGUI form;
        public MainMenu_ForAdminGUI(string id, string name, LogInGUI form)
        {
            InitializeComponent();
            this.form = form;
            this.id = id;
            this.name = name;
            btnGreeting.Text = "Xin chào: " + name;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mónĂnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLi_MonAnGUI form = new QuanLi_MonAnGUI(this);
            form.Show();
            this.Hide();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLi form = new QuanLi(this);
            form.Show();
            this.Hide();
        }

        private void bànToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLi_BanGUI form = new QuanLi_BanGUI(this);
            form.Show();
            this.Hide();
        }

        private void tagToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLi_Tag form = new QuanLi_Tag(this);
            form.Show();
            this.Hide();
        }

        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AccountManagementGUI form = new AccountManagementGUI(this);
            form.Show();
            this.Hide();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            form.Show();
            Close();
        }

        private void lịchĐặtTrướcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReservationManagementGUI form = new ReservationManagementGUI(this);
            form.Show();
            this.Hide();
        }

        private void doanhThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ThongKe_DoanhThu_GUI form = new ThongKe_DoanhThu_GUI(this);
            form.Show();
            Hide();
        }

        private void mónĂnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ThongKe_MonAn_GUI form = new ThongKe_MonAn_GUI(this);
            form.Show();
            Hide();
        }

        private void menuToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ThongKe_Menu_GUI form = new ThongKe_Menu_GUI(this);
            form.Show();
            Hide();
        }

        private void lịchĐặtTrướcToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ThongKe_Reservation_GUI form = new ThongKe_Reservation_GUI(this);
            form.Show();
            Hide();
        }
    }
}
