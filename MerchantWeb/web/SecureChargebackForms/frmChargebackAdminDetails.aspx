<%@ Page Language="C#" MasterPageFile="~/MasterPageSelect.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmChargebackAdminDetails"
    Title="CBMS Admin Details" Codebehind="frmChargebackAdminDetails.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucCBDocumentGrid.ascx" TagName="wucCBDocumentGrid"
    TagPrefix="uc3" %>
<%@ Register Src="../../ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Src="../../ucontrol/wucCBInfoBlock.ascx" TagName="wucCBInfoBlock" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader" style="padding-left: 0px; margin-left: 0px; padding-bottom: 0px;">
        Chargeback Details</div>
    <div style="background-color: White; padding: 10px 0px; width: 800px; text-align: left;">
        <uc1:wucMessage ID="WucMessage1" runat="server" />
        <uc2:wucCBInfoBlock ID="WucCBInfoBlock1" runat="server" />
        <div class="infoblockfs">
            <fieldset id="fsDocGrid" visible="false" runat="server">
                <legend>Supporting Documents</legend>
                <uc3:wucCBDocumentGrid ID="WucCBDocumentGrid1" ShowDeleteColumn="false" runat="server" />
            </fieldset>
            <fieldset id="fsDisputeText" runat="server" visible="true">
                <legend>I am requesting that you reverse the chargeback case referenced above because:</legend>
                <div style="padding: 20px;">
                    <asp:Literal ID="litDispute" runat="server"></asp:Literal>
                </div>
            </fieldset>
        </div>
        <asp:Panel runat="server" ID="pnlResp" CssClass="infoblockfs">
            <fieldset id="fsFinal" runat="server">
                <legend>Chargeback Action</legend>
                <div style="text-align: right;">
                    
                    <asp:Button runat="server" ID="btnPreview" Text="Preview Document" OnClick="btnPreview_Click" />
                    <asp:Button runat="server" ID="btnFax" Text="Submit Documents" OnClientClick="return confirm('Are you sure you want to proceed?')"
                        OnClick="btnFax_Click" />
                </div>
            </fieldset>
        </asp:Panel>

        <asp:Button runat="server" ID="btnInProcess" 
                        Text="Set Status Back to InProcess" onclick="btnInProcess_Click" />
    </div>
</asp:Content>
