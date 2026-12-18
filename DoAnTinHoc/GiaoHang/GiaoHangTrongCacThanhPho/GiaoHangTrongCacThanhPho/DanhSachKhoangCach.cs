using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GiaoHangTrongCacThanhPho
{
    internal class DanhSachKhoangCach
    {
        private NodeKhoangCach _head;
        private NodeKhoangCach _tail;

        public DanhSachKhoangCach()
        {
            _head = null;
            _tail = null;
        }

        public void ThemCuoi(KhoangCach khoangCach)
        {
            NodeKhoangCach nodeMoi = new NodeKhoangCach(khoangCach);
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

        public void DocFile(
            string duongDan, DanhSachThanhPho thanhPho)
        {
            _head = null;
            _tail = null;
            foreach (string dong in File.ReadAllLines(
                duongDan, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(dong)) continue;

                string[] parts = dong.Split(',');
                int km;
                if (parts.Length != 3 ||
                    !int.TryParse(parts[2].Trim(), out km) ||
                    km <= 0)
                {
                    throw new FormatException(
                        "Dòng khoảng cách không hợp lệ: " + dong);
                }
                string maDi = parts[0].Trim();
                string maDen = parts[1].Trim();
                if (maDi == maDen)
                    throw new FormatException(
                        "Hai đầu đường phải khác nhau: " + dong);
                if (thanhPho.TimTheoMa(maDi) == null ||
                    thanhPho.TimTheoMa(maDen) == null)
                {
                    throw new FormatException(
                        "Đường nối chứa mã thành phố không tồn tại: " + dong);
                }
                // 2 chieu
                bool daCo = false;
                foreach (KhoangCach kc in LayDanhSach())
                {
                    if ((kc.MaTpDi == maDi && kc.MaTpDen == maDen) ||
                        (kc.MaTpDi == maDen && kc.MaTpDen == maDi))
                    {
                        daCo = true;
                        break;
                    }
                }
                if (daCo)
                    throw new FormatException("Trùng đường nối: " + dong);
                ThemCuoi(new KhoangCach(maDi, maDen, km));
            }
        }

        public List<KhoangCach> LayDanhSach()
        {
            List<KhoangCach> ketQua = new List<KhoangCach>();
            NodeKhoangCach hienTai = _head;
            while (hienTai != null)
            {
                ketQua.Add(hienTai.Data);
                hienTai = hienTai.Next;
            }
            return ketQua;
        }

        public void XoaTheoThanhPho(string ma)
        {
            NodeKhoangCach hienTai = _head;
            while (hienTai != null)
            {
                NodeKhoangCach keTiep = hienTai.Next;
                if (hienTai.Data.MaTpDi == ma ||
                    hienTai.Data.MaTpDen == ma)
                {
                    if (hienTai.Prev != null)
                        hienTai.Prev.Next = hienTai.Next;
                    else
                        _head = hienTai.Next;
                    if (hienTai.Next != null)
                        hienTai.Next.Prev = hienTai.Prev;
                    else
                        _tail = hienTai.Prev;
                }
                hienTai = keTiep;
            }
        }

        public KhoangCach TimDuong(string maDau, string maCuoi)
        {
            NodeKhoangCach hienTai = _head;

            while (hienTai != null)
            {
                KhoangCach kc = hienTai.Data;
                if ((kc.MaTpDi == maDau && kc.MaTpDen == maCuoi) ||
                    (kc.MaTpDi == maCuoi && kc.MaTpDen == maDau))
                {
                    return kc;
                }
                hienTai = hienTai.Next;
            }
            return null;
        }

        public void ThemHoacSua(string maDau, string maCuoi, int km)
        {
            if (maDau == maCuoi)
                throw new ArgumentException("Hai thành phố phải khác nhau.");
            if (km <= 0)
                throw new ArgumentException("Khoảng cách phải lớn hơn 0.");
            KhoangCach kc = TimDuong(maDau, maCuoi);
            if (kc == null)
            {
                ThemCuoi(new KhoangCach(maDau, maCuoi, km));
            }
            else
            {
                kc.KhoangCachTp = km;
            }
        }

        public bool XoaDuong(string maDau, string maCuoi)
        {
            NodeKhoangCach hienTai = _head;
            while (hienTai != null)
            {
                KhoangCach kc = hienTai.Data;
                if ((kc.MaTpDi == maDau && kc.MaTpDen == maCuoi) ||
                    (kc.MaTpDi == maCuoi && kc.MaTpDen == maDau))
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