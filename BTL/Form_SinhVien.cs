using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL
{
    public partial class Form_SinhVien : Form
    {
        public Form_SinhVien()
        {
            InitializeComponent();
        }

        string IDSinhVien;
        string Maphong;
        private void button2_Click(object sender, EventArgs e)
        {
            if(Code.Kiemtrathanhtoan(Maphong) == 3)
            {
                MessageBox.Show("Không có khoản cần nộp", "Thông báo");
            }
            else
            {
                Form_SinhVien_ThanhToan tt = new Form_SinhVien_ThanhToan();
                this.Hide();
                tt.ShowDialog();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form_SinhVien_ThongTin p = new Form_SinhVien_ThongTin();
            this.Hide();
            p.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form_DN dn = new Form_DN();
            this.Hide();
            dn.ShowDialog();
        }

        private void GDSV_Load(object sender, EventArgs e)
        {
            IDSinhVien = Form_DN.IDSinhVien;
            Maphong = Form_DN.Maphong;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form_Suachua sc = new Form_Suachua();
            this.Hide();
            sc.ShowDialog();
        }
    }
}
