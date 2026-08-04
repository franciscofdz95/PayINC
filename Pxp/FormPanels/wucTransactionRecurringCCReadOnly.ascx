<%@ Control Language="C#" AutoEventWireup="True" Inherits="wucTransactionRecurringCCReadOnly"
    CodeBehind="~/FormPanels/wucTransactionRecurringCCReadOnly.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<%@ Register Src="~/FormPanels/FraudXP/wucCardNumberBlockingAdd.ascx" TagName="wucCardNumberBlockingAdd"
    TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/wucEmail.ascx" TagName="wucEmail" TagPrefix="uc1" %>
<%@ Register Src="../FormPanels/wucScheduleSimple.ascx" TagName="wucScheduleSimple"
    TagPrefix="uc5" %>


    <script type='text/javascript' src="../js/bootstrap.min.js"></script>
<script type='text/javascript' src="../js/AUAccountHistoryPopover.js"></script>
<script type="text/javascript">
 
    $(document).ready(function () {         
        loadR();
            
    });
    
    //        this is a really stupid bug. basically, when you're using jquery calls mixed with microsoft ajax (ie update panel stuff), the jquery calls dont work
    //        anymore after and update panel is triggered. because the jquery does not know when the request ended. so the fix is to manually call the jquery code
    //        when the end request event is fired by the update panel.
    //        
    //        http://zeemalik.wordpress.com/2007/11/27/how-to-call-client-side-javascript-function-after-an-updatepanel-asychronous-ajax-request-is-over/

    function loadR() {
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandlerR);
    }

    function EndRequestHandlerR() {
        var card_token_id = $("#<%= CardTokenID.ClientID %>").val();
        var merchant_id = <%= MerchantID %>;
    
        AUAccountHistoryPopover.init('#mybuttonR', card_token_id, merchant_id);
    }
    
</script>

<script type="text/javascript">

    function PrintCCReceipt() {
        var TransID = document.getElementById('ctl00_ContentPlaceHolder1_pnlCC_TransID');

        //If null try to get master page transid       
        if (TransID == null) {
            var TransID = document.getElementById('ctl00_dlgCCTransaction_tmpl_pnlCCTransaction_TransID');
        }

        if (TransID != null)
            OpenNewWindow('../FormTransaction/frmRecurringCCReceipt.aspx?TransID=' + TransID.value);
    }

</script>

