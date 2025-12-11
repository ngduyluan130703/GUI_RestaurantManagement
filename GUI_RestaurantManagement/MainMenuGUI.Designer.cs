
namespace GUI_RestaurantManagement
{
    partial class MainMenuGUI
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLíBànToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLíĐặtBànToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnGreeting = new System.Windows.Forms.Button();
            this.xemLịchĐặtTrướcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.LavenderBlush;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.menuStrip1.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.quảnLíBànToolStripMenuItem,
            this.quảnLíĐặtBànToolStripMenuItem,
            this.xemLịchĐặtTrướcToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 415);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 3, 10, 10);
            this.menuStrip1.Size = new System.Drawing.Size(800, 35);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(12, 22);
            // 
            // quảnLíBànToolStripMenuItem
            // 
            this.quảnLíBànToolStripMenuItem.Name = "quảnLíBànToolStripMenuItem";
            this.quảnLíBànToolStripMenuItem.Size = new System.Drawing.Size(90, 22);
            this.quảnLíBànToolStripMenuItem.Text = "Xem bàn";
            this.quảnLíBànToolStripMenuItem.Click += new System.EventHandler(this.quảnLíBànToolStripMenuItem_Click);
            // 
            // quảnLíĐặtBànToolStripMenuItem
            // 
            this.quảnLíĐặtBànToolStripMenuItem.Name = "quảnLíĐặtBànToolStripMenuItem";
            this.quảnLíĐặtBànToolStripMenuItem.Size = new System.Drawing.Size(80, 22);
            this.quảnLíĐặtBànToolStripMenuItem.Text = "Mua vé";
            this.quảnLíĐặtBànToolStripMenuItem.Click += new System.EventHandler(this.quảnLíĐặtBànToolStripMenuItem_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.White;
            this.btnAdd.BackgroundImage = global::GUI_RestaurantManagement.Properties.Resources.logout__2_;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.Red;
            this.btnAdd.Location = new System.Drawing.Point(730, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(58, 54);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // btnGreeting
            // 
            this.btnGreeting.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGreeting.Location = new System.Drawing.Point(12, 12);
            this.btnGreeting.Name = "btnGreeting";
            this.btnGreeting.Size = new System.Drawing.Size(298, 27);
            this.btnGreeting.TabIndex = 10;
            this.btnGreeting.Text = "--";
            this.btnGreeting.UseVisualStyleBackColor = true;
            // 
            // xemLịchĐặtTrướcToolStripMenuItem
            // 
            this.xemLịchĐặtTrướcToolStripMenuItem.Name = "xemLịchĐặtTrướcToolStripMenuItem";
            this.xemLịchĐặtTrướcToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.xemLịchĐặtTrướcToolStripMenuItem.Text = "Xem lịch đặt trước";
            this.xemLịchĐặtTrướcToolStripMenuItem.Click += new System.EventHandler(this.xemLịchĐặtTrướcToolStripMenuItem_Click);
            // 
            // MainMenuGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnGreeting);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainMenuGUI";
            this.Text = "Màn hình chính";
            this.Load += new System.EventHandler(this.MainMenuGUI_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem quảnLíBànToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLíĐặtBànToolStripMenuItem;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnGreeting;
        private System.Windows.Forms.ToolStripMenuItem xemLịchĐặtTrướcToolStripMenuItem;
    }
}