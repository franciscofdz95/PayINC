<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucACHAccountValidation.ascx.cs" Inherits="pxp.FormPanels.FraudXP.wucACHAccountValidation" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />

<div class="fxppageheader">
    Account Validation
</div>
<span class="fxpdescription">Validate the Bank account balance and status</span>

<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlACHBalanceNegative">

                  <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lnkACHBalanceNegative" CssClass="fxpslideron" Enabled="false" OnClick="lnkBtnToggle_Click"
                                >Enable</asp:LinkButton>
                        </td>
                        <td>
                            If your customer's bank balance is negative at the time of transaction, then:
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddlACHBalanceNegative">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlACHBankStatus">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lnkACHBankStatus" CssClass="fxpslideron" Enabled="false"
                               OnClick="lnkBtnToggle_Click"  >Enable</asp:LinkButton>
                        </td>
                        <td>
                            If your customer's bank status closed at the time of transaction then:
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddlACHBankStatus">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </contenttemplate>
    </asp:UpdatePanel>
</asp:Panel>