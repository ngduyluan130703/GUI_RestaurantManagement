using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace USC_RestaurantManagement
{
    public partial class UserControl1: UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
        }

        public string phonenumber
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }

        public string password
        {
            get { return txtPassword.Text; }
            set { txtPassword.Text = value; }
        }
        private void UserControl1_Load(object sender, EventArgs e)
        {
            this.txtPassword.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0)
            {
                MessageBox.Show("Hãy nhập số điện thoại!"); return;
            }    

            if (txtPassword.Text.Length == 0)
            {
                MessageBox.Show("Hãy nhập mật khẩu!"); return;
            }    
            OnSubmitClicked(sender, e);
        }

        public delegate void SubmitClickedHandler(object sender, EventArgs e);

        public event SubmitClickedHandler SubmitClicked;

        public virtual void OnSubmitClicked(object sender, EventArgs e)
        {
            if (SubmitClicked != null)
                SubmitClicked(sender, e);
        }


        public event SubmitClickedHandler QuitClicked;

        public virtual void OnQuitClicked(object sender, EventArgs e)
        {
            if (QuitClicked != null)
                QuitClicked(sender, e);
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            OnQuitClicked(sender, e);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    }
}
