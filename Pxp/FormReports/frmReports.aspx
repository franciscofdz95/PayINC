<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmReports" Title="Reports" Codebehind="frmReports.aspx.cs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div style="width:100%">
<div class="leftcolumn" style="text-align:center">
<asp:Panel ID="pnlAchJournal" runat="server" Height="" Width="">
<p class="reportbucket">
<table>
<tr><td valign="top">
<asp:Image ID="Image3" runat="server" ImageUrl="~/images/document_edit.png" /></td>
<td><asp:HyperLink ID="lnkMerchantProcessingVolume" runat="server" NavigateUrl="~/FormReports/frmAchJournal.aspx">ACH Journal</asp:HyperLink><br />
View and filter ACH Statement entries.
</table>    
</p>
</asp:Panel> 
</div> 
<div class="rightcolumn" style="text-align:center">
<asp:Panel ID="Panel1" runat="server" Height="" Width="">
<p class="reportbucket">
<table>
<tr><td valign="top">
<asp:Image ID="Image1" runat="server" ImageUrl="~/images/users2.png" /></td>
<td><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/FormReports/frmCustomerBalance.aspx">Customer Balance</asp:HyperLink><br />
View ACH customer balance.</td></tr>
</table>    
</p>
</asp:Panel>
</div> 
</div> 

</asp:Content>

