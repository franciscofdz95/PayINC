<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmRiskManagement"
	Title="Risk Management" Codebehind="frmRiskManagement.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmRiskManagement.aspx?selected=Services&item=Risk Management"
		runat="server">Services</asp:HyperLink>
	» Risk management
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Risk Management</span>
	<p>
		Our team of credit and risk management experts quickly underwrite and take a proactive
		approach in monitoring merchant portfolios. Our consultative team understands and
		can anticipate volume spike and slower times.</p>
	<p>
		<%# ProductName %> has proprietary risk systems exclusively for our customers. Our tools
		and processes ensure you are informed and updated.
	</p>
	<div class="pageheader">
		Veteran risk managers:<hr class="line" />
	</div>
	<div class="news">
		<ul style="margin: 0;">
			<li>Increase merchant profits</li>
			<li>Decrease “declined” authorization rates</li>
			<li>Improve chargeback management</li>
			<li>Reduce reserve amounts</li>
			<li>Stabilize merchant accounts</li>
		</ul>
	</div>
</asp:Content>
