<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmMeritusStatements" Title="Statements" Codebehind="frmMeritusStatements.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <h2>
        PaymentXP Monthly Statements</h2>
    <table cellpadding="2" cellspacing="2" border="1" style="text-align: left">
        <tr>
            <td>
                <asp:GridView ID="grdStatements" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical"
                    ShowFooter="True" SkinID="grid" OnRowDataBound="grdStatements_RowDataBound" DataKeyNames="RunID">
                    <FooterStyle BackColor="#CCCCCC" ForeColor="Black" Font-Bold="True" Font-Italic="True"
                        HorizontalAlign="Right" />
                    <RowStyle BackColor="#EEEEEE" ForeColor="Black" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" HorizontalAlign="Center" />
                    <AlternatingRowStyle BackColor="Gainsboro" />
                    <Columns>
                        <asp:BoundField DataField="Year" HeaderText="Year" />
                        <asp:BoundField DataField="Month" HeaderText="Month" />
                        <asp:HyperLinkField DataNavigateUrlFields="HasInvoice" DataTextField="HasInvoice"
                            Target="_blank" />
                        <asp:BoundField DataField="RunID" HeaderText="RunID" Visible="False" />
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
    </table>
</asp:Content>
