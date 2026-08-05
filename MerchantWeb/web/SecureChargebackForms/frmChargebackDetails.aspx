<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    MaintainScrollPositionOnPostback="true" Inherits="web_SecureChargebackForms_frmChargebackDetails"
    Title="Case Details" CodeBehind="frmChargebackDetails.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucCBInfoBlock.ascx" TagName="wucCBInfoBlock" TagPrefix="uc2" %>
<%@ Register Src="../../ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Src="../../ucontrol/wucCBDocumentGrid.ascx" TagName="wucCBDocumentGrid"
    TagPrefix="uc3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <div class="pageheader">
        <asp:Label runat="server" ID="lblTitle"></asp:Label>
    </div>
    <div style="padding-left: 10px; padding-bottom: 20px;">
        <uc2:wucCBInfoBlock ID="WucCBInfoBlock1" runat="server" />
        <div class="infoblockfs">
            <fieldset id="fsDocGrid" visible="false" runat="server">
                <legend>Supporting Documents</legend>
                <uc3:wucCBDocumentGrid ID="WucCBDocumentGrid1" ShowDeleteColumn="false" runat="server" />
            </fieldset>
            <br />
            <fieldset id="fsDisputeText" runat="server" visible="false">
                <legend>I am requesting that you reverse the chargeback case referenced above because:</legend>
                <div style="padding: 20px;">
                    <asp:Literal ID="litDispute" runat="server"></asp:Literal>
                </div>
            </fieldset>
        </div>
        <asp:Panel runat="server" ID="pnlReview" CssClass="infoblockfs" Style="text-align: center;">
            <br />
            <asp:Button runat="server" ID="btnReview" Text="View Chargeback Document" OnClick="btnReview_Click" />
        </asp:Panel>
        <asp:Panel runat="server" Style="text-align: center; padding-top: 20px;" ID="pnlActionsForPending">
            <asp:Button runat="server" ID="btnDispute" OnClick="btnDispute_Click" />
            <asp:Button runat="server" ID="btnValid" OnClick="btnValid_Click" />
        </asp:Panel>

        <asp:Panel runat="server" Style="text-align: center; padding-top: 20px;" ID="pnlActionsForAccepted">
        <br />
            <asp:Button runat="server" ID="btnReOpen" Text="Re-Open Case" 
                onclick="btnReOpen_Click" />
        </asp:Panel>

        <asp:Button runat="server" ID="btnBack" Text="Back" OnClick="btnBack_Click" />
    </div>
</asp:Content>
