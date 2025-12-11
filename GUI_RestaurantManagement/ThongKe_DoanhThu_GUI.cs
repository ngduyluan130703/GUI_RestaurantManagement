using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL_RestaurantManagement;
using Syncfusion.XlsIO;

namespace GUI_RestaurantManagement
{
    public partial class ThongKe_DoanhThu_GUI : Form
    {
        ThongKe_DoanhThu_DAL ThongKe_DoanhThu_DAL = new ThongKe_DoanhThu_DAL();
        MainMenu_ForAdminGUI forAdminGUI;
        DataUtil util = new DataUtil();

        public ThongKe_DoanhThu_GUI(MainMenu_ForAdminGUI form)
        {
            InitializeComponent();
            forAdminGUI = form;
            dtpFromDate.MaxDate = DateTime.Today;
            dtpToDate.MaxDate = DateTime.Today;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            forAdminGUI.Show();
            Close();
        }


        void loadReceipts(int type)
        {
            if (type == 0)
            {
                dtgReceiptList.DataSource = ThongKe_DoanhThu_DAL.GetThongKe_Receipts();
            }
            else if (type == 1)
            {
                dtgReceiptList.DataSource = ThongKe_DoanhThu_DAL.GetThongKe_ReceiptsByDate(dtpFromDate.Value, dtpToDate.Value);
            }
            int rowCount = dtgReceiptList.Rows.Count - (dtgReceiptList.AllowUserToAddRows ? 1 : 0);

            lbReceiptCount.Text = rowCount.ToString();

            double totalRevenue = 0;

            for (int i = 0; i < rowCount; i++)
            {
                var cellValue = dtgReceiptList.Rows[i].Cells["Tổng tiền"].Value;

                if (cellValue != null && double.TryParse(cellValue.ToString(), out double value))
                {
                    totalRevenue += value;
                }
            }

            lbDoanhThu.Text = $"Tổng doanh thu: {totalRevenue:C} VNĐ";
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            loadReceipts(1);
        }

        private void ThongKe_DoanhThu_GUI_Load(object sender, EventArgs e)
        {
            loadReceipts(0);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc muốn xuất file Excel không?", "Xác nhận xuất file", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (dtgReceiptList.Rows.Count == 0)
                {
                    MessageBox.Show("Không có hóa đơn nào để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string templatePath = Path.Combine(Application.StartupPath, "template_file.xlsx");
                    if (!File.Exists(templatePath))
                    {
                        MessageBox.Show("Không tìm thấy file template!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string outputDir = Path.Combine(Application.StartupPath, "ExportedFiles");
                    Directory.CreateDirectory(outputDir);
                    string outputFile = Path.Combine(outputDir, $"ThongKe_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

                    using (ExcelEngine excelEngine = new ExcelEngine())
                    {
                        IApplication application = excelEngine.Excel;
                        application.DefaultVersion = ExcelVersion.Excel2016;

                        using (FileStream templateStream = new FileStream(templatePath, FileMode.Open, FileAccess.Read))
                        {
                            IWorkbook workbook = application.Workbooks.Open(templateStream);
                            IWorksheet worksheet = workbook.Worksheets[0];

                            worksheet.Replace("%NgayThangNam", DateTime.Now.ToString("dd/MM/yyyy"));
                            worksheet.Replace("%DoanhThu", lbDoanhThu.Text.Replace("Tổng doanh thu: ", ""));
                            worksheet.Replace("%TongSoHD", dtgReceiptList.Rows.Count.ToString());

                            int startRow = 8;
                            int stt = 1;

                            foreach (DataGridViewRow row in dtgReceiptList.Rows)
                            {
                                if (row.IsNewRow) continue;

                                worksheet[startRow, 1].Text = stt.ToString();
                                worksheet[startRow, 2].Text = row.Cells["Mã hóa đơn"].Value?.ToString();
                                worksheet[startRow, 3].Text = row.Cells["Số điện thoại"].Value?.ToString();
                                worksheet[startRow, 4].Text = row.Cells["Nhân viên"].Value?.ToString();
                                worksheet[startRow, 5].Text = row.Cells["Menu"].Value?.ToString();
                                if (row.Cells["Ngày"].Value is DateTime dateValue)
                                {
                                    worksheet[startRow, 6].Text = dateValue.ToString("dd/MM/yyyy");
                                }
                                else
                                {
                                    worksheet[startRow, 6].Text = string.Empty;
                                }
                                worksheet[startRow, 7].Text = row.Cells["Phương thức thanh toán"].Value?.ToString();
                                worksheet[startRow, 8].Number = Convert.ToDouble(row.Cells["Số người"].Value ?? 0);
                                worksheet[startRow, 9].Number = Convert.ToDouble(row.Cells["Tổng tiền"].Value ?? 0);

                                startRow++;
                                stt++;
                            }

                            using (FileStream outputStream = new FileStream(outputFile, FileMode.Create, FileAccess.Write))
                            {
                                workbook.SaveAs(outputStream);
                            }
                        }
                    }

                    MessageBox.Show($"Xuất file thành công!\nFile được lưu tại: {outputFile}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(outputFile);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xuất Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
