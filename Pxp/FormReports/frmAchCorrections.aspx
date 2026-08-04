<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmAchCorrections" Title="Return Correction Information" Codebehind="frmAchCorrections.aspx.cs" %>

<%@ Register Src="../FormPanels/wucReturnACHReadOnly.ascx" TagName="wucReturnACHReadOnly"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">

<div class="dialog">
<table width="100%" cellpadding="5">  
<tr>
         <td class="pageheader" colspan="2">
             <b>Corrected Information</b></td>
     </tr>
    <tr>
        <td style="width: 170px" class="lblEdit">
            Corrected Account Number:</td>
        <td><asp:Label ID="CorrectedAccountNumber" runat="server" Text=""></asp:Label>
            
        </td>
    </tr>  
    <tr>
        <td style="width: 170px" class="lblEdit">
            Corrected Routing Number:</td>
        <td><asp:Label ID="CorrectedRoutingNumber" runat="server" Text=""></asp:Label>
            </td>
    </tr>
    <tr>
        <td style="width: 170px" class="lblEdit">
            Corrected TransType:</td>
        <td><asp:Label ID="CorrectedTransType" runat="server" Text=""></asp:Label>
            </td>
    </tr>
    
</table>
</div> 
     <uc1:wucReturnACHReadOnly ID="pnlReturn" runat="server" />

        <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
        </asp:Panel>


</asp:Content>

