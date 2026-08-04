<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucTransactionCCReadOnly" CodeBehind="wucTransactionCCReadOnly.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<%@ Register Src="FraudXP/wucCardNumberBlockingAdd.ascx" TagName="wucCardNumberBlockingAdd"
    TagPrefix="uc3" %>
<%--<%@ Register Src="wucGridLineItems.ascx" TagName="wucGridLineItems" TagPrefix="uc3" %>
<%@ Register Src="wucCCGridHistory.ascx" TagName="wucCCGridHistory" TagPrefix="uc2" %>--%>
<%@ Register Src="~/FormPanels/wucEmail.ascx" TagName="wucEmail" TagPrefix="uc1" %>
<uc2:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<script type='text/javascript' src="../js/bootstrap.min.js"></script>
<script type='text/javascript' src="../js/AUAccountHistoryPopover.js"></script>

<script type="text/javascript">

    function PrintCCReceipt() {
        var TransID = document.getElementById('ctl00_ContentPlaceHolder1_pnlCC_TransID');

        //If null try to get master page transid       
        if (TransID == null) {
            var TransID = document.getElementById('ctl00_dlgCCTransaction_tmpl_pnlCCTransaction_TransID');
        }

        if (TransID != null)
            OpenNewWindow('../FormTransaction/frmCCReceiptV2.aspx?TransID=' + TransID.value);
    }

</script>

<script type="text/javascript">
 
    $(document).ready(function () {         
        loadCC();
            
    });
    
    //        this is a really stupid bug. basically, when you're using jquery calls mixed with microsoft ajax (ie update panel stuff), the jquery calls dont work
    //        anymore after and update panel is triggered. because the jquery does not know when the request ended. so the fix is to manually call the jquery code
    //        when the end request event is fired by the update panel.
    //        
    //        http://zeemalik.wordpress.com/2007/11/27/how-to-call-client-side-javascript-function-after-an-updatepanel-asychronous-ajax-request-is-over/

    function loadCC() {
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandlerCC);
    }

    function EndRequestHandlerCC() {
        var card_token_id = $("#<%= PaymentTokenID.ClientID %>").val();
        var merchant_id = <%= MerchantID %>;
    
        AUAccountHistoryPopover.init('#mybuttonCC', card_token_id, merchant_id);
    }
    
</script>

