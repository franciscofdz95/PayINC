<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmFraudXP" Title="Fraud XP" Codebehind="frmFraudXP.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
		runat="server">Products</asp:HyperLink>
	» Fraud XP
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Fraud XP</span>
	<div class="pageheader" style="margin-top: 20px;">
		&nbsp;Features
		<hr class="line" />
	</div>
	<div style="margin: 0px 20px">
		<p>
			Your products, service, and customer base is unique and so is the fraud you face.
			Don’t depend on the credit card company or registration service to stop fraud, fight
			fraud in a single click.</p>
		<b class="not-loggedin-header">TAKE CONTROL</b>
		<div class="news">
			<ul>
				<li>One payment gateway to process credit and debit cards, ACH, Check 21 transactions
					and fight fraud</li>
				<li>An integrated solution that incorporates 1000+ combinations of fraud profiles</li>
				<li>Merchant-defined criteria lets you create a customizable and scalable solution for
					optimized transactions</li>
				<li>Real-time risk analysis helps you make real-time decisions</li>
				<li>Block specific devices (computers, tablets, mobile phones, etc.) with largest fraud
					database of device intelligence including experience of over billions+ of reputation
					checks and 550 million devices</li>
				<li>Access proprietary negative databases</li>
				<li>Set transaction thresholds by day, week, and transaction amount</li>
				<li>On-demand reporting allows you to proactively prevent future fraud</li>
				<li>Create your own negative databases</li>
				<li>Know when repeat offenders are interacting with your site</li>
			</ul>
		</div>
		<br />
		<b class="not-loggedin-header">PEACE OF MIND</b>
		<div class="news">
			<ul>
				<li>Our ‘best in class’ partners are leaders in the screening industry and have the
					largest device reputation database</li>
				<li><a href="frmPCIDDSCompliance.aspx?selected=Services&item=PCI DSS Compliance">PCI DSS</a> Level 1 compliant</li>
				<li>Global perspective on device security</li>
				<li>Manage fraud from any Internet-ready device – no code or software to install</li>
				<li>128-bit SSL encryption</li>
			</ul>
		</div>
		<br />
		<b class="not-loggedin-header">STAY IN BUSINESS</b>
		<div class="news">
			<ul>
				<li>Consult with our risk experts for set up and recommendations to refine your control</li>
				<li>Increase revenue and reduce costs</li>
				<li>Minimize lost sales and associated costs</li>
				<li>Maximize order conversion</li>
				<li>Minimize fraud management expense by reducing the number of transactions sent for
					manual review</li>
				<li>Reduce PCI compliance liabilities and avoid costs of data theft </li>
			</ul>
		</div>
		<br />
	</div>
</asp:Content>
