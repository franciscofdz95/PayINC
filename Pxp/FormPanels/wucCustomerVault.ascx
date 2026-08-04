<%@ Control Language="C#" AutoEventWireup="True" CodeBehind="wucCustomerVault.ascx.cs" Inherits="wucCustomerVault" %>
  
<script type='text/javascript' src="../js/bootstrap.min.js"></script>
<script type='text/javascript' src="../js/AUAccountHistoryPopover.js"></script>
<script type='text/javascript' src="../js/MPSAddressAutoComplete.js"></script>

<div class="pageheaderwul">
    Customer Information
        </div>

<asp:Panel runat="server" ID="pnlDetails" Style="padding-bottom: 20px;">

    <table>
            <tr>
                <td colspan="2">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="CustomerID" ValidationGroup="customer"
                        Display="Dynamic" ErrorMessage="Please enter customer ID"></asp:RequiredFieldValidator>
                </td>
                <td colspan="2">
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="CustomerName" ValidationGroup="customer"
                        Display="Dynamic" ErrorMessage="Please enter customer name"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">
                    <asp:Image ID="Image1" runat="server" SkinID="Required" />Customer ID:
                </td>
                <td>
                    <asp:TextBox ID="CustomerID" runat="server" MaxLength="50" Width="200px" TabIndex="10"></asp:TextBox>
                </td>
                <td class="lblEditInd2">
                    <asp:Image ID="Image2" runat="server" SkinID="Required" />Customer Name:
                </td>
                <td>
                    <asp:TextBox ID="CustomerName" runat="server" MaxLength="50" Width="200px" TabIndex="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">First Name:
                </td>
                <td>
                    <asp:TextBox ID="BillingFirstName" runat="server" MaxLength="50" Width="200px" TabIndex="30"></asp:TextBox>
                </td>
            <td class="lblEditInd2">Last Name:
                </td>
                <td>
                    <asp:TextBox ID="BillingLastName" runat="server" MaxLength="50" Width="200px" TabIndex="40"></asp:TextBox>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">Phone:
                </td>
                <td>
                    <asp:TextBox ID="BillingPhone" runat="server" MaxLength="25" Width="200px" TabIndex="50"></asp:TextBox>
                </td>
            <td class="lblEditInd2">Fax:
                </td>
                <td>
                    <asp:TextBox ID="BillingFax" runat="server" MaxLength="25" Width="200px" TabIndex="60"></asp:TextBox>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2" colspan="2">
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="BillingEmail" ValidationGroup="customer"
                        Display="Dynamic" ErrorMessage="Please enter a valid email" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                        Enabled="False"></asp:RegularExpressionValidator>
                    <asp:CustomValidator ID="CustomValidator3" runat="server" Display="Dynamic" Enabled="False" ValidationGroup="customer"
                        ErrorMessage="Please enter a valid email"></asp:CustomValidator>
                </td>
            <td class="lblEditInd2"></td>
            <td></td>
            </tr>
            <tr>
            <td class="lblEditInd2">Email:
                </td>
                <td>
                    <asp:TextBox ID="BillingEmail" runat="server" MaxLength="50" Width="200px" TabIndex="70"></asp:TextBox>
                </td>
            <td class="lblEditInd2"></td>
            <td></td>
            </tr>
        </table>
        <br />
    <div class="pageheaderwul">Billing Address</div>
    <table>
            <tr>
                <td colspan="4">
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="BillingZip" ValidationGroup="customer"
                        Display="Dynamic" ErrorMessage="Please enter valid zip code (No Dashes)" ValidationExpression="[0-9a-zA-Z' ']{5,}"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">Address:
                </td>
                <td>
                    <asp:TextBox ID="BillingAddress" runat="server" MaxLength="50" TabIndex="80" Width="200px"></asp:TextBox>
                </td>
            <td class="lblEditInd2">City:
                </td>
                <td>
                    <asp:TextBox ID="BillingCity" runat="server" MaxLength="50" TabIndex="90" Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">State:
                </td>
                <td>
                    <asp:TextBox ID="BillingState" runat="server" Width="200px" MaxLength="25" TabIndex="100"></asp:TextBox>
                </td>
            <td class="lblEditInd2">Zip:
                </td>
                <td>
                    <asp:TextBox ID="BillingZip" runat="server" Width="200px" MaxLength="25" TabIndex="102"></asp:TextBox>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">Country:
                </td>
                <td>
                    <asp:TextBox ID="BillingCountry" runat="server" Width="200px" MaxLength="25" TabIndex="104"></asp:TextBox>
                </td>
            <td class="lblEditInd2"></td>
            <td></td>
            </tr>
        </table>
        <br />
    <div class="pageheaderwul">Shipping Address</div>
    <table>
            <tr>
                <td colspan="4">
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="ShippingZip" ValidationGroup="customer"
                        Display="Dynamic" ErrorMessage="Please enter valid zip code (No Dashes)" ValidationExpression="[0-9a-zA-Z' ']{5,}"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">Same as Billing:
                </td>
                <td>
                    <asp:CheckBox ID="chkCopyBillingAddress" runat="server" AutoPostBack="True" OnCheckedChanged="chkCopyBillingAddress_CheckedChanged" />
                </td>
            <td class="lblEditInd2"></td>
            <td></td>
            </tr>
            <tr>
            <td class="lblEditInd2">Address:
                </td>
                <td>
                    <asp:TextBox ID="ShippingAddress" runat="server" MaxLength="50" TabIndex="106" Width="200px"></asp:TextBox>
                </td>
            <td class="lblEditInd2">City:
                </td>
                <td>
                    <asp:TextBox ID="ShippingCity" runat="server" MaxLength="50" TabIndex="108" Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">State:
                </td>
                <td>
                    <asp:TextBox ID="ShippingState" runat="server" Width="200px" MaxLength="25" TabIndex="110"></asp:TextBox>
                </td>
            <td class="lblEditInd2">Zip:
                </td>
                <td>
                    <asp:TextBox ID="ShippingZip" runat="server" Width="200px" MaxLength="25" TabIndex="112"></asp:TextBox>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">Country:
                </td>
                <td>
                    <asp:TextBox ID="ShippingCountry" runat="server" Width="200px" MaxLength="25" TabIndex="114"></asp:TextBox>
                </td>
            <td class="lblEditInd2"></td>
            <td></td>
            </tr>
        </table>
        <br />
    <div class="pageheaderwul">Bank Information</div>
    <table>
            <tr>
            <td class="lblEditInd2">Bank Name:
                </td>
                <td>
                    <asp:TextBox ID="BankName" runat="server" MaxLength="50" Width="200px" TabIndex="120"></asp:TextBox>
                </td>
            <td class="lblEditInd2">Name on Account:
                </td>
                <td>
                    <asp:TextBox ID="AccountName" runat="server" MaxLength="22" Width="200px" TabIndex="130"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEdit" colspan="2">
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="RoutingNumber" ValidationGroup="customer"
                        Display="Dynamic" ErrorMessage="Invalid Bank Routing No" ValidationExpression="^(0[1-9]|1[0-2]|2[1-9]|3[0-2]|6[4-7])(\d{7})$"></asp:RegularExpressionValidator>
                </td>
                <td colspan="2">
                    <asp:CustomValidator ID="CustomValidator2" runat="server" ClientValidationFunction="account_check" ValidationGroup="customer"
                        ControlToValidate="AccountNumber" Display="Dynamic" ErrorMessage="Invalid account number."></asp:CustomValidator>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">Routing Number:
                </td>
                <td>
                    <asp:TextBox ID="RoutingNumber" runat="server" MaxLength="9" Width="200px" TabIndex="140"></asp:TextBox>
                </td>
            <td class="lblEditInd2">Account Number:
                </td>
                <td>
                    <asp:TextBox ID="AccountNumber" runat="server" MaxLength="17" Width="200px" TabIndex="150"></asp:TextBox>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2">Account Type:
                </td>
                <td>
                    <asp:DropDownList ID="BankAccountType" runat="server" TabIndex="151" Width="205px">
                        <asp:ListItem Value="CK">Checking</asp:ListItem>
                        <asp:ListItem Value="SA">Savings</asp:ListItem>
                    </asp:DropDownList>
                </td>
            <td class="lblEditInd2" style="width: 130px"></td>
            <td></td>
            </tr>
        </table>
        <br />
    <div class="pageheaderwul">Credit Card Information</div>
    <table>
            <tr>
                <td class="lblEdit" colspan="2">
                    <asp:CustomValidator ID="CustomValidator1" runat="server" ClientValidationFunction="card_check" ValidationGroup="customer"
                        ControlToValidate="CardNumber" Display="Dynamic" ErrorMessage="Invalid card number."></asp:CustomValidator>
                </td>
                <td colspan="2">
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="CardExpDate" ValidationGroup="customer"
                        Display="Dynamic" ErrorMessage="Invalid expiration date." ValidationExpression="^(0[1-9]|1[012])(\d{2})$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
            <td class="lblEditInd2" style="vertical-align: top">Card Number:
                </td>
                <td>
                <asp:TextBox ID="CardNumber" runat="server" MaxLength="16" Width="200px" TabIndex="160"></asp:TextBox><div style="text-align: right">
                    <asp:PlaceHolder ID="phCardHistory" Visible="false" runat="server">
                        <span id="mybuttonCV" class="tpopover" style="cursor: pointer; text-decoration: underline">Card History</span>
                    </asp:PlaceHolder>
                </div>


                </td>
            <td class="lblEditInd2" style="vertical-align: top">Card Exp. Date:
                </td>
                <td>
                    <asp:TextBox ID="CardExpDate" runat="server" Width="200px" TabIndex="170"></asp:TextBox><br />
                    (MMYY)
                </td>
            </tr>
        </table>

    </asp:Panel>

