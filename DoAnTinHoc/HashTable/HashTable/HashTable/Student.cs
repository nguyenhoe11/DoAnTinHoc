using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashTable
{
    internal class Student
    {
        private string _mssv;
        private string _hoten;
        private float _diem;

        public Student()
        {
            this._mssv = null;
            this._hoten = null;
            this._diem = 0;
        }

        public Student(string mssv, string hoten, float diem)
        {
            this._mssv = mssv;
            this._hoten = hoten;
            this._diem = diem;
        }

        public string MSSV
        {
            get {  return this._mssv; }
            set { this._mssv = value; }
        }

        public string Hoten
        {
            get { return this._hoten; }
            set { this._hoten = value; }
        }
        public float Diem
        {
            get{ return this._diem; }
            set{ this._diem = value; }
        }
    }
}
