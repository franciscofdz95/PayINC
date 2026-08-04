<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmBatchTransactionCC" Title="Transaction Detail" Codebehind="frmBatchTransactionCC.aspx.cs" %>

<%@ Register Src="../FormPanels/wucCCGrid2.ascx" TagName="wucCCGrid2" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pagefooter">
        <table width="100%">
            <tr>
                <td style="width: 43%">                   
                    <asp:Button ID="btnBack" runat="server" Text="Back" OnClick="btnBack_Click"/>                   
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
    <uc1:wucCCGrid2 ID="grdCCSales" runat="server" />   
</asp:Content>
