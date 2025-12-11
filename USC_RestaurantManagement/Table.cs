using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace USC_RestaurantManagement
{
    public partial class Table : UserControl
    {
        public string id;
        public string id_hoaDon;
        public bool status;
        public DateTime endTime;
        public Button button;
        public Table(string id, string id_hoaDon, bool status, DateTime endTime)
        {
            InitializeComponent();
            this.id = id;
            this.id_hoaDon = id_hoaDon;
            this.endTime = endTime;
            this.status = status;
            button = btnXemChiTiet;
            setUp();
            
        }

        public Table(string id, bool status)
        {
            InitializeComponent();
            this.id = id;
            this.status = status;
            button = btnXemChiTiet;
            setUp();

        }

        void setUp()
        {
            groupBox1.Text = id;
            if (status)
                lbStatus.Text = "Còn trống";
            else
            {
                lbStatus.Text = "Bận";
                if (endTime >= DateTime.Now)
                {
                    lbEndtime.Text = endTime.ToString("hh:mm tt");
                }
                else
                {
                    lbEndtime.Text = "QUÁ GIỜ!";
                    lbEndtime.ForeColor = Color.Red;
                }
                    
            }
        }

        public delegate void SubmitClickedHandler(object sender, EventArgs e);
        public event SubmitClickedHandler SubmitClicked;

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (SubmitClicked != null)
            {
                SubmitClicked(sender, e);
            }
        }
    }
}
