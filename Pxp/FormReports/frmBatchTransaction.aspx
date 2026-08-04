<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmBatchTransaction" Title="Transaction Detail" Codebehind="frmBatchTransaction.aspx.cs" %>

<%@ Register Src="../FormPanels/wucACHGrid2.ascx" TagName="wucACHGrid2" TagPrefix="uc3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pagefooter">
        <table width="100%">
            <tr>
                <td style="width: 43%">
                    <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click" />
                </td>
                <td align="right">
                    Page Size:
                    <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                        <asp:ListItem Selected="True">10</asp:ListItem>
                        <asp:ListItem>15</asp:ListItem>
                        <asp:ListItem>25</asp:ListItem>
                        <asp:ListItem>50</asp:ListItem>
                        <asp:ListItem>100</asp:ListItem>
                            <asp:ListItem>250</asp:ListItem>
                    </asp:DropDownList></td>
            </tr>
        </table>
    </div>
    <br />
    <uc3:wucACHGrid2 ID="grdACHSales" runat="server" />
</asp:Content>
