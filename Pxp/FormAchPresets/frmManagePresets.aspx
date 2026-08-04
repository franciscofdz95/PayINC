<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmManagePresets"
    Title="Manage Presets" Codebehind="frmManagePresets.aspx.cs" %>

<%@ Register Src="../FormPanels/wucTransactionPreset.ascx" TagName="wucTransactionPreset"
    TagPrefix="uc2" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        ACH Presets are similar to recurring subscription rules. Presets will allow you
        to process a recurring transaction with a variable transaction amount. This page
        is specifically for creating and managing presets.
    </asp:Panel>
    <asp:Panel ID="pnlGrid" runat="server" Height="" Width="">
        <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
            CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
            DataSourceID="odsTransactions" AllowSorting="True" OnRowCommand="grd_RowCommand"
            OnRowDataBound="grd_RowDataBound" SelectedRowStyle-BackColor="#fffacd">
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkWalletID" runat="server" CommandName="WalletID" CausesValidation="false">Select</asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle Width="40px" />
                </asp:TemplateField>
                <asp:BoundField DataField="DateAdded" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy}"
                    SortExpression="DateAdded" />
                <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" SortExpression="CustomerID" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" SortExpression="CustomerName" />
                <asp:BoundField DataField="MaskedAccountNo" HeaderText="Acct. #" SortExpression="MaskedAccountNo" />
                <asp:BoundField DataField="NameOnAccount" HeaderText="Acct. Name" SortExpression="NameOnAccount" />
                <asp:BoundField DataField="IsEnabled" HeaderText="Enabled" SortExpression="IsEnabled" />
                <asp:BoundField DataField="TransactionType" HeaderText="Pymt Method" SortExpression="TransactionType" />
            </Columns>
            <PagerStyle CssClass="pgr" />
            <FooterStyle CssClass="footer" />
            <AlternatingRowStyle CssClass="alt" />
        </asp:GridView>
        <asp:ObjectDataSource ID="odsTransactions" runat="server" MaximumRowsParameterName=""
            OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="" TypeName="DataGridPaging"
            SelectMethod="GetACHPresets">
            <SelectParameters>
                <asp:Parameter Name="prms" Type="Object" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </asp:Panel>
    <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
        <br />
        <div style="text-align: left;">
            <div class="pageheader">
                &nbsp;Select Transaction Type
                <hr class="line" />
            </div>
            <table width="100%" border="0" cellpadding="0" cellspacing="2">
                <tr>
                    <td class="lblEdit" style="width: 295px; height: 27px">
                        Enabled:
                    </td>
                    <td style="height: 27px">
                        <asp:CheckBox ID="IsEnabled" runat="server" /></td>
                </tr>
                <tr>
                    <td style="width: 295px" class="lblEdit">
                        Transaction Type:
                    </td>
                    <td>
                        <asp:DropDownList ID="lstTransTypeID" runat="server">
                            <asp:ListItem Value="27">ACH Sale-Checking Account</asp:ListItem>
                            <asp:ListItem Value="37">ACH Sale-Savings Account</asp:ListItem>
                            <asp:ListItem Value="22">ACH Credit-Checking Account</asp:ListItem>
                            <asp:ListItem Value="32">ACH Credit-Savings Account</asp:ListItem>
                        </asp:DropDownList></td>
                </tr>
            </table>
        </div>
        <uc2:wucTransactionPreset ID="pnlTransaction" runat="server"></uc2:wucTransactionPreset>
        <br />
        <div align="right">
            <table>
                <tr>
                    <td>
                        <asp:Image ID="Image7" runat="server" SkinID="Required" /></td>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Required field" ForeColor="Red"></asp:Label></td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <center>
        <p>
            <asp:Button ID="btnNew" CssClass="button" runat="server" Text="New Preset" CausesValidation="False"
                OnClick="btnNew_Click" />&nbsp;
            <asp:Button ID="btnEdit" CssClass="button" runat="server" Text="Edit" CausesValidation="False" OnClick="btnEdit_Click" />
            &nbsp;
            <asp:Button ID="btnSave" CssClass="button" runat="server" Text="Save" Enabled="False" OnClick="btnSave_Click" />
            &nbsp;
            <asp:Button ID="btnCancel" CssClass="button" runat="server" Text="Cancel" CausesValidation="False"
                Enabled="False" OnClick="btnCancel_Click" />&nbsp;
            <asp:Button ID="btnReset" CssClass="button" runat="server" Text="Reset" CausesValidation="False" OnClick="btnReset_Click"
                Enabled="False" />
        </p>
    </center>
</asp:Content>
