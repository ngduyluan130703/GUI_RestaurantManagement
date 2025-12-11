using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL_RestaurantManagement;
using static System.Net.Mime.MediaTypeNames;
using DrawingImage = System.Drawing.Image;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace GUI_RestaurantManagement
{
    public partial class QuanLi_MonAnGUI : Form
    {
        MainMenu_ForAdminGUI forAdminGUI;
        CRUD_Dish_DAL dishs = new CRUD_Dish_DAL();
        CRUD_Menu_DAL menu = new CRUD_Menu_DAL();
        public QuanLi_MonAnGUI(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            forAdminGUI = form;
            txtImage.Enabled = false;
            loadDish();
            loadMenus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }

        public void loadMenus()
        {
            cbMenu.Items.Clear();
            var listMenu = menu.GetMenus();
            if (listMenu != null)
            {
                foreach (var menu in listMenu)
                {
                    cbMenu.Items.Add(new KeyValuePair<string, string>(menu.id_menu, menu._name));
                }
                cbMenu.SelectedIndex = 0;
                cbMenu.DisplayMember = "Value";
                cbMenu.ValueMember = "Key";
            }
        }

        public void loadDish()
        {
            dgvDish.Rows.Clear();
            var result = dishs.GetDishes();
            foreach (var item in result)
            {
                dgvDish.Rows.Add(item.IdDish, item.NameDish, string.Format(new CultureInfo("vi-VN"), "{0:C0}", item.Price), item.Menu);
            }
            dgvDish.AllowUserToAddRows = false;
        }

        public void ClearFields()
        {
            txtName.Clear();
            txtPrice.Clear();
        }

        private void dgvMenus_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDish_SelectionChanged(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPrice.Clear();

            if (dgvDish.SelectedCells.Count == 0)
            {
                ClearFields();
                return;
            }

            int index = dgvDish.SelectedCells[0].RowIndex;
            if (index < 0 || index >= dgvDish.Rows.Count)
            {
                ClearFields();
                return;
            }

            DataGridViewRow selectedRow = dgvDish.Rows[index];
            string idDish = selectedRow.Cells[0].Value?.ToString() ?? "";
            txtName.Text = selectedRow.Cells[1].Value?.ToString() ?? "";

            string priceString = selectedRow.Cells[2].Value?.ToString()?.Trim() ?? "";
            string cleanPrice = priceString.Replace(".", "").Replace("₫", "").Trim();
            txtPrice.Text = cleanPrice;

            cbMenu.Text = selectedRow.Cells[3].Value?.ToString() ?? "";

            var dish = dishs.getDishWitdId(idDish);
            if (dish == null)
            {
                MessageBox.Show("Không tìm thấy thông tin món ăn.", "Thông báo");
                return;
            }

            if (!string.IsNullOrEmpty(dish._image1?.ToString()))
            {
                txtImage.Text = dish._image1.ToString();
            }
            else
            {
                txtImage.Clear();
            }

            // Hiển thị ảnh nếu tồn tại
            if (dish._image1 != null)
            {
                using (MemoryStream ms = new MemoryStream(dish._image1.ToArray()))
                {
                    picDish.Image = System.Drawing.Image.FromStream(ms); // Sửa lỗi namespace
                }
            }
            else
            {
                picDish.Image = null; // Xóa ảnh cũ nếu không có ảnh mới
                MessageBox.Show("Ảnh không tồn tại cho món ăn này.", "Thông báo");
            }
        }


        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp;)|*.jpg; *.jpeg; *.gif; *.bmp;";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtImage.Text = dlg.FileName;
                picDish.Image = new Bitmap(dlg.FileName);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtName.Focus();
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
               string.IsNullOrWhiteSpace(txtPrice.Text) ||
               string.IsNullOrWhiteSpace(cbMenu.Text) ||
               string.IsNullOrWhiteSpace(txtImage.Text))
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


                if (cbMenu.SelectedItem is KeyValuePair<string, string> selectedItem)
                {
                    string idMenu = selectedItem.Key;
                    dishs.InsertDish(txtName.Text.ToString().Trim(), float.Parse(txtPrice.Text.Trim()), txtImage.Text.ToString().Trim(), idMenu);
                    MessageBox.Show("Thêm menu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    loadDish();
                    loadMenus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi thêm menu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDish.SelectedCells.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một menu để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var index = dgvDish.SelectedCells[0].RowIndex;

            string id = dgvDish.Rows[index].Cells[0].Value.ToString();
            if (id != null)
            {
                dishs.DeleteDish(id);
                MessageBox.Show("Xóa menu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                loadMenus();
                loadDish();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if(txtImage.Text != "" && txtName.Text != "" && txtPrice.Text != "")
            {
                if (dgvDish.SelectedCells.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn một dish để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var index = dgvDish.SelectedCells[0].RowIndex;
                string id = dgvDish.Rows[index].Cells[0].Value.ToString().Trim();
                string name = txtName.Text.ToString().Trim();
                string priceString = txtPrice.Text.ToString().Trim();
                string cleanPrice = priceString.Replace(".", "").Replace("₫", "").Trim();
                float price = float.Parse(cleanPrice);
                string image = txtImage.Text.ToString().Trim();
                if (id != null)
                {
                    if (dishs.UpdateDish(id, name, price, image))
                    {
                        MessageBox.Show("Sửa món ăn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        loadMenus();
                        loadDish();
                    }
                    else
                        MessageBox.Show("Sửa món ăn không thành công, vui lòng thử lại sau.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }
    }
}
