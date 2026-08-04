<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucChargeback.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucChargeback" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<div class="fxppageheader">
    <asp:Label ID="lblTitle" runat="server" Text="Chargeback Detection"></asp:Label>
</div>
<span class="fxpdescription">
    <asp:Label ID="lblFXPDesc" runat="server" Text="Chargeback Detection queries chargebacks issued by credit cardholders to help prevent fraudulent transactions and potential chargebacks. "></asp:Label></span>
<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <uc1:wucMessage ID="wucMessage1" runat="server" />
    <asp:UpdatePanel ID="pnlBinCountryBlock" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlChargeback">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbChargeback" CssClass="fxpslideroff" Enabled="false"
                                OnClick="lbChargeback_Click">Enable</asp:LinkButton>
                        </td>
                        <td align="left">
                            <span>
                                <asp:DropDownList runat="server" ID="ddlAction">
                                    <asp:ListItem Value="19">Decline</asp:ListItem>
                                    <asp:ListItem Value="33">Review</asp:ListItem>
                                </asp:DropDownList>
                                If a chargeback was issued for a credit card for the following reasons below.
                            </span>
                        </td>
                    </tr>
                </table>
                <br />
                <table>
                    <tr>
                        <td>
                            <fieldset>
                                <legend>Available Chargeback Reasons</legend>
                                <asp:ListBox ID="lstChargebackReasons" runat="server" Height="300px" Width="250px"
                                    SelectionMode="Multiple"></asp:ListBox>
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
                                <legend>Selected Chargeback Reasons</legend>
                                <asp:ListBox ID="lstSelectedChargeback" runat="server" Height="300px" Width="250px"
                                    SelectionMode="Multiple"></asp:ListBox>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
