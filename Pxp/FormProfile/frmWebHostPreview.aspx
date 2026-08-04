<%@ Page Language="C#" AutoEventWireup="true" Theme=""
	Inherits="FormProfile_frmWebHostPreview" Codebehind="frmWebHostPreview.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title>WebHost Preview</title>
	<style>
body
{
	border: none;
	padding: 0;
	margin: 0;
}
#Body
{
	font-family: 'Century Gothic';
	text-align: center;
	font-size: 12pt
}
#Logo
{
	float: left;
}
#Summary
{
	float: right;
}
.Errors
{
	clear: both;
	color: Red;
}
.Item
{
	clear: both;
}
.Item .Control
{
}
.Item .Buttons
{
	text-align: center;
	padding-top: 20px;
}
#PaypalButton
{
	float: left;
}
#ContinueButton
{
	float: left;
}
.Clear
{
	clear: both;
}
select
{
	padding: 3px;
}	
		<asp:PlaceHolder id="phStyle" runat="server" />
	</style>
</head>
<body class="body">
	<form id="form1" runat="server">
		<div style="position: fixed; top: 0; left: 0;">
			<asp:Button Text="Refresh Preview" CausesValidation="false" runat="server" />
		</div>
		<div id="Body">
			<div id="InnerContent">
				<div id="Header">
					<div id="Logo">
						<asp:Image ID="imgLogo" ImageUrl="~/Logo.axd" runat="server" /></div>
					<div id="Summary">
						<span id="lblTitle" style="font-size: 12px;">ZID: 10979<br>
							<strong>FDR Test</strong><br>
							1901 E Alton Parkway<br>
							Santa Ana, CA 92705<br>
							(949) 788-1010</span></div>
				</div>
				<div class="Errors">
					<asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="error" />
				</div>
				<div class="Content">
					<asp:Panel runat="server" ID="pnlOrder">
						<div class="SectionHeader">
							<div class="SectionTitle">
								Order Information
							</div>
						</div>
					</asp:Panel>
					<div class="SectionBody">
						<div class="Item">
							<div class="Label">
								Reference Number:
							</div>
							<div class="Field">
								123456</asp:Label>
							</div>
						</div>
						<div class="Item">
							<div class="Label">
								Order Description:
							</div>
							<div class="Field">
								basketball</asp:Label>
							</div>
						</div>
						<div class="Item">
							<div class="Label">
								Total:
							</div>
							<div class="Field">
								US $1.00</asp:Label>
							</div>
						</div>
						<div class="Clear">
						</div>
					</div>
					<asp:Panel runat="server" ID="pnlNormal">
						<div class="SectionHeader">
							<div class="SectionTitle">
								Payment Information
							</div>
						</div>
						<div class="SectionBody">
							<div class="Item">
								<div class="ImageField">
									<asp:Image ID="Image3" runat="server" ImageUrl="~/images/Visa.gif" />
									<asp:Image ID="Image4" runat="server" ImageUrl="~/images/MC.gif" />
									<asp:Image ID="Image5" runat="server" ImageUrl="~/images/Amex.gif" />
									<asp:Image ID="Image6" runat="server" ImageUrl="~/images/Disc.gif" />
								</div>
							</div>
							<div class="Item">
								<div class="Label">
									Transaction Type:
								</div>
								<div class="Control">
									<asp:RadioButtonList RepeatDirection="Horizontal" runat="server">
										<asp:ListItem Text="PayPal" Value="" />
										<asp:ListItem Text="Credit Card" Value="" />
										<asp:ListItem Text="ACH Checking" Value="" />
										<asp:ListItem Text="ACH Savings" Value="" />
									</asp:RadioButtonList>
								</div>
							</div>
							<asp:Panel ID="pnlACH" runat="server">
								<div class="Item">
									<div class="Label">
										Routing Number:
									</div>
									<div class="Control">
										<asp:TextBox ID="RoutingNumber" runat="server" MaxLength="9" TabIndex="2"></asp:TextBox><asp:Image
											ID="Image7" runat="server" TabIndex="500" ImageUrl="~/images/Required2.gif" /><asp:RegularExpressionValidator
												ID="RegularExpressionValidator1" runat="server" ControlToValidate="RoutingNumber"
												Display="None" ErrorMessage="Invalid Bank Routing No" ValidationExpression="^(0[1-9]|1[0-2]|2[1-9]|3[0-2]|6[4-7])(\d{7})$"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
													ID="RequiredFieldValidator1" runat="server" ControlToValidate="RoutingNumber"
													Display="None" ErrorMessage="Please enter routing number"></asp:RequiredFieldValidator>&nbsp;
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										Account Number:
									</div>
									<div class="Control">
										<asp:TextBox ID="AccountNumber" runat="server" MaxLength="17" TabIndex="3"></asp:TextBox><asp:Image
											ID="Image12" runat="server" TabIndex="580" ImageUrl="~/images/Required2.gif" />
										<asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="AccountNumber"
											Display="None" ErrorMessage="Invalid Account No" ValidationExpression="^[*].*|\d+$"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
												ID="RequiredFieldValidator4" runat="server" ControlToValidate="AccountNumber"
												Display="None" ErrorMessage="Please enter account number"></asp:RequiredFieldValidator>&nbsp;
									</div>
								</div>
							</asp:Panel>
							<asp:Panel ID="pnlCC" runat="server">
								<div class="Item">
									<div class="Label">
										Credit Card Number:
									</div>
									<div class="Control">
										<asp:TextBox ID="CardNumber" runat="server" MaxLength="16" TabIndex="10"></asp:TextBox><asp:Image
											ID="Image2" runat="server" TabIndex="500" CssClass="requiredfield" ImageUrl="~/images/Required2.gif" />
										<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="CardNumber"
											Display="None" ErrorMessage="Please enter card number"></asp:RequiredFieldValidator>
										<asp:CustomValidator ID="CustomValidator1" runat="server" ControlToValidate="CardNumber"
											ErrorMessage="Please enter valid card number" ClientValidationFunction="card_check"
											Display="None"></asp:CustomValidator>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										Expiration Date:
									</div>
									<div class="Control">
										<asp:TextBox ID="CardExpDate" runat="server" MaxLength="4" TabIndex="20"></asp:TextBox><asp:Image
											ID="CardExpDateReqImg" runat="server" TabIndex="580" ImageUrl="~/images/Required2.gif" />(mmyy)
										<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="CardExpDate"
											Display="None" ErrorMessage="Please enter expiration date (mmyy)"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
												ID="RegularExpressionValidator3" runat="server" ControlToValidate="CardExpDate"
												Display="None" ErrorMessage="Invalid expiration date." ValidationExpression="^(0[1-9]|1[012])(\d{2})$"></asp:RegularExpressionValidator>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										CVV2:
									</div>
									<div class="Control">
										<asp:TextBox ID="CardCVV2" runat="server" MaxLength="4" TabIndex="30"></asp:TextBox>
										<asp:Image ID="CardCVV2ReqImg" runat="server" TabIndex="590" Visible="False" ImageUrl="~/images/Required2.gif" />
										(3-digit # on back)
										<asp:RequiredFieldValidator ID="CardCVV2RequiredVal" runat="server" ControlToValidate="CardCVV2"
											Display="None" Enabled="False" ErrorMessage="Please enter CVV2">
										</asp:RequiredFieldValidator>
										<asp:CustomValidator ID="CustomValidator2" runat="server" Display="None" ErrorMessage="Security code entered does not match" />
									</div>
								</div>
							</asp:Panel>
							<div class="Clear">
							</div>
						</div>
						<asp:Panel runat="server" ID="pnlBillingInfo">
							<div class="SectionHeader">
								<div class="SectionTitle">
									Billing Information
								</div>
							</div>
							<div class="SectionBody">
								<div class="Item">
									<div class="Label">
										<asp:Image ID="CustomerNameReqImg" runat="server" ImageUrl="~/images/Required2.gif"
											TabIndex="590" Visible="False" />Customer Name:
									</div>
									<div class="Control">
										<asp:TextBox ID="CustomerName" runat="server" MaxLength="50" TabIndex="40"></asp:TextBox><asp:RequiredFieldValidator
											ID="CustomerNameRequiredVal" runat="server" ControlToValidate="CustomerName"
											Display="None" ErrorMessage="Please enter name on card"></asp:RequiredFieldValidator>
										<asp:HiddenField runat="server" ID="CustomerID"></asp:HiddenField>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										<asp:Image ID="BillingAddressReqImg" runat="server" TabIndex="590" Visible="False"
											ImageUrl="~/images/Required2.gif" />Address:</div>
									<div class="Control">
										<asp:TextBox ID="BillingAddress" runat="server" MaxLength="50" TabIndex="50"></asp:TextBox>
										<asp:RequiredFieldValidator ID="BillingAddressRequiredVal" runat="server" ControlToValidate="BillingAddress"
											Display="None" ErrorMessage="Please enter billing address"></asp:RequiredFieldValidator></div>
								</div>
								<div class="Item">
									<div class="Label">
										City:
									</div>
									<div class="Control">
										<asp:TextBox ID="BillingCity" runat="server" MaxLength="50" TabIndex="60"></asp:TextBox>
										<asp:Image ID="BillingCityReqImg" runat="server" TabIndex="590" Visible="False" ImageUrl="~/images/Required2.gif" />
										<asp:RequiredFieldValidator ID="BillingCityRequiredVal" runat="server" ControlToValidate="BillingCity"
											Display="None" ErrorMessage="Please enter billing city"></asp:RequiredFieldValidator>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										State/Region:
									</div>
									<div class="Control">
										<asp:TextBox ID="BillingState" runat="server" MaxLength="25" TabIndex="70"></asp:TextBox><asp:Image
											ID="BillingStateReqImg" runat="server" TabIndex="590" Visible="False" ImageUrl="~/images/Required2.gif" />
										<asp:RequiredFieldValidator ID="BillingStateRequiredVal" runat="server" ControlToValidate="BillingState"
											Display="None" ErrorMessage="Please enter billing state"></asp:RequiredFieldValidator>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										Zip:
									</div>
									<div class="Control">
										<asp:TextBox ID="BillingZip" runat="server" MaxLength="10" TabIndex="80"></asp:TextBox>
										<asp:Image ID="BillingZipReqImg" runat="server" TabIndex="590" Visible="False" ImageUrl="~/images/Required2.gif" /><asp:RegularExpressionValidator
											ID="RegularExpressionValidator4" runat="server" ControlToValidate="BillingZip"
											Display="None" ErrorMessage="Please enter a valid zip code" ValidationExpression="[0-9a-zA-Z' ']{5,}"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
												ID="BillingZipRequireVal" runat="server" ControlToValidate="BillingZip" Display="None"
												Enabled="False" ErrorMessage="Please enter billing zip code."></asp:RequiredFieldValidator>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										Country:
									</div>
									<div class="Control">
										<asp:TextBox ID="BillingCountry" runat="server" MaxLength="50" TabIndex="90"></asp:TextBox><asp:Image
											ID="BillingCountryReqImg" runat="server" TabIndex="590" Visible="False" ImageUrl="~/images/Required2.gif" /><asp:RequiredFieldValidator
												ID="BillingCountryRequiredVal" runat="server" ControlToValidate="BillingCountry"
												Display="None" Enabled="False" ErrorMessage="Please enter billing country"></asp:RequiredFieldValidator>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										Phone:
									</div>
									<div class="Control">
										<asp:TextBox ID="BillingPhone" runat="server" MaxLength="25" TabIndex="110"></asp:TextBox>
										<asp:Image ID="BillingPhoneReqImg" runat="server" TabIndex="590" Visible="False"
											ImageUrl="~/images/Required2.gif" /><asp:RequiredFieldValidator ID="BillingPhoneRequiredVal"
												runat="server" ControlToValidate="BillingPhone" Display="None" Enabled="False"
												ErrorMessage="Please enter phone number"></asp:RequiredFieldValidator>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										Email:
									</div>
									<div class="Control">
										<asp:TextBox ID="BillingEmail" runat="server" MaxLength="50" TabIndex="100"></asp:TextBox><asp:Image
											ID="BillingEmailReqImg" runat="server" TabIndex="590" Visible="False" ImageUrl="~/images/Required2.gif" /><asp:RegularExpressionValidator
												ID="RegularExpressionValidator2" runat="server" ControlToValidate="BillingEmail"
												Display="None" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
													ID="BillingEmailRequiredVal" runat="server" ControlToValidate="BillingEmail"
													Display="None" Enabled="False" ErrorMessage="Please enter billing email"></asp:RequiredFieldValidator>
									</div>
								</div>
								<div class="Clear">
								</div>
							</div>
						</asp:Panel>
						<asp:Panel runat="server" ID="pnlShippingInfo">
							<div class="SectionHeader">
								<div class="SectionTitle">
									Shipping Information
								</div>
							</div>
							<div class="SectionBody">
								<div class="Item">
									<div class="Label">
										Shipping Address:</div>
									<div class="Control">
										<asp:TextBox ID="ShippingAddress" runat="server" MaxLength="50" TabIndex="50"></asp:TextBox></div>
								</div>
								<div class="Item">
									<div class="Label">
										Shipping City:
									</div>
									<div class="Control">
										<asp:TextBox ID="ShippingCity" runat="server" MaxLength="50" TabIndex="60"></asp:TextBox>
									</div>
								</div>
								<div class="Item">
									<div class="Label">
										State/Region:
									</div>
									<div class="Control">
										<asp:TextBox ID="ShippingState" runat="server" MaxLength="25" TabIndex="70"></asp:TextBox>
									</div>
									<div class="Item">
										<div class="Label">
											Shipping Zip:
										</div>
										<div class="Control">
											<asp:TextBox ID="ShippingZip" runat="server" MaxLength="10" TabIndex="80"></asp:TextBox>
										</div>
									</div>
									<div class="Item">
										<div class="Label">
											Country:
										</div>
										<div class="Control">
											<asp:TextBox ID="ShippingCountry" runat="server" MaxLength="50" TabIndex="90"></asp:TextBox>
										</div>
									</div>
								</div>
								<div class="Clear">
								</div>
							</div>
						</asp:Panel>
					</asp:Panel>
					<asp:Panel ID="pnlTC" runat="server" Visible="false">
						<div class="SectionHeader">
							<div class="SectionTitle">
								Terms and Conditions
							</div>
						</div>
						<div class="Item">
							<asp:Label ID="lblTC" runat="server" Text=""></asp:Label>
						</div>
						<div class="Item">
							<asp:CheckBox ID="chkIAgree" runat="server" Text="I Agree" />
						</div>
					</asp:Panel>
					<div class="Buttons">
						<input runat="server" type="hidden" id="ioBB" />
						<asp:Button ID="btnSubmit" CssClass="button" TabIndex="150" Text="Submit" runat="server" />
					</div>
				</div>
			</div>
		</div>
	</form>
</body>
</html>
