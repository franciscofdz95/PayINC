<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmRecurringBilling"
	Title="Recurring Billing" Codebehind="frmRecurringBilling.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway" runat="server">Products</asp:HyperLink>
	» Recurring billing
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Recurring Billing</span>
	<br />
	<br />
	<div class="pageheader">
		&nbsp;Features
		<hr class="line" />
	</div>
	<div style="margin: 0 20px">
		<p>
		Do you have membership and subscription-based clients that need to be charged daily,
		weekly, monthly or annually? The seamless simplicity of <%# ProductName %> allows you to
		edit and modify any subscription rule with a single click. Easily manage an unlimited
		number of clients and their payment information in our 128-bit SSL encrypted and
		<a href="frmPCIDDSCompliance.aspx?selected=Services&item=PCI DSS Compliance">PCI-compliant</a> systems.
		</p>
		<p>
			Recurring billing does not only improve conversion rates, it also improves and builds
			long-term customer relationships. Customizable and automated email notifications
			can keep your clients informed of upcoming payments, payment expiration dates, and
			more.</p>
		<p>
			Never again will you have to manually input your transactions. Reduce processing
			time, processing costs and risk of manual error with automated and recurring billing.
			<%# ProductName %> tackles the challenges and administrative requirements of payment processing.</p>
		<b class="not-loggedin-header">Recurring Billing makes sense for:</b>
		<div class="news">
			<ul>
				<li>Subscription payments (gyms, memberships, etc.) </li>
				<li>Insurance payments</li>
				<li>Loan payments</li>
				<li>Multiple installment payments (DRTV and catalog)</li>
				<li>And more</li>
			</ul>
		</div>
	</div>
</asp:Content>
