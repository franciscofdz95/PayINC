<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucAddEditInventoryItems" Codebehind="wucAddEditInventoryItems.ascx.cs" %>
<%--<%@ Register Assembly="Infragistics2.WebUI.WebDataInput.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>--%>
<asp:Panel runat="server" ID="pnlItems">
    <table cellspacing="2" width="100%">
        <tr>
            <td align="left" valign="top" colspan="4">
                <asp:ValidationSummary ID="vsNotes" runat="server" ShowSummary="false" ShowMessageBox="true"
                    ValidationGroup="NewItem" />
                <asp:Label runat="server" ID="lblErr" Text="Please Enter Items" Visible="false" SkinID="error"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="left" valign="top" class="lblRight" style="width: 13%;">
                Item ID:</td>
            <td align="left" valign="top">
                <asp:Label runat="server" ID="ItemID" Width="150px" BackColor="#E8E8E8" BorderColor="ControlText"
                    Height="20px" Style="vertical-align: top;" BorderStyle="Outset" BorderWidth="1px"></asp:Label>
            </td>
            <td align="left" valign="top" class="lblRight" style="width: 13%;">
                Item Name:</td>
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
                Unit Cost:</td>
            <td align="left" valign="top">
                <asp:TextBox ID="UnitCost" runat="server" ValidationGroup="NewItem"></asp:TextBox>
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
                <asp:TextBox ID="ShippingCost" runat="server" ValidationGroup="NewItem"></asp:TextBox>
                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="ShippingCost"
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
        <tr>
            <td style="width: 121px">
                &nbsp;
            </td>
            <td>
                <asp:Button ID="btnAdd" runat="server" Text="Save" OnClick="btnAdd_Click" ValidationGroup="NewItem" />
                &nbsp;
                <asp:Button ID="btnCancel" runat="server" Text="Clear" CausesValidation="false"
                    OnClick="btnCancel_Click" />&nbsp;
            </td>
        </tr>
    </table>
</asp:Panel>
