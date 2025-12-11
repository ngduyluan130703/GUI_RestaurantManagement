using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using USC_RestaurantManagement;
using DAL_RestaurantManagement;

namespace GUI_RestaurantManagement
{
    public partial class ChooseTableGUI : Form
    {
        MainMenuGUI main;
        
        TableDAL tableDAL = new TableDAL();
        public ChooseTableGUI(MainMenuGUI main)
        {
            InitializeComponent();
            this.main = main;
            loadTableList();
            
        }

        void loadTableList()
        {
            panel1.Controls.Clear();
            List<_Table> tables = tableDAL.getAllTables();
            int i = 0;
            int top = 20;
            int left = 10;
            foreach (_Table table in tables)
            {
                
                Table tableControl;
                i++;
                Receipt receipt = tableDAL.getReceiptIdFromTable(table.id_table);
                if(!(bool)table._status && receipt != null)
                {
                    tableControl = new Table(table.id_table, receipt.id_receipt, (bool)table._status, receipt._datetime.AddHours(2));
                    tableControl.id = table.id_table;
                    tableControl.id_hoaDon = receipt.id_receipt;
                    tableControl.Location = new Point(left, top);
                    this.panel1.Controls.Add(tableControl);
                    tableControl.SubmitClicked += new Table.SubmitClickedHandler(seeDetails);
                    left += tableControl.Size.Width + 5;
                    if (i == 3)
                    {
                        i = 0;
                        top += tableControl.Size.Height + 10;
                        left = 10;
                    }
                }
                else
                {
                    if(tableDAL.updateTableStatus(true,table.id_table))
                    {
                        tableControl = new Table(table.id_table, (bool)table._status);
                        tableControl.id = table.id_table;
                        tableControl.button.Enabled = false;
                        tableControl.Location = new Point(left, top);
                        this.panel1.Controls.Add(tableControl);
                        tableControl.SubmitClicked += new Table.SubmitClickedHandler(seeDetails);
                        left += tableControl.Size.Width + 5;
                        if (i == 3)
                        {
                            i = 0;
                            top += tableControl.Size.Height + 10;
                            left = 10;
                        }
                    }
                }
                

            }
        }

        void loadAvailableTableList()
        {
            panel1.Controls.Clear();
            List<_Table> tables = tableDAL.getAvailableTables(DateTime.Now);
            int i = 0;
            int top = 20;
            int left = 10;
            foreach (_Table table in tables)
            {

                Table tableControl;
                i++;
                Receipt receipt = tableDAL.getReceiptIdFromTable(table.id_table);
                if (!(bool)table._status && receipt != null)
                {
                    tableControl = new Table(table.id_table, receipt.id_receipt, (bool)table._status, receipt._datetime.AddHours(2));
                    tableControl.id = table.id_table;
                    tableControl.id_hoaDon = receipt.id_receipt;
                    tableControl.Location = new Point(left, top);
                    this.panel1.Controls.Add(tableControl);
                    tableControl.SubmitClicked += new Table.SubmitClickedHandler(seeDetails);
                    left += tableControl.Size.Width + 5;
                    if (i == 3)
                    {
                        i = 0;
                        top += tableControl.Size.Height + 10;
                        left = 10;
                    }
                }
                else
                {
                    if (tableDAL.updateTableStatus(true, table.id_table))
                    {
                        tableControl = new Table(table.id_table, (bool)table._status);
                        tableControl.id = table.id_table;
                        tableControl.button.Enabled = false;
                        tableControl.Location = new Point(left, top);
                        this.panel1.Controls.Add(tableControl);
                        tableControl.SubmitClicked += new Table.SubmitClickedHandler(seeDetails);
                        left += tableControl.Size.Width + 5;
                        if (i == 3)
                        {
                            i = 0;
                            top += tableControl.Size.Height + 10;
                            left = 10;
                        }
                    }
                }


            }
        }

        void loadBusyTableList()
        {
            panel1.Controls.Clear();
            List<_Table> tables = tableDAL.getBusyTables();
            int i = 0;
            int top = 20;
            int left = 10;
            foreach (_Table table in tables)
            {

                Table tableControl;
                i++;
                Receipt receipt = tableDAL.getReceiptIdFromTable(table.id_table);
                if (!(bool)table._status && receipt != null)
                {
                    tableControl = new Table(table.id_table, receipt.id_receipt, (bool)table._status, receipt._datetime.AddHours(2));
                    tableControl.id = table.id_table;
                    tableControl.id_hoaDon = receipt.id_receipt;
                    tableControl.Location = new Point(left, top);
                    this.panel1.Controls.Add(tableControl);
                    tableControl.SubmitClicked += new Table.SubmitClickedHandler(seeDetails);
                    left += tableControl.Size.Width + 5;
                    if (i == 3)
                    {
                        i = 0;
                        top += tableControl.Size.Height + 10;
                        left = 10;
                    }
                }
                else
                {
                    if (tableDAL.updateTableStatus(true, table.id_table))
                    {
                        tableControl = new Table(table.id_table, (bool)table._status);
                        tableControl.id = table.id_table;
                        tableControl.button.Enabled = false;
                        tableControl.Location = new Point(left, top);
                        this.panel1.Controls.Add(tableControl);
                        tableControl.SubmitClicked += new Table.SubmitClickedHandler(seeDetails);
                        left += tableControl.Size.Width + 5;
                        if (i == 3)
                        {
                            i = 0;
                            top += tableControl.Size.Height + 10;
                            left = 10;
                        }
                    }
                }


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            main.Show();
            Close();
        }

        void seeDetails(object sender, EventArgs e)
        {
            Button button = sender as Button;
            GroupBox group = button?.Parent as GroupBox;
            Table tableControl = group.Parent as Table;
            string idTable = tableControl.id;
            string idReceipt = tableControl.id_hoaDon;
            TableDetails tableDetails = new TableDetails(idTable,idReceipt);
            tableDetails.Show();
            Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = comboBox1.SelectedIndex;
            if(i == 0)
            {
                loadTableList();
            }
            else if(i == 1)
            {
                loadAvailableTableList();
            }
            else
            {
                loadBusyTableList();
            }

        }
    }
}
