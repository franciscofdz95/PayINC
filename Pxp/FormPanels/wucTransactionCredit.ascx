<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucTransactionCredit" Codebehind="wucTransactionCredit.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="wucCustomers.ascx" TagName="wucCustomers" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<script type="text/javascript">
    
    function card_check(sender, args)
    {
        /* based on http://www.beachnet.com/~hstiles/cardtype.html */
        var CardNumber = args.Value;
       
        if (! isNum(CardNumber)) 
        {
                args.IsValid =false;
                return;
        }
        
        var no_digit = CardNumber.length;
        var oddoeven = no_digit & 1;
        var sum = 0;
        
        for (var count = 0; count < no_digit; count++) 
        {
            var digit = parseInt(CardNumber.charAt(count));
            if (!((count & 1) ^ oddoeven)) 
            {
                digit *= 2;
                if (digit > 9)
                digit -= 9;
            }
            sum += digit;
        }
        
        if (sum % 10 != 0)
        {
             args.IsValid =false;
             return;
        }
        
        args.IsValid =true;
    }
   
   
    function isNum(argvalue) 
    {
        argvalue = argvalue.toString();

        if (argvalue.length == 0)
            return false;

        for (var n = 0; n < argvalue.length; n++)
            if (argvalue.substring(n, n+1) < "0" || argvalue.substring(n, n+1) > "9")
                return false;
                
        return true;
    }
 
</script>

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
    
 function ShowCustomer()
 {
    var grid = igtbl_getGridById('ctl00_ContentPlaceHolder1_dlgCustomer_tmpl_WucSelectCustomer1_grd');                              
    var row = grid.getActiveRow();    
    
    doc = document;
    var lbl = 'ctl00_ContentPlaceHolder1_' + document.getElementById("ctl00_ContentPlaceHolder1_dlgCustomer_tmpl_lblPanel").value;  
    
    if (doc.getElementById(lbl + '_CustomerID') != null)
        doc.getElementById(lbl + '_CustomerID').value = Field2Str(row.getCellFromKey('CustomerID').getValue());
      
    if (doc.getElementById(lbl + '_CustomerName') != null)
        doc.getElementById(lbl + '_CustomerName').value = Field2Str(row.getCellFromKey('CustomerName').getValue());

    if (doc.getElementById(lbl + '_AccountName') != null)
        doc.getElementById(lbl + '_AccountName').value = Field2Str(row.getCellFromKey('CustomerName').getValue());

    if (doc.getElementById(lbl + '_CardNumber') != null)
        doc.getElementById(lbl + '_CardNumber').value = Field2Str(row.getCellFromKey('CardNumberMask').getValue());

    if (doc.getElementById(lbl + '_CardExpDate') != null)
        doc.getElementById(lbl + '_CardExpDate').value = Field2Str(row.getCellFromKey('CardExpDate').getValue());

    if (doc.getElementById(lbl + '_RoutingNumber') != null)
        doc.getElementById(lbl + '_RoutingNumber').value = Field2Str(row.getCellFromKey('RoutingNumber').getValue());

    if (doc.getElementById(lbl + '_AccountNumber') != null)
        doc.getElementById(lbl + '_AccountNumber').value = Field2Str(row.getCellFromKey('AccountNumberMask').getValue());
    
    if (doc.getElementById(lbl + '_BillingFirstName') != null)
        doc.getElementById(lbl + '_BillingFirstName').value = Field2Str(row.getCellFromKey('BillingFirstName').getValue());
        
    if (doc.getElementById(lbl + '_BillingLastName') != null)
        doc.getElementById(lbl + '_BillingLastName').value = Field2Str(row.getCellFromKey('BillingLastName').getValue());

    if (doc.getElementById(lbl + '_BillingAddress') != null)
        doc.getElementById(lbl + '_BillingAddress').value = Field2Str(row.getCellFromKey('BillingAddress').getValue());

    if (doc.getElementById(lbl + '_BillingCity') != null)
        doc.getElementById(lbl + '_BillingCity').value = Field2Str(row.getCellFromKey('BillingCity').getValue());

    if (doc.getElementById(lbl + '_BillingState') != null)
        doc.getElementById(lbl + '_BillingState').value = Field2Str(row.getCellFromKey('BillingState').getValue());
    
    if (doc.getElementById(lbl + '_BillingZip') != null)
        doc.getElementById(lbl + '_BillingZip').value = Field2Str(row.getCellFromKey('BillingZip').getValue());
        
    if (doc.getElementById(lbl + '_BillingCountry') != null)
        doc.getElementById(lbl + '_BillingCountry').value = Field2Str(row.getCellFromKey('BillingCountry').getValue());

    if (doc.getElementById(lbl + '_BillingPhone') != null)
        doc.getElementById(lbl + '_BillingPhone').value = Field2Str(row.getCellFromKey('BillingPhone').getValue());

    if (doc.getElementById(lbl + '_BillingFax') != null)
        doc.getElementById(lbl + '_BillingFax').value = Field2Str(row.getCellFromKey('BillingFax').getValue());

    if (doc.getElementById(lbl + '_BillingEmail') != null)
        doc.getElementById(lbl + '_BillingEmail').value = Field2Str(row.getCellFromKey('BillingEmail').getValue());

    CloseDialog('ctl00_ContentPlaceHolder1_dlgCustomer');
 }
 
