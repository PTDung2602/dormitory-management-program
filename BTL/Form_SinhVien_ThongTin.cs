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
    public partial class Form_SinhVien_ThongTin : Form
    {
        public Form_SinhVien_ThongTin()
        {
            InitializeComponent();
        }
        static string maphong;
        private void msv_TextChanged(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dataGridView1_Click(object sender, EventArgs e)
        {

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int hang = e.RowIndex;
            msv.Text = dataGridView1.Rows[hang].Cells[0].Value.ToString();
            tensv.Text = dataGridView1[2, hang].Value.ToString();
            cccd.Text = dataGridView1[3, hang].Value.ToString();
            mp.Text = dataGridView1[1, hang].Value.ToString();
            ns.Text = dataGridView1[4, hang].Value.ToString();
            sdtsv.Text = dataGridView1[7, hang].Value.ToString();
            textBox1.Text = dataGridView1[8, hang].Value.ToString();
            gt.Text = dataGridView1[6, hang].Value.ToString();
            dc.Text = dataGridView1[5, hang].Value.ToString();
            tenph.Text = dataGridView1[9, hang].Value.ToString();
            sdtph.Text = dataGridView1[10, hang].Value.ToString();

            msv.Focus();
            msv.Enabled = false;
            mp.Enabled = false;
        }
        private void btnlammoi_Click(object sender, EventArgs e)
        {
            string masv = msv.Text;
            string ten = tensv.Text;
            string cc = cccd.Text;
            string maphong = mp.Text;
            string ngaysinh = ns.Text;
            string sdt = sdtsv.Text;
            string email = textBox1.Text;
            string gioitinh = gt.Text;
            string diachi = dc.Text;
            string ph = tenph.Text;
            string sdtp = sdtph.Text;

            string sql = $"update SinhVien set masv = N'" + masv + "', maphong = '" + maphong + "', tensv = N'" + ten + "',cccd = '" + cc + "', ngaysinh = '" + ngaysinh + "', diachi = N'" + diachi + "', gioitinh = N'" + gioitinh + "', sdtsv = N'" + sdt + "', email = '" + email + "', tenph = N'" + ph + "', sdtph = '" + sdtp + "' " +
                          "where masv = '" + masv + "' ";
            Code.thucthi(sql);
            Code.load_kn_ttp(dataGridView1, maphong);

            msv.Clear();
            tensv.Clear();
            cccd.Clear();
            mp.Clear();
            ns.Clear();
            sdtsv.Clear();
            gt.Text = "";
            textBox1.Clear();
            dc.Clear();
            tenph.Clear();
            sdtph.Clear();
            msv.Focus();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form_SinhVien gd = new Form_SinhVien();
            gd.ShowDialog();
        }
        private void TTP_Load(object sender, EventArgs e)
        {
            maphong = Form_DN.Maphong;
            Code.load_kn_ttp(dataGridView1, maphong);

        }

        private void tensv_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
