<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmAchResubmit" Title="ACH Resubmit" Codebehind="frmAchResubmit.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
        <div style="text-align: left;">
            <br />
            <div class="pageheader">
                &nbsp;Payment Information
                <hr class="line" />
            </div>
            <table width="100%" cellpadding="5">
                <tr>
                    <td class="lblEditInd">
                        Original Trans ID:</td>
                    <td>
                        <asp:Label ID="TransID" runat="server" Text="Label"></asp:Label></td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Original Payment Type:</td>
                    <td>
                        <asp:Label ID="lblPaymentType" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Account Type:</td>
                    <td>
                        <asp:DropDownList ID="cboBankAccountType" runat="server">
                            <asp:ListItem Value="1">Checking</asp:ListItem>
                            <asp:ListItem Value="2">Savings</asp:ListItem>
                        </asp:DropDownList></td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Routing Number:</td>
                    <td>
                        <asp:TextBox ID="RoutingNumber" runat="server" MaxLength="9" TabIndex="30"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="RoutingNumber"
                            Display="Dynamic" ErrorMessage="Invalid Bank Routing No" ValidationExpression="^(0[1-9]|1[0-2]|2[1-9]|3[0-2]|6[4-7])(\d{7})$"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                ID="RequiredFieldValidator1" runat="server" ControlToValidate="RoutingNumber"
                                Display="Dynamic" ErrorMessage="Please enter routing number"></asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Account Number:</td>
                    <td>
                        <asp:TextBox ID="AccountNumber" runat="server" MaxLength="17" TabIndex="40"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="AccountNumber"
                            Display="Dynamic" ErrorMessage="Invalid Account No" ValidationExpression="^\d+$"></asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                ID="RequiredFieldValidator2" runat="server" ControlToValidate="AccountNumber"
                                Display="Dynamic" ErrorMessage="Please enter account number"></asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Name on Account:</td>
                    <td>
                        <asp:Label ID="AccountName" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Merchant Name:
                    </td>
                    <td>
                        <asp:Label ID="MerchantName" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Process Date:</td>
                    <td>
                        <asp:TextBox ID="NextProcessDate" runat="server" Width="130px"></asp:TextBox>
                        <cc1:CalendarExtender ID="cetdCal" runat="server" Enabled="True" PopupButtonID="imgNextProcessDate"
                            TargetControlID="NextProcessDate">
                        </cc1:CalendarExtender>
                        <asp:ImageButton ID="imgNextProcessDate" runat="Server" AlternateText="Click to show calendar"
                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="NextProcessDate"
                            Display="Dynamic" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                            MinimumValue="1/1/2000" Type="Date"></asp:RangeValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="NextProcessDate"
                            Display="Dynamic" ErrorMessage="Please enter Process Date."></asp:RequiredFieldValidator>
                    </td>
                    <td>
                    </td>
                </tr>
                </table>
                <div class="pageheader">
                &nbsp;Order Information
                <hr class="line" />
                </div>
                <table>
                
                <tr>
                    <td class="lblEditInd">
                        Amount:</td>
                    <td>
                        <asp:Label ID="Amount" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Reference Number:</td>
                    <td>
                        <asp:Label ID="ReferenceNumber" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Description:</td>
                    <td>
                        <asp:Label ID="Description" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Email:</td>
                    <td>
                        <asp:Label ID="Email" runat="server" Text=""></asp:Label>
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
            <br />
            <div style="width: 100%">
                <center>
                    <asp:Button ID="btnBack" runat="server" Text="Cancel Resubmit" OnClick="btnBack_Click"
                        CausesValidation="False" />
                    &nbsp;
                    <asp:Button ID="btnRefund" runat="server" Text="Resubmit Transaction" OnClick="btnRefund_Click" />
                </center>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
