using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL_RestaurantManagement;
namespace GUI_RestaurantManagement
{
    public partial class QuanLi : Form
    {
        MainMenu_ForAdminGUI forAdminGUI;
        CRUD_Menu_DAL menus = new CRUD_Menu_DAL();
        public QuanLi(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            forAdminGUI = form;
            loadMenus();
        }


        public void loadMenus()
        {
            dgvMenus.Rows.Clear();
            var result = menus.GetMenus();
            foreach (var menu in result)
            {
                dgvMenus.Rows.Add(menu.id_menu, menu._name, menu._description, string.Format(new CultureInfo("vi-VN"), "{0:C0}", menu.price));
            }


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtName.Enabled = true;
            txtPrice.Enabled = true;
            rdDes.Enabled = true;
            txtName.Focus();

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(rdDes.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!float.TryParse(txtPrice.Text, out float price) || price <= 0)
            {
                MessageBox.Show("Vui lòng nhập thông tin đầy đủ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            try
            {
                menus.InsertMenu(txtName.Text.Trim(), rdDes.Text.Trim(), price);

                MessageBox.Show("Thêm menu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                loadMenus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi thêm menu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtName.Text = string.Empty;
            txtPrice.Text = string.Empty;
            rdDes.Text = string.Empty;
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtName.Enabled = false;
            txtPrice.Enabled = false;
            rdDes.Enabled = false;
            if (dgvMenus.SelectedCells.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một menu để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var index = dgvMenus.SelectedCells[0].RowIndex;

            string id = dgvMenus.Rows[index].Cells[0].Value.ToString();
            if (id != null)
            {
                menus.DeleteMenu(id);
                MessageBox.Show("Xóa menu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();

                loadMenus();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if(txtName.Text != "" && txtPrice.Text != "" && rdDes.Text != "")
            {
                txtName.Enabled = true;
                txtPrice.Enabled = true;
                rdDes.Enabled = true;
                if (dgvMenus.SelectedCells.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn một menu để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var index = dgvMenus.SelectedCells[0].RowIndex;
                string id = dgvMenus.Rows[index].Cells[0].Value.ToString().Trim();
                string name = txtName.Text.ToString().Trim();
                string des = rdDes.Text.ToString().Trim();
                string priceString = txtPrice.Text.ToString().Trim();
                string cleanPrice = priceString.Replace(".", "").Replace("₫", "").Trim();
                float price = float.Parse(cleanPrice);
                if (id != null)
                {

                    menus.UpdateMenu(id, name, des, price);
                    MessageBox.Show("Sửa menu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    loadMenus();
                }
            }
        }

        private void dgvMenus_SelectionChanged(object sender, EventArgs e)
        {
            
            
                
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void QuanLi_Load(object sender, EventArgs e)
        {

        }

        private void dgvMenus_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            if (index >= 0 && index < dgvMenus.Rows.Count - 1)
            {
                DataGridViewRow selectedRow = dgvMenus.Rows[index];
                txtName.Text = selectedRow.Cells[1].Value?.ToString() ?? "";
                rdDes.Text = selectedRow.Cells[2].Value?.ToString() ?? "";
                string priceString = dgvMenus.Rows[index].Cells[3].Value.ToString().Trim();
                string cleanPrice = priceString.Replace(".", "").Replace("₫", "").Trim();
                txtPrice.Text = cleanPrice;
            }
            return;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }
    }
}
