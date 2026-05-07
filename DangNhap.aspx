<%@ Page Title="" Language="C#" MasterPageFile="~/GiaoDienChung.Master" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="WebsiteTraSuaOnline.DangNhap" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="NoiDungChinh" runat="server">
<div style="max-width: 400px; margin: 50px auto; background: #fff; padding: 30px; border-radius: 10px; box-shadow: 0 4px 10px rgba(0,0,0,0.1);">
    <h2 style="color: #2980b9; text-align: center; border-bottom: 2px solid #eee; padding-bottom: 10px;">Đăng Nhập</h2>
    
    <asp:Label ID="lblThongBao" runat="server" ForeColor="Red" Font-Bold="true" style="display:block; text-align:center; margin-bottom: 15px;"></asp:Label>

    <div style="margin-bottom: 15px;">
        <label style="font-weight: bold; display: block; margin-bottom: 5px;">Email</label>
        <asp:TextBox ID="txtEmail" runat="server" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
    </div>

    <div style="margin-bottom: 20px;">
        <label style="font-weight: bold; display: block; margin-bottom: 5px;">Mật khẩu</label>
        <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
    </div>

    <asp:Button ID="btnDangNhap" runat="server" Text="Đăng Nhập" OnClick="btnDangNhap_Click"
        style="width: 100%; background-color: #2980b9; color: white; border: none; padding: 12px; font-size: 16px; font-weight: bold; border-radius: 5px; cursor: pointer;" />
    
    <p style="text-align: center; margin-top: 15px;">
        Chưa có tài khoản? <a href="DangKy.aspx" style="color: #e74c3c; text-decoration: none; font-weight: bold;">Đăng ký ngay</a>
    </p>
</div>
</asp:Content>
