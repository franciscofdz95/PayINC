<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmStatement" Title="ACH Statement" Codebehind="frmStatement.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The ACH statement can be reviewed here. This report will detail all transactions
        related to your ACH account.
    </asp:Panel>
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
        <table>
            <tr>
                <td class="lblEdit">
                    Select month:</td>
                <td>
                    <asp:DropDownList ID="Period" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Period_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <br />
    <fieldset>
        <legend>ACH Statement</legend>
        <asp:GridView ID="grd2" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
            PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt" OnRowDataBound="grd2_RowDataBound">
            <Columns>
                <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:MM/dd/yy HH:mm}" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:TemplateField HeaderText="Amount">
                    <ItemTemplate>
                        <asp:HyperLink ID="lnkAmount" runat="server"></asp:HyperLink>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Right" />
                </asp:TemplateField>
                <asp:BoundField DataField="Available" HeaderText="Available">
                    <ItemStyle HorizontalAlign="Right"></ItemStyle>
                </asp:BoundField>
                <asp:BoundField DataField="Balance" HeaderText="Balance">
                    <ItemStyle HorizontalAlign="Right"></ItemStyle>
                </asp:BoundField>
            </Columns>
            <PagerStyle CssClass="pgr" />
            <FooterStyle CssClass="footer" />
            <AlternatingRowStyle CssClass="alt" />
            <PagerSettings Mode="NumericFirstLast" />
        </asp:GridView>
        <div class="bucketfooterleft">
            <asp:LinkButton ID="btnExcel" runat="server" OnClick="btnExport_Click">
                <span style="height: 25px; vertical-align: middle;">
                    <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                        Excel</span></asp:LinkButton>&nbsp;&nbsp;
            <asp:LinkButton ID="btnPDF" runat="server" OnClick="btnExportPDF_Click">
                <span style="height: 25px; vertical-align: middle;">
                    <asp:Image ID="Image2" runat="server" SkinID="SavePDF" /></span><span style="margin-left: 5px;">Save
                        PDF</span></asp:LinkButton>
        </div>
    </fieldset>
    <br />
    <center>
        <asp:Label ID="lblNoStatement" runat="server" Text="Merchant statement is not available for the current month"
            Font-Bold="True" Font-Size="Large" Visible="false"></asp:Label>
        <br />
        <br />
        <b>Holiday Processing</b>
        <p>
            The following dates are either banking or Federal Reserve holidays. We are not able
            to settle on those dates. Any items received for settlement on those dates will
            not be settled until the first banking day after the holiday. Remember, our cut
            off time is 01:00PM (PST). Therefore, if you want your items processed and settled
            before the holiday, you must have them to us by cut off, two (2) banking days before
            the holiday. Items received thereafter will not be settled until after the holiday.
        </p>
        <asp:BulletedList ID="lstHolidays" runat="server">
        </asp:BulletedList>
    </center>
</asp:Content>
