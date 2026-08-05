<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="masterheader" Codebehind="masterheader.ascx.cs" %>
<div class="m_content">
    <table width="940px">
        <tr>
            <td align="left" style="width: 250px;">
                <asp:LinkButton ID="lnkLogo" runat="server" CausesValidation="false" OnClick="lnkLogo_Click">
                    <%-- Change the logo for PXP-6982 by Ali Khan --%>
                    <%-- Added by Ali for PXP-7932 for Rebranding inner page --%>
                    <asp:Image ID="imgLogo" CssClass="logoResized" runat="server" AlternateText="Paysafe"
                        ImageUrl="~/images/PaysafeLogoNewb.png" /></asp:LinkButton>
            </td>
            <td align="center">
                <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label>
            </td>
            <td align="right" style="width: 300px;">
                <asp:Panel runat="server" ID="pnlUser">
                    <table>
                        <tr>
                            <td>
                                <%-- <b>
                                    <asp:Label ID="Label1" runat="server">User:</asp:Label>
                                </b>--%>
                                <asp:Label ID="lblUserName" runat="server"></asp:Label>
                                <br />
                                <asp:LinkButton ID="lnlSelect" runat="server" Text="Select Merchant" Font-Bold="true"
                                    CausesValidation="false" OnClick="lnlSelect_Click"></asp:LinkButton>
                                <asp:Label runat="server" ID="lblText"></asp:Label>&nbsp;|&nbsp;
                                <asp:LinkButton ID="lbtnChangePassword" runat="server" Text="" Font-Bold="true" CausesValidation="false"
                                    PostBackUrl="~/web/SecureAdminForms/frmChangePassword.aspx?PostBackURL=~/web/SecureHomeForms/frmHome.aspx">Change Password</asp:LinkButton>
                                <asp:Label ID="Label1" runat="server"></asp:Label>&nbsp;|&nbsp;
                                <asp:LinkButton ID="lbtnLogOut" runat="server" OnClick="lbtnLogOut_Click" Text="Log Out"
                                    Font-Bold="true" CausesValidation="false"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
    </table>
</div>
