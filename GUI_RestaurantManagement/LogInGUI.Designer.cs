
namespace GUI_RestaurantManagement
{
    partial class LogInGUI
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
            this.userControl11 = new USC_RestaurantManagement.UserControl1();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // userControl11
            // 
            this.userControl11.BackColor = System.Drawing.Color.White;
            this.userControl11.Location = new System.Drawing.Point(273, 75);
            this.userControl11.Name = "userControl11";
            this.userControl11.password = "";
            this.userControl11.phonenumber = "";
            this.userControl11.Size = new System.Drawing.Size(279, 301);
            this.userControl11.TabIndex = 0;
            this.userControl11.SubmitClicked += new USC_RestaurantManagement.UserControl1.SubmitClickedHandler(this.userControl11_SubmitClicked_1);
            this.userControl11.Load += new System.EventHandler(this.userControl11_Load_1);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.button2.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(774, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(37, 27);
            this.button2.TabIndex = 3;
            this.button2.Text = "X";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // LogInGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::GUI_RestaurantManagement.Properties.Resources.restaurant_catering_hd_8k_photographic_image_973183_6050;
            this.ClientSize = new System.Drawing.Size(823, 460);
            this.ControlBox = false;
            this.Controls.Add(this.button2);
            this.Controls.Add(this.userControl11);
            this.Name = "LogInGUI";
            this.Text = "Đăng Nhập";
            this.Load += new System.EventHandler(this.LogInGUI_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private USC_RestaurantManagement.UserControl1 userControl11;
        private System.Windows.Forms.Button button2;
    }
}