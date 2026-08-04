<%@ Page Language="C#" AutoEventWireup="true" Inherits="FormHome_frmHome" Codebehind="frmHome.aspx.cs" %>

<%@ Register Src="~/FormPanels/wucNav.ascx" TagName="wucNav" TagPrefix="uc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Untitled Page</title>
</head>
<body id="mps-interior">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="mps-siteContain">
            <div id="mps-header">
                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td>
                            <asp:Image ID="imgLogo" runat="server" ImageUrl="~/Images/logo.jpg" />
                        </td>
                        <td align="right">
                            <table border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td align="right">
                                        <asp:Label ID="lblTitle" runat="server" Text="" Font-Size="12px"></asp:Label>
                                    </td>
                                    <td>
                                        <div id="mps-primaryNavigation">
                                            <ul>
                                                <li>
                                                    <asp:HyperLink ID="lnkSelectMerchant" NavigateUrl="~/FormProfile/frmSelectMerchant.aspx"
                                                        runat="server" Visible="false">Merchants</asp:HyperLink></li>
                                                <li>
                                                    <asp:LinkButton ID="lnkLogout" runat="server" CausesValidation="false">Logout</asp:LinkButton></li>
                                            </ul>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
            <div class="head-row2">
                <div id="mps-secondaryNavigation1">
                    <ul>
                        <li>
                            <asp:HyperLink ID="lnkHome" NavigateUrl="~/FormHome/frmDesktop.aspx" runat="server">Desktop</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkTerminal" NavigateUrl="~/frmDevelopers.aspx" runat="server">Virtual Terminal</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkDevelopers" NavigateUrl="~/frmDevelopers.aspx" runat="server">Reports</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="HyperLink2" NavigateUrl="~/frmDevelopers.aspx" runat="server">Administration</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkResources" NavigateUrl="~/frmResources.aspx" runat="server">Resources</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkNews" NavigateUrl="~/FormHome/frmNews.aspx" runat="server">News</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkAlerts" NavigateUrl="~/FormHome/frmAlerts.aspx" runat="server">Alerts</asp:HyperLink></li>
                        <li>
                            <asp:HyperLink ID="lnkSupport" NavigateUrl="~/NotLoggedIn/frmSupport.aspx" runat="server">Help</asp:HyperLink></li>
                    </ul>
                </div>
            </div>
            <div id="mps-content" class="mps-clearfix">
                <span class="mps-clearfix roundTop section-title1">
                    <asp:Label ID="lblPageTitle" runat="server" Text="Welcome to Payment XP"></asp:Label>
                </span>
                <div id="mps-primaryContent1" class="roundBottom">
                    <br />
                    <table align="center">
                        <tr>
                            <td align="center">
                                <div style="width: 165px; height: 25px; text-align: center; border: solid 1px black;
                                    font-size: 15px;">
                                    <div class="title" >
                                    <a id="A12" runat="server" href="../FormTransaction/frmPostSale.aspx" style="">Virtual
                                        Terminal </a>
                                        </div>
                                </div>
                            </td>
                            <td align="center" style="padding: 15px;">
                                <div style="width: 165px; height: 25px; text-align: center; border: solid 1px black;
                                    padding-top: 5px; font-size: 15px;">
                                    <a id="A13" runat="server" href="../FormTransaction/frmPostSale.aspx" style="">Reports</a>
                                </div>
                            </td>
                            <td align="center" style="padding: 15px;">
                                <div style="width: 165px; height: 25px; text-align: center; border: solid 1px black;
                                    padding-top: 5px; font-size: 15px;">
                                    <a id="A14" runat="server" href="../FormTransaction/frmPostSale.aspx" style="">Administration</a>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a runat="server" href="../FormTransaction/frmPostSale.aspx">Post Sale</a></div>
                                </div>
                            </td>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A1" runat="server" href="../FormTransaction/frmPostSale.aspx">Account Summary</a></div>
                                </div>
                            </td>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A2" runat="server" href="../FormProfile/frmProfile.aspx">Profile</a></div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A3" runat="server" href="../FormTransaction/frmPostCredit.aspx" style="">Post
                                            Credit</a></div>
                                </div>
                            </td>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A4" runat="server" href="../FormTransaction/frmPostSale.aspx" style="">Chargeback
                                            Summary</a></div>
                                </div>
                            </td>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A5" runat="server" href="../FormProfile/frmCustomers.aspx" style="">Customers</a></div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A6" runat="server" href="../FormTransaction/frmPostRecurring.aspx" style="">Post
                                            Recurring</a></div>
                                </div>
                            </td>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A7" runat="server" href="../FormTransaction/frmPostSale.aspx" style="">Monthly
                                            Thresholds</a></div>
                                </div>
                            </td>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A8" runat="server" href="../FormProfile/frmChangePassword.aspx?PostBackURL=~/FormProfile/frmProfile.aspx"
                                            style="">Change Password</a></div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A9" runat="server" href="../FormTransaction/frmPostSale.aspx" style="">Transaction
                                            Search</a></div>
                                </div>
                            </td>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A10" runat="server" href="../FormTransaction/frmPostSale.aspx" style="">ACH Reports</a></div>
                                </div>
                            </td>
                            <td align="center">
                                <div style="background: url('../Images/bg12.jpg'); background-repeat: no-repeat;
                                    width: 175px; height: 83px; text-align: center; padding-top: 5px;">
                                    <div class="title" style="padding-top: 20px;">
                                        <a id="A11" runat="server" href="../FormProfile/frmAddUser.aspx" style="">Add User</a></div>
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div id="mps-footer" class="mps-clearfix">
                <center>
                    Version 3.1&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp; <span>
                        <asp:HyperLink ID="HyperLink1" TabIndex="1000" NavigateUrl="~/TermofUse.htm" Target="_blank"
                            runat="server">Terms of Use</asp:HyperLink></span>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
                    <span>
                        <asp:HyperLink ID="HyperLink4" TabIndex="1000" NavigateUrl="https://www.paysafe.com/en/paysafegroup/comprehensive-privacy-policy/"
                            Target="_blank" runat="server">Privacy Notice</asp:HyperLink></span>
                </center>
            </div>
        </div>
    </form>
</body>
</html>
