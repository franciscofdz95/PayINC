<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true"
    Inherits="frmIPGeolocation" Title="IP Geolocation" CodeBehind="frmIPGeolocation.aspx.cs" %>

<%@ Register Src="../FormPanels/FraudXP/wucBinIPBlock.ascx" TagName="wucBinIPBlock"
    TagPrefix="uc1" %>
<%@ Register Src="../FormPanels/FraudXP/wucDuplicateIPThreshold.ascx" TagName="wucDuplicateIPThreshold"
    TagPrefix="uc2" %>
<%@ Register Src="../FormPanels/FraudXP/wucIPGeolocation.ascx" TagName="wucIPGeolocation"
    TagPrefix="uc3" %>
<%@ Register Src="../FormPanels/FraudXP/wucIPNegativeList.ascx" TagName="wucIPNegativeList"
    TagPrefix="uc4" %>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc5" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc5:wucMessage ID="wucMessage1" runat="server" />
    <asp:Panel ID="pnlTools" CssClass="fxpbuttons" runat="server">
        <center>
            <asp:Button ID="btnEdit" CssClass="button" runat="server" Text="Edit" CausesValidation="False"
                OnClick="btnEdit_Click" />
            <asp:Button ID="btnSave" CssClass="button" runat="server" Text="Save" Enabled="False"
                OnClick="btnSave_Click" />
            <asp:Button ID="btnCancel" CssClass="button" runat="server" Text="Cancel" CausesValidation="False"
                Enabled="False" OnClick="btnCancel_Click" />
        </center>
    </asp:Panel>
    <uc3:wucIPGeolocation ID="wucIPGeolocation1" runat="server" />
    <uc4:wucIPNegativeList ID="wucIPNegativeList1" runat="server" />
    <uc1:wucBinIPBlock ID="wucBinIPBlock1" runat="server" />
    <uc1:wucBinIPBlock ID="wucBinIPBlockReview" runat="server" />
    <%--<uc2:wucDuplicateIPThreshold ID="wucDuplicateIPThreshold1" runat="server" />--%>
</asp:Content>