<asp:Panel runat="server" ID="pnlButtonRow" Visible="true" CssClass="buttonrow">
    <asp:Button ID="btnNew" CssClass="button" runat="server" Text="New" CausesValidation="False"
        OnClick="btnNew_Click" />
    <asp:Button ID="btnEdit" CssClass="button" runat="server" Text="Edit" CausesValidation="False"
        OnClick="btnEdit_Click" />
    <asp:Button ID="btnSave" CssClass="button" runat="server" Text="Save" Enabled="False" ValidationGroup="customer"
        OnClick="btnSave_Click" />
    <asp:Button ID="btnCancel" CssClass="button" runat="server" Text="Cancel" CausesValidation="False"
        Enabled="False" OnClick="btnCancel_Click" />
    <asp:Button ID="btnDelete" CssClass="button" runat="server" OnClientClick="return confirm('Are you sure you want to delete this customer?');"
        Text="Delete" OnClick="btnDelete_Click1" />
    <asp:Button ID="btnReActivate" CssClass="button" runat="server" Text="Re Activate" OnClick="btnReActivate_Click" Visible="false" OnClientClick="return confirm('Are you sure you want to Reactivate this customer?');" />
    <asp:Button ID="btnAddTrans" CssClass="button" runat="server" Text="Add Transaction" OnClick="btnAddTrans_Click" />
    

