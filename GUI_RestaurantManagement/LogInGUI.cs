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
    public partial class LogInGUI : Form
    {

        public bool UserSuccessfullyAuthenticated { get; private set; }
        public string id;
        public string role;
        public string name;
        EmployeeDAL employeeDAL = new EmployeeDAL();
        public LogInGUI()
        {
            InitializeComponent();
            UserSuccessfullyAuthenticated = false;
        }

        private void userControl11_Load(object sender, EventArgs e)
        {
            
        }


        private void userControl11_SubmitClicked(object sender, EventArgs e)
        {
           
        }

        private void LogInGUI_Load(object sender, EventArgs e)
        {
        }

        private void userControl11_Load_1(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void userControl11_SubmitClicked_1(object sender, EventArgs e)
        {
            Employee emp = employeeDAL.login(userControl11.phonenumber, userControl11.password);
            if (emp != null)
            {
                UserSuccessfullyAuthenticated = true;
                id = emp.id_employee;
                role = emp._role;
                name = emp.fname;
                if (role == "Admin" || role == "Manager")
                {
                    MainMenu_ForAdminGUI form = new MainMenu_ForAdminGUI(id, name, this);
                    form.Show();
                }
                else
                {
                    MainMenuGUI form = new MainMenuGUI(id, name, role, this);
                    form.Show();
                }
                Hide();
            }
            else
            {
                MessageBox.Show("Đăng nhập thất bại!");
            }
        }
    }
}
