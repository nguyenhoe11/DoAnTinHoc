using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Globalization;
using System.Text;

namespace GiaoHangTrongCacThanhPho
{
    public partial class Form1 : Form

    {
        private string maThanhPhoDangChon = null;
        private ChucNang chucNang = new ChucNang();

        private List<string> duongDangChon = new List<string>();
        private DanhSachThanhPho ds = new DanhSachThanhPho();
        private DanhSachKhoangCach dsKhoangCach =
            new DanhSachKhoangCach();

        private ThanhPho thanhPhoDangKeo = null;
        private float lechX;
        private float lechY;
        private const float BanKinhNode = 20;

        private string thuMucDuLieu = TimThuMucDuLieu();

        private static string TimThuMucDuLieu()
        {
            DirectoryInfo thuMuc = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (thuMuc != null)
            {
                if (File.Exists(Path.Combine(thuMuc.FullName, "ThongTinThanhPho.txt")))
                    return thuMuc.FullName;
                thuMuc = thuMuc.Parent;
            }
            return AppDomain.CurrentDomain.BaseDirectory;
        }
        private bool ThuocDuongDangChon(string a, string b)
        {
            for (int i = 0; i < duongDangChon.Count - 1; i++)
            {
                string dau = duongDangChon[i];
                string cuoi = duongDangChon[i + 1];

                if ((dau == a && cuoi == b) ||
                    (dau == b && cuoi == a))
                {
                    return true;
                }
            }
            return false;
        }
        public Form1()
        {
            InitializeComponent();
            btnTim.Click -= btnTim_Click;
            btnTim.Click += btnTim_Click;

            btnThem.Click -= btnThem_Click;
            btnThem.Click += btnThem_Click;

            btnSua.Click -= btnSua_Click;
            btnSua.Click += btnSua_Click;

            btnXoa.Click -= btnXoa_Click;
            btnXoa.Click += btnXoa_Click;

            dgvThanhPho.CellClick -= dgvThanhPho_CellClick;
            dgvThanhPho.CellClick += dgvThanhPho_CellClick;
            pnlBanDo.BackColor = Color.White;
            nudKhoangCach.Minimum = 1;
            nudKhoangCach.Maximum = int.MaxValue;
            nudKhoangCach.DecimalPlaces = 0;

            btnThemDuong.Click -= btnThemDuong_Click;
            btnThemDuong.Click += btnThemDuong_Click;

            btnSuaDuong.Click -= btnSuaDuong_Click;
            btnSuaDuong.Click += btnSuaDuong_Click;

            btnXoaDuong.Click -= btnXoaDuong_Click;
            btnXoaDuong.Click += btnXoaDuong_Click;

            cboThanhPhoDau.SelectedIndexChanged -=
                ChonThanhPhoDuong_SelectedIndexChanged;
            cboThanhPhoDau.SelectedIndexChanged +=
                ChonThanhPhoDuong_SelectedIndexChanged;

            cboThanhPhoCuoi.SelectedIndexChanged -=
                ChonThanhPhoDuong_SelectedIndexChanged;
            cboThanhPhoCuoi.SelectedIndexChanged +=
                ChonThanhPhoDuong_SelectedIndexChanged;

            //  *** Giảm nhấp nháy khi kéo thành phố.
            PropertyInfo thuocTinh = typeof(Panel).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic
            );

            if (thuocTinh != null)
                thuocTinh.SetValue(pnlBanDo, true, null);

            // Gỡ rồi nối lại để tránh vẽ hai lần.
            pnlBanDo.Paint -= pnlBanDo_Paint;
            pnlBanDo.Paint += pnlBanDo_Paint;

            pnlBanDo.MouseDown += pnlBanDo_MouseDown;
            pnlBanDo.MouseMove += pnlBanDo_MouseMove;
            pnlBanDo.MouseUp += pnlBanDo_MouseUp;
            pnlBanDo.MouseCaptureChanged +=
                pnlBanDo_MouseCaptureChanged;

