using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BTL
{
    public partial class Form_GiaoVien_SuaChua : Form
    {
        public Form_GiaoVien_SuaChua()
        {
            InitializeComponent();
        }
        class Dungcu
        {
            public string Maphong { get; set; }
            public string Giuong { get; set; }
            public string Quat { get; set; }
            public string Tu { get; set; }
            public string Den { get; set; }
            public string Dien { get; set; }
            public string Nuoc { get; set; }
            public string Khac { get; set; }
            public string Ghichu { get; set; }

        }
        static List<Dungcu> dc = new List<Dungcu>();
        static List<Dungcu> Docfile()
        {
            List<Dungcu> df = new List<Dungcu>();
            StreamReader doc = new StreamReader(@"ghichu.txt");
            string s;
            while((s = doc.ReadLine()) != null)
            {
                if(string.IsNullOrEmpty(s))
                {
                    continue;
                }
                string[] d = s.Split('|');
                Dungcu dc = new Dungcu();
                dc.Maphong = d[0];
                dc.Giuong = d[1];
                dc.Quat = d[2];
                dc.Tu = d[3];
                dc.Den = d[4];
                dc.Dien = d[5];
                dc.Nuoc = d[6];
                dc.Khac = d[7];
                dc.Ghichu = d[8];
                df.Add(dc);
            }
            doc.Close();
            return df;
        }

        private void Form_GiaoVien_SuaChua_Load(object sender, EventArgs e)
        {
            var DF = Docfile();
            foreach (var a in DF)
            {
                comboBox1.Items.Add(a.Maphong);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var DF = Docfile();
            foreach(var a in DF)
            {
                if(comboBox1.Text == a.Maphong)
                {
                    textBox2.Text = a.Giuong;
                    textBox3.Text = a.Quat;
                    textBox4.Text = a.Tu;
                    textBox5.Text = a.Den;
                    textBox6.Text = a.Dien;
                    textBox7.Text = a.Nuoc;
                    textBox1.Text = a.Khac;
                    textBox8.Text = a.Ghichu;
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form_GiaoVien gv = new Form_GiaoVien();
            this.Hide();
            gv.ShowDialog();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var DF = Docfile();
            StreamWriter sw = new StreamWriter(@"ghichu.txt");
            foreach (var a in DF)
            {
                if (comboBox1.Text == a.Maphong)
                {
                    continue;
                }
                sw.WriteLine($"{comboBox1.Text}|{textBox2.Text}|{textBox3.Text}|{textBox4.Text}|{textBox5.Text}|{textBox6.Text}|{textBox7.Text}|{textBox1.Text}|{textBox8.Text}");

            }
            sw.Close();
            MessageBox.Show("Đã sửa ");
            comboBox1.Text = " ";
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
        }
    }
}
