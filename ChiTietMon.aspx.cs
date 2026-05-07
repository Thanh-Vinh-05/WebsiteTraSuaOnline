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
            // 1. Lấy thông tin khách hàng vừa chọn
            string maMon = Request.QueryString["MaMon"];
            string tenMon = lblTenMon.InnerText;
            string size = rblSize.SelectedValue;
            string duong = rblDuong.SelectedValue;
            string da = rblDa.SelectedValue;
            int soLuong = Convert.ToInt32(txtSoLuong.Text);

            // 2. Tính giá tiền
            decimal donGia = Convert.ToDecimal(ViewState["GiaGoc"]);
            if (size == "L") donGia += 10000;
            decimal thanhTien = donGia * soLuong;

            // 3. Khởi tạo hoặc lấy Giỏ hàng từ Session
            System.Data.DataTable dtGioHang;
            if (Session["GioHang"] == null)
            {
                // Nếu chưa có giỏ hàng, tạo một bảng mới với các cột tương ứng
                dtGioHang = new System.Data.DataTable();
                dtGioHang.Columns.Add("MaMon", typeof(string));
                dtGioHang.Columns.Add("TenMon", typeof(string));
                dtGioHang.Columns.Add("Size", typeof(string));
                dtGioHang.Columns.Add("Duong", typeof(string));
                dtGioHang.Columns.Add("Da", typeof(string));
                dtGioHang.Columns.Add("DonGia", typeof(decimal));
                dtGioHang.Columns.Add("SoLuong", typeof(int));
                dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
            }
            else
            {
                // Nếu đã có giỏ hàng, lấy nó ra để dùng tiếp
                dtGioHang = (System.Data.DataTable)Session["GioHang"];
            }

            // 4. Bỏ món ăn mới vào bảng Giỏ hàng
            // (Bản nâng cao có thể viết code gộp số lượng nếu trùng món, ở đây ta thêm dòng mới cho dễ quản lý các tùy chọn đá/đường khác nhau)
            System.Data.DataRow dongMoi = dtGioHang.NewRow();
            dongMoi["MaMon"] = maMon;
            dongMoi["TenMon"] = tenMon;
            dongMoi["Size"] = size;
            dongMoi["Duong"] = duong;
            dongMoi["Da"] = da;
            dongMoi["DonGia"] = donGia;
            dongMoi["SoLuong"] = soLuong;
            dongMoi["ThanhTien"] = thanhTien;

            dtGioHang.Rows.Add(dongMoi);

            // 5. Cất bảng Giỏ hàng ngược lại vào Session và thông báo
            Session["GioHang"] = dtGioHang;
            lblThongBao.Text = "🛒 Đã thêm vào giỏ hàng thành công!";
        }
    }
}