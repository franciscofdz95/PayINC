<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucACHRiskLevel.ascx.cs" Inherits="pxp.FormPanels.FraudXP.wucACHRiskLevel" %>

<div class="fxppageheader">
    Risk Level
</div>
<span class="fxpdescription">To enable ACH verification and return protection services, please move the slider to the ON position.</span>

<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlACHRiskLevel">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lnkACHRiskLevel" CssClass="fxpslideron" Enabled="false" OnClick="lnkBtnToggle_Click">Enable</asp:LinkButton>
                        </td>
                        <td>When a transaction is considered high risk
                            <asp:DropDownList runat="server" ID="ddlRiskLevel" Visible="false">
                                <asp:ListItem Value="1">Low</asp:ListItem>
                                <asp:ListItem Value="2">Medium</asp:ListItem>
                                <asp:ListItem Value="3">High</asp:ListItem>
                            </asp:DropDownList>
                            then 
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddlACHRiskLevel" Visible="true">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                            </asp:DropDownList> the transaction.
                        </td>
                    </tr>
                </table>
            </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
