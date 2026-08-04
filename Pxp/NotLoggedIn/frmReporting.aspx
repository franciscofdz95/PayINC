<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmReporting" Title="Reporting" Codebehind="frmReporting.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
		runat="server">Products</asp:HyperLink>
	» Reporting
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Reporting</span>
	<br />
	<p>
		You are in control with merchant-defined management tools and online reports. Online
		reporting allows you to analyze transaction data, quickly identify trends indicative
		of fraudulent activity or improper operating procedures.</p>
	<div class="pageheader">
		Real-time reporting
		<hr class="line" />
	</div>
	<p>
		Since knowing the status of transactions is critical to the success of every merchant,
		<%# ProductName %>’s robust reporting application captures and logs all billing and settlement
		activity in detail. Once the data is implemented, a variety of management reports
		can be generated instantly.
	</p>
</asp:Content>
