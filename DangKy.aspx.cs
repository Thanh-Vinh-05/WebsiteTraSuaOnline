using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebsiteTraSuaOnline
{
    public partial class DangKy : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            if (txtMatKhau.Text != txtXacNhanMatKhau.Text)
            {
                lblThongBao.Text = "❌ Mật khẩu xác nhận không khớp!";
                lblThongBao.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                // Kiểm tra xem Email đã tồn tại chưa
                string sqlCheck = "SELECT COUNT(*) FROM USERS WHERE Email = @Email";
                using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, ketNoi))
                {
                    cmdCheck.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    ketNoi.Open();
                    int count = (int)cmdCheck.ExecuteScalar();
                    if (count > 0)
                    {
                        lblThongBao.Text = "❌ Email này đã được đăng ký!";
                        lblThongBao.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                }

                // Nếu chưa có, tiến hành Insert (Lưu mật khẩu trực tiếp cho bản mẫu, thực tế nên mã hóa hash)
                string sqlInsert = @"INSERT INTO USERS (FullName, Email, Phone, PasswordHash, Role) 
                                     VALUES (@FullName, @Email, @Phone, @PasswordHash, 'Customer')";
                using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, ketNoi))
                {
                    cmdInsert.Parameters.AddWithValue("@FullName", txtHoTen.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Phone", txtSoDienThoai.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@PasswordHash", txtMatKhau.Text);

                    cmdInsert.ExecuteNonQuery();
                }
            }

            lblThongBao.Text = "✅ Đăng ký thành công! Hãy chuyển sang Đăng nhập.";
            lblThongBao.ForeColor = System.Drawing.Color.Green;
        }
    }
}