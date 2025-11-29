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
    public partial class Form_Suachua : Form
    {
        public static string Maphong;
        public Form_Suachua()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void A1_Load(object sender, EventArgs e)
        {
            Maphong = Form_DN.Maphong;
            label3.Text = Maphong;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FileStream ghichu = new FileStream(@"ghichu.txt", FileMode.Append, FileAccess.Write);
            StreamWriter write = new StreamWriter(ghichu);
            foreach (Control c in groupBox1.Controls)
            {
                if (c is ComboBox)
                {
                    ComboBox cb = (ComboBox)c;
                    if(cb.Text == "" && textBox1.Text == "" && textBox2.Text == "")
                    {
                        MessageBox.Show("Nhập thiết bị cần sửa");
                    }
                    else
                    {
                        write.WriteLine($"{Maphong}|{comboBox1.Text}|{comboBox2.Text}|{comboBox3.Text}|{comboBox4.Text}|{comboBox5.Text}|{comboBox6.Text}|{textBox1.Text}|{textBox2.Text}");
                        write.Flush();
                        write.Close();
                        MessageBox.Show("Đã gửi thông báo cho ban quản lý");
                        Form_SinhVien sv = new Form_SinhVien();
                        this.Hide();
                        sv.ShowDialog();
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form_SinhVien sv = new Form_SinhVien();
            this.Hide();
            sv.ShowDialog();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
