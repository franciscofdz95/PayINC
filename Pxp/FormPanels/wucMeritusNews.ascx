<%@ Control Language="C#" AutoEventWireup="true"
	Inherits="wucMeritusNews" Codebehind="wucMeritusNews.ascx.cs" %>
<asp:Label ID="lblNoNews" runat="server" Text=""></asp:Label>
<asp:Panel ID="pnlNews" runat="server">
	<asp:Repeater ID="rptNews" runat="server">
		<ItemTemplate>
			<div class="mps-news-date">
				<%# ((DateTime)Eval("NewsDate")).ToShortDateString() %>
			</div>
			<div class="mps-news-subject">
				<asp:HyperLink ID="HyperLink1" NavigateUrl='<%# string.Concat("~/NotLoggedIn/frmNews.aspx?NewsUID=", Eval("UID")) %>' runat="server">
				<%# Eval("Subject") %>
				</asp:HyperLink>
			</div>
		</ItemTemplate>
	</asp:Repeater>
</asp:Panel>
