<%@ Control Language="C#" AutoEventWireup="true" Inherits="ucontrol_TestControl" Codebehind="TestControl.ascx.cs" %>
<div>
    <asp:BulletedList runat="server" ID="bl">
    </asp:BulletedList>
</div>
<asp:CheckBox runat="server" Text="hello" ID="mycb" />
<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
<asp:Button ID="Button1" runat="server" Text="Button" OnClick="Button1_Click" />
<div>
    Output from Button Press<asp:Label ID="lbl" runat="server"></asp:Label>
    <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">LinkButton</asp:LinkButton>
</div>
