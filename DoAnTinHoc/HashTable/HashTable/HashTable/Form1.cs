using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HashTable
{
    public partial class Form1 : Form
    {
        hashTable bangBam = new hashTable();
        public Form1()
        {
            InitializeComponent();
            bangBam.DocFile(@"C:\New folder\Do_AN_TIN_Hoc\HashTable\HashTable\student.txt");
        }
        

       
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void bntTimKiem_Click(object sender, EventArgs e)
        {
            string mssv = txtTimKiem.Text.Trim();
            int ma;
            if (!int.TryParse(mssv, out ma) || ma < 0)
            {
                MessageBox.Show("MSSV không hợp lệ!"); return;
            }


            Student sv = bangBam.TimKiem(mssv);
            if (sv == null)
            {
                dgvHienThi.DataSource = null;
                MessageBox.Show("Không tìm thấy MSSV này.");
            }
            else
            {
                dgvHienThi.DataSource = new List<Student> { sv};
            }
        }
    }
}