</asp:Panel>
<asp:HiddenField runat="server" ID="CardTokenID" />



    <script type="text/javascript">

        if ($("#ContentPlaceHolder1_BillingAddress").attr("readonly") != "readonly") {

            MPSAddressAutoComplete.init("#ContentPlaceHolder1_Customers1_BillingAddress",
                                    "#ContentPlaceHolder1_Customers1_BillingCity",
                                    "#ContentPlaceHolder1_Customers1_BillingState",
                                    "#ContentPlaceHolder1_Customers1_BillingZip",
                                    "#ContentPlaceHolder1_Customers1_BillingCountry");
        }


        if ($("#ContentPlaceHolder1_ShippingAddress").attr("readonly") != "readonly") {

            MPSAddressAutoComplete.init("#ContentPlaceHolder1_Customers1_ShippingAddress",
                                    "#ContentPlaceHolder1_Customers1_ShippingCity",
                                    "#ContentPlaceHolder1_Customers1_ShippingState",
                                    "#ContentPlaceHolder1_Customers1_ShippingZip",
                                    "#ContentPlaceHolder1_Customers1_ShippingCountry");
        }

    </script>
    <script type="text/javascript">

        var card_token_id = $("#<%= CardTokenID.ClientID %>").val();
    var merchant_id = <%= MerchantID %>;

        AUAccountHistoryPopover.init('#mybuttonCV', card_token_id, merchant_id);
        
</script>


