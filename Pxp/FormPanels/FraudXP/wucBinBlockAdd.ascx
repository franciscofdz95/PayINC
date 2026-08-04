<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucBinBlockAdd.ascx.cs" Inherits="pxp.FormPanels.FraudXP.wucBinBlockAdd" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<script language="javascript" type="text/javascript">
    function getBinNumberInfo(ctr) {
        if ($(ctr).val().trim().length == 6){

            var url = "../ajax/GetBinBlockInfo.aspx";

            $.post(url, { BinNumber: $(ctr).val().trim() },
                function (data) {

                    var obj = $.parseJSON(data);

                    if (obj.Error != null) {
                        $("#" + '<%= lblError.ClientID %>').text(obj.Error);
                    } else {
                        $("#" + '<%= txtCountry.ClientID %>').val(obj.Country);
                        $("#" + '<%= txtBank.ClientID %>').val(obj.Bank);
                        $("#" + '<%= lblError.ClientID %>').text("");
                    }
                }
            );
        }
        
    }

</script>
<div class="dialog">
    
    <table width="100%">
        <tr>
            <td class="lblEditInd2">
                Bin Number:
            </td>
            <td colspan="2">
                <asp:TextBox ID="txtBinNumber" runat="server" onkeyup="getBinNumberInfo(this)" MaxLength="6" Width="180px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                Bank:
            </td>
            <td>
                <asp:TextBox ID="txtBank" runat="server" MaxLength="16" Enabled="false"
                    Width="180px"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="lblEditInd2">
                Country:
            </td>
            <td>
                <asp:TextBox ID="txtCountry" runat="server" MaxLength="16" Enabled="false"
                    Width="180px"></asp:TextBox>
            </td>
        </tr>
        
        <tr>
            <td class="lblEditInd2">
                Comments:
            </td>
            <td>
                <asp:TextBox ID="ReasonDesc" runat="server" Width="180px" TextMode="MultiLine" MaxLength="255"></asp:TextBox>
            </td>
            <td align="left" valign="bottom">
                <asp:Button ID="btnAddBin" CssClass="button" runat="server" Text="Save" OnClick="btnAddBin_Click" />
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td colspan="2">
                <asp:Label ID="lblError" EnableViewState="false" runat="server" Font-Bold="true" ForeColor="Red"></asp:Label>
            </td>
        </tr>
    </table>
</div>
