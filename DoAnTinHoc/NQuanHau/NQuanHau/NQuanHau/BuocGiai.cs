using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NQuanHau
{
    internal enum LoaiBuoc
    {
        Thu, Dat, GoBo, XongNghiem
    }

    internal class BuocGiai
    {
        private int _hang;
        private int _cot;
        private LoaiBuoc _loai;
        private bool _anToan;
        private int[] _banCo;

        public BuocGiai(int hang, int cot, LoaiBuoc loai, bool anToan, int[] banCo)
        {
            this._hang = hang;
            this._cot = cot;
            this._loai = loai;
            this._anToan = anToan;
            this._banCo = new int[banCo.Length];
            Array.Copy(banCo, this._banCo, banCo.Length);
        }
        public int Hang
        {
            get { return this._hang; }
        }
        public int Cot
        {
            get { return this._cot; }
        }
        public LoaiBuoc Loai
        {
            get { return this._loai; }
        }
        public bool AnToan
        {
            get { return this._anToan; }
        }
        public int[] BanCo
        {
            get { return this._banCo; }
        }
    }
}
