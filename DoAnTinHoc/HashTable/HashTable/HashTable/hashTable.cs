using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HashTable
{
    internal class hashTable
    {
        private void Chen(Student sv)
        {
            int viTri = HashFunction(sv.MSSV);
            for (int i = 0; i < table.Length; i++)
            {
                int index = (viTri + i) % table.Length;
                if (table[index] == null)
                {
                    table[index] = sv;
                    return;
                }
            }
            throw new InvalidOperationException("Bảng băm đã đầy!");
        }

        public void DocFile(string duongDan)
        {
            string[] cacDong = File.ReadAllLines(duongDan, Encoding.UTF8);
            foreach (string dong in cacDong)
            {
                if (string.IsNullOrWhiteSpace(dong)) continue;

                string[] parts = dong.Split(',');

                Student sv = new Student(
                    parts[0].Trim(),
                    parts[1].Trim(),
                    float.Parse(parts[2].Trim())
                    ); 
                Chen(sv);
            }

        }

        private Student[] table;
        public hashTable()
        {
            table = new Student[20];
        }

        private int HashFunction(string mssv)
        {
            int ma = int.Parse(mssv);
            return ma % table.Length;
        }

        public Student TimKiem(string mssv)
        {
            int viTri = HashFunction(mssv);

            for (int i = 0; i < table.Length; i++)
            {
                int index = (viTri + i) % table.Length;

                if (table[index] == null) return null;
                if (table[index].MSSV == mssv) return table[index];
            }
            return null;
        }

    }
}