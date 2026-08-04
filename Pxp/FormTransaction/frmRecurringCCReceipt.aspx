<%@ Page Language="C#" AutoEventWireup="true" Inherits="frmRecurringCCReceipt" Codebehind="frmRecurringCCReceipt.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body style="background-color:White;Color:Black;">
    <form id="form1" runat="server">
  <div align="center">
  
      <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
    <table width="400">
    <tr>
    <td align="left"  colspan="2">
        <asp:Image ID="imgLogo" runat="server" Visible="False" /></td>
    </tr>
    <tr>
    <td align="center"  colspan="2">
        <asp:Label ID="lProfile" runat="server" Text=""></asp:Label>
    </td>
    </tr>
    <tr>
    <td  colspan="2">
    <hr size="1" /> 
    </td>
    </tr>
    <tr>
    <td align="center"  colspan="2">
    Auth agreement for pre-arranged payments <br />(Credit Card)<br /><br />
    </td>
    </tr>
    <tr>
    <td colspan="2" align="left">I, 
        <asp:Label ID="AccountName2" runat="server"></asp:Label>, do hereby authorize the above named merchant to initiate a charge in the amount below.  I acknowledge that I have received service/goods in consideration hereof and I further agree that this authorization shall be non-revocable.
        <br /> <br />
        
        I further acknowledge that I have completely read, understand, and received a copy of this agreement.<br /><br /> <br /> 
    </td>
    </tr>
    
    <tr>
    <td align="left">
    Posted Date:
    </td>
    <td align="left"><asp:Label ID="PostedDate" runat="server" Text=""></asp:Label></td>
    </tr>
        <tr>
            <td align="left">
                Trans ID:</td>
            <td align="left">
                <asp:Label ID="TransID" runat="server" Text=""></asp:Label></td>
        </tr>
    <tr>
   <td align="left">Account Number:</td>
   <td align="left"><asp:Label ID="CardNumberMask" runat="server" Text=""></asp:Label></td>
    </tr>
        <tr>
            <td align="left">
                Account Name:</td>
            <td align="left">
                <asp:Label ID="AccountName" runat="server" Text=""></asp:Label></td>
        </tr>
    <tr>
   <td align="left">Amount:</td>
   <td align="left"> <asp:Label ID="Amount" runat="server" Text=""></asp:Label></td>
    </tr>
    <tr>
   <td align="left">Reference Number #:</td>
   <td align="left"><asp:Label ID="ReferenceNumber" runat="server" Text=""></asp:Label></td>
    </tr>
    
        <tr>
            <td align="left">
                Schedule Option:</td>
            <td align="left">
                <asp:Label ID="ScheduleDescription" runat="server" Text=""></asp:Label></td>
        </tr>
        <tr>
            <td align="left">
                Start Date:</td>
            <td align="left">
                <asp:Label ID="StartDate" runat="server" Text=""></asp:Label></td>
        </tr>
        <tr>
            <td align="left">
                End Date:</td>
            <td align="left">
                <asp:Label ID="EndDate" runat="server" Text=""></asp:Label></td>
        </tr>
     <tr>
   <td align="left"> <br />Signature</td>
   <td></td>
    </tr>
    <tr>
    <td height="60">
    </td>
    </tr>
    <tr>
    <td></td>
    <td>Thank You!</td>
    </tr>
    </table>

      </asp:Panel>
    </div>
    </form>
</body>
</html>
