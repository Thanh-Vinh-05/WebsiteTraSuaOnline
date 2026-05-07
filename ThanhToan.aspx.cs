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
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. KIỂM TRA ĐĂNG NHẬP: Nếu chưa đăng nhập, đuổi về trang Đăng nhập
                if (Session["UserID"] == null)
                {
                    Response.Redirect("DangNhap.aspx");
                    return;
                }

                // 2. KIỂM TRA GIỎ HÀNG: Nếu giỏ hàng trống, đuổi về trang Giỏ hàng
                if (Session["GioHang"] == null || ((DataTable)Session["GioHang"]).Rows.Count == 0)
                {
                    Response.Redirect("GioHang.aspx");
                    return;
                }

                TinhTongTien();
                TaiThongTinKhachHang(); // Gọi hàm tự động điền thông tin
            }
        }

        // HÀM MỚI: Tự động lấy thông tin khách hàng từ DB điền vào Form
        private void TaiThongTinKhachHang()
        {
            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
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

        private void TinhTongTien()
        {
            DataTable dtGioHang = (DataTable)Session["GioHang"];
            decimal tongTien = 0;
            int tongSoMon = 0;

            foreach (DataRow dong in dtGioHang.Rows)
            {
                tongTien += Convert.ToDecimal(dong["ThanhTien"]);
                tongSoMon += Convert.ToInt32(dong["SoLuong"]);
            }

            lblTongTien.Text = string.Format("{0:N0} VNĐ", tongTien);
            lblTongSoMon.Text = tongSoMon.ToString();
        }

        protected void btnHoanTat_Click(object sender, EventArgs e)
        {
            // Kiểm tra bảo mật lần cuối trước khi ghi DB
            if (Session["GioHang"] == null || Session["UserID"] == null) return;
            DataTable dtGioHang = (DataTable)Session["GioHang"];
            if (dtGioHang.Rows.Count == 0) return;

            decimal tongTien = 0;
            foreach (DataRow dong in dtGioHang.Rows)
            {
                tongTien += Convert.ToDecimal(dong["ThanhTien"]);
            }

            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                ketNoi.Open();
                SqlTransaction giaoDich = ketNoi.BeginTransaction();

                try
                {
                    // LƯU BẢNG 1: ORDERS (Bao gồm CustomerID và các Trạng thái mặc định)
                    string sqlInsertOrder = @"INSERT INTO ORDERS 
                                              (CustomerID, OrderDate, TotalAmount, ShippingAddress, OrderStatus, PaymentMethod, PaymentStatus) 
                                              OUTPUT INSERTED.OrderID 
                                              VALUES (@CustomerID, GETDATE(), @TotalAmount, @ShippingAddress, N'Chờ duyệt', N'Tiền mặt', N'Chưa thanh toán')";

                    int maDonHangMoi;

                    using (SqlCommand cmdOrder = new SqlCommand(sqlInsertOrder, ketNoi, giaoDich))
                    {
                        cmdOrder.Parameters.AddWithValue("@CustomerID", Session["UserID"]);
                        cmdOrder.Parameters.AddWithValue("@TotalAmount", tongTien);
                        cmdOrder.Parameters.AddWithValue("@ShippingAddress", txtDiaChi.Text.Trim());

                        maDonHangMoi = (int)cmdOrder.ExecuteScalar();
                    }

                    // LƯU BẢNG 2: ORDER_DETAILS (Kèm Size, SugarLevel, IceLevel theo chuẩn ERD)
                    string sqlInsertDetail = @"INSERT INTO ORDER_DETAILS 
                                               (OrderID, ProductID, Quantity, Size, SugarLevel, IceLevel, UnitPrice, TotalItemPrice) 
                                               VALUES (@OrderID, @ProductID, @Quantity, @Size, @SugarLevel, @IceLevel, @UnitPrice, @TotalItemPrice)";

                    using (SqlCommand cmdDetail = new SqlCommand(sqlInsertDetail, ketNoi, giaoDich))
                    {
                        foreach (DataRow dong in dtGioHang.Rows)
                        {
                            cmdDetail.Parameters.Clear();
                            cmdDetail.Parameters.AddWithValue("@OrderID", maDonHangMoi);
                            cmdDetail.Parameters.AddWithValue("@ProductID", dong["MaMon"]);
                            cmdDetail.Parameters.AddWithValue("@Quantity", dong["SoLuong"]);
                            cmdDetail.Parameters.AddWithValue("@Size", dong["Size"]);
                            cmdDetail.Parameters.AddWithValue("@SugarLevel", dong["Duong"]);
                            cmdDetail.Parameters.AddWithValue("@IceLevel", dong["Da"]);
                            cmdDetail.Parameters.AddWithValue("@UnitPrice", dong["DonGia"]);
                            cmdDetail.Parameters.AddWithValue("@TotalItemPrice", dong["ThanhTien"]);

                            cmdDetail.ExecuteNonQuery();
                        }
                    }

                    // Xác nhận lưu Database
                    giaoDich.Commit();

                    // Xóa giỏ hàng sau khi đặt thành công
                    Session["GioHang"] = null;

                    // Thông báo và chuyển hướng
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