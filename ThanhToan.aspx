<%@ Page Title="" Language="C#" MasterPageFile="~/GiaoDienChung.Master" AutoEventWireup="true" CodeBehind="ThanhToan.aspx.cs" Inherits="WebsiteTraSuaOnline.ThanhToan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="NoiDungChinh" runat="server">
<div style="max-width: 800px; margin: 0 auto; background: #fff; padding: 30px; border-radius: 10px; box-shadow: 0 4px 10px rgba(0,0,0,0.1);">
    <h2 style="color: #d35400; border-bottom: 2px solid #eee; padding-bottom: 10px; text-align: center;">Xác nhận Đặt hàng</h2>

    <asp:Label ID="lblThongBao" runat="server" ForeColor="#e74c3c" Font-Bold="true" style="display: block; text-align: center; margin-bottom: 15px;"></asp:Label>

    <div style="display: flex; gap: 40px;">
        <div style="flex: 1;">
            <h3 style="color: #333;">Thông tin giao hàng</h3>
            
            <div style="margin-bottom: 15px;">
                <label style="display: block; font-weight: bold; margin-bottom: 5px;">Họ và Tên (*)</label>
                <asp:TextBox ID="txtHoTen" runat="server" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
            </div>

            <div style="margin-bottom: 15px;">
                <label style="display: block; font-weight: bold; margin-bottom: 5px;">Số điện thoại (*)</label>
                <asp:TextBox ID="txtSoDienThoai" runat="server" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
            </div>

            <div style="margin-bottom: 15px;">
                <label style="display: block; font-weight: bold; margin-bottom: 5px;">Địa chỉ nhận hàng (*)</label>
                <asp:TextBox ID="txtDiaChi" runat="server" Width="100%" TextMode="MultiLine" Rows="3" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;" required="true"></asp:TextBox>
            </div>
            
            <div style="margin-bottom: 15px;">
                <label style="display: block; font-weight: bold; margin-bottom: 5px;">Ghi chú cho quán (Tùy chọn)</label>
                <asp:TextBox ID="txtGhiChu" runat="server" Width="100%" style="padding: 10px; border: 1px solid #ccc; border-radius: 5px;"></asp:TextBox>
            </div>
        </div>

        <div style="width: 300px; background: #f8f9fa; padding: 20px; border-radius: 8px; border: 1px solid #ddd; height: fit-content;">
            <h3 style="color: #333; margin-top: 0;">Tóm tắt đơn hàng</h3>
            <hr style="border: 0; border-top: 1px dashed #ccc; margin: 15px 0;" />
            
            <p style="font-size: 16px; color: #555;">Tổng số món: <asp:Label ID="lblTongSoMon" runat="server" Font-Bold="true">0</asp:Label></p>
            <p style="font-size: 18px; color: #333; font-weight: bold;">Tổng thanh toán:</p>
            <p style="font-size: 24px; color: #e74c3c; font-weight: bold; margin: 10px 0;">
                <asp:Label ID="lblTongTien" runat="server">0 VNĐ</asp:Label>
            </p>

            <asp:Button ID="btnHoanTat" runat="server" Text="Đặt Đơn Ngay" 
                style="width: 100%; background-color: #27ae60; color: white; border: none; padding: 15px; font-size: 18px; font-weight: bold; border-radius: 5px; cursor: pointer; margin-top: 20px; transition: 0.3s;" 
                OnClick="btnHoanTat_Click" />
        </div>
    </div>
</div>
</asp:Content>
