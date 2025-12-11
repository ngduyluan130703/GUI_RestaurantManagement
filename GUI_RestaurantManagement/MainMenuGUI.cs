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
    public partial class MainMenuGUI : Form
    {
        string id, fname, role;
        LogInGUI form;

        public MainMenuGUI(string _id, string _fname, string _role, LogInGUI form)
        {
            InitializeComponent();
            this.form = form;
            id = _id;
            fname = _fname;
            role = _role;
            btnGreeting.Text = "Xin chào " + fname;
        }

        private void MainMenuGUI_Load(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            form.Show();
            Close();
        }

        private void xemLịchĐặtTrướcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReservationManagementGUI form = new ReservationManagementGUI(this);
            form.Show();
        }

        private void quảnLíBànToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChooseTableGUI form = new ChooseTableGUI(this);
            form.Show();
        }

        private void quảnLíĐặtBànToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BuyTicketGUI form = new BuyTicketGUI(id);
            form.Show();
            
        }
    }
}