            pnlBanDo.Resize += delegate
            {
                pnlBanDo.Invalidate();
            };
            try
            {// Đọc thành phố
                ds.DocFile(Path.Combine(
                    thuMucDuLieu, "ThongTinThanhPho.txt"));
                //Đọc vị trí
                ds.DocViTri(Path.Combine(
                    thuMucDuLieu, "ViTri.txt"));
                //Đọc khoảng cách
                dsKhoangCach.DocFile(
                    Path.Combine(thuMucDuLieu, "KhoangCach.txt"),
                    ds
                );
                HienThiDuLieu();
                HienKhoangCachDangChon();
                pnlBanDo.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không đọc được dữ liệu:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void HienThiDuLieu()
        {
            dgvThanhPho.DataSource = ds.LayDanhSach();

            if (dgvThanhPho.Columns["X"] != null)
                dgvThanhPho.Columns["X"].Visible = false;

            if (dgvThanhPho.Columns["Y"] != null)
                dgvThanhPho.Columns["Y"].Visible = false;

            if (dgvThanhPho.Columns["MaTp"] != null)
                dgvThanhPho.Columns["MaTp"].HeaderText = "Mã";

            if (dgvThanhPho.Columns["TenTp"] != null)
                dgvThanhPho.Columns["TenTp"].HeaderText = "Thành phố";

            NapComboBox(cboThanhPhoDau);
            NapComboBox(cboThanhPhoCuoi);
            NapComboBox(cboXuatPhat);
            NapComboBox(cboDichDen);
        }
        private void NapComboBox(ComboBox cbo)
        {
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.DisplayMember = "TenTp";
            cbo.ValueMember = "MaTp";
            cbo.DataSource = ds.LayDanhSach();
        }
        private RectangleF LayVungVe()
        {
            return new RectangleF(
                90,
                50,
                Math.Max(1, pnlBanDo.ClientSize.Width - 180),
                Math.Max(1, pnlBanDo.ClientSize.Height - 120)
            );
        }
        private PointF LayToaDo(ThanhPho tp)
        {
            RectangleF vung = LayVungVe();

            return new PointF(
                vung.Left + tp.X * vung.Width,
                vung.Top + tp.Y * vung.Height
            );
        }

        private void pnlBanDo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            VeDuongNoi(g);
            VeThanhPho(g);
        }

        private void VeDuongNoi(Graphics g)
        {
            List<KhoangCach> cacDuong = dsKhoangCach.LayDanhSach();
            for (int luot = 0; luot < 2; luot++)
            {
                foreach (KhoangCach kc in cacDuong)
                {
                    bool duocChon = ThuocDuongDangChon(
                        kc.MaTpDi, kc.MaTpDen);

                    if (luot == 0 && duocChon) continue;
                    if (luot == 1 && !duocChon) continue;

                    ThanhPho dau = ds.TimTheoMa(kc.MaTpDi);
                    ThanhPho cuoi = ds.TimTheoMa(kc.MaTpDen);

                    if (dau == null || cuoi == null) continue;

                    PointF a = LayToaDo(dau);
                    PointF b = LayToaDo(cuoi);

                    if (duocChon)
                    {
                        using (Pen vienSang = new Pen(
                            Color.FromArgb(60, 0, 180, 100), 11))
                        {
                            g.DrawLine(vienSang, a, b);
                        }
                    }

                    using (Pen but = new Pen(
                        duocChon ? Color.Green : Color.Black,
                        duocChon ? 4f : 1f))
                    {
                        g.DrawLine(but, a, b);
                    }
                }
            }

            using (Brush nen = new SolidBrush(pnlBanDo.BackColor))
            {
                foreach (KhoangCach kc in cacDuong)
                {
                    ThanhPho dau = ds.TimTheoMa(kc.MaTpDi);
                    ThanhPho cuoi = ds.TimTheoMa(kc.MaTpDen);

                    if (dau == null || cuoi == null) continue;

                    PointF a = LayToaDo(dau);
                    PointF b = LayToaDo(cuoi);

                    bool duocChon = ThuocDuongDangChon(
                        kc.MaTpDi, kc.MaTpDen);

                    string chu = kc.KhoangCachTp + " km";

                    using (Font fontChu = new Font(
                        Font,
                        duocChon ? FontStyle.Bold : FontStyle.Regular))
                    {
                        SizeF kichThuoc = g.MeasureString(chu, fontChu);

                        float x = (a.X + b.X - kichThuoc.Width) / 2;
                        float y = (a.Y + b.Y - kichThuoc.Height) / 2;

                        g.FillRectangle(
                            nen, x - 3, y - 2,
                            kichThuoc.Width + 6,
                            kichThuoc.Height + 4
                        );

                        g.DrawString(
                            chu,
                            fontChu,
                            duocChon ? Brushes.Green : Brushes.Black,
                            x, y
                        );
                    }
                }
            }
        }