<uc2:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<div class="dialog">
    <asp:Panel ID="pnlDetails" runat="server" ScrollBars="vertical" Height="472px">
        <div style="text-align: right; padding: 0px 10px;">
            <asp:HyperLink runat="server" Target="_blank" Visible="false" ID="hypPPDeepLink">See full transaction details at PayPal</asp:HyperLink>
        </div>
        <asp:HiddenField runat="server" ID="CardTokenID" />

        <table width="100%" border="0" cellpadding="0" cellspacing="2">
            <tr>
                <td colspan="4">
                    <div class="pageheader">
                        &nbsp;<asp:Label ID="lblPaymentType" runat="server" Text="Credit Card"></asp:Label>
                        Transaction Results &nbsp;                         
                        <hr class="line" />
                    </div>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Merchant Name:
                </td>
                <td>
                    <asp:TextBox ID="MerchantName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Posted Date:
                </td>
                <td>
                    <asp:TextBox ID="PostedDate" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Recur ID:
                </td>
                <td>
                    <asp:TextBox ID="TransID" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Status:
                </td>
                <td>
                    <asp:TextBox ID="StatusName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Trans Type:
                </td>
                <td>
                    <asp:TextBox ID="TransTypeName" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">
                    <asp:Label ID="lblAuthCode" runat="server">
                            Auth Code:
                    </asp:Label>
                </td>
                <td valign="top">
                    <asp:TextBox ID="AuthCode" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <%-- <td class="lblEditInd2">Recur ID:
                </td>
                <td>
                    <asp:TextBox ID="RecurID" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>--%>
            </tr>
            <tr runat="server" id="trCCResponse">
                <td class="lblEditInd2">AVS Response:
                </td>
                <td>
                    <asp:TextBox ID="ResponseAVSDesc" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">CVV Response:
                </td>
                <td>
                    <asp:TextBox ID="ResponseCVV2Desc" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>

                <td class="lblEditInd2">
                    <asp:Label runat="server" ID="lblOriginalTransID">Original Trans ID</asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="OriginalTransID" runat="server" ReadOnly="true" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2" style="vertical-align: top;">Response Msg:
                </td>
                <td colspan="3">
                    <asp:TextBox ID="ResponseMsg" TextMode="MultiLine" Rows="3" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="99%"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td colspan="4">&nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div class="pageheader">
                        &nbsp;Payment/Authorization Information
                        <hr class="line" />
                    </div>
                </td>
            </tr>
            <tr runat="server" id="trCCInfo">
                <td class="lblEditInd2">Card Number:
                </td>
                <td>
                    <asp:TextBox ID="CardNumberMask" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                    <asp:PlaceHolder ID="phCardHistory" Visible="false" runat="server">
                        <div style="text-align: right">
                            <span id="mybuttonR" class="tpopover" style="cursor: pointer; text-decoration: underline">Card History</span>
                        </div>
                    </asp:PlaceHolder>
                </td>
                <td class="lblEditInd2">Expiration Date:
                </td>
                <td>
                    <asp:TextBox ID="CardExpDateMMYY" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr runat="server" id="trPayPalInfo" visible="false">
                <td class="lblEditInd2">PayPal Account:
                </td>
                <td>
                    <asp:TextBox ID="PayPalEmail" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td colspan="2">&nbsp;
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Amount:
                </td>
                <td>
                    <asp:TextBox ID="Amount" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <div runat="server" id="pnlreference">
                    <td class="lblEditInd2">Reference Number:
                    </td>
                    <td>
                        <asp:TextBox ID="ReferenceNumber" runat="server" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px"></asp:TextBox>
                    </td>
                </div>
            </tr>
            <tr id="pnlCurrency" runat="server" visible="false">
                <td class="lblEditInd2">Currency:
                </td>
                <td>
                    <asp:TextBox ID="Currency" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td colspan="2">&nbsp;
                </td>
            </tr>
        </table>
        <br />
        <div class="pageheader">
            &nbsp;Customer Information
            <hr class="line" />
        </div>
        <table width="100%" border="0" cellpadding="0" cellspacing="2">
            <tr>
                <td style="vertical-align: top">
                    <table width="100%" border="0" cellpadding="0" cellspacing="2">
                        <tr>
                            <td class="lblEditInd2">Customer ID:
                            </td>
                            <td>
                                <asp:TextBox ID="CustomerID" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">First Name:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingFirstName" runat="server" ReadOnly="True" SkinID="ReadOnly"
                                    Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Address:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingAddress" runat="server" ReadOnly="True" SkinID="ReadOnly"
                                    Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">State:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingState" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Phone:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingPhone" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
                <td style="vertical-align: top;">
                    <table width="100%" border="0" cellpadding="0" cellspacing="2">
                        <tr>
                            <td class="lblEditInd2">Customer Name:
                            </td>
                            <td>
                                <asp:TextBox ID="CustomerName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Last Name:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingLastName" runat="server" ReadOnly="True" SkinID="ReadOnly"
                                    Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">City:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingCity" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Zip:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingZip" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Email:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingEmail" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <br />
        <div class="pageheaderalt">
            &nbsp;<a class="tooltipclean" href="#">ORDER INFORMATION:<span>Enter the details of
                        your transaction.</span></a>
            <hr class="line" />
        </div>
        <table width="100%" border="0" cellpadding="0" cellspacing="2">
            <tr style="color: #000000">
                <div id="pnlProductDesc" runat="server">
                    <td class="lblEditInd">Order
                            Description:</td>
                    <td>
                        <asp:TextBox ID="ProductDesc" runat="server" MaxLength="16" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
                <div id="pnlPurchaseCode" runat="server">
                    <td class="lblEditInd">PO Number:</td>
                    <td>
                        <asp:TextBox ID="PurchaseCode" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
            </tr>
            <tr style="color: #000000">
                <div id="pnlFreightAmount" runat="server">
                    <td class="lblEditInd">Shipping Amount:</td>
                    <td>
                        <asp:TextBox ID="FreightAmount" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
                <div id="pnlTaxAmount" runat="server">
                    <td class="lblEditInd">Tax Amount:</td>
                    <td>
                        <asp:TextBox ID="TaxAmount" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
            </tr>
            <tr style="color: #000000" id="pnlchkTaxIndicator" runat="server">
                <td class="lblEditInd">Tax Exempt:</td>
                <td>
                    <asp:CheckBox ID="chkTaxIndicator" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px" /></td>
            </tr>
        </table>
        <br />
        <div class="pageheaderalt">
            &nbsp;<a class="tooltipclean" href="#">BILLING INFORMATION:<span>Enter in the cardholder's
                        data for this transaction.</span></a>
            <hr class="line" />
        </div>
        <table width="100%" border="0" cellpadding="0" cellspacing="2">
            <tr>
                <div id="pnlCustomerName" runat="server">
                    <td class="lblEditInd">Customer Name:</td>
                    <td>
                        <asp:TextBox ID="TextBox3" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
                <div id="pnlBillingFirstName" runat="server">
                    <td class="lblEditInd">First Name:</td>
                    <td>
                        <asp:TextBox ID="TextBox4" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlBillingLastName" runat="server">
                    <td class="lblEditInd">Last Name:</td>
                    <td>
                        <asp:TextBox ID="TextBox5" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlBillingAddress" runat="server">
                    <td class="lblEditInd">Address:</td>
                    <td>
                        <asp:TextBox ID="TextBox6" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
            </tr>
            <tr>
                <div id="pnlBillingCity" runat="server">
                    <td class="lblEditInd">City:</td>
                    <td>
                        <asp:TextBox ID="TextBox7" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlBillingState" runat="server">
                    <td class="lblEditInd">State:</td>
                    <td>
                        <asp:TextBox ID="TextBox8" runat="server" MaxLength="2" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlBillingZip" runat="server">
                    <td class="lblEditInd">Zip Code:</td>
                    <td>
                        <asp:TextBox ID="TextBox9" runat="server" MaxLength="10" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
                <div id="pnlBillingCountry" runat="server">
                    <td class="lblEditInd">Country:</td>
                    <td>
                        <asp:TextBox ID="BillingCountry" runat="server" MaxLength="3" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlBillingPhone" runat="server">
                    <td class="lblEditInd">Phone:</td>
                    <td>
                        <asp:TextBox ID="TextBox10" runat="server" MaxLength="25" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlBillingFax" runat="server">
                    <td class="lblEditInd">Fax:</td>
                    <td>
                        <asp:TextBox ID="BillingFax" runat="server" MaxLength="25" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlBillingEmail" runat="server">
                    <td class="lblEditInd">Email:</td>
                    <td>
                        <asp:TextBox ID="TextBox11" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
                <div id="pnlSendEmail" runat="server" visible="false">
                    <td class="lblEditInd" style="height: 25px;">
                        <asp:Label ID="lblSendEmail" runat="server" Text="Send Email:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:CheckBox ID="SendEmail" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px" /></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo1" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo1" runat="server" Text="Custom Field 1:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo1" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
                <div id="pnlCustomInfo2" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo2" runat="server" Text="Custom Field 2:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo2" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo3" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo3" runat="server" Text="Custom Field 3:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo3" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo4" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo4" runat="server" Text="Custom Field 4:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo4" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo5" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo5" runat="server" Text="Custom Field 5:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo5" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo6" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Image ID="CustomInfo6ReqImg" runat="server" SkinID="Required" TabIndex="590"
                            Visible="False" /><asp:Label ID="lblCustomInfo6" runat="server" Text="Custom Field 6:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo6" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo7" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo7" runat="server" Text="Custom Field 7:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo7" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo8" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo8" runat="server" Text="Custom Field 8:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo8" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo9" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo9" runat="server" Text="Custom Field 9:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo9" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo10" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo10" runat="server" Text="Custom Field 10:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo10" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo11" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo11" runat="server" Text="Custom Field 11:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo11" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo12" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo12" runat="server" Text="Custom Field 12:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo12" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo13" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo13" runat="server" Text="Custom Field 13:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo13" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo14" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo14" runat="server" Text="Custom Field 14:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo14" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo15" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo15" runat="server" Text="Custom Field 15:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo15" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo16" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo16" runat="server" Text="Custom Field 16:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo16" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo17" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo17" runat="server" Text="Custom Field 17:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo17" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo18" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo18" runat="server" Text="Custom Field 18:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo18" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
            <tr>
                <div id="pnlCustomInfo19" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo19" runat="server" Text="Custom Field 19:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo19" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
                <div id="pnlCustomInfo20" runat="server">
                    <td class="lblEditInd" style="height: 25px">
                        <asp:Label ID="lblCustomInfo20" runat="server" Text="Custom Field 20:"></asp:Label></td>
                    <td style="height: 25px">
                        <asp:TextBox ID="CustomInfo20" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                </div>
            </tr>
        </table>
        <br />
        <asp:Panel ID="pnlShipping" runat="server">
            <div class="pageheader">
                &nbsp; <a class="tooltipclean" href="#">SHIPPING INFORMATION:<span>Enter in the shipping
                            information for this transaction</span></a>
                <hr class="line" />
            </div>
            <asp:Panel ID="pnlShippingInfo" runat="server" Height="" Width="">
                <table border="0" cellpadding="0" cellspacing="2">
                    <tr>
                        <td class="lblEditInd">First Name:</td>
                        <td>
                            <asp:TextBox ID="ShippingFirstName" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                        <td class="lblEditInd">Last Name:</td>
                        <td>
                            <asp:TextBox ID="ShippingLastName" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td class="lblEditInd">Address:</td>
                        <td>
                            <asp:TextBox ID="ShippingAddress" runat="server" MaxLength="50" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                        <td class="lblEditInd">City:</td>
                        <td>
                            <asp:TextBox ID="ShippingCity" runat="server" MaxLength="25" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td class="lblEditInd">State:</td>
                        <td>
                            <asp:TextBox ID="ShippingState" runat="server" MaxLength="2" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox></td>
                        <td class="lblEditInd">Zip Code:</td>
                        <td>
                            <asp:TextBox ID="ShippingZip" runat="server" MaxLength="10" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEditInd">Country:</td>
                        <td>
                            <asp:TextBox ID="ShippingCountry" runat="server" MaxLength="3" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </asp:Panel>
        <br />
        <div class="pageheader">
            &nbsp; <a href="#" class="tooltipclean">SCHEDULE INFORMATION:<span>Enter rules to process
                recurring transactions</span></a>
            <hr class="line">
        </div>
        <table id="RPTable" border="0" cellpadding="0" cellspacing="2">
            <tr>
                <td>
                    <asp:Panel runat="server" ID="pnlRPSchedule">
                        <table>
                            <tr>
                                <td class="lblEditInd">Enable this Recurring Rule:
                                </td>
                                <td align="left">
                                    <asp:LinkButton runat="server" ID="lnkBtnEnable" CssClass="fxpslideron" Enabled="false">Enable</asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                        <asp:Panel runat="server" ID="pnlRPEnable">
                            <table>
                                <tr>
                                    <td class="lblEditInd">How often do you want to charge?
                                    </td>
                                    <td align="left">
                                        <asp:RadioButtonList ID="rblOccuranceOption" RepeatLayout="Flow" Enabled="false"
                                            AutoPostBack="true" runat="server">
                                            <asp:ListItem Value="Monthly">Monthly</asp:ListItem>
                                            <asp:ListItem Value="Daily">Daily</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                            </table>
                            <asp:Panel runat="server" ID="pnlRPDaily">
                                <table>
                                    <tr>
                                        <td class="lblEditInd">Days apart between each charge:
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList runat="server" ID="ddlDaily_DaysBetween" Enabled="false" Width="200px">
                                                <asp:ListItem Value="1">1</asp:ListItem>
                                                <asp:ListItem Value="2">2</asp:ListItem>
                                                <asp:ListItem Value="3">3</asp:ListItem>
                                                <asp:ListItem Value="4">4</asp:ListItem>
                                                <asp:ListItem Value="5">5</asp:ListItem>
                                                <asp:ListItem Value="6">6</asp:ListItem>
                                                <asp:ListItem Value="7">7</asp:ListItem>
                                                <asp:ListItem Value="8">8</asp:ListItem>
                                                <asp:ListItem Value="9">9</asp:ListItem>
                                                <asp:ListItem Value="10">10</asp:ListItem>
                                                <asp:ListItem Value="11">11</asp:ListItem>
                                                <asp:ListItem Value="12">12</asp:ListItem>
                                                <asp:ListItem Value="13">13</asp:ListItem>
                                                <asp:ListItem Value="14">14</asp:ListItem>
                                                <asp:ListItem Value="15">15</asp:ListItem>
                                                <asp:ListItem Value="16">16</asp:ListItem>
                                                <asp:ListItem Value="17">17</asp:ListItem>
                                                <asp:ListItem Value="18">18</asp:ListItem>
                                                <asp:ListItem Value="19">19</asp:ListItem>
                                                <asp:ListItem Value="20">20</asp:ListItem>
                                                <asp:ListItem Value="21">21</asp:ListItem>
                                                <asp:ListItem Value="22">22</asp:ListItem>
                                                <asp:ListItem Value="23">23</asp:ListItem>
                                                <asp:ListItem Value="24">24</asp:ListItem>
                                                <asp:ListItem Value="25">25</asp:ListItem>
                                                <asp:ListItem Value="26">26</asp:ListItem>
                                                <asp:ListItem Value="27">27</asp:ListItem>
                                                <asp:ListItem Value="28">28</asp:ListItem>
                                                <asp:ListItem Value="29">29</asp:ListItem>
                                                <asp:ListItem Selected="True" Value="30">30</asp:ListItem>
                                                <asp:ListItem Value="31">31</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlRPMonthly">
                                <table id="MonthlyDisplaySimple" runat="server">
                                    <tr>
                                        <td class="lblEditInd">Charge on which day of the month?
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList runat="server" ID="ddlMonthly_MonthsBetween" Enabled="false" Width="200px">
                                                <asp:ListItem Value="1">1st</asp:ListItem>
                                                <asp:ListItem Value="2">2nd</asp:ListItem>
                                                <asp:ListItem Value="3">3rd</asp:ListItem>
                                                <asp:ListItem Value="4">4th</asp:ListItem>
                                                <asp:ListItem Value="5">5th</asp:ListItem>
                                                <asp:ListItem Value="6">6th</asp:ListItem>
                                                <asp:ListItem Value="7">7th</asp:ListItem>
                                                <asp:ListItem Value="8">8th</asp:ListItem>
                                                <asp:ListItem Value="9">9th</asp:ListItem>
                                                <asp:ListItem Value="10">10th</asp:ListItem>
                                                <asp:ListItem Value="11">11th</asp:ListItem>
                                                <asp:ListItem Value="12">12th</asp:ListItem>
                                                <asp:ListItem Value="13">13th</asp:ListItem>
                                                <asp:ListItem Value="14">14th</asp:ListItem>
                                                <asp:ListItem Value="15">15th</asp:ListItem>
                                                <asp:ListItem Value="16">16th</asp:ListItem>
                                                <asp:ListItem Value="17">17th</asp:ListItem>
                                                <asp:ListItem Value="18">18th</asp:ListItem>
                                                <asp:ListItem Value="19">19th</asp:ListItem>
                                                <asp:ListItem Value="20">20th</asp:ListItem>
                                                <asp:ListItem Value="21">21st</asp:ListItem>
                                                <asp:ListItem Value="22">22nd</asp:ListItem>
                                                <asp:ListItem Value="23">23rd</asp:ListItem>
                                                <asp:ListItem Value="24">24th</asp:ListItem>
                                                <asp:ListItem Value="25">25th</asp:ListItem>
                                                <asp:ListItem Value="26">26th</asp:ListItem>
                                                <asp:ListItem Value="27">27th</asp:ListItem>
                                                <asp:ListItem Value="28">28th</asp:ListItem>
                                                <asp:ListItem Value="29">29th</asp:ListItem>
                                                <asp:ListItem Value="30">30th</asp:ListItem>
                                                <asp:ListItem Value="31">31st</asp:ListItem>
                                            </asp:DropDownList>
                                            Day of the month.                                           
                                        </td>
                                    </tr>
                                </table>
                                <table id="MonthlyDisplayAdvanced" runat="server" visible="false">
                                    <tr>
                                        <td class="lblEditInd">Set Option:
                                        </td>
                                        <td align="left">
                                            <div>
                                                <asp:RadioButton ID="rdOptMonthDay" runat="server" Text="Day" GroupName="optMonth" Enabled="false"
                                                    Checked="true" />
                                                <asp:DropDownList ID="cboMontylyDay" runat="server" Width="200px" BackColor="#EEEAF4" Enabled="false">
                                                    <asp:ListItem Value="1">1</asp:ListItem>
                                                    <asp:ListItem Value="2">2</asp:ListItem>
                                                    <asp:ListItem Value="3">3</asp:ListItem>
                                                    <asp:ListItem Value="4">4</asp:ListItem>
                                                    <asp:ListItem Value="5">5</asp:ListItem>
                                                    <asp:ListItem Value="6">6</asp:ListItem>
                                                    <asp:ListItem Value="7">7</asp:ListItem>
                                                    <asp:ListItem Value="8">8</asp:ListItem>
                                                    <asp:ListItem Value="9">9</asp:ListItem>
                                                    <asp:ListItem Value="10">10</asp:ListItem>
                                                    <asp:ListItem Value="11">11</asp:ListItem>
                                                    <asp:ListItem Value="12">12</asp:ListItem>
                                                    <asp:ListItem Value="13">13</asp:ListItem>
                                                    <asp:ListItem Value="14">14</asp:ListItem>
                                                    <asp:ListItem Value="15">15</asp:ListItem>
                                                    <asp:ListItem Value="16">16</asp:ListItem>
                                                    <asp:ListItem Value="17">17</asp:ListItem>
                                                    <asp:ListItem Value="18">18</asp:ListItem>
                                                    <asp:ListItem Value="19">19</asp:ListItem>
                                                    <asp:ListItem Value="20">20</asp:ListItem>
                                                    <asp:ListItem Value="21">21</asp:ListItem>
                                                    <asp:ListItem Value="22">22</asp:ListItem>
                                                    <asp:ListItem Value="23">23</asp:ListItem>
                                                    <asp:ListItem Value="24">24</asp:ListItem>
                                                    <asp:ListItem Value="25">25</asp:ListItem>
                                                    <asp:ListItem Value="26">26</asp:ListItem>
                                                    <asp:ListItem Value="27">27</asp:ListItem>
                                                    <asp:ListItem Value="28">28</asp:ListItem>
                                                    <asp:ListItem Value="29">29</asp:ListItem>
                                                    <asp:ListItem Value="30">30</asp:ListItem>
                                                    <asp:ListItem Value="31">31</asp:ListItem>
                                                </asp:DropDownList>of every&nbsp;
                                                <asp:DropDownList ID="cboMontylyMonth" runat="server" BackColor="#EEEAF4" Enabled="false">
                                                    <asp:ListItem Value="1">1</asp:ListItem>
                                                    <asp:ListItem Value="2">2</asp:ListItem>
                                                    <asp:ListItem Value="3">3</asp:ListItem>
                                                    <asp:ListItem Value="4">4</asp:ListItem>
                                                    <asp:ListItem Value="5">5</asp:ListItem>
                                                    <asp:ListItem Value="6">6</asp:ListItem>
                                                    <asp:ListItem Value="7">7</asp:ListItem>
                                                    <asp:ListItem Value="8">8</asp:ListItem>
                                                    <asp:ListItem Value="9">9</asp:ListItem>
                                                    <asp:ListItem Value="10">10</asp:ListItem>
                                                    <asp:ListItem Value="11">11</asp:ListItem>
                                                    <asp:ListItem Value="12">12</asp:ListItem>
                                                </asp:DropDownList>
                                                month(s)
                                              
                                            </div>
                                            <div>
                                                <asp:RadioButton ID="rdOptMonthlyWeekDay" runat="server" Text="The" GroupName="optMonth" Enabled="false" />
                                                <asp:DropDownList ID="cboMonthlyWeekDay" runat="server" BackColor="#EEEAF4" Width="200px" Enabled="false">
                                                    <asp:ListItem Value="1">1st</asp:ListItem>
                                                    <asp:ListItem Value="2">2nd</asp:ListItem>
                                                    <asp:ListItem Value="3">3rd</asp:ListItem>
                                                    <asp:ListItem Value="4">4th</asp:ListItem>
                                                    <asp:ListItem Value="5">Last</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:DropDownList ID="cboMonthlyWeek" runat="server" BackColor="#EEEAF4" Width="200px" Enabled="false">
                                                    <asp:ListItem Value="1">Monday</asp:ListItem>
                                                    <asp:ListItem Value="2">Tuesday</asp:ListItem>
                                                    <asp:ListItem Value="3">Wendesday</asp:ListItem>
                                                    <asp:ListItem Value="4">Thursday</asp:ListItem>
                                                    <asp:ListItem Value="5">Friday</asp:ListItem>
                                                    <asp:ListItem Value="6">Saturday</asp:ListItem>
                                                    <asp:ListItem Value="7">Sunday</asp:ListItem>
                                                </asp:DropDownList>
                                                of every&nbsp;
                                                <asp:DropDownList ID="cboMontlyMonthDay" runat="server" BackColor="#EEEAF4" Width="200px" Enabled="false">
                                                    <asp:ListItem Value="1">1</asp:ListItem>
                                                    <asp:ListItem Value="2">2</asp:ListItem>
                                                    <asp:ListItem Value="3">3</asp:ListItem>
                                                    <asp:ListItem Value="4">4</asp:ListItem>
                                                    <asp:ListItem Value="5">5</asp:ListItem>
                                                    <asp:ListItem Value="6">6</asp:ListItem>
                                                    <asp:ListItem Value="7">7</asp:ListItem>
                                                    <asp:ListItem Value="8">8</asp:ListItem>
                                                    <asp:ListItem Value="9">9</asp:ListItem>
                                                    <asp:ListItem Value="10">10</asp:ListItem>
                                                    <asp:ListItem Value="11">11</asp:ListItem>
                                                    <asp:ListItem Value="12">12</asp:ListItem>
                                                </asp:DropDownList>
                                                month(s)
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlRPStartDate">
                                <table>
                                    <tr>
                                        <td class="lblEditInd">First day for this rule to take effect:
                                        </td>
                                        <td align="left">
                                            <asp:TextBox ID="tbStartDate" runat="server" Width="200px" SkinID="ReadOnly" ReadOnly="true"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlBillingCycles">
                                <table>
                                    <tr>
                                        <td class="lblEditInd">Biling Cycles:
                                        </td>
                                        <td align="left">
                                            <asp:RadioButtonList ID="rblBillingCycles" RepeatLayout="Flow" runat="server" Width="200px" Enabled="false">
                                                <asp:ListItem Value="Auto">Auto renew until canceled</asp:ListItem>
                                                <asp:ListItem Value="Fixed">Fixed number of billing cycles</asp:ListItem>
                                                <asp:ListItem Value="EndDate">Continue billing until End Date</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlRPInstallments" CssClass="logicblock">
                                <table>
                                    <tr>
                                        <td class="lblEditInd">Number of payments to charge:
                                        </td>
                                        <td align="left">
                                            <asp:TextBox runat="server" ID="tbInstallments_Count" Width="200px" ReadOnly="true" SkinID="ReadOnly" Text="4"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="pnlRPEndDate" CssClass="logicblock">
                                <table>
                                    <tr>
                                        <td class="lblEditInd">Last day for this rule to take effect:
                                        </td>
                                        <td align="left">
                                            <asp:TextBox ID="tbEndDate" runat="server" Width="200px" ReadOnly="true" SkinID="ReadOnly"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </asp:Panel>
                    </asp:Panel>
                </td>
                <td>
                    <asp:Panel runat="server" ID="pnlList">
                        <div class="inner">
                            <b>Payment Schedule</b>
                            <asp:BulletedList runat="server" ID="blList" Enabled="false">
                            </asp:BulletedList>
                            <br />
                            <asp:Label runat="server" ID="lblTotalPayments"></asp:Label>
                        </div>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <br />
        <span class="rednotes">Note: Recurring orders are processed at 6PM (PST).</span>
    </asp:Panel>
