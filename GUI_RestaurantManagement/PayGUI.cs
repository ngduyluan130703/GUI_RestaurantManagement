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
    public partial class PayGUI : Form
    {
        ReceiptDAL receiptDAL = new ReceiptDAL();
        Receipt receipt;
        float sideDishTotal;
        List<_Table> tables = new List<_Table>();
        Button button;
        TableDetails form;
        public PayGUI(Receipt receipt, float sideDishTotal, List<_Table> tables, Button button, TableDetails form)
        {
            InitializeComponent();
            this.receipt = receipt;
            this.sideDishTotal = sideDishTotal;
            this.tables = tables;
            this.button = button;
            this.form = form;
            rdoCash.Checked = true;
            txt_pnumber.KeyPress += txt_pnumber_KeyPress;
            button.Enabled = false;
            labelTotal.Text = (receipt.total + sideDishTotal).ToString();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            string paymentMethod = "";
            if (rdoBanking.Checked)
                paymentMethod = "Banking";
            else if (rdoCash.Checked)
                paymentMethod = "Cash";
            string pnumber = null;
            if(txt_pnumber.Text != "")
            {
                pnumber = txt_pnumber.Text;   
            }

            if (receiptDAL.updateReceipt(pnumber, sideDishTotal, paymentMethod, receipt.id_receipt, tables))
            {
                button.Enabled = true;
                form.Close();
                Close();
            }
            else
                MessageBox.Show("Thanh toán không thành công");
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            button.Enabled = true;
            Close();
        }

        private void txt_pnumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnXuatHD_Click(object sender, EventArgs e)
        {
            exportWord(receipt);
        }
        private void exportWord(Receipt receipt)
        {
            try
            {
                if (receipt != null)
                {

                    System.Data.DataTable dataTable = new System.Data.DataTable();
                    dataTable.Columns.Add("STT");
                    dataTable.Columns.Add("TEN");
                    dataTable.Columns.Add("SOLUONG");
                    dataTable.Columns.Add("DONGIA");
                    dataTable.Columns.Add("THANHTIEN");
                    float total_side_dish = 0;
                    MessageBox.Show(receipt.Side_dishes.Count().ToString());
                    for (int i = 0; i < receipt.Side_dishes.Count(); i++)
                    {
                        float soluong = (float)receipt.Side_dishes[i].number;
                        float thanhtien = (float)receipt.Side_dishes[i].Dish.price * soluong;
                        total_side_dish += thanhtien;
                        dataTable.Rows.Add(i + 1, receipt.Side_dishes[i].Dish._name, receipt.Side_dishes[i].number, String.Format("{0:0,0.00 VNĐ}", receipt.Side_dishes[i].Dish.price), String.Format("{0:0,0.00 VNĐ}", thanhtien));
                    }
                    dataTable.Rows.Add(receipt.Side_dishes.Count() + 1, receipt.Menu._name, receipt.nopeople, String.Format("{0:0,0.00 VNĐ}", receipt.Menu.price), String.Format("{0:0,0.00 VNĐ}", receipt.nopeople * receipt.Menu.price));


                    Dictionary<string, string> values = new Dictionary<string, string>();
                    values.Add("ngayxuat", DateTime.Now.ToString());
                    values.Add("ban", tables[0].id_table.ToString());
                    if (receipt.Customer != null)
                    {
                        values.Add("tenkhach", receipt.Customer.fname);
                    }
                    else
                    {
                        values.Add("tenkhach", " ");
                    }
                    values.Add("tongtien", String.Format("{0:0,0.00 VNĐ}", receipt.total + total_side_dish));
                    values.Add("nguoilap", receipt.Employee.fname);

                    ExportHoaDon we = new ExportHoaDon(Application.StartupPath + "\\template.docx");
                    we.WriteFields(values);
                    we.WriteTable(dataTable, 1);
                    we.ShowWord();


                }
            }
            catch
            {

            }
        }
    }
}
