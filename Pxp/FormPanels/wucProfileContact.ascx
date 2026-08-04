<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucProfileContact.ascx.cs"
    Inherits="pxp.FormPanels.wucProfileContact" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>

<asp:UpdatePanel runat="server" ID="pnlUpdate">
    <ContentTemplate>
        <table border="0" cellpadding="3" cellspacing="5">
            <tr>
                <td class="lblEditInd">
                    Name:
                </td>
                <td class="lblLeft">
                    <asp:DropDownList ID="ddlName" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlName_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd">
                    Title:
                </td>
                <td class="lblLeft">
                    <asp:TextBox ID="BusinessContactTitle" runat="server" Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd">
                    Email:
                </td>
                <td class="lblLeft">
                    <asp:TextBox ID="BusinessEmailAddress" runat="server" Width="200px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd">
                    Phone:
                </td>
                <td class="lblLeft">
                    <asp:TextBox ID="BusinessPhone" runat="server" TextMode="MultiLine" Width="200px" Rows="3"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblEditInd">
                    Fax:
                </td>
                <td class="lblLeft">
                    <asp:TextBox ID="BusinessFax" runat="server" Width="200px"></asp:TextBox>
                </td>
            </tr>
        </table>
    </ContentTemplate>
</asp:UpdatePanel>