<%@ Page Language="C#" AutoEventWireup="true" Inherits="frmAchReceipt" Codebehind="frmAchReceipt.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%--<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Receipt</title>
</head>
<body style="background-color: White; color: Black;">
    <form id="form1" runat="server">
        <div align="center">
            <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
                <table width="400">
                    <tr>
                        <td align="left" colspan="2">
                            <asp:Image ID="imgLogo" runat="server" Visible="False" /></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <asp:Label ID="lProfile" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <hr size="1" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            Auth agreement for pre-arranged payments
                            <br />
                            (ACH)<br />
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="left">
                            I,
                            <asp:Label ID="AccountName2" runat="server"></asp:Label>, do hereby authorize the
                            above named merchant to initiate a debit/credit, in the amount below, to my checking/saving
                            account at the depository financial institution (Bank) identified by the routing
                            number below and bank to debit same to such account. I acknowledge that I have received
                            service/goods in consideration hereof and I further agree that this authorization
                            shall be non-revocable.
                            <br />
                            <br />
                            I agree to pay merchant a returned item fee in accordance with the merchant's return
                            policy, which may be initiated to my account for the items returned unpaid.
                            <br />
                            <br />
                            I further acknowledge that I have completely read, understand, and received a copy
                            of this agreement.<br />
                            <br />
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            Posted Date:
                        </td>
                        <td align="left">
                            <asp:Label ID="PostedDate" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            Trans Type:
                        </td>
                        <td align="left">
                            <asp:Label ID="TransTypeDesc" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            Trans ID:</td>
                        <td align="left">
                            <asp:Label ID="TransID" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            Routing Number:</td>
                        <td align="left">
                            <asp:Label ID="RoutingNumber" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            Account Number:</td>
                        <td align="left">
                            <asp:Label ID="MaskedAccountNumber" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            Account Name:</td>
                        <td align="left">
                            <asp:Label ID="AccountName" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            Amount:</td>
                        <td align="left">
                            <asp:Label ID="Amount" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            Reference Number #:</td>
                        <td align="left">
                            <asp:Label ID="ReferenceNumber" runat="server" Text=""></asp:Label></td>
                    </tr>
                      <tr>
                        <td align="left">
                            PO Number:</td>
                        <td align="left">
                            <asp:Label ID="PurchaseCode" runat="server" Text=""></asp:Label></td>
                    </tr>                    
                    <tr>
                        <td align="left">
                            Date to process:</td>
                        <td align="left">
                            <asp:Label ID="NextProcessDate" runat="server" Text=""></asp:Label></td>
                    </tr>
                    <tr>
                        <td align="left">
                            <br />
                            Signature</td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td height="60">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            Thank You!</td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </form>
</body>
</html>--%>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Receipt</title>
</head>
<body style="background-color: White; color: Black;">
    <form id="form1" runat="server">
        <br />
        <br />
        <br />
        <asp:Literal runat="server" ID="litEntire"></asp:Literal>
    </form>
</body>
</html>