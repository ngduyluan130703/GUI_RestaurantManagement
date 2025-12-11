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
    public partial class QuanLi_Tag : Form
    {
        MainMenu_ForAdminGUI forAdminGUI;
        CRUD_Tag_DAL crudTag = new CRUD_Tag_DAL();
        DataUtil dataUtil = new DataUtil();
        private int windowWidth;
        private bool isEditMode = false;
        private string selectedTagId = null;

        public QuanLi_Tag(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            forAdminGUI = form;
            this.windowWidth = this.Width;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }

        private void dtgTagList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void QuanLi_Tag_Load(object sender, EventArgs e)
        {

            loadAllTags();
            AdjustFormForAction(false);
        }
        void loadAllTags()
        {
            DataTable data = dataUtil.ConvertToDataTable(crudTag.getAllTags());
            data.Columns[0].ColumnName = "Mã Tag";
            data.Columns[1].ColumnName = "Loại hình bàn";
            dtgTagList.DataSource = data;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AdjustFormForAction(true);
            txtLoaiBan.Text = string.Empty;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dtgTagList.SelectedRows.Count > 0)
            {
                var selectedRow = dtgTagList.SelectedRows[0];
                selectedTagId = selectedRow.Cells["Mã Tag"].Value?.ToString();
                string tagName = selectedRow.Cells["Loại hình bàn"].Value?.ToString();

                if (!string.IsNullOrEmpty(selectedTagId))
                {
                    txtLoaiBan.Text = tagName;
                    isEditMode = true;
                    AdjustFormForAction(true);
                }
                else
                {
                    MessageBox.Show("Không thể xác định Tag được chọn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một Tag để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dtgTagList.SelectedRows.Count > 0)
            {
                var selectedRow = dtgTagList.SelectedRows[0];
                string tagIdToDelete = selectedRow.Cells["Mã Tag"].Value?.ToString();

                if (!string.IsNullOrEmpty(tagIdToDelete))
                {
                    var confirmResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa Tag với mã: {tagIdToDelete}?",
                                                        "Xác nhận xóa",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Question);

                    if (confirmResult == DialogResult.Yes)
                    {
                        try
                        {
                            crudTag.DeleteTag(tagIdToDelete);
                            MessageBox.Show("Xóa Tag thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            loadAllTags();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Đã xảy ra lỗi khi xóa Tag: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xác định Tag để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một Tag để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void AdjustFormForAction(bool isCreateOrEdit)
        {
            if (isCreateOrEdit)
            {
                this.Width = windowWidth;
                gbTags.Width = windowWidth - 30;
                label1.Visible = true;
                txtLoaiBan.Visible = true;
                btnSave.Visible = true;
            }
            else
            {
                this.Width = 300;
                gbTags.Width = dtgTagList.Width + 30;
                label1.Visible = false;
                txtLoaiBan.Visible = false;
                btnSave.Visible = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLoaiBan.Text))
            {
                MessageBox.Show("Vui lòng nhập loại hình bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isEditMode)
            {
                try
                {
                    crudTag.UpdateTag(selectedTagId, txtLoaiBan.Text);
                    MessageBox.Show("Cập nhật Tag thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadAllTags();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                string newTagId = GenerateNewTagId();
                try
                {
                    crudTag.AddTag(newTagId, txtLoaiBan.Text);
                    MessageBox.Show("Thêm Tag mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadAllTags();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ResetForm()
        {
            txtLoaiBan.Text = string.Empty;
            isEditMode = false;
            selectedTagId = null;
            AdjustFormForAction(false);
        }

        private string GenerateNewTagId()
        {
            var lastRow = dtgTagList.Rows.Cast<DataGridViewRow>()
                                         .Where(r => !r.IsNewRow)
                                         .LastOrDefault();

            if (lastRow != null && lastRow.Cells["Mã Tag"].Value is string lastTagId && lastTagId.StartsWith("TAG"))
            {
                string numericPart = lastTagId.Substring(3);
                if (int.TryParse(numericPart, out int lastNumber))
                {
                    return $"TAG{lastNumber + 1}";
                }
            }
            return "TAG1";
        }
    }
}
