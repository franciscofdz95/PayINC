<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucAddEditInvoice" Codebehind="wucAddEditInvoice.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="wucCustomers.ascx" TagName="wucCustomers" TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucSelectInventoryItems.ascx" TagName="wucItems" TagPrefix="uc2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<script type="text/javascript" language="javascript">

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
    
    if(document.getElementById("<%=CustomerID.ClientID %>").value.length == 0)
        message = message + "- Please select a customer.\n";
    if(document.getElementById("<%=PONumber.ClientID %>").value.length == 0)
        message = message + "- Please enter PO number.\n";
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
   
//    if(document.getElementById("<%=ShippingAddress1.ClientID %>").value.length == 0)
//        message = message + "- Please enter shipping address.\n";
//    
//    if(document.getElementById("<%=ShippingCity.ClientID %>").value.length == 0)
//        message = message + "- Please enter shipping city.\n";
//        
//    if(document.getElementById("<%=ShippingState.ClientID %>").value.length == 0)
//        message = message + "- Please enter shipping state.\n";  

//    if(document.getElementById("<%=ShippingCountry.ClientID %>").value.length == 0)
//        message = message + "- Please enter shipping country.\n";       
//   
//    if(document.getElementById("<%=ShippingZip.ClientID %>").value.length == 0)
//        message = message + "- Please enter shipping zip.\n";
             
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

