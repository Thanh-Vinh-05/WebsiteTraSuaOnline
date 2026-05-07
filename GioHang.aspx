<%@ Page Title="" Language="C#" MasterPageFile="~/GiaoDienChung.Master" AutoEventWireup="true" CodeBehind="GioHang.aspx.cs" Inherits="WebsiteTraSuaOnline.GioHang" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="NoiDungChinh" runat="server">
    <div style="background: #fff; padding: 30px; border-radius: 10px; box-shadow: 0 4px 10px rgba(0,0,0,0.1);">
        <h2 style="color: #d35400; border-bottom: 2px solid #eee; padding-bottom: 10px;">Giỏ hàng của bạn</h2>

        <!-- Lưới hiển thị danh sách món ăn trong giỏ -->
        <asp:GridView ID="gvGioHang" runat="server" AutoGenerateColumns="False" Width="100%" 
              CellPadding="10" GridLines="Horizontal" BorderColor="#eeeeee" BorderStyle="Solid" BorderWidth="1px"
              EmptyDataText="Giỏ hàng của bạn đang trống. Hãy chọn món nhé!"
              OnRowDeleting="gvGioHang_RowDeleting"
              OnRowCommand="gvGioHang_RowCommand">

            <HeaderStyle BackColor="#f8f9fa" Font-Bold="True" ForeColor="#333" HorizontalAlign="Left" />
            <Columns>
                <asp:BoundField DataField="TenMon" HeaderText="Tên đồ uống" />
                <asp:BoundField DataField="Size" HeaderText="Size" />
                <asp:BoundField DataField="Duong" HeaderText="Đường" />
                <asp:BoundField DataField="Da" HeaderText="Đá" />
                <asp:BoundField DataField="DonGia" HeaderText="Đơn giá" DataFormatString="{0:N0} đ" />
                <asp:TemplateField HeaderText="Số lượng">
                    <ItemTemplate>
                        <!-- Khung chứa cụm nút bấm (Sử dụng Flexbox để dàn ngang) -->
                        <div style="display: inline-flex; align-items: center; border: 1px solid #ddd; border-radius: 4px; overflow: hidden; background: #fff; margin: 0 auto;">
            
                            <!-- Nút Giảm (-) -->
                            <asp:LinkButton ID="btnGiam" runat="server" CommandName="Giam" CommandArgument='<%# Container.DataItemIndex %>' 
                                            style="padding: 6px 12px; color: #999; text-decoration: none; font-size: 18px; border-right: 1px solid #ddd; background: #fff;">
                                &minus;
                            </asp:LinkButton>
            
                            <!-- Ô Số Lượng (Chỉ đọc, màu chữ hơi xanh giống ảnh) -->
                            <asp:TextBox ID="txtSoLuong" runat="server" Text='<%# Eval("SoLuong") %>' 
                                         style="width: 40px; text-align: center; border: none; outline: none; font-size: 16px; color: #6993d6; font-weight: bold; background: #fff; pointer-events: none;" ReadOnly="true">
                            </asp:TextBox>
            
                            <!-- Nút Tăng (+) -->
                            <asp:LinkButton ID="btnTang" runat="server" CommandName="Tang" CommandArgument='<%# Container.DataItemIndex %>' 
                                            style="padding: 6px 12px; color: #999; text-decoration: none; font-size: 18px; border-left: 1px solid #ddd; background: #fff;">
                                &plus;
                            </asp:LinkButton>
            
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ThanhTien" HeaderText="Thành tiền" DataFormatString="{0:N0} đ" ItemStyle-Font-Bold="true" ItemStyle-ForeColor="#e74c3c" />
        
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="btnXoa" runat="server" CommandName="Delete" 
                                        Text="❌ Xóa" ForeColor="#e74c3c" Font-Bold="true" 
                                        Style="text-decoration: none;"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <!-- Khu vực Tổng tiền và Nút Thanh toán -->
        <div style="text-align: right; margin-top: 30px;">
            <h3 style="color: #333;">Tổng cộng: <asp:Label ID="lblTongTienGioHang" runat="server" ForeColor="#e74c3c" Font-Bold="True" Text="0 VNĐ"></asp:Label></h3>
        
            <div style="margin-top: 20px;">
                <a href="DanhSachMon.aspx" style="text-decoration: none; padding: 12px 25px; background: #95a5a6; color: white; border-radius: 5px; margin-right: 15px;">Tiếp tục mua hàng</a>
                <asp:Button ID="btnThanhToan" runat="server" Text="Tiến hành Thanh toán" 
                    style="background-color: #d35400; color: white; border: none; padding: 12px 30px; font-size: 16px; font-weight: bold; border-radius: 5px; cursor: pointer;" OnClick="btnThanhToan_Click" />
            </div>
        </div>
    </div>
</asp:Content>
