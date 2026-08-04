<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucTransactionPreset" Codebehind="wucTransactionPreset.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="wucCustomers.ascx" TagName="wucCustomers" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<script type="text/javascript">

 function ShowCustomerPicker(PanelName)
 {
    document.getElementById("ctl00_ContentPlaceHolder1_dlgCustomer_tmpl_lblPanel").value = PanelName;
    oWebDialogWindow3 = $find('ctl00_ContentPlaceHolder1_dlgCustomer');
    oWebDialogWindow3.set_windowState($IG.DialogWindowState.Normal); 
 }

 function CloseDialog(dialog)
 {
    oWebDialogWindow1 = $find(dialog);oWebDialogWindow1.set_windowState($IG.DialogWindowState.Hidden); 
 }

 function Field2Str(fieldvalue)
 {
    if (fieldvalue == null)
        return '';
    else
        return fieldvalue;
 }
 
</script>

<div style="text-align: left;">
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
        ShowSummary="False" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
                <div class="pageheader">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="left">
                                &nbsp;Select Customer</td>
                            <td align="right">
                                <asp:Image ID="Image12" runat="server" TabIndex="500" SkinID="Required" /><span class="requiredfieldtext">Required
                                    Field&nbsp;&nbsp;</span></td>
                        </tr>
                    </table>
                    <hr class="line" />
                </div>
                <table width="100%" border="0" cellpadding="0" cellspacing="2">
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            Customer ID:
                        </td>
                        <td>
                            <asp:Label ID="CustomerID" runat="server" TabIndex="10" Width="150px" Height="20px"
                                BackColor="Control" BorderColor="ControlText" Style="vertical-align: top;" BorderStyle="Outset"
                                BorderWidth="1px"></asp:Label>
                            &nbsp;<asp:Button CssClass="button" ID="btnLookupCustomer" runat="server" Text="Lookup Customer" CausesValidation="false"
                                OnClick="btnLookupCustomer_Click" TabIndex="20" />
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            Customer Name:</td>
                        <td>
                            <asp:Label ID="CustomerName" runat="server" TabIndex="30" Width="150px" Height="20px"
                                BackColor="Control" BorderColor="ControlText" Style="vertical-align: top;" BorderStyle="Outset"
                                BorderWidth="1px"></asp:Label>
                        </td>
                    </tr>
                </table>
                <br />
                <div class="pageheader">
                    &nbsp;Payment Information
                    <hr class="line" />
                </div>
                <table width="100%" border="0" cellpadding="0" cellspacing="2">
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            <asp:Image ID="Image1" runat="server" TabIndex="900" SkinID="Required" />
                            <a class="tooltip" href="#">Routing Number:<span style="width: 450px">Enter customer's
                                bank routing number<br />
                                <asp:Image ID="Image8" ImageUrl="~/Images/checkimage.gif" runat="server" /></span></a>&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="RoutingNumber" runat="server" MaxLength="9" TabIndex="40"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="RoutingNumber"
                                Display="Dynamic" ErrorMessage="Invalid Bank Routing No" ValidationExpression="^(0[1-9]|1[0-2]|2[1-9]|3[0-2]|6[4-7])(\d{7})$"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                    ID="RequiredFieldValidator1" runat="server" ControlToValidate="RoutingNumber"
                                    ErrorMessage="Please enter routing number" Display="Dynamic"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            <asp:Image ID="Image2" runat="server" TabIndex="900" SkinID="Required" />
                            <a class="tooltip" href="#">Account Number:<span style="width: 450px">Enter customer's
                                bank account number without space or hyphen<br />
                                <asp:Image ID="Image5" ImageUrl="~/Images/checkimage.gif" runat="server" /></span></a>
                        </td>
                        <td>
                            <asp:TextBox ID="AccountNumber" runat="server" MaxLength="17" TabIndex="50"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="AccountNumber"
                                Display="Dynamic" ErrorMessage="Invalid Account No" ValidationExpression="^[*].*|\d+$"></asp:RegularExpressionValidator>&nbsp;
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="AccountNumber"
                                ErrorMessage="Please enter account number" Display="Dynamic"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            <asp:Image ID="Image3" runat="server" SkinID="Required" TabIndex="900" />
                            <a class="tooltip" href="#">Name on Account:<span style="width: 450px"> Enter customer's
                                name on account<br />
                                <asp:Image ID="Image9" ImageUrl="~/Images/checkimage.gif" runat="server" /></span></a>
                        </td>
                        <td>
                            <asp:TextBox ID="AccountName" runat="server" MaxLength="22" TabIndex="60"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="AccountName"
                                ErrorMessage="Please enter Account name" Display="Dynamic"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            &nbsp;<asp:Image ID="imgNextProcessDateRequired" runat="server" SkinID="Required"
                                TabIndex="900" />
                            <asp:Label ID="lblNextProcessDate" runat="server" Text="Process Date:"></asp:Label></td>
                        <td>
                            <asp:TextBox ID="NextProcessDate" runat="server" Width="130px"></asp:TextBox>
                            <cc1:CalendarExtender ID="cetdCal" runat="server" Enabled="True" TargetControlID="NextProcessDate"
                                PopupButtonID="imgNextProcessDate">
                            </cc1:CalendarExtender>
                            <asp:ImageButton runat="Server" ID="imgNextProcessDate" ImageUrl="~/images/Calendar_scheduleHS.png"
                                AlternateText="Click to show calendar" CausesValidation="false" />
                            <a class="tooltip" href="#">
                                <asp:Image ID="imgNextProcessDateInfo" SkinID="Information" runat="server" TabIndex="900" /><span>Enter
                                    a date to process transaction (MM/dd/yyyy)</span></a><span style="color: #0000ff;
                                        text-decoration: underline"></span>
                            <asp:RangeValidator ID="valProcessDateValid" runat="server" ControlToValidate="NextProcessDate"
                                Display="Dynamic" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                                MinimumValue="1/1/2000" Type="Date"></asp:RangeValidator>
                            <asp:RequiredFieldValidator ID="valProcessDateReq" runat="server" ControlToValidate="NextProcessDate"
                                Display="Dynamic" ErrorMessage="Please enter Process Date."></asp:RequiredFieldValidator></td>
                    </tr>
                </table>
                <br />
                <div class="pageheader">
                    &nbsp;Order Information
                    <hr class="line" />
                </div>
                <table width="100%" border="0" cellpadding="0" cellspacing="2">
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            <asp:Image ID="imgAmountRequired" runat="server" SkinID="Required" TabIndex="900" />
                            <asp:Label ID="lblAmount" runat="server" Text="Amount:"></asp:Label></td>
                        <td>
                            <asp:TextBox ID="Amount" runat="server" MaxLength="50" TabIndex="80"></asp:TextBox>
                            <a class="tooltip" href="#">
                                <asp:Image ID="imgAmountInfo" SkinID="Information" runat="server" TabIndex="900" /><span>Enter
                                    payment amount (n.nn)</span></a>
                            <asp:RangeValidator ID="valAmountValid" runat="server" ControlToValidate="Amount"
                                Display="Dynamic" ErrorMessage="Amount must be between 0.01 and 99999" MaximumValue="99999"
                                MinimumValue=".01" Type="Currency"></asp:RangeValidator><asp:RequiredFieldValidator
                                    ID="valAmountReq" runat="server" ControlToValidate="Amount" ErrorMessage="Please enter an amount"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            <a class="tooltip" href="#">Reference Number:<span>Enter unique reference number (Invoice
                                #, Order #, TransID)</span></a>
                        </td>
                        <td>
                            <asp:TextBox ID="ReferenceNumber" runat="server" MaxLength="50" TabIndex="80"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            <asp:Image ID="Image6" runat="server" SkinID="Required" TabIndex="900" />
                            <a class="tooltip" href="#">Description:<span>Purpose of transactions (shoes, membership,
                                phone bill)</span></a>&nbsp;
                        </td>
                        <td>
                            <asp:TextBox ID="Description" runat="server" MaxLength="10" TabIndex="100"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="Description"
                                ErrorMessage="Please enter a description" Display="Dynamic"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 295px" class="lblEdit">
                            <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label></td>
                        <td>
                            <asp:TextBox ID="Email" runat="server" MaxLength="100" TabIndex="120"></asp:TextBox>
                            <a class="tooltip" href="#">
                                <asp:Image ID="imgEmailInfo" SkinID="Information" runat="server" TabIndex="900" /><span>Enter
                                    customer's email address</span></a>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="Email"
                                Display="Dynamic" ErrorMessage="Please enter a valid email address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit" style="width: 295px; height: 25px;">
                            <asp:Label ID="lblSendEmail" runat="server" Text="Send Email:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:CheckBox ID="SendEmail" runat="server" TabIndex="130" /></td>
                    </tr>
                </table>
            </asp:Panel>
            <br />
            <span class="rednotes">Note: ACH orders can only be accepted for United States banks.
                Orders drawn on accounts with non-US banks will be rejected. ACH cutoff time is
                at 01:00PM (PST). Any orders created after this time may be processed the same day
                or the following day.</span>
            <br />
             <ig:WebDialogWindow ID="WebDialogWindow1" runat="server" Height="375px" Width="625px"
                WindowState="Hidden">
                <ContentPane>
                    <Template>
                        <uc2:wucCustomers ID="WucCustomers1" runat="server" />
                    </Template>
                </ContentPane>
                <Header CaptionText="Customers">
                </Header>
            </ig:WebDialogWindow>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
