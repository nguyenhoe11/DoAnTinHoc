using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiaoHangTrongCacThanhPho
{
    internal class NodeKhoangCach
    {
        private KhoangCach _data;
        private NodeKhoangCach _prev;
        private NodeKhoangCach _next;

        public KhoangCach Data 
        {  
            get { return this._data; }
            set { this._data = value; }
        }

        public NodeKhoangCach Prev
        {
            get { return this._prev; }
            set { this._prev = value; }
        }
        public NodeKhoangCach Next
        {
            get { return this._next; }
            set { this._next = value; }
        }

        public NodeKhoangCach(KhoangCach khoangCach)
        {
            Data = khoangCach;
            Prev = null;
            Next = null;
        }
    }
}
