<%@ Page Language="C#" AutoEventWireup="true"
    Inherits="frmChangePassword" Title="Change Password" Codebehind="frmChangePassword.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Change Password</title>
</head>
<body>
    <form id="form1" runat="server" autocomplete="off">
        <div style="height: 500px">
            <br />
            <br />
            <br />
            <center>
                <div style="text-align:center; width: 390px">
                    <asp:Label ID="lblError" runat="server" Text="" CssClass="error" Visible="false"></asp:Label>
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
                    <br />
                </div>
                <br />
                <div class="roundmodule" style="width: 325px">
                    <div class="titlebar functional">
                        <h2>
                            Login</h2>
                    </div>
                    <div class="rmbody">
                        <div class="promo">
                            <br />
                            <table>
                                <tr>
                                    <td class="lblEdit">
                                        <strong>Old Password:</strong>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password">
                                        </asp:TextBox></td>
                                    <td>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtOldPassword"
                                            Display="None" ErrorMessage="Must enter your old password.">
                                        </asp:RequiredFieldValidator>&nbsp;
                                        <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToCompare="txtOldPassword"
                                            ControlToValidate="txtNewPassword" Display="None" ErrorMessage="New password cannot be the same as old password."
                                            Operator="NotEqual">
                                        </asp:CompareValidator></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        <strong>NewPassword:</strong></td>
                                    <td>
                                        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password">
                                        </asp:TextBox></td>
                                    <td>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtNewPassword" Display="None"/>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNewPassword"
                                            Display="None" ErrorMessage="Must enter a new password.">
                                        </asp:RequiredFieldValidator></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        <strong>Confirmation:</strong></td>
                                    <td>
                                        <asp:TextBox ID="txtConfirmation" runat="server" TextMode="Password">
                                        </asp:TextBox></td>
                                    <td>
                                        <asp:CompareValidator ID="CompareValidator1" runat="server" Display="None" ErrorMessage="Confirmation password does not match new password."
                                            ControlToCompare="txtNewPassword" ControlToValidate="txtConfirmation">
                                        </asp:CompareValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtConfirmation"
                                            Display="None" ErrorMessage="Must enter a confirmation.">
                                        </asp:RequiredFieldValidator></td>
                                </tr>
                                <tr>
                                    <td>
                                    </td>
                                    <td>
                                        <asp:Button ID="btnChange" runat="server" Text="Change" OnClick="btnChange_Click" />&nbsp;<asp:Button
                                            ID="btnCancel" runat="server" CausesValidation="False" Text="Cancel" OnClick="btnCancel_Click" /></td>
                                    <td>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <br style="clear: both;" />
                    </div>
                    <div class="rmfoot">
                    </div>
                </div>
            </center>
        </div>
    </form>
</body>
</html>
