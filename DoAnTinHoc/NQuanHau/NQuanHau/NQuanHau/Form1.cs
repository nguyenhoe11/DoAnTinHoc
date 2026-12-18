using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NQuanHau
{
    public partial class Form1 : Form
    {
        private HauQuay hauQuay = new HauQuay();

        private List<NghiemHau> dsNghiem = new List<NghiemHau>();
        private int viTriDangXem = -1;

        private int[] banCoDangVe = new int[0];
        private int hangDanhDau = -1;
        private int cotDanhDau = -1;
        private bool danhDauAnToan = true;
        private List<BuocGiai> dsBuoc = new List<BuocGiai>();
        private int buocHienTai = 0;
        private int soLanGoBo = 0;

        private const int LeBanCo = 28;

        private string thuMucDuLieu = TimThuMucDuLieu("N.txt");

        private static string TimThuMucDuLieu(string tenFile)
        {
            DirectoryInfo thuMuc = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (thuMuc != null)
            {
                if (File.Exists(Path.Combine(thuMuc.FullName, tenFile)))
                    return thuMuc.FullName;
                thuMuc = thuMuc.Parent;
            }
            return AppDomain.CurrentDomain.BaseDirectory;
        }
        public Form1()
        {
            InitializeComponent();

            nudN.Minimum = HauQuay.NNhoNhat;
            nudN.Maximum = HauQuay.NLonNhat;
            nudN.Value = 8;
            PropertyInfo thuocTinh = typeof(Panel).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic
            );
            if (thuocTinh != null)
                thuocTinh.SetValue(pnlBanCo, true, null);
            pnlBanCo.Resize += delegate
            {
                pnlBanCo.Invalidate();
            };
            DatLaiBanCo();
        }
       private void DatLaiBanCo()
        {
            int n = (int)nudN.Value;

            dsNghiem = new List<NghiemHau>();
            viTriDangXem = -1;
            banCoDangVe = HauQuay.TaoBanCoTrong(n);
            BoDanhDau();
            lblSoNghiem.Text = "Số nghiệm: –";
            lblDangXem.Text = "Đang xem: –";
            lblSoLanQuayLui.Text = "Số lần quay lui: –";
            lblViTri.Text = "Vị trí: –";
            lblTrangThai.Text = "Bàn cờ " + n + " x " + n + ". Bấm \"Giải\" để tìm tất cả nghiệm.";
            pnlBanCo.Invalidate();
        }
        private void BoDanhDau()
        {
            hangDanhDau = -1;
            cotDanhDau = -1;
            danhDauAnToan = true;
        }
        private void nudN_ValueChanged(object sender, EventArgs e)
        {
            DungQuayLui();
            DatLaiBanCo();
        }
        private void btnDocFile_Click(object sender, EventArgs e)
        {
            DungQuayLui();
            string duongDan = Path.Combine(thuMucDuLieu, "N.txt");
            try
            {
                int n = hauQuay.DocN(duongDan);
                nudN.Value = n;
                lblTrangThai.Text = "Đã đọc N = " + n + " từ file N.txt.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không đọc được file N.txt:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnGiai_Click(object sender, EventArgs e)
        {
            DungQuayLui();
            int n = (int)nudN.Value;
            dsNghiem = hauQuay.Giai(n);
            BoDanhDau();
            lblSoNghiem.Text = "Số nghiệm: " + dsNghiem.Count;
            lblSoLanQuayLui.Text = "Số lần quay lui: " + hauQuay.SoLanQuayLui;
            if (dsNghiem.Count == 0)
            {
                viTriDangXem = -1;
                banCoDangVe = HauQuay.TaoBanCoTrong(n);
                lblDangXem.Text = "Đang xem: –";
                lblViTri.Text = "Vị trí: –";
                lblTrangThai.Text = "Không có cách đặt " + n + " quân hậu thỏa mãn.";
                pnlBanCo.Invalidate();
            }
            else
            {
                viTriDangXem = 0;
                HienNghiem();
            }
            try
            {
                hauQuay.GhiKetQua(Path.Combine(thuMucDuLieu, "KetQua.txt"));
                lblTrangThai.Text += "\nĐã ghi kết quả vào file KetQua.txt.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không ghi được file kết quả:\n" + ex.Message,
                    "Lỗi lưu file",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void HienNghiem()
        {
            NghiemHau nghiem = dsNghiem[viTriDangXem];
            banCoDangVe = nghiem.ViTri;
            BoDanhDau();
            lblDangXem.Text = "Đang xem: " + (viTriDangXem + 1) + " / " + dsNghiem.Count;
            lblViTri.Text = "Vị trí: " + nghiem.ChuoiViTri();
            lblTrangThai.Text = "Tìm được " + dsNghiem.Count + " nghiệm với N = " + nghiem.SoHau + ".";
            pnlBanCo.Invalidate();
        }
       private void btnTruoc_Click(object sender, EventArgs e)
        {
            DungQuayLui();
            if (dsNghiem.Count == 0)
            {
                MessageBox.Show("Hãy bấm \"Giải\" để tìm nghiệm trước.");
                return;
            }
            viTriDangXem = (viTriDangXem - 1 + dsNghiem.Count) % dsNghiem.Count;
            HienNghiem();
        }
        private void btnSau_Click(object sender, EventArgs e)
        {
            DungQuayLui();

            if (dsNghiem.Count == 0)
            {
                MessageBox.Show("Hãy bấm \"Giải\" để tìm nghiệm trước.");
                return;
            }
            viTriDangXem = (viTriDangXem + 1) % dsNghiem.Count;
            HienNghiem();
        }
        private void btnXemQuayLui_Click(object sender, EventArgs e)
        {
 
            if (tmrQuayLui.Enabled)
            {
                DungQuayLui();
                lblTrangThai.Text = "Đã dừng xem quay lui.";
                return;
            }
            int n = (int)nudN.Value;
            dsBuoc = hauQuay.TimNghiemDauTienTungBuoc(n);
            buocHienTai = 0;
            soLanGoBo = 0;
            dsNghiem = new List<NghiemHau>();
            viTriDangXem = -1;
            lblSoNghiem.Text = "Số nghiệm: –";
            lblDangXem.Text = "Đang xem: –";
            lblViTri.Text = "Vị trí: –";
            tmrQuayLui.Interval = TinhKhoangThoiGian();
            tmrQuayLui.Start();
            btnXemQuayLui.Text = "Dừng";
        }
        private void DungQuayLui()
        {
            tmrQuayLui.Stop();
            btnXemQuayLui.Text = "Xem quay lui";
        }
        private int TinhKhoangThoiGian()
        {
            return 1000 / tbTocDo.Value;
        }
        private void tbTocDo_Scroll(object sender, EventArgs e)
        {
            tmrQuayLui.Interval = TinhKhoangThoiGian();
        }
        private void tmrQuayLui_Tick(object sender, EventArgs e)
        {
            if (buocHienTai >= dsBuoc.Count)
            {
                DungQuayLui();
                if (dsBuoc.Count == 0 ||
                    dsBuoc[dsBuoc.Count - 1].Loai != LoaiBuoc.XongNghiem)
                {
                    BoDanhDau();
                    pnlBanCo.Invalidate();
                    lblTrangThai.Text = "Đã thử hết mọi cách: không có nghiệm với N = " + nudN.Value + ".";
                }
                return;
            }
            BuocGiai buoc = dsBuoc[buocHienTai];
            banCoDangVe = buoc.BanCo;
            BoDanhDau();
            switch (buoc.Loai)
            {
                case LoaiBuoc.Thu:
                    hangDanhDau = buoc.Hang;
                    cotDanhDau = buoc.Cot;
                    danhDauAnToan = buoc.AnToan;
                    lblTrangThai.Text = "Thử hàng " + (buoc.Hang + 1) + ", cột " + (buoc.Cot + 1) + ": " +
                        (buoc.AnToan ? "an toàn." : "bị khống chế.");
                    break;
                case LoaiBuoc.Dat:
                    lblTrangThai.Text = "Đặt hậu tại hàng " + (buoc.Hang + 1) + ", cột " + (buoc.Cot + 1) + ".";
                    break;

                case LoaiBuoc.GoBo:
                    soLanGoBo++;
                    lblTrangThai.Text = "Quay lui: gỡ hậu ở hàng " + (buoc.Hang + 1) + ", cột " + (buoc.Cot + 1) + ".";
                    break;

                case LoaiBuoc.XongNghiem:
                    NghiemHau nghiem = new NghiemHau(buoc.BanCo);
                    lblViTri.Text = "Vị trí: " + nghiem.ChuoiViTri();
                    lblTrangThai.Text = "Tìm được nghiệm đầu tiên sau " + dsBuoc.Count + " bước.";
                    break;
            }
            lblSoLanQuayLui.Text = "Số lần quay lui: " + soLanGoBo;
            buocHienTai++;
            pnlBanCo.Invalidate();
        }
        private void pnlBanCo_Paint(object sender, PaintEventArgs e)
        {
            int n = banCoDangVe.Length;
            if (n == 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            int kichThuoc = Math.Min(pnlBanCo.ClientSize.Width, pnlBanCo.ClientSize.Height) - LeBanCo - 10;
            if (kichThuoc <= 0) return;
            float o = (float)kichThuoc / n;   // cạnh của một ô
            float x0 = LeBanCo;
            float y0 = LeBanCo;
            using (StringFormat canGiua = new StringFormat())
            using (Brush oSang = new SolidBrush(Color.FromArgb(240, 217, 181)))
            using (Brush oToi = new SolidBrush(Color.FromArgb(181, 136, 99)))
            using (Brush oAnToan = new SolidBrush(Color.FromArgb(255, 230, 120)))
            using (Brush oKhongAnToan = new SolidBrush(Color.FromArgb(235, 110, 110)))
            using (Font fontSo = new Font("Segoe UI", 9))
            using (Font fontHau = new Font("Segoe UI Symbol", o * 0.6f, GraphicsUnit.Pixel))
            {
                canGiua.Alignment = StringAlignment.Center;
                canGiua.LineAlignment = StringAlignment.Center;

                for (int hang = 0; hang < n; hang++)
                {
                    for (int cot = 0; cot < n; cot++)
                    {
                        RectangleF oCo = new RectangleF(x0 + cot * o, y0 + hang * o, o, o);
                        Brush nen = (hang + cot) % 2 == 0 ? oSang : oToi;
                        if (hang == hangDanhDau && cot == cotDanhDau)
                            nen = danhDauAnToan ? oAnToan : oKhongAnToan;
                        g.FillRectangle(nen, oCo);
                        bool coHau = banCoDangVe[hang] == cot;
                        bool dangThu = hang == hangDanhDau && cot == cotDanhDau;
                        if (coHau || dangThu)
                        {
                            Brush mauHau = dangThu && !danhDauAnToan ? Brushes.DarkRed : Brushes.Black;
                            g.DrawString("♛", fontHau, mauHau, oCo, canGiua);
                        }
                    }
                }
                g.DrawRectangle(Pens.Black, x0, y0, o * n, o * n);
                for (int i = 0; i < n; i++)
                {
                    RectangleF soCot = new RectangleF(x0 + i * o, 0, o, LeBanCo);
                    RectangleF soHang = new RectangleF(0, y0 + i * o, LeBanCo, o);
                    g.DrawString((i + 1).ToString(), fontSo, Brushes.Black, soCot, canGiua);
                    g.DrawString((i + 1).ToString(), fontSo, Brushes.Black, soHang, canGiua);
                }
            }
        }
    }
}
