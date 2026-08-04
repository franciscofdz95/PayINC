<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="True"
    Inherits="frmAdvancedFilters" Title="Advanced Filters" CodeBehind="frmAdvancedFilters.aspx.cs" %>

<%@ Register Src="../FormPanels/FraudXP/wucCardNumberBlocking.ascx" TagName="wucCardNumberBlocking"
    TagPrefix="uc1" %>
<%@ Register Src="../FormPanels/FraudXP/wucBinCountryBlock.ascx" TagName="wucBinCountryBlock"
    TagPrefix="uc2" %>
<%@ Register Src="../FormPanels/FraudXP/wucVelocityRules.ascx" TagName="wucVelocityRules"
    TagPrefix="uc3" %>
<%@ Register Src="../FormPanels/FraudXP/wucDuplicateIPThreshold.ascx" TagName="wucDuplicateIPThreshold"
    TagPrefix="uc4" %>
<%@ Register Src="../FormPanels/FraudXP/wucPrepaidCard.ascx" TagName="wucPrepaidCard"
    TagPrefix="uc5" %>
<%@ Register Src="../FormPanels/FraudXP/wucChargeback.ascx" TagName="wucChargeback"
    TagPrefix="uc6" %>
<%@ Register Src="../FormPanels/FraudXP/wucBinBlock.ascx" TagName="wucBinBlock"
    TagPrefix="uc7" %>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc4" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc4:wucMessage ID="wucMessage1" runat="server" />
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
    <uc1:wucCardNumberBlocking ID="wucCardNumberBlockingWhiteList" runat="server" />
    <uc1:wucCardNumberBlocking ID="wucCardNumberBlockingBlackList" runat="server" />
    <uc7:wucBinBlock ID="wucBinBlock1" runat="server" Visible="false" />
    <uc2:wucBinCountryBlock ID="wucBinCountryBlock1" runat="server" />
    <uc2:wucBinCountryBlock ID="wucBinCountryBlockReview" runat="server" />
    <uc5:wucPrepaidCard ID="wucPrepaidCard1" runat="server" />
    <uc3:wucVelocityRules ID="wucVelocityRules1" runat="server" />
    <uc4:wucDuplicateIPThreshold ID="wucDuplicateIPThreshold1" runat="server" />
    <uc6:wucChargeback ID="wucChargeback" runat="server" />
   
</asp:Content>
