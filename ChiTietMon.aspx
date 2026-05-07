<%@ Page Title="" Language="C#" MasterPageFile="~/GiaoDienChung.Master" AutoEventWireup="true" CodeBehind="ChiTietMon.aspx.cs" Inherits="WebsiteTraSuaOnline.ChiTietMon" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="NoiDungChinh" runat="server">
    <div style="display: flex; gap: 40px; margin-top: 20px; background: #fff; padding: 30px; border-radius: 10px; box-shadow: 0 4px 10px rgba(0,0,0,0.1);">
    
        <!-- Cột trái: Hình ảnh sản phẩm -->
        <div style="flex: 1; text-align: center;">
            <asp:Image ID="imgHinhAnh" runat="server" Width="100%" style="max-width: 400px; border-radius: 10px; object-fit: cover;" />
        </div>

        <!-- Cột phải: Thông tin & Tùy chọn -->
        <div style="flex: 1;">
            <h2 id="lblTenMon" runat="server" style="color: #d35400; font-size: 28px; margin-top: 0;">Tên món</h2>
            <p id="lblGia" runat="server" style="color: #e74c3c; font-size: 24px; font-weight: bold; margin: 10px 0;">0 VNĐ</p>
            <p id="lblMoTa" runat="server" style="color: #666; line-height: 1.6; font-size: 16px;"></p>
        
            <hr style="border: 0; border-top: 1px solid #eee; margin: 20px 0;" />

            <!-- Phần Tùy chỉnh (Customize) -->
            <div style="margin-bottom: 20px;">
                <h4 style="margin-bottom: 10px; color: #333;">1. Chọn Size:</h4>
                <asp:RadioButtonList ID="rblSize" runat="server" RepeatDirection="Horizontal" CellPadding="10">
                    <asp:ListItem Text="Size M" Value="M" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="Size L (+10,000đ)" Value="L"></asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <div style="margin-bottom: 20px;">
                <h4 style="margin-bottom: 10px; color: #333;">2. Mức Đường:</h4>
                <asp:RadioButtonList ID="rblDuong" runat="server" RepeatDirection="Horizontal" CellPadding="10">
                    <asp:ListItem Text="0%" Value="0%"></asp:ListItem>
                    <asp:ListItem Text="30%" Value="30%"></asp:ListItem>
                    <asp:ListItem Text="50%" Value="50%"></asp:ListItem>
                    <asp:ListItem Text="70%" Value="70%"></asp:ListItem>
                    <asp:ListItem Text="100%" Value="100%" Selected="True"></asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <div style="margin-bottom: 20px;">
                <h4 style="margin-bottom: 10px; color: #333;">3. Mức Đá:</h4>
                <asp:RadioButtonList ID="rblDa" runat="server" RepeatDirection="Horizontal" CellPadding="10">
                    <asp:ListItem Text="0%" Value="0%"></asp:ListItem>
                    <asp:ListItem Text="50%" Value="50%"></asp:ListItem>
                    <asp:ListItem Text="100%" Value="100%" Selected="True"></asp:ListItem>
                    <asp:ListItem Text="Để Riêng" Value="Riêng"></asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <div style="margin-bottom: 20px;">
                <h4 style="margin-bottom: 10px; color: #333;">Số lượng:</h4>
    
                <div style="display: inline-flex; align-items: center; border: 1px solid #ddd; border-radius: 4px; overflow: hidden; background: #fff;">
                    <!-- Nút Giảm (-) có sự kiện OnClick riêng -->
                    <asp:LinkButton ID="btnGiamSL" runat="server" OnClick="btnGiamSL_Click" 
                                    style="padding: 10px 15px; color: #999; text-decoration: none; font-size: 18px; border-right: 1px solid #ddd; background: #f8f9fa;">
                        &minus;
                    </asp:LinkButton>
        
                    <!-- Ô TextBox chứa số lượng -->
                    <asp:TextBox ID="txtSoLuong" runat="server" Text="1" 
                                 style="width: 50px; text-align: center; border: none; outline: none; font-size: 16px; color: #6993d6; font-weight: bold; background: #fff; pointer-events: none;" ReadOnly="true">
                    </asp:TextBox>
        
                    <!-- Nút Tăng (+) có sự kiện OnClick riêng -->
                    <asp:LinkButton ID="btnTangSL" runat="server" OnClick="btnTangSL_Click" 
                                    style="padding: 10px 15px; color: #999; text-decoration: none; font-size: 18px; border-left: 1px solid #ddd; background: #f8f9fa;">
                        &plus;
                    </asp:LinkButton>
                </div>
            </div>

            <!-- Nút Thêm vào giỏ hàng -->
            <asp:Button ID="btnThemVaoGio" runat="server" Text="🛒 Thêm vào giỏ hàng" 
                style="background-color: #27ae60; color: white; border: none; padding: 15px 30px; font-size: 18px; font-weight: bold; border-radius: 5px; cursor: pointer; transition: 0.3s;" 
                OnClick="btnThemVaoGio_Click" />
        
            <!-- Thông báo thành công -->
            <div style="margin-top: 15px;">
                <asp:Label ID="lblThongBao" runat="server" Font-Bold="True" ForeColor="#27AE60"></asp:Label>
            </div>
        </div>
    </div>
</asp:Content>
