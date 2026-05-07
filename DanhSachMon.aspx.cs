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
    public partial class DanhSachMon : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDuLieuDanhMuc(); // Load thanh menu danh mục ngang
                TaiDuLieuSanPham(); // Load lưới sản phẩm bên dưới
            }
        }

        // --- Hàm 1: Tải các nút Danh Mục ---
        private void TaiDuLieuDanhMuc()
        {
            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                string sql = "SELECT CategoryID, CategoryName FROM CATEGORIES";
                using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(lenh))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        rptDanhMuc.DataSource = dt;
                        rptDanhMuc.DataBind();
                    }
                }
            }
        }

        // --- Hàm 2: Tải danh sách đồ uống (Có chức năng Lọc) ---
        private void TaiDuLieuSanPham()
        {
            string chuoiKetNoi = ConfigurationManager.ConnectionStrings["ChuoiKetNoiTraSua"].ConnectionString;
            string maDanhMuc = Request.QueryString["MaDanhMuc"];

            using (SqlConnection ketNoi = new SqlConnection(chuoiKetNoi))
            {
                string cauLenhSQL = "SELECT ProductID, ProductName, BasePrice, ImageURL FROM PRODUCTS WHERE IsActive = 1";

                if (!string.IsNullOrEmpty(maDanhMuc))
                {
                    cauLenhSQL += " AND CategoryID = @MaDanhMuc";
                    CapNhatTieuDe(maDanhMuc, ketNoi);
                }

                using (SqlCommand lenh = new SqlCommand(cauLenhSQL, ketNoi))
                {
                    if (!string.IsNullOrEmpty(maDanhMuc))
                    {
                        lenh.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);
                    }

                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(lenh))
                    {
                        DataTable bangDuLieu = new DataTable();
                        dataAdapter.Fill(bangDuLieu);

                        rptSanPham.DataSource = bangDuLieu;
                        rptSanPham.DataBind();
                    }
                }
            }
        }

        // Đổi tên tiêu đề nếu người dùng bấm vào danh mục cụ thể
        private void CapNhatTieuDe(string maDanhMuc, SqlConnection ketNoi)
        {
            string sqlTenDanhMuc = "SELECT CategoryName FROM CATEGORIES WHERE CategoryID = @MaDanhMuc";
            using (SqlCommand lenh = new SqlCommand(sqlTenDanhMuc, ketNoi))
            {
                lenh.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);
                ketNoi.Open();
                object ketQua = lenh.ExecuteScalar();
                if (ketQua != null)
                {
                    TieuDeTrang.InnerText = "Danh mục: " + ketQua.ToString();
                }
                ketNoi.Close();
            }
        }
    }
}