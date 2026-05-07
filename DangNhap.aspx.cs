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
    public partial class DangNhap : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                string sql = "SELECT UserID, FullName, Role FROM USERS WHERE Email = @Email AND PasswordHash = @Password";
                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    lenh.Parameters.AddWithValue("@Password", txtMatKhau.Text);

                    ketNoi.Open();
                    using (SqlDataReader doc = lenh.ExecuteReader())
                    {
                        if (doc.Read()) // Đăng nhập thành công
                        {
                            // Lưu thông tin người dùng vào Session
                            Session["UserID"] = doc["UserID"];
                            Session["FullName"] = doc["FullName"].ToString();
                            Session["Role"] = doc["Role"].ToString();

                            // Chuyển về trang chủ
                            Response.Redirect("TrangChu.aspx");
                        }
                        else
                        {
                            lblThongBao.Text = "❌ Email hoặc mật khẩu không chính xác!";
                        }
                    }
                }
            }
        }
    }
}