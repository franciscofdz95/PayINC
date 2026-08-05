<%@ Page Language="C#" AutoEventWireup="true"
    Inherits="frmChangePasswordNotification" Codebehind="~/web/SecureAdminForms/frmChangePasswordNotification.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Merchant Login</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="text-align: center; margin-top: 50px;">
            <h2>
                <strong>
                    <asp:Label ID="lblMessage" runat="server" Text="Label"></asp:Label></strong></h2>
            <p>
                <asp:Button ID="btnChangeNow" runat="server" Text="Change Now" OnClick="btnChangeNow_Click" />&nbsp;<asp:Button
                    ID="btnChangeLater" runat="server" Text="Change Later" OnClick="btnChangeLater_Click" />
            </p>
        </div>
    </form>
</body>
</html>
