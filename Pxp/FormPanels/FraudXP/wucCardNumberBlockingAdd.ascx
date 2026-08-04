<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucCardNumberBlockingAdd.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucCardNumberBlockingAdd" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<div class="dialog">
    <table width="100%">
        <tr>
            <td class="lblEditInd2">
                Trans ID:
            </td>
            <td colspan="2">
                <asp:TextBox ID="TransID" runat="server" MaxLength="19" AutoPostBack="true" Width="180px" OnTextChanged="TransID_TextChanged"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                Card Number:
            </td>
            <td colspan="2">
                <asp:TextBox ID="CardNumber" runat="server" MaxLength="16" ValidationGroup="uc2"
                    Width="180px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                Reason:
            </td>
            <td colspan="2">
                <asp:DropDownList runat="Server" ID="ReasonID" Width="185px">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                Comments:
            </td>
            <td>
                <asp:TextBox ID="ReasonDesc" runat="server" Width="180px" TextMode="MultiLine" MaxLength="255"></asp:TextBox>
            </td>
            <td align="left" valign="bottom">
                <asp:Button ID="btnAddCardNo" CssClass="button" runat="server" Text="Save" OnClick="btnAddCardNo_Click"
                    ValidationGroup="uc2" />
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="2">
                <asp:Label ID="lblError" EnableViewState="false" runat="server" Font-Bold="true" ForeColor="Red"></asp:Label>
            </td>
        </tr>
    </table>
</div>
