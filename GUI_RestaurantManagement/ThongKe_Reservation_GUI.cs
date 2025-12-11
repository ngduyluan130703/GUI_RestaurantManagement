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
    public partial class ThongKe_Reservation_GUI : Form
    {
        ThongKe_Reservation_DAL thongKe_Reservation_DAL = new ThongKe_Reservation_DAL();
        MainMenu_ForAdminGUI forAdminGUI;
        public ThongKe_Reservation_GUI(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            setUpControlers();
            forAdminGUI = form;
        }

        void setUpControlers()
        {
            dtpEnd.MaxDate = DateTime.Today;
            dgvReservations.ReadOnly = true;
            dgvReservations.AllowUserToAddRows = false;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            loadThongKeMenu(1);
        }

        void loadThongKeMenu(int type)
        {
            if (type == 0)
            {
                dgvReservations.DataSource = thongKe_Reservation_DAL.getThongKeReservation();
            }
            else if (type == 1)
            {
                dgvReservations.DataSource = thongKe_Reservation_DAL.getThongKeReservation(dtpStart.Value, dtpEnd.Value);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadThongKeMenu(0);
        }

        private void ThongKe_Reservation_GUI_Load(object sender, EventArgs e)
        {
            loadThongKeMenu(0);
        }
    }
}
