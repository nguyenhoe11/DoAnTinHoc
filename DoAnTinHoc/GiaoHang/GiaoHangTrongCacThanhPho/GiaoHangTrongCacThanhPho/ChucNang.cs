using System;
using System.Collections.Generic;

namespace GiaoHangTrongCacThanhPho
{
    internal class ChucNang
    {
        //public List<string> TimDuongNganNhat(DanhSachThanhPho ds, DanhSachKhoangCach dsKhoangCach, string maDau,string maCuoi, out long tongKm)
        //{
        //    if (ds.TimTheoMa(maDau) == null ||
        //        ds.TimTheoMa(maCuoi) == null)
        //    {
        //        throw new ArgumentException("Thành phố không tồn tại.");
        //    }

        //    Dictionary<string, long> khoangCach = new Dictionary<string, long>();
        //    Dictionary<string, string> truoc = new Dictionary<string, string>();
        //    HashSet<string> daXet = new HashSet<string>();
        //    foreach (ThanhPho tp in ds.LayDanhSach())
        //        khoangCach[tp.MaTp] = long.MaxValue;
        //    khoangCach[maDau] = 0;
        //    while (true)
        //    {
        //        string u = null;
        //        long nhoNhat = long.MaxValue;
        //        foreach (ThanhPho tp in ds.LayDanhSach())
        //        {
        //            if (!daXet.Contains(tp.MaTp) &&
        //                khoangCach[tp.MaTp] < nhoNhat)
        //            {
        //                u = tp.MaTp;
        //                nhoNhat = khoangCach[u];
        //            }
        //        }
        //        if (u == null || u == maCuoi)
        //            break;
        //        daXet.Add(u);
        //        foreach (KhoangCach kc in dsKhoangCach.LayDanhSach())
        //        {
        //            string v = null;
        //            if (kc.MaTpDi == u)
        //                v = kc.MaTpDen;
        //            else if (kc.MaTpDen == u)
        //                v = kc.MaTpDi;
        //            if (v == null || daXet.Contains(v))
        //                continue;
        //            long moi = khoangCach[u] + kc.KhoangCachTp;
        //            if (moi < khoangCach[v])
        //            {
        //                khoangCach[v] = moi;
        //                truoc[v] = u;
        //            }
        //        }
        //    }
        //    List<string> ketQua = new List<string>();
        //    tongKm = 0;
        //    if (khoangCach[maCuoi] == long.MaxValue)
        //        return ketQua;
        //    tongKm = khoangCach[maCuoi];
        //    string hienTai = maCuoi;
        //    while (true)
        //    {
        //        ketQua.Add(hienTai);

        //        if (hienTai == maDau)
        //            break;

        //        hienTai = truoc[hienTai];
        //    }
        //    ketQua.Reverse();
        //    return ketQua;
        //}


        public List<string> TimDuongDaiNhat(DanhSachThanhPho ds, DanhSachKhoangCach dsKhoangCach, string maDau, string maCuoi, out long tongKm)
        {
            if (ds.TimTheoMa(maDau) == null ||
                ds.TimTheoMa(maCuoi) == null)
            {
                throw new ArgumentException("Thành phố không tồn tại.");
            }

            HashSet<string> daXet = new HashSet<string>();
            List<string> duongHienTai = new List<string>();
            List<string> ketQua = new List<string>();
            long maxKm = -1;

            void Duyet(string u, long daDi)
            {
                daXet.Add(u);
                duongHienTai.Add(u);

                if (u == maCuoi)
                {
                    if (daDi > maxKm)
                    {
                        maxKm = daDi;
                        ketQua = new List<string>(duongHienTai);
                    }
                }
                else
                {
                    foreach (KhoangCach kc in dsKhoangCach.LayDanhSach())
                    {
                        string v = null;
                        if (kc.MaTpDi == u)
                            v = kc.MaTpDen;
                        else if (kc.MaTpDen == u)
                            v = kc.MaTpDi;
                        if (v == null || daXet.Contains(v))
                            continue;
                        Duyet(v, daDi + kc.KhoangCachTp);
                    }
                }
                daXet.Remove(u);
                duongHienTai.RemoveAt(duongHienTai.Count - 1);
            }
            Duyet(maDau, 0);
            tongKm = maxKm < 0 ? 0 : maxKm;
            return ketQua;
        }


    }
}