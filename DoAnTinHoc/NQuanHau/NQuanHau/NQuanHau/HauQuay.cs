using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NQuanHau
{
    internal class HauQuay
    {
        public const int NNhoNhat = 1;
        public const int NLonNhat = 12;
        private int _n;
        private int[] _cot;     
        private List<NghiemHau> _dsNghiem;
        private long _soLanQuayLui;

        public HauQuay()
        {
            _n = 0;
            _cot = new int[0];
            _dsNghiem = new List<NghiemHau>();
            _soLanQuayLui = 0;
        }

        public List<NghiemHau> DsNghiem
        {
            get { return _dsNghiem; }
        }

        public long SoLanQuayLui
        {
            get { return _soLanQuayLui; }
        }
        public static int[] TaoBanCoTrong(int n)
        {
            int[] banCo = new int[n];

            for (int i = 0; i < n; i++)
                banCo[i] = -1;

            return banCo;
        }
        private bool KiemTraAnToan(int hang, int cot)
        {
            for (int i = 0; i < hang; i++)
            {
                if (_cot[i] == cot)
                    return false;
                if (Math.Abs(_cot[i] - cot) == hang - i)
                    return false;
            }
            return true;
        }

        private void DatHau(int hang)
        {
            if (hang == _n)
            {
                _dsNghiem.Add(new NghiemHau(_cot));
                return;
            }

            for (int cot = 0; cot < _n; cot++)
            {
                if (KiemTraAnToan(hang, cot))
                {
                    _cot[hang] = cot;
                    DatHau(hang + 1);     
                    _cot[hang] = -1;
                    _soLanQuayLui++;
                }
            }
        }
        public List<NghiemHau> Giai(int n)
        {
            if (n < NNhoNhat || n > NLonNhat)
                throw new ArgumentException(
                    "N phải nằm trong khoảng " + NNhoNhat + " đến " + NLonNhat + ".");

            _n = n;
            _cot = TaoBanCoTrong(n);
            _dsNghiem = new List<NghiemHau>();
            _soLanQuayLui = 0;
            DatHau(0);
            return _dsNghiem;
        }
        public List<BuocGiai> TimNghiemDauTienTungBuoc(int n)
        {
            if (n < NNhoNhat || n > NLonNhat)
                throw new ArgumentException(
                    "N phải nằm trong khoảng " + NNhoNhat + " đến " + NLonNhat + ".");
            _n = n;
            _cot = TaoBanCoTrong(n);
            List<BuocGiai> dsBuoc = new List<BuocGiai>();
            DatHauTungBuoc(0, dsBuoc);
            return dsBuoc;
        }
        private bool DatHauTungBuoc(int hang, List<BuocGiai> dsBuoc)
        {
            if (hang == _n)
            {
                dsBuoc.Add(new BuocGiai(-1, -1, LoaiBuoc.XongNghiem, true, _cot));
                return true;
            }
            for (int cot = 0; cot < _n; cot++)
            {
                bool anToan = KiemTraAnToan(hang, cot);
                dsBuoc.Add(new BuocGiai(hang, cot, LoaiBuoc.Thu, anToan, _cot));

                if (!anToan)
                    continue;
                _cot[hang] = cot;
                dsBuoc.Add(new BuocGiai(hang, cot, LoaiBuoc.Dat, true, _cot));
                if (DatHauTungBuoc(hang + 1, dsBuoc))
                    return true;
                _cot[hang] = -1;
                dsBuoc.Add(new BuocGiai(hang, cot, LoaiBuoc.GoBo, true, _cot));
            }
            return false;
        }
        public int DocN(string duongDan)
        {
            foreach (string dong in File.ReadAllLines(duongDan, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(dong)) continue;

                int n;
                if (!int.TryParse(dong.Trim(), out n) ||
                    n < NNhoNhat || n > NLonNhat)
                {
                    throw new FormatException(
                        "Giá trị N không hợp lệ: " + dong +
                        "\nN phải là số nguyên từ " + NNhoNhat + " đến " + NLonNhat + ".");
                }
                return n;
            }
            throw new FormatException("File không có giá trị N.");
        }
        public void GhiKetQua(string duongDan)
        {
            List<string> cacDong = new List<string>();

            cacDong.Add("N = " + _n);
            cacDong.Add("Số nghiệm: " + _dsNghiem.Count);
            cacDong.Add("Số lần quay lui: " + _soLanQuayLui);
            cacDong.Add("Mỗi nghiệm ghi cột đặt hậu ở hàng 1, 2, ..., N");

            for (int i = 0; i < _dsNghiem.Count; i++)
            {
                cacDong.Add("Nghiệm " + (i + 1) + ": " + _dsNghiem[i].ChuoiViTri());
            }

            File.WriteAllLines(duongDan, cacDong, Encoding.UTF8);
        }
    }
}
