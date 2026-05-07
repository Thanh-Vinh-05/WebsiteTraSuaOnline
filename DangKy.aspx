<%@ Page Title="" Language="C#" MasterPageFile="~/GiaoDienChung.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="WebsiteTraSuaOnline.DangKy" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="NoiDungChinh" runat="server">
<div style="max-width: 500px; margin: 40px auto; background: #fff; padding: 30px; border-radius: 10px; box-shadow: 0 4px 10px rgba(0,0,0,0.1);">
    <h2 style="color: #d35400; text-align: center; border-bottom: 2px solid #eee; padding-bottom: 10px;">Đăng Ký Tài Khoản</h2>
    
    <asp:Label ID="lblThongBao" runat="server" Font-Bold="true" style="display:block; text-align:center; margin-bottom: 15px;"></asp:Label>

    <div style="margin-bottom: 15px;">
        <label style="font-weight: bold; display: block; margin-bottom: 5px;">Họ và Tên (*)</label>
        <asp:TextBox ID="txtHoTen" runat="server" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
    </div>

    <div style="margin-bottom: 15px;">
        <label style="font-weight: bold; display: block; margin-bottom: 5px;">Email (*)</label>
        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
    </div>

    <div style="margin-bottom: 15px;">
        <label style="font-weight: bold; display: block; margin-bottom: 5px;">Số điện thoại</label>
        <asp:TextBox ID="txtSoDienThoai" runat="server" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;"></asp:TextBox>
    </div>

    <div style="margin-bottom: 15px;">
        <label style="font-weight: bold; display: block; margin-bottom: 5px;">Mật khẩu (*)</label>
        <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
    </div>

    <div style="margin-bottom: 20px;">
        <label style="font-weight: bold; display: block; margin-bottom: 5px;">Xác nhận Mật khẩu (*)</label>
        <asp:TextBox ID="txtXacNhanMatKhau" runat="server" TextMode="Password" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
    </div>

    <asp:Button ID="btnDangKy" runat="server" Text="Tạo Tài Khoản" OnClick="btnDangKy_Click"
        style="width: 100%; background-color: #27ae60; color: white; border: none; padding: 12px; font-size: 16px; font-weight: bold; border-radius: 5px; cursor: pointer;" />
    
    <p style="text-align: center; margin-top: 15px;">
        Đã có tài khoản? <a href="DangNhap.aspx" style="color: #2980b9; text-decoration: none; font-weight: bold;">Đăng nhập ngay</a>
    </p>
</div>
</asp:Content>
