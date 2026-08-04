<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmTransactionDetail" Title="Transaction Detail"
    CodeBehind="frmTransactionDetail.aspx.cs" %>

<%@ Register Src="../FormPanels/wucACHGrid2.ascx" TagName="wucACHGrid2" TagPrefix="uc3" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../FormPanels/wucCCGrid2.ascx" TagName="wucCCGrid2" TagPrefix="uc2" %>
<%--<%@ Register Assembly="Infragistics2.WebUI.WebResizingExtender.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        Please select your search within 90 day increments. This report will display all processed transactions. To view more details, click on the transaction ID.
        <asp:Label ID="lblNote" runat="server" EnableViewState="false">Note: The search range must be no greater than 90 day increments.</asp:Label> 
    </asp:Panel>
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    <uc2:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
        <table width="100%">
            <tr>
                <td valign="top">
                    <table>
                        <tr>
                            <td class="lblEdit">
                                Payment Method:
                            </td>
                            <td>
                                <asp:DropDownList ID="PaymentMethod" runat="server" Width="125px" AutoPostBack="True"
                                    OnSelectedIndexChanged="PaymentMethod_SelectedIndexChanged">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                From:
                            </td>
                            <td>
                                <asp:TextBox ID="SearchBeginDate" runat="server" Width="120px"></asp:TextBox>
                                <cc1:CalendarExtender ID="calSearchBeginDate" runat="server" Enabled="True" PopupButtonID="imgSearchBeginDate"
                                    TargetControlID="SearchBeginDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgSearchBeginDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="From date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchBeginDate"
                                    Display="None" ErrorMessage="Please enter From date."></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                To:
                            </td>
                            <td>
                                <asp:TextBox ID="SearchEndDate" runat="server" Width="120px"></asp:TextBox>
                                <cc1:CalendarExtender ID="calSearchEndDate" runat="server" Enabled="True" PopupButtonID="imgSearchEndDate"
                                    TargetControlID="SearchEndDate">
                                </cc1:CalendarExtender>
                                <asp:ImageButton ID="imgSearchEndDate" runat="Server" AlternateText="Click to show calendar"
                                    CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2079"
                                    MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                                    Display="None" ErrorMessage="Please enter To date."></asp:RequiredFieldValidator>
                                <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Trans ID:
                            </td>
                            <td>
                                <asp:TextBox ID="TransID" runat="server" Width="120px"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="TransID"
                                    Display="None" ErrorMessage="Invalid TransID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Acct. Last 4 Digit:
                            </td>
                            <td>
                                <asp:TextBox ID="AccountNoLastFour" runat="server" Width="120px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Account Name:
                            </td>
                            <td>
                                <asp:TextBox ID="AccountName" runat="server" MaxLength="22" Width="120px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="lblEdit" valign="top">
                                Transaction Types:
                            </td>
                            <td>
                                <asp:CheckBoxList ID="TransTypeList" runat="server" RepeatColumns="2">
                                </asp:CheckBoxList>
                            </td>
                        </tr>
                    </table>
                </td>
                <td valign="top" style="width: 50%">
                    <fieldset>
                        <legend>Advanced Options</legend>
                        <asp:Panel ID="pnlAdvanceSearch" runat="server" Height="190px" ScrollBars="Vertical"
                            onscroll="SetDivPosition()">
                            <table class="advtable" style="table-layout:fixed">
                                <tr>
                                    <td class="lblEdit" style="width:33%">
                                        Amount:
                                    </td>
                                    <td style="width:67%">
                                        <asp:TextBox ID="Amount" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Account No:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="AccountNumber" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Status:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="StatusID" runat="server" Width="125px">
                                            <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="0">Open</asp:ListItem>
                                            <asp:ListItem Value="3">Cancelled</asp:ListItem>
                                            <asp:ListItem Value="4">Closed</asp:ListItem>
                                            <asp:ListItem Value="9">Returned</asp:ListItem>
                                            <asp:ListItem Value="8">Voided</asp:ListItem>
                                            <asp:ListItem Value="11">Rejected</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <%--Added code by Ashessh for PXP-8911--%>
                                <tr id="trResponseMsg" runat="server">
                                    <td class="lblEdit">
                                        ResponseMsg:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ResponseMessage" runat="server" Width="125px">                                            
                                        </asp:DropDownList>
                                    </td>
                                </tr> 
                                <tr>
                                    <td class="lblEdit">
                                        Ref. #:
                                    </td>
                                    <td class="fieldnote">
                                        <asp:TextBox ID="ReferenceNumber" runat="server" MaxLength="22" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Customer ID:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomerID" runat="server" MaxLength="50" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Customer Name:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomerName" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        <asp:Label ID="lblClerkID" runat="server" Text="Clerk ID:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="ClerkID" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Recur ID:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="RecurID" runat="server" Width="120px"></asp:TextBox>
                                        <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="RecurID"
                                            Display="None" ErrorMessage="Invalid RecurID" MaximumValue="2147483647" MinimumValue="1"
                                            Type="Integer"></asp:RangeValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Recur Only:
                                    </td>
                                    <td>
                                        <asp:CheckBox runat="server" ID="chkRecurOnly" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        <asp:Label ID="lblNextProcessDate" runat="server" Text="Process Date:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="NextProcessDate" runat="server" Width="100px"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" TargetControlID="NextProcessDate"
                                            PopupButtonID="imgNextProcessDate">
                                        </cc1:CalendarExtender>
                                        <asp:ImageButton runat="Server" ID="imgNextProcessDate" ImageUrl="~/images/Calendar_scheduleHS.png"
                                            AlternateText="Click to show calendar" CausesValidation="false" />
                                        <asp:RangeValidator ID="RangeValidator7" runat="server" ControlToValidate="NextProcessDate"
                                            Display="Dynamic" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                                            MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Credit ID:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CreditID" runat="server" Width="120px"></asp:TextBox>
                                        <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="CreditID"
                                            Display="None" ErrorMessage="Invalid CreditID" MaximumValue="2147483647" MinimumValue="1"
                                            Type="Integer"></asp:RangeValidator>
                                    </td>
                                </tr>
                                <tr runat="server">
                                    <td class="lblEdit">
                                        User:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="UserCreated" runat="server" Width="125px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Auth Code:
                                    </td>
                                    <td class="fieldnote">
                                        <asp:TextBox ID="AuthCode" runat="server" MaxLength="22" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo1" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo1" runat="server" Text="Custom 1:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo1" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo2" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo2" runat="server" Text="Custom 2:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo2" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo3" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo3" runat="server" Text="Custom 3:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo3" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo4" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo4" runat="server" Text="Custom 4:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo4" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo5" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo5" runat="server" Text="Custom 5:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo5" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo6" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo6" runat="server" Text="Custom 6:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo6" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo7" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo7" runat="server" Text="Custom 7:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo7" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo8" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo8" runat="server" Text="Custom 8:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo8" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo9" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo9" runat="server" Text="Custom 9:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo9" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo10" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo10" runat="server" Text="Custom 10:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo10" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo11" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo11" runat="server" Text="Custom 11:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo11" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo12" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo12" runat="server" Text="Custom 12:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo12" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo13" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo13" runat="server" Text="Custom 13:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo13" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo14" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo14" runat="server" Text="Custom 14:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo14" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo15" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo15" runat="server" Text="Custom 15:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo15" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo16" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo16" runat="server" Text="Custom 16:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo16" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo17" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo17" runat="server" Text="Custom 17:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo17" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo18" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo18" runat="server" Text="Custom 18:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo18" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo19" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo19" runat="server" Text="Custom 19:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo19" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCustomInfo20" runat="server">
                                    <td class="lblEdit">
                                        <asp:Label ID="lblCustomInfo20" runat="server" Text="Custom 20:"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="CustomInfo20" runat="server" Width="120px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="pnlCurrency" runat="server" visible="false">
                                    <td class="lblEdit">
                                        Currency:
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="Currency" runat="server" Width="125px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                
                                <asp:Panel runat="server" ID="pnlCard">
                                    <tr>
                                        <td class="lblEdit" valign="top">
                                            Card Types:
                                        </td>
                                        <td>
                                            <asp:CheckBoxList ID="CardTypeList" runat="server" RepeatColumns="2">
                                            </asp:CheckBoxList>
                                        </td>
                                    </tr>
                                </asp:Panel>
                            </table>
                        </asp:Panel>
                    </fieldset>
                </td>
            </tr>
        </table>
        <div class="pagefooter">
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" runat="server" CssClass="button" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                                CssClass="button" ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"
                                CausesValidation="False" />
                        </center>
                    </td>
                    <td align="right">
                        Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                            <asp:ListItem Selected="True">10</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>50</asp:ListItem>
                            <asp:ListItem>100</asp:ListItem>
                            <asp:ListItem>250</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <asp:MultiView ID="MultiView1" runat="server">
        <asp:View ID="vwACH" runat="server">
            <uc3:wucACHGrid2 ID="grdACHSales" runat="server" />
        </asp:View>
        <asp:View ID="vwCC" runat="server">
            <uc2:wucCCGrid2 ID="grdCCSales" runat="server" />
        </asp:View>
    </asp:MultiView>
    <script language="javascript" type="text/javascript">
        var IsPostBack = '<%=IsPostBack.ToString() %>';
        window.onload = function () {
            var strCook = document.cookie;
            if (strCook.indexOf("!~") != 0) {
                var intS = strCook.indexOf("!~");
                var intE = strCook.indexOf("~!");
                var strPos = strCook.substring(intS + 2, intE);
                if (IsPostBack == 'True') {
                    document.getElementById("<%=pnlAdvanceSearch.ClientID %>").scrollTop = strPos;
                }
                else {
                    document.cookie = "yPos=!~0~!";
                }
            }
        }
        function SetDivPosition() {
            var intY = document.getElementById("<%=pnlAdvanceSearch.ClientID %>").scrollTop;
            document.cookie = "yPos=!~" + intY + "~!";
        }    
    </script>
</asp:Content>
