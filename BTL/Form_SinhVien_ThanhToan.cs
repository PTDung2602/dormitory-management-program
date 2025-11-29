using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL
{
    public partial class Form_SinhVien_ThanhToan : Form
    {
        public static string mp = Form_DN.Maphong;
        public static int tongtien = 0;
        public static int sodien = 0;
        public static int sonuoc = 0;
        public static int tiendien = 0;
        public static int tiennuoc = 0;
        public static int tienphong = 0;
        static string sql_dn, sql_p;
        public Form_SinhVien_ThanhToan()
        {
            InitializeComponent();
        }      
        private void Thanh_toán_Load(object sender, EventArgs e)
        {
            label2.Text = mp;
            label5.Visible = false;
            if (Code.Kiemtrathanhtoan(mp) == 1)
            {
                textBox1.Enabled = false;
                textBox2.Enabled = false;
                label4.Visible = false;
                label7.Visible = true;
                tongtien = 0;
                tienphong = Code.Tinhtienphong(mp);
                label7.Text = Code.Tinhtienphong(mp).ToString();
            }
            else if(Code.Kiemtrathanhtoan(mp) == 2)
            {
                textBox1.Focus();
                tienphong = 0;
                label7.Visible = false;
            }
            else if(Code.Kiemtrathanhtoan(mp) == 4)
            {
                textBox1.Focus();
                label7.Visible = true;
                tienphong = Code.Tinhtienphong(mp);
                label7.Text = Code.Tinhtienphong(mp).ToString();
            }
            
        }   
        private void groupBox1_Enter(object sender, EventArgs e)
        {
            textBox2.Enabled = false;
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                tongtien += (tiendien + tiennuoc);
            }
            else
            {
                tongtien -= (tiendien + tiennuoc);
            }
            label5.Visible = true;
            label5.Text = tongtien.ToString();
        }     
        private void button1_Click(object sender, EventArgs e)
        {
            sql_dn = "update Chitieu " +
                    $"set sd_after = sd_now, sd_now = {sodien}, sn_after = sn_now, sn_now = {sonuoc}, tiendien = {tiendien}, tiennuoc = {tiennuoc}, trangthaidn = N'Đã nộp' " +
                    $"where maphong = {mp}";

            sql_p = "update Chitieu " +
                    $"set trangthai = N'Đã nộp' " +
                    $"where maphong = '{mp}' ";

            if(checkBox1.Checked == true)
            {
                Code.thucthi(sql_dn);
                MessageBox.Show("Thanh toán hoàn tất", "Thông báo");
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Enabled = false;
                textBox2.Enabled = false;
                tiendien = 0;
                tiennuoc = 0;
                tongtien = 0;
            }
            else if(checkBox3.Checked == true)
            {
                Code.thucthi(sql_p);
                MessageBox.Show("Thanh toán hoàn tất", "Thông báo");                
                label7.Visible = false;
                tienphong = 0;
                tongtien = 0;
                tiendien = 0;
                tiennuoc = 0;
            }
            else
            {
                Code.thucthi(sql_dn);
                Code.thucthi(sql_p);
            }          
            
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form_SinhVien sv = new Form_SinhVien();
            this.Hide();
            sv.ShowDialog();
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void label4_Click(object sender, EventArgs e)
        {
            
        }
        private void label5_Click(object sender, EventArgs e)
        {
            
        }
        private void label7_Click(object sender, EventArgs e)
        {
           
        }
        private void checkBox1_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if(textBox1.Text != "")
            {
                sodien = int.Parse(textBox1.Text);
                tiendien = Code.Tinhtiendien(mp, sodien);
            }
            else
            {
                sodien = 0;
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if(textBox2.Text != "")
            {
                textBox1.Enabled = false;
                sonuoc = int.Parse(textBox2.Text);
                tiennuoc = Code.Tinhtiennuoc(mp, sonuoc);
                label4.Visible = true;
                label4.Text = (tiendien + tiennuoc).ToString();
            }
            else
            {
                sonuoc = 0;
                label4.Visible = false;
                tongtien = 0;
                label5.Text = tongtien.ToString();
            }
        }
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox3.Checked == true)
            {
                tongtien += tienphong;
            }
            else
            {
                tongtien -= tienphong;
            }
            label5.Visible = true;
            label5.Text = tongtien.ToString();
        }
    }
}
