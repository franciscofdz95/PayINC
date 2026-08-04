<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucDuplicateIPThreshold.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucDuplicateIPThreshold" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<div class="fxppageheader">
    Duplicate Transactions
</div>
<span class="fxpdescription">The settings below allows you to prevent duplicate transactions
    from the same IP, Email, Billing or Shipping addresses.</span>
<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <contenttemplate>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlDuplicateIPThreshold">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbDuplicateIPThreshold" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtnDuplicate_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddlDuplicateIPThreshold">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <div style="margin-left:10px;">
                            If there is a duplicate transaction with the same IP Address within the last
                            <asp:TextBox ID="tbDuplicateIPThreshold" runat="server" Width="50px" MaxLength="5" Text="0"></asp:TextBox>
                            seconds.
                            </div>
                            <div>
                                <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="tbDuplicateIPThreshold"
                                    Display="Dynamic" ErrorMessage="Count must be between 1 and 99999" MaximumValue="99999"
                                    MinimumValue="0" Type="Integer"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlDuplicateEmail">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lnkBtnDuplicateEmail" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtnDuplicate_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddListDuplicateEmail">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <div style="margin-left:10px;">
                            If there is a duplicate transaction with the same Email Address within the last
                            <asp:TextBox ID="txtDuplicateEmail" runat="server" Width="50px" MaxLength="5" Text="0"></asp:TextBox>
                            seconds.
                            </div>
                            <div>
                                <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtDuplicateEmail"
                                    Display="Dynamic" ErrorMessage="Count must be between 1 and 99999" MaximumValue="99999"
                                    MinimumValue="0" Type="Integer"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlDuplicateBilling">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lnkBtnDuplicateBilling" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtnDuplicate_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddListDuplicateBilling">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td> 
                            <div style="margin-left:10px;">   
                            If there is a duplicate transaction with the same Billing Address within the last
                            <asp:TextBox ID="txtDuplicateBilling" runat="server" Width="50px" MaxLength="5" Text="0"></asp:TextBox>
                            seconds.
                            </div>
                            <div>
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtDuplicateBilling"
                                    Display="Dynamic" ErrorMessage="Count must be between 1 and 99999" MaximumValue="99999"
                                    MinimumValue="0" Type="Integer"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlDuplicateShipping">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lnkBtnDuplicateShipping" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtnDuplicate_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddListDuplicateShipping">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <div style="margin-left:10px;">
                            If there is a duplicate transaction with the same Shipping Address within the last
                            <asp:TextBox ID="txtDuplicateShipping" runat="server" Width="50px" MaxLength="5" Text="0"></asp:TextBox>
                            seconds.
                            </div>
                            <div>
                                <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="txtDuplicateShipping"
                                    Display="Dynamic" ErrorMessage="Count must be between 1 and 99999" MaximumValue="99999"
                                    MinimumValue="0" Type="Integer"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <%--<asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlDuplicateTrans">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbDuplicateCheck" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtnDuplicate_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddlDuplicateCheck">
                   <asp:ListItem Value="19">Decline</asp:ListItem>
                <asp:ListItem Value="33">Review</asp:ListItem>
            </asp:DropDownList>
                        </td>
                        <td>
                            <div style="margin-left:10px;">
                            If a duplicate transactions occurs within the last
                                <asp:TextBox ID="DuplicateThreshold" runat="server" Text="0" MaxLength="5" Width="50px"></asp:TextBox>
                            seconds.
                            </div>
                            <div>
                                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="DuplicateThreshold"
                                    Display="Dynamic" ErrorMessage="Duplicate threshold must be between 1 and 99999."
                                    MaximumValue="99999" MinimumValue="0" Type="Integer"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>--%>
        </contenttemplate>
    </asp:UpdatePanel>
</asp:Panel>
