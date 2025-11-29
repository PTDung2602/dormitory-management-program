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
    public partial class Form_GiaoVien_Phong : Form
    {
        string[] MaPhong = { "101", "102", "103", "104", "105", "106", "107", "108", "109", "110", "111", "112", "113", "114", "115", "116", "117", "201", "202", "203", "204", "205", "206", "207", "208", "209", "210", "211", "212", "213", "214", "215", "216", "217", "301", "302", "303", "304", "305", "306", "307", "308", "309", "310", "311", "312", "313", "314", "315", "316", "317", "401", "402", "403", "404", "405", "406", "407", "408", "409", "410", "411", "412", "413", "414", "415", "416", "417", "501", "502", "503", "504", "505", "506", "507", "508", "509", "510", "511", "512", "513", "514", "515", "516", "517" };
                
        public Form_GiaoVien_Phong()
        {
            InitializeComponent();
        } 
        private void QLP_Load(object sender, EventArgs e)
        {
            Code.load_kn_P(dataGridView1);
        }   

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            string s;
            if (comboBox1.Text == "1")
            {
                //Code.load_kn_Pt(dataGridView1, "1");
                for (int i = 0; i < MaPhong.Length; i++)
                {
                    if (MaPhong[i][0] == '1')
                    {
                        s = MaPhong[i][0].ToString();
                        Code.load_kn_Pt(dataGridView1, s);
                        
                    }
                }
            }
            else if (comboBox1.Text == "2")
            {
               // Code.load_kn_Pt(dataGridView1, "2");
                for (int i = 0; i < MaPhong.Length; i++)
                {
                    if (MaPhong[i][0] == '2')
                    {
                        s = MaPhong[i][0].ToString();
                        Code.load_kn_Pt(dataGridView1, s);
                    
                    }
                }
            }
            else if (comboBox1.Text == "3")
            {
              //  Code.load_kn_Pt(dataGridView1, "3");
                for (int i = 0; i < MaPhong.Length; i++)
                {
                    if (MaPhong[i][0] == '3')
                    {
                        s = MaPhong[i][0].ToString();
                        Code.load_kn_Pt(dataGridView1, s);
                        
                    }
                }
            }
            else if (comboBox1.Text == "4")
            {
              //  Code.load_kn_Pt(dataGridView1, "4");
                for (int i = 0; i < MaPhong.Length; i++)
                {
                    if (MaPhong[i][0] == '4')
                    {
                        s = MaPhong[i][0].ToString();
                        Code.load_kn_Pt(dataGridView1, s);
                        
                    }
                }
            }
            else if (comboBox1.Text == "5")
            {
               // Code.load_kn_Pt(dataGridView1, "5");
                for (int i = 0; i < MaPhong.Length; i++)
                {
                    if (MaPhong[i][0] == '5')
                    {
                        s = MaPhong[i][0].ToString();
                        Code.load_kn_Pt(dataGridView1, s);
                       
                    }
                }
            }
            else if(comboBox1.Text == "Tất cả")
            {
               
                Code.load_kn_P(dataGridView1);
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Code.Search_P(dataGridView1, "textBox1");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát không? ", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form_GiaoVien gv = new Form_GiaoVien();
                this.Hide();
                gv.ShowDialog();

            }
        }
    }
}
