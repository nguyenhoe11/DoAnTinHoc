using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiaoHangTrongCacThanhPho
{
    internal class NodeThanhPho
    {
        private ThanhPho _data;
        private NodeThanhPho _prev;
        private NodeThanhPho _next;

        public ThanhPho Data
        {
            get { return _data; }
            set { this._data = value; }
        }

        public NodeThanhPho Prev
        {
            get { return _prev; }
            set { this._prev = value; }
        }
        public NodeThanhPho Next
        {
            get { return _next; }
            set {  this._next = value; }
        }

        public NodeThanhPho(ThanhPho thanhpho)
        {
            Data = thanhpho;
            Prev = null;
            Next = null;
        }
    }
}
