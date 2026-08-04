<%@ Control Language="C#" AutoEventWireup="True" CodeBehind="wucPrepaidCard.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucPrepaidCard" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<div class="fxppageheader">
    Pre-Paid Card
</div>
<span class="fxpdescription">Allows you to review or decline Pre-Paid cards </span>
<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlIsPrepaidCard">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbIsPrepaidCard" Enabled="false" CssClass="fxpslideron" OnClick="lbIsPrepaidCard_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If this is a Pre-Paid card, then
                            <asp:DropDownList runat="server" ID="ddlIsPrepaidCard">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
