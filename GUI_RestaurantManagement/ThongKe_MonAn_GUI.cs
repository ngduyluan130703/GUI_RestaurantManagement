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
using DTO_RestaurantManagement;

namespace GUI_RestaurantManagement
{
    public partial class ThongKe_MonAn_GUI : Form
    {
        ThongKe_MonAn_DAL thongKe_MonAn_DAL = new ThongKe_MonAn_DAL();
        DataUtil util = new DataUtil();
        MainMenu_ForAdminGUI forAdminGUI;

        public ThongKe_MonAn_GUI(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            setUpControlers();
            forAdminGUI = form;
        }

        void setUpControlers()
        {
            dtpEnd.MaxDate = DateTime.Today;
            dgvDishes.ReadOnly = true;
            dgvDishes.AllowUserToAddRows = false;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }

        void loadDishes(int type)
        {
            if(type == 0)
            {
                dgvDishes.DataSource = thongKe_MonAn_DAL.GetThongKe_MonAn_DTOs();
            }
            else if(type == 1)
            {
                dgvDishes.DataSource = thongKe_MonAn_DAL.GetThongKe_MonAn_DTOs(dtpStart.Value, dtpEnd.Value);
            }
        }

        private void ThongKe_MonAn_GUI_Load(object sender, EventArgs e)
        {
            loadDishes(0);
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            loadDishes(1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadDishes(0);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable tbl = new DataTable();

            foreach (DataGridViewColumn column in dgvDishes.Columns)
            {
                tbl.Columns.Add(column.HeaderText, column.ValueType);
            }

            foreach (DataGridViewRow row in dgvDishes.Rows)
            {
                if (row.IsNewRow) continue;
                DataRow dataRow = tbl.NewRow();
                foreach (DataGridViewCell cell in row.Cells)
                {
                    dataRow[cell.ColumnIndex] = cell.Value;
                }
                tbl.Rows.Add(dataRow);
            }

            DataColumn col = new DataColumn("STT", typeof(int));
            tbl.Columns.Add(col);
            col.SetOrdinal(0);
            for (int i = 0; i < tbl.Rows.Count; i++)
            {
                tbl.Rows[i]["STT"] = i;
            }

            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("whatever", "testvalue");

            WordExport wordExport = new WordExport(Application.StartupPath + "/Mau.docx", true);
            wordExport.WriteFields(dic);
            wordExport.WriteDataTable(tbl, 1);
            MessageBox.Show("Done!");
        }
    }
}
