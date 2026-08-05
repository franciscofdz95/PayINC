<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucExportBar" CodeBehind="wucExportBar.ascx.cs" %>

<table width="100%">
    <tr>
        <td align="left">
            <asp:DropDownList ID="ddlRange" runat="server" Visible="false">
                <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                <asp:ListItem Value="All">Export All Pages</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
            </asp:DropDownList>
            <asp:Button ID="btnExport" runat="server" Text="Begin Export" OnClick="btnExport_Click" />
        </td>
        <td id="tdPageZise" runat="server" align="right" visible="false">Page Size:
             <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                 <asp:ListItem Selected="True" Value="10">10</asp:ListItem>
                 <asp:ListItem Value="25">25</asp:ListItem>
                 <asp:ListItem Value="50">50</asp:ListItem>
                 <asp:ListItem Value="100">100</asp:ListItem>
                 <asp:ListItem Value="250">250</asp:ListItem>
                 <asp:ListItem Value="500">500</asp:ListItem>
             </asp:DropDownList>
        </td>
    </tr>
</table>
