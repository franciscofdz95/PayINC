<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucTransactionACHReadOnly"
    CodeBehind="wucTransactionACHReadOnly.ascx.cs" %>
<%@ Register Src="wucEmail.ascx" TagName="wucEmail" TagPrefix="uc1" %>
<script type="text/javascript">

    function OpenNewWindow(page) {
        window.open(page, null, 'toolbar=yes, location=no, directories=no, status=no, menubar=no, scrollbars=yes, resizable=no, copyhistory=no');

    }
    function PrintReceipt() {
        var TransID = document.getElementById('ctl00_ContentPlaceHolder1_pnlACH_TransID');

        //If null try to get master page transid       
        if (TransID == null) {
            var TransID = document.getElementById('ctl00_dlgTransaction_tmpl_pnlTransaction_TransID');
        }

        OpenNewWindow('../FormTransaction/frmAchReceipt.aspx?TransID=' + TransID.value);
    }


</script>
<div class="dialog">
    <br />
    <asp:Panel ID="pnlDetails" runat="server" ScrollBars="vertical" Height="435px">
        <div class="pageheader">
            &nbsp;ACH Transaction Results
            <hr class="line" />
        </div>
        <table width="100%" border="0" cellpadding="0" cellspacing="2">
            <tr>
                <td class="lblEditInd2" style="width: 130px">Trans ID:
                </td>
                <td>
                    <asp:TextBox ID="TransID" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    <asp:TextBox ID="TransType" runat="server" Visible="False"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Merchant Name:
                </td>
                <td>
                    <asp:TextBox ID="MerchantName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Payment Type:
                </td>
                <td>
                    <asp:TextBox ID="PaymentType" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Account Type:
                </td>
                <td>
                    <asp:TextBox ID="BankAccountType" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Routing Number:
                </td>
                <td>
                    <asp:TextBox ID="RoutingNumber" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Account Number:
                </td>
                <td>
                    <asp:TextBox ID="MaskedAccountNumber" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Name on Account:
                </td>
                <td>
                    <asp:TextBox ID="AccountName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Date to Process:
                </td>
                <td>
                    <asp:TextBox ID="NextProcessDate" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Posted Date:
                </td>
                <td>
                    <asp:TextBox ID="PostedDate" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Date Processed:
                </td>
                <td>
                    <asp:TextBox ID="DateProcessed" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr runat="server" visible="false" id="trStatus">
                <td class="lblEditInd2">Status:
                </td>
                <td colspan="3">
                    <asp:TextBox ID="TransactionStatus" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr runat="server" visible="false" id="trResponseMsg">
                <td class="lblEditInd2">Response Msg:
                </td>
                <td colspan="3">
                    <asp:TextBox ID="ResponseMsg" TextMode="MultiLine" Rows="3" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="99%"></asp:TextBox>
                </td>
            </tr>
        </table>
        <br />

        <div class="pageheader">
            &nbsp;Order Information
            <hr class="line" />
        </div>
        <table width="100%" border="0" cellpadding="0" cellspacing="2">
            <tr>
                <td class="lblEditInd2" style="width: 130px">Amount:
                </td>
                <td>
                    <asp:TextBox ID="Amount" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Reference #:
                </td>
                <td>
                    <asp:TextBox ID="ReferenceNumber" runat="server" ReadOnly="True" SkinID="ReadOnly"
                        Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd2">Description:
                </td>
                <td>
                    <asp:TextBox ID="Description" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Email:
                </td>
                <td>
                    <asp:TextBox ID="BillingEmail" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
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
                <td class="lblEditInd2">Customer ID:
                </td>
                <td>
                    <asp:TextBox ID="CustomerID" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
                <td class="lblEditInd2">Customer Name:
                </td>
                <td>
                    <asp:TextBox ID="CustomerName" runat="server" ReadOnly="True" SkinID="ReadOnly" Width="200px"></asp:TextBox>
                </td>
            </tr>
        </table>
        <br />
        <div class="pageheader">
            &nbsp;Additional Information
            <hr class="line" />
        </div>

            <table width="100%" border="0" cellpadding="0" cellspacing="2">
                <tr id="pnlCustomInfo1" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo1" runat="server" Text="Custom Field 1:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo1" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                            SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo2" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo2" runat="server" Text="Custom Field 2:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo2" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="190"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo3" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo3" runat="server" Text="Custom Field 3:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo3" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="200"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo4" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo4" runat="server" Text="Custom Field 4:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo4" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="210"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo5" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo5" runat="server" Text="Custom Field 5:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo5" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="220"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo6" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo6" runat="server" Text="Custom Field 6:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo6" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="230"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo7" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo7" runat="server" Text="Custom Field 7:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo7" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="240"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo8" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo8" runat="server" Text="Custom Field 8:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo8" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="250"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo9" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo9" runat="server" Text="Custom Field 9:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo9" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="260"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo10" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo10" runat="server" Text="Custom Field 10:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo10" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="270"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo11" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo11" runat="server" Text="Custom Field 11:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo11" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="280"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo12" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo12" runat="server" Text="Custom Field 12:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo12" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="300"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo13" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo13" runat="server" Text="Custom Field 13:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo13" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="310"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo14" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo14" runat="server" Text="Custom Field 14:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo14" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="320"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo15" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo15" runat="server" Text="Custom Field 15:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo15" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="330"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo16" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo16" runat="server" Text="Custom Field 16:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo16" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="340"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo17" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo17" runat="server" Text="Custom Field 17:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo17" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="350"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo18" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo18" runat="server" Text="Custom Field 18:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo18" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="360"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo19" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo19" runat="server" Text="Custom Field 19:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo19" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="370"></asp:TextBox>
                    </td>
                </tr>
                <tr id="pnlCustomInfo20" runat="server">
                    <td class="lblEditInd2">
                        <asp:Label ID="lblCustomInfo20" runat="server" Text="Custom Field 20:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="CustomInfo20" runat="server" MaxLength="255" ReadOnly="True" SkinID="ReadOnly"
                            Width="200px" TabIndex="380"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd2">Source:</td>
                    <td>
                        <asp:TextBox ID="Origin" runat="server" MaxLength="255" TabIndex="180" ReadOnly="True"
                            SkinID="ReadOnly" Width="200px"></asp:TextBox>
                    </td>
                </tr>
            </table>

    </asp:Panel>
