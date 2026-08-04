<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucInvoices" Codebehind="wucInvoices.ascx.cs" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="wucCustomers.ascx" TagName="wucCustomers" TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucSelectInventoryItems.ascx" TagName="wucItems" TagPrefix="uc2" %>

<%@ Register Src="~/FormPanels/wucAddEditInvoice.ascx" TagName="wucInvoice" TagPrefix="uc1" %>

<script type="text/javascript">

   function changePanel(object,img,txt)
    {                                  
        if(txt == null)
        {
            if(object.style.display == "none")
            {
               object.style.display = "inline";
               img.src = "../Images/minus.JPG";
            }
            else
            {
               object.style.display = "none";
               img.src = "../Images/plus.JPG";
            }
        }
        else
        {
            object.style.display = "inline";
            img.src = "../Images/minus.JPG";
        }   
    }
    
   function Confirm(btn)
   {
        var btndel = document.getElementById(btn);
        if(btndel.className == "boxEnabled")
            return confirm('Are you sure you want to delete this Invoice?');
        else            
            return false;
   }
   
</script>

<asp:Panel runat="server" ID="defaultPanel" Style="margin-left: 5px; margin-right: 5px;">
    <asp:ValidationSummary runat="server" ValidationGroup="Invoice" ID="summ" ShowMessageBox="true"
        ShowSummary="false" />
    <asp:Panel ID="pnlSearch" DefaultButton="btnSearch" runat="server" Visible="false">
        <table width="100%">
            <tr>
                <td colspan="6">
                    <fieldset>
                        <legend>Select Date</legend>
                        <table width="100%">
                            <tr>
                                <td class="lblRight">
                                    From:
                                </td>
                                <td>
                                    <asp:TextBox ID="SearchBeginDate" runat="server" Width="90px" TabIndex="14" ValidationGroup="Invoice"></asp:TextBox>
                                    <cc1:CalendarExtender ID="beginCal" runat="server" Enabled="True" PopupButtonID="imgBeginDate"
                                        TargetControlID="SearchBeginDate">
                                    </cc1:CalendarExtender>
                                    <asp:ImageButton ID="imgBeginDate" runat="Server" AlternateText="Click to show calendar"
                                        CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                    <asp:RangeValidator ID="valBeginDateValid" runat="server" ControlToValidate="SearchBeginDate"
                                        Display="Dynamic" Text="*" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                                        MinimumValue="1/1/2000" Type="Date" ValidationGroup="Invoice"></asp:RangeValidator>
                                </td>
                                <td class="lblRight">
                                    To:
                                </td>
                                <td>
                                    <asp:TextBox ID="SearchEndDate" runat="server" Width="90px" TabIndex="14" ValidationGroup="Invoice"></asp:TextBox>
                                    <cc1:CalendarExtender ID="endCal" runat="server" Enabled="True" PopupButtonID="imgEndDate"
                                        TargetControlID="SearchEndDate">
                                    </cc1:CalendarExtender>
                                    <asp:ImageButton ID="imgEndDate" runat="Server" AlternateText="Click to show calendar"
                                        CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                    <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="SearchEndDate"
                                        Display="Dynamic" Text="*" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                                        MinimumValue="1/1/2000" Type="Date" ValidationGroup="Invoice"></asp:RangeValidator>
                                    <asp:CustomValidator id="DateRangeValidator" runat="server" Display="None" EnableClientScript="False"></asp:CustomValidator>
                                </td>
                                <td colspan="2">
                                    <asp:RadioButtonList RepeatDirection="horizontal" ID="DateType" runat="server">
                                        <asp:ListItem Text="Invoice Date" Value="InvoiceDate" Selected="true"></asp:ListItem>
                                        <asp:ListItem Text="Sent Date" Value="SentDate"></asp:ListItem>
                                        <asp:ListItem Text="Paid Date" Value="PaidDate"></asp:ListItem>
                                        <asp:ListItem Text="Due Date" Value="DueDate"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </td>
            </tr>
            <tr>
                <td class="lblRight">
                    Invoice ID:</td>
                <td>
                    <asp:TextBox ID="InvoiceID" runat="server" Width="110px" MaxLength="20" ValidationGroup="Invoice"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="InvoiceID"
                        ValidationGroup="Invoice" Display="Dynamic" ErrorMessage="Enter valid invoice id"
                        Text="*" Type="Integer" Operator="DataTypeCheck"></asp:CompareValidator>
                </td>
                <td class="lblRight">
                    Customer ID:</td>
                <td>
                    <asp:TextBox ID="CustomerID" runat="server" Width="110px" MaxLength="20" ValidationGroup="Invoice"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="CustomerID"
                        ValidationGroup="Invoice" Display="Dynamic" ErrorMessage="Enter valid customer id"
                        Text="*" Type="integer" Operator="DataTypeCheck"></asp:CompareValidator>
                </td>
                <td class="lblRight">
                    Customer Name:</td>
                <td>
                    <asp:TextBox ID="CustomerName" runat="server" Width="130px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td class="lblRight">
                    Status:
                </td>
                <td>
                    <asp:DropDownList runat="server" ID="StatusID" Width="115px">
                    </asp:DropDownList>
                </td>
            </tr>
        </table>
        <div class="pagefooter">
            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"
                                ValidationGroup="Invoice" />
                            <asp:Button ID="btnClearAll" runat="server" Text="Clear" OnClick="btnClear_Click"
                                ValidationGroup="Invoice" CausesValidation="false" />
                            <asp:Button ID="btnAdd" runat="server" Text="Add New" CausesValidation="false" OnClick="btnAdd_Click" />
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
                <asp:DropDownList runat="server" ID="InvoiceType" AutoPostBack="true" OnSelectedIndexChanged="InvoiceType_SelectedIndexChanged">
                    <asp:ListItem Value="0" Text="Active">
                    </asp:ListItem>
                    <asp:ListItem Value="1" Text="Archived">
                    </asp:ListItem>
                    <asp:ListItem Value="2" Text="Deleted">
                    </asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="lblRight">
                <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label>
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
        <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
            CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
            OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
            DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
            PageSize="10" OnSorting="grd_Sorting" DataKeyNames="UID,StatusID" EnableViewState="false">
            <SelectedRowStyle BackColor="#fffacd" />
            <PagerStyle CssClass="pgr" />
            <FooterStyle CssClass="footer" />
            <AlternatingRowStyle CssClass="alt" />
            <PagerSettings Mode="NumericFirstLast" />
            <Columns>
                <asp:TemplateField HeaderText="Actions" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="left">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" CssClass="boxEnabled" Text="Edit" runat="server" CommandName="EditInvoice"
                            CommandArgument='<%#Eval("UID")%>' Style="text-align: center;" Width="30px">
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkDelete" CssClass="boxEnabled" Text="Delete" runat="server"
                            Width="37px" Style="text-align: center;" CommandName="DeleteInvoice" OnClientClick="javascript:return Confirm(this.id);">
                        </asp:LinkButton>
                        <asp:LinkButton ID="lnkArchive" CssClass="boxEnabled" Text="Archive" runat="server"
                            CommandName="Archive" Style="text-align: center;" Width="40px">
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="InvoiceID" HeaderText="ID" SortExpression="InvoiceID"
                    ItemStyle-Width="20px" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" SortExpression="CustomerName"
                    ItemStyle-Width="120px" />
                <asp:BoundField DataField="Description" Visible="false" />
                <asp:BoundField DataField="InvoiceDate" HeaderText="Invoice Date" SortExpression="InvoiceDate"
                    DataFormatString="{0:MM/dd/yyyy}" ItemStyle-Width="60px" />
                <asp:BoundField DataField="SentDate" HeaderText="Sent Date" SortExpression="SentDate"
                    DataFormatString="{0:MM/dd/yyyy}" ItemStyle-Width="60px" />
                <asp:BoundField HeaderText="Total" DataField="InvoiceTotal" DataFormatString="{0:N}"
                    SortExpression="InvoiceTotal" ItemStyle-Width="60px" ItemStyle-HorizontalAlign="right" />
                <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" ItemStyle-Width="50px" />
            </Columns>
        </asp:GridView>
        <asp:ObjectDataSource ID="odsTransactions" runat="server" OnSelecting="odsTransactions_Selecting"
            TypeName="PaymentXP.DataObjects.DataMerchantApp" SelectMethod="SearchInvoicesPaging"
            EnablePaging="True" MaximumRowsParameterName="PageSize" StartRowIndexParameterName="CurrentPage"
            SelectCountMethod="SearchInvoicesPagingcount" SortParameterName="SortOrder">
            <SelectParameters>
                <asp:Parameter Name="prms" Type="Object" />
                <asp:Parameter Name="PageSize" Type="Object" />
                <asp:Parameter Name="CurrentPage" Type="Object" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:Panel runat="server" Width="100%" HorizontalAlign="right">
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
