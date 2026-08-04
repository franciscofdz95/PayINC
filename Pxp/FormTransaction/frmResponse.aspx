<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmResponse" Title="Response" CodeBehind="frmResponse.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc5" %>
<%@ Register Src="../FormPanels/wucTransactionACHRecurringReadOnly.ascx" TagName="wucTransactionACHRecurringReadOnly"
    TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/wucTransactionRecurringCCReadOnly.ascx" TagName="wucTransactionCCRecurringReadOnly"
    TagPrefix="uc4" %>
<%@ Register Src="../FormPanels/wucTransactionCCReadOnly.ascx" TagName="wucTransactionCCReadOnly"
    TagPrefix="uc2" %>
<%@ Register Src="../FormPanels/wucTransactionACHReadOnly.ascx" TagName="wucTransactionACHReadOnly"
    TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc5:wucMessage ID="WucMessage1" runat="server" />
    <asp:Label ID="lblMessage" runat="server" Text="" ForeColor="red" Visible="false"></asp:Label>
    <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
        <asp:MultiView ID="MultiView1" runat="server">
            <asp:View ID="vwACH" runat="server">
                <uc1:wucTransactionACHReadOnly ID="pnlACH" runat="server" />
            </asp:View>
            <asp:View ID="vwACHRecurring" runat="server">
                <uc3:wucTransactionACHRecurringReadOnly ID="pnlACHRecurring" runat="server" />
            </asp:View>
            <asp:View ID="vwCC" runat="server">
                <uc2:wucTransactionCCReadOnly ID="pnlCC" runat="server" />
            </asp:View>
            <asp:View ID="vwCCRecurring" runat="server">
                <uc4:wucTransactionCCRecurringReadOnly ID="pnlCCRecurring" runat="server" />
            </asp:View>
        </asp:MultiView>
    </asp:Panel>
</asp:Content>
