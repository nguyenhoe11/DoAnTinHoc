using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiaoHangTrongCacThanhPho
{
    internal class ThanhPho
    {
        private string _maTp;
        private string _tenTp;

        private float _x = 0.5f;
        private float _y = 0.5f;
        public ThanhPho(string maTp, string tenTp)
        {
            this._maTp = maTp;
            this._tenTp = tenTp;
        }

        public ThanhPho()
        {
            _maTp = null;
            _tenTp = null;
        }

        public float X
        {
            get { return _x; }
            set { _x = value; }
        }

        public float Y
        {
            get { return _y; }
            set { _y = value; }
        }


        public string MaTp
        {
            get { return this._maTp; }
            set { this._maTp = value; }
        }

        public string TenTp
        {
            get { return this._tenTp; }
            set { this._tenTp = value; }
        }
    }
}
