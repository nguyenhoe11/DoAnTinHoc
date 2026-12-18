using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NQuanHau
{
    internal class NghiemHau
    {
        private int[] _viTri;

        public NghiemHau()
        {
            this._viTri = new int[0];
        }

        public NghiemHau(int[] viTri)
        {
            this._viTri = new int[viTri.Length];
            Array.Copy(viTri, this._viTri, viTri.Length);
        }

        public int[] ViTri
        {
            get { return this._viTri; }
            set { this._viTri = value; }
        }

        public int SoHau
        {
            get { return this._viTri.Length; }
        }

        public string ChuoiViTri()
        {
            List<string> ketQua = new List<string>();

            foreach (int cot in this._viTri)
                ketQua.Add((cot + 1).ToString());

            return string.Join(" ", ketQua);
        }
    }
}
