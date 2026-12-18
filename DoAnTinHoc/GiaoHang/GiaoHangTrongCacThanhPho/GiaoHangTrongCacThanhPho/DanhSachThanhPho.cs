using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace GiaoHangTrongCacThanhPho
{
    internal class DanhSachThanhPho
    {
        private NodeThanhPho _head;
        private NodeThanhPho _tail;

        public DanhSachThanhPho()
        {
            _head = null;
            _tail = null;
        }

        public void ThemCuoi(ThanhPho thanhPho)
        {
            NodeThanhPho nodeMoi = new NodeThanhPho(thanhPho);

            if (_head == null)
            {
                _head = nodeMoi;
                _tail = nodeMoi;
            }
            else
            {
                _tail.Next = nodeMoi;
                nodeMoi.Prev = _tail;
                _tail = nodeMoi;
            }
        }

        public ThanhPho TimTheoMa(string ma)
        {
            NodeThanhPho hienTai = _head;
            while (hienTai != null)
            {
                if (hienTai.Data.MaTp == ma)
                    return hienTai.Data;

                hienTai = hienTai.Next;
            }
            return null;
        }

        public void DocFile(string duongDan)
        {
            _head = null;
            _tail = null;
            foreach (string dong in File.ReadAllLines(
                duongDan, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(dong)) continue;
                string[] parts = dong.Split(',');
                if (parts.Length != 2)
                    throw new FormatException(
                        "Dòng thành phố không hợp lệ: " + dong);
                string ma = parts[0].Trim();
                string ten = parts[1].Trim();
                if (ma == "" || ten == "")
                    throw new FormatException("Mã và tên không được trống.");
                if (TimTheoMa(ma) != null)
                    throw new FormatException("Trùng mã thành phố: " + ma);
                ThemCuoi(new ThanhPho(ma, ten));
            }
        }

        public void DocViTri(string duongDan)
        {
            foreach (string dong in File.ReadAllLines(
                duongDan, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(dong)) continue;
                string[] parts = dong.Split(',');
                float x, y;
                if (parts.Length != 3 ||
                    !float.TryParse(parts[1].Trim(),
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture, out x) ||
                    !float.TryParse(parts[2].Trim(),
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture, out y) ||
                    float.IsNaN(x) || float.IsNaN(y) ||
                    x < 0 || x > 1 || y < 0 || y > 1)
                {
                    throw new FormatException(
                        "Dòng vị trí không hợp lệ: " + dong);
                }
                ThanhPho tp = TimTheoMa(parts[0].Trim());

                if (tp == null)
                    throw new FormatException(
                        "Không tìm thấy thành phố: " + parts[0]);
                tp.X = x;
                tp.Y = y;
            }
        }

        public List<ThanhPho> LayDanhSach()
        {
            List<ThanhPho> ketQua = new List<ThanhPho>();
            NodeThanhPho hienTai = _head;

            while (hienTai != null)
            {
                ketQua.Add(hienTai.Data);
                hienTai = hienTai.Next;
            }
            return ketQua;
        }
        public bool Sua(string ma, string tenMoi)
        {
            ThanhPho tp = TimTheoMa(ma);
            if (tp == null)
                return false;
            tp.TenTp = tenMoi;
            return true;
        }

        public bool Xoa(string ma)
        {
            NodeThanhPho hienTai = _head;
            while (hienTai != null)
            {
                if (hienTai.Data.MaTp == ma)
                {
                    if (hienTai.Prev != null)
                        hienTai.Prev.Next = hienTai.Next;
                    else
                        _head = hienTai.Next;

                    if (hienTai.Next != null)
                        hienTai.Next.Prev = hienTai.Prev;
                    else
                        _tail = hienTai.Prev;
                    return true;
                }
                hienTai = hienTai.Next;
            }
            return false;
        }
    }
}