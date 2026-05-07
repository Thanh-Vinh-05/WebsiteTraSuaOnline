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

            // Kiểm tra xem giỏ hàng có tồn tại trong Session không
            if (Session["GioHang"] != null)
            {
                DataTable dtGioHang = (DataTable)Session["GioHang"];

                // Lặp qua từng dòng trong giỏ để cộng dồn TẤT CẢ số lượng lại
                foreach (DataRow dong in dtGioHang.Rows)
                {
                    tongSoLuongSanPham += Convert.ToInt32(dong["SoLuong"]);
                }
            }

            // Gán con số ra ngoài Badge đỏ
            lblGioHangBadge.Text = tongSoLuongSanPham.ToString();

            // Nâng cao: Nếu giỏ hàng trống (0 món), ta ẩn luôn cái chấm đỏ cho đẹp
            if (tongSoLuongSanPham == 0)
            {
                lblGioHangBadge.Visible = false;
            }
            else
            {
                lblGioHangBadge.Visible = true;
            }
        }
    }
}