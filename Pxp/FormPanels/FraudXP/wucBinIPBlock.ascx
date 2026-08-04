<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucBinIPBlock.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucBinIPBlock" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<div class="fxppageheader">
     <asp:Label ID="lblTitle" runat="server" Text="IP Country Blocking"></asp:Label>
</div>
<span class="fxpdescription"><asp:Label ID="lblFXPDesc" runat="server" Text="IP Country Blocking option allows you to block transactions
    originating from selected countries. The country of origin is determined by the
    IP address of the user. "></asp:Label></span>
<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <uc1:wucMessage ID="wucMessage1" runat="server" />
    <asp:UpdatePanel ID="pnlBinCountryBlock" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlIsCountryIPBlocked">
                <asp:LinkButton runat="server" ID="lbIsCountryIPBlocked" CssClass="fxpslideron" Enabled="false"
                    OnClick="lbIsCountryIPBlocked_Click">Enable</asp:LinkButton>
                <span ID="pnlRuleOption" runat="server" visible="false" >If a Credit Card's IP originated from a blocked country, then
                <asp:DropDownList runat="server" ID="ddlAction">
                    <asp:ListItem Value="19">Decline</asp:ListItem>
                    <asp:ListItem Value="33">Review</asp:ListItem>
                </asp:DropDownList></span> 
            </asp:Panel>
            <table>
                <tr>
                    <td>
                        <fieldset>
                            <legend>Available Countries</legend>
                            <asp:ListBox ID="lstCountryIP" runat="server" Height="300px" Width="250px" SelectionMode="Multiple">
                            </asp:ListBox>
                        </fieldset>
                    </td>
                    <td class="blockedbuttons">
                        <asp:Button ID="btnAdd" CssClass="button" Enabled="false" runat="server" Text=">"
                            Width="50px" OnClick="btnAdd_Click" />
                        <asp:Button ID="btnAddAll" CssClass="button" Enabled="false" runat="server" Text=">>"
                            Width="50px" OnClick="btnAddAll_Click" />
                        <asp:Button ID="btnRemoveAll" CssClass="button" Enabled="false" runat="server" Text="<<"
                            Width="50px" OnClick="btnRemoveAll_Click" />
                        <asp:Button ID="btnRemove" CssClass="button" Enabled="false" runat="server" Text="<"
                            Width="50px" OnClick="btnRemove_Click" />
                    </td>
                    <td>
                        <fieldset>
                            <legend><asp:Label ID="lblBlockText" runat="server" Text="Blocked Countries"></asp:Label></legend>
                            <asp:ListBox ID="lstCountryIPBlocked" runat="server" Height="300px" Width="250px"
                                SelectionMode="Multiple"></asp:ListBox>
                        </fieldset>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
