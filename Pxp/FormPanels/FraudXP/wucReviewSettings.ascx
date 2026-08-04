<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucReviewSettings.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucReviewSettings" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<div class="pageheaderalt">
    &nbsp; <a class="tooltipclean" href="#">REVIEW TRANSACTION SETTINGS:<span>Allows you
        to configure default actions for transactions.</span></a>
    <hr class="line" />
    <br />
</div>
<table>
    <tr>
        <td>
            <asp:DropDownList runat="server" ID="ddlAction">
                <asp:ListItem Value="310" Selected="True">Release</asp:ListItem>
                <asp:ListItem Value="313">Void</asp:ListItem>
            </asp:DropDownList>
        </td>
        <td>
            all transactions in the REVIEW status after
            <asp:TextBox ID="txtReviewDays" runat="server" MaxLength="2" Width="50px" Text="3"></asp:TextBox>
            days from authorization date.
        </td>
    </tr>
</table>
