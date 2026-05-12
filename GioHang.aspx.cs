using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebsiteTraSuaOnline
{
    public partial class GioHang : System.Web.UI.Page
    {
        string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Bảo vệ trang: Chưa đăng nhập không cho vào Giỏ hàng
            if (Session["UserID"] == null)
            {
                Response.Redirect("DangNhap.aspx");
                return;
            }

            if (!IsPostBack)
            {
                TaiDuLieuGioHang();
            }
        }

        private void TaiDuLieuGioHang()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                // Câu lệnh JOIN lấy dữ liệu từ CART_ITEMS và PRODUCTS, đồng thời cộng 10k nếu Size L
                string sql = @"
                    SELECT 
                        ci.CartItemID as ID, -- Dùng ID này làm CommandArgument thay vì thứ tự dòng
                        p.ProductName as TenMon, 
                        ci.Size, ci.SugarLevel as Duong, ci.IceLevel as Da,
                        (p.BasePrice + CASE WHEN ci.Size = 'L' THEN 10000 ELSE 0 END) as DonGia,
                        ci.Quantity as SoLuong,
                        (p.BasePrice + CASE WHEN ci.Size = 'L' THEN 10000 ELSE 0 END) * ci.Quantity as ThanhTien
                    FROM CART_ITEMS ci
                    JOIN CARTS c ON ci.CartID = c.CartID
                    JOIN PRODUCTS p ON ci.ProductID = p.ProductID
                    WHERE c.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        gvGioHang.DataSource = dt;
                        gvGioHang.DataBind();

                        // Tính tổng tiền
                        decimal tongTien = 0;
                        foreach (DataRow dr in dt.Rows)
                        {
                            tongTien += Convert.ToDecimal(dr["ThanhTien"]);
                        }
                        lblTongTienGioHang.Text = string.Format("{0:N0} VNĐ", tongTien);
                    }
                }
            }
        }

        protected void gvGioHang_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Lấy ID của món trong DB từ thuộc tính DataKeys (Cần cấu hình bên file aspx)
            int cartItemId = Convert.ToInt32(gvGioHang.DataKeys[e.RowIndex].Value);

            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                string sql = "DELETE FROM CART_ITEMS WHERE CartItemID = @CartItemID";
                using (SqlCommand cmd = new SqlCommand(sql, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@CartItemID", cartItemId);
                    ketNoi.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            TaiDuLieuGioHang();
        }

        protected void gvGioHang_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Tang" || e.CommandName == "Giam")
            {
                int cartItemId = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
                {
                    ketNoi.Open();
                    string sqlUpdate = "";
                    if (e.CommandName == "Tang")
                    {
                        sqlUpdate = "UPDATE CART_ITEMS SET Quantity = Quantity + 1 WHERE CartItemID = @ID";
                    }
                    else if (e.CommandName == "Giam")
                    {
                        sqlUpdate = "UPDATE CART_ITEMS SET Quantity = Quantity - 1 WHERE CartItemID = @ID AND Quantity > 1";
                    }

                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, ketNoi))
                    {
                        cmd.Parameters.AddWithValue("@ID", cartItemId);
                        cmd.ExecuteNonQuery();
                    }
                }
                TaiDuLieuGioHang();
            }
        }

        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            Response.Redirect("ThanhToan.aspx");
        }
    }
}