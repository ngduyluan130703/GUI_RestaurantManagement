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
    public partial class QuanLi_BanGUI : Form
    {
        MainMenu_ForAdminGUI forAdminGUI;
        CRUD_Table_DAL crudTable = new CRUD_Table_DAL();
        DataUtil dataUtil = new DataUtil();
        CRUD_Tag_DAL crudTag = new CRUD_Tag_DAL();
        public QuanLi_BanGUI(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            forAdminGUI = form;
        }


        private void LoadSeatsToComboBox()
        {
            var allTables = crudTable.GetAllTables();
            var seatsList = allTables
                            .Select(t => t.noseats)
                            .Distinct()
                            .OrderBy(s => s)
                            .ToList();

            cbSort.Items.Clear();
            cbSort.Items.Add("Tất cả");
            cbSort.Items.AddRange(seatsList.Select(s => s.ToString()).ToArray());

            cbSort.SelectedIndex = 0;
        }

        private void loadTags()
        {
            List<Tag> lst = crudTag.GetListTags();
            for (int i = 0; i < lst.Count; i++)
            {
                cbCacLoaiBan.Items.Add(lst[i]._name);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (dtgTableList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một bàn từ danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbCacLoaiBan.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một loại bàn để thêm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedTableId = dtgTableList.SelectedRows[0].Cells["Mã Bàn"].Value.ToString();

            var tag = crudTag.GetListTags().FirstOrDefault(t => t._name == cbCacLoaiBan.SelectedItem.ToString());

            if (tag == null)
            {
                MessageBox.Show("Không tìm thấy thông tin loại bàn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                crudTable.AddTableTag(selectedTableId, tag.id_tag);

                MessageBox.Show("Thêm loại bàn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var tagsQuery = crudTable.GetTagsByTableId(selectedTableId);
                cbLoaiBan.Items.Clear();
                cbLoaiBan.Items.AddRange(tagsQuery.Select(t => t._name).ToArray());

                if (cbLoaiBan.Items.Count > 0)
                {
                    cbLoaiBan.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm loại bàn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {

            if (dtgTableList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một bàn từ danh sách.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbLoaiBan.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một loại bàn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedTableId = dtgTableList.SelectedRows[0].Cells["Mã Bàn"].Value.ToString();

            var tag = crudTable.GetTagsByTableId(selectedTableId)
                .FirstOrDefault(t => t._name == cbLoaiBan.SelectedItem.ToString());

            if (tag == null)
            {
                MessageBox.Show("Không tìm thấy thông tin loại bàn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                crudTable.RemoveTableTag(selectedTableId, tag.id_tag);

                MessageBox.Show("Xóa loại bàn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var tagsQuery = crudTable.GetTagsByTableId(selectedTableId);
                cbLoaiBan.Items.Clear();
                cbLoaiBan.Items.AddRange(tagsQuery.Select(t => t._name).ToArray());

                if (cbLoaiBan.Items.Count > 0)
                {
                    cbLoaiBan.SelectedIndex = 0;
                }
                else
                {
                    cbLoaiBan.SelectedItem = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa loại bàn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgTableList_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            string selectedTableId = dtgTableList.Rows[e.RowIndex].Cells["Mã Bàn"].Value.ToString();

            var tagsQuery = crudTable.GetTagsByTableId(selectedTableId);
            if (tagsQuery == null || !tagsQuery.Any())
            {
                MessageBox.Show("Không tìm thấy loại bàn nào cho bàn này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbLoaiBan.Items.Clear();
                return;
            }

            cbLoaiBan.Items.Clear();
            cbLoaiBan.Items.AddRange(tagsQuery.Select(tag => tag._name).ToArray());

            if (cbLoaiBan.Items.Count > 0)
            {
                cbLoaiBan.SelectedIndex = 0;
            }
        }

        private void cbSort_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbSort.SelectedItem != null)
            {
                try
                {
                    var allTables = crudTable.GetAllTables();

                    if (allTables == null || !allTables.Any())
                    {
                        MessageBox.Show("Không có dữ liệu bàn để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var filteredData = cbSort.SelectedItem.ToString() == "Tất cả"
                        ? allTables
                        : allTables.Where(t => t.noseats == int.Parse(cbSort.SelectedItem.ToString()));

                    DataTable filteredTable = dataUtil.ConvertToDataTable(filteredData);

                    if (filteredTable.Columns.Contains("id_table"))
                        filteredTable.Columns["id_table"].ColumnName = "Mã Bàn";
                    if (filteredTable.Columns.Contains("noseats"))
                        filteredTable.Columns["noseats"].ColumnName = "Số Ghế";
                    if (filteredTable.Columns.Contains("status"))
                        filteredTable.Columns["status"].ColumnName = "Trạng thái";
                    dtgTableList.DataSource = filteredTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void QuanLi_BanGUI_Load_1(object sender, EventArgs e)
        {
            loadTags();
            LoadSeatsToComboBox();
        }
    }
}
