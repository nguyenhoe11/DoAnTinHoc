namespace GiaoHangTrongCacThanhPho
{
    partial class Form1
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
            this.ddd = new System.Windows.Forms.TabControl();
            this.tabThanhPho = new System.Windows.Forms.TabPage();
            this.tabKhoangCach = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaThanhPho = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenThanhPho = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvThanhPho = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboThanhPhoDau = new System.Windows.Forms.ComboBox();
            this.cboThanhPhoCuoi = new System.Windows.Forms.ComboBox();
            this.nudKhoangCach = new System.Windows.Forms.NumericUpDown();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cboXuatPhat = new System.Windows.Forms.ComboBox();
            this.cboDichDen = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnThemDuong = new System.Windows.Forms.Button();
            this.btnXoaDuong = new System.Windows.Forms.Button();
            this.pnlBanDo = new System.Windows.Forms.Panel();
            this.btnSuaDuong = new System.Windows.Forms.Button();
            this.ddd.SuspendLayout();
            this.tabThanhPho.SuspendLayout();
            this.tabKhoangCach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThanhPho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKhoangCach)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ddd
            // 
            this.ddd.Controls.Add(this.tabThanhPho);
            this.ddd.Controls.Add(this.tabKhoangCach);
            this.ddd.Location = new System.Drawing.Point(21, 90);
            this.ddd.Name = "ddd";
            this.ddd.SelectedIndex = 0;
            this.ddd.Size = new System.Drawing.Size(380, 642);
            this.ddd.TabIndex = 0;
            // 
            // tabThanhPho
            // 
            this.tabThanhPho.Controls.Add(this.dgvThanhPho);
            this.tabThanhPho.Controls.Add(this.btnXoa);
            this.tabThanhPho.Controls.Add(this.btnSua);
            this.tabThanhPho.Controls.Add(this.btnThem);
            this.tabThanhPho.Controls.Add(this.txtTenThanhPho);
            this.tabThanhPho.Controls.Add(this.label2);
            this.tabThanhPho.Controls.Add(this.txtMaThanhPho);
            this.tabThanhPho.Controls.Add(this.label1);
            this.tabThanhPho.Location = new System.Drawing.Point(4, 22);
            this.tabThanhPho.Name = "tabThanhPho";
            this.tabThanhPho.Padding = new System.Windows.Forms.Padding(3);
            this.tabThanhPho.Size = new System.Drawing.Size(372, 616);
            this.tabThanhPho.TabIndex = 0;
            this.tabThanhPho.Text = "Thành Phố";
            this.tabThanhPho.UseVisualStyleBackColor = true;
            // 
            // tabKhoangCach
            // 
            this.tabKhoangCach.Controls.Add(this.btnSuaDuong);
            this.tabKhoangCach.Controls.Add(this.btnXoaDuong);
            this.tabKhoangCach.Controls.Add(this.btnThemDuong);
            this.tabKhoangCach.Controls.Add(this.nudKhoangCach);
            this.tabKhoangCach.Controls.Add(this.cboThanhPhoCuoi);
            this.tabKhoangCach.Controls.Add(this.cboThanhPhoDau);
            this.tabKhoangCach.Controls.Add(this.label5);
            this.tabKhoangCach.Controls.Add(this.label4);
            this.tabKhoangCach.Controls.Add(this.label3);
            this.tabKhoangCach.Location = new System.Drawing.Point(4, 22);
            this.tabKhoangCach.Name = "tabKhoangCach";
            this.tabKhoangCach.Padding = new System.Windows.Forms.Padding(3);
            this.tabKhoangCach.Size = new System.Drawing.Size(372, 616);
            this.tabKhoangCach.TabIndex = 1;
            this.tabKhoangCach.Text = "Khoảng Cách";
            this.tabKhoangCach.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã thành phố";
            // 
            // txtMaThanhPho
            // 
            this.txtMaThanhPho.Location = new System.Drawing.Point(19, 46);
            this.txtMaThanhPho.Name = "txtMaThanhPho";
            this.txtMaThanhPho.Size = new System.Drawing.Size(278, 20);
            this.txtMaThanhPho.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên thành phố";
            // 
            // txtTenThanhPho
            // 
            this.txtTenThanhPho.Location = new System.Drawing.Point(19, 101);
            this.txtTenThanhPho.Name = "txtTenThanhPho";
            this.txtTenThanhPho.Size = new System.Drawing.Size(278, 20);
            this.txtTenThanhPho.TabIndex = 3;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(19, 148);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(66, 29);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(91, 148);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(66, 29);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(163, 148);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(66, 29);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            // 
            // dgvThanhPho
            // 
            this.dgvThanhPho.AllowUserToAddRows = false;
            this.dgvThanhPho.AllowUserToDeleteRows = false;
            this.dgvThanhPho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThanhPho.BackgroundColor = System.Drawing.Color.White;
            this.dgvThanhPho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThanhPho.Location = new System.Drawing.Point(20, 217);
            this.dgvThanhPho.MultiSelect = false;
            this.dgvThanhPho.Name = "dgvThanhPho";
            this.dgvThanhPho.ReadOnly = true;
            this.dgvThanhPho.RowHeadersVisible = false;
            this.dgvThanhPho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThanhPho.Size = new System.Drawing.Size(323, 398);
            this.dgvThanhPho.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Thành Phố Đi";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Thành Phố Đến";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 118);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label5.Size = new System.Drawing.Size(95, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Khoảng Cách (km)";
            // 
            // cboThanhPhoDau
            // 
            this.cboThanhPhoDau.FormattingEnabled = true;
            this.cboThanhPhoDau.Location = new System.Drawing.Point(21, 36);
            this.cboThanhPhoDau.Name = "cboThanhPhoDau";
            this.cboThanhPhoDau.Size = new System.Drawing.Size(212, 21);
            this.cboThanhPhoDau.TabIndex = 4;
            // 
            // cboThanhPhoCuoi
            // 
            this.cboThanhPhoCuoi.FormattingEnabled = true;
            this.cboThanhPhoCuoi.Location = new System.Drawing.Point(21, 88);
            this.cboThanhPhoCuoi.Name = "cboThanhPhoCuoi";
            this.cboThanhPhoCuoi.Size = new System.Drawing.Size(212, 21);
            this.cboThanhPhoCuoi.TabIndex = 5;
            // 
            // nudKhoangCach
            // 
            this.nudKhoangCach.Location = new System.Drawing.Point(21, 134);
            this.nudKhoangCach.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudKhoangCach.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudKhoangCach.Name = "nudKhoangCach";
            this.nudKhoangCach.Size = new System.Drawing.Size(218, 20);
            this.nudKhoangCach.TabIndex = 6;
            this.nudKhoangCach.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnTim);
            this.panel1.Controls.Add(this.cboDichDen);
            this.panel1.Controls.Add(this.cboXuatPhat);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(403, 25);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(807, 111);
            this.panel1.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(33, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Xuất phát";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(424, 19);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 13);
            this.label7.TabIndex = 1;
            this.label7.Text = "Đích đến";
            // 
            // cboXuatPhat
            // 
            this.cboXuatPhat.FormattingEnabled = true;
            this.cboXuatPhat.Location = new System.Drawing.Point(36, 35);
            this.cboXuatPhat.Name = "cboXuatPhat";
            this.cboXuatPhat.Size = new System.Drawing.Size(212, 21);
            this.cboXuatPhat.TabIndex = 7;
            // 
            // cboDichDen
            // 
            this.cboDichDen.FormattingEnabled = true;
            this.cboDichDen.Location = new System.Drawing.Point(427, 35);
            this.cboDichDen.Name = "cboDichDen";
            this.cboDichDen.Size = new System.Drawing.Size(212, 21);
            this.cboDichDen.TabIndex = 8;
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(659, 35);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(91, 22);
            this.btnTim.TabIndex = 9;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            // 
            // btnThemDuong
            // 
            this.btnThemDuong.Location = new System.Drawing.Point(17, 180);
            this.btnThemDuong.Name = "btnThemDuong";
            this.btnThemDuong.Size = new System.Drawing.Size(112, 34);
            this.btnThemDuong.TabIndex = 7;
            this.btnThemDuong.Text = "Thêm";
            this.btnThemDuong.UseVisualStyleBackColor = true;
            // 
            // btnXoaDuong
            // 
            this.btnXoaDuong.Location = new System.Drawing.Point(135, 180);
            this.btnXoaDuong.Name = "btnXoaDuong";
            this.btnXoaDuong.Size = new System.Drawing.Size(112, 34);
            this.btnXoaDuong.TabIndex = 8;
            this.btnXoaDuong.Text = "Xóa đường";
            this.btnXoaDuong.UseVisualStyleBackColor = true;
            // 
            // pnlBanDo
            // 
            this.pnlBanDo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBanDo.BackColor = System.Drawing.Color.Teal;
            this.pnlBanDo.Location = new System.Drawing.Point(410, 169);
            this.pnlBanDo.Name = "pnlBanDo";
            this.pnlBanDo.Size = new System.Drawing.Size(838, 549);
            this.pnlBanDo.TabIndex = 2;
            this.pnlBanDo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBanDo_Paint);
            // 
            // btnSuaDuong
            // 
            this.btnSuaDuong.Location = new System.Drawing.Point(253, 180);
            this.btnSuaDuong.Name = "btnSuaDuong";
            this.btnSuaDuong.Size = new System.Drawing.Size(112, 34);
            this.btnSuaDuong.TabIndex = 9;
            this.btnSuaDuong.Text = "Sửa";
            this.btnSuaDuong.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1266, 736);
            this.Controls.Add(this.pnlBanDo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ddd);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ddd.ResumeLayout(false);
            this.tabThanhPho.ResumeLayout(false);
            this.tabThanhPho.PerformLayout();
            this.tabKhoangCach.ResumeLayout(false);
            this.tabKhoangCach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThanhPho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKhoangCach)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl ddd;
        private System.Windows.Forms.TabPage tabThanhPho;
        private System.Windows.Forms.TabPage tabKhoangCach;
        private System.Windows.Forms.TextBox txtTenThanhPho;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaThanhPho;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvThanhPho;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ComboBox cboThanhPhoCuoi;
        private System.Windows.Forms.ComboBox cboThanhPhoDau;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudKhoangCach;
        private System.Windows.Forms.Button btnXoaDuong;
        private System.Windows.Forms.Button btnThemDuong;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.ComboBox cboDichDen;
        private System.Windows.Forms.ComboBox cboXuatPhat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel pnlBanDo;
        private System.Windows.Forms.Button btnSuaDuong;
    }
}