</div>
<div class="pagefooter">
    <div id="footcommand">
        <asp:Panel runat="server" ID="pnlButtons">
            <asp:Button ID="lnkNew" CssClass="button" runat="server" OnClick="lnkNew_Click" Text="New Transaction" />
            <asp:Button ID="lnkRecurring" CssClass="button" runat="server" OnClick="lnkRecurring_Click"
                Text="Add Recurring" />
            <asp:Button ID="lnkChargeAgain" CssClass="button" runat="server" OnClick="lnkChargeAgain_Click"
                Text="Charge Again" />
            <asp:Button ID="lnkAddToCV" CssClass="button" runat="server" Text="Add To Vault"
                OnClick="lnkAddToCV_Click" />
            <asp:Button ID="lnkDummySettle" CssClass="button" runat="server" OnClick="lnkDummySettle_Click"
                Text="Settle" Visible="False" />
            <%--<asp:Button ID="lnkDisablePayPalBillingID" CssClass="button" runat="server" OnClick="lnkDisablePayPalBillingID_Click"
                Text="Disable PayPal Billing Agreement" />--%>
            <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkCredit" Text="Credit"
                OnClick="lnkCredit_Click" />
            <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkVoid" Text="Void"
                OnClick="lnkVoid_Click" />
            <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkCapture" Text="Capture"
                OnClick="lnkCapture_Click" />
            <div style="padding: 3px;">
                <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkAuthorize" Text="Authorize"
                    OnClick="lnkAuthorize_Click" />
            </div>
            <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkRelease" CommandName="Release"
                Text="Release" OnClick="lnkRelease_Click" />
            <asp:Button ID="lnkWhiteList" runat="server" CommandName="Whitelist" CssClass="button"
                Text="Whitelist" Visible="false" OnClick="lnkWhiteList_Click" />
            <asp:Button ID="lnkBlackList" runat="server" CommandName="Blacklist" CssClass="button"
                Text="Blacklist" Visible="false" OnClick="lnkBlackList_Click" /><asp:Button CssClass="button" ID="lnkLevelData" runat="server" Style="display: none;" Text="Add L2/L3 Data" OnClick="lnkLevelData_Click" />
        </asp:Panel>
    </div>
    Receipt:
    <asp:HyperLink ID="lnkReceipt" Target="_blank" runat="server">Print</asp:HyperLink>
</div>
<ig:WebDialogWindow ID="dlgTransaction" runat="server" Font-Size="12px" Height="225px"
    InitialLocation="Centered" Modal="false" Width="400px" WindowState="Hidden">
    <ContentPane ScrollBars="Hidden">
        <Template>
            <uc3:wucCardNumberBlockingAdd ID="wucCardNumberBlockingAdd1" runat="server" />
        </Template>
    </ContentPane>
    <Header CaptionText="Add New Credit Card to Block List">
    </Header>
</ig:WebDialogWindow>
<script type="text/javascript">

    var card_token_id = $("#<%= CardTokenID.ClientID %>").val();
    var merchant_id = <%= MerchantID %>;

    AUAccountHistoryPopover.init('#mybuttonR', card_token_id, merchant_id);
    
</script>