        private void VeThanhPho(Graphics g)
        {
            using (StringFormat canGiua = new StringFormat())
            using (Brush nen = new SolidBrush(pnlBanDo.BackColor))
            {
                canGiua.Alignment = StringAlignment.Center;
                canGiua.LineAlignment = StringAlignment.Center;

                foreach (ThanhPho tp in ds.LayDanhSach())
                {
                    PointF p = LayToaDo(tp);

                    RectangleF hinhTron = new RectangleF(
                        p.X - BanKinhNode,
                        p.Y - BanKinhNode,
                        BanKinhNode * 2,
                        BanKinhNode * 2
                    );

                    g.FillEllipse(nen, hinhTron);
                    g.DrawEllipse(Pens.Black, hinhTron);

                    g.DrawString(
                        tp.MaTp,
                        Font,
                        Brushes.Black,
                        hinhTron,
                        canGiua
                    );
                    SizeF kichThuoc = g.MeasureString(tp.TenTp, Font);

                    float tenX = p.X - kichThuoc.Width / 2;
                    float tenY = p.Y + BanKinhNode + 5;

                    g.FillRectangle(
                        nen,
                        tenX - 2,
                        tenY,
                        kichThuoc.Width + 4,
                        kichThuoc.Height
                    );

                    g.DrawString(
                        tp.TenTp, Font, Brushes.Black, tenX, tenY);
                }
            }
        }

        private void pnlBanDo_MouseDown(
            object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            List<ThanhPho> danhSach = ds.LayDanhSach();

            for (int i = danhSach.Count - 1; i >= 0; i--)
            {
                ThanhPho tp = danhSach[i];
                PointF p = LayToaDo(tp);

                float dx = e.X - p.X;
                float dy = e.Y - p.Y;
                if (dx * dx + dy * dy <= BanKinhNode * BanKinhNode)
                {
                    thanhPhoDangKeo = tp;

                    lechX = p.X - e.X;
                    lechY = p.Y - e.Y;

                    pnlBanDo.Capture = true;
                    pnlBanDo.Cursor = Cursors.SizeAll;
                    break;
                }
            }
        }

        private void pnlBanDo_MouseMove(
            object sender, MouseEventArgs e)
        {
            if (thanhPhoDangKeo == null) return;
            RectangleF vung = LayVungVe();
            float x = (e.X + lechX - vung.Left) / vung.Width;
            float y = (e.Y + lechY - vung.Top) / vung.Height;
            thanhPhoDangKeo.X = Math.Max(0, Math.Min(1, x));
            thanhPhoDangKeo.Y = Math.Max(0, Math.Min(1, y));
            pnlBanDo.Invalidate();
        }

        private void pnlBanDo_MouseUp(
    object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;
            bool dangKeoThanhPho = thanhPhoDangKeo != null;
            DungKeo();
            if (dangKeoThanhPho)
                LuuDuLieu();
        }
        private void pnlBanDo_MouseCaptureChanged(
            object sender, EventArgs e)
        {
            if (!pnlBanDo.Capture)
                DungKeo();
        }
        private void DungKeo()
        {
            thanhPhoDangKeo = null;
            pnlBanDo.Capture = false;
            pnlBanDo.Cursor = Cursors.Default;
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            string maDau = cboXuatPhat.SelectedValue as string;
            string maCuoi = cboDichDen.SelectedValue as string;
            if (maDau == null || maCuoi == null)
            {
                MessageBox.Show("Hãy chọn thành phố xuất phát và đích đến.");
                return;
            }
            long tongKm;
            duongDangChon = chucNang.TimDuongNganNhat(
                ds, dsKhoangCach, maDau, maCuoi, out tongKm
            );
            pnlBanDo.Invalidate();
            if (duongDangChon.Count == 0)
            {
                MessageBox.Show("Không có đường đi giữa hai thành phố.");
                return;
            }
            List<string> tenThanhPho = new List<string>();

            foreach (string ma in duongDangChon)
                tenThanhPho.Add(ds.TimTheoMa(ma).TenTp);
            MessageBox.Show(
                string.Join(" → ", tenThanhPho) +
                "\nTổng khoảng cách: " + tongKm + " km",
                "Đường đi ngắn nhất"
            );
        }

