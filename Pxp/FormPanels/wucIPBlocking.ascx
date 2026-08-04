<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucIPBlocking" CodeBehind="wucIPBlocking.ascx.cs" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<div>
    <asp:CheckBox ID="EnableIPBlocking" runat="server" Text="Enable IP Blocking" /><br />
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary runat="server" ShowMessageBox="true" ShowSummary="false" ID="validSumamry"
                ValidationGroup="uc3" />
            <asp:Label runat="server" ID="lblError" Visible="false" SkinID="errorLabel"></asp:Label>
            <table>
                <tr>
                    <td>
                        Trans ID
                    </td>
                    <td colspan="4">
                        <asp:TextBox ID="TransID" runat="server" AutoPostBack="true" Width="200px" OnTextChanged="TransID_TextChanged"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="TransID"
                            ErrorMessage="Please enter a valid TransID." MaximumValue="1000000" MinimumValue="1"
                            Type="Integer" Display="None"></asp:RangeValidator>
                        <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="CardNumber"
                            ErrorMessage="Card number is required" Display="None" ValidationGroup="uc2"></asp:RequiredFieldValidator>
                        <asp:CustomValidator ID="CustomValidator2" runat="server" ErrorMessage="Please enter valid card number"
                            ValidationGroup="uc2" Display="None" ControlToValidate="CardNumber" ClientValidationFunction="card_check"></asp:CustomValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td>
                        IP Address
                    </td>
                    <td>
                        <asp:TextBox ID="A1" runat="server" Width="35px" MaxLength="3" ValidationGroup="uc3"></asp:TextBox>.
                    </td>
                    <td>
                        <asp:TextBox ID="A2" runat="server" Width="35px" MaxLength="3" ValidationGroup="uc3"></asp:TextBox>.
                    </td>
                    <td>
                        <asp:TextBox ID="A3" runat="server" Width="35px" MaxLength="3" ValidationGroup="uc3"></asp:TextBox>.
                    </td>
                    <td>
                        <asp:TextBox ID="A4" runat="server" Width="35px" MaxLength="3" ValidationGroup="uc3"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="A1"
                            ErrorMessage="Octet1 is required" Display="None" ValidationGroup="uc3"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="A2"
                            ErrorMessage="Octet2 is required" Display="None" ValidationGroup="uc3"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="A3"
                            ErrorMessage="Octet3 is required" Display="None" ValidationGroup="uc3"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="A4"
                            ErrorMessage="Octet4 is required" Display="None" ValidationGroup="uc3"></asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="A1" ErrorMessage="Octet1 must be between 0 to 255"
                            MaximumValue="255" MinimumValue="0" Type="Integer" Display="None" ValidationGroup="uc3">                           
                        </asp:RangeValidator>
                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="A2" ErrorMessage="Octet2 must be between 0 to 255"
                            MaximumValue="255" MinimumValue="0" Type="Integer" Display="None" ValidationGroup="uc3"></asp:RangeValidator>
                        <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="A3" ErrorMessage="Octet3 must be between 0 to 255"
                            MaximumValue="255" MinimumValue="0" Type="Integer" Display="None" ValidationGroup="uc3"></asp:RangeValidator>
                        <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="A4" ErrorMessage="Octet4 must be between 0 to 255"
                            MaximumValue="255" MinimumValue="0" Type="Integer" Display="None" ValidationGroup="uc3"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        Reason
                    </td>
                    <td colspan="4">
                        <asp:DropDownList runat="Server" ID="ReasonID" Width="205px">
                        </asp:DropDownList>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                        Comments
                    </td>
                    <td colspan="4">
                        <asp:TextBox ID="ReasonDesc" runat="server" Width="200px" TextMode="MultiLine" MaxLength="255"></asp:TextBox>
                    </td>
                    <td align="left" valign="bottom">
                        <asp:Button ID="btnAddIP" CssClass="button" runat="server" Text="Add IP" OnClick="btnAddIP_Click"
                            ValidationGroup="uc3" />
                    </td>
                </tr>
            </table>
            <br />
            <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                CssClass="mGrid" DataSourceID="odsIPBlocking" Width="100%" DataKeyNames="IPBlockID">
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <Columns>
                    <asp:BoundField DataField="IPAddress" HeaderText="IP Address" ItemStyle-Width="50px" />
                    <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="150px" />
                    <asp:BoundField DataField="ReasonDesc" HeaderText="Comments" ItemStyle-Width="300px" />
                    <asp:BoundField DataField="IPBlockID" Visible="False" />
                    <asp:TemplateField ItemStyle-Width="30px">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkDelete" runat="server" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <div style="text-align: right;">
                <asp:Button ID="btnDelete" CssClass="button" runat="server" Text="Delete" OnClick="btnDelete_Click"
                    CausesValidation="false" /></div>
            <asp:ObjectDataSource ID="odsIPBlocking" runat="server" SelectMethod="GetMerchantIPBlocks"
                TypeName="PaymentXP.DataObjects.DataRisk" OldValuesParameterFormatString="original_{0}"
                OnSelecting="odsIPBlocking_Selecting">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
<script type="text/javascript">
    $(document).ready(function () {

        $('#<%= TransID.ClientID %>').keydown(function (e) {
            if (e.keyCode == '13') {
                e.preventDefault();
            }


            //alert(e.which);
            //backspace and delete
            if (e.keyCode == '8' || e.keyCode == '46') {
                $('#<%= A1.ClientID %>').val('');
            }

        });



        $('#<%= TransID.ClientID %>').bind({
            cut: function () {
                $('#<%= A1.ClientID %>').val('');
                $('#<%= A2.ClientID %>').val('');
                $('#<%= A3.ClientID %>').val('');
                $('#<%= A4.ClientID %>').val('');
            }
        });


        $('#<%= TransID.ClientID %>').keyup(function (e) {
            GetTransactionIP();
        });

        function GetTransactionIP() {
            var transid = $('#<%= TransID.ClientID %>').val();

            $.ajax({
                type: "POST",
                url: "../ajax/AjaxWebservice.asmx/GetIPAddress",
                data: "{TransID: " + transid + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var str = msg.split(".").trim();
                    if (str.length > 1) {
                        alert(msg);
                        $('#<%= A1.ClientID %>').val(str[0]);
                        $('#<%= A2.ClientID %>').val(str[1]);
                        $('#<%= A3.ClientID %>').val(str[2]);
                        $('#<%= A4.ClientID %>').val(str[3]);
                    }
                }

            });
        }

    });
</script>
