using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebsiteTraSuaOnline
{
    public partial class DangXuat : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear(); // Xóa sạch dữ liệu đăng nhập và giỏ hàng
            Response.Redirect("TrangChu.aspx"); // Đẩy về trang chủ
        }
    }
}