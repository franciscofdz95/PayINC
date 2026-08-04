<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmRefundReversal" Title="RefundReversal" CodeBehind="frmRefundReversal.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
        <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text="Label"></asp:Label>
        <uc1:wucMessage ID="WucMessage1" runat="server" />
        <br />
        <div class="pageheader">
            &nbsp;<asp:Label ID="lblPaymentType" runat="server" Text="Void Credit Card"></asp:Label> Refund 
            <hr class="line" />
        </div>
        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td class="lblEdit" style="width: 300px;">
                    Trans ID:</td>
                <td>
                    <asp:TextBox ID="TransID" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Merchant Name:
                </td>
                <td>
                    <asp:TextBox ID="MerchantName" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Posted Date:</td>
                <td>
                    <asp:TextBox ID="PostedDate" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
                </td>
            </tr>
        </table>
        <br />
        <div class="pageheader">
            &nbsp; Payment/Authorization Information
            <hr class="line" />
        </div>
        <asp:Panel ID="pnlPayPal" runat="server">
            <table border="0" cellpadding="3" cellspacing="0" width="100%">
                <tr>
                    <td class="lblEdit" style="width: 300px;">
                        PayPal Account:</td>
                    <td>
                        <asp:TextBox ID="PayPalEmail" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>&nbsp;
                    </td>
                </tr>
                
            </table>
        </asp:Panel>
        
        <asp:Panel ID="pnlCC" runat="server">
            <table border="0" cellpadding="3" cellspacing="0" width="100%">
                <tr>
                    <td class="lblEdit" style="width: 300px;">
                        Card Number:</td>
                    <td>
                        <asp:TextBox ID="CardNumberMask" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>&nbsp;
                    </td>
                </tr>
                <tr>
                    <td class="lblEdit">
                        Expiration Date:</td>
                    <td>
                        <asp:TextBox ID="CardExpDateMMYY" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>&nbsp;
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <div class="pageheader">
            &nbsp; Order Information
            <hr class="line" />
        </div>
        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td class="lblEdit" style="width: 300px;">
                    Original Amount:
                </td>
                <td>
                    <asp:TextBox ID="txtOriginalAmount" runat="server" BackColor="Control" MaxLength="50"
                        ReadOnly="true" TabIndex="80" SkinID="ReadOnly"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd">
                    <a class="tooltip" href="#" tabindex="1000">Amount Already Refunded:<span>This is the amount
                        previously credited for this transaction</span></a></td>
                <td>
                    <asp:TextBox ID="TotalCreditAmount" runat="server" BackColor="Control" MaxLength="51"
                        ReadOnly="true" TabIndex="80" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    <a class="tooltip" href="#" tabindex="1000">Amount to refund:<span>Enter less than the
                        full amount to do a partial refund.</span></a></td>
                <td>
                    <asp:TextBox ID="Amount" runat="server" MaxLength="50" TabIndex="80" ReadOnly="true" SkinID="ReadOnly" ></asp:TextBox>
                    <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="Amount"
                        Display="Dynamic" ErrorMessage="Amount must be between 0.01 and 99999" MaximumValue="99999"
                        MinimumValue=".01" Type="Currency"></asp:RangeValidator><asp:RequiredFieldValidator
                            ID="rfvRequiredAmount" runat="server" ControlToValidate="Amount" Display="Dynamic"
                            ErrorMessage="Please enter an amount"></asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtOriginalAmount"
                        ControlToValidate="Amount" Display="Dynamic" ErrorMessage="Refund amount cannot exceed original amount."
                        Operator="LessThanEqual" Type="Currency"></asp:CompareValidator>
                </td>
            </tr>
            <tr id="pnlReferenceNumber" runat="server">
                <td class="lblEdit">
                    <asp:Image ID="ReferenceNumberReqImg" runat="server" SkinID="Required" TabIndex="590" /><a
                        class="tooltip" href="#" tabindex="1000">Reference Number: <span>Enter unique reference
                            number (Invoice #, TransID)</span></a></td>
                <td>
                    <asp:TextBox ID="ReferenceNumber" runat="server"></asp:TextBox><asp:RequiredFieldValidator
                        ID="ReferenceNumberRequiredVal" runat="server" ControlToValidate="ReferenceNumber"
                        ErrorMessage="Please enter a reference number" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
        </table>
        <br />
        <div class="pageheader">
            &nbsp; Customer Information
            <hr class="line" />
        </div>
        <table border="0" cellpadding="3" cellspacing="0" width="100%">
            <tr>
                <td class="lblEdit" style="width: 300px;">
                    Customer ID:
                </td>
                <td>
                    <asp:TextBox ID="CustomerID" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Customer Name:</td>
                <td>
                    <asp:TextBox ID="CustomerName" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    First Name:</td>
                <td>
                    <asp:TextBox ID="BillingFirstName" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Last Name:</td>
                <td>
                    <asp:TextBox ID="BillingLastName" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Address:</td>
                <td>
                    <asp:TextBox ID="BillingAddress" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    City:</td>
                <td>
                    <asp:TextBox ID="BillingCity" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    State:</td>
                <td>
                    <asp:TextBox ID="BillingState" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Zip:</td>
                <td>
                    <asp:TextBox ID="BillingZip" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Phone:</td>
                <td>
                    <asp:TextBox ID="BillingPhone" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Email:</td>
                <td>
                    <asp:TextBox ID="BillingEmail" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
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
        <br />
        <div style="width: 100%">
            <center>
                <asp:Button ID="btnBack" CssClass="button" runat="server" Text="Cancel Void Credit" OnClick="btnBack_Click"
                    CausesValidation="False" />
                &nbsp;
                <asp:Button ID="btnRefundReversal" CssClass="button" runat="server" Visible="false" Text="Void Credit Transaction" OnClick="btnRefundReversal_Click" />
                
                  <input type="button" class="button" id="myclick" runat="server" value="Void Credit Transaction" />
                
                 <script type="text/javascript">

                     $(function () {

                         // this prevents the submit button from being clicked multiple times.
                         $('#<%= myclick.ClientID %>').bind("click", function (event) {
                            $(this).attr('value', 'Processing...');
                            $(this).unbind(event);

                            <%= GetRefundReversalPostBack() %>;
                        });

                        // this prevents the enter key from submitting the form multiple times.
                        $("form input").keypress(function (e) {
                            if ((e.which && e.which == 13) || (e.keyCode && e.keyCode == 13)) {
                                $('#<%= myclick.ClientID %>').trigger("click");
                                return false;
                            } else {
                                return true;
                            }
                        });

                    });

                 </script>
                
                
            </center>
        </div>
    </asp:Panel>
</asp:Content>

