<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucIPGeolocation.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucIPGeolocation" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<div class="fxppageheader">
    IP Geolocation Rules
</div>
<span class="fxpdescription">IP Gelocation checks requires the following transaction
    fields: IP Address, City, State, Zip, and Country. </span>
<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlHighRiskCountry">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbHighRiskCountry" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            Transactions origination from a high risk country
                            <asp:DropDownList runat="server" ID="ddlHighRiskCountry">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            <a class="tooltip" href="#" tabindex="1000">[ ? ]<span>Whether IP address or billing
                                address country is in Egypt, Ghana, Indonesia, Lebanon, Macedonia, Morocco, Nigeria,
                                Pakistan, Romania, Serbia and Montenegro, Ukraine, or Vietnam.</span></a>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlCountryNoMatch">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbCountryNoMatch" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            Transactions where country does not match billing address
                            <asp:DropDownList runat="server" ID="ddlCountryNoMatch">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            <a class="tooltip" href="#" tabindex="1000">[ ? ]<span>Whether country of IP address
                                matches billing address country (mismatch = higher risk)</span></a>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlFreeEmail">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbFreeEmail" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            Transactions using a free email service
                            <asp:DropDownList runat="server" ID="ddlFreeEmail">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            <a class="tooltip" href="#" tabindex="1000">[ ? ]<span>Whether e-mail is from free e-mail
                                provider (free e-mail = higher risk)</span></a>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlHighRiskUserName">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbHighRiskUserName" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            Transactions flag as high risk email address
                            <asp:DropDownList runat="server" ID="ddlHighRiskUserName">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            <a class="tooltip" href="#" tabindex="1000">[ ? ]<span>Whether e-mail is in database
                                of high risk e-mails</span></a>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlAnonymousProxy">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbAnonymousProxy" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            Transactions using an anonymous proxy server
                            <asp:DropDownList runat="server" ID="ddlAnonymousProxy">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            <a class="tooltip" href="#" tabindex="1000">[ ? ]<span>Whether IP address is Anonymous
                                Proxy (anonymous proxy = very high risk)</span></a>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlProxyScore">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbProxyScore" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If a customer's IP Address has a likelihood greater than <asp:DropDownList runat="server" ID="ddlProxyScoreVal">
                            <asp:ListItem Value="0.5">15%</asp:ListItem>
                            <asp:ListItem Value="1.0">30%</asp:ListItem>
                            <asp:ListItem Value="2.0">60%</asp:ListItem>
                            <asp:ListItem Value="3.0">90%</asp:ListItem>
                            </asp:DropDownList>of an open proxy, then
                            <asp:DropDownList runat="server" ID="ddlProxyScore">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList> the transaction
                            <a class="tooltip" href="#" tabindex="1000">[ ? ]<span>Open proxies are compromised
                                or hijacked computers/servers that have been hacked or infected with trojans and/or
                                viruses, which allow users to connect to those computers without the computer owner's
                                knowledge. In effect, it allows fraudsters to simulate that they are making a transaction
                                from that specific computer. Unlike anonymous proxies that evade IP geolocation
                                controls by blurring the resolution, open proxies bypass IP geolocation by spoofing
                                the location of where the transaction is coming from. For example, a fraudster can
                                find a compromised computer located in the same general area as his stolen credit
                                card's billing address so that there will be a IP address and billing location match.</span></a>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false"  ID="pnlIPDistance">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbIPDistance" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            Distance from IP address to billing location is greater than
                            <asp:TextBox ID="tbMiles" runat="server" Width="50px"></asp:TextBox>
                            miles then
                            <asp:DropDownList runat="server" ID="ddlIPDistance">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction. <a class="tooltip" href="#" tabindex="1000">[ ? ]<span>Distance from
                                IP address to Billing Location in miles (large distance = higher risk).</span></a>
                            <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="tbMiles"
                                Display="Dynamic" ErrorMessage="Miles must be specified as a whole number between 1 and 24902."
                                MaximumValue="24902" MinimumValue="0" Type="Integer"></asp:RangeValidator>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server"  CssClass="fxpfinal" Visible="false"  ID="pnlBillingShippingNoMatch">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbBillingShippingNoMatch" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If shipping address is present then billing address must match, otherwise
                            <asp:DropDownList runat="server" ID="ddlBillingShippingNoMatch">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlCityPostalMatch">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbCityPostalMatch" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If a customer's billing city and state does not match their billing zip code then
                            <asp:DropDownList runat="server" ID="ddlCityPostalMatch">
                                <asp:ListItem Value="19">Decline</asp:ListItem>
                                <asp:ListItem Value="33">Review</asp:ListItem>
                            </asp:DropDownList>
                            the transaction.
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlShipCityPostalMatch">
                <table>
                    <tr>
                        <td>
                            <asp:LinkButton runat="server" ID="lbShipCityPostalMatch" CssClass="fxpslideron" Enabled="false"
                                OnClick="lnkBtn_Click">Enable</asp:LinkButton>
                        </td>
                        <td>
                            If a customer's shipping city and state does not match their shipping zip code then
                            <asp:DropDownList runat="server" ID="ddlShipCityPostalMatch">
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
