
namespace GUI_RestaurantManagement
{
    partial class QuanLi_Tag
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
            this.button2 = new System.Windows.Forms.Button();
            this.gbTags = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLoaiBan = new System.Windows.Forms.TextBox();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dtgTagList = new System.Windows.Forms.DataGridView();
            this.gbTags.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTagList)).BeginInit();
            this.SuspendLayout();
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
            this.button2.Location = new System.Drawing.Point(911, 31);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(49, 33);
            this.button2.TabIndex = 4;
            this.button2.Text = "X";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // gbTags
            // 
            this.gbTags.Controls.Add(this.btnSave);
            this.gbTags.Controls.Add(this.label1);
            this.gbTags.Controls.Add(this.txtLoaiBan);
            this.gbTags.Controls.Add(this.btnEdit);
            this.gbTags.Controls.Add(this.btnDelete);
            this.gbTags.Controls.Add(this.btnAdd);
            this.gbTags.Controls.Add(this.dtgTagList);
            this.gbTags.Location = new System.Drawing.Point(12, 71);
            this.gbTags.Name = "gbTags";
            this.gbTags.Size = new System.Drawing.Size(948, 401);
            this.gbTags.TabIndex = 5;
            this.gbTags.TabStop = false;
            this.gbTags.Text = "Quản lý TAG";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(618, 147);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 34);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(382, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Loại hình bàn:";
            // 
            // txtLoaiBan
            // 
            this.txtLoaiBan.Location = new System.Drawing.Point(501, 104);
            this.txtLoaiBan.Name = "txtLoaiBan";
            this.txtLoaiBan.Size = new System.Drawing.Size(392, 22);
            this.txtLoaiBan.TabIndex = 4;
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(141, 356);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(88, 34);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(16, 356);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(88, 34);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(263, 356);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(88, 34);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Thêm mới";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dtgTagList
            // 
            this.dtgTagList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTagList.Location = new System.Drawing.Point(16, 44);
            this.dtgTagList.Name = "dtgTagList";
            this.dtgTagList.RowHeadersWidth = 51;
            this.dtgTagList.RowTemplate.Height = 24;
            this.dtgTagList.Size = new System.Drawing.Size(335, 277);
            this.dtgTagList.TabIndex = 0;
            this.dtgTagList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgTagList_CellContentClick);
            // 
            // QuanLi_Tag
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(993, 490);
            this.Controls.Add(this.gbTags);
            this.Controls.Add(this.button2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QuanLi_Tag";
            this.Text = "QuanLi_Tag";
            this.Load += new System.EventHandler(this.QuanLi_Tag_Load);
            this.gbTags.ResumeLayout(false);
            this.gbTags.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTagList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox gbTags;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dtgTagList;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLoaiBan;
    }
}