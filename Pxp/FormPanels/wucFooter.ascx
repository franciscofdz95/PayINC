<%@ Control Language="C#" AutoEventWireup="true" Inherits="FormPanels_wucFooter" Codebehind="wucFooter.ascx.cs" %>
<%@ Register Src="~/FormPanels/wucMeritusNews.ascx" TagPrefix="uc" TagName="MeritusNews" %>
<div id="mps-footing">
	<div id="mps-footing-top">
		<div id="mps-footing-latest">
			<div class="footing-title">
				Latest News
			</div>
			<div id="mps-footing-latest-content">
				<uc:MeritusNews OnlyShowLast="3" runat="server" ID="Meritus" />
			</div>
		</div>
<%--		<div id="mps-footing-divider">
			<asp:Image ImageUrl="~/images/footerverticaldivider.png" runat="server" />
		</div>--%>
		<div id="mps-footing-misc">
			<div id="mps-footing-support">
				<div class="footing-title">
					Support
				</div>
				<div>
					<ul>
						<li>
							<asp:HyperLink ID="hlSupport" NavigateUrl="~/NotLoggedIn/frmSupport.aspx?selected=Resources&item=Contact Us" runat="server">Contact</asp:HyperLink></li>
						<li> 
							<asp:HyperLink ID="hlDevelopers" NavigateUrl="~/NotLoggedIn/frmDevelopers.aspx?selected=Resources&item=Developers" runat="server">Developers</asp:HyperLink></li>
						<li>
							<asp:HyperLink ID="hlFAQ" NavigateUrl="~/NotLoggedIn/frmFAQ.aspx" runat="server">FAQ</asp:HyperLink></li>
					</ul>
				</div>
			</div>
			<div id="mps-footing-about">
				<div class="footing-title">
					About
				</div>
				<div>
					<ul>
						<li>
							<asp:HyperLink ID="hlCompany" NavigateUrl="~/NotLoggedIn/frmCompany.aspx" runat="server">Company</asp:HyperLink></li>
						<li id="liCareers" runat="server">
							<asp:HyperLink ID="hlCareers" NavigateUrl="~/NotLoggedIn/frmCareers.aspx" runat="server">Careers</asp:HyperLink></li>
						<li id="liPress" runat="server">
							<asp:HyperLink ID="hlPress" NavigateUrl="~/NotLoggedIn/frmPress.aspx" runat="server">Press</asp:HyperLink></li>
					</ul>
				</div>
			</div>
		</div>
	</div>
	<div id="mps-footing-bottom">
		<div id="mps-footing-copyright" style="font-size: 9px;">
			<%--<%# ProductName %> &copy; <%=DateTime.Now.ToString("yyyy") %>--%>
            &copy;<Label id="footerMessage" runat="server" style="font-size:9px;"></Label>
		</div>
		<div id="mps-footing-version">
            <div style="font-size:9px;">
			Version 3.1 |
			<asp:HyperLink ID="hlTermsOfUse" NavigateUrl="~/NotLoggedIn/frmTermsOfUse.aspx" runat="server">Terms Of Use</asp:HyperLink>
			|
			<asp:HyperLink ID="hlPrivacyPolicy" NavigateUrl="https://www.paysafe.com/en/paysafegroup/comprehensive-privacy-policy/" runat="server">Privacy Notice</asp:HyperLink>
		</div>
            </div>
	</div>
</div>
