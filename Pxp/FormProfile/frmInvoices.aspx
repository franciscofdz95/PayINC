<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmInvoices"
    Title="Invoices" Codebehind="frmInvoices.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/wucCustomers.ascx" TagName="wucCustomers" TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucSelectInventoryItems.ascx" TagName="wucItems" TagPrefix="uc2" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%--<%@ Register Assembly="Infragistics2.WebUI.WebDataInput.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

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
   
    function hide()
    {
      var dialog = $find('<%=WebDialogWindow2.ClientID%>');
      
      if(dialog)
        dialog.hide();
    }

    function show()
    {
      var dialog = $find('<%=WebDialogWindow2.ClientID%>');
      
      if(dialog)
        dialog.show();
    }

    function ValidateInvoice(isSave)
    {
        var message = "";

        if(document.getElementById("<%=CustomerID.ClientID %>").innerHTML.length == 0)
            message = message + "- Please select a customer.\n";

        if(document.getElementById("<%=DueDate.ClientID %>").value.length == 0)
            message = message + "- Please enter due date.\n"; 
        else
        {
            var dt = document.getElementById('<%=DueDate.ClientID %>').value;           
            var today = new Date(dt);
            var myDate = new Date("01/01/2000");
            var mytDate = new Date("01/01/2079");
            var strdate = dt.split("/");
                   
            if(parseInt(strdate[1]) !=  today.getDate()|| parseInt(strdate[0]) != today.getMonth() + 1 || parseInt(strdate[2]) != today.getFullYear())
            {
                message = message + "- Please enter a valid due date.\n";
            }
            else if(mytDate < today || myDate > today)
            {
                message = message + "- Please enter a valid due date.\n";
            }        
        }

        var emailPattern = /^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$/; 
        
        if(document.getElementById("<%=CustomerEmail.ClientID %>").value.length == 0)
            message = message + "- Please enter customer email.\n";
        else if(!(emailPattern.test(document.getElementById('<%=CustomerEmail.ClientID %>').value)))
            message = message + "- Enter valid email address.\n";         
       
        if(message.length != 0)
        {
            alert(message);
            return false;
        }            
        else if(isSave == '0')
        {
           return confirm('Are you sure you want to send this invoice?');
        }  
        else
            return true;    
    }

    function ConfirmItem(btn)
    {
        var btndel = document.getElementById(btn);
        if(btndel.className == "boxEnabled")
            return confirm('Are you sure you want to delete this Item?');
        else            
            return false;
    }
    
    </script>

    <uc3:wucMessage runat="server" ID="wucMessage1" />
    <asp:BulletedList runat="server" ID="blError" CssClass="errorlist">
    </asp:BulletedList>
    <asp:Panel runat="server" ID="defaultPanel" Style="margin-left: 5px; margin-right: 5px;">
        <asp:ValidationSummary runat="server" ValidationGroup="Invoice" ID="summ" ShowMessageBox="true"
            ShowSummary="false" />
        <asp:Panel ID="pnlSearch" DefaultButton="btnSearch" runat="server">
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
                                        <asp:TextBox ID="SearchBeginDate" runat="server" Width="80px" TabIndex="14" ValidationGroup="Invoice"></asp:TextBox>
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
                                        <asp:TextBox ID="SearchEndDate" runat="server" Width="80px" TabIndex="14" ValidationGroup="Invoice"></asp:TextBox>
                                        <cc1:CalendarExtender ID="endCal" runat="server" Enabled="True" PopupButtonID="imgEndDate"
                                            TargetControlID="SearchEndDate">
                                        </cc1:CalendarExtender>
                                        <asp:ImageButton ID="imgEndDate" runat="Server" AlternateText="Click to show calendar"
                                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="SearchEndDate"
                                            Display="Dynamic" Text="*" ErrorMessage="Please enter a valid date." MaximumValue="1/1/2079"
                                            MinimumValue="1/1/2000" Type="Date" ValidationGroup="Invoice"></asp:RangeValidator>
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
                        <asp:TextBox ID="InvoiceNum" runat="server" Width="110px" MaxLength="20" ValidationGroup="Invoice"></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="InvoiceNum"
                            ValidationGroup="Invoice" Display="Dynamic" ErrorMessage="Enter valid invoice id"
                            Text="*" Type="Integer" Operator="DataTypeCheck"></asp:CompareValidator>
                    </td>
                    <td class="lblRight">
                        Customer ID:</td>
                    <td>
                        <asp:TextBox ID="txtCustomerID" runat="server" Width="110px" MaxLength="20" ValidationGroup="Invoice"></asp:TextBox>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txtCustomerID"
                            ValidationGroup="Invoice" Display="Dynamic" ErrorMessage="Enter valid customer id"
                            Text="*" Type="integer" Operator="DataTypeCheck"></asp:CompareValidator>
                    </td>
                    <td class="lblRight">
                        Customer Name:</td>
                    <td>
                        <asp:TextBox ID="txtCustomerName" runat="server" Width="130px"></asp:TextBox>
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
                DataSourceID="odsInvoice" OnRowCommand="grd_RowCommand" AllowSorting="True" PageSize="10"
                OnSorting="grd_Sorting" DataKeyNames="UID,StatusID" EnableViewState="false">
                <SelectedRowStyle BackColor="#fffacd" />
                <PagerStyle CssClass="pgr" />
                <FooterStyle CssClass="footer" />
                <AlternatingRowStyle CssClass="alt" />
                <PagerSettings Mode="NumericFirstLast" />
                <Columns>
                    <asp:TemplateField HeaderText="Actions" ItemStyle-Width="120px" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEdit" CssClass="boxEnabled" Text="View" runat="server" CommandName="EditInvoice"
                                CommandArgument='<%#Eval("InvoiceID")%>' Style="text-align: center;" Width="30px">
                            </asp:LinkButton>
                            <asp:LinkButton ID="lnkDelete" CssClass="boxEnabled" Text="Delete" runat="server"
                                CommandArgument='<%#Eval("InvoiceID")%>' Width="37px" Style="text-align: center;"
                                CommandName="DeleteInvoice" OnClientClick="javascript:return Confirm(this.id);">
                            </asp:LinkButton>
                            <asp:LinkButton ID="lnkArchive" CssClass="boxEnabled" Text="Archive" runat="server"
                                CommandArgument='<%#Eval("InvoiceID")%>' CommandName="Archive" Style="text-align: center;"
                                Width="40px">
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
            <asp:ObjectDataSource ID="odsInvoice" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                OnSelecting="odsInvoice_Selecting" StartRowIndexParameterName="CurrentPage" TypeName="PaymentXP.DataObjects.DataMerchantApp"
                SelectMethod="SearchInvoicesPaging" SelectCountMethod="SearchInvoicesPagingcount">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                    <asp:Parameter Name="PageSize" Type="Object" />
                    <asp:Parameter Name="CurrentPage" Type="Object" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No data...
        </asp:Panel>
    </asp:Panel>
    <br />
    <div style="text-align: left;">
        <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
            <asp:ValidationSummary runat="server" ID="Summ1" ShowMessageBox="true" ShowSummary="false"
                ValidationGroup="AddInvoice" />
            <div class="pageheader">
                &nbsp;Invoice Information
                <hr class="line" />
            </div>
            <table width="100%">
                <tr>
                    <td class="lblRight" style="width: 17%;" valign="top">
                        <asp:Image ID="Image1" runat="server" SkinID="Required" />Customer ID:
                    </td>
                    <td align="left" style="width: 34%;" valign="top">
                        <asp:Label ID="CustomerID" runat="server" Width="151px" BorderColor="ControlText"
                            Style="vertical-align: top; background-color: lightgray;" BorderStyle="Outset"
                            BorderWidth="1px" Height="18px"></asp:Label>
                        <asp:LinkButton runat="Server" ID="lnkCustomers" Text="Lookup" OnClick="lnkCustomers_Click"></asp:LinkButton>
                    </td>
                    <td style="width: 3%;">
                    </td>
                    <td class="lblRight" style="width: 16%;" valign="top">
                        Invoice Number:
                    </td>
                    <td style="width: 29%;">
                        <asp:Label runat="server" ID="InvoiceID" Width="151px" BorderColor="ControlText"
                            Height="18px" Style="vertical-align: top; background-color: lightgray;" BorderStyle="Outset"
                            BorderWidth="1px"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" valign="top">
                        Customer Name:
                    </td>
                    <td>
                        <asp:Label ID="CustomerName" runat="server" Width="151px" BorderStyle="Outset" BorderColor="ControlText"
                            Height="18px" Style="vertical-align: top; background-color: lightgray;" BorderWidth="1px"></asp:Label>
                    </td>
                    <td>
                    </td>
                    <td class="lblRight" valign="top">
                        Date of Issue:
                    </td>
                    <td>
                        <asp:Label runat="server" ID="SentDate" Width="151px" BorderColor="ControlText" BorderStyle="Outset"
                            Height="18px" Style="vertical-align: top; background-color: lightgray;" BorderWidth="1px"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" valign="top">
                        Shipping Address:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="ShippingAddress1" Width="150px" BorderColor="ControlText"
                            Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px" Height="18px"></asp:TextBox>
                    </td>
                    <td>
                    </td>
                    <td class="lblRight" valign="top">
                        Shipping Address2:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="ShippingAddress2" Width="150px" BorderColor="ControlText"
                            Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px" Height="18px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" valign="top">
                        Shipping City:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="ShippingCity" Width="150px" BorderColor="ControlText"
                            Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px" Height="18px"></asp:TextBox>
                    </td>
                    <td>
                    </td>
                    <td class="lblRight" valign="top">
                        Shipping State:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="ShippingState" MaxLength="2" Width="150px" BorderColor="ControlText"
                            Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px" Height="18px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" valign="top">
                        Shipping Zip:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="ShippingZip" Width="150px" BorderColor="ControlText"
                            Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px" Height="18px"></asp:TextBox>
                    </td>
                    <td>
                    </td>
                    <td class="lblRight" valign="top">
                        Shipping Country:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="ShippingCountry" Width="150px" BorderColor="ControlText"
                            MaxLength="3" Style="vertical-align: top;" BorderStyle="Outset" Height="18px"
                            BorderWidth="1px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" valign="top">
                        Status:
                    </td>
                    <td style="width: 55px;" valign="bottom">
                        <asp:Label runat="server" ID="Status" Width="151px" BorderColor="ControlText" Height="18px"
                            BorderStyle="Outset" BorderWidth="1px" Style="background-color: lightgray;"></asp:Label>
                    </td>
                    <td>
                    </td>
                    <td class="lblRight" valign="top">
                        Custom Info1:</td>
                    <td>
                        <asp:TextBox runat="server" ID="CustomInfo1" Width="150px" BackColor="white" BorderColor="ControlText"
                            Height="18px" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" valign="top">
                        PO Number:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="PONumber" Width="150px" BackColor="white" BorderColor="ControlText"
                            Height="18px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
                    </td>
                    <td>
                    </td>
                    <td class="lblRight" valign="top">
                        Custom Info2:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="CustomInfo2" Width="150px" BackColor="white" BorderColor="ControlText"
                            Height="18px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" valign="top">
                        <asp:Image ID="Image2" runat="server" SkinID="Required" />
                        Due Date:</td>
                    <td>
                        <asp:TextBox ID="DueDate" runat="server" Width="150px" TabIndex="14" ValidationGroup="AddInvoice"
                            BackColor="white" BorderColor="ControlText" Height="18px" Style="vertical-align: top;"
                            BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
                        <cc1:CalendarExtender ID="DueCal" runat="server" Enabled="True" PopupButtonID="imgDueDate"
                            TargetControlID="DueDate">
                        </cc1:CalendarExtender>
                        <asp:ImageButton ID="imgDueDate" runat="Server" AlternateText="Click to show calendar"
                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                    </td>
                    <td>
                    </td>
                    <td class="lblRight" valign="top">
                        Custom Info3:
                    </td>
                    <td>
                        <asp:TextBox runat="server" ID="CustomInfo3" Width="150px" BackColor="white" BorderColor="ControlText"
                            Height="18px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblRight" valign="top">
                        <asp:Image ID="Image3" runat="server" SkinID="Required" />
                        Customer Email:
                    </td>
                    <td valign="top">
                        <asp:TextBox runat="server" ID="CustomerEmail" Width="150px" BackColor="white" BorderColor="ControlText"
                            Height="18px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
                    </td>
                    <td>
                    </td>
                    <td class="lblRight" valign="top">
                        Discount %:
                    </td>
                    <td>
                        <ig:WebPercentEditor ID="DiscountPercent" runat="server">
                        </ig:WebPercentEditor>
                        <ig:WebPercentEditor ID="TaxPercent" runat="server">
                        </ig:WebPercentEditor>
                    </td>
                </tr>
                <tr>
                    <td colspan="5">
                        <br />
                        <asp:ValidationSummary runat="server" ID="summary1" HeaderText="Please check the below Errors:"
                            ShowSummary="false" ShowMessageBox="true" />
                        <asp:GridView runat="server" ID="grdInvoice" AutoGenerateColumns="False" OnPageIndexChanging="grdInvoice_PageIndexChanging"
                            CssClass="mGrid" OnRowCancelingEdit="grdInvoice_RowCancelingEdit" OnRowEditing="grdInvoice_RowEditing"
                            OnRowUpdating="grdInvoice_RowUpdating" AllowPaging="True" OnRowDataBound="grdInvoice_RowDataBound"
                            OnRowDeleting="grdInvoice_RowDeleting">
                            <AlternatingRowStyle CssClass="alt" />
                            <PagerStyle CssClass="pgr" />
                            <SelectedRowStyle BackColor="LemonChiffon" />
                            <Columns>
                                <asp:TemplateField HeaderText="Actions" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" Width="10px" Style="text-align: center;"
                                            CausesValidation="false" CssClass="boxEnabled" Text="Edit">
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkUpdate" runat="server" CommandName="Update" Style="text-align: center;"
                                            Width="10px" CausesValidation="true" CssClass="boxEnabled" Text="Update">
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkCancel" runat="server" CommandName="Cancel" Style="text-align: center;"
                                            CausesValidation="false" Width="10px" CssClass="boxEnabled" Text="Cancel">
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" OnClientClick="javascript:return ConfirmItem(this.id);"
                                            Style="text-align: center;" Width="10px" CssClass="boxEnabled" CausesValidation="false"
                                            Text="Delete">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Item ID" DataField="ItemID" ReadOnly="True" />
                                <asp:TemplateField HeaderText="Description">
                                    <ItemTemplate>
                                        <asp:Label runat="server" Text='<%#Eval("Description") %>' ID="lblDescription" Width="100px"></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox runat="server" ID="txtDescription" Width="100px"></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Unit cost">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblUnitcost" Width="50px"></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox runat="server" ID="txtUnitcost" Width="50px"></asp:TextBox>
                                        <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtUnitcost"
                                            Display="Dynamic" ErrorMessage="Enter valid cost" Text="*" Type="Currency" Operator="DataTypeCheck"></asp:CompareValidator>
                                        <asp:CompareValidator ID="CompareValidator5" runat="server" ControlToValidate="txtUnitcost"
                                            Display="Dynamic" ErrorMessage="Cost should be greater than 0" Text="*" ValueToCompare="0.00"
                                            Operator="greaterthan"></asp:CompareValidator>
                                        <asp:RequiredFieldValidator runat="Server" ID="rv2" ControlToValidate="txtUnitCost"
                                            Display="dynamic" ErrorMessage="Please enter unit cost" Text="*"></asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Qty">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblQuantity" Width="50px"></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox runat="server" ID="txtQuantity" Width="50px"></asp:TextBox>
                                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txtQuantity"
                                            Display="Dynamic" ErrorMessage="Please enter a valid quantity" Text="*" Type="Integer"
                                            Operator="DataTypeCheck"></asp:CompareValidator>
                                        <asp:CompareValidator ID="CompareValidator4" runat="server" ControlToValidate="txtQuantity"
                                            Display="Dynamic" ErrorMessage="Quantity should be greater than 0" Text="*" ValueToCompare="0"
                                            Operator="GreaterThan"></asp:CompareValidator>
                                        <asp:RequiredFieldValidator runat="Server" ID="rv1" ControlToValidate="txtQuantity"
                                            Display="dynamic" ErrorMessage="Please enter quantity" Text="*"></asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ship Cost">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblShipCost" Width="50px" Text='<%#Eval("ShippingCost") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox runat="server" ID="txtShipCost" Width="50px"></asp:TextBox>
                                        <asp:CompareValidator ID="CompareValidator10" runat="server" ControlToValidate="txtShipCost"
                                            Display="Dynamic" ErrorMessage="Enter valid shipping cost" Text="*" Type="Currency"
                                            Operator="DataTypeCheck"></asp:CompareValidator>
                                        <asp:RequiredFieldValidator runat="Server" ID="rv20" ControlToValidate="txtShipCost"
                                            Display="dynamic" ErrorMessage="Please enter shipping cost" Text="*"></asp:RequiredFieldValidator>
                                    </EditItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Ship Total" ReadOnly="true" DataFormatString="{0:N}">
                                    <ItemStyle HorizontalAlign="right" />
                                </asp:BoundField>
                                <asp:BoundField HeaderText="Line Total" DataField="LineTotal" ReadOnly="True" DataFormatString="{0:N}">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:BoundField>
                            </Columns>
                        </asp:GridView>
                        <asp:Panel runat="server" ID="pnlGrid" Visible="false" Width="" Height="" HorizontalAlign="right">
                            <table width="30%" align="right" style="font-size: 11px; color: #000000;">
                                <tr>
                                    <td class="lblRight" style="width: 70%;">
                                        Subtotal:
                                    </td>
                                    <td align="left" style="width: 30%;">
                                        <asp:Label runat="server" ID="SubTotal"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblRight">
                                        Discount:
                                    </td>
                                    <td align="left">
                                        <asp:Label runat="server" ID="DiscountAmount"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblRight">
                                        Shipping:
                                    </td>
                                    <td align="left">
                                        <asp:Label runat="server" ID="ShippingTotal"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblRight">
                                        Tax:
                                    </td>
                                    <td align="left">
                                        <asp:Label runat="server" ID="TaxTotal"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblRight">
                                        Invoice Total:
                                    </td>
                                    <td align="left">
                                        <asp:Label runat="server" ID="InvoiceTotal"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <asp:Panel runat="server" ID="pnlPaid" Visible="false">
                                        <td class="lblRight">
                                            Paid to Date:
                                        </td>
                                        <td align="left">
                                            <asp:Label runat="server" ID="PaidToDate"></asp:Label>
                                        </td>
                                    </asp:Panel>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                </tr>
                <%--<tr>
                    <td colspan="4">
                        <asp:Panel runat="server" ID="pnlButtons">
                            <asp:Button runat="server" ID="Button1" Text="Add Invoice Item" OnClientClick="show();return false;" />
                            <asp:Button runat="server" Text="Add Invoice" ID="Button2" OnClick="btnSave_Click"
                                ValidationGroup="AddInvoice" OnClientClick="return ValidateInvoice('1');" />
                            <asp:Button runat="server" Text="Send as Email" ID="btnSendEmail" OnClick="btnSendEmail_Click"
                                OnClientClick="return ValidateInvoice('0');" ValidationGroup="AddInvoice" />
                        </asp:Panel>
                    </td>
                    <td align="right">
                    </td>
                </tr>--%>
            </table>
             <ig:WebDialogWindow ID="WebDialogWindow1" runat="server" Height="375px" Width="650px"
                Modal="true" InitialLocation="centered" WindowState="Hidden">
                <ContentPane>
                    <Template>
                        <uc1:wucCustomers ID="WucCustomers1" runat="server" />
                    </Template>
                </ContentPane>
                <Header CaptionText="Customers">
                </Header>
            </ig:WebDialogWindow>
            <ig:WebDialogWindow ID="WebDialogWindow2" runat="server" Height="500px" Width="700px"
                Modal="true" InitialLocation="Centered" WindowState="Hidden">
                <ContentPane>
                    <Template>
                        <uc2:wucItems ID="WucItems" runat="server" isSelectVisible="true" />
                    </Template>
                </ContentPane>
                <Header CaptionText="Items">
                </Header>
            </ig:WebDialogWindow>
        </asp:Panel>
        <br />
        <asp:Panel runat="server" ID="pnlPayment" Visible="false">
            <div class="pageheader">
                &nbsp;Invoice Payment History
                <hr class="line" />
            </div>
            <asp:GridView ID="grdPayment" runat="server" AutoGenerateColumns="False" CssClass="mGrid">
                <SelectedRowStyle BackColor="#fffacd" />
                <PagerStyle CssClass="pgr" />
                <FooterStyle CssClass="footer" />
                <AlternatingRowStyle CssClass="alt" />
                <PagerSettings Mode="NumericFirstLast" />
                <Columns>
                    <asp:BoundField DataField="TransID" HeaderText="Trans ID" />
                    <asp:BoundField DataField="AccountNumber" HeaderText="Account No." />
                    <asp:BoundField DataField="Amount" HeaderText="Trans Amt" DataFormatString="{0:N}" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="TransDate" HeaderText="Trans Date" DataFormatString="{0:MM/dd/yyyy}" />
                </Columns>
            </asp:GridView>
        </asp:Panel>
    </div>
    <center>
        <p>
            <asp:Button ID="btnNew" runat="server" Text="New Invoice" CausesValidation="False"
                OnClick="btnNew_Click" />&nbsp;
            <asp:Button ID="btnEdit" runat="server" Text="Edit" CausesValidation="False" OnClick="btnEdit_Click" />
            &nbsp;
            <asp:Button runat="server" ID="btnAdd" Text="Add Invoice Item" OnClientClick="show();return false;"
                Enabled="False" />
            &nbsp;
            <asp:Button runat="server" Text="Save" ID="btnSave" OnClick="btnSave_Click" ValidationGroup="AddInvoice"
                OnClientClick="return ValidateInvoice('1');" Enabled="False" />
            &nbsp;
            <asp:Button runat="server" Text="Send Email" ID="btnSend" OnClick="btnSendEmail_Click"
                OnClientClick="return ValidateInvoice('0');" ValidationGroup="AddInvoice" />
            &nbsp;
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False"
                Enabled="False" OnClick="btnCancel_Click" />&nbsp;
            <asp:Button ID="btnReset" runat="server" Text="Reset" CausesValidation="False" OnClick="btnReset_Click"
                Enabled="False" />
        </p>
    </center>
</asp:Content>