<div class="dialog">
    <asp:Panel ID="pnlDetails" runat="server" ScrollBars="vertical" Height="472px">
        <div style="text-align: right; padding: 0px 10px;">
            <asp:HyperLink runat="server" Target="_blank" Visible="false" ID="hypPPDeepLink">See full transaction details at PayPal</asp:HyperLink>
        </div>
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
                    <asp:TextBox ID="MerchantName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Posted Date:
                </td>
                <td>
                    <asp:TextBox ID="PostedDate" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Trans ID:
                </td>
                <td>
                    <asp:TextBox ID="TransID" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Status:
                </td>
                <td>
                    <asp:TextBox ID="StatusName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Trans Type:
                </td>
                <td>
                    <asp:TextBox ID="TransTypeName" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="180px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Recur ID:
                </td>
                <td>
                    <asp:TextBox ID="RecurID" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                </td>
            </tr>
            <tr runat="server" id="trCCResponse">
                <td class="lblEditInd2">AVS Response:
                </td>
                <td>
                    <asp:TextBox ID="ResponseAVSDesc" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="180px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">CVV Response:
                </td>
                <td>
                    <asp:TextBox ID="ResponseCVV2Desc" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="180px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">
                    <asp:Label ID="lblAuthCode" runat="server">
                            Auth Code:
                    </asp:Label>
                </td>
                <td valign="top">
                    <asp:TextBox ID="AuthCode" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">
                    <asp:Label runat="server" ID="lblOriginalTransID">Original Trans ID</asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="OriginalTransID" runat="server" ReadOnly="true" SkinID="ReadOnly"
                        Width="180px"></asp:TextBox>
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
                        Width="180px"></asp:TextBox>

                    <asp:PlaceHolder ID="phCardHistory" Visible="false" runat="server">
                        <div style="text-align: right;">
                            <span id="mybuttonCC" class="tpopover" style="cursor: pointer; text-decoration: underline">Card History</span>
                        </div>
                    </asp:PlaceHolder>
                </td>
                <td class="lblEditInd2">Expiration Date:
                </td>
                <td>
                    <asp:TextBox ID="CardExpDateMMYY" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="180px"></asp:TextBox>
                </td>
            </tr>
            <tr runat="server" id="trPayPalInfo" visible="false">
                <td class="lblEditInd2">PayPal Account:
                </td>
                <td>
                    <asp:TextBox ID="PayPalEmail" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                </td>
                <td colspan="2">&nbsp;
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Amount:
                </td>
                <td>
                    <asp:TextBox ID="Amount" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                </td>
                <div runat="server" id="pnlreference">
                    <td class="lblEditInd2">Reference Number:
                    </td>
                    <td>
                        <asp:TextBox ID="ReferenceNumber1" runat="server" ReadOnly="True" SkinID="ReadOnly"
                            Width="180px"></asp:TextBox>
                    </td>
                </div>
            </tr>
            <tr id="pnlCurrency" runat="server" visible="false">
                <td class="lblEditInd2">Currency:
                </td>
                <td>
                    <asp:TextBox ID="Currency" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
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
                                <asp:TextBox ID="CustomerID" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">First Name:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingFirstName" runat="server" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Address:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingAddress" runat="server" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">State:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingState" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Phone:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingPhone" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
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
                                <asp:TextBox ID="CustomerName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Last Name:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingLastName" runat="server" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">City:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingCity" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Zip:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingZip" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Email:
                            </td>
                            <td>
                                <asp:TextBox ID="BillingEmail" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <br />
        <div class="pageheader">
            &nbsp;Additional Information
            <hr class="line" />
        </div>
        <table width="100%" border="0" cellpadding="0" cellspacing="2">
            <tr>
                <td style="vertical-align: top;">
                    <table width="100%" border="0" cellpadding="0" cellspacing="2">
                        <tr id="pnlCustomInfo1" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo1" runat="server" Text="Custom Field 1:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo1" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo2" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo2" runat="server" Text="Custom Field 2:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo2" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="190"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo3" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo3" runat="server" Text="Custom Field 3:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo3" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="200"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo4" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo4" runat="server" Text="Custom Field 4:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo4" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="210"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo5" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo5" runat="server" Text="Custom Field 5:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo5" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="220"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo6" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo6" runat="server" Text="Custom Field 6:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo6" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="230"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo7" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo7" runat="server" Text="Custom Field 7:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo7" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="240"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo8" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo8" runat="server" Text="Custom Field 8:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo8" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="250"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo9" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo9" runat="server" Text="Custom Field 9:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo9" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="260"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo10" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo10" runat="server" Text="Custom Field 10:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo10" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="270"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo11" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo11" runat="server" Text="Custom Field 11:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo11" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="280"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo12" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo12" runat="server" Text="Custom Field 12:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo12" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="300"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo13" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo13" runat="server" Text="Custom Field 13:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo13" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="310"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo14" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo14" runat="server" Text="Custom Field 14:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo14" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="320"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo15" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo15" runat="server" Text="Custom Field 15:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo15" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="330"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo16" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo16" runat="server" Text="Custom Field 16:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo16" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="340"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo17" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo17" runat="server" Text="Custom Field 17:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo17" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="350"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo18" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo18" runat="server" Text="Custom Field 18:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo18" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="360"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo19" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo19" runat="server" Text="Custom Field 19:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo19" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="370"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="pnlCustomInfo20" runat="server">
                            <td class="lblEditInd2">
                                <asp:Label ID="lblCustomInfo20" runat="server" Text="Custom Field 20:"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="CustomInfo20" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                                    Width="180px" TabIndex="380"></asp:TextBox>
                            </td>
                        </tr>                        
                    </table>                    
                </td>
                <td valign="top">
                    <table width="100%" border="0" cellpadding="0" cellspacing="2">
                        <tr>
                            <td class="lblEditInd2">Settle Date:
                            </td>
                            <td>
                                <asp:TextBox ID="SettleDate" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Void Date:
                            </td>
                            <td>
                                <asp:TextBox ID="VoidDate" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Void By:
                            </td>
                            <td>
                                <asp:TextBox ID="VoidedByUser" runat="server" MaxLength="255" TabIndex="180" ReadOnly="true"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Refund Date:
                            </td>
                            <td>
                                <asp:TextBox ID="RefundDate" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Release Date:
                            </td>
                            <td>
                                <asp:TextBox ID="ReleaseDate" runat="server" MaxLength="255" TabIndex="180" ReadOnly="true"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Released By:
                            </td>
                            <td>
                                <asp:TextBox ID="ReleasedByUser" runat="server" MaxLength="255" TabIndex="180" ReadOnly="true"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Created By:
                            </td>
                            <td>
                                <asp:TextBox ID="UserCreated" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Clerk ID:
                            </td>
                            <td>
                                <asp:TextBox ID="ClerkID" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr runat="server" id="trEntryMode">
                            <td class="lblEditInd2">Entry Mode:
                            </td>
                            <td>
                                <asp:TextBox ID="lblEntryMode" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">Source:
                            </td>
                            <td>
                                <asp:TextBox ID="SourceApp" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                                    SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr runat="server" id="trDynamicDescriptor">
                            <td class="lblEditInd2">Descriptor:
                            </td>
                            <td>
                                <asp:TextBox ID="DynamicDescriptor" runat="server" MaxLength="255" TabIndex="180"
                                    ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEditInd2">End User IP:
                            </td>
                            <td>
                                <asp:TextBox ID="EndUserIP" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr runat="server" id="trHostMsg" visible="false">
                            <td class="lblEditInd2">Host Msg:
                            </td>
                            <td>
                                <asp:TextBox ID="HostMsg" runat="server" MaxLength="255" TabIndex="180"
                                    ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr runat="server" id="trMerchantAdviceCode">
                            <td class="lblEditInd2">Merchant Advice Code:
                            </td>
                            <td>
                                <asp:TextBox ID="MerchantAdviceCode" runat="server" MaxLength="255" TabIndex="180"
                                    ReadOnly="True" SkinID="ReadOnly" TextMode="MultiLine" Rows="3" Width="99%"></asp:TextBox>
                            </td>
                        </tr>
                        <tr runat="server" id="trMACRecommendation">
                            <td class="lblEditInd2">Recommendation:
                            </td>
                            <td>
                                <asp:TextBox ID="MACRecommendation" runat="server" MaxLength="255" TabIndex="180"
                                    ReadOnly="True" SkinID="ReadOnly" TextMode="MultiLine" Rows="3" Width="99%"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <%-- PXP-8888 By Ali Khan --%>
        <div runat="server" id="pnlNutraMerchants">
            <div class="pageheader">
                &nbsp;Nutra Merchants
                             <hr class="line" />
            </div>
            <table width="100%" border="0" cellpadding="0" cellspacing="2">
                <tr>
                    <td style="vertical-align: top;">
                        <table width="100%" border="0" cellpadding="0" cellspacing="2">
                            <tr>
                                <td class="lblEditInd2">Vendor ID:</td>
                                <td>
                                    <asp:TextBox ID="CrmName" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="180px" TabIndex="370"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd2">Secret Key:</td>
                                <td>
                                    <asp:TextBox ID="IsSecretKeyUsed" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="180px" TabIndex="370"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd2">Token:</td>
                                <td>
                                    <asp:TextBox ID="IsTokenUsedStr" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="180px" TabIndex="370"></asp:TextBox></td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <table width="100%" border="0" cellpadding="0" cellspacing="2">
                            
                            <tr>
                                <td class="lblEditInd2">BillingMethod:</td>
                                <td>
                                    <asp:TextBox ID="BillingMethod" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="180px" TabIndex="370"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd2">PlatformID:</td>
                                <td>
                                    <asp:TextBox ID="PlatformID" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="180px" TabIndex="370"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td class="lblEditInd2">InterlinkID:</td>
                                <td>
                                    <asp:TextBox ID="InterlinkTransactionIdStr" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly" Width="180px" TabIndex="370"></asp:TextBox></td>

                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <%-- END PXP-8888 By Ali Khan --%>
        <div runat="server" id="dvLevelData">
            <table width="100%" border="0" cellpadding="0" cellspacing="2">
                <tr>
                    <td colspan="4">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <div class="pageheader">
                            &nbsp;<asp:Label ID="Label1" runat="server" Text=""></asp:Label>
                            LEVEL 2 DATA &nbsp;                         
                       
                        <hr class="line" />
                        </div>
                    </td>
                </tr>
                <tr id="pnlRefNumber" runat="server">
                    <td class="lblEditInd2">Reference Number:
                    </td>
                    <td>
                        <asp:TextBox ID="ReferenceNumber" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="180px"></asp:TextBox>
                    </td>
                    <td colspan="2"></td>
                </tr>
                <tr id="pnlTaxAmount" runat="server">
                    <td class="lblEditInd2">Tax Amount:
                    </td>
                    <td>
                        <asp:TextBox ID="TaxAmount" runat="server" Width="180px" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
                    </td>
                    <td colspan="2"></td>
                </tr>
                <tr>
                    <td colspan="4">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <div class="pageheader">
                            &nbsp;LEVEL 3 DATA
                       
                        <hr class="line" />
                        </div>
                    </td>
                </tr>
                <tr id="pnlDestZip" runat="server">
                    <td class="lblEditInd2">Destination Zip:
                    </td>
                    <td>
                        <asp:TextBox ID="ShipToPostalCode" Width="180px" runat="server" MaxLength="10" ReadOnly="True" SkinID="ReadOnly">
                        </asp:TextBox>
                    </td>
                    <td colspan="2"></td>
                </tr>
                <tr id="pnlFromZip" runat="server">
                    <td class="lblEditInd2">Ship From Zip:
                    </td>
                    <td>
                        <asp:TextBox ID="ShipFromPostalCode" Width="180px" runat="server" MaxLength="10" ReadOnly="True" SkinID="ReadOnly">
                        </asp:TextBox>
                    </td>
                    <td colspan="2"></td>
                </tr>
                <tr id="pnlCountry" runat="server">
                    <td class="lblEditInd2">Destination Country:
                    </td>
                    <td>
                        <asp:DropDownList ID="ShipToCountryCode" Width="185px" runat="server" Enabled="false">
                        </asp:DropDownList>
                    </td>
                    <td style="width: 50%;" colspan="2"></td>
                    <td></td>
                </tr>
                <tr>
                    <td colspan="4">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <div class="pageheader">
                            &nbsp;ORDER INFORMATION
                   
                        <hr class="line" />
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Panel runat="server" ID="pnlRecords">
                            <asp:GridView runat="server" ID="grd" AutoGenerateColumns="False" OnPageIndexChanging="grd_PageIndexChanging"
                                CssClass="mGrid" AllowPaging="True" OnRowDataBound="grd_RowDataBound"
                                ShowHeaderWhenEmpty="true" DataKeyNames="ID">
                                <AlternatingRowStyle CssClass="alt" />
                                <PagerStyle CssClass="pgr" />
                                <SelectedRowStyle BackColor="LemonChiffon" />
                                <RowStyle VerticalAlign="Top" />
                                <Columns>
                                    <asp:BoundField HeaderText="Product Code" DataField="ProductCode" ItemStyle-Width="80px" />
                                    <asp:TemplateField HeaderText="Description" SortExpression="BillingName" HeaderStyle-Width="110px">
                                        <ItemTemplate>
                                            <div style="word-wrap: break-word;">
                                                <asp:Label Width="100px" ID="desc" Text='<%#Eval("Description") %>' runat="server"></asp:Label>
                                            </div>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="left" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Qty" DataField="Quantity" DataFormatString="{0:N0}"
                                        ItemStyle-Width="40px" />
                                    <asp:BoundField HeaderText="Cost" DataField="UnitCost" DataFormatString="{0:N2}"
                                        ItemStyle-Width="40px" />
                                    <asp:BoundField HeaderText="Tax %" DataField="TaxRate" DataFormatString="{0:#0.00}"
                                        ItemStyle-Width="40px" />
                                    <asp:BoundField HeaderText="Tax" DataField="TaxAmount" DataFormatString="{0:N2}"
                                        ItemStyle-Width="40px" />
                                    <asp:BoundField HeaderText="Line Total" DataField="TotalAmount" DataFormatString="{0:N2}"
                                        ItemStyle-Width="40px" />
                                </Columns>
                                <EmptyDataTemplate>
                                    No Items...
                           
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <asp:Panel runat="server" ID="pnlGrid" Width="" Height="" HorizontalAlign="right">
                <table width="100%" border="0" cellpadding="0" cellspacing="2">
                    <tr>
                        <td class="lblEditInd2">Invoice Amount:
                        </td>
                        <td align="left">
                            <asp:TextBox runat="server" ID="InvoiceAmount" Width="180px" SkinID="ReadOnly" Text="0.00" ReadOnly="True"></asp:TextBox>
                        </td>
                        <td colspan="2"></td>
                    </tr>
                    <tr id="pnlFreight" runat="server">
                        <td class="lblEditInd2">Freight Amount:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="FreightAmount" Width="180px" runat="server" ReadOnly="True" SkinID="ReadOnly">
                            </asp:TextBox>
                        </td>
                        <td colspan="2"></td>
                    </tr>
                    <tr id="pnlDuty" runat="server">
                        <td class="lblEditInd2">Duty Amount:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="DutyAmount" Width="180px" runat="server" ReadOnly="True" SkinID="ReadOnly">
                            </asp:TextBox>
                        </td>
                        <td colspan="2"></td>
                    </tr>
                    <tr>
                        <td class="lblEditInd2">Level3 Total Amount:
                        </td>
                        <td align="left">
                            <asp:TextBox runat="server" ID="InvoiceTotal" Width="180px" SkinID="ReadOnly" ReadOnly="True"></asp:TextBox>
                        </td>
                        <td style="width: 50%;" colspan="2"></td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
        </div>     
        <br />
        <asp:HiddenField ID="EntryMode" runat="server" />
        <asp:HiddenField ID="GatewayModeUID" runat="server" />
        <asp:HiddenField ID="TransTypeID" runat="server" />
    </asp:Panel>
