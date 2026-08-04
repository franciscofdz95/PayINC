<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="True" Inherits="frmCustomers" Title="Customers" CodeBehind="frmCustomers.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/wucCustomerVault.ascx" TagName="wucCustomers" TagPrefix="uc1" %>
<%--<%@ Register Assembly="Infragistics2.WebUI.WebDataInput.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>--%>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphHeader" runat="server">
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">

        /* do we even need this?? is it even called? */

        function account_check(sender, args) {
            var AccountNumber = args.Value;

            if (AccountNumber.indexOf("*") != -1) {
                args.IsValid = true;
                return;
            }

            if (!isNum(AccountNumber)) {
                args.IsValid = false;
                return;
            }

        }

        function card_check(sender, args) {
            /* based on http://www.beachnet.com/~hstiles/cardtype.html */
            var CardNumber = args.Value;

            if (CardNumber.indexOf("*") != -1) {
                args.IsValid = true;
                return;
            }



            if (!isNum(CardNumber)) {
                args.IsValid = false;
                return;
            }

            var no_digit = CardNumber.length;
            var oddoeven = no_digit & 1;
            var sum = 0;

            for (var count = 0; count < no_digit; count++) {
                var digit = parseInt(CardNumber.charAt(count));
                if (!((count & 1) ^ oddoeven)) {
                    digit *= 2;
                    if (digit > 9)
                        digit -= 9;
                }
                sum += digit;
            }

            if (sum % 10 != 0) {
                args.IsValid = false;
                return;
            }


            args.IsValid = true;

        }

        function isNum(argvalue) {
            argvalue = argvalue.toString();

            if (argvalue.length == 0)
                return false;

            for (var n = 0; n < argvalue.length; n++)
                if (argvalue.substring(n, n + 1) < "0" || argvalue.substring(n, n + 1) > "9")
                    return false;

            return true;
        }

    </script>
    <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text=""></asp:Label>
    <asp:ValidationSummary runat="server" ID="vs1" ValidationGroup="customer" />
    
<br />  
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The customer vault is a personal customer relationship manager and database. Store
        all of your customers and data in our Level 1 PCI Compliant vault.
    </asp:Panel>
    <uc3:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel ID="pnlGrid" runat="server" Height="" Width="">
        <table width="100%">
            <tr>
                            <td class="lblRight">
                                <b>ID:</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCustomerID" runat="server" Width="125px" MaxLength="50"></asp:TextBox>
                                <asp:DropDownList ID="CustomerIDOperator" runat="server">
                                    <asp:ListItem Value="START">Starts With</asp:ListItem>
                                    <asp:ListItem Value="LIKE">Contains In</asp:ListItem>
                                    <asp:ListItem Value="EQUAL">Equal To</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                <td class="lblRight"></td>
                            <td class="lblRight">
                                <b>Card No:</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCardNumber" runat="server" MaxLength="50" Width="125px"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" OnClick="btnSearch_Click"
                                    CausesValidation="False" Width="85px" />
                            </td>
                        </tr>
                        <tr>
                            <td class="lblRight">
                                <b>Name:</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCustomerName" runat="server" Width="125px" MaxLength="50"></asp:TextBox>
                                <asp:DropDownList ID="CustomerNameOperator" runat="server">
                                    <asp:ListItem Value="START">Starts With</asp:ListItem>
                                    <asp:ListItem Value="LIKE">Contains In</asp:ListItem>
                                    <asp:ListItem Value="EQUAL">Equal To</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                <td class="lblRight"></td>
                            <td class="lblRight">
                                <b>Acct No:</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtAccountNumber" runat="server" MaxLength="50" Width="125px"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnClear" CssClass="button" runat="server" Text="Clear" CausesValidation="False"
                                    Width="85px" OnClick="btnClear_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td ></td>
                               <td> <b> <asp:CheckBox ID="chkIncludeDeleted" runat="server" Text="Include Deleted Customers"/></b>
                           </td>
                             <td class="lblRight"></td>
                            <td></td>
                             <td colspan="2"> <b> <asp:CheckBox ID="chkIncludeAccountsRequiringUpdates" runat="server"  Text="Accounts Requiring Updates "/></b>
                           </td>
                        </tr>
        </table>
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
            <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                OnSorting="grd_Sorting" DataKeyNames="UID,CustomerID">
                <SelectedRowStyle BackColor="#fffacd" />
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkUID" runat="server" CommandName="UID" CausesValidation="false">Select</asp:LinkButton>
                        </ItemTemplate>
                        <ItemStyle Width="40px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="CustomerID" HeaderText="ID" SortExpression="CustomerID" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Name" SortExpression="CustomerName" />
                    <asp:BoundField DataField="CardNumberMask" HeaderText="Card No" SortExpression="CardNumberMask" />
                    <asp:BoundField DataField="AccountNumberMask" HeaderText="Bank Acct No" SortExpression="AccountNumberMask" />
                    <asp:BoundField DataField="BillingCity" HeaderText="City" SortExpression="BillingCity" />
                    <asp:BoundField DataField="BillingPhone" HeaderText="Phone" SortExpression="BillingPhone"
                        Visible="False">
                        <ItemStyle Width="45px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="BillingAddress" HeaderText="Address" SortExpression="BillingAddress"
                        Visible="False">
                        <ItemStyle Width="65px" HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Status" SortExpression="IsDeleted">
                        <ItemTemplate><%#(Boolean.Parse(Eval("Isdeleted").ToString())) ? "Deleted" : "Active"%></ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <PagerStyle CssClass="pgr" />
                <FooterStyle CssClass="footer" />
                <AlternatingRowStyle CssClass="alt" />
            </asp:GridView>
            <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage"
                TypeName="DataGridPaging">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                    <asp:Parameter Name="PageSize" Type="Int32" />
                    <asp:Parameter Name="CurrentPage" Type="Int32" />
                    <asp:Parameter Name="ControlID" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No data...
        </asp:Panel>
        <table width="100%">
            <tr>
                <td class="lblLeft">Page Size:
                    <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                        <asp:ListItem Selected="True">5</asp:ListItem>
                        <asp:ListItem>10</asp:ListItem>
                        <asp:ListItem>15</asp:ListItem>
                        <asp:ListItem>25</asp:ListItem>
                        <asp:ListItem>50</asp:ListItem>
                        <asp:ListItem>100</asp:ListItem>
                        <asp:ListItem>250</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td class="lblRight">
                    <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <br />


    <div style="text-align: right;">
        Reports:&nbsp;<asp:DropDownList runat="server" ID="ddlViewTrans" AutoPostBack="false"
            AppendDataBoundItems="false">
        </asp:DropDownList>
        <asp:Button runat="server" ID="btnViewReport" CssClass="button" Text="View" OnClick="btnViewReport_Click" />
    </div>
    <uc1:wucCustomers runat="server" ID="Customers1" />
 
    
    <div style="height: 20px;">
        <!-- -->
    </div>

  
</asp:Content>
