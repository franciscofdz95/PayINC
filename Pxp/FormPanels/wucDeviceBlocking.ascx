<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucDeviceBlocking" Codebehind="wucDeviceBlocking.ascx.cs" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<div>
    <asp:CheckBox ID="EnableDeviceBlocking" runat="server" Text="Enable Device Blocking" />
    <br />
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary runat="server" ShowMessageBox="true" ShowSummary="false" ID="validSumamry"
                ValidationGroup="uc1" />
            <asp:Label runat="server" ID="lblError" Visible="false" SkinID="errorLabel"></asp:Label>
            <table>
                <tr>
                    <td>
                        Trans ID</td>
                    <td colspan="4">
                        <asp:TextBox ID="TransID" runat="server" Width="200px"></asp:TextBox></td>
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
                        Device ID</td>
                    <td>
                        <asp:TextBox ID="DeviceID" runat="server" Width="200px" MaxLength="25" ValidationGroup="uc1"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="RangeValidator2" runat="server" ControlToValidate="DeviceID"
                            ErrorMessage="Device ID is required" Display="none" ValidationGroup="uc1"></asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="DeviceID"
                            ErrorMessage="Please enter a valid device ID" Type="Integer" Display="none" MaximumValue="2147483647"
                            MinimumValue="1" ValidationGroup="uc1"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        Reason</td>
                    <td>
                        <asp:DropDownList runat="Server" ID="ReasonID" Width="205px">
                        </asp:DropDownList>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                        Comments</td>
                    <td>
                        <asp:TextBox ID="ReasonDesc" runat="server" Width="200px" TextMode="MultiLine" MaxLength="255"></asp:TextBox>
                    </td>
                    <td align="left" valign="bottom">
                        <asp:Button ID="btnAddIP" CssClass="button" runat="server" Text="Add Device" OnClick="btnAddDevice_Click"
                            ValidationGroup="uc1" />
                    </td>
                </tr>
            </table>
            <br />
            <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                Font-Size="X-Small" CssClass="mGrid" DataSourceID="odsDeviceBlocking" DataKeyNames="DeviceBlockID">
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <Columns>
                    <asp:BoundField DataField="DeviceID" HeaderText="Device ID" ItemStyle-Width="50px" />
                    <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="150px" />
                    <asp:BoundField DataField="ReasonDesc" HeaderText="Comments" ItemStyle-Width="300px" />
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
            <asp:ObjectDataSource ID="odsDeviceBlocking" runat="server" SelectMethod="GetMerchantDeviceBlocks"
                TypeName="PaymentXP.DataObjects.DataRisk" OldValuesParameterFormatString="original_{0}"
                OnSelecting="odsDeviceBlocking_Selecting">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>

<script type="text/javascript">
$(document).ready(function(){
      
    $('#<%= TransID.ClientID %>').keydown(function(e)
    {
        if (e.keyCode == '13') { 
            e.preventDefault(); 
        } 


        //alert(e.which);
        //backspace and delete
        if (e.keyCode == '8' || e.keyCode == '46')
        {
            $('#<%= DeviceID.ClientID %>').val('');
        }
            
    });
    
    
    
    $('#<%= TransID.ClientID %>').bind({
        cut : function(){
            $('#<%= DeviceID.ClientID %>').val('');
        }
    });

   
    $('#<%= TransID.ClientID %>').keyup(function(e)
    {        
          GetTransactionDevice();          
    });

    function GetTransactionDevice()
    {
        var transid = $('#<%= TransID.ClientID %>').val();                              
        
        $.ajax({
            type:"POST",
            url:"../ajax/AjaxWebservice.asmx/GetDeviceID",
            data:"{TransID: " + transid + "}",
            contentType:"application/json; charset=utf-8",
            dataType:"json",
            success: function(msg)
            {                           
                $('#<%= DeviceID.ClientID %>').val(msg);
            }
            
        });
    }

});
</script>

