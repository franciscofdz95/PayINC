<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmTokenization" Title="Untitled Page" Codebehind="frmTokenization.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="Server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
		runat="server">Products</asp:HyperLink>
	» Tokenization
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Tokenization</span>
	<p>
		Merchants who maintain and manage customers’ credit card data take on significant,
		costly, and ongoing
		<asp:HyperLink NavigateUrl="~/NotLoggedIn/frmPCIDDSCompliance.aspx?selected=Services&item=PCI DSS Compliance"
			runat="server">PCI compliance</asp:HyperLink>
		responsibility and exposure. Tokenization is a process in which we store credit
		card data and personal information in our
		<asp:HyperLink NavigateUrl="~/NotLoggedIn/frmCustomerVault.aspx?selected=Products&item=Customer Vault"
			runat="server">Customer Vault</asp:HyperLink>
		returning a secure "token" or "alias" to the merchant. To initiate any future charges
		(single or recurring) or to issue refunds, the merchant simply submits the "token"
		avoiding exposure of customers’ sensitive billing information.
	</p>
	<p>
		Storing credit card data and personal information in our Customer Vault gives you
		the security and efficiency of outsourcing your payments.</p>
	<div class="indent">
		<b class="not-loggedin-header">Benefits:</b>
		<div class="news">
			<ul>
				<li>Reduce compliance costs</li>
				<li>Reduce exposure to fraud</li>
				<li>Simplifies recurring payment processing</li>
				<li>Flexibility to process transactions as and when required</li>
				<li>Easy for shoppers to make repeat purchases on websites</li>
				<li>Take customer payment information over the phone and keep it for processing on a
					future date</li>
			</ul>
		</div>
	</div>
</asp:Content>
