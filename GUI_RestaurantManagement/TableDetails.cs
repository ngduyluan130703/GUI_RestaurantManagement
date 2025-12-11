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
using USC_RestaurantManagement;

namespace GUI_RestaurantManagement
{
    public partial class TableDetails : Form
    {
        Buffet_Restaurant_ManagementDataContext db = new Buffet_Restaurant_ManagementDataContext();
        DishDAL dishDAL = new DishDAL();
        ReceiptDAL receiptDAL = new ReceiptDAL();
        TableDAL tableDAL = new TableDAL();
        MenuDAL menuDAL = new MenuDAL();
        string idTable;
        Receipt rec;
        List<Side_dishes> sideDishes_AlreadyOrdered = new List<Side_dishes>();
        List<Dish> dishesToChooseFrom = new List<Dish>();
        float totalOfDishesBeingChosen = 0f;

        public TableDetails(string idTable, string idReceipt)
        {
            InitializeComponent();
            this.idTable = idTable;
            grbTabledetails.Text = idTable;
            rec = receiptDAL.getReceipt(idReceipt);
            panelDish.AutoScroll = true;
            panelSideDish.AutoScroll = true;
            loadReceiptDetails();
            loadDishesToChose();
            loadOrderedSideDishes();
        }

        void loadReceiptDetails()
        {
            labelMenu.Text = menuDAL.getMenuName(rec.id_menu);
            DateTime time = rec._datetime;
            DateTime startTime = time;
            DateTime endTime = time.AddHours(2);
            DateTime now = DateTime.Now;
            labelStartTime.Text = startTime.ToString("hh:mm tt");
            labelEndTime.Text = endTime.ToString("hh:mm tt");
            if (endTime > now)
            {
                TimeSpan timeDifference = endTime - now;
                double minutesLeft = timeDifference.TotalMinutes;
                labelTimeleft.Text = ((int)minutesLeft).ToString() + " phút";
            }
            else
            {
                labelTimeleft.Text = "QUÁ GIỜ";
                labelTimeleft.ForeColor = Color.Red;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        void loadDishesToChose()
        {
            labelTotal.Text = "0";
            panelDish.Controls.Clear();
            dishesToChooseFrom = dishDAL.GetDishes(rec.id_menu);
            if (dishesToChooseFrom != null)
            {
                int top = 20;
                int left = 10;
                foreach (Dish item in dishesToChooseFrom)
                {
                    DishUSC controller = new DishUSC(item.id_dish, (float)item.price, item._name);
                    controller.Location = new Point(left, top);
                    MemoryStream ms = new MemoryStream(item._image1.ToArray());
                    controller.pictureBox.Image = Image.FromStream(ms);
                    this.panelDish.Controls.Add(controller);
                    controller.SubmitClicked += new DishUSC.SubmitClickedHandler(chooseDish);
                    top += controller.Height + 10;
                }
            }
            else
                MessageBox.Show("Lỗi đường truyền, vui lòng tải lại");
            
        }

        void chooseDish(object sender, EventArgs e)
        {
        }

        void loadOrderedSideDishes()
        {
            this.panelSideDish.Controls.Clear();
            sideDishes_AlreadyOrdered = dishDAL.getOrderedDishes(rec.id_receipt);
            int top = 20;
            int left = 10;
            int i = 0;
            foreach (Side_dishes item in sideDishes_AlreadyOrdered)
            {
                i++;
                Dish dish = dishDAL.getDish(item.id_dish);
                DishUSC controller = new DishUSC(item.id_dish, (float)dish.price, dish._name, (int)item.number);
                controller.Location = new Point(left, top);
                controller.numericUpDown.Enabled = false;
                MemoryStream ms = new MemoryStream(dish._image1.ToArray());
                controller.pictureBox.Image = Image.FromStream(ms);
                this.panelSideDish.Controls.Add(controller);
                controller.SubmitClicked += new DishUSC.SubmitClickedHandler(chooseDish);
                left += controller.Width + 5;
                if(i == 2)
                {
                    top += controller.Height + 5;
                    left = 10;
                }
            }
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            float total = 0f;
            foreach (Control control in panelDish.Controls)
            {
                if (control is DishUSC dish && dish.numericUpDown.Value != 0)
                {
                    int number = (int)dish.numericUpDown.Value;
                    Dish dish1 = dishDAL.getDish(dish.id);
                    totalOfDishesBeingChosen += (float)dish1.price * number;
                }
            }
            labelTotal.Text = ((int)totalOfDishesBeingChosen).ToString();
            
            if (labelTotal.Text != "0")
            {
                string message = "Tổng tiền: " + labelTotal.Text;
                DialogResult result = MessageBox.Show(
                message, // Message
                "Xác nhận gọi món",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {

                    foreach (Control control in panelDish.Controls)
                    {
                        if (control is DishUSC dish && dish.numericUpDown.Value != 0)
                        {
                            dishDAL.addSideDishIntoReceipt(dish.id, rec.id_receipt, (int)dish.numericUpDown.Value);
                        }
                    }
                    MessageBox.Show("Món đã được gọi");
                    loadOrderedSideDishes();
                    loadDishesToChose();
                }
            }
            else
                MessageBox.Show("Vui lòng chọn món trước khi gọi");
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            loadOrderedSideDishes();
            float total = 0f;
            foreach(Side_dishes item in sideDishes_AlreadyOrdered)
            {
                Dish dish1 = dishDAL.getDish(item.id_dish);
                total += (float)dish1.price * (float)item.number;
            }

            PayGUI form = new PayGUI(rec, total, tableDAL.getTablesBelongToReceipt(rec.id_receipt), btnPay, this);
            form.Show();
        }

        private void btnSearchDish_Click(object sender, EventArgs e)
        {
            if(txtSearchDish.Text != "")
            {
                labelTotal.Text = "0";
                panelDish.Controls.Clear();
                dishesToChooseFrom = dishDAL.searchDish(txtSearchDish.Text);
                int top = 20;
                int left = 10;
                foreach (Dish item in dishesToChooseFrom)
                {
                    DishUSC controller = new DishUSC(item.id_dish, (float)item.price, item._name);
                    controller.Location = new Point(left, top);
                    MemoryStream ms = new MemoryStream(item._image1.ToArray());
                    controller.pictureBox.Image = Image.FromStream(ms);
                    this.panelDish.Controls.Add(controller);
                    controller.SubmitClicked += new DishUSC.SubmitClickedHandler(chooseDish);
                    top += controller.Height + 10;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadDishesToChose();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            loadOrderedSideDishes();
            float total = 0f;
            foreach (Side_dishes item in sideDishes_AlreadyOrdered)
            {
                Dish dish1 = dishDAL.getDish(item.id_dish);
                total += (float)dish1.price * (float)item.number;
            }

            if (receiptDAL.updateReceipt(null, total, "NoPay", rec.id_receipt, tableDAL.getTablesBelongToReceipt(rec.id_receipt)))
            {
                MessageBox.Show("Cập nhật trạng thái hóa đơn thành NoPay, nhân viên vui lòng lập biên bản khách hàng");
                Close();
            }    
            else
                MessageBox.Show("Lỗi! Không thể thực hiện thao tác lúc này");
        }
    }
}
