<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmProcessPresets"
    Title="Process Presets" Codebehind="frmProcessPresets.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        ACH Presets are similar to recurring subscription rules. Presets will allow you
        to process a recurring transaction with a variable transaction amount. This page
        will display all presets to be processed.
    </asp:Panel>
    <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text=""></asp:Label>
    <asp:Panel ID="pnlGrid" runat="server" Height="" Width="">
        <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
            CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
            DataSourceID="odsTransactions" AllowSorting="True" PageSize="500" DataKeyNames="WalletID"
            OnRowDataBound="grd_RowDataBound">
            <Columns>
                <asp:BoundField DataField="WalletID" HeaderText="Customer ID" SortExpression="WalletID"
                    Visible="False" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" SortExpression="CustomerName" />
                <asp:BoundField DataField="MaskedAccountNo" HeaderText="Acct. #" SortExpression="MaskedAccountNo" />
                <asp:BoundField DataField="LastTransactionDesc" HeaderText="Last Transaction" SortExpression="LastTransactionDesc" />
                <asp:BoundField DataField="NameOnAccount" HeaderText="Acct. Name" SortExpression="NameOnAccount" />
                <asp:TemplateField HeaderText="Amount">
                    <ItemTemplate>
                        <asp:TextBox runat="server" ID="txtAmount" Width="55px"></asp:TextBox>
                        <asp:RangeValidator ID="valAmountValid" runat="server" ControlToValidate="txtAmount"
                            Display="Dynamic" ErrorMessage="Amount must be between 0.01 and 99999" MaximumValue="99999"
                            MinimumValue=".01" Type="Currency"></asp:RangeValidator>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Process Date">
                    <ItemTemplate>
                        <asp:TextBox ID="txtProcessDate" runat="server" Width="75px" TabIndex="999"></asp:TextBox>
                        <asp:RangeValidator ID="valProcessDateValid" runat="server" ControlToValidate="txtProcessDate"
                            Display="Dynamic" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                            MinimumValue="1/1/2000" Type="Date"></asp:RangeValidator>
                    </ItemTemplate>
                </asp:TemplateField>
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
    <center>
        <p>
            <asp:Button ID="btnProcess" CssClass="button" runat="server" Text="Process Presets" OnClick="btnProcess_Click" /></p>
    </center>
</asp:Content>
