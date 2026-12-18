using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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
            try
            {
                string thuMuc = TimThuMucDuLieu("student.txt");
                bangBam.DocFile(Path.Combine(thuMuc, "student.txt"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được file student.txt:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string TimThuMucDuLieu(string tenFile)
        {
            DirectoryInfo thuMuc = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (thuMuc != null)
            {
                if (File.Exists(Path.Combine(thuMuc.FullName, tenFile)))
                    return thuMuc.FullName;
                thuMuc = thuMuc.Parent;
            }
            return AppDomain.CurrentDomain.BaseDirectory;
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
