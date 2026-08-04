<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmInventoryItems"
    Title="Inventory Items" Codebehind="frmInventoryItems.aspx.cs" %>

<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/wucCustomers.ascx" TagName="wucCustomers" TagPrefix="uc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%--<%@ Register Assembly="Infragistics2.WebUI.WebDataInput.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
  
    function Confirm(btn)
    {
        var btndel = document.getElementById(btn);
        if(btndel.className == "boxEnabled")
            return confirm('Are you sure you want to delete this Item?');
        else            
            return false;
    }
    
    function onlyNumbers(e)
    {
	    var charCode =(window.event)? event.keyCode : e.which;

        if(charCode == 0 || (charCode >= 48 && charCode <= 57) || charCode == 46 || charCode == 8)
            return true;
        else
            return false;
    }
    
    </script>

    <uc3:wucMessage runat="server" ID="wucMessage1" />
    <asp:Panel runat="server" ID="defaultPanel" Style="margin-left: 5px; margin-right: 5px;">
        <br />
        <asp:BulletedList runat="server" ID="blError" CssClass="errorlist">
        </asp:BulletedList>
        <asp:ValidationSummary runat="server" ValidationGroup="Inventory" ID="summ" ShowMessageBox="true"
            ShowSummary="false" />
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
                    <td class="lblRight">
                        Min. Price:</td>
                    <td>
                        <asp:TextBox ID="MinPrice" runat="server" Width="145px" onkeypress="return onlyNumbers(event);">
                        </asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="MinPrice"
                            ValidationGroup="Inventory" Display="Dynamic" ErrorMessage="Enter valid price"
                            Text="*" Type="Currency" Operator="DataTypeCheck"></asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight">
                        Item ID:</td>
                    <td>
                        <asp:TextBox ID="txtItemID" runat="server" Width="145px" ValidationGroup="Inventory"></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtItemID"
                            ValidationGroup="Inventory" Display="Dynamic" ErrorMessage="Enter Valid Item ID"
                            Text="*" Type="Integer" Operator="DataTypeCheck"></asp:CompareValidator>
                    </td>
                    <td class="lblRight">
                        Name:</td>
                    <td>
                        <asp:TextBox ID="ItemName" runat="server" Width="145px" MaxLength="50"></asp:TextBox>
                    </td>
                    <td class="lblRight">
                        Max. Price:</td>
                    <td>
                        <asp:TextBox ID="MaxPrice" runat="server" Width="145px" onkeypress="return onlyNumbers(event);">
                        </asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="MaxPrice"
                            ValidationGroup="Inventory" Display="Dynamic" ErrorMessage="Enter valid price"
                            Text="*" Type="Currency" Operator="DataTypeCheck"></asp:CompareValidator>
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
                            </center>
                        </td>
                        <td align="right">
                            Page Size:
                            <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                <asp:ListItem Selected="True" Value="10">10</asp:ListItem>
                                <asp:ListItem Value="15">15</asp:ListItem>
                                <asp:ListItem Value="25">25</asp:ListItem>
                                <asp:ListItem Value="50">50</asp:ListItem>
                            </asp:DropDownList>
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
                            <asp:LinkButton ID="lnkEdit" runat="server" CssClass="boxEnabled" Text="View" CommandName="EditItem"
                                Style="text-align: center; cursor: pointer;" Width="30px" CommandArgument='<%#Eval("UID")%>'>
                            </asp:LinkButton>
                            <asp:LinkButton ID="lnkDelete" runat="server" CssClass="boxEnabled" Text="Delete"
                                CommandArgument='<%#Eval("UID")%>' Width="36px" CommandName="DeleteItem" Style="text-align: center;"
                                OnClientClick="javascript:return Confirm(this.id);">
                            </asp:LinkButton>
                            <asp:LinkButton ID="lnkDisable" runat="server" CssClass="boxEnabled" Text="Disable"
                                CommandName="Disable" Style="text-align: center;" Width="38px" CommandArgument='<%#Eval("UID")%>'>
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="ItemID" HeaderText="ID" SortExpression="ItemID" ItemStyle-Width="30px" />
                    <asp:BoundField DataField="Name" HeaderText="Item Name" SortExpression="Name" />
                    <asp:BoundField DataField="Description" HeaderText="Description" SortExpression="Description" />
                    <asp:BoundField DataField="Unitcost" HeaderText="Unit Cost" DataFormatString="{0:N}"
                        SortExpression="Unitcost" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="right" />
                    <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-Width="30px" Visible="false" />
                    <asp:BoundField DataField="Shippingcost" SortExpression="Shippingcost" HeaderText="Ship Cost"
                        DataFormatString="{0:N}" ItemStyle-Width="70px" ItemStyle-HorizontalAlign="right" />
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
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No data...
        </asp:Panel>
    </asp:Panel>
    <br />
    <div style="text-align: left;">
        <asp:Panel runat="server" ID="pnlItems">
            <div class="pageheader">
                &nbsp;Inventory Item Information
                <hr class="line" />
            </div>
            <table cellspacing="2" width="100%">
                <tr>
                    <td align="left" valign="top" colspan="4">
                        <asp:ValidationSummary ID="vsNotes" runat="server" ShowSummary="false" ShowMessageBox="true"
                            ValidationGroup="NewItem" />
                    </td>
                </tr>
                <tr>
                    <td align="left" valign="top" class="lblRight" style="width: 13%;">
                        Item ID:</td>
                    <td align="left" valign="top">
                        <asp:Label runat="server" ID="ItemID" Width="150px" BorderColor="ControlText" Height="20px"
                            Style="vertical-align: top; background-color: lightgray;" BorderStyle="Outset"
                            BorderWidth="1px"></asp:Label>
                    </td>
                    <td align="left" valign="top" class="lblRight" style="width: 13%;">
                        <asp:Image ID="Image2" runat="server" SkinID="Required" />Item Name:</td>
                    <td align="left" valign="top">
                        <asp:TextBox ID="Name" runat="server" ValidationGroup="NewItem"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rd1" runat="server" ControlToValidate="Name" ErrorMessage="Enter item name"
                            Display="dynamic" Text="*" ValidationGroup="NewItem"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="left" valign="top" class="lblRight">
                        Description:</td>
                    <td align="left" valign="top">
                        <asp:TextBox ID="Description" runat="server"></asp:TextBox>
                    </td>
                    <td align="left" valign="top" class="lblRight">
                        <asp:Image ID="Image1" runat="server" SkinID="Required" />Unit Cost:</td>
                    <td align="left" valign="top">
                        <asp:TextBox ID="UnitCost" runat="server" ValidationGroup="NewItem" onkeypress="return onlyNumbers(event);"></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator10" runat="server" ControlToValidate="UnitCost"
                            Display="Dynamic" ErrorMessage="Enter valid unit cost" Text="*" Type="Currency"
                            Operator="DataTypeCheck" ValidationGroup="NewItem"></asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="UnitCost"
                            ErrorMessage="Enter item cost" Display="dynamic" Text="*" ValidationGroup="NewItem"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="left" valign="top" class="lblRight">
                        Shipping Cost:</td>
                    <td align="left" valign="top">
                        <asp:TextBox ID="ShippingCost" runat="server" ValidationGroup="NewItem" onkeypress="return onlyNumbers(event);"></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToValidate="ShippingCost"
                            Display="Dynamic" ErrorMessage="Enter valid shipping cost" Text="*" Type="Currency"
                            Operator="DataTypeCheck" ValidationGroup="NewItem"></asp:CompareValidator>
                    </td>
                    <td class="lblRight">
                        Is Active?
                    </td>
                    <td>
                        <asp:CheckBox ID="Active" runat="server" Checked="True" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <center>
        <p>
            <asp:Button ID="btnNew" runat="server" Text="New Item" CausesValidation="False" OnClick="btnNew_Click" />&nbsp;
            <asp:Button ID="btnEdit" runat="server" Text="Edit" CausesValidation="False" OnClick="btnEdit_Click" />
            &nbsp;
            <asp:Button runat="server" Text="Save" ID="btnSave" OnClick="btnSave_Click" Enabled="False"
                ValidationGroup="NewItem" />
            &nbsp;
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False"
                Enabled="False" OnClick="btnCancel_Click" />&nbsp;
            <asp:Button ID="btnReset" runat="server" Text="Reset" CausesValidation="False" OnClick="btnReset_Click"
                Enabled="False" />
        </p>
    </center>
</asp:Content>
