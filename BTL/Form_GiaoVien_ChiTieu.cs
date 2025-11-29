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

namespace BTL
{
    public partial class Form_GiaoVien_ChiTieu : Form
    {
        static string IDGiaoVien;
        public Form_GiaoVien_ChiTieu()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.Text == "Chưa nộp")
            {
                Code.Chitieu(dataGridView1, "Chưa nộp");
            }
            else if(comboBox1.Text == "Đã nộp")
            {
                Code.Chitieu(dataGridView1, "Đã nộp");
            }
            else
            {
                Code.load_kn_ct(dataGridView1);
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form_GiaoVien gd = new Form_GiaoVien();
            this.Hide();
            gd.ShowDialog();
        }

        private void QLCT_Load(object sender, EventArgs e)
        {
            IDGiaoVien = Form_DN.IDGiaoVien.ToString();
            Code.load_kn_ct(dataGridView1);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int hang = e.RowIndex;
            textBox6.Text = dataGridView1.Rows[hang].Cells[0].Value.ToString(); 
            textBox1.Text = dataGridView1[1, hang].Value.ToString();
            textBox2.Text = dataGridView1[2, hang].Value.ToString();
            textBox3.Text = dataGridView1[3, hang].Value.ToString();
            textBox4.Text = dataGridView1[4, hang].Value.ToString();
            textBox5.Text = dataGridView1[5, hang].Value.ToString();

            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(Code.Kiemtrathanhtoan(textBox6.Text) == 2 || Code.Kiemtrathanhtoan(textBox6.Text) == 4)
            {
                MessageBox.Show("Không thể in hóa đơn do phòng chưa nộp tiền");
            }
            else
            {
                FileStream hoadon = new FileStream(@"Hoadon_dien&nuoc.txt", FileMode.Append, FileAccess.Write);
                StreamWriter write = new StreamWriter(hoadon);
                write.WriteLine("BAN QUẢN LÝ KÝ TÚC XÁ CƠ SỞ 2");
                write.WriteLine("TRƯỜNG ĐẠI HỌC SƯ PHẠM KỸ THUẬT HƯNG YÊN");
                write.WriteLine("");
                write.WriteLine("                       HÓA ĐƠN TIỀN ĐIỆN NƯỚC ");
                write.WriteLine("");
                write.WriteLine($"Mã phòng: {textBox6.Text}");
                write.WriteLine("");
                write.WriteLine($"{"", -10}{"Chỉ số cũ",-15}{"Chỉ số mới",-15}{"Tiêu thụ",-15}{"Thành tiền",-15}");
                write.WriteLine($"{"Điện",-10}{Code.Laysodiencu(textBox6.Text), -15}{Code.Kiemtrasodienhople(textBox6.Text), -15}{Code.Kiemtrasodienhople(textBox6.Text) - Code.Laysodiencu(textBox6.Text), -15}{Code.Laytiendien(textBox6.Text), -15}");
                write.WriteLine($"{"Nước",-10}{Code.Laysonuoccu(textBox6.Text), -15}{Code.Kiemtrasonuochople(textBox6.Text), -15}{Code.Kiemtrasonuochople(textBox6.Text) - Code.Laysonuoccu(textBox6.Text), -15}{Code.Laytiennuoc(textBox6.Text), -15}");
                write.WriteLine($"{"", -25}{"Tổng tiền", -30}{Code.Laytiennuoc(textBox6.Text) + Code.Laytiendien(textBox6.Text), -13}");
                write.WriteLine("");
                write.WriteLine($"Tổng tiền thanh toán:   {Code.Laytiennuoc(textBox6.Text) + Code.Laytiendien(textBox6.Text)} VND");
                write.WriteLine($"Ngày lập đơn: {DateTime.Now}");
                write.WriteLine("");
                write.WriteLine("");
                write.WriteLine($"{"",-10}{"Người lập đơn",-25}{"",-20}{"Người nộp",-15}");
                write.WriteLine("");
                write.WriteLine($"{"", -15}{IDGiaoVien, -30}");
                write.WriteLine("");
                write.WriteLine("");
                write.WriteLine("--------------------------------------------------------------------------------------------");
                write.Flush();
                write.Close();
                MessageBox.Show("Đang chạy máy in");

            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
