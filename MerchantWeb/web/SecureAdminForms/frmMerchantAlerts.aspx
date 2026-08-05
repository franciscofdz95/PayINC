<%@ Page Language="C#" MasterPageFile="~/MasterPageAdmin.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmMerchantAlerts"
    Title="Merchant Alerts" Codebehind="frmMerchantAlerts.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageAdmin.master" %>
<%@ Register Src="~/ucontrol/wucAlertsnCategories.ascx" TagName="Alerts" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table width="100%">
        <tr>
            <td>
                <div class="tbrtools">
                    <div class="tbrtoolsleft">
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" AccessKey="e" OnClick="tbrTools_ButtonClicked"
                            CausesValidation="False"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnSave" runat="server" Text="Save" Enabled="false" CommandName="Save"
                            AccessKey="s" OnClick="tbrTools_ButtonClicked"></asp:Button>
                        &nbsp;<asp:Button ID="btnCancel" runat="server" Text="Cancel" Enabled="false" AccessKey="c"
                            CommandName="Cancel" OnClick="tbrTools_ButtonClicked" CausesValidation="False">
                        </asp:Button>
                       <%-- &nbsp;
                        <asp:Button ID="Button1" runat="server" Text="Send" Enabled="false" AccessKey="c"
                            CommandName="Send" OnClick="tbrTools_ButtonClicked" CausesValidation="False">
                        </asp:Button>--%>
                    </div>
                    <div class="tbrtoolsright">
                        &nbsp;</div>
                </div>
                <br />
                <uc1:Alerts runat="server" ID="wucAlerts1" />
            </td>
        </tr>
    </table>
</asp:Content>
