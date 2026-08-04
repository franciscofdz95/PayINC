<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmCustomerVault" Title="Customer Vault" Codebehind="frmCustomerVault.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
		runat="server">Products</asp:HyperLink>
	» Customer vault
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Customer Vault</span>
	<br />
	<br />
	<div class="pageheader">
		&nbsp;Features
		<hr class="line" />
	</div>
	<div style="margin: 0 20px">
		<p>
			Storing your customer’s sensitive billing information in our Customer Vault is a
			secure and convenient solution.
		</p>
		<p>
			<b class="not-loggedin-header">Reduce the Scope of PCI Compliance</b><br />
			<%# ProductName %> focuses on the success and growth of your business. <%# ProductName %> can lessen
			the cost of your annual audit, reduce the length of your PCI Self-Assessment Questionnaire
			(SAQ) and reduce the ways in which someone can hack your customer billing information.
			Our <a href="frmPCIDDSCompliance.aspx?selected=Services&item=PCI DSS Compliance">PCI-compliant</a> systems have Full Data Backup and a 24/7 Security Monitoring System.</p>
		<p>
			<b class="not-loggedin-header">Build Customer Loyalty</b><br />
			Customer Vault allows transactions to be processed for repeat customers, without
			the need to re-collect billing information and without the need to store billing
			information in your system.</p>
	</div>
</asp:Content>
