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
    public partial class AddAccountGUI : Form
    {
        EmployeeDAL employeeDAL = new EmployeeDAL();
        int typeOfProcess = 0;
        string id;
        Button button;
        Employee employee;
        public AddAccountGUI(int typeOfProcess, Button button)//1 for add, 2 for update
        {
            InitializeComponent();
            this.typeOfProcess = typeOfProcess;
            this.button = button;
            button.Enabled = false;
            dtp_dob.Format = DateTimePickerFormat.Custom;
            dtp_dob.CustomFormat = "dd/MM/yyyy";
            cbb_role.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public AddAccountGUI(int typeOfProcess, Employee employee, Button button)//1 for add, 2 for update
        {
            InitializeComponent();
            this.employee = employee;
            this.typeOfProcess = typeOfProcess;
            this.button = button;
            button.Enabled = false;
            dtp_dob.Format = DateTimePickerFormat.Custom;
            dtp_dob.CustomFormat = "dd/MM/yyyy";
            txt_fname.Text = employee.fname;
            txt_address.Text = employee._address;
            txt_pnumber.Text = employee.phone_number;
            txt_password.Text = employee._password;
            txt_rpassword.Text = employee._password;
            dtp_dob.Value = employee.dob;
            cbb_role.Text = employee._role;
            label2.Text = "Sửa tài khoản";
        }

        private void AddAccountGUI_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (typeOfProcess == 1)
                addAccount();
            else if (typeOfProcess == 2)
                updateAccount();

        }

        void addAccount()
        {
            string fname = txt_fname.Text;
            string address = txt_address.Text;
            string phonenumber = txt_pnumber.Text;
            string password = txt_password.Text;
            string rpassword = txt_rpassword.Text;
            DateTime dob = dtp_dob.Value;
            string role = cbb_role.Text;
            if (fname == "" || address == "" || phonenumber == "" || password == "" || role == "")
                MessageBox.Show("Vui lòng điền đầy đủ thông tin cho tài khoản");
            else
            {
                if (!string.Equals(password, rpassword))
                {
                    MessageBox.Show("Nhập lại mật khẩu không khớp");
                    return;
                }
                if (employeeDAL.addEmployee(fname, address, phonenumber, dob, role, password))
                {
                    MessageBox.Show("Thêm tài khoản thất bại");
                    return;
                }
                else
                {
                    MessageBox.Show("Thêm tài khoản thành công");
                    button.Enabled = true;
                    Close();
                }
            }
        }
        void updateAccount()
        {
            string fname = txt_fname.Text;
            string address = txt_address.Text;
            string phonenumber = txt_pnumber.Text;
            string password = txt_password.Text;
            string rpassword = txt_rpassword.Text;
            DateTime dob = dtp_dob.Value;
            string role = cbb_role.Text;
            if (fname == "" || address == "" || phonenumber == "" || password == "" || role == "")
                MessageBox.Show("Vui lòng điền đầy đủ thông tin cho tài khoản");
            else
            {
                if (!string.Equals(password, rpassword))
                {
                    MessageBox.Show("Nhập lại mật khẩu không khớp");
                    return;
                }
                if (employeeDAL.updateEmployee(employee.id_employee, fname, address, phonenumber, dob, role, password))
                {
                    MessageBox.Show("Cập nhật tài khoản không thành công");
                    return;
                }
                else
                {
                    MessageBox.Show("Cập nhật tài khoản thành công");
                    button.Enabled = true;
                    Close();
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            button.Enabled = true;
            Close();
        }
    }
}
