<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucGatewayPageURN.ascx.cs" Inherits="pxp.FormPanels.GatewayPage.wucGatewayPageURN" %>

<%--<%@ Register Assembly="Infragistics2.WebUI.WebDataInput.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>--%>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>--%>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="igl" %>--%>
<%@ Register Src="~/FormPanels/wucContacts.ascx" TagName="wucContacts"
    TagPrefix="uc1" %>

<%--<asp:Panel runat="server" ID="pnlNotify">
    <div class="title" style="width: 100%;">
        <img runat="server" id='img1' src="~/Images/close2.gif" onmouseover="this.style.cursor='pointer';"
            onclick="CollapseExpand('myuniquerecurringtable', null, 'ContentPlaceHolder1_wucGatewayPageURN1_img1')"
            alt="img" title="open" />&nbsp;
                            <asp:Label Text="Upcoming Recurring Notifications" runat="server" ID="lblName" ForeColor="#0a94d6"
                                Font-Bold="true"></asp:Label>
        <hr class="line" />
    </div>
    <div id="myuniquerecurringtable" style="display: inline">--%>

        <%-- <table class="mGrid" cellspacing="1" style="font-family: Verdana; font-size: X-Small; width: 100%; border-collapse: collapse; table-layout: fixed;">
            <tr>
                <th style="width: 125px">Alert Name</th>
                <th style="width: 225px">Description</th>
                <th style="width: 50px">Enable</th>
                <th style="width: 15px"></th>
                <th style="width: 150px">Email</th>
            </tr>
            <tr>
                <td style="vertical-align: top">Upcoming Recurring Notifications</td>
                <td style="vertical-align: top">Send notification emails prior to an recurring charge

                     <p style="font-family: Verdana; font-size: X-Small">
                         NOTE: Emails will be sent to the customer email address associated with the transaction. 
                     </p>

                </td>
                <td style="text-align: center; vertical-align: top">
                    
                </td>
                <td style="vertical-align: top">
                    <asp:LinkButton runat="server" ID="lnkEmailTo" Text="To:" CausesValidation="false" Enabled="false" OnClick="lnkEmailTo_Click" />
                </td>
                <td style="vertical-align: top">
                    <p style="font-family: Verdana; font-size: X-Small">
                        <asp:Label runat="server" ID="lblMerchantEmail"></asp:Label>
                    </p>
                </td>
            </tr>
            <tr>
            <td colspan="5">--%>
        <asp:CheckBox runat="server" ID="NotificationYesNo" Visible="false" />
        <asp:Panel Style="padding: 10px" runat="server" ID="pnlNotifications">
            <asp:HiddenField ID="hidNotificationIDGFMID" runat="server" />
            <asp:HiddenField ID="hidNotificationDaysGFMID" runat="server" />
            <asp:HiddenField ID="hidEnableSilentPostGFMID" runat="server" />
            <asp:HiddenField ID="hidContactEmailListGFMID" runat="server" />
            <span style="font-family: Verdana; font-size: X-Small;">The
                    <asp:DropDownList ID="NotificationID" runat="server">
                        <asp:ListItem Value="1">Merchant</asp:ListItem>
                        <asp:ListItem Value="2">Customer</asp:ListItem>
                        <asp:ListItem Value="3">Merchant and Customer</asp:ListItem>
                    </asp:DropDownList>
                will receive a notification email
                    <asp:TextBox runat="server" ID="NotificationDays" MaxLength="2" Width="25px"></asp:TextBox>
                days(s) prior to the charge.
            </span>
            <p style="display: none">
                <asp:CheckBox ID="EnableSilentPost" runat="server" Text="Send Silent Post" />
            </p>
        </asp:Panel>
        <%--  </td>
            </tr>
        </table>
    </div>
</asp:Panel>--%>
