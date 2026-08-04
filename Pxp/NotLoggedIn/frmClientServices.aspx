<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmClientServices"
	Title="Client Services" Codebehind="frmClientServices.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmRiskManagement.aspx?selected=Services&item=Risk Management"
		runat="server">Services</asp:HyperLink>
	» Client services
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Client Services</span>
	<p>
		Our team of experienced client services managers act as an advocate, advisor and
		extension of your business.</p>
	<p>
		Every question is valuable and representatives are ready to anticipate your needs
		and exceed your expectations.</p>
	<div class="pageheader">
		You are our priority:<hr class="line" />
	</div>
	<div class="news">
		<ul style="margin: 0;">
			<li>Dedicated to one-call resolution</li>
			<li>24-hour phone support</li>
			<li>Technical and integration assistance</li>
			<li>Multiple languages</li>
			<li>Veteran client managers</li>
			<li>Interactive online account management portal</li>
			<li>Statement analysis</li>
			<li>Training and support</li>
		</ul>
	</div>
</asp:Content>
