<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBInfoBlock" Codebehind="wucCBInfoBlock.ascx.cs" %>
<%@ Register Src="wucCBHistoryGrid.ascx" TagName="wucCBHistoryGrid" TagPrefix="uc2" %>

<style>
.tooltip {
  position: relative;
  display: inline-block;
  border-bottom: 1px dotted black;
}

.tooltip .tooltiptext {
  visibility: hidden;
  width: 120px;
  background-color: black;
  color: #fff;
  text-align: center;
  border-radius: 6px;
  padding: 5px 0;

  /* Position the tooltip */
  position: absolute;
  z-index: 1;
}

.tooltip:hover .tooltiptext {
  visibility: visible;
}
</style>

<asp:HiddenField ID="hidUID" Value="" runat="server" />
<asp:HiddenField ID="hidMerchantID" Value="" runat="server" />
<asp:Panel runat="server" CssClass="infoblockfs" ID="pnlDetails">
    <asp:Panel runat="server" ID="pnlInfo" Visible="false">
        <asp:Literal runat="server" ID="litInfo"></asp:Literal>
    </asp:Panel>
    <asp:Panel runat="server" ID="pnlDisputeDetails" CssClass="cbmessage" Style="margin: 10px 0px;">
        <b>
            <asp:Label runat="server" ID="lblCBR"></asp:Label>
        </b>
        <ul>
            <asp:Literal runat="server" ID="litDetails"></asp:Literal>
        </ul>
    </asp:Panel>
    <fieldset>
        <legend>Case Information</legend>
        <table cellpadding="5" width="100%" class="infoblock">
            <tr>
                <td class="outer">
                    <table>
                        <tr>
                            <td class="left">
                                Case Number:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CaseNumber"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="left">
                                Case Status:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CBCaseStatusName"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="left">
                                <asp:Label runat="server" ID="lblCBCaseType"></asp:Label>
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="ReportDate"></asp:Label></td>
                        </tr>
                         <tr>
                            <td class="left">
                                Case Date:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CaseDate"></asp:Label></td>
                        </tr>
                         <tr>
                            <td class="left tooltip">
                                 Recommended Respond By Date:
                                <span class="tooltiptext">Recommended Respond By date may be past but you can dispute case until Dispute button is disabled however, there is no guarantee it will be processed by the bank.</span>
                               
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="RecommendedRespondByDate"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="left">
                                Respond By Date:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="RespondByDate"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="left">
                                Case Type:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CBType"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td class="outer">
                    <table>
                        <tr>
                            <td class="left">
                               Reference Number:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="ReferenceNumber"></asp:Label>
                            </td>
                        </tr>
                       <%-- <tr>
                            <td class="left">
                                Reference Number:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CBReferenceNumber"></asp:Label>
                            </td>
                        </tr>--%>
                        <tr>
                            <td class="left">
                                Reason Code:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CBReasonCode"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="left">
                                Reason Description:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CBReasonDesc"></asp:Label>
                            </td>
                        </tr>

                         <tr>
                            <td class="left">
                                CBCaseID:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CBCaseID"></asp:Label>
                            </td>
                        </tr>


                    </table>
                </td>
            </tr>
        </table>
    </fieldset>
    <fieldset>
        <legend>Transaction Information</legend>
        <table cellpadding="5" width="100%" class="infoblock">
            <tr>
                <td class="outer">
                    <table>
                        <tr>
                            <td class="left">
                                Card Type:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CardType"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="left">
                                Card Number:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CardNumber"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
                <td class="outer">
                    <table>
                        <tr>
                            <td class="left">
                                Sale Date:</td>
                            <td class="right">
                                <asp:Label runat="server" ID="TransDate"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="left">
                                Amount:
                            </td>
                            <td class="right">
                                <asp:Label runat="server" ID="CBAmount"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="left">
                                <%-- Auth Code:--%>
                            </td>
                            <td class="right">
                                <%--<asp:Label runat="server" ID="AuthCode"></asp:Label>--%>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </fieldset>
    <fieldset>
        <legend>Credit Card History</legend>
        <%-- <div id="accounthistory"></div>--%>
        <uc2:wucCBHistoryGrid ID="WucCBHistoryGrid1" runat="server"></uc2:wucCBHistoryGrid>
    </fieldset>
    <fieldset id="fsActivity" runat="server">
        <legend>Activity Log</legend>
        <asp:GridView ID="GridView2" CssClass="mGrid" Font-Names="Verdana" CellPadding="3"
            runat="server" AutoGenerateColumns="False">
            <AlternatingRowStyle CssClass="alt" />
            <Columns>
                <asp:BoundField DataField="CreatedDate" HeaderText="Activity Date" />
                <asp:BoundField DataField="CBcaseStatusNameNice" HeaderText="Case Status" />
                <asp:BoundField DataField="UserUID" HeaderText="UserUID" Visible="False" />
                <asp:BoundField DataField="Notes" HeaderText="Notes" />
            </Columns>
        </asp:GridView>
        &nbsp;
    </fieldset>
    <asp:Panel runat="server" ID="pnlPaymentXP" Visible="false">
        <fieldset id="Fieldset1" runat="server">
            <legend>Payment XP Details</legend>
            <br />
            <div>
                &nbsp;<b>Customer Information</b>
                <hr class="line" />
            </div>
            <table width="100%" border="0" cellpadding="0" cellspacing="2" class="infoblock">
                <tr>
                    <td class="outer">
                        <table>
                            <tr>
                                <td class="left">
                                    Trans ID:</td>
                                <td>
                                    <asp:Label ID="TransID" runat="server" Width="200px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="left">
                                    Customer ID:
                                </td>
                                <td>
                                    <asp:Label ID="CustomerID" runat="server" Width="200px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="left">
                                    First Name:</td>
                                <td>
                                    <asp:Label ID="BillingFirstName" runat="server" Width="200px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="left">
                                    Address:</td>
                                <td>
                                    <asp:Label ID="BillingAddress" runat="server" Width="200px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="left">
                                    State:</td>
                                <td>
                                    <asp:Label ID="BillingState" runat="server" Width="200px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="left">
                                    Phone:</td>
                                <td>
                                    <asp:Label ID="BillingPhone" runat="server" Width="200px"></asp:Label></td>
                            </tr>
                        </table>
                    </td>
                    <td>
                        <table>
                            <tr>
                                <td class="left">
                                    Reference Number:
                                </td>
                                <td>
                                    <asp:Label ID="ReferenceNumber1" runat="server" Width="200px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="left" style="width: 120px">
                                    Customer Name:</td>
                                <td>
                                    <asp:Label ID="CustomerName" runat="server" Width="200px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="left">
                                    Last Name:</td>
                                <td>
                                    <asp:Label ID="BillingLastName" runat="server" Width="200px"></asp:Label>
                                </td>
                            </tr>
                            <%--<tr>
                                <td class="left">
                                    City:</td>
                                <td>
                                    <asp:Label ID="BillingCity" runat="server" Width="200px"></asp:Label></td>
                            </tr>--%>
                            <tr>
                                <td class="left">
                                    Zip:</td>
                                <td>
                                    <asp:Label ID="BillingZip" runat="server" Width="200px"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="left">
                                    Email:</td>
                                <td>
                                    <asp:Label ID="BillingEmail" runat="server" Width="200px"></asp:Label></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <br />
            <div>
                &nbsp;<b>Additional Information</b>
                <hr class="line" />
            </div>
            <table width="100%" border="0" cellpadding="0" cellspacing="" class="infoblock">
                <tr>
                    <td valign="top" class="outer">
                        <table width="100%" border="0" cellpadding="0" cellspacing="2">
                            <tr id="pnlCustomInfo1" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo1" runat="server" Text="Custom Field 1:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo1" runat="server" TabIndex="180" Width="200px"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo2" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo2" runat="server" Text="Custom Field 2:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo2" runat="server" Width="200px" TabIndex="190"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo3" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo3" runat="server" Text="Custom Field 3:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo3" runat="server" Width="200px" TabIndex="200"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo4" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo4" runat="server" Text="Custom Field 4:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo4" runat="server" Width="200px" TabIndex="210"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo5" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo5" runat="server" Text="Custom Field 5:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo5" runat="server" Width="200px" TabIndex="220"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo6" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo6" runat="server" Text="Custom Field 6:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo6" runat="server" Width="200px" TabIndex="230"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo7" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo7" runat="server" Text="Custom Field 7:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo7" runat="server" Width="200px" TabIndex="240"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo8" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo8" runat="server" Text="Custom Field 8:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo8" runat="server" Width="200px" TabIndex="250"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo9" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo9" runat="server" Text="Custom Field 9:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo9" runat="server" Width="200px" TabIndex="260"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo10" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo10" runat="server" Text="Custom Field 10:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo10" runat="server" Width="200px" TabIndex="270"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo11" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo11" runat="server" Text="Custom Field 11:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo11" runat="server" Width="200px" TabIndex="280"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo12" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo12" runat="server" Text="Custom Field 12:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo12" runat="server" Width="200px" TabIndex="300"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo13" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo13" runat="server" Text="Custom Field 13:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo13" runat="server" Width="200px" TabIndex="310"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo14" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo14" runat="server" Text="Custom Field 14:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo14" runat="server" Width="200px" TabIndex="320"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo15" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo15" runat="server" Text="Custom Field 15:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo15" runat="server" Width="200px" TabIndex="330"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo16" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo16" runat="server" Text="Custom Field 16:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo16" runat="server" Width="200px" TabIndex="340"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo17" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo17" runat="server" Text="Custom Field 17:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo17" runat="server" Width="200px" TabIndex="350"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo18" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo18" runat="server" Text="Custom Field 18:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo18" runat="server" Width="200px" TabIndex="360"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo19" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo19" runat="server" Text="Custom Field 19:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo19" runat="server" Width="200px" TabIndex="370"></asp:Label>
                                </td>
                            </tr>
                            <tr id="pnlCustomInfo20" runat="server">
                                <td class="left">
                                    <asp:Label ID="lblCustomInfo20" runat="server" Text="Custom Field 20:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="CustomInfo20" runat="server" Width="200px" TabIndex="380"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top" class="outer">
                        <table width="100%" border="0" cellpadding="0" cellspacing="2">
                            <tr>
                                <td class="left">
                                    Settle Date:</td>
                                <td>
                                    <asp:Label ID="SettleDate" runat="server" TabIndex="180" Width="200px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="left">
                                    Void Date:</td>
                                <td>
                                    <asp:Label ID="VoidDate" runat="server" TabIndex="180" Width="200px"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="left">
                                    Refund Date:</td>
                                <td>
                                    <asp:Label ID="RefundDate" runat="server" TabIndex="180" Width="200px"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel runat="server" ID="pnlDisputeInstructions" CssClass="cbmessage" Style="margin: 10px 0px;"
        Visible="false">
        <b>Dispute Instructions:</b>
        <p>
            For the greatest possibility of winning this case, please submit as much of the
            suggested documentation listed below. Also, attach and describe any additional information
            you feel is relevant to this case as well.
        </p>
        
        <asp:Literal runat="server" ID="litInstructions"></asp:Literal>
        
    </asp:Panel>
   
</asp:Panel>