            private void dgvThanhPho_CellClick(
    object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ThanhPho tp = dgvThanhPho.Rows[e.RowIndex]
                .DataBoundItem as ThanhPho;
            if (tp == null) return;
            maThanhPhoDangChon = tp.MaTp;
            txtMaThanhPho.Text = tp.MaTp;
            txtTenThanhPho.Text = tp.TenTp;
        }

        private void CapNhatSauThayDoi()
        {
            duongDangChon.Clear();
            DungKeo();
            HienThiDuLieu();
            dgvThanhPho.ClearSelection();
            maThanhPhoDangChon = null;
            txtMaThanhPho.Clear();
            txtTenThanhPho.Clear();
            pnlBanDo.Invalidate();
            LuuDuLieu();
        }

        private bool KiemTraThongTin(string ma, string ten)
        {
            if (string.IsNullOrWhiteSpace(ma) ||
                string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Nhập đầy đủ mã và tên thành phố.");
                return false;
            }
            char[] kyTuCam = { ',', '\r', '\n' };
            if (ma.IndexOfAny(kyTuCam) >= 0 ||
                ten.IndexOfAny(kyTuCam) >= 0)
            {
                MessageBox.Show(
                    "Mã và tên không được chứa dấu phẩy hoặc xuống dòng.");
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaThanhPho.Text.Trim();
            string ten = txtTenThanhPho.Text.Trim();

            if (!KiemTraThongTin(ma, ten))
                return;
            if (ds.TimTheoMa(ma) != null)
            {
                MessageBox.Show("Mã thành phố đã tồn tại.");
                return;
            }
            ThanhPho tp = new ThanhPho(ma, ten);
            tp.X = 0.5f;
            tp.Y = 0.5f;

            ds.ThemCuoi(tp);
            CapNhatSauThayDoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maThanhPhoDangChon == null)
            {
                MessageBox.Show("Chọn thành phố cần sửa trong bảng.");
                return;
            }
            string ma = txtMaThanhPho.Text.Trim();
            string ten = txtTenThanhPho.Text.Trim();
            if (!KiemTraThongTin(ma, ten))
                return;
            if (ma != maThanhPhoDangChon)
            {
                MessageBox.Show(
                    "Giữ nguyên mã thành phố. Chức năng này chỉ sửa tên.");
                return;
            }
            if (!ds.Sua(maThanhPhoDangChon, ten))
            {
                MessageBox.Show("Thành phố không còn tồn tại.");
                return;
            }
            CapNhatSauThayDoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maThanhPhoDangChon == null)
            {
                MessageBox.Show("Chọn thành phố cần xóa trong bảng.");
                return;
            }
            ThanhPho tp = ds.TimTheoMa(maThanhPhoDangChon);
            if (tp == null)
            {
                MessageBox.Show("Thành phố không còn tồn tại.");
                return;
            }
            DialogResult traLoi = MessageBox.Show(
                "Xóa " + tp.TenTp +
                " và tất cả đường nối liên quan?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (traLoi != DialogResult.Yes)
                return;
            dsKhoangCach.XoaTheoThanhPho(maThanhPhoDangChon);
            ds.Xoa(maThanhPhoDangChon);
            CapNhatSauThayDoi();
        }
        private bool LayHaiThanhPho(out string maDau, out string maCuoi)
        {
            maDau = cboThanhPhoDau.SelectedValue as string;
            maCuoi = cboThanhPhoCuoi.SelectedValue as string;
            if (maDau == null || maCuoi == null ||
                ds.TimTheoMa(maDau) == null ||
                ds.TimTheoMa(maCuoi) == null)
            {
                MessageBox.Show("Hãy chọn đủ hai thành phố.");
                return false;
            }
            if (maDau == maCuoi)
            {
                MessageBox.Show("Hai thành phố phải khác nhau.");
                return false;
            }
            return true;
        }
        private void btnThemDuong_Click(object sender, EventArgs e)
        {
            string maDau, maCuoi;

            if (!LayHaiThanhPho(out maDau, out maCuoi))
                return;
            if (dsKhoangCach.TimDuong(maDau, maCuoi) != null)
            {
                MessageBox.Show("Đường đã tồn tại. Hãy dùng nút Sửa.");
                return;
            }
            int km = (int)nudKhoangCach.Value;
            if (km <= 0)
            {
                MessageBox.Show("Khoảng cách phải lớn hơn 0.");
                return;
            }
            dsKhoangCach.ThemHoacSua(maDau, maCuoi, km);

            duongDangChon.Clear();
            pnlBanDo.Invalidate();
            if (LuuDuLieu())
                MessageBox.Show("Đã thêm đường nối và lưu vào file.");
        }

