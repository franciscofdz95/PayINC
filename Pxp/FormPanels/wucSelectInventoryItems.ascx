<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucInventory" Codebehind="wucSelectInventoryItems.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc3" %>

<script type="text/javascript" language="javascript">
function Confirm(btn)
{
    var btndel = document.getElementById(btn);
    if(btndel.className == "boxEnabled")
        return confirm('Are you sure you want to delete this Item?');
    else            
        return false;
}
</script>

<asp:Panel runat="server" ID="defaultPanel" Style="margin-left: 5px; margin-right: 5px;">
    <br />
    <asp:ValidationSummary runat="server" ValidationGroup="Inventory" ID="summ" ShowMessageBox="true"
        ShowSummary="false" />
    <uc3:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel runat="server" ID="pnlSearch" DefaultButton="btnSearch">
        <table width="100%">
            <tr>
                <td class="lblRight">
                    From:
                </td>
                <td>
                    <asp:TextBox ID="SearchBeginDate" runat="server" Width="145px" TabIndex="14" ValidationGroup="Inventory"></asp:TextBox>
                    <cc1:CalendarExtender ID="beginCal" runat="server" Enabled="True" PopupButtonID="imgBeginDate"
                        TargetControlID="SearchBeginDate">
                    </cc1:CalendarExtender>
                    <asp:ImageButton ID="imgBeginDate" runat="Server" AlternateText="Click to show calendar"
                        CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                    <asp:RangeValidator ID="valBeginDateValid" runat="server" ControlToValidate="SearchBeginDate"
                        Display="Dynamic" Text="*" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                        MinimumValue="1/1/2000" Type="Date" ValidationGroup="Inventory"></asp:RangeValidator>
                </td>
                <td class="lblRight">
                    To:
                </td>
                <td>
                    <asp:TextBox ID="SearchEndDate" runat="server" Width="145px" TabIndex="14" ValidationGroup="Inventory"></asp:TextBox>
                    <cc1:CalendarExtender ID="endCal" runat="server" Enabled="True" PopupButtonID="imgEndDate"
                        TargetControlID="SearchEndDate">
                    </cc1:CalendarExtender>
                    <asp:ImageButton ID="imgEndDate" runat="Server" AlternateText="Click to show calendar"
                        CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                    <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="SearchEndDate"
                        Display="Dynamic" Text="*" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                        MinimumValue="1/1/2000" Type="Date" ValidationGroup="Inventory"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td class="lblRight">
                    Min. Price:</td>
                <td>
                    <asp:TextBox ID="MinPrice" runat="server" Width="145px" MaxLength="50" ValidationGroup="Inventory"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="MinPrice"
                        ValidationGroup="Inventory" Display="Dynamic" ErrorMessage="Enter valid price"
                        Text="*" Type="Currency" Operator="DataTypeCheck"></asp:CompareValidator>
                </td>
                <td class="lblRight">
                    Max. Price:</td>
                <td>
                    <asp:TextBox ID="MaxPrice" runat="server" Width="145px" MaxLength="50" ValidationGroup="Inventory"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="MaxPrice"
                        ValidationGroup="Inventory" Display="Dynamic" ErrorMessage="Enter valid price"
                        Text="*" Type="Currency" Operator="DataTypeCheck"></asp:CompareValidator>
                </td>
            </tr>
            <tr>
                <td class="lblRight">
                    Item ID:</td>
                <td>
                    <asp:TextBox ID="ItemID" runat="server" Width="145px" ValidationGroup="Inventory"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="ItemID"
                        ValidationGroup="Inventory" Display="Dynamic" ErrorMessage="Enter Valid Item ID"
                        Text="*" Type="Integer" Operator="DataTypeCheck"></asp:CompareValidator>
                </td>
                <td class="lblRight">
                    Name:</td>
                <td>
                    <asp:TextBox ID="ItemName" runat="server" Width="145px" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
        </table>
        <div class="pagefooter">
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"
                                ValidationGroup="Inventory" Width="60px" />
                            <asp:Button ID="btnClearAll" runat="server" Text="Clear" OnClick="btnClear_Click"
                                CausesValidation="false" Width="60px" />
                            <asp:Button ID="btnNew" runat="server" Text="Add New" OnClick="btnNew_Click" CausesValidation="false"
                                Width="80px" />
                        </center>
                    </td>
                    <td align="right">
                    </td>
                </tr>
            </table>
        </div>
        <br />
    </asp:Panel>
    <table width="100%">
        <tr>
            <td align="left">
                <asp:DropDownList runat="server" ID="ItemType" AutoPostBack="true" OnSelectedIndexChanged="ItemType_SelectedIndexChanged">
                    <asp:ListItem Value="0" Text="Active">
                    </asp:ListItem>
                    <asp:ListItem Value="1" Text="Disabled">
                    </asp:ListItem>
                    <asp:ListItem Value="2" Text="Deleted">
                    </asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="lblRight">
                <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label></td>
        </tr>
    </table>
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
        <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
            AllowSorting="True" PageSize="10" CssClass="mGrid" PagerStyle-CssClass="pgr"
            Width="100%" AlternatingRowStyle-CssClass="alt" OnRowCommand="grd_RowCommand"
            OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
            DataSourceID="odsitems" OnSorting="grd_Sorting" DataKeyNames="UID">
            <SelectedRowStyle BackColor="#fffacd" />
            <Columns>
                <asp:TemplateField HeaderText="Actions" ItemStyle-Width="133px" ItemStyle-HorizontalAlign="left">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CssClass="boxEnabled" Text="Edit" CommandName="EditItem"
                            Style="text-align: center; cursor: pointer;" Width="30px">
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkDelete" runat="server" CssClass="boxEnabled" Text="Delete"
                            Width="36px" CommandName="DeleteItem" Style="text-align: center;" OnClientClick="javascript:return Confirm(this.id);">
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkDisable" runat="server" CssClass="boxEnabled" Text="Disable"
                            CommandName="Disable" Style="text-align: center;" Width="38px">
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkUID" runat="server" CommandName="Select" CausesValidation="false"
                            CommandArgument='<%#Eval("UID")%>'>Select</asp:LinkButton>
                    </ItemTemplate>
                    <ItemStyle Width="40px" />
                </asp:TemplateField>
                <asp:BoundField DataField="ItemID" HeaderText="ID" SortExpression="ItemID" ItemStyle-Width="30px" />
                <asp:BoundField DataField="Name" HeaderText="Item Name" SortExpression="Name" />
                <asp:BoundField DataField="Description" HeaderText="Description" SortExpression="Description" />
                <asp:BoundField DataField="Unitcost" HeaderText="Unit Cost" DataFormatString="{0:c2}"
                    SortExpression="Unitcost" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="right" />
                <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-Width="30px" Visible="false" />
                <asp:BoundField DataField="Shippingcost" SortExpression="Shippingcost" HeaderText="Ship Cost"
                    DataFormatString="{0:c2}" ItemStyle-Width="70px" ItemStyle-HorizontalAlign="right" />
            </Columns>
            <PagerStyle CssClass="pgr" />
            <FooterStyle CssClass="footer" />
            <AlternatingRowStyle CssClass="alt" />
            <PagerSettings Mode="NumericFirstLast" />
        </asp:GridView>
        <asp:ObjectDataSource ID="odsitems" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
            OnSelecting="odsitems_Selecting" StartRowIndexParameterName="CurrentPage" TypeName="DataGridPaging"
            SelectCountMethod="GetItemsPagingRowCount" SelectMethod="GetItemsPaging">
            <SelectParameters>
                <asp:Parameter Name="prms" Type="Object" />
                <asp:Parameter Name="PageSize" Type="Int32" />
                <asp:Parameter Name="CurrentPage" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:Panel ID="Panel1" runat="server" Width="100%" HorizontalAlign="right">
            <hr />
            Page Size:
            <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                <asp:ListItem Selected="True" Value="10">10</asp:ListItem>
                <asp:ListItem Value="15">15</asp:ListItem>
                <asp:ListItem Value="25">25</asp:ListItem>
                <asp:ListItem Value="50">50</asp:ListItem>
            </asp:DropDownList>
        </asp:Panel>
    </asp:Panel>
    <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
        No data...
    </asp:Panel>
</asp:Panel>
