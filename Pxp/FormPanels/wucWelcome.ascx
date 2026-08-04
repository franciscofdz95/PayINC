<%@ Control Language="C#" AutoEventWireup="true" Inherits="FormPanels_wucWelcome" Codebehind="wucWelcome.ascx.cs" %>
<div style="color: #606060; line-height:17px; padding:7px 5px 0px 0px;">
    <asp:Label ID="lblWelcome" runat="server"></asp:Label><br />
    <a style="text-decoration:none; border-bottom: 1px dotted #ababab" class="tooltipclean" href="#">
        <asp:Literal ID="litWelcome2" runat="server"></asp:Literal>
        <span>
            <asp:Literal ID="litWelcome3" runat="server"></asp:Literal>
        </span>
    </a>
</div>