        private void btnSuaDuong_Click(object sender, EventArgs e)
        {
            string maDau, maCuoi;

            if (!LayHaiThanhPho(out maDau, out maCuoi))
                return;
            if (dsKhoangCach.TimDuong(maDau, maCuoi) == null)
            {
                MessageBox.Show("Đường chưa tồn tại. Hãy dùng nút Thêm.");
                return;
            }
            int km = (int)nudKhoangCach.Value;
            if (km <= 0)
            {
                MessageBox.Show("Khoảng cách phải lớn hơn 0.");
                return;
            }
            dsKhoangCach.ThemHoacSua(maDau, maCuoi, km);
            duongDangChon.Clear();
            pnlBanDo.Invalidate();
            if (LuuDuLieu())
                MessageBox.Show("Đã sửa khoảng cách và lưu vào file.");
        }
        private void btnXoaDuong_Click(object sender, EventArgs e)
        {
            string maDau, maCuoi;
            if (!LayHaiThanhPho(out maDau, out maCuoi))
                return;
            if (dsKhoangCach.TimDuong(maDau, maCuoi) == null)
            {
                MessageBox.Show("Hai thành phố chưa có đường nối trực tiếp.");
                return;
            }
            string tenDau = ds.TimTheoMa(maDau).TenTp;
            string tenCuoi = ds.TimTheoMa(maCuoi).TenTp;
            DialogResult traLoi = MessageBox.Show(
                "Xóa đường nối giữa " + tenDau + " và " + tenCuoi + "?",
                "Xác nhận xóa đường",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (traLoi != DialogResult.Yes)
                return;
            dsKhoangCach.XoaDuong(maDau, maCuoi);
            duongDangChon.Clear();
            pnlBanDo.Invalidate();
            HienKhoangCachDangChon();
            LuuDuLieu();
        }

        private void HienKhoangCachDangChon()
        {
            string maDau = cboThanhPhoDau.SelectedValue as string;
            string maCuoi = cboThanhPhoCuoi.SelectedValue as string;
            KhoangCach kc = dsKhoangCach.TimDuong(maDau, maCuoi);
            if (kc == null)
            {
                nudKhoangCach.Value = nudKhoangCach.Minimum;
            }
            else
            {
                nudKhoangCach.Value = kc.KhoangCachTp;
            }
        }

        private void ChonThanhPhoDuong_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            HienKhoangCachDangChon();
        }
        private bool LuuDuLieu()
        {
            try
            {
                List<string> dongThanhPho = new List<string>();
                List<string> dongViTri = new List<string>();
                List<string> dongKhoangCach = new List<string>();

                foreach (ThanhPho tp in ds.LayDanhSach())
                {
                    dongThanhPho.Add(
                        tp.MaTp + "," + tp.TenTp
                    );

                    dongViTri.Add(
                        tp.MaTp + "," +
                        tp.X.ToString(CultureInfo.InvariantCulture) + "," +
                        tp.Y.ToString(CultureInfo.InvariantCulture)
                    );
                }

                foreach (KhoangCach kc in dsKhoangCach.LayDanhSach())
                {
                    dongKhoangCach.Add(
                        kc.MaTpDi + "," +
                        kc.MaTpDen + "," +
                        kc.KhoangCachTp
                    );
                }
                File.WriteAllLines(
                    Path.Combine(thuMucDuLieu, "ThongTinThanhPho.txt"),
                    dongThanhPho,
                    Encoding.UTF8
                );
                File.WriteAllLines(
                    Path.Combine(thuMucDuLieu, "KhoangCach.txt"),
                    dongKhoangCach,
                    Encoding.UTF8
                );
                File.WriteAllLines(
                    Path.Combine(thuMucDuLieu, "ViTri.txt"),
                    dongViTri,
                    Encoding.UTF8
                );
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không lưu đầy đủ được dữ liệu:\n" + ex.Message +
                    "\nThay đổi vẫn đang nằm trong bộ nhớ.",
                    "Lỗi lưu file",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }


    }
    }
