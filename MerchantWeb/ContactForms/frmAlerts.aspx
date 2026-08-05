<%@ Page Language="C#" AutoEventWireup="true" Title="Paysafe Alerts"
    Inherits="frmAlerts" MasterPageFile="~/MasterPageNoMenu.master" Codebehind="~/ContactForms/frmAlerts.aspx.cs" %>
<%@ Register Src="~/ucontrol/wucMeritusAlerts.ascx" TagName="wucMeritusAlerts" TagPrefix="uc1" %>

<%@ MasterType VirtualPath="~/MasterPageNoMenu.master" %>
<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="m_content">
        <table width="100%" cellspacing="0" cellpadding="0">
            <tr>
                <td style="width: 25%;" valign="top">
                    <table cellpadding="0" cellspacing="0" border="0" width="100%">
                        <tr>
                            <td style="text-align: left; border-top: 1px solid #e8e8e8;" valign="top">
                                <br />
                                <div class="title">
                                    <h3>
                                        &nbsp;&nbsp;Alerts</h3>
                                </div>
                                <asp:Label ID="lblNoAlerts" runat="server" Text=""></asp:Label>
                                <asp:BulletedList runat="server" ID="lstAlerts" DisplayMode="HyperLink" Target="_self"
                                    BulletImageUrl="~/images/a4.gif" BulletStyle="CustomImage" CssClass="list">                                                                        
                                </asp:BulletedList>
                            </td>
                        </tr>
                    </table>
                </td>
                <td style="width: 75%; border-top: 1px solid #e8e8e8; border-left: 1px solid #e8e8e8;"
                    valign="top" align="left">
                    <br />
                    <center>
                        <h3>
                            <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label></h3>
                    </center>
                    <div style="margin-top: 20px; text-align: left; padding: 5px 5px 5px 5px">
                        <asp:Label ID="lblHTML" runat="server" Text=""></asp:Label>
                    </div>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
