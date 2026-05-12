using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebsiteTraSuaOnline
{
    public partial class GiaoDienChung : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Sự kiện PreRender luôn chạy SAU CÙNG (Sau khi khách bấm nút Thêm, Sửa, Xóa)
        // Đảm bảo số lượng hiển thị trên Menu luôn là mới nhất
        protected void Page_PreRender(object sender, EventArgs e)
        {
            int tongSoLuongSanPham = 0;

            if (Session["UserID"] != null)
            {
                string chuoiKetNoi = System.Configuration.ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
                using (System.Data.SqlClient.SqlConnection ketNoi = new System.Data.SqlClient.SqlConnection(chuoiKetNoi))
                {
                    // Lấy tổng số lượng trong bảng CART_ITEMS của User hiện tại
                    string sql = @"SELECT SUM(Quantity) FROM CART_ITEMS ci 
                           JOIN CARTS c ON ci.CartID = c.CartID 
                           WHERE c.UserID = @UserID";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, ketNoi))
                    {
                        cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);
                        ketNoi.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                        {
                            tongSoLuongSanPham = Convert.ToInt32(result);
                        }
                    }
                }
            }

            lblGioHangBadge.Text = tongSoLuongSanPham.ToString();
            lblGioHangBadge.Visible = (tongSoLuongSanPham > 0);
        }
    }
}