</div>
<div class="pagefooter">
    <div id="footcommand">
        <asp:Button ID="lnkNew" CssClass="button" runat="server" OnClick="lnkNew_Click" CausesValidation="false"
            Text="New Transaction" />
        <asp:Button ID="lnkRecurring" CssClass="button" runat="server" OnClick="lnkRecurring_Click"
            CausesValidation="false" Text="Add Recurring" />
        <asp:Button ID="lnkChargeAgain" CssClass="button" runat="server" OnClick="lnkChargeAgain_Click"
            CausesValidation="false" Text="Charge Again" />
        <asp:Button ID="lnkAddToCV" CssClass="button" runat="server" Text="Add Customer To Vault"
            OnClick="lnkAddToCV_Click" />
        <asp:Button ID="lnkDummySettle" CssClass="button" runat="server" OnClick="lnkDummySettle_Click"
            Text="Settle" Visible="False" />
        <asp:Button ID="lnkOverride" CssClass="button" runat="server" OnClick="lnkOverride_Click"
            Text="Override" Visible="False" />

    </div>
</div>
<asp:Panel runat="server" ID="pnlReceipt" CssClass="receiptpanel">
    <table>
        <tr>
            <td>
                <uc1:wucEmail ID="WucEmail1" OnEmailSucceeded="WucEmail1_EmailSucceeded" runat="server" />
            </td>
            <td>
                <asp:HyperLink ID="lnkReceipt" CssClass="button" Target="_blank" runat="server">Print</asp:HyperLink>
            </td>
            <td id="tdConfirmation" visible="false" runat="server">
                <span style="color: Green;">
                    <asp:Literal ID="ltlConfirmation" Text="Receipt sent successfully" runat="server" /></span>
            </td>
        </tr>
    </table>
</asp:Panel>
