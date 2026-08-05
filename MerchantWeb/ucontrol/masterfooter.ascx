<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="masterfooter" Codebehind="masterfooter.ascx.cs" %>
<div id="footer">
    <div class="foot">
        <center>
            <div style="width: 600px; font-size: x-small;padding-top:10px;">
                <asp:Label runat="server" ID="lblCopy"></asp:Label>
            </div>
            <asp:Panel runat="server" ID="pnlfooter">
                <br />
                <span>Version 2.0</span>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;<span class="defaultmenu">
                    <asp:HyperLink ID="lnkTermofUse" NavigateUrl="~/TermofUse.htm" Target="_blank" runat="server">Terms of Use</asp:HyperLink>
                </span>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp; <span class="defaultmenu">
                    <asp:HyperLink ID="lnkPrivacy" NavigateUrl="https://www.paysafe.com/en/paysafegroup/comprehensive-privacy-policy/" Target="_blank"
                        runat="server">Privacy Notice</asp:HyperLink></span><br />
            </asp:Panel>
        </center>
    </div>
</div>
