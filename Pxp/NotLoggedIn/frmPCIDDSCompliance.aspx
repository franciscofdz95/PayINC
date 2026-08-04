<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmPCIDDSCompliance"
	Title="PCI DDS Compliance" Codebehind="frmPCIDDSCompliance.aspx.cs" %>
<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmRiskManagement.aspx?selected=Services&item=Risk Management" runat="server">Services</asp:HyperLink>
	» PCI DSS Compliance
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<span class="mps-label">PCI DSS Compliance</span>
	<p>
		A merchant that transmits, accesses, or stores customer cardholder data is obligated
		to adhere to strict PCI DSS compliance.</p>
	<p>
		PCI DSS (Payment Card Industry Data Security Standard) Compliance is a set of requirements
		designed to ensure all merchants maintain a secure environment. Essentially, any
		merchant that has a Merchant ID and accepts credit cards is affected by PCI DSS
		requirements.</p>
	<p>
		<%# ProductName %> is PCI DSS compliant and adheres to the standards determined by the PCI
		Security Standards Council founded by American Express, Discover Financial Services,
		JCB International, MasterCard Worldwide, and Visa Inc.</p>
	<p>
		We have a dedicated PCI DSS compliance team that monitors merchants’ compliance.
		The certification of <%# ProductName %> ensures your security and reputation for continued
		growth and success.</p>
	<p>
		For merchants that have PCI DSS questions or concerns, please contact 888 851 7558</p>
	<p>
		For more information on PCI DSS and a full listing of requirements, visit <a href="http://www.pcisecuritystandard.org" target="_blank">
			www.pcisecuritystandard.org</a></p>
</asp:Content>
