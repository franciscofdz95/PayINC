<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmMerchantAlerts" Title="Alerts" CodeBehind="frmMerchantAlerts.aspx.cs" %>

<%@ Register Src="../FormPanels/wucAlertsnCategories.ascx" TagName="wucAlertsnCategories"
    TagPrefix="uc1" %>
<%@ Register Src="../FormPanels/GatewayPage/wucGatewayPageURN.ascx" TagName="wucGatewayPageURN" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <div>
        <asp:Panel ID="pnlTools" runat="server">
        <center>
            <asp:Button ID="btnEdit" runat="server" CssClass="button" Text="Edit" AccessKey="e"
                OnClick="tbrTools_ButtonClicked" CausesValidation="False"></asp:Button>
            <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" Enabled="false"
                CommandName="Save" AccessKey="s" OnClick="tbrTools_ButtonClicked"></asp:Button>
            <asp:Button ID="btnCancel" runat="server" CssClass="button" Text="Cancel" Enabled="false"
                AccessKey="c" CommandName="Cancel" OnClick="tbrTools_ButtonClicked" CausesValidation="False"></asp:Button>
        </center>
            </asp:Panel>
    </div>
    <br />
    <uc1:wucAlertsnCategories ID="wucAlertsnCategories1" runat="server" />
    <%--<br />
    <br />
    <div style="clear:both;"><!-- --></div>
    <uc2:wucGatewayPageURN ID="wucGatewayPageURN1" runat="server" />--%>

</asp:Content>
