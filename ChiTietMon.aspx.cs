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
    public partial class ChiTietMon : System.Web.UI.Page
    {
        // Biến lưu giá gốc để dùng cho việc tính toán giỏ hàng
        decimal basePrice = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiThongTinMon();
            }
        }

        private void TaiThongTinMon()
        {
            string maMon = Request.QueryString["MaMon"];
            if (string.IsNullOrEmpty(maMon))
            {
                Response.Redirect("DanhSachMon.aspx"); // Nếu không có mã món, đuổi về trang danh sách
                return;
            }

            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                string cauLenhSQL = "SELECT ProductName, BasePrice, ImageURL, Description FROM PRODUCTS WHERE ProductID = @MaMon AND IsActive = 1";

                using (SqlCommand lenh = new SqlCommand(cauLenhSQL, ketNoi))
                {
                    lenh.Parameters.AddWithValue("@MaMon", maMon);
                    ketNoi.Open();

                    using (SqlDataReader docDuLieu = lenh.ExecuteReader())
                    {
                        if (docDuLieu.Read()) // Nếu tìm thấy món ăn
                        {
                            // Đổ dữ liệu ra các thẻ HTML
                            lblTenMon.InnerText = docDuLieu["ProductName"].ToString();

                            basePrice = Convert.ToDecimal(docDuLieu["BasePrice"]);
                            lblGia.InnerText = string.Format("{0:N0} VNĐ", basePrice);

                            lblMoTa.InnerText = docDuLieu["Description"].ToString();
                            imgHinhAnh.ImageUrl = docDuLieu["ImageURL"].ToString();

                            // Lưu giá gốc vào ViewState để lấy ra tính tiền ở hàm Click nút thêm giỏ hàng
                            ViewState["GiaGoc"] = basePrice;
                        }
                        else
                        {
                            Response.Redirect("DanhSachMon.aspx"); // Mã món sai (có thể do nhập bậy trên URL)
                        }
                    }
                }
            }
        }

        // SỰ KIỆN KHI BẤM NÚT TĂNG (+) Ở TRANG CHI TIẾT
        protected void btnTangSL_Click(object sender, EventArgs e)
        {
            // Lấy số hiện tại, cộng thêm 1 rồi gán ngược lại
            int soLuongHienTai = Convert.ToInt32(txtSoLuong.Text);
            soLuongHienTai++;
            txtSoLuong.Text = soLuongHienTai.ToString();
        }

        // SỰ KIỆN KHI BẤM NÚT GIẢM (-) Ở TRANG CHI TIẾT
        protected void btnGiamSL_Click(object sender, EventArgs e)
        {
            int soLuongHienTai = Convert.ToInt32(txtSoLuong.Text);

            // Chỉ cho phép giảm nếu số lượng đang lớn hơn 1
            if (soLuongHienTai > 1)
            {
                soLuongHienTai--;
            }

            txtSoLuong.Text = soLuongHienTai.ToString();
        }

        // Xử lý sự kiện khi bấm nút Thêm Vào Giỏ
        protected void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra Đăng nhập (Yêu cầu của Use Case)
            if (Session["UserID"] == null)
            {
                // Chuyển hướng sang trang đăng nhập, kèm theo url hiện tại để đăng nhập xong quay lại
                Response.Redirect("DangNhap.aspx?returnUrl=" + Request.RawUrl);
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);
            string maMon = Request.QueryString["MaMon"];
            string size = rblSize.SelectedValue;
            string duong = rblDuong.SelectedValue;
            string da = rblDa.SelectedValue;
            int soLuong = Convert.ToInt32(txtSoLuong.Text);

            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                ketNoi.Open();

                // 2. Tìm hoặc Tạo CartID cho User này
                int cartId = 0;
                string sqlGetCart = "SELECT CartID FROM CARTS WHERE UserID = @UserID";
                using (SqlCommand cmdGet = new SqlCommand(sqlGetCart, ketNoi))
                {
                    cmdGet.Parameters.AddWithValue("@UserID", userId);
                    object result = cmdGet.ExecuteScalar();
                    if (result != null)
                    {
                        cartId = Convert.ToInt32(result);
                    }
                    else
                    {
                        // Chưa có giỏ, tạo mới
                        string sqlCreateCart = "INSERT INTO CARTS (UserID) OUTPUT INSERTED.CartID VALUES (@UserID)";
                        using (SqlCommand cmdCreate = new SqlCommand(sqlCreateCart, ketNoi))
                        {
                            cmdCreate.Parameters.AddWithValue("@UserID", userId);
                            cartId = (int)cmdCreate.ExecuteScalar();
                        }
                    }
                }

                // 3. Lưu món vào CART_ITEMS
                string sqlInsertItem = @"INSERT INTO CART_ITEMS (CartID, ProductID, Quantity, Size, SugarLevel, IceLevel) 
                                 VALUES (@CartID, @ProductID, @Quantity, @Size, @SugarLevel, @IceLevel)";
                using (SqlCommand cmdInsert = new SqlCommand(sqlInsertItem, ketNoi))
                {
                    cmdInsert.Parameters.AddWithValue("@CartID", cartId);
                    cmdInsert.Parameters.AddWithValue("@ProductID", maMon);
                    cmdInsert.Parameters.AddWithValue("@Quantity", soLuong);
                    cmdInsert.Parameters.AddWithValue("@Size", size);
                    cmdInsert.Parameters.AddWithValue("@SugarLevel", duong);
                    cmdInsert.Parameters.AddWithValue("@IceLevel", da);

                    cmdInsert.ExecuteNonQuery();
                }
            }

            lblThongBao.Text = " 🛒 Đã thêm vào giỏ hàng thành công!";
        }
    }
}