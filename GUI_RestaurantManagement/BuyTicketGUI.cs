using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL = DAL_RestaurantManagement;

namespace GUI_RestaurantManagement
{
    public partial class BuyTicketGUI : Form
    {
        DAL.ReservationDAL reservationDAL = new DAL.ReservationDAL();
        DAL.MenuDAL menuDAL = new DAL.MenuDAL();
        DAL.ReceiptDAL receiptDAL = new DAL.ReceiptDAL();
        DAL.TableDAL tableDAL = new DAL.TableDAL();
        List<DAL.Menu> list;
        List<DAL._Table> listTable;
        string idEmployee;

        public BuyTicketGUI(string idEmployee)
        {
            InitializeComponent();
            panelKDT.AutoScroll = true;
            panelDT.AutoScroll = true;
            cbbKDTmenu.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbDTmenu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.idEmployee = idEmployee;
            loadMenus();
        }

        void loadTables_NewOrder()
        {

            listTable = tableDAL.getAvailableTables(DateTime.Now);
            int top = 20;
            foreach (DAL._Table table in listTable)
            {
                int left = 10;
                Label label1 = new Label();
                label1.Text = table.id_table.ToString().Trim();
                label1.Location = new Point(left, top);
                label1.Width = 55;

                left += label1.Size.Width + 20;
                Label label2 = new Label();
                label2.Text = "Số chỗ ngồi: " + table.noseats.ToString();
                label2.Location = new Point(left, top);

                left += label2.Size.Width + 10;
                CheckBox checkBox = new CheckBox();
                checkBox.Location = new Point(left, top);
                checkBox.Tag = table.id_table;

                top += 40;
                panelKDT.Controls.Add(label1);
                panelKDT.Controls.Add(label2);
                panelKDT.Controls.Add(checkBox);
            }
        }
        private void btn_KDT_Click(object sender, EventArgs e)
        {
            loadTables_NewOrder();
        }

        private void btnKDTxn_Click(object sender, EventArgs e)
        {
            if (cbbKDTmenu.Text == "")
            {
                MessageBox.Show("Bạn vui lòng chọn menu trước khi mua vé.");
                return;
            }
            if (nupKhongDatTruoc.Value == 0)
            {
                MessageBox.Show("Bạn vui lòng nhập số lượng khách trước khi mua vé");
                return;
            }
            if (cbbKDTmenu.Text != "" && nupKhongDatTruoc.Value != 0)
            {
                
                int noPeople = (int)nupKhongDatTruoc.Value;
                float price = (float)list[cbbKDTmenu.SelectedIndex].price;
                float total = price * noPeople;
                List<DAL._Table> tables = new List<DAL._Table>();
                string message = "Các bàn bạn đã chọn: \n";
                message += "Tổng tiền hiện tại cho " + noPeople.ToString() + " người dùng " + cbbKDTmenu.Text + " là: " + total.ToString() + "\n";
                foreach (string item in chosenTables())
                {
                    message += "Bàn " + item + "\n";
                    foreach(DAL._Table table in listTable)
                    {
                        if (table.id_table == item)
                            tables.Add(table);
                    }
                }
                DialogResult result = MessageBox.Show(
                message, // Message
                "Xác nhận các bàn đã chọn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {

                    string idMenu = list[cbbKDTmenu.SelectedIndex].id_menu;
                    DateTime date = DateTime.Now;
                    
                    if (receiptDAL.addReceipt(null, idEmployee, idMenu, date, noPeople, tables, total))
                    {
                        MessageBox.Show("Bạn đã mua vé thành công");
                        Close();
                    }
                    else
                        MessageBox.Show("Không thể mua vé do lỗi hệ thống");
                }
            }
            
        }

        List<string> chosenTables()
        {
            List<string> tables = new List<string>();
            foreach (Control control in panelKDT.Controls)
            {
                if(control is CheckBox checkbox && checkbox.Checked)
                {
                    tables.Add(control.Tag.ToString());
                }
            }
            return tables;
        }

        private void btnDT_Click(object sender, EventArgs e)
        {
            string pnumber = txtSDT.Text;
            if (reservationDAL.checkReservation(pnumber))
            {
                loadTablesFromReservation(pnumber);
            }
            else
                MessageBox.Show("Không tìm thấy lịch đặt với số điện thoại: " + pnumber);
        }

        void loadTablesFromReservation(string pnumber)
        {
            listTable = reservationDAL.getReservationsTableList(pnumber);
            if(listTable!= null)
            {
                int top = 20;
                foreach (DAL._Table table in listTable)
                {
                    int left = 10;
                    Label label1 = new Label();
                    label1.Text = table.id_table.ToString().Trim();
                    label1.Location = new Point(left, top);
                    label1.Width = 55;

                    left += label1.Size.Width + 20;
                    Label label2 = new Label();
                    label2.Text = "Số chỗ ngồi: " + table.noseats.ToString();
                    label2.Location = new Point(left, top);

                    top += 40;
                    panelDT.Controls.Add(label1);
                    panelDT.Controls.Add(label2);
                }
            }
        }

        void loadMenus()
        {
            list = menuDAL.getMenus();
            foreach(DAL.Menu item in list)
            {
                cbbKDTmenu.Items.Add(item._name);
                cbbDTmenu.Items.Add(item._name);
            }
        }

        private void btnDTxn_Click(object sender, EventArgs e)
        {
            if(cbbDTmenu.Text == "")
            {
                MessageBox.Show("Bạn vui lòng chọn menu trước khi mua vé.");
                return;
            }
            if(nupDatTruoc.Value == 0)
            {
                MessageBox.Show("Bạn vui lòng nhập số lượng khách trước khi mua vé");
                return;
            }
            if(cbbDTmenu.Text != "" && nupDatTruoc.Value != 0)
            {
                int noPeople = (int)nupDatTruoc.Value;
                string pnumber = txtSDT.Text;
                string idMenu = list[cbbDTmenu.SelectedIndex].id_menu;
                DateTime date = DateTime.Now;
                float price = (float)list[cbbDTmenu.SelectedIndex].price;
                float total = price * noPeople;
                if (receiptDAL.addReceipt(pnumber, idEmployee, idMenu, date, noPeople, listTable, total))
                {
                    string resId = reservationDAL.getReservationId(txtSDT.Text);
                    reservationDAL.updateReservation("ShowedUp", resId);
                    MessageBox.Show("Bạn đã mua vé thành công");
                    Close();
                }
                else
                    MessageBox.Show("Không thể mua vé do lỗi hệ thống");            
            }
        }
    }
}
