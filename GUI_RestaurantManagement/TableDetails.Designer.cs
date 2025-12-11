
namespace GUI_RestaurantManagement
{
    partial class TableDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grbTabledetails = new System.Windows.Forms.GroupBox();
            this.labelEndTime = new System.Windows.Forms.Label();
            this.labelStartTime = new System.Windows.Forms.Label();
            this.labelMenu = new System.Windows.Forms.Label();
            this.labelTimeleft = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.btnPay = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnOrder = new System.Windows.Forms.Button();
            this.grbSideDish = new System.Windows.Forms.GroupBox();
            this.panelSideDish = new System.Windows.Forms.Panel();
            this.grbDishes = new System.Windows.Forms.GroupBox();
            this.labelTotal = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSearchDish = new System.Windows.Forms.Button();
            this.txtSearchDish = new System.Windows.Forms.TextBox();
            this.panelDish = new System.Windows.Forms.Panel();
            this.grbTabledetails.SuspendLayout();
            this.grbSideDish.SuspendLayout();
            this.grbDishes.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbTabledetails
            // 
            this.grbTabledetails.Controls.Add(this.labelEndTime);
            this.grbTabledetails.Controls.Add(this.labelStartTime);
            this.grbTabledetails.Controls.Add(this.labelMenu);
            this.grbTabledetails.Controls.Add(this.labelTimeleft);
            this.grbTabledetails.Controls.Add(this.label7);
            this.grbTabledetails.Controls.Add(this.btnReport);
            this.grbTabledetails.Controls.Add(this.label5);
            this.grbTabledetails.Controls.Add(this.button4);
            this.grbTabledetails.Controls.Add(this.btnPay);
            this.grbTabledetails.Controls.Add(this.label4);
            this.grbTabledetails.Controls.Add(this.label3);
            this.grbTabledetails.Controls.Add(this.label1);
            this.grbTabledetails.Controls.Add(this.label2);
            this.grbTabledetails.Location = new System.Drawing.Point(12, 12);
            this.grbTabledetails.Name = "grbTabledetails";
            this.grbTabledetails.Size = new System.Drawing.Size(633, 105);
            this.grbTabledetails.TabIndex = 10;
            this.grbTabledetails.TabStop = false;
            this.grbTabledetails.Text = "Bàn A123";
            // 
            // labelEndTime
            // 
            this.labelEndTime.AutoSize = true;
            this.labelEndTime.Location = new System.Drawing.Point(271, 48);
            this.labelEndTime.Name = "labelEndTime";
            this.labelEndTime.Size = new System.Drawing.Size(34, 13);
            this.labelEndTime.TabIndex = 26;
            this.labelEndTime.Text = "00:00";
            // 
            // labelStartTime
            // 
            this.labelStartTime.AutoSize = true;
            this.labelStartTime.Location = new System.Drawing.Point(271, 22);
            this.labelStartTime.Name = "labelStartTime";
            this.labelStartTime.Size = new System.Drawing.Size(34, 13);
            this.labelStartTime.TabIndex = 25;
            this.labelStartTime.Text = "00:00";
            // 
            // labelMenu
            // 
            this.labelMenu.AutoSize = true;
            this.labelMenu.Location = new System.Drawing.Point(90, 74);
            this.labelMenu.Name = "labelMenu";
            this.labelMenu.Size = new System.Drawing.Size(13, 13);
            this.labelMenu.TabIndex = 24;
            this.labelMenu.Text = "--";
            // 
            // labelTimeleft
            // 
            this.labelTimeleft.AutoSize = true;
            this.labelTimeleft.Location = new System.Drawing.Point(90, 48);
            this.labelTimeleft.Name = "labelTimeleft";
            this.labelTimeleft.Size = new System.Drawing.Size(43, 13);
            this.labelTimeleft.TabIndex = 23;
            this.labelTimeleft.Text = "00 phút";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(88, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 13);
            this.label7.TabIndex = 22;
            this.label7.Text = "Bận";
            // 
            // btnReport
            // 
            this.btnReport.Location = new System.Drawing.Point(474, 55);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(86, 27);
            this.btnReport.TabIndex = 21;
            this.btnReport.Text = "Quỵt tiền";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 74);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "Loại menu:";
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(566, 19);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(62, 63);
            this.button4.TabIndex = 18;
            this.button4.Text = "X";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnPay
            // 
            this.btnPay.Location = new System.Drawing.Point(474, 19);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(86, 30);
            this.btnPay.TabIndex = 16;
            this.btnPay.Text = "Thanh toán";
            this.btnPay.UseVisualStyleBackColor = true;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(199, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Giờ kết thúc:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(199, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Giờ bắt đầu:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Thời gian còn:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Trạng thái:";
            // 
            // btnOrder
            // 
            this.btnOrder.Location = new System.Drawing.Point(289, 407);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(86, 30);
            this.btnOrder.TabIndex = 11;
            this.btnOrder.Text = "Gọi món";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // grbSideDish
            // 
            this.grbSideDish.Controls.Add(this.panelSideDish);
            this.grbSideDish.Location = new System.Drawing.Point(12, 123);
            this.grbSideDish.Name = "grbSideDish";
            this.grbSideDish.Size = new System.Drawing.Size(633, 338);
            this.grbSideDish.TabIndex = 18;
            this.grbSideDish.TabStop = false;
            this.grbSideDish.Text = "Các món thêm đã gọi";
            // 
            // panelSideDish
            // 
            this.panelSideDish.AutoScroll = true;
            this.panelSideDish.BackColor = System.Drawing.Color.Transparent;
            this.panelSideDish.Location = new System.Drawing.Point(0, 19);
            this.panelSideDish.Name = "panelSideDish";
            this.panelSideDish.Size = new System.Drawing.Size(633, 313);
            this.panelSideDish.TabIndex = 0;
            // 
            // grbDishes
            // 
            this.grbDishes.Controls.Add(this.labelTotal);
            this.grbDishes.Controls.Add(this.label6);
            this.grbDishes.Controls.Add(this.button1);
            this.grbDishes.Controls.Add(this.btnSearchDish);
            this.grbDishes.Controls.Add(this.txtSearchDish);
            this.grbDishes.Controls.Add(this.panelDish);
            this.grbDishes.Controls.Add(this.btnOrder);
            this.grbDishes.Location = new System.Drawing.Point(651, 12);
            this.grbDishes.Name = "grbDishes";
            this.grbDishes.Size = new System.Drawing.Size(381, 449);
            this.grbDishes.TabIndex = 19;
            this.grbDishes.TabStop = false;
            this.grbDishes.Text = "Danh sách món thêm";
            // 
            // labelTotal
            // 
            this.labelTotal.AutoSize = true;
            this.labelTotal.Location = new System.Drawing.Point(162, 416);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(13, 13);
            this.labelTotal.TabIndex = 23;
            this.labelTotal.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(121, 416);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 13);
            this.label6.TabIndex = 22;
            this.label6.Text = "Tổng:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(275, 18);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 31);
            this.button1.TabIndex = 22;
            this.button1.Text = "Làm mới";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSearchDish
            // 
            this.btnSearchDish.Location = new System.Drawing.Point(184, 18);
            this.btnSearchDish.Name = "btnSearchDish";
            this.btnSearchDish.Size = new System.Drawing.Size(85, 31);
            this.btnSearchDish.TabIndex = 21;
            this.btnSearchDish.Text = "Tìm kiếm";
            this.btnSearchDish.UseVisualStyleBackColor = true;
            this.btnSearchDish.Click += new System.EventHandler(this.btnSearchDish_Click);
            // 
            // txtSearchDish
            // 
            this.txtSearchDish.Location = new System.Drawing.Point(6, 24);
            this.txtSearchDish.Name = "txtSearchDish";
            this.txtSearchDish.Size = new System.Drawing.Size(172, 20);
            this.txtSearchDish.TabIndex = 21;
            // 
            // panelDish
            // 
            this.panelDish.BackColor = System.Drawing.Color.Transparent;
            this.panelDish.Location = new System.Drawing.Point(0, 55);
            this.panelDish.Name = "panelDish";
            this.panelDish.Size = new System.Drawing.Size(349, 346);
            this.panelDish.TabIndex = 0;
            // 
            // TableDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 484);
            this.Controls.Add(this.grbDishes);
            this.Controls.Add(this.grbSideDish);
            this.Controls.Add(this.grbTabledetails);
            this.Name = "TableDetails";
            this.Text = "Chi tiết bàn";
            this.grbTabledetails.ResumeLayout(false);
            this.grbTabledetails.PerformLayout();
            this.grbSideDish.ResumeLayout(false);
            this.grbDishes.ResumeLayout(false);
            this.grbDishes.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbTabledetails;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grbSideDish;
        private System.Windows.Forms.Panel panelSideDish;
        private USC_RestaurantManagement.DishUSC dish2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox grbDishes;
        private System.Windows.Forms.Panel panelDish;
        private System.Windows.Forms.TextBox txtSearchDish;
        private System.Windows.Forms.Button btnSearchDish;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label labelEndTime;
        private System.Windows.Forms.Label labelStartTime;
        private System.Windows.Forms.Label labelMenu;
        private System.Windows.Forms.Label labelTimeleft;
        private System.Windows.Forms.Label label7;
    }
}