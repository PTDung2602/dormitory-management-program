using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL
{
    public partial class Form_DN : Form
    {
        public Form_DN()
        {
            InitializeComponent();
        }
        public static string IDSinhVien ;
        public static string Maphong;
        public static string IDGiaoVien;
        private void button1_Click(object sender, EventArgs e)
        {
            string tk = textBox1.Text;
            string mk = textBox2.Text;
            if (Code.Dn1(tk, mk) == 0)
            {
                IDSinhVien = tk;
                Maphong = mk;
                Form_SinhVien gDSV = new Form_SinhVien();
                this.Hide();
                gDSV.ShowDialog();
            }
            else if (Code.Dn1(tk, mk) == 1)
            {
                Form_GiaoVien gDGV = new Form_GiaoVien();
                IDGiaoVien = tk;
                this.Hide();
                gDGV.ShowDialog();
            }
            else if (Code.Dn1(tk, mk) == 2)
            {
                MessageBox.Show("Sai tài khoản");
                textBox1.Clear();
                textBox1.Focus();
            }
            else if (Code.Dn1(tk, mk) == 2)
            {
                MessageBox.Show("Sai mật khẩu");
                textBox2.Clear();
                textBox2.Focus();
            }
            else
            {
                MessageBox.Show("Tài khoản không tồn tại");
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {            
           
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form_DN_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked == true)
            {
                textBox2.UseSystemPasswordChar = true;
            }
            else
            {
                textBox2.UseSystemPasswordChar = false;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
