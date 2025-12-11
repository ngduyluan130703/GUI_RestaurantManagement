
namespace GUI_RestaurantManagement
{
    partial class BuyTicketGUI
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
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDT = new System.Windows.Forms.Button();
            this.btn_KDT = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.nupKhongDatTruoc = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbKDTmenu = new System.Windows.Forms.ComboBox();
            this.btnKDTxn = new System.Windows.Forms.Button();
            this.panelKDT = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.nupDatTruoc = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.panelDT = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.btnDTxn = new System.Windows.Forms.Button();
            this.cbbDTmenu = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupKhongDatTruoc)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupDatTruoc)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(422, 15);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(122, 20);
            this.txtSDT.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(361, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nhập sđt:";
            // 
            // btnDT
            // 
            this.btnDT.Location = new System.Drawing.Point(550, 13);
            this.btnDT.Name = "btnDT";
            this.btnDT.Size = new System.Drawing.Size(75, 23);
            this.btnDT.TabIndex = 5;
            this.btnDT.Text = "Đặt trước";
            this.btnDT.UseVisualStyleBackColor = true;
            this.btnDT.Click += new System.EventHandler(this.btnDT_Click);
            // 
            // btn_KDT
            // 
            this.btn_KDT.Location = new System.Drawing.Point(16, 12);
            this.btn_KDT.Name = "btn_KDT";
            this.btn_KDT.Size = new System.Drawing.Size(105, 23);
            this.btn_KDT.TabIndex = 6;
            this.btn_KDT.Text = "Không đặt trước";
            this.btn_KDT.UseVisualStyleBackColor = true;
            this.btn_KDT.Click += new System.EventHandler(this.btn_KDT_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.nupKhongDatTruoc);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cbbKDTmenu);
            this.groupBox1.Controls.Add(this.btnKDTxn);
            this.groupBox1.Controls.Add(this.panelKDT);
            this.groupBox1.Location = new System.Drawing.Point(16, 41);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(327, 366);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chọn bàn";
            // 
            // nupKhongDatTruoc
            // 
            this.nupKhongDatTruoc.Location = new System.Drawing.Point(97, 334);
            this.nupKhongDatTruoc.Name = "nupKhongDatTruoc";
            this.nupKhongDatTruoc.Size = new System.Drawing.Size(76, 20);
            this.nupKhongDatTruoc.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 337);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Số lượng khách:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 312);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Chọn menu:";
            // 
            // cbbKDTmenu
            // 
            this.cbbKDTmenu.FormattingEnabled = true;
            this.cbbKDTmenu.Location = new System.Drawing.Point(97, 307);
            this.cbbKDTmenu.Name = "cbbKDTmenu";
            this.cbbKDTmenu.Size = new System.Drawing.Size(121, 21);
            this.cbbKDTmenu.TabIndex = 0;
            // 
            // btnKDTxn
            // 
            this.btnKDTxn.Location = new System.Drawing.Point(225, 307);
            this.btnKDTxn.Name = "btnKDTxn";
            this.btnKDTxn.Size = new System.Drawing.Size(96, 47);
            this.btnKDTxn.TabIndex = 8;
            this.btnKDTxn.Text = "Xác nhận";
            this.btnKDTxn.UseVisualStyleBackColor = true;
            this.btnKDTxn.Click += new System.EventHandler(this.btnKDTxn_Click);
            // 
            // panelKDT
            // 
            this.panelKDT.BackColor = System.Drawing.Color.Transparent;
            this.panelKDT.Location = new System.Drawing.Point(0, 19);
            this.panelKDT.Name = "panelKDT";
            this.panelKDT.Size = new System.Drawing.Size(327, 282);
            this.panelKDT.TabIndex = 1;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.nupDatTruoc);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.panelDT);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.btnDTxn);
            this.groupBox2.Controls.Add(this.cbbDTmenu);
            this.groupBox2.Location = new System.Drawing.Point(354, 42);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(327, 365);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Bàn đã đặt:";
            // 
            // nupDatTruoc
            // 
            this.nupDatTruoc.Location = new System.Drawing.Point(97, 333);
            this.nupDatTruoc.Name = "nupDatTruoc";
            this.nupDatTruoc.Size = new System.Drawing.Size(76, 20);
            this.nupDatTruoc.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 336);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Số lượng khách:";
            // 
            // panelDT
            // 
            this.panelDT.BackColor = System.Drawing.Color.Transparent;
            this.panelDT.Location = new System.Drawing.Point(0, 19);
            this.panelDT.Name = "panelDT";
            this.panelDT.Size = new System.Drawing.Size(327, 282);
            this.panelDT.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 311);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Chọn menu:";
            // 
            // btnDTxn
            // 
            this.btnDTxn.Location = new System.Drawing.Point(225, 306);
            this.btnDTxn.Name = "btnDTxn";
            this.btnDTxn.Size = new System.Drawing.Size(96, 47);
            this.btnDTxn.TabIndex = 15;
            this.btnDTxn.Text = "Xác nhận";
            this.btnDTxn.UseVisualStyleBackColor = true;
            this.btnDTxn.Click += new System.EventHandler(this.btnDTxn_Click);
            // 
            // cbbDTmenu
            // 
            this.cbbDTmenu.FormattingEnabled = true;
            this.cbbDTmenu.Location = new System.Drawing.Point(97, 306);
            this.cbbDTmenu.Name = "cbbDTmenu";
            this.cbbDTmenu.Size = new System.Drawing.Size(121, 21);
            this.cbbDTmenu.TabIndex = 14;
            // 
            // BuyTicketGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(697, 419);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_KDT);
            this.Controls.Add(this.btnDT);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSDT);
            this.Name = "BuyTicketGUI";
            this.Text = "Mua vé";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupKhongDatTruoc)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupDatTruoc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDT;
        private System.Windows.Forms.Button btn_KDT;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbKDTmenu;
        private System.Windows.Forms.Button btnKDTxn;
        private System.Windows.Forms.Panel panelKDT;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelDT;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnDTxn;
        private System.Windows.Forms.ComboBox cbbDTmenu;
        private System.Windows.Forms.NumericUpDown nupKhongDatTruoc;
        private System.Windows.Forms.NumericUpDown nupDatTruoc;
    }
}