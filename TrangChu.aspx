<%@ Page Title="" Language="C#" MasterPageFile="~/GiaoDienChung.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="WebsiteTraSuaOnline.TrangChu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="NoiDungChinh" runat="server">
    <!-- Phần Giới thiệu (Banner) -->
    <div style="text-align: center; padding: 50px 20px; background-color: #fceae8; border-radius: 10px; margin-bottom: 40px; box-shadow: 0 4px 8px rgba(0,0,0,0.05);">
        <h2 style="color: #d35400; font-size: 36px; margin-top: 0;">Chào mừng đến với Trà Sữa Online!</h2>
        <p style="color: #555; font-size: 18px; max-width: 800px; margin: 15px auto; line-height: 1.6;">
            Thưởng thức hương vị trà sữa đậm đà, mát lạnh ngay tại nhà. Chúng tôi cam kết mang đến những ly thức uống chất lượng nhất, được pha chế từ nguyên liệu tươi sạch và công thức độc quyền.
        </p>
        <a href="DanhSachMon.aspx" style="display: inline-block; margin-top: 20px; padding: 12px 30px; background-color: #e74c3c; color: white; text-decoration: none; border-radius: 25px; font-weight: bold; font-size: 18px; transition: 0.3s;">
            Khám phá Thực đơn ngay 🧋
        </a>
    </div>

    <!-- Phần Món Đặc Sắc -->
    <h2 style="color: #d35400; text-align: center; border-bottom: 2px solid #ddd; padding-bottom: 10px;">🌟 Các món Đặc sắc 🌟</h2>

    <div style="display: flex; flex-wrap: wrap; justify-content: center; gap: 20px; margin-top: 30px;">
        <!-- Dùng Repeater để hiển thị TOP 4 hoặc các món ngẫu nhiên từ DB -->
        <asp:Repeater ID="rptMonDacSac" runat="server">
            <ItemTemplate>
                <div style="border: 1px solid #eee; border-radius: 10px; width: 220px; text-align: center; padding: 15px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); background-color: #fff;">
                    <asp:Image ID="imgSanPham" runat="server" ImageUrl='<%# Eval("ImageURL") %>' Width="100%" Height="200px" style="object-fit: cover; border-radius: 8px;" />
                    <h3 style="font-size: 18px; margin: 10px 0; color: #333;"><%# Eval("ProductName") %></h3>
                    <p style="color: #e74c3c; font-weight: bold; font-size: 16px;"><%# Eval("BasePrice", "{0:N0} VNĐ") %></p>
                
                    <a href='ChiTietMon.aspx?MaMon=<%# Eval("ProductID") %>' 
                       style="display: inline-block; margin-top: 10px; padding: 8px 15px; background-color: #27ae60; color: white; text-decoration: none; border-radius: 5px; font-weight: bold;">
                       Chọn mua
                    </a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