</script>

<link rel="stylesheet" href="../css/smoothness/jquery-ui.1.12.1.css" />
<script type="text/javascript" src="../scripts/ui/jquery.ui.core.js"></script>
<script type="text/javascript" src="../scripts/ui/jquery.ui.widget.js"></script>
<script type="text/javascript" src="../scripts/ui/jquery.ui.position.js"></script>
<script type="text/javascript" src="../scripts/ui/jquery.ui.menu.js"></script>
<script type="text/javascript" src="../scripts/ui/jquery.ui.autocomplete.js"></script>


<%--<link rel="stylesheet" href="../css/smoothness/jquery-ui-1.8.13.custom.css" />
<script type="text/javascript" src="../scripts/ui/jquery.ui.core.js"></script>
<script type="text/javascript" src="../scripts/ui/jquery.ui.widget.js"></script>
<script type="text/javascript" src="../scripts/ui/jquery.ui.position.js"></script>
<script type="text/javascript" src="../scripts/ui/jquery.ui.autocomplete.js"></script>--%>



<%= MAPPING %>
<asp:UpdatePanel ID="UpdatePanel2" runat="server">
    <ContentTemplate>
        <div style="text-align: left;">
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="False"
                ShowSummary="True" />
            <asp:Panel ID="pnlDetails" CssClass="highlight" runat="server" Height="" Width="">
                <br />
                <div class="pageheaderalt">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="left">
                                &nbsp;<a class="tooltipclean" href="#">SEARCH CUSTOMER:<span>Select a customer by typing
                                    in the name or clicking on Lookup Customer.</span></a>
                            </td>
                            <td align="right">
                                <asp:Image ID="Image6" runat="server" TabIndex="500" SkinID="Required" /><span class="requiredfieldtext">Required
                                    Field&nbsp;&nbsp;</span>
                            </td>
                        </tr>
                    </table>
                    <hr class="line" />
                </div>
                <table>
                    <tr>
                        <td class="lblEditInd">
                            <asp:Label runat="server" ID="lblSearch"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="SearchBox" CausesValidation="false" runat="server" TabIndex="3"></asp:TextBox>
                            <asp:HiddenField ID="hidCustomerID" Value="" runat="server" />
                            <asp:HiddenField ID="hidCustomerName" Value="" runat="server" />
                            &nbsp;<asp:Button ID="btnLookupCustomer" CssClass="button" runat="server" Text="Lookup Customer" CausesValidation="false"
                                OnClick="btnLookupCustomer_Click" TabIndex="4" />
                            <asp:HiddenField ID="TransID" runat="server" />
                            <asp:HiddenField ID="HiddenTrackData" runat="server" />
                            <asp:HiddenField ID="hidAjaxFlag" Value="0" runat="server" />
                        </td>
                    </tr>
                    <tr id="pnlC" runat="server" class="selectedcustomer">
                        <td class="scleft">
                            Selected Customer ID:</td>
                        <td class="scright">
                            <asp:Label ID="lblDisplayCustomerID" runat="server"></asp:Label><asp:LinkButton runat="server"
                                ID="lblRemove" Visible="false" CausesValidation="false" OnClick="lblRemove_Click">(Remove)</asp:LinkButton>
                        </td>
                    </tr>
                </table>
                <br />
                <div class="pageheaderalt">
                    &nbsp;<a class="tooltipclean" href="#">PAYMENT INFORMATION:<span>Select the type of
                        transaction you would like to run.</span></a>
                    <hr class="line" />
                </div>
                <table>
                    <tr>
                        <td class="lblEditInd">
                            Transaction Type:
                        </td>
                        <td>
                            <asp:RadioButtonList ID="lstTransTypeID" runat="server" AutoPostBack="true" TabIndex="10"
                                OnSelectedIndexChanged="TransactionType_SelectedIndexChanged">
                            </asp:RadioButtonList></td>
                    </tr>
                </table>
                <asp:Panel ID="pnlACH" runat="server">
                    <table>
                        <tr>
                            <td class="lblEditInd">
                                <asp:Image ID="Image7" runat="server" TabIndex="500" SkinID="Required" />
                                <a class="tooltip" href="#" tabindex="1000">Routing Number:<span style="width: 450px">Enter
                                    customer's bank routing number<br />
                                    <asp:Image ID="Image9" ImageUrl="~/Images/checkimage.gif" runat="server" /></span></a>&nbsp;
                            </td>
                            <td>
                                <asp:TextBox ID="RoutingNumber" runat="server" MaxLength="9" TabIndex="11"></asp:TextBox><asp:RegularExpressionValidator
                                    ID="RegularExpressionValidator5" runat="server" ControlToValidate="RoutingNumber"
                                    Display="Dynamic" ErrorMessage="Invalid Bank Routing No" ValidationExpression="^(0[1-9]|1[0-2]|2[1-9]|3[0-2]|6[4-7])(\d{7})$"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                        ID="RequiredFieldValidator1" runat="server" ControlToValidate="RoutingNumber"
                                        Display="Dynamic" ErrorMessage="Please enter routing number"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd">
                                <asp:Image ID="Image12" runat="server" TabIndex="580" SkinID="Required" />
                                <a class="tooltip" href="#" tabindex="1000">Account Number:<span style="width: 450px">Enter
                                    customer's bank account number without space or hyphen<br />
                                    <asp:Image ID="Image8" ImageUrl="~/Images/checkimage.gif" runat="server" /></span></a></td>
                            <td>
                                <asp:TextBox ID="AccountNumber" runat="server" MaxLength="17" TabIndex="12"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="AccountNumber"
                                    Display="Dynamic" ErrorMessage="Invalid Account No" ValidationExpression="^[*].*|\d+$"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                        ID="RequiredFieldValidator4" runat="server" ControlToValidate="AccountNumber"
                                        Display="Dynamic" ErrorMessage="Please enter account number"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr style="color: #000000">
                            <td class="lblEditInd">
                                <asp:Image ID="Image13" runat="server" SkinID="Required" TabIndex="590" ImageUrl="~/images/Required2.gif" />
                                <a class="tooltip" href="#" tabindex="1000">Description:<span>Purpose of transactions
                                    (shoes, membership, phone bill)</span></a></td>
                            <td>
                                <asp:TextBox ID="Description" runat="server" MaxLength="10" TabIndex="13"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="Description"
                                    Display="Dynamic" ErrorMessage="Please enter a description"></asp:RequiredFieldValidator></td>
                        </tr>
                        <tr style="color: #000000">
                            <td class="lblEdit">
                                <asp:Image ID="imgNextProcessDateRequired" runat="server" SkinID="Required" TabIndex="900" />
                                <a class="tooltip" href="#" tabindex="1000">Process Date:<span>Enter a date to process
                                    transaction (mm/dd/yyyy)</span></a></td>
                            <td>
                                <asp:TextBox ID="NextProcessDate" runat="server" Width="130px" TabIndex="14"></asp:TextBox>
                                <cc1:CalendarExtender ID="cetdCal" runat="server" Enabled="True" PopupButtonID="imgNextProcessDate"
                                    TargetControlID="NextProcessDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgNextProcessDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                <asp:RangeValidator ID="valProcessDateValid" runat="server" ControlToValidate="NextProcessDate"
                                    Display="Dynamic" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                                    MinimumValue="1/1/2000" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="valProcessDateReq" runat="server" ControlToValidate="NextProcessDate"
                                    Display="Dynamic" ErrorMessage="Please enter Process Date."></asp:RequiredFieldValidator></td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="pnlCC" runat="server">
                    <table width="100%" border="0" cellpadding="0" cellspacing="2">
                        <tr>
                            <td class="lblEditInd">
                            </td>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0">
                                    <tr>
                                        <td>
                                            <asp:Image ID="imgVisa" runat="server" ImageUrl="~/images/Visa.png" />
                                            <asp:Image ID="imgMC" runat="server" ImageUrl="~/images/MC.png" />
                                            <asp:Image ID="imgAmex" runat="server" ImageUrl="~/images/Amex.png" />
                                            <asp:Image ID="imgDisc" runat="server" ImageUrl="~/images/Disc.png" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd">
                                <asp:Image ID="Image2" runat="server" SkinID="Required" TabIndex="570" />
                                <a class="tooltip" href="#" tabindex="1000">Card Number:<span>Enter MasterCard or Visa
                                    card number without space or hyphen</span></a>
                            </td>
                            <td>
                                <asp:TextBox ID="CardNumber" runat="server" MaxLength="16" TabIndex="20"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="CardNumber"
                                    Display="Dynamic" ErrorMessage="Please enter card number"></asp:RequiredFieldValidator></td>
                        </tr>
                        <tr>
                            <td class="lblEditInd">
                                <asp:Image ID="CardExpDateReqImg" runat="server" SkinID="Required" TabIndex="580" />
                                <a class="tooltip" href="#" tabindex="1000">Expiration Date (mmyy): <span>Enter card
                                    expiration date (mmyy)</span></a></td>
                            <td>
                                <asp:TextBox ID="CardExpDate" runat="server" MaxLength="4" TabIndex="30"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="CardExpDate"
                                    Display="Dynamic" ErrorMessage="Please enter expiration date (mmyy)"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                        ID="RegularExpressionValidator3" runat="server" ControlToValidate="CardExpDate"
                                        Display="Dynamic" ErrorMessage="Invalid expiration date." ValidationExpression="^(0[1-9]|1[012])(\d{2})$"></asp:RegularExpressionValidator></td>
                        </tr>
                        <tr style="color: #000000" id="pnlCardCVV2" runat="server">
                            <td class="lblEditInd">
                                <asp:Image ID="CardCVV2ReqImg" runat="server" SkinID="Required" TabIndex="590" Visible="False" />
                                <a class="tooltip" href="#" tabindex="1000">Card Verification #: <span>3 digits on back
                                    of VISA/MC/Discover | 4 digits for AMEX</span></a></td>
                            <td>
                                <asp:TextBox ID="CardCVV2" runat="server" MaxLength="4" TabIndex="40"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="CardCVV2RequiredVal" runat="server" ControlToValidate="CardCVV2"
                                    Display="Dynamic" Enabled="False" ErrorMessage="Please enter CVV2"></asp:RequiredFieldValidator></td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:HiddenField ID="hidCardNumber" runat="server" />
                <asp:HiddenField ID="hidCardExpDate" runat="server" />
                <asp:HiddenField ID="hidRoutingNumber" runat="server" />
                <asp:HiddenField ID="hidAccountNumber" runat="server" />
                <div class="pageheaderalt">
                    &nbsp;<a class="tooltipclean" href="#">ORDER INFORMATION:<span>Enter the details of
                        your transaction.</span></a>
                    <hr class="line" />
                </div>
                <table width="100%" border="0" cellpadding="0" cellspacing="2">
                    <tr>
                        <td class="lblEditInd">
                            <asp:Image ID="Image5" runat="server" SkinID="Required" TabIndex="590" />
                            <a class="tooltip" href="#" tabindex="1000">Amount:<span>Enter amount (n.nn)</span></a>
                        </td>
                        <td>
                            <asp:TextBox ID="Amount" runat="server" MaxLength="50" TabIndex="50"></asp:TextBox>
                            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="Amount"
                                Display="Dynamic" ErrorMessage="Amount must be between 1.00 and 99999" MaximumValue="99999"
                                MinimumValue="1" Type="Currency"></asp:RangeValidator><asp:RequiredFieldValidator
                                    ID="RequiredFieldValidator5" runat="server" ControlToValidate="Amount" ErrorMessage="Please enter an amount"
                                    Display="Dynamic"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr style="color: #000000" id="pnlReferenceNumber" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="ReferenceNumberReqImg" runat="server" SkinID="Required" TabIndex="590" /><a
                                class="tooltip" href="#" tabindex="1000">Reference Number: <span>Enter unique reference
                                    number (Invoice #, TransID)</span></a></td>
                        <td>
                            <asp:TextBox ID="ReferenceNumber" runat="server" MaxLength="50" TabIndex="60"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="ReferenceNumberRequiredVal" runat="server" ControlToValidate="ReferenceNumber"
                                ErrorMessage="Please enter a reference number" Display="Dynamic"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr style="color: #000000" id="pnlProductDesc" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="ProductDescReqImg" runat="server" SkinID="Required" TabIndex="590" />Order
                            Description:</td>
                        <td>
                            <asp:TextBox ID="ProductDesc" runat="server" MaxLength="16" TabIndex="61"></asp:TextBox><asp:RequiredFieldValidator
                                ID="ProductDescRequiredVal" runat="server" ControlToValidate="ProductDesc" ErrorMessage="Please enter an order description"
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr style="color: #000000" id="pnlPurchaseCode" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="PurchaseCodeReqImg" runat="server" SkinID="Required" TabIndex="590" />PO
                            Number:</td>
                        <td>
                            <asp:TextBox ID="PurchaseCode" runat="server" MaxLength="50" TabIndex="62"></asp:TextBox><asp:RequiredFieldValidator
                                ID="PurchaseCodeRequiredVal" runat="server" ControlToValidate="PurchaseCode"
                                ErrorMessage="Please enter a PO Number" Display="Dynamic"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr style="color: #000000" id="pnlFreightAmount" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="FreightAmountReqImg" runat="server" SkinID="Required" TabIndex="590" />
                            <a class="tooltip" href="#" tabindex="1000">Shipping Amount:<span> This is for your
                                records. This value is already included in the Amount Field. </span></a>
                        </td>
                        <td>
                            <asp:TextBox ID="FreightAmount" runat="server" MaxLength="50" TabIndex="63"></asp:TextBox>
                            <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="FreightAmount"
                                Display="Dynamic" ErrorMessage="Freight amount must be between 1.00 and 99999"
                                MaximumValue="99999" MinimumValue="0" Type="Currency"></asp:RangeValidator><asp:RequiredFieldValidator
                                    ID="FreightAmountRequiredVal" runat="server" ControlToValidate="FreightAmount"
                                    ErrorMessage="Please enter a ship amount" Display="Dynamic"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr style="color: #000000" id="pnlTaxAmount" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="TaxAmountReqImg" runat="server" SkinID="Required" TabIndex="590" />
                            <a class="tooltip" href="#" tabindex="1000">Tax Amount:<span> This is for your records.
                                This value is already included in the Amount Field.</span></a>
                        </td>
                        <td>
                            <asp:TextBox ID="TaxAmount" runat="server" MaxLength="50" TabIndex="64"></asp:TextBox>
                            <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="TaxAmount"
                                Display="Dynamic" ErrorMessage="Tax amount must be between 1.00 and 99999" MaximumValue="99999"
                                MinimumValue="0" Type="Currency"></asp:RangeValidator><asp:RequiredFieldValidator
                                    ID="TaxAmountRequiredVal" runat="server" ControlToValidate="TaxAmount" ErrorMessage="Please enter a tax amount"
                                    Display="Dynamic"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr style="color: #000000" id="pnlchkTaxIndicator" runat="server">
                        <td class="lblEditInd">
                            Tax Exempt:</td>
                        <td>
                            <asp:CheckBox ID="chkTaxIndicator" runat="server" TabIndex="65" /></td>
                    </tr>
                </table>
                <div class="pageheaderalt">
                    &nbsp;<a class="tooltipclean" href="#">BILLING INFORMATION:<span>Enter in the cardholder's
                        data for this transaction.</span></a>
                    <hr class="line" />
                </div>
                <table width="100%" border="0" cellpadding="0" cellspacing="2">
                    <tr id="pnlCustomerName" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="CustomerNameReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="true" />Customer Name:</td>
                        <td>
                            <asp:TextBox ID="CustomerName" runat="server" MaxLength="50" TabIndex="80"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomerNameRequiredVal" runat="server" ControlToValidate="CustomerName"
                                Display="Dynamic" Enabled="true" ErrorMessage="Please enter name on card"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlBillingFirstName" runat="server">
                        <td class="lblEditInd">
                            First Name:</td>
                        <td>
                            <asp:TextBox ID="BillingFirstName" runat="server" MaxLength="50" TabIndex="90"></asp:TextBox></td>
                    </tr>
                    <tr id="pnlBillingLastName" runat="server">
                        <td class="lblEditInd">
                            Last Name:</td>
                        <td>
                            <asp:TextBox ID="BillingLastName" runat="server" MaxLength="50" TabIndex="100"></asp:TextBox></td>
                    </tr>
                    <tr id="pnlBillingAddress" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="BillingAddressReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" />Address:</td>
                        <td>
                            <asp:TextBox ID="BillingAddress" runat="server" MaxLength="50" TabIndex="110"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="BillingAddressRequiredVal" runat="server" ControlToValidate="BillingAddress"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter billing address"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlBillingCity" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="BillingCityReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" />City:</td>
                        <td>
                            <asp:TextBox ID="BillingCity" runat="server" MaxLength="50" TabIndex="120"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="BillingCityRequiredVal" runat="server" ControlToValidate="BillingCity"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter billing city"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlBillingState" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="BillingStateReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" />State:</td>
                        <td>
                            <asp:TextBox ID="BillingState" runat="server" MaxLength="25" TabIndex="130"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="BillingStateRequiredVal" runat="server" ControlToValidate="BillingState"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter billing state"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlBillingZip" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="BillingZipReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" />Zip Code:</td>
                        <td>
                            <asp:TextBox ID="BillingZip" runat="server" MaxLength="10" TabIndex="135"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="BillingZip"
                                Display="Dynamic" ErrorMessage="Please enter valid zip code (No Dashes)" ValidationExpression="[0-9a-zA-Z' ']{5,}"></asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="BillingZipRequireVal" runat="server" ControlToValidate="BillingZip"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter billing zip code."></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlBillingCountry" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="BillingCountryReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" />Country:</td>
                        <td>
                            <asp:TextBox ID="BillingCountry" runat="server" MaxLength="3" TabIndex="140"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="BillingCountryRequiredVal" runat="server" ControlToValidate="BillingCountry"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter billing country"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlBillingPhone" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="BillingPhoneReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" />Phone:</td>
                        <td>
                            <asp:TextBox ID="BillingPhone" runat="server" MaxLength="25" TabIndex="150"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="BillingPhoneRequiredVal" runat="server" ControlToValidate="BillingPhone"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter phone number"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlBillingFax" runat="server">
                        <td class="lblEditInd">
                            Fax:</td>
                        <td>
                            <asp:TextBox ID="BillingFax" runat="server" MaxLength="25" TabIndex="160"></asp:TextBox></td>
                    </tr>
                    <tr id="pnlBillingEmail" runat="server">
                        <td class="lblEditInd">
                            <asp:Image ID="BillingEmailReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" />Email:</td>
                        <td>
                            <asp:TextBox ID="BillingEmail" runat="server" MaxLength="50" TabIndex="170"></asp:TextBox>
                            <%--   <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="BillingEmail"
                                Display="Dynamic" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                Enabled="False"></asp:RegularExpressionValidator>
                         --%>
                            <asp:CustomValidator ID="cvBillingEmail" runat="server" ControlToValidate="BillingEmail"
                                Display="static" ErrorMessage="" OnServerValidate="EmailValidation"></asp:CustomValidator>
                            <asp:RequiredFieldValidator ID="BillingEmailRequiredVal" runat="server" ControlToValidate="BillingEmail"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter billing email"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlSendEmail" runat="server">
                        <td class="lblEditInd" style="height: 25px;">
                            <asp:Label ID="lblSendEmail" runat="server" Text="Send Email:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:CheckBox ID="SendEmail" runat="server" TabIndex="171" /></td>
                    </tr>
                    <tr id="pnlCustomInfo1" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo1ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo1" runat="server" Text="Custom Field 1:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo1" runat="server" MaxLength="255" TabIndex="180"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo1RequiredVal" runat="server" ControlToValidate="CustomInfo1"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 1"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo2" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo2ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo2" runat="server" Text="Custom Field 2:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo2" runat="server" MaxLength="255" TabIndex="190"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo2RequiredVal" runat="server" ControlToValidate="CustomInfo2"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 2"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo3" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo3ReqImg" runat="server" SkinID="Required" TabIndex="200"
                                Visible="False" /><asp:Label ID="lblCustomInfo3" runat="server" Text="Custom Field 3:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo3" runat="server" MaxLength="255" TabIndex="200"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo3RequiredVal" runat="server" ControlToValidate="CustomInfo3"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 3"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo4" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo4ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo4" runat="server" Text="Custom Field 4:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo4" runat="server" MaxLength="255" TabIndex="210"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo4RequiredVal" runat="server" ControlToValidate="CustomInfo4"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 4"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo5" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo5ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo5" runat="server" Text="Custom Field 5:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo5" runat="server" MaxLength="255" TabIndex="220"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo5RequiredVal" runat="server" ControlToValidate="CustomInfo5"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 5"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo6" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo6ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo6" runat="server" Text="Custom Field 6:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo6" runat="server" MaxLength="255" TabIndex="230"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo6RequiredVal" runat="server" ControlToValidate="CustomInfo6"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 6"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo7" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo7ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo7" runat="server" Text="Custom Field 7:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo7" runat="server" MaxLength="255" TabIndex="240"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo7RequiredVal" runat="server" ControlToValidate="CustomInfo7"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 7"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo8" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo8ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo8" runat="server" Text="Custom Field 8:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo8" runat="server" MaxLength="255" TabIndex="250"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo8RequiredVal" runat="server" ControlToValidate="CustomInfo8"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 8"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo9" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo9ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo9" runat="server" Text="Custom Field 9:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo9" runat="server" MaxLength="255" TabIndex="260"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo9RequiredVal" runat="server" ControlToValidate="CustomInfo9"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 9"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo10" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo10ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo10" runat="server" Text="Custom Field 10:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo10" runat="server" MaxLength="255" TabIndex="270"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo10RequiredVal" runat="server" ControlToValidate="CustomInfo10"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 10"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo11" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo11ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo11" runat="server" Text="Custom Field 11:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo11" runat="server" MaxLength="255" TabIndex="280"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo11RequiredVal" runat="server" ControlToValidate="CustomInfo11"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 11"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo12" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo12ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo12" runat="server" Text="Custom Field 12:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo12" runat="server" MaxLength="255" TabIndex="300"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo12RequiredVal" runat="server" ControlToValidate="CustomInfo12"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 12"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo13" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo13ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo13" runat="server" Text="Custom Field 13:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo13" runat="server" MaxLength="255" TabIndex="310"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo13RequiredVal" runat="server" ControlToValidate="CustomInfo13"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 13"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo14" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo14ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo14" runat="server" Text="Custom Field 14:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo14" runat="server" MaxLength="255" TabIndex="320"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo14RequiredVal" runat="server" ControlToValidate="CustomInfo14"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 14"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo15" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo15ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo15" runat="server" Text="Custom Field 15:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo15" runat="server" MaxLength="255" TabIndex="330"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo15RequiredVal" runat="server" ControlToValidate="CustomInfo15"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 15"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo16" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo16ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo16" runat="server" Text="Custom Field 16:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo16" runat="server" MaxLength="255" TabIndex="340"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo16RequiredVal" runat="server" ControlToValidate="CustomInfo16"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 16"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo17" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo17ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo17" runat="server" Text="Custom Field 17:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo17" runat="server" MaxLength="255" TabIndex="350"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo17RequiredVal" runat="server" ControlToValidate="CustomInfo17"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 17"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo18" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo18ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo18" runat="server" Text="Custom Field 18:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo18" runat="server" MaxLength="255" TabIndex="360"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo18RequiredVal" runat="server" ControlToValidate="CustomInfo18"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 18"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo19" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo19ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo19" runat="server" Text="Custom Field 19:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo19" runat="server" MaxLength="255" TabIndex="370"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo19RequiredVal" runat="server" ControlToValidate="CustomInfo19"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 19"></asp:RequiredFieldValidator></td>
                    </tr>
                    <tr id="pnlCustomInfo20" runat="server">
                        <td class="lblEditInd" style="height: 25px">
                            <asp:Image ID="CustomInfo20ReqImg" runat="server" SkinID="Required" TabIndex="590"
                                Visible="False" /><asp:Label ID="lblCustomInfo20" runat="server" Text="Custom Field 20:"></asp:Label></td>
                        <td style="height: 25px">
                            <asp:TextBox ID="CustomInfo20" runat="server" MaxLength="255" TabIndex="380"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="CustomInfo20RequiredVal" runat="server" ControlToValidate="CustomInfo20"
                                Display="Dynamic" Enabled="False" ErrorMessage="Please enter Custom Field 20"></asp:RequiredFieldValidator></td>
                    </tr>
                </table>
                <asp:Panel ID="pnlShipping" runat="server">
                    <div class="pageheader">
                        &nbsp; <a class="tooltipclean" href="#">SHIPPING INFORMATION:<span>Enter in the shipping
                            information for this transaction</span></a>
                        <hr class="line" />
                    </div>
                    <div style="text-align: left">
                        <asp:CheckBox ID="SameAsBilling" runat="server" Text="Same as billing information"
                            TextAlign="Right" AutoPostBack="True" OnCheckedChanged="SameAsBilling_CheckedChanged"
                            Font-Bold="True" TabIndex="390" /></div>
                    <asp:Panel ID="pnlShippingInfo" runat="server" Height="" Width="">
                        <table border="0" cellpadding="0" cellspacing="2">
                            <tr>
                                <td class="lblEditInd">
                                    First Name:</td>
                                <td>
                                    <asp:TextBox ID="ShippingFirstName" runat="server" MaxLength="50" TabIndex="400"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd">
                                    Last Name:</td>
                                <td>
                                    <asp:TextBox ID="ShippingLastName" runat="server" MaxLength="50" TabIndex="420"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd">
                                    Address:</td>
                                <td>
                                    <asp:TextBox ID="ShippingAddress" runat="server" MaxLength="50" TabIndex="430"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd">
                                    City:</td>
                                <td>
                                    <asp:TextBox ID="ShippingCity" runat="server" MaxLength="25" TabIndex="440"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd">
                                    State:</td>
                                <td>
                                    <asp:TextBox ID="ShippingState" runat="server" MaxLength="2" TabIndex="450"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd">
                                    Zip Code:</td>
                                <td>
                                    <asp:TextBox ID="ShippingZip" runat="server" MaxLength="10" TabIndex="440"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="ShippingZip"
                                        Display="Dynamic" ErrorMessage="Please enter a valid zip code" ValidationExpression="\d{5}(-\d{4})?"></asp:RegularExpressionValidator></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd">
                                    Country:</td>
                                <td>
                                    <asp:TextBox ID="ShippingCountry" runat="server" MaxLength="3" TabIndex="460"></asp:TextBox></td>
                            </tr>
                        </table>
                    </asp:Panel>
                </asp:Panel>
            </asp:Panel>
        </div>
        <ig:WebDialogWindow ID="WebDialogWindow1" runat="server" Height="375px" Width="625px"
            WindowState="Hidden">
            <ContentPane>
                <Template>
                    <uc1:wucCustomers ID="WucCustomers1" runat="server" />
                </Template>
            </ContentPane>
            <Header CaptionText="Customers">
            </Header>
        </ig:WebDialogWindow>
        <br />
    </ContentTemplate>
</asp:UpdatePanel>

<script type="text/javascript">

        $(document).ready(function() {
            SetupAutoComplete();
            
        });
        
        function SetupAutoComplete() {
            /*alert('SetupAutoComplete Called');*/
            $(function() {
        	    
	            $( "#" + '<%=SearchBox.ClientID %>' ).autocomplete({
		            source: "../ajax/SearchCustomers.aspx",
		            minLength: 1,
		            select: function( event, ui ) {
        			   	    				
			            if( ui.item) {
        			    				            				    				        
			                FillForm( ui.item.id );
			            }
		            }
	            });
            });
        }

	   
	
	     function FillForm( pCustomerID ) 
	     {  
               
            // prepping our params
            var url = "../ajax/GetCustomer.aspx";
            // Send the data using post and put the results in a div
            $.post( url, {CustomerID: pCustomerID } ,
                function( data ) {
                    
                    var mymap = eval('(' + objMapping + ')');
                    
                    /* array of DatabaseFieldName:Value */
                    var myobj = eval('(' + data + ')');
                    
                    var objCount=0;
                    for(_obj in myobj) {
                        objCount++;
                    }
                  
                    //alert(objCount);
                    
                    if( objCount > 0 ) {
                    
                        /* NOTE: mymap is an array of DatabaseFieldName:ControlID */
                        
                        for( var key in myobj) {
                        
                            if( key == "CardNumber" ) 
                            {
                                $("#" + '<%= hidCardNumber.ClientID %>').val( myobj[key] );
                            } 
                            else if( key == "CardNumberMask" ) 
                            {
                                $("#" + '<%= CardNumber.ClientID %>').val( myobj[key] );
                            }
                            else if( key == "CardExpDate" ) 
                            {
                                $("#" + '<%= hidCardExpDate.ClientID %>').val( myobj[key] );
                                $("#" + '<%= CardExpDate.ClientID %>').val( myobj[key] );
                            } 
                            else if (key == "AccountNumber" ) 
                            {
                                $("#" + '<%= hidAccountNumber.ClientID %>').val( myobj[key] );
                            } 
                            else if (key == "AccountNumberMask" ) 
                            {
                                $("#" + '<%= AccountNumber.ClientID %>').val( myobj[key] );
                            } 
                            else if (key == "RoutingNumber" ) 
                            {
                                $("#" + '<%= hidRoutingNumber.ClientID %>').val( myobj[key] );
                                $("#" + '<%= RoutingNumber.ClientID %>').val( myobj[key] );
                            }
                            else if (key == "CustomerID" ) 
                            {
                                $("#" + '<%= hidCustomerID.ClientID %>').val( myobj[key] );
                                $("#" + '<%= lblDisplayCustomerID.ClientID %>').html(myobj[key]);
                            }
                            else if (key == "CustomerName" ) 
                            {
                                $("#" + '<%= hidCustomerName.ClientID %>').val( myobj[key] );
                            }
                            
                                
                            if( $("#" + mymap[key]).length > 0 ) {
                                $("#" + mymap[key]).val( myobj[key] );
                            } else {
                                //alert('could not find: ' + key);
                            }
                            
                        }
                        
                          // set our flag to one to let the serverside know we just populated. once server side
                        // reads this, it will set back to 0.
                        $("#" + '<%= hidAjaxFlag.ClientID %>').val( '1' );
                        
                        $('#' + '<%= pnlC.ClientID %>').css('visibility', 'visible');
                      
                        
                        /* 
                            NOTE: the transaction type radio box uses an update panel to show/hide the credit or ach screen.
                            .net will not render them both, only 1 at a time.
                            
                            therefore, if credit card panel is display, then setting the account number screen will not work.
                        */
                        
                    } else {
                        for( var x in mymap ) {
                            $("#" + mymap[x]).val( '' );
                        }
                    }
                }
            );
        }
       
</script>

