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
    public partial class ThanhToan : System.Web.UI.Page
    {
        string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. KIỂM TRA ĐĂNG NHẬP
                if (Session["UserID"] == null)
                {
                    Response.Redirect("DangNhap.aspx");
                    return;
                }

                TaiThongTinKhachHang();
                TaiDuLieuGioHangTuDB();
            }
        }

        private void TaiThongTinKhachHang()
        {
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                string sql = "SELECT FullName, Phone, Address FROM USERS WHERE UserID = @UserID";
                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@UserID", Session["UserID"]);
                    ketNoi.Open();
                    using (SqlDataReader doc = lenh.ExecuteReader())
                    {
                        if (doc.Read())
                        {
                            txtHoTen.Text = doc["FullName"].ToString();
                            txtSoDienThoai.Text = doc["Phone"].ToString();
                            txtDiaChi.Text = doc["Address"].ToString();
                        }
                    }
                }
            }
        }

        private void TaiDuLieuGioHangTuDB()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                // Dùng hàm SUM để tính tổng tiền và tổng số lượng món từ Database
                string sql = @"
                    SELECT 
                        ISNULL(SUM(ci.Quantity), 0) as TongSL, 
                        ISNULL(SUM((p.BasePrice + CASE WHEN ci.Size = 'L' THEN 10000 ELSE 0 END) * ci.Quantity), 0) as TongTien
                    FROM CART_ITEMS ci 
                    JOIN CARTS c ON ci.CartID = c.CartID
                    JOIN PRODUCTS p ON ci.ProductID = p.ProductID 
                    WHERE c.UserID = @UserID";

                using (SqlCommand cmd = new SqlCommand(sql, ketNoi))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    ketNoi.Open();
                    using (SqlDataReader doc = cmd.ExecuteReader())
                    {
                        if (doc.Read())
                        {
                            int tongSoMon = Convert.ToInt32(doc["TongSL"]);
                            decimal tongTien = Convert.ToDecimal(doc["TongTien"]);

                            // 2. KIỂM TRA GIỎ HÀNG TRỐNG TỪ DB
                            if (tongSoMon == 0)
                            {
                                Response.Redirect("GioHang.aspx");
                                return;
                            }

                            lblTongSoMon.Text = tongSoMon.ToString();
                            lblTongTien.Text = string.Format("{0:N0} VNĐ", tongTien);

                            // Lưu tạm tổng tiền để dùng lúc bấm Đặt Hàng
                            ViewState["TongTien"] = tongTien;
                        }
                    }
                }
            }
        }

        protected void btnHoanTat_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null) return;
            int userId = Convert.ToInt32(Session["UserID"]);
            decimal tongTien = Convert.ToDecimal(ViewState["TongTien"]);

            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                ketNoi.Open();
                SqlTransaction giaoDich = ketNoi.BeginTransaction();
                try
                {
                    // LƯU BẢNG 1: ORDERS (Trạng thái mặc định)
                    string sqlInsertOrder = @"INSERT INTO ORDERS 
                        (CustomerID, OrderDate, TotalAmount, ShippingAddress, OrderStatus, PaymentMethod, PaymentStatus) 
                        OUTPUT INSERTED.OrderID 
                        VALUES (@CustomerID, GETDATE(), @TotalAmount, @ShippingAddress, N'Chờ duyệt', N'Tiền mặt', N'Chưa thanh toán')";

                    int maDonHangMoi;
                    using (SqlCommand cmdOrder = new SqlCommand(sqlInsertOrder, ketNoi, giaoDich))
                    {
                        cmdOrder.Parameters.AddWithValue("@CustomerID", userId);
                        cmdOrder.Parameters.AddWithValue("@TotalAmount", tongTien);
                        // Nối thêm Ghi chú vào Địa chỉ để Admin dễ thấy (Vì DB không có cột Ghi Chú riêng)
                        string diaChiGiao = txtDiaChi.Text.Trim();
                        if (!string.IsNullOrEmpty(txtGhiChu.Text))
                        {
                            diaChiGiao += " (Ghi chú: " + txtGhiChu.Text.Trim() + ")";
                        }
                        cmdOrder.Parameters.AddWithValue("@ShippingAddress", diaChiGiao);

                        maDonHangMoi = (int)cmdOrder.ExecuteScalar();
                    }

                    // LƯU BẢNG 2: ORDER_DETAILS (Lấy trực tiếp từ CART_ITEMS sang)
                    string sqlInsertDetail = @"
                        INSERT INTO ORDER_DETAILS (OrderID, ProductID, Quantity, Size, SugarLevel, IceLevel, UnitPrice, TotalItemPrice)
                        SELECT @OrderID, ci.ProductID, ci.Quantity, ci.Size, ci.SugarLevel, ci.IceLevel,
                        (p.BasePrice + CASE WHEN ci.Size = 'L' THEN 10000 ELSE 0 END),
                        (p.BasePrice + CASE WHEN ci.Size = 'L' THEN 10000 ELSE 0 END) * ci.Quantity
                        FROM CART_ITEMS ci 
                        JOIN CARTS c ON ci.CartID = c.CartID
                        JOIN PRODUCTS p ON ci.ProductID = p.ProductID 
                        WHERE c.UserID = @UserID";

                    using (SqlCommand cmdDetail = new SqlCommand(sqlInsertDetail, ketNoi, giaoDich))
                    {
                        cmdDetail.Parameters.AddWithValue("@OrderID", maDonHangMoi);
                        cmdDetail.Parameters.AddWithValue("@UserID", userId);
                        cmdDetail.ExecuteNonQuery();
                    }

                    // LƯU BẢNG 3: XÓA GIỎ HÀNG SAU KHI ĐẶT THÀNH CÔNG
                    string sqlClearCart = "DELETE ci FROM CART_ITEMS ci JOIN CARTS c ON ci.CartID = c.CartID WHERE c.UserID = @UserID";
                    using (SqlCommand cmdClear = new SqlCommand(sqlClearCart, ketNoi, giaoDich))
                    {
                        cmdClear.Parameters.AddWithValue("@UserID", userId);
                        cmdClear.ExecuteNonQuery();
                    }

                    // Xác nhận lưu Database thành công
                    giaoDich.Commit();

                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Cảm ơn bạn! Đơn hàng đã được đặt thành công và đang chờ duyệt.'); window.location='TrangChu.aspx';", true);
                }
                catch (Exception ex)
                {
                    giaoDich.Rollback();
                    lblThongBao.Text = "Lỗi đặt hàng: " + ex.Message;
                }
            }
        }
    }
}