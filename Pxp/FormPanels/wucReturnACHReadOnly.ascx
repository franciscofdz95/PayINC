<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucReturnACHReadOnly" Codebehind="wucReturnACHReadOnly.ascx.cs" %>

<div class="dialog">
<div style="text-align: left;">
            <br />
            <div class="pageheader">
                &nbsp;Transaction Information
                <hr class="line" />
            </div>
    <table width="100%" border="0" cellpadding="5" cellspacing="2">
        
        <tr>
            <td style="width: 130px" class="lblEdit">
                Trans ID:</td>
            <td>
                <asp:Label ID="TransID" runat="server" Text=""></asp:Label></td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Payment Type:</td>
            <td>
                <asp:Label ID="PaymentType" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Account Type:</td>
            <td>
                <asp:Label ID="BankAccountType" runat="server" Text=""></asp:Label></td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Routing Number:</td>
            <td>
                <asp:Label ID="RoutingNumber" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Account Number:</td>
            <td>
                <asp:Label ID="MaskedAccountNumber" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Name on Account:</td>
            <td>
                <asp:Label ID="AccountName" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Merchant Name:
            </td>
            <td>
                <asp:Label ID="MerchantName" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Return Reason:</td>
            <td>
                <asp:Label ID="ReasonDesc" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Posted Date:</td>
            <td>
                <asp:Label ID="PostedDate" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Return Date:</td>
            <td>
                <asp:Label ID="ReturnDate" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="lblEdit" style="width: 130px">
                Date Processed:</td>
            <td>
                <asp:Label ID="Processdate" runat="server"></asp:Label></td>
        </tr>
        </table>
        <br />
        <div class="pageheader">
                &nbsp;Order Information
                <hr class="line" />
            </div>
        <table>
        
        <tr>
            <td style="width: 130px" class="lblEdit">
                Amount:</td>
            <td>
                <asp:Label ID="Amount" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Reference Number:</td>
            <td>
                <asp:Label ID="ReferenceNumber" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="width: 130px" class="lblEdit">
                Description:</td>
            <td>
                <asp:Label ID="Description" runat="server" Text=""></asp:Label>
            </td>
        </tr>
    </table>
    <br />
</div>
</div> 
