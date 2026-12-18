namespace NQuanHau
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.nudN = new System.Windows.Forms.NumericUpDown();
            this.btnDocFile = new System.Windows.Forms.Button();
            this.btnGiai = new System.Windows.Forms.Button();
            this.btnXemQuayLui = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tbTocDo = new System.Windows.Forms.TrackBar();
            this.btnTruoc = new System.Windows.Forms.Button();
            this.btnSau = new System.Windows.Forms.Button();
            this.grpKetQua = new System.Windows.Forms.GroupBox();
            this.lblSoNghiem = new System.Windows.Forms.Label();
            this.lblDangXem = new System.Windows.Forms.Label();
            this.lblSoLanQuayLui = new System.Windows.Forms.Label();
            this.lblViTri = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.pnlBanCo = new System.Windows.Forms.Panel();
            this.tmrQuayLui = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbTocDo)).BeginInit();
            this.grpKetQua.SuspendLayout();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Số quân hậu (N)";
            //
            // nudN
            //
            this.nudN.Location = new System.Drawing.Point(23, 40);
            this.nudN.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudN.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudN.Name = "nudN";
            this.nudN.Size = new System.Drawing.Size(117, 20);
            this.nudN.TabIndex = 1;
            this.nudN.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.nudN.ValueChanged += new System.EventHandler(this.nudN_ValueChanged);
            //
            // btnDocFile
            //
            this.btnDocFile.Location = new System.Drawing.Point(150, 37);
            this.btnDocFile.Name = "btnDocFile";
            this.btnDocFile.Size = new System.Drawing.Size(120, 25);
            this.btnDocFile.TabIndex = 2;
            this.btnDocFile.Text = "Đọc N từ file";
            this.btnDocFile.UseVisualStyleBackColor = true;
            this.btnDocFile.Click += new System.EventHandler(this.btnDocFile_Click);
            //
            // btnGiai
            //
            this.btnGiai.Location = new System.Drawing.Point(23, 80);
            this.btnGiai.Name = "btnGiai";
            this.btnGiai.Size = new System.Drawing.Size(117, 32);
            this.btnGiai.TabIndex = 3;
            this.btnGiai.Text = "Giải";
            this.btnGiai.UseVisualStyleBackColor = true;
            this.btnGiai.Click += new System.EventHandler(this.btnGiai_Click);
            //
            // btnXemQuayLui
            //
            this.btnXemQuayLui.Location = new System.Drawing.Point(150, 80);
            this.btnXemQuayLui.Name = "btnXemQuayLui";
            this.btnXemQuayLui.Size = new System.Drawing.Size(120, 32);
            this.btnXemQuayLui.TabIndex = 4;
            this.btnXemQuayLui.Text = "Xem quay lui";
            this.btnXemQuayLui.UseVisualStyleBackColor = true;
            this.btnXemQuayLui.Click += new System.EventHandler(this.btnXemQuayLui_Click);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Tốc độ xem quay lui";
            //
            // tbTocDo
            //
            this.tbTocDo.Location = new System.Drawing.Point(20, 142);
            this.tbTocDo.Maximum = 20;
            this.tbTocDo.Minimum = 1;
            this.tbTocDo.Name = "tbTocDo";
            this.tbTocDo.Size = new System.Drawing.Size(250, 45);
            this.tbTocDo.TabIndex = 6;
            this.tbTocDo.Value = 8;
            this.tbTocDo.Scroll += new System.EventHandler(this.tbTocDo_Scroll);
            //
            // btnTruoc
            //
            this.btnTruoc.Location = new System.Drawing.Point(23, 195);
            this.btnTruoc.Name = "btnTruoc";
            this.btnTruoc.Size = new System.Drawing.Size(117, 30);
            this.btnTruoc.TabIndex = 7;
            this.btnTruoc.Text = "< Nghiệm trước";
            this.btnTruoc.UseVisualStyleBackColor = true;
            this.btnTruoc.Click += new System.EventHandler(this.btnTruoc_Click);
            //
            // btnSau
            //
            this.btnSau.Location = new System.Drawing.Point(150, 195);
            this.btnSau.Name = "btnSau";
            this.btnSau.Size = new System.Drawing.Size(120, 30);
            this.btnSau.TabIndex = 8;
            this.btnSau.Text = "Nghiệm sau >";
            this.btnSau.UseVisualStyleBackColor = true;
            this.btnSau.Click += new System.EventHandler(this.btnSau_Click);
            //
            // grpKetQua
            //
            this.grpKetQua.Controls.Add(this.lblSoNghiem);
            this.grpKetQua.Controls.Add(this.lblDangXem);
            this.grpKetQua.Controls.Add(this.lblSoLanQuayLui);
            this.grpKetQua.Controls.Add(this.lblViTri);
            this.grpKetQua.Location = new System.Drawing.Point(20, 245);
            this.grpKetQua.Name = "grpKetQua";
            this.grpKetQua.Size = new System.Drawing.Size(250, 165);
            this.grpKetQua.TabIndex = 9;
            this.grpKetQua.TabStop = false;
            this.grpKetQua.Text = "Kết quả";
            //
            // lblSoNghiem
            //
            this.lblSoNghiem.Location = new System.Drawing.Point(12, 25);
            this.lblSoNghiem.Name = "lblSoNghiem";
            this.lblSoNghiem.Size = new System.Drawing.Size(225, 20);
            this.lblSoNghiem.TabIndex = 0;
            this.lblSoNghiem.Text = "Số nghiệm: –";
            //
            // lblDangXem
            //
            this.lblDangXem.Location = new System.Drawing.Point(12, 50);
            this.lblDangXem.Name = "lblDangXem";
            this.lblDangXem.Size = new System.Drawing.Size(225, 20);
            this.lblDangXem.TabIndex = 1;
            this.lblDangXem.Text = "Đang xem: –";
            //
            // lblSoLanQuayLui
            //
            this.lblSoLanQuayLui.Location = new System.Drawing.Point(12, 75);
            this.lblSoLanQuayLui.Name = "lblSoLanQuayLui";
            this.lblSoLanQuayLui.Size = new System.Drawing.Size(225, 20);
            this.lblSoLanQuayLui.TabIndex = 2;
            this.lblSoLanQuayLui.Text = "Số lần quay lui: –";
            //
            // lblViTri
            //
            this.lblViTri.Location = new System.Drawing.Point(12, 100);
            this.lblViTri.Name = "lblViTri";
            this.lblViTri.Size = new System.Drawing.Size(225, 55);
            this.lblViTri.TabIndex = 3;
            this.lblViTri.Text = "Vị trí: –";
            //
            // lblTrangThai
            //
            this.lblTrangThai.Location = new System.Drawing.Point(20, 425);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(250, 120);
            this.lblTrangThai.TabIndex = 10;
            this.lblTrangThai.Text = "";
            //
            // pnlBanCo
            //
            this.pnlBanCo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBanCo.BackColor = System.Drawing.Color.White;
            this.pnlBanCo.Location = new System.Drawing.Point(290, 15);
            this.pnlBanCo.Name = "pnlBanCo";
            this.pnlBanCo.Size = new System.Drawing.Size(570, 570);
            this.pnlBanCo.TabIndex = 11;
            this.pnlBanCo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBanCo_Paint);
            //
            // tmrQuayLui
            //
            this.tmrQuayLui.Interval = 125;
            this.tmrQuayLui.Tick += new System.EventHandler(this.tmrQuayLui_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(875, 600);
            this.Controls.Add(this.pnlBanCo);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.grpKetQua);
            this.Controls.Add(this.btnSau);
            this.Controls.Add(this.btnTruoc);
            this.Controls.Add(this.tbTocDo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnXemQuayLui);
            this.Controls.Add(this.btnGiai);
            this.Controls.Add(this.btnDocFile);
            this.Controls.Add(this.nudN);
            this.Controls.Add(this.label1);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.Name = "Form1";
            this.Text = "Bài toán N quân hậu - Backtracking";
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbTocDo)).EndInit();
            this.grpKetQua.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudN;
        private System.Windows.Forms.Button btnDocFile;
        private System.Windows.Forms.Button btnGiai;
        private System.Windows.Forms.Button btnXemQuayLui;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TrackBar tbTocDo;
        private System.Windows.Forms.Button btnTruoc;
        private System.Windows.Forms.Button btnSau;
        private System.Windows.Forms.GroupBox grpKetQua;
        private System.Windows.Forms.Label lblSoNghiem;
        private System.Windows.Forms.Label lblDangXem;
        private System.Windows.Forms.Label lblSoLanQuayLui;
        private System.Windows.Forms.Label lblViTri;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Panel pnlBanCo;
        private System.Windows.Forms.Timer tmrQuayLui;
    }
}
