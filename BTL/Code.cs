using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL
{
    internal class Code
    {
        static SqlConnection conn;
        static string str = @"Data Source=PHAMTRUNGDUNG;Initial Catalog=winform;Integrated Security=True"; 

        static SqlCommand cmd; 
        static SqlDataReader reader;


        public static void ketnoi()
        {
            conn = new SqlConnection(str);
            if(conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
        }
        public static void ngatketnoi()
        {
            conn = new SqlConnection(str);
            if(conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        public static void load_kn_SV(DataGridView dtgv, string table_name) //Load_Connect_Ust
        {
            dtgv.Rows.Clear();
            ketnoi();
            cmd = new SqlCommand($"select maphong, masv, tensv, cccd, ngaysinh, diachi, gioitinh, sdtsv, email, tenph, sdtph " +
                                 $"from {table_name} " +
                                  "where maphong != '107'" +
                                  "order by maphong asc", conn);
            reader = cmd.ExecuteReader();
            while(reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8].ToString(), reader[9].ToString(), reader[10].ToString());
            }
            ngatketnoi();
        }
        public static void load_kn_P(DataGridView dtgv) //Load_Connect_Room
        {
            dtgv.Rows.Clear();
            ketnoi();

            string sql = "select p.maphong, p.trangthai, sv.tensv, sv.masv, sv.cccd, sv.gioitinh, sv.diachi \n" +
                         "from SinhVien sv inner join Phong p on sv.maphong = p.maphong";

            cmd = new SqlCommand(sql, conn);
            reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString());
            }
            ngatketnoi();
        }
        public static void load_kn_ttp(DataGridView dtgv, string mp)    //Load_Connect_Room_Information
        {
            dtgv.Rows.Clear();
            ketnoi();
            string sq = "select * from SinhVien " +                     
                        "where maphong = '"+ mp +"'";

            cmd = new SqlCommand(sq, conn);
            reader = cmd.ExecuteReader();
            while(reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8].ToString(), reader[9].ToString(), reader[10].ToString());
            }
            ngatketnoi();

        }
        public static void load_kn_Pt(DataGridView dtgv, string a)  //Load_Connect_Room_Ust
        {
            dtgv.Rows.Clear();
            ketnoi();

            string sql = "select p.maphong, p.trangthai, sv.tensv, sv.masv, sv.cccd, sv.gioitinh, sv.diachi \n" +
                         "from SinhVien sv inner join Phong p on sv.maphong = p.maphong \n" + 
                         "where p.maphong like '"+ a +"%'";

            cmd = new SqlCommand(sql, conn);
            reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString());
            }
            ngatketnoi();
        }        
        public static void load_kn_ct(DataGridView dtgv)    //Load_Connect_Spending
        {
            dtgv.Rows.Clear();  
            ketnoi();
            string sql = $"select maphong, (sd_now - sd_after), tiendien, (sn_now - sn_after), tiennuoc, (tiendien + tiennuoc), trangthaidn from Chitieu";
                          

            cmd = new SqlCommand(sql, conn);
            reader= cmd.ExecuteReader();
            while(reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString());
            }
            ngatketnoi();
        }
        public static int kiemtra(string a) //Check_Ust
        {
            ketnoi();
            int i;
            string sql = "select count(*) from SinhVien where masv = '" + a + "'";
            cmd = new SqlCommand(sql, conn);
            i = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return i;
        }
        public static void thucthi(string sql)
        {
            ketnoi();
            cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
            ngatketnoi();
        }
        public static void Search_SV(DataGridView dtgv, string a)   //Search_Ust_code
        {
            ketnoi();
            dtgv.Rows.Clear();
            
            cmd = new SqlCommand("select * from SinhVien where masv like '%"+ a +"%' ", conn);        

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8].ToString(), reader[9].ToString(), reader[10].ToString());
            }          
            ngatketnoi();
        }
        public static void Search_SV2(DataGridView dtgv, string a)  //Search_Ust_ID
        {
            ketnoi();
            dtgv.Rows.Clear();

            cmd = new SqlCommand("select * from SinhVien where cccd like '%" + a + "%' ", conn);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8].ToString(), reader[9].ToString(), reader[10].ToString());
            }
            ngatketnoi();
        }
        public static void Search_P(DataGridView dtgv, string a)    //Search_Room
        {
            ketnoi();
            dtgv.Rows.Clear();

            cmd = new SqlCommand("select * from Phong where maphong like '%" + a + "%' ", conn);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString());
            }
            ngatketnoi();
        }
        public static void Search_TT(DataGridView dtgv, string a)   //Search_Pay
        {
            ketnoi();
            dtgv.Rows.Clear();

            string sql = "select sv.masv, sv.tensv, sv.cccd, p.maphong, ct.thang, ct.tiencannop, ct.tiennop \n" +
                         "from SinhVien sv inner join Phong p on sv.maphong = p.maphong inner join Chitieu ct on ct.masv = sv.masv \n" +                          
                         "where sv.masv = '" + a + "'";

            cmd = new SqlCommand(sql, conn);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dtgv.Rows.Add(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString());
            }
            ngatketnoi();
        }
        public static void Chitieu(DataGridView dtgv, string a)     //Spending
        {
            dtgv.Rows.Clear();  
            ketnoi();

            string sql = $"select maphong, (sd_now - sd_after), tiendien, (sn_now - sn_after), tiennuoc, (tiendien + tiennuoc), trangthaidn " +
                          "from Chitieu " +
                         $"where trangthaidn = N'{a}' and maphong != '107'" +
                          "order by maphong asc";
            cmd = new SqlCommand(sql, conn);

            SqlDataReader r = cmd.ExecuteReader();
            while(r.Read())
            {
                dtgv.Rows.Add(r[0].ToString(), r[1].ToString(), r[2].ToString(), r[3].ToString(), r[4].ToString(), r[5].ToString(), r[6].ToString());
            }
            ngatketnoi();
        }
        public static int Dn1(string tk, string mk)     //Login
        {
            int code = 0; 
            ketnoi();
            cmd = new SqlCommand(); 
            cmd.CommandText = "SP_DangNhap";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@tk" ,tk);
            cmd.Parameters.AddWithValue("@mk", mk);
            code = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return code;
        }              
        public static int Kiemtramaphong(string a)      //Check_Room_code
        {
            int kt = 0;
            ketnoi();
            cmd = new SqlCommand();
            cmd.CommandText = "Kt_Maphong";
            cmd.CommandType= CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kt = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kt;
        }
        public static int Ktslsv(string a)  //Check_the_number_of_Ust
        {
            ketnoi();
            int kt;
            cmd = new SqlCommand();
            cmd.CommandText = "Kt_SoluongSV";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kt = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kt;
        }
       /* public static int kiemtrachitieu(string a)
        {
            ketnoi();
            int kt;
            cmd = new SqlCommand();
            cmd.CommandText = "kt_ct";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kt = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return (kt);
        }*/
        public static int Tinhtiendien(string a, int sd)    //Calculate_electricity_bill
        {
            ketnoi();
            int tiendien;
            cmd = new SqlCommand();
            cmd.CommandText = "Tiendien";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            cmd.Parameters.AddWithValue("@sd", sd);
            tiendien = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return (tiendien);
        }
        public static int Tinhtiennuoc(string a, int sn)    //Calculate_Water_bill
        {
            ketnoi();
            int tiennuoc;
            cmd = new SqlCommand();
            cmd.CommandText = "Tiennuoc";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            cmd.Parameters.AddWithValue("@sn", sn);
            tiennuoc = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return tiennuoc;
        }
        public static int Tinhtienphong(string a)   //Calculate_the_Room_fee
        {
            ketnoi();
            int tienphong;
            cmd = new SqlCommand();
            cmd.CommandText = "Tienphong";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            tienphong = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return tienphong;
        }
        public static int Kiemtrathanhtoan(string a)    //Check_bill
        {
            ketnoi();
            int kt = 0;
            cmd = new SqlCommand();
            cmd.CommandText = "kttt";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kt = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kt;
        }
        public static int Kiemtrasodienhople(string a)  ///Check_valid_Electricity
        {
            ketnoi();
            int kq = 0;
            cmd = new SqlCommand();
            cmd.CommandText = "Sodientruoc";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kq = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kq;
        }
        public static int Kiemtrasonuochople(string a)     //Check_valid_Water
        {
            ketnoi();
            int kq = 0;
            cmd = new SqlCommand();
            cmd.CommandText = "Sonuoctruoc";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kq = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kq;
        }
        public static int Laysodiencu(string a) //Retrieve_old_electricity_consumption_data
        {
            ketnoi();
            int kq = 0;
            cmd = new SqlCommand();
            cmd.CommandText = "sodiencu";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kq = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kq;
        }
        public static int Laysonuoccu(string a) //Retrieve_old_water_consumption_data
        {
            ketnoi();
            int kq = 0;
            cmd = new SqlCommand();
            cmd.CommandText = "sonuoccu";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kq = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kq;
        }
        public static int Laytiendien(string a)
        {
            ketnoi();
            int kq = 0;
            cmd = new SqlCommand();
            cmd.CommandText = "Thanhtiendien";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kq = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kq;
        }
        public static int Laytiennuoc(string a)
        {
            ketnoi();
            int kq = 0;
            cmd = new SqlCommand();
            cmd.CommandText = "Thanhtiennuoc";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = conn;
            cmd.Parameters.AddWithValue("@mp", a);
            kq = (int)cmd.ExecuteScalar();
            ngatketnoi();
            return kq;
        }
    }
}