</div>
<div class="pagefooter">
    <div id="footcommand">
        <asp:Panel runat="server" ID="pnlButtons">
            <div style="padding: 3px;">
                <asp:Button ID="lnkNew" CssClass="button" runat="server" OnClick="lnkNew_Click" Text="New Transaction" />
                <asp:Button ID="lnkRecurring" CssClass="button" runat="server" OnClick="lnkRecurring_Click"
                    Text="Add Recurring" />
                <asp:Button ID="lnkChargeAgain" CssClass="button" runat="server" OnClick="lnkChargeAgain_Click"
                    Text="Charge Again" />
                <asp:Button ID="lnkAddToCV" CssClass="button" runat="server" Text="Add To Vault"
                    OnClick="lnkAddToCV_Click" />
                <asp:Button ID="lnkDummySettle" CssClass="button" runat="server" OnClick="lnkDummySettle_Click"
                    Text="Settle" Visible="False" />
                <asp:Button ID="lnkDisablePayPalBillingID" CssClass="button" runat="server" OnClick="lnkDisablePayPalBillingID_Click"
                    Text="Disable PayPal Billing Agreement" />
                <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkCredit" Text="Credit"
                    OnClick="lnkCredit_Click" />
                <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkVoid" Text="Void"
                    OnClick="lnkVoid_Click" />
                <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkCapture" Text="Capture"
                    OnClick="lnkCapture_Click" />
                <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkAuthorize" Text="Authorize"
                    OnClick="lnkAuthorize_Click" />
                <asp:Button runat="server" CssClass="button" Visible="false" ID="lnkRelease" CommandName="Release"
                    Text="Release" OnClick="lnkRelease_Click" />
                <asp:Button ID="lnkWhiteList" runat="server" CommandName="Whitelist" CssClass="button"
                    Text="Whitelist" Visible="false" OnClick="lnkWhiteList_Click" />
                <asp:Button ID="lnkBlackList" runat="server" CommandName="Blacklist" CssClass="button"
                    Text="Blacklist" Visible="false" OnClick="lnkBlackList_Click" />
                <asp:Button CssClass="button" ID="lnkLevelData" runat="server" Style="display: none;" Text="Add L2/L3 Data" OnClick="lnkLevelData_Click" />                
                <asp:Button CssClass="button" ID="lnkOverride" runat="server" Visible="false" Text="Override" OnClick="lnkOverride_Click" />
            </div>
        </asp:Panel>
    </div>
</div>
<asp:Panel runat="server" ID="pnlReceipt" CssClass="receiptpanel">
    <table>
        <tr>
            <td>
                <uc1:wucEmail ID="WucEmail1" OnEmailSucceeded="WucEmail1_EmailSucceeded" runat="server"></uc1:wucEmail>
            </td>
            <td>
                <asp:Button ID="btnReceipt" CssClass="button" Target="_blank" runat="server" Text="Print" />
                <asp:Button ID="btnReceiptThermal" CssClass="button" Target="_blank" runat="server" Text="Print (Thermal Version)" />
            </td>
            <td>
                <span style="color: Green;">
                    <asp:Label ID="lblStatus" runat="server" /></span>
            </td>
        </tr>
    </table>    
</asp:Panel>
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
<asp:HiddenField runat="server" ID="PaymentTokenID" />

<script type="text/javascript">
        
    var card_token_id = $("#<%= PaymentTokenID.ClientID %>").val();
    var merchant_id = <%= MerchantID %>;

    AUAccountHistoryPopover.init('#mybuttonCC', card_token_id, merchant_id);

</script>
