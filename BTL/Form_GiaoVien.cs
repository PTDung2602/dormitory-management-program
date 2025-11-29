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
    public partial class Form_GiaoVien : Form
    {
        public Form_GiaoVien()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form_GiaoVien_Phong p = new Form_GiaoVien_Phong();
            this.Hide();
            p.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form_GiaoVien_SinhVien sv = new Form_GiaoVien_SinhVien();
            this.Hide();
            sv.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form_GiaoVien_ChiTieu ct = new Form_GiaoVien_ChiTieu();
            this.Hide();
            ct.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form_DN dn = new Form_DN();
            this.Hide();
            dn.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form_GiaoVien_SuaChua sc = new Form_GiaoVien_SuaChua();
            this.Hide();
            sc.ShowDialog();
        }
    }
}
