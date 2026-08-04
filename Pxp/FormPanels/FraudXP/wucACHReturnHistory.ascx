<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucACHReturnHistory.ascx.cs" Inherits="pxp.FormPanels.FraudXP.wucACHReturnHistory" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />

<div class="fxppageheader">
    Return History - Decline
</div>
<span class="fxpdescription">Return History Description</span>

<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
            <asp:Panel runat="server" CssClass="fxpfinal" ID="pnlACHReturnHistory" Visible="false">
                  <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lnkACHReturnHistory" CssClass="fxpslideron" Enabled="false" OnClick="lnkBtnToggle_Click"
                                >Enable</asp:LinkButton>
                        </td>
                        <td>
                            If your customer's bank account has
                            <asp:TextBox runat="server" Width="30px" MaxLength="3" ID="tbReturnsCount"></asp:TextBox>
                             returns in 
                            <asp:TextBox runat="server" Width="30px" MaxLength="3" ID="tbDaysCount"></asp:TextBox>
                            days, then:
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddlACHReturnHistory">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <%--<asp:ListItem Value="33">Review</asp:ListItem>--%>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
          
        </contenttemplate>
    </asp:UpdatePanel>
</asp:Panel>