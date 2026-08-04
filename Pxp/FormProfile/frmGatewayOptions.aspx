<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true"
    Inherits="frmGatewayOptions" Title="Gateway Options" CodeBehind="frmGatewayOptions.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor"
    TagPrefix="pxp" %>
<%@ Register Src="../FormPanels/FraudXP/wucReviewSettings.ascx" TagName="wucReviewTrans"
    TagPrefix="rt1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<%@ Register Src="../FormPanels/GatewayPage/wucGatewayPageCHP.ascx" TagName="wucGatewayPageCHP" TagPrefix="uc2" %>
<%@ Register Src="../FormPanels/GatewayPage/wucGatewayPagePXP.ascx" TagName="wucGatewayPagePXP" TagPrefix="uc3" %>
<%@ Register Src="../FormPanels/GatewayPage/wucGatewayPageHPP.ascx" TagName="wucGatewayPageHPP" TagPrefix="uc4" %>
<%@ Register Src="../FormPanels/GatewayPage/wucGatewayPageMHP.ascx" TagName="wucGatewayPageMHP" TagPrefix="uc5" %>

<asp:Content ContentPlaceHolderID="cphHeader" runat="server">
    <script type="text/javascript">

        $(document).ready(function () {
            $(".ActiveRadioButtons input").on("click",function () {
                $(".ActiveRadioButtons input").prop("checked", false);

                $(this).prop("checked", true);
            });
        });

        function OpenPreview() {
            window.open("frmWebHostPreview.aspx", "WebHostPreview", "width: 860px, height: 800px, scrollbars=1");
        }
    </script>
    <link href="../css/jquery-theme.css" rel="Stylesheet" />
    <style type="text/css">
        .auto-style1 {
            height: 25px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <%--OnSelectedIndexChanged="WebTab1_SelectedIndexChanged"--%>
    
                        <uc1:wucMessage ID="WucMessage1" runat="server" />
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="Themes" />
                        <br />
    <ig:WebTab ID="WebTab1" TabOrientation="Horizontal"
        CssClasses-CssClass="ms-tabbed-interface" Width="100%" runat="server" SelectedIndex="3">
        <Tabs>
            <ig:ContentTabItem runat="server" Text="General">
                <Template>
                    <div class="dialog">
                        <div style="text-align: left;">
                            <asp:Panel ID="pnlSettings" runat="server" Height="" Width="">
                                <div class="pageheaderalt">
                                    &nbsp;<a class="tooltipclean" href="#">API CREDENTIALS:<span>Gateway information. </span>
                                    </a>
                                    <hr class="line" />
                                </div>
                                <asp:Panel ID="Panel2" runat="server" Height="" Width="" Style="padding-left: 5px;">
                                    <b>Note:</b><i>Your Merchant Key is required when integrating Payment XP through additional
                                        software or hardware based applications and is associated with your User Name.</i><br />
                                    <table border="0" cellpadding="2" cellspacing="5">
                                        <tr>
                                            <td style="width: 160px;">ID
                                            </td>
                                            <td>
                                                <asp:Label ID="ID" runat="server" />
                                            </td>
                                            <tr>
                                                <td class="auto-style1">Merchant Key
                                                </td>
                                                <td class="auto-style1">
                                                    <asp:Label ID="MerchantKey" runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td > <asp:Label ID="lblHPTokenText" Text="Hosted Payment Key" runat="server" Visible="false" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblHostedPaymentToken" runat="server" Visible="false" />
                                                </td>
                                            </tr>
                                        </tr>
                                    </table>
                                </asp:Panel>
                                <br />
                                <br />
                                <div class="pageheaderalt">
                                    &nbsp;<a class="tooltipclean" href="#">GATEWAY LOGO:<span>Upload a default logo that
                                        will appear on the hosted checkout pages and transaction receipts. </span></a>
                                    <hr class="line" />
                                </div>
                                <div style="padding-left: 5px;">
                                    <br />
                                    <div>
                                        <asp:Image ID="imgLogo" runat="server" ImageUrl="~/Logo.axd" />
                                        <br />
                                    </div>
                                    <div style="margin-top: 5px;">
                                        <b>Note:</b><i><asp:Label runat="server" EnableViewState="false" Text="Logo will be displayed on hosted payment pages and receipts."
                                            ID="lblLogoNote"></asp:Label></i>
                                        <br />
                                    </div>
                                    <br />
                                    <div>
                                        <asp:FileUpload ID="fuLogo" runat="server" Enabled="false" />&nbsp;<asp:Button runat="server"
                                            ID="btnUpload" OnClick="btnUpload_Click" Text="Upload" Enabled="false" />
                                    </div>
                                    <div>
                                        (.jpg, .jpeg, .gif. png) (Recommended size: 300 x 40)
                                    </div>
                                </div>
                                <br />
                                <br />
                                <div class="pageheaderalt">
                                    &nbsp; <a class="tooltipclean" href="#">GATEWAY MODE:<span>Gateway Mode. </span>
                                    </a>
                                    <hr class="line" />
                                </div>
                                <div style="padding-left: 5px;">
                                    <b>Note:</b><i>Change the mode of the gateway through this setting. All transactions
                                        on LIVE mode will be sent for authorization. All transactions on TEST mode will
                                        return a dummy approval and will not be settled or batched.</i><br />
                                    <br />
                                    <table border="0" cellpadding="2" cellspacing="5">
                                        <tr>
                                            <td>Mode:
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="GatewayModeUID" Width="100px">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <br />
                                <br />
                                <div class="pageheaderalt">
                                    &nbsp; <a class="tooltipclean" href="#">SETTLEMENT TIME:<span>Time when the settlement
                                        is done. </span></a>
                                    <hr class="line" />
                                </div>
                                <div style="padding-left: 5px;">
                                    <b>Note:</b><i>This setting will determine the time of day (PST) when all batches will
                                        close and be processed for settlement. Batches closed prior to 1:00 PM PST will
                                        have next day funding. Note: Funding does not occur on Weekends or Holidays.</i><br />
                                    <br />
                                    <table border="0" cellpadding="2" cellspacing="5">
                                        <tr>
                                            <td>Mode:
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="SettlementSchedule" runat="server" Width="100px">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <br />
                                <br />

                                <div class="pageheaderalt">
                                    &nbsp; <a class="tooltipclean" href="#">DEFAULT SEARCH FIELD:<span>Change the default
                                        search field in the Virtual Terminal here. </span></a>
                                    <hr class="line" />
                                </div>
                                <table border="0" cellpadding="2" cellspacing="5">
                                    <tr>
                                        <td style="width: 160px;">Select:
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="SearchField" runat="server">
                                                <asp:ListItem>CustomerID</asp:ListItem>
                                                <asp:ListItem>CustomerName</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <br />
                                <div class="pageheaderalt">
                                    &nbsp; <a class="tooltipclean" href="#">HOSTED PAYMENT PAGE:<span>Set various URL redirects
                                        from the Hosted Payment Page here. </span></a>
                                    <hr class="line" />
                                </div>
                                <table border="0" cellpadding="2" cellspacing="5">
                                    <tr>
                                        <td style="width: 160px;">Postback URL
                                        </td>
                                        <td>
                                            <asp:TextBox ID="URLPostback" runat="server" Width="400px" MaxLength="255"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="URLPostback"
                                                Display="Dynamic" ErrorMessage="Please enter a valid Postback URL." ValidationExpression="http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <br />
                                <div class="pageheaderalt">
                                    &nbsp; <a class="tooltipclean" href="#">TRANSACTION NOTIFICATION URL:<span>Enter the
                                        URL in which the payment gateway will send transaction response to. This feature
                                        is only availabe with recurring payments and hosted payment page.</span></a>
                                    <hr class="line" />
                                </div>
                                <table border="0" cellpadding="2" cellspacing="5">
                                    <tr>
                                        <td style="width: 160px;">Silent Post URL
                                        </td>
                                        <td>
                                            <asp:TextBox ID="URLSilentPost" runat="server" Width="400px" MaxLength="255"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="URLSilentPost"
                                                Display="Dynamic" ErrorMessage="Please enter a valid Silent Post URL." ValidationExpression="http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <br />
                                <rt1:wucReviewTrans ID="wucRTSettings" runat="server" />
                            </asp:Panel>
                            <br />
                            <asp:Panel ID="pnlCurrency" runat="server" Visible="false">
                                <div class="pageheaderalt">
                                    &nbsp; <a class="tooltipclean" href="#">CURRENCY:<span>add comment. </span></a>
                                    <hr class="line" />
                                </div>
                                <table border="0" cellpadding="2" cellspacing="5">
                                    <tr>
                                        <td>
                                            <asp:GridView ID="grdAuth" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
                                                Font-Names="verdana" Font-Size="X-Small" OnRowDataBound="grdAuth_RowDataBound">
                                                <PagerStyle CssClass="pgr" />
                                                <AlternatingRowStyle CssClass="alt" />
                                                <FooterStyle CssClass="footer" />
                                                <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                                                <Columns>
                                                    <asp:BoundField DataField="Code" HeaderText="Code"></asp:BoundField>
                                                    <asp:TemplateField HeaderText="Enable">
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkEnabled" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="RecordID" Visible="False" HeaderText="RecordID"></asp:BoundField>
                                                </Columns>
                                            </asp:GridView>



                                        </td>
                                    </tr>
                                </table>
                                <br />
                            </asp:Panel>
                            <div align="right">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Image ID="Image7" runat="server" SkinID="Required" Visible="False" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Label1" runat="server" Text="Required field" ForeColor="Red" Visible="False"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <asp:Panel ID="Panel1" runat="server" Height="" Width="">
                            <center>
                                <p>
                                    <asp:Button ID="btnEdit2" CssClass="button" runat="server" Text="Edit" CausesValidation="False"
                                        OnClick="btnEdit_Click" />
                                    &nbsp;
                                    <asp:Button ID="btnSave2" ValidationGroup="Themes" CssClass="buttondisabled" runat="server"
                                        Text="Save" Enabled="False" OnClick="btnSave_Click" />
                                    &nbsp;
                                    <asp:Button ID="btnCancel2" CssClass="buttondisabled" runat="server" Text="Cancel"
                                        CausesValidation="False" Enabled="False" OnClick="btnCancel_Click" />&nbsp;
                                    <asp:Button ID="btnReset2" CssClass="buttondisabled" runat="server" Text="Reset"
                                        CausesValidation="False" OnClick="btnReset_Click" Enabled="False" />
                                </p>
                            </center>
                        </asp:Panel>
                    </div>
                </Template>
            </ig:ContentTabItem>
            <ig:ContentTabItem runat="server" Text="Hosted Payment Page" Hidden="true">
                <Template>
                    <div class="dialog">
                        <div class="pageheaderalt">
                            &nbsp; <a class="tooltipclean" href="#">CURRENT THEME:<span> Currently loaded theme.</span></a>
                            <hr class="line" />
                        </div>
                        <div style="padding: 5px;">
                            <asp:PlaceHolder ID="phExtensionFailed" Visible="false" runat="server">
                                <div>
                                    <span style="color: Red;">The logo has an invalid extension and could not be uploaded.</span>
                                </div>
                            </asp:PlaceHolder>
                            <div style="margin-top: 10px; margin-bottom: 10px;">
                                Wondering how to customize the look of your page? It's easy !
                                <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Documents/CheatSheet.pdf" Target="_blank" runat="server">View this CSS properties guide</asp:HyperLink>
                            </div>
                            <asp:PlaceHolder ID="phThemeName" runat="server">Theme Name:<span style="padding-left: 20px;">
                                <asp:TextBox ID="txtThemeName" runat="server" /></span>&nbsp;
                              <%--  <asp:RequiredFieldValidator ValidationGroup="Themes" ID="rfvThemeName" Enabled="false"
                                    ControlToValidate="txtThemeName" ErrorMessage="Theme name is required" runat="server" />--%>
                            </asp:PlaceHolder>
                            <pxp:CSSEditor ID="cePage" IncludejQuery="false" AllowLogoUpload="false" OnExtensionFailed="cePage_ExtensionFailed"
                                OnLogoUploading="cePage_LogoUploading" OnLogoDeleted="cePage_LogoDeleted" runat="server" />
                            <div>
                                <asp:Button ID="btnPreview" CausesValidation="false" CssClass="Button" OnClick="btnPreview_Click"
                                    Text="Preview" runat="server" />&nbsp;
                                <asp:Button ID="btnActivateTheme" Text="Activate Theme" OnClick="btnActivateTheme_Click"
                                    runat="server" />
                            </div>
                        </div>
                        <div class="pageheaderalt" style="margin-top: 10px;">
                            &nbsp; <a class="tooltipclean" href="#">THEME HISTORY:<span> This is a list of saved
                                themes. </span></a>
                            <hr class="line" />
                        </div>
                        <div style="padding: 5px;">
                            <asp:GridView ID="gvThemes" CssClass="mGrid" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="false"
                                EmptyDataText="There are currently no themes" DataKeyNames="ThemeID" OnRowDataBound="gvThemes_RowDataBound"
                                OnSelectedIndexChanging="gvThemes_SelectedIndexChanging" runat="server">
                                <SelectedRowStyle BackColor="#fffacd" />
                                <Columns>
                                    <asp:CommandField ItemStyle-HorizontalAlign="Center" ButtonType="Link" SelectText="Select"
                                        ShowSelectButton="true" />
                                    <asp:BoundField HeaderText="Name" DataField="Name" />
                                    <asp:TemplateField HeaderText="Image Logo">
                                        <ItemTemplate>
                                            <asp:Image ID="imgLogo" ImageUrl="~/Images/attachment.png" runat="server" Visible="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <asp:Panel ID="pnlTools" runat="server" Height="" Width="">
                            <center>
                                <p>
                                    <asp:Button ID="btnAddTheme" CssClass="button" runat="server" Text="Add" CausesValidation="false"
                                        OnClick="btnAddTheme_Click" Visible="true" />&nbsp;
                                  <%--  <asp:Button ID="btnEditTheme" ValidationGroup="Themes" CssClass="buttondisabled"
                                        runat="server" Text="Edit" Enabled="False" OnClick="btnEditTheme_Click" />
                                    &nbsp;--%>
                                    <asp:Button ID="btnSave" ValidationGroup="Themes" CssClass="buttondisabled" runat="server"
                                        Text="Save" Enabled="False" OnClick="btnSave_Click" />
                                    &nbsp;
                                    <asp:Button ID="btnCancel" CssClass="buttondisabled" runat="server" Text="Cancel"
                                        CausesValidation="False" Enabled="False" OnClick="btnCancel_Click" />&nbsp;
                                    <asp:Button ID="btnReset" CssClass="buttondisabled" runat="server" Text="Reset" CausesValidation="False"
                                        OnClick="btnReset_Click" Enabled="False" />
                                </p>
                            </center>
                        </asp:Panel>
                    </div>
                </Template>
            </ig:ContentTabItem>
            <ig:ContentTabItem runat="server" Enabled="false" Hidden="true" Text="PayPal">
                <Template>
                    <%--paypal not enabled--%>
                    <asp:Panel runat="server" ID="pnlPayPalSignup">
                        <div class="pageheader">
                            &nbsp;PayPal Integration with PaymentXP
                            <hr class="line" />
                        </div>
                        <div style="text-align: left; padding: 20px; height: 800px;">
                            <p>
                                PaymentXP allows you to easily transact PayPal payments through a single connection
                                interface. This complements your other payment options and helps capture incremental
                                sales from customers who prefer to use PayPal when buying online.
                            </p>
                            Key Features
                            <ul>
                                <li>PayPal Express Checkout</li>
                                <li>Issue full/partial credits to a PayPal account</li>
                                <li>Multi-currency support (transaction and funding)</li>
                                <li>Implements via PaymentXP's WebHost interface — one connection for all payment types</li>
                                <li>Consolidated reporting and search with other payment types</li>
                                <li>PCI compliant implementation</li>
                            </ul>
                            Key Benefits
                            <ul>
                                <li>Capture incremental sales — engage customers that prefer PayPal</li>
                                <li>Easier to manage — one payment interface provides access to PayPal and other payment
                                    types</li>
                                <li>Streamlined reconciliation — consolidated reporting across payment types</li>
                                <li>One source for support</li>
                            </ul>
                            Integration Steps
                            <ol>
                                <li><a href="https://www.paypal.com/webapps/mpp/referral/paypal-express-checkout?&partner_id=ZX775ZTPCR6NW">Click Here to Sign-Up for PayPal Express Checkout</a>.
                                    <ul>
                                        <li>If you already have a PayPal Business Account, proceed to step 2</li>
                                    </ul>
                                </li>
                                <li>Grant permissions for PaymentXP to run transactions through your Paypal Account.
                                    <ul>
                                        <li>Once you click on "Enable Paypal", you'll need to click on the "Setup PayPal Permissions"
                                            button. This will redirect you to PayPal to finish the setup.</li>
                                        <li>NOTE: You must have a PayPal Confirmed Email address.</li>
                                    </ul>
                                </li>
                            </ol>
                            <br />
                            By clicking on the "Enable PayPal" button, you will be provisioning this PaymentXP
                            account with PayPal options. It does not automatically sign you up. You must still
                            follow the Integration steps to complete the PayPal Integration.
                            <br />
                            <br />
                            <div style="text-align: center">
                                <asp:Button runat="server" ID="btnEnablePayPal" Text="Enable PayPal" OnClick="btnEnablePayPal_Click" />
                            </div>
                        </div>
                    </asp:Panel>
                    <%--paypal enabled, and paypal already set up--%>
                    <asp:Panel runat="server" ID="pnlPayPal">
                        <div class="pageheader">
                            &nbsp;PayPal Permissions:
                            <hr class="line" />
                        </div>
                        <div style="padding: 10px; text-align: center;">
                            <asp:Label runat="server" ID="lblPayPalMessage"></asp:Label>
                        </div>
                        <table border="0" cellpadding="3" cellspacing="5">
                            <tr>
                                <td class="lblEditInd">If you would like to connect to a different PayPal Account, please update your permissions.
                                </td>
                                <td class="lblLeft">
                                    <asp:Button runat="server" ID="lbPayPalReg" Text="Setup PayPal Permissions" OnClick="lbPayPalReg_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td class="lblEditInd">If you would like to remove PayPal processing, you can cancel.
                                </td>
                                <td class="lblLeft">
                                    <asp:Button runat="server" ID="lbPayPalCancel" Text="Cancel PayPal Permissions" OnClick="lbPayPalCancel_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <%--paypal enabled, but not setup yet.--%>
                    <asp:Panel runat="server" ID="pnlPayPalSetup">
                        <div class="pageheader">
                            &nbsp;PayPal Permissions:
                            <hr class="line" />
                        </div>
                        <div style="padding: 10px; text-align: center;">
                            Please click the setup link to allow the Gateway to run PayPal transactions on your
                            behalf.<br />
                            The PayPal account that you use to setup permissions is the account that will be
                            deposited with transaction proceeds.
                        </div>
                        <table border="0" cellpadding="3" cellspacing="5">
                            <tr>
                                <td class="lblEditInd">Setup Permissions:
                                </td>
                                <td class="lblLeft">
                                    <asp:Button runat="server" ID="Button1" Text="Setup PayPal Permissions" OnClick="lbPayPalReg_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td class="lblEditInd">If you would like to remove PayPal processing.
                                </td>
                                <td class="lblLeft">
                                    <asp:Button runat="server" ID="Button2" Text="Cancel PayPal Permissions" OnClick="lbPayPalCancel_Click" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Template>
            </ig:ContentTabItem>
            <ig:ContentTabItem runat="server" Enabled="true" Hidden="false" Text="Field Settings">
                <Template>

                    <div class="dialog">

                        <div style="padding: 20px 0px;">
                            Select:
                        <asp:DropDownList AutoPostBack="true" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"
                            ID="ddlPages">
                            <asp:ListItem Value="1">Virtual Terminal</asp:ListItem>
                            <asp:ListItem Value="2">Customer Hosted Page</asp:ListItem>
                          <%--  <asp:ListItem Value="9">Mobile Hosted Page</asp:ListItem>--%>
                        </asp:DropDownList>

                        </div>


                        <asp:Panel runat="server" ID="pnlPXPPostSalePage">

                            <uc3:wucGatewayPagePXP ID="wucGatewayPagePXP1" runat="server" />

                        </asp:Panel>
                        <asp:Panel runat="server" ID="pnlCustomerHostedPage">

                            <uc2:wucGatewayPageCHP ID="wucGatewayPageCHP1" runat="server" />


                        </asp:Panel>

                        <asp:Panel runat="server" ID="pnlHostedPaymentPage">

                            <uc4:wucGatewayPageHPP ID="wucGatewayPageHPP1" runat="server" />

                        </asp:Panel>

                        <%-- Mobile Hosted Page --%>
                        <asp:Panel runat="server" ID="pnlMobileHostedPage">

                            <uc5:wucGatewayPageMHP ID="wucGatewayPageMHP1" runat="server" />

                        </asp:Panel>

                    </div>
                </Template>
            </ig:ContentTabItem>
        </Tabs>
        <AutoPostBackFlags SelectedIndexChanged="Off" />

        <CssClasses CssClass="ms-tabbed-interface"></CssClasses>
    </ig:WebTab>


    <%--	<div style="text-align: right;">
		<asp:HyperLink runat="server" ID="hypChangeLogs">View Change Logs</asp:HyperLink>
	</div>--%>
</asp:Content>
