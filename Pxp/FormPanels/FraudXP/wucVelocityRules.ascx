<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucVelocityRules.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucVelocityRules" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<div class="fxppageheader">
    Velocity Rules
</div>
<span class="fxpdescription">These rules impact transactions on a per-card basis.</span>
<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlTransAmt">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbTransAmt" CssClass="fxpslideron" Enabled="false"
                                OnClick="lbtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If a single purchase transaction amount equals to or greater than <asp:TextBox ID="tbTransAmt" runat="server"
                                Width="100px"></asp:TextBox>
                            then
                            <asp:DropDownList runat="server" ID="ddlTransAmt">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                            <div>
                                <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="tbTransAmt"
                                    Display="Dynamic" ErrorMessage="Transaction amount must be between 1.00 and 99,999.00"
                                    MaximumValue="99999" MinimumValue="1" Type="Currency"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlDailyTransAmt">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbDailyTransAmt" CssClass="fxpslideron" Enabled="false"
                                OnClick="lbtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If daily transaction amount equals to or greater than <asp:TextBox ID="tbDailyTransAmt" runat="server"
                                Width="100px"></asp:TextBox>
                            then
                            <asp:DropDownList runat="server" ID="ddlDailyTransAmt">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                            <div>
                                <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="tbDailyTransAmt"
                                    Display="Dynamic" ErrorMessage="Transaction amount must be between 1.00 and 10,000,000"
                                    MaximumValue="10000000" MinimumValue="1" Type="Currency"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlDailyTransCnt">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbDailyTransCnt" CssClass="fxpslideron" Enabled="false"
                                OnClick="lbtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If daily transaction count equals to or greater than
                            <asp:TextBox ID="tbDailyTransCnt" runat="server" Width="100px"></asp:TextBox>
                            then
                            <asp:DropDownList runat="server" ID="ddlDailyTransCnt">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                            <div>
                                <asp:RangeValidator ID="RangeValidator7" runat="server" ControlToValidate="tbDailyTransCnt"
                                    Display="Dynamic" ErrorMessage="Transaction count must be between 1 and 99999"
                                    MaximumValue="99999" MinimumValue="0" Type="Integer"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlWeeklyTransAmt">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbWeeklyTransAmt" CssClass="fxpslideron" Enabled="false"
                                OnClick="lbtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If weekly transaction amount equals to or greater than <asp:TextBox ID="tbWeeklyTransAmt" runat="server"
                                Width="100px"></asp:TextBox>
                            then
                            <asp:DropDownList runat="server" ID="ddlWeeklyTransAmt">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                            <div>
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="tbWeeklyTransAmt"
                                    Display="Dynamic" ErrorMessage="Transaction amount must be between 1.00 and 10,000,000"
                                    MaximumValue="10000000" MinimumValue="1" Type="Currency"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlWeeklyTransCnt">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbWeeklyTransCnt" CssClass="fxpslideron" Enabled="false"
                                OnClick="lbtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If weekly transaction count equals to or greater than
                            <asp:TextBox ID="tbWeeklyTransCnt" runat="server" Width="100px"></asp:TextBox>
                            then
                            <asp:DropDownList runat="server" ID="ddlWeeklyTransCnt">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                            <div>
                                <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="tbWeeklyTransCnt"
                                    Display="Dynamic" ErrorMessage="Transaction count must be between 1 and 99999"
                                    MaximumValue="99999" MinimumValue="0" Type="Integer"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
              <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlMonthlyTransAmt">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbMonthlyTransAmt" CssClass="fxpslideron" Enabled="false"
                                OnClick="lbtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If Monthly transaction amount equals to or greater than <asp:TextBox ID="tbMonthlyTransAmt" runat="server"
                                Width="100px"></asp:TextBox>
                            then
                            <asp:DropDownList runat="server" ID="ddpMonthlyTransAmt">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                            <div>
                                <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="tbMonthlyTransAmt"
                                    Display="Dynamic" ErrorMessage="Transaction amount must be between 1.00 and 10,000,000"
                                    MaximumValue="10000000" MinimumValue="1" Type="Currency"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
             <%--PXP-2694--%>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlDigitsOfCCMatch">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbDigitsOfCCMatch" CssClass="fxpslideron" Enabled="false"
                                OnClick="lbtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If first 6 digits of CC match over daily transaction count equals to or greater than <asp:TextBox ID="tbDigitsOfCCMatch" runat="server"
                                Width="100px"></asp:TextBox>
                            then
                            <asp:DropDownList runat="server" ID="ddpDigitsOfCCMatch">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                            <div>
                                <asp:RangeValidator ID="RangeValidator8" runat="server" ControlToValidate="tbDigitsOfCCMatch"
                                    Display="Dynamic" ErrorMessage="First 6 digits of CC match over must be between 2.00 and 10,000,000"
                                    MaximumValue="10000000" MinimumValue="2" Type="Currency"></asp:RangeValidator>
                            </div>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <%--<asp:Panel ID="pnlDup" runat="server" CssClass="fxpfinal" Visible="false">
                <table>
                    <tr>
                        <td><asp:LinkButton runat="server" ID="lbDuplicateCheck" 
                                CssClass="fxpslideron" Enabled="false" onclick="lbDuplicateCheck_Click">Enable</asp:LinkButton></td>
                        <td>
                            If a duplicate transactions occurs within 
                            <asp:TextBox ID="DuplicateThreshold" runat="server" Text="0" Width="100px"></asp:TextBox>
                            &nbsp;seconds, then
                            <asp:DropDownList runat="server" ID="ddlDuplicateCheck">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            &nbsp; the transaction.
                            <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="DuplicateThreshold"
                                Display="Dynamic" ErrorMessage="Duplicate threshold must be between 1 and 604800."
                                MaximumValue="604800" MinimumValue="0" Type="Integer"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
            </asp:Panel>--%>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
