<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmDevelopers" Title="Integration guide" Codebehind="frmDevelopers.aspx.cs" %>
<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmSupport.aspx?selected=Resources&item=Contact Us" runat="server">Resources</asp:HyperLink>
	» Developers
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Developers</span>
	<center>
		<div>
			<br />
			<center>
				<table width="100%" border="1" cellpadding="5">
					<tr>
						<td>
							<b>Type</b></td>
						<td>
							<b>Description</b></td>
						<td>
							<b>Download</b></td>
					</tr>
					<tr>
						<td>
							User Guide</td>
						<td align="left">
							<p>
								This guide gives you step-by-step instructions to create a new sale, void a transaction,
								issue a refund, view reports, and etc...
							</p>
						</td>
						<td>
							<asp:HyperLink ID="lnkUserGuide" runat="server" Target="_blank" NavigateUrl="~/Resources/VT_User_Guide.pdf">User Guide</asp:HyperLink>
						</td>
					</tr>
					<tr>
						<td>
							Integration Guide</td>
						<td align="left">
							Detailed technical information for you to integrate your existing e-commerce system
							with our gateway.
						</td>
						<td>
							<asp:HyperLink ID="lnkIntegrationGuide" runat="server" Target="_blank" NavigateUrl="~/Resources/Interface_Guide.pdf">Integration Guide</asp:HyperLink></td>
					</tr>
					<tr>
						<td>
							osCommerce Payment Module</td>
						<td align="left">
							<asp:Label ID="lblPaymentXP" runat="server" Text="PaymentXP"></asp:Label>
							is compatible with osCommerce. Download this payment module and copy the files to
							the respective osCommerce directories.</td>
						<td>
							<asp:HyperLink ID="lnkosCommerce" runat="server" NavigateUrl="~/Resources/catalog.zip">Payment Module</asp:HyperLink></td>
					</tr>
                 <%--   <tr>
                        <td>
                        PayPal Integration Guide
                        </td>
                        <td align="left">
                        Detailed technical information for you to integrate your existing e-commerce system
							with PayPal through our gateway.
                        </td>
                        <td>
                        
                        <asp:HyperLink ID="HyperLink3" runat="server" Target="_blank" NavigateUrl="~/Resources/PayPalIntegrationGuide_v1_4.pdf">PayPal Integration Guide</asp:HyperLink>
                        
                        </td>
                    </tr>--%>
				</table>
			</center>
			<br />
			<br />
		</div>
	</center>
</asp:Content>
