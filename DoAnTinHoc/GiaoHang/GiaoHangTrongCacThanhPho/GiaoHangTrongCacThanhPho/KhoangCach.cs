using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiaoHangTrongCacThanhPho
{
    internal class KhoangCach
    {
        private string _maTpDi;
        private string _maTpDen;
        private int _khoangCach;
        public KhoangCach(string maTpDi, string maTpDen, int khoangCach)
        {
            this._maTpDi = maTpDi;
            this._maTpDen = maTpDen;
            this._khoangCach = khoangCach;
        }
        public KhoangCach() 
        {
            _maTpDi = null;
            _maTpDen = null;
            _khoangCach = 0;
        }

        public int KhoangCachTp
        {
            get { return this._khoangCach; }
            set {  this._khoangCach = value;}
        }
        public string MaTpDi
        {
            get { return this._maTpDi;}
            set { this._maTpDi = value;}
        }
        public string MaTpDen
        {
            get { return this._maTpDen;}
            set { this._maTpDen = value;}
        }
    }
}
