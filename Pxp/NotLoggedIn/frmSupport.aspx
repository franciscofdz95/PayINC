<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="frmSupport" Title="Contact Us" Codebehind="frmSupport.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI" TagPrefix="ig" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ Register Src="~/NotLoggedIn/wucCaptcha.ascx" TagName="wucCaptcha" TagPrefix="uc1" %>

<asp:Content ContentPlaceHolderID="cphHead" runat="server">

	<script type="text/javascript">
		function focus(textElement)
		{
			var element = $(textElement);
		}
	</script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmSupport.aspx?selected=Resources&item=Contact Us"
		runat="server">Resources</asp:HyperLink>
	» Contact us
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Contact Us / Support</span>
	<br />
	<asp:MultiView ID="mvContact" ActiveViewIndex="0" runat="server">
		<asp:View ID="vwContact" runat="server">
			<form id="frmContact">
				<div style="text-align: left;">
				<table cellpadding="3">
					<tr>
						<td>
							<strong>
								<asp:Label ID="lblCompanyName" runat="server" Text="Paysafe"></asp:Label></strong><br/>
                                <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
							</td>
					</tr>
					<tr>
						<td>
							<strong>Phone:</strong>
							<asp:Label ID="lblPhone" runat="server" Text="888-851-7558"></asp:Label></td>
						<td>
						</td>
					</tr>
					<tr>
						<td>
							<strong>Customer Service:</strong> &nbsp; <span class="defaultmenu">
								<asp:HyperLink ID="lnkEmail" NavigateUrl="mailto:client.services@paysafe.com"
									runat="server">client.services@paysafe.com</asp:HyperLink></span></td>
					</tr>
					<tr>
						<td>
							<span><em>E-mail requests will receive a response within one business day.</em></span>
							<%--<div class="mps-field">
								<div class="mps-control-label">
									Nature of inquiry
								</div>
                               <%--Remove meritus related email for PXP-7378 by Anuj kumar-%>
								<div class="mps-control">
									<asp:DropDownList ID="ddlInquiry" runat="server">
										<asp:ListItem Text="Select One" Value="-1" />
										<asp:ListItem Text="Sales" Value="Irvine.sales@paysafe.com" />
										<asp:ListItem Text="Client Services" Value="irvine.techsupport@paysafe.com" />
									</asp:DropDownList>
									<asp:RequiredFieldValidator SetFocusOnError="true" runat="server" ErrorMessage="Select a nature of inquiry" 
									 Display="Dynamic" ControlToValidate="ddlInquiry" InitialValue="-1" />
								</div>
							</div>
							<div class="mps-field">
								<div class="mps-control-label">
									Full Name:</div>
								<div class="mps-control">
									<asp:TextBox ID="txtFullName" runat="server" />
									<asp:RequiredFieldValidator SetFocusOnError="true" ID="RequiredFieldValidator1" ErrorMessage="Full name is required"
										Display="Dynamic" ControlToValidate="txtFullName" runat="server" />
								</div>
							</div>
							<div class="mps-field">
								<div class="mps-control-label">
									Email:</div>
								<div class="mps-control">
									<asp:TextBox ID="txtEmail" runat="server" />
									<asp:RequiredFieldValidator SetFocusOnError="true" ID="RequiredFieldValidator2" ErrorMessage="Email is required"
										Display="Dynamic" ControlToValidate="txtEmail" runat="server" />
									<asp:RegularExpressionValidator SetFocusOnError="true" ID="RegularExpressionValidator1" ErrorMessage="Email format is incorrect"
										Display="Dynamic" ControlToValidate="txtEmail" ValidationExpression="([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)"
										runat="server" />
								</div>
							</div>
							<div class="mps-field">
								<div class="mps-control-label">
									Phone:
								</div>
								<div class="mps-control">
								<asp:TextBox ID="txtPhone" runat="server" />
									<asp:RequiredFieldValidator SetFocusOnError="true" ID="RequiredFieldValidator4" ErrorMessage="Phone number is required"
										Display="Dynamic" ControlToValidate="txtPhone" runat="server" />
									<asp:RegularExpressionValidator SetFocusOnError="true" ID="RegularExpressionValidator2" ErrorMessage="Phone number is incorrect"
										Display="Dynamic" ControlToValidate="txtPhone" ValidationExpression="(1\s*[-\/\.]?)?(\((\d{3})\)|(\d{3}))\s*([\s-./\\])?([0-9]*)([\s-./\\])?([0-9]*)"
										runat="server" />
								</div>
							</div>
							<div class="mps-field">
								<div class="mps-control-label">
									DBA:
								</div>
								<div class="mps-control">
									<asp:TextBox ID="txtDBA" runat="server" />
									<asp:RequiredFieldValidator SetFocusOnError="true" ID="RequiredFieldValidator3" ControlToValidate="txtDBA"
										ErrorMessage="DBA is required" Display="Dynamic" runat="server" />
								</div>
							</div>
							<div class="mps-field">
								<div class="mps-control-label">
									Business Type:</div>
								<div class="mps-control">
									<asp:DropDownList ID="ddlBusinessType" runat="server">
										<asp:ListItem Text="Retail" Value="0"></asp:ListItem>
										<asp:ListItem Text="E-Commerce" Value="1"></asp:ListItem>
										<asp:ListItem Text="MOTO" Value="2"></asp:ListItem>
									</asp:DropDownList></div>
							</div>
							<div class="mps-field">
								<div class="mps-control-label">
									Additional Comments:</div>
								<div class="mps-control">
									<asp:TextBox TextMode="MultiLine" ID="txtAdditionalComments" Height="150" Width="500"
										runat="server" /></div>
							</div>
							<div class="mps-field">
								<div class="mps-control-label">
									<uc1:wucCaptcha ID="wucCaptcha" runat="server" />
								</div>
							</div>
							<div class="mps-field">
								<asp:Button ID="btnSend" CssClass="button" Text="Send »" OnClick="btnSend_Click"
									runat="server" />
							</div>--%>
						</td>
					</tr>
				</table>
			</div> 
			</form>
		</asp:View>
		<asp:View ID="vwConfirm" runat="server">
			Thank you for your submission. We will contact you shortly. 
		</asp:View>
	</asp:MultiView>
</asp:Content>
