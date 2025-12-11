using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL_RestaurantManagement;

namespace GUI_RestaurantManagement
{
    public partial class ThongKe_Menu_GUI : Form
    {
        ThongKe_Menu_DAL thongKe_Menu_DAL = new ThongKe_Menu_DAL();
        MainMenu_ForAdminGUI forAdminGUI;

        public ThongKe_Menu_GUI(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            setUpControlers();
            forAdminGUI = form;
        }

        void setUpControlers()
        {
            dtpEnd.MaxDate = DateTime.Today;
            dgvMenus.ReadOnly = true;
            dgvMenus.AllowUserToAddRows = false;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }

        void loadThongKeMenu(int type)
        {
            if(type == 0)
            {
                dgvMenus.DataSource = thongKe_Menu_DAL.getThongKeMenu();
            }
            else if(type == 1)
            {
                dgvMenus.DataSource = thongKe_Menu_DAL.getThongKeMenu(dtpStart.Value, dtpEnd.Value);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            loadThongKeMenu(1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadThongKeMenu(0);
        }

        private void ThongKe_Menu_GUI_Load(object sender, EventArgs e)
        {
            loadThongKeMenu(0);
        }
    }
}
