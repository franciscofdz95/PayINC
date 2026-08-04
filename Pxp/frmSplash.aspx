<%@ Page Language="C#" AutoEventWireup="true" Inherits="frmSplash" Codebehind="frmSplash.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
    
/* Alerts */
.mpsalerts
{
	width: 800px;
	margin: 7px auto;
	background-color: white;
	padding-top: 10px;
}

.mpsalerts .mpsheader
{
	height: 100px;
	width: 800px;
}

.mpsalerts .mpsbody
{
	width: 750px;
	margin: 0px auto;
	padding-top: 20px;
	color:black;
}

.mpsalerts .mpsfooter
{
	height: 200px;
	width: 800px;
}
    </style>
</head>
<body style="background-color: #ababab;">
    <form id="form1" runat="server">
        <asp:Panel runat="server" ID="pnlMeritusAlerts">
            <asp:Panel runat="server" ID="pnlHeader" Visible="false">
                <asp:Image runat="server" ID="imgHeader" />
            </asp:Panel>
            <div style="text-align: right; padding: 20px 20px 0px 20px; font-size: 16px; font-weight: bold;">
                <asp:LinkButton runat="server" ID="lbNext2" OnClick="lbNext_Click">Next Alert</asp:LinkButton>
                <span style="padding: 0px 15px">&nbsp;</span>
                <asp:HyperLink runat="server" ID="hypReturnUrl2">Continue to Virtual Terminal</asp:HyperLink>
            </div>
            <asp:Panel runat="server" ID="pnlBody" Visible="false">
                <%--<asp:Label ID="lblHTML" runat="server" Text=""></asp:Label>--%>
                <asp:Literal runat="server" ID="lit"></asp:Literal>
            </asp:Panel>
            <div style="text-align: right; padding: 20px; font-size: 16px; font-weight: bold;">
                <asp:LinkButton runat="server" ID="lbNext" OnClick="lbNext_Click">Next Alert</asp:LinkButton>
                <span style="padding: 0px 15px">&nbsp;</span>
                <asp:HyperLink runat="server" ID="hypReturnUrl">Continue to Virtual Terminal</asp:HyperLink>
            </div>
            <asp:Panel runat="server" ID="pnlFooter" Visible="false">
                <asp:Image runat="server" ID="imgFooter" />
            </asp:Panel>
        </asp:Panel>
    </form>
</body>
</html>
