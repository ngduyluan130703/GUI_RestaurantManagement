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
    public partial class AccountManagementGUI : Form
    {
        MainMenu_ForAdminGUI forAdminGUI;
        EmployeeDAL employeeDAL = new EmployeeDAL();
        DataUtil dataUtil = new DataUtil();

        int currentRow = -1;
        int currentColumn = -1;

        public AccountManagementGUI(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            this.forAdminGUI = form;
            dgvAccount.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddAccountGUI form = new AddAccountGUI(1, btnAdd);
            btnAdd.Enabled = false;
            form.Show();
        }

        private void AccountManagementGUI_Load(object sender, EventArgs e)
        {
            loadAllEmployee();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }

        void loadAllEmployee()
        {
            DataTable data = dataUtil.ConvertToDataTable(employeeDAL.getAllEmployee());
            data.Columns[0].ColumnName = "Mã nhân viên";
            data.Columns[1].ColumnName = "Họ và tên";
            data.Columns[2].ColumnName = "Địa chỉ";
            data.Columns[3].ColumnName = "Số điện thoại";
            data.Columns[4].ColumnName = "Ngày sinh";
            data.Columns[5].ColumnName = "Loại tài khoản";
            data.Columns[6].ColumnName = "Mật khẩu";
            dgvAccount.DataSource = data;
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(currentRow != -1)
            {
                string id = dgvAccount.Rows[currentRow].Cells[0].Value.ToString();
                string fname = dgvAccount.Rows[currentRow].Cells[1].Value.ToString();
                string address = dgvAccount.Rows[currentRow].Cells[2].Value.ToString();
                string phonenumber = dgvAccount.Rows[currentRow].Cells[3].Value.ToString();
                DateTime dob = DateTime.Parse(dgvAccount.Rows[currentRow].Cells[4].Value.ToString());
                string role = dgvAccount.Rows[currentRow].Cells[5].Value.ToString();
                string password = dgvAccount.Rows[currentRow].Cells[6].Value.ToString();

                Employee emp = new Employee
                {
                    id_employee = id,
                    fname = fname,
                    _address = address,
                    phone_number = phonenumber,
                    dob = dob,
                    _role = role,
                    _password = password
                };

                AddAccountGUI form = new AddAccountGUI(2, emp, btnUpdate);
                form.Show();
            }
            else
                MessageBox.Show("Bạn hãy nhấp chọn 1 tài khoản để thực hiện cập nhật");
        }

        private void dgvAccount_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            currentColumn = e.ColumnIndex;
            currentRow = e.RowIndex;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            loadAllEmployee();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentRow != -1)
            {
                DialogResult result = MessageBox.Show("Xác nhận xóa tài khoản?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string id = dgvAccount.Rows[currentRow].Cells[0].Value.ToString();
                    employeeDAL.deleteEmployee(id);
                    loadAllEmployee();
                }
            }
            else
                MessageBox.Show("Bạn hãy nhấp chọn 1 tài khoản để thực hiện xóa");
            
        }
    }
}
