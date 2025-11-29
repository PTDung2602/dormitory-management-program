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
    public partial class Form_GiaoVien_SinhVien : Form
    {
        public Form_GiaoVien_SinhVien()
        {
            InitializeComponent();
            msv.Focus();
        }
        private void QLSV_Load(object sender, EventArgs e)
        {
            Code.load_kn_SV(dataGridView1, "SinhVien");
        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtmasv_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnlammoi_Click(object sender, EventArgs e)
        {
            msv.Enabled = true;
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
            tk1.Clear();
            tk2.Clear();
            Code.load_kn_SV(dataGridView1, "SinhVien");
        }
        private void btnthoat_Click(object sender, EventArgs e)
        {
            Form_GiaoVien gv = new Form_GiaoVien();
            this.Hide();
            gv.ShowDialog();
        }
        private void tnthem_Click(object sender, EventArgs e)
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

            

            if(Code.Kiemtramaphong(maphong) == 1 && Code.kiemtra(masv) == 0)
            {
                string sql = "insert into SinhVien " +
                             "values ('" + masv + "', '" + maphong + "', N'" + ten + "','" + cc + "', '" + ngaysinh + "', N'" + diachi + "', N'" + gioitinh + "', N'" + sdt + "', N'" + email + "', N'" + ph + "', '" + sdtp + "') " +
                             "insert into Dangnhap " +
                             "values ('" + masv + "', '" + maphong + "', '0')";                             
                Code.thucthi(sql);
                if (Code.Ktslsv(maphong) == 1 || Code.Ktslsv(maphong) == 3)
                {

                    string sql2 = "update Phong " +
                                  "set soluong += 1 " +
                                  "where maphong = '" + maphong + "'";
                    Code.thucthi(sql2);
                    MessageBox.Show("Thêm sinh viên thành công");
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
                    Code.load_kn_SV(dataGridView1, "SinhVien");
                    if (Code.Ktslsv(maphong) == 0 || Code.Ktslsv(maphong) == 2)
                    {
                        string sql1 = "update Phong " +
                                      "set trangthai = N'Đủ' " +
                                      "where soluong = loaiphong";
                        Code.thucthi(sql1);
                    }
                }
                else
                {
                    MessageBox.Show("Phòng đã đầy");
                    mp.Clear();
                    mp.Focus();
                }
            }
        }
        private void btnxoa_Click(object sender, EventArgs e)
        {
            if(msv.Text != "" && tensv.Text != "" && mp.Text != "")
            {
                string sql = "delete from SinhVien where masv = '" + msv.Text + "' " +
                         "delete from Dangnhap where Taikhoan = '" + msv.Text + "' ";
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa Sinh Viên ?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Code.thucthi(sql);

                    string sql1 = "update Phong " +
                                  "set soluong -= 1 " +
                                  "where maphong = '" + mp.Text + "' ";
                    Code.thucthi(sql1);
                    Code.load_kn_SV(dataGridView1, "SinhVien");
                    MessageBox.Show("Xoá thành công");
                    if (Code.Ktslsv(mp.Text) == 0 || Code.Ktslsv(mp.Text) == 2)
                    {
                        string sql2 = "update Phong " +
                                      "set trangthai = N'Chưa đủ' " +
                                      "where maphong = '" + mp.Text + "'";
                    }
                    msv.Clear();
                    tensv.Clear();
                    cccd.Clear();
                    mp.Clear();
                    ns.Clear();
                    sdtsv.Clear();
                    gt.Items.Clear();
                    dc.Clear();
                    tenph.Clear();
                    sdtph.Clear();
                    msv.Focus();
                }

            }
            else if (msv.Text == "" && tensv.Text == "" && mp.Text == "")
            {
                MessageBox.Show("Chưa có sinh viên được chọn");
            }
        }
        private void btnsua_Click(object sender, EventArgs e)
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

            if (Code.Ktslsv(maphong) == 1 || Code.Ktslsv(maphong) == 3)
            {
                string sql = $"update SinhVien " +
                             $"set masv = N'" + masv + "', maphong = '" + maphong + "', tensv = N'" + ten + "',cccd = '" + cc + "', ngaysinh = '" + ngaysinh + "', diachi = N'" + diachi + "', gioitinh = N'" + gioitinh + "', sdtsv = N'" + sdt + "', email = '" + email + "', tenph = N'" + ph + "', sdtph = '" + sdtp + "' " +
                             "where masv = '" + masv + "' ";

                Code.thucthi(sql);
                Code.load_kn_SV(dataGridView1, "SinhVien");

                msv.Clear();
                tensv.Clear();
                cccd.Clear();
                mp.Clear();
                ns.Clear();
                sdtsv.Clear();
                gt.Items.Clear();
                textBox1.Clear();
                dc.Clear();
                tenph.Clear();
                sdtph.Clear();
                msv.Focus();
            }
            else
            {
                MessageBox.Show("Phòng đã đầy");
                mp.Clear();
                mp.Focus();
            }           
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int hang = e.RowIndex;
            msv.Text = dataGridView1.Rows[hang].Cells[1].Value.ToString();
            mp.Text = dataGridView1[0, hang].Value.ToString();
            tensv.Text = dataGridView1[2, hang].Value.ToString();
            cccd.Text = dataGridView1[3, hang].Value.ToString();
            ns.Text = dataGridView1[4, hang].Value.ToString();
            sdtsv.Text = dataGridView1[7, hang].Value.ToString();
            textBox1.Text = dataGridView1[8, hang].Value.ToString();
            gt.Text = dataGridView1[6, hang].Value.ToString();
            dc.Text = dataGridView1[5, hang].Value.ToString();
            tenph.Text = dataGridView1[9, hang].Value.ToString();
            sdtph.Text = dataGridView1[10, hang].Value.ToString();

            msv.Focus();
            msv.Enabled = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {         
            if(tk1.Text != "" && tk2.Text == "")
            {
                Code.Search_SV(dataGridView1, tk1.Text);
            }
            else if(tk1.Text == "" && tk2.Text != "")
            {
                Code.Search_SV2(dataGridView1, tk2.Text);
            }
            else if(tk1.Text == "" && tk2.Text == "")
            {
                Code.load_kn_SV(dataGridView1, "SinhVien");
            }
            else
            {
                Code.Search_SV(dataGridView1, tk1.Text);
            }
        }
        private void mp_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
