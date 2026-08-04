<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucTransactionCCRecurringReadOnly" Codebehind="wucTransactionCCRecurringReadOnly.ascx.cs" %>

<script type="text/javascript">

    function OpenNewWindow(page)
    {
        window.open(page,null,'toolbar=yes, location=no, directories=no, status=no, menubar=no, scrollbars=yes, resizable=no, copyhistory=no');
    }
    
    function PrintRecurringReceipt()
    {   
        var TransID = document.getElementById('ctl00_ContentPlaceHolder1_dlgRecurring_tmpl_pnlRecurring_TransID');
        
        //If null try again        
        if (TransID == null)
            TransID = document.getElementById('ctl00_ContentPlaceHolder1_pnlACHRecurring_TransID');            
            
        OpenNewWindow('../FormTransaction/frmRecurringCCReceipt.aspx?RecurID=' + TransID.value);
    }    
    
</script>

<div style="text-align: left;">
    <br />
    <div class="pageheader">
        &nbsp;Credit Card Transaction Results
        <hr class="line" />
    </div>
    <table width="100%" border="0" cellpadding="0" cellspacing="2">
        <tr>
            <td class="lblEditInd2">
                Recur ID:</td>
            <td>
                <asp:TextBox ID="TransID" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            <td class="lblEditInd2">
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                Merchant Name:
            </td>
            <td>
                <asp:TextBox ID="MerchantName" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
            <td class="lblEditInd2">
                Posted Date:</td>
            <td>
                <asp:TextBox ID="PostedDate" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
        </tr>
    </table>
    <br />
    <div class="pageheader">
        &nbsp;Payment/Authorization Information
        <hr class="line" />
    </div>
    <table width="100%" border="0" cellpadding="0" cellspacing="2">
        <tr>
            <td class="lblEditInd2">
                Card Number:</td>
            <td>
                <asp:TextBox ID="CardNumberMask" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
            <td class="lblEditInd2">
                Expiration Date:</td>
            <td>
                <asp:TextBox ID="CardExpDateMMYY" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
        </tr>
    </table>
    <br />
    <div class="pageheader">
        Order Information
        <hr class="line" />
    </div>
    <table width="100%" border="0" cellpadding="0" cellspacing="2">
        <tr>
            <td class="lblEditInd2">
                Amount:</td>
            <td>
                <asp:TextBox ID="Amount" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
            <td class="lblEditInd2">
                Reference Number:</td>
            <td>
                <asp:TextBox ID="ReferenceNumber" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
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
            <td class="lblEditInd2">
                Customer ID:
            </td>
            <td>
                <asp:TextBox ID="CustomerID" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
            <td class="lblEditInd2">
                Customer Name:</td>
            <td>
                <asp:TextBox ID="CustomerName" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                First Name:</td>
            <td>
                <asp:TextBox ID="BillingFirstName" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            <td class="lblEditInd2">
                Last Name:</td>
            <td>
                <asp:TextBox ID="BillingLastName" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                Address:</td>
            <td>
                <asp:TextBox ID="BillingAddress" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            <td class="lblEditInd2">
                City:</td>
            <td>
                <asp:TextBox ID="BillingCity" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                State:</td>
            <td>
                <asp:TextBox ID="BillingState" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            <td class="lblEditInd2">
                Zip:</td>
            <td>
                <asp:TextBox ID="BillingZip" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                Phone:</td>
            <td>
                <asp:TextBox ID="BillingPhone" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
            <td class="lblEditInd2">
                Email:</td>
            <td>
                <asp:TextBox ID="BillingEmail" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox></td>
        </tr>
    </table>
    <br />
    <div class="pageheader">
        &nbsp;Schedule Information
        <hr class="line" />
    </div>
    <table width="100%" border="0" cellpadding="0" cellspacing="2">
        <tr>
            <td align="left" style="width: 130px" class="lblEditInd2">
                Schedule Option:</td>
            <td align="left">
                <asp:TextBox ID="ScheduleDescription" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
            <td style="width: 130px" class="lblEditInd2">
                Next Charge Date:</td>
            <td>
                <asp:TextBox ID="ScheduleDate" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td align="left" class="lblEditInd2">
                Start Date:</td>
            <td align="left">
                <asp:TextBox ID="StartDate" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
            <td align="left" class="lblEditInd2">
                End Date:</td>
            <td align="left">
                <asp:TextBox ID="EndDate" runat="server" ReadOnly="True" SkinID="ReadOnly"></asp:TextBox>
            </td>
        </tr>
    </table>
    <br />
    <div class="pagefooter">
        <table>
            <tr>
                <td>
                    <asp:Button ID="lnkNew" runat="server" OnClick="lnkNew_Click" CssClass="button" Text="New Transaction" />
                    <asp:Button ID="lnkAddRecurring" runat="server" Text="Add To Customer Vault" CssClass="button" OnClick="lnkAddRecurring_Click" />
                </td>
            </tr>
        </table>
    </div>
    Receipt:
    <asp:HyperLink ID="lnkReceipt" Target="_blank" runat="server">Print</asp:HyperLink>
</div>
