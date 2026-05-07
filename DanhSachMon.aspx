<%@ Page Title="" Language="C#" MasterPageFile="~/GiaoDienChung.Master" AutoEventWireup="true" CodeBehind="DanhSachMon.aspx.cs" Inherits="WebsiteTraSuaOnline.DanhSachMon" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="NoiDungChinh" runat="server">
    <!-- Dãy Menu Danh Mục (Hiển thị dạng các nút bo tròn) -->
    <div style="text-align: center; margin-bottom: 30px; padding-bottom: 20px; border-bottom: 1px dashed #ccc;">
        <!-- Nút "Tất cả" mặc định để clear bộ lọc -->
        <a href="DanhSachMon.aspx" style="display: inline-block; padding: 10px 20px; background-color: #34495e; color: white; text-decoration: none; border-radius: 20px; margin: 5px; font-weight: bold;">
            Tất cả thức uống
        </a>
    
        <!-- Repeater lặp các danh mục từ CSDL -->
        <asp:Repeater ID="rptDanhMuc" runat="server">
            <ItemTemplate>
                <a href='DanhSachMon.aspx?MaDanhMuc=<%# Eval("CategoryID") %>' 
                   style="display: inline-block; padding: 10px 20px; background-color: #f39c12; color: white; text-decoration: none; border-radius: 20px; margin: 5px; font-weight: bold; transition: 0.2s;">
                   <%# Eval("CategoryName") %>
                </a>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- Tiêu đề thay đổi động -->
    <h2 runat="server" id="TieuDeTrang" style="color: #d35400; padding-bottom: 10px; margin-top: 0;">Tất cả thức uống</h2>

    <!-- Lưới Sản Phẩm -->
    <div style="display: flex; flex-wrap: wrap; gap: 20px; margin-top: 20px;">
        <asp:Repeater ID="rptSanPham" runat="server">
            <ItemTemplate>
                <div style="border: 1px solid #eee; border-radius: 10px; width: 220px; text-align: center; padding: 15px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); background-color: #fff;">
                    <asp:Image ID="imgSanPham" runat="server" ImageUrl='<%# Eval("ImageURL") %>' Width="100%" Height="200px" style="object-fit: cover; border-radius: 8px;" />
                    <h3 style="font-size: 18px; margin: 10px 0; color: #333;"><%# Eval("ProductName") %></h3>
                    <p style="color: #e74c3c; font-weight: bold; font-size: 16px;"><%# Eval("BasePrice", "{0:N0} VNĐ") %></p>
                    <a href='ChiTietMon.aspx?MaMon=<%# Eval("ProductID") %>' style="display: inline-block; margin-top: 10px; padding: 8px 15px; background-color: #27ae60; color: white; text-decoration: none; border-radius: 5px; font-weight: bold;">Chọn mua</a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