function Confirm(btn)
{
    var btndel = document.getElementById(btn);
    if(btndel.className == "boxEnabled")
        return confirm('Are you sure you want to delete this Item?');
    else            
        return false;
}
</script>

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
                Customer ID:
            </td>
            <td align="left" style="width: 34%;" valign="top">
                <asp:TextBox ID="CustomerID" runat="server" Width="149px" BackColor="#E8E8E8" BorderColor="ControlText"
                    Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px" ValidationGroup="AddInvoice"
                    Height="20px" ReadOnly="true"></asp:TextBox>
                <asp:LinkButton runat="Server" ID="lnkCustomers" Text="Lookup" OnClick="lnkCustomers_Click"></asp:LinkButton>
            </td>
            <td style="width: 3%;">
            </td>
            <td class="lblRight" style="width: 16%;" valign="top">
                Invoice Number:
            </td>
            <td style="width: 29%;">
                <asp:Label runat="server" ID="InvoiceID" Width="150px" BackColor="#E8E8E8" BorderColor="ControlText"
                    Height="20px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="lblRight" valign="top">
                Customer Name:
            </td>
            <td>
                <asp:Label ID="CustomerName" runat="server" Width="150px" BackColor="#E8E8E8" BorderColor="ControlText"
                    Height="20px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:Label>
            </td>
            <td>
            </td>
            <td class="lblRight" valign="top">
                Date of Issue:
            </td>
            <td>
                <asp:Label runat="server" ID="SentDate" Width="150px" BackColor="#E8E8E8" BorderColor="ControlText"
                    Height="20px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="lblRight" valign="top">
                Shipping Address:
            </td>
            <td>
                <asp:TextBox runat="server" ID="ShippingAddress1" Width="150px" BorderColor="ControlText"
                    Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
            <td>
            </td>
            <td class="lblRight" valign="top">
                Shipping Address2:
            </td>
            <td>
                <asp:TextBox runat="server" ID="ShippingAddress2" Width="150px" BorderColor="ControlText"
                    Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblRight" valign="top">
                Shipping City:
            </td>
            <td>
                <asp:TextBox runat="server" ID="ShippingCity" Width="150px" BorderColor="ControlText"
                    Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
            <td>
            </td>
            <td class="lblRight" valign="top">
                Shipping State:
            </td>
            <td>
                <asp:TextBox runat="server" ID="ShippingState" MaxLength="2" Width="150px" BorderColor="ControlText"
                    Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblRight" valign="top">
                Shipping Zip:
            </td>
            <td>
                <asp:TextBox runat="server" ID="ShippingZip" Width="150px" BorderColor="ControlText"
                    Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
            <td>
            </td>
            <td class="lblRight" valign="top">
                Shipping Country:
            </td>
            <td>
                <asp:TextBox runat="server" ID="ShippingCountry" Width="150px" BorderColor="ControlText"
                    MaxLength="3" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblRight" valign="top">
                Status:
            </td>
            <td style="width: 55px;" valign="bottom">
                <asp:Label runat="server" ID="Status" Width="150px" BackColor="#E8E8E8" BorderColor="ControlText"
                    Height="20px" BorderStyle="Outset" BorderWidth="1px"></asp:Label>
            </td>
            <td>
            </td>
            <td class="lblRight" valign="top">
                Custom Info1:</td>
            <td>
                <asp:TextBox runat="server" ID="CustomInfo1" Width="150px" BackColor="white" BorderColor="ControlText"
                    Height="20px" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblRight" valign="top">
                PO Number:
            </td>
            <td>
                <asp:TextBox runat="server" ID="PONumber" Width="150px" BackColor="white" BorderColor="ControlText"
                    Height="20px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
            <td>
            </td>
            <td class="lblRight" valign="top">
                Custom Info2:
            </td>
            <td>
                <asp:TextBox runat="server" ID="CustomInfo2" Width="150px" BackColor="white" BorderColor="ControlText"
                    Height="20px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblRight" valign="top">
                Due Date:</td>
            <td>
                <asp:TextBox ID="DueDate" runat="server" Width="150px" TabIndex="14" ValidationGroup="AddInvoice"
                    BackColor="white" BorderColor="ControlText" Height="20px" Style="vertical-align: top;"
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
                    Height="20px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblRight" valign="top">
                Customer Email:
            </td>
            <td>
                <asp:TextBox runat="server" ID="CustomerEmail" Width="150px" BackColor="white" BorderColor="ControlText"
                    Height="20px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:TextBox>
            </td>
            <td>
            </td>
            <td class="lblRight" valign="top">
                Discount %:
            </td>
            <td>
             <ig:WebNumericEditor ID="DiscountPercent" runat="server">
    </ig:WebNumericEditor>
    
    <ig:WebNumericEditor ID="TaxPercent" runat="server">
    </ig:WebNumericEditor>
    
               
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
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" OnClientClick="javascript:return Confirm(this.id);"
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
                                <asp:TextBox runat="server" Text='<%#Eval("Description") %>' ID="txtDescription"
                                    Width="100px"></asp:TextBox>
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
                                <asp:TextBox runat="server" ID="txtShipCost" Width="50px" Text='<%#Eval("ShippingCost") %>'></asp:TextBox>
                                <asp:CompareValidator ID="CompareValidator10" runat="server" ControlToValidate="txtShipCost"
                                    Display="Dynamic" ErrorMessage="Enter valid shipping cost" Text="*" Type="Currency"
                                    Operator="DataTypeCheck"></asp:CompareValidator>
                                <%--  <asp:CompareValidator ID="CompareValidator11" runat="server" ControlToValidate="txtShipCost"
                                    Display="Dynamic" ErrorMessage="Shipping cost should be greater than 0" Text="*"
                                    ValueToCompare="0.00" Operator="greaterthan"></asp:CompareValidator>--%>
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
            <td colspan="3">
            </td>
            <td colspan="2" align="right">
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Panel runat="server" ID="pnlButtons">
                    <asp:Button runat="server" ID="btnAdd" Text="Add Invoice Item" OnClientClick="show();return false;" />
                    <asp:Button runat="server" Text="Add Invoice" ID="btnSave" OnClick="btnSave_Click"
                        ValidationGroup="AddInvoice" OnClientClick="return ValidateInvoice('1');" />
                    <asp:Button runat="server" Text="Send as Email" ID="btnSendEmail" OnClick="btnSendEmail_Click"
                        OnClientClick="return ValidateInvoice('0');" ValidationGroup="AddInvoice" />
                </asp:Panel>
            </td>
            <td align="right">
            </td>
        </tr>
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
        Modal="true" InitialLocation="centered" WindowState="Hidden">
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
