<%@ Page Language="C#" AutoEventWireup="true" Title="ACH Guard Filters" CodeBehind="frmACHGuardFilters.aspx.cs" Inherits="frmACHGuardFilters" MasterPageFile="~/MasterPageTransactions.master" %>

<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc4" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>

<%@ Register Src="../FormPanels/FraudXP/wucACHAccountValidation.ascx" TagName="wucACHAccountValidation" TagPrefix="uc1" %>
<%@ Register src="../FormPanels/FraudXP/wucACHReturnHistory.ascx" tagname="wucACHReturnHistory" tagprefix="uc2" %>
<%@ Register src="../FormPanels/FraudXP/wucACHRiskLevel.ascx" tagname="wucACHRiskLevel" tagprefix="uc3" %>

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

    <uc3:wucACHRiskLevel ID="wucACHRiskLevel1" runat="server" />

</asp:Content>
