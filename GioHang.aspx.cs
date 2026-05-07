using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebsiteTraSuaOnline
{
    public partial class GioHang : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDuLieuGioHang();
            }
        }

        // Hàm này giờ đây sẽ được gọi nhiều lần (khi load trang và sau khi xóa)
        private void TaiDuLieuGioHang()
        {
            if (Session["GioHang"] != null)
            {
                DataTable dtGioHang = (DataTable)Session["GioHang"];

                // Đổ dữ liệu vào lưới
                gvGioHang.DataSource = dtGioHang;
                gvGioHang.DataBind();

                if (dtGioHang.Rows.Count > 0)
                {
                    // Tính tổng tiền
                    decimal tongTien = 0;
                    foreach (DataRow dong in dtGioHang.Rows)
                    {
                        tongTien += Convert.ToDecimal(dong["ThanhTien"]);
                    }
                    lblTongTienGioHang.Text = string.Format("{0:N0} VNĐ", tongTien);
                }
                else
                {
                    // Nếu khách đã xóa sạch các món trong lưới
                    lblTongTienGioHang.Text = "0 VNĐ";
                }
            }
        }

        // SỰ KIỆN XÓA MÓN ĂN
        protected void gvGioHang_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Kiểm tra xem giỏ hàng có tồn tại không
            if (Session["GioHang"] != null)
            {
                // 1. Lấy cái giỏ từ Session ra
                DataTable dtGioHang = (DataTable)Session["GioHang"];

                // 2. Định vị dòng khách hàng vừa bấm nút Xóa và loại bỏ nó
                dtGioHang.Rows.RemoveAt(e.RowIndex);

                // 3. Cất giỏ hàng đã được cập nhật ngược lại vào Session
                Session["GioHang"] = dtGioHang;

                // 4. Gọi lại hàm load dữ liệu để làm mới giao diện và tính lại tổng tiền
                TaiDuLieuGioHang();
            }
        }

        // SỰ KIỆN KHI BẤM NÚT TĂNG (+) HOẶC GIẢM (-) SỐ LƯỢNG
        protected void gvGioHang_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Kiểm tra xem khách bấm vào nút Tăng hay Giảm
            if (e.CommandName == "Tang" || e.CommandName == "Giam")
            {
                // Lấy vị trí dòng mà khách vừa bấm
                int viTriDong = Convert.ToInt32(e.CommandArgument);

                if (Session["GioHang"] != null)
                {
                    DataTable dtGioHang = (DataTable)Session["GioHang"];

                    // Lấy số lượng hiện tại của món đó
                    int soLuongHienTai = Convert.ToInt32(dtGioHang.Rows[viTriDong]["SoLuong"]);

                    // Xử lý Tăng hoặc Giảm
                    if (e.CommandName == "Tang")
                    {
                        soLuongHienTai++;
                    }
                    else if (e.CommandName == "Giam")
                    {
                        if (soLuongHienTai > 1) // Khóa bắt buộc phải >= 1
                        {
                            soLuongHienTai--;
                        }
                    }

                    // Cập nhật lại số lượng mới vào bộ nhớ
                    dtGioHang.Rows[viTriDong]["SoLuong"] = soLuongHienTai;

                    // Tính toán lại Thành tiền của món đó = Đơn giá * Số lượng mới
                    decimal donGia = Convert.ToDecimal(dtGioHang.Rows[viTriDong]["DonGia"]);
                    dtGioHang.Rows[viTriDong]["ThanhTien"] = donGia * soLuongHienTai;

                    // Lưu giỏ hàng ngược lại vào Session
                    Session["GioHang"] = dtGioHang;

                    // Gọi lại hàm hiển thị để giao diện cập nhật số mới và tổng tiền
                    TaiDuLieuGioHang();
                }
            }
        }

        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (Session["GioHang"] == null || ((DataTable)Session["GioHang"]).Rows.Count == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Giỏ hàng trống, không thể thanh toán!');", true);
                return;
            }
            Response.Redirect("ThanhToan.aspx");
        }
    }
}