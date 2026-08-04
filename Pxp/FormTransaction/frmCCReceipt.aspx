<%@ Page Language="C#" AutoEventWireup="true" Inherits="frmCCReceipt" CodeBehind="frmCCReceipt.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Receipt</title>
</head>
<body style="background-color: White; color: Black;">
    <form id="form1" runat="server">
    <asp:Label ID="lblDescription" runat="server"></asp:Label>
    <div align="center">
        <asp:Literal ID="EmailContent" runat="server"></asp:Literal>
    </div>
    </form>
</body>
</html>
