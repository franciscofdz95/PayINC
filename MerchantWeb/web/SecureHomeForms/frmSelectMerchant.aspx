<%@ Page Language="C#" MasterPageFile="~/MasterPageSelect.master" AutoEventWireup="true" Inherits="frmSelectMerchant" Title="Select Merchant" Codebehind="frmSelectMerchant.aspx.cs" %>

<%@ Register Src="~/ucontrol/wucMerchants.ascx" TagName="wucMerchants" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        function SetFocus()
        {
            document.getElementById('<%=BusinessDBAName.ClientID %>').focus();
            startTimeoutTimer();
        }
        window.onload = SetFocus;
    </script>

    <div class="pageheader">
        Select Merchant
    </div>
    <div runat="server" id="div1">
        <fieldset>
            <legend>Merchants - Search Criteria</legend>
            <asp:Panel ID="pnlSearch" runat="server">
                <table width="100%">
                    <tr>
                        <td valign="top">
                            <table width="100%" align="center">
                                <tr>
                                    <td colspan="2">
                                        <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="MerchantID"
                                            Display="dynamic" Text="Invalid ZID" ErrorMessage="Invalid ZID" MaximumValue="2147483647"
                                            MinimumValue="1" Type="Integer"></asp:RangeValidator></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        DBA Name:</td>
                                    <td align="left">
                                        <asp:TextBox ID="BusinessDBAName" runat="server" EnableViewState="False" Width="120px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Legal Name:</td>
                                    <td align="left">
                                        <asp:TextBox ID="BusinessLegalName" runat="server" EnableViewState="False" Width="120px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        ZID:</td>
                                    <td align="left">
                                        <asp:TextBox ID="MerchantID" runat="server" EnableViewState="False" Width="120px"
                                            MaxLength="10"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        ACH ID:</td>
                                    <td align="left">
                                        <asp:TextBox ID="AchID" runat="server" EnableViewState="False" Width="120px" MaxLength="6"></asp:TextBox>
                                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="AchID"
                                            Display="dynamic" ErrorMessage="Please enter a valid AID." MaximumValue="100000"
                                            MinimumValue="1" Text="Invalid AID" Type="Integer"></asp:RangeValidator></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        MID:</td>
                                    <td align="left">
                                        <asp:TextBox ID="SettlePlatformMid" runat="server" EnableViewState="False" Width="120px"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                    </td>
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                    </td>
                                    <td align="left">
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                                            ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False" /></td>
                                </tr>
                            </table>
                        </td>
                        <td valign="top" style="width: 50%">
                            <fieldset>
                                <legend>Advanced Options</legend>
                                <asp:Panel ID="Panel2" runat="server" Height="90px" ScrollBars="Vertical">
                                    <table>
                                        <tr>
                                            <td class="lblEdit">
                                                Contact Phone:</td>
                                            <td>
                                                <asp:TextBox ID="BusinessPhone" runat="server" Width="120px" EnableViewState="False"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td class="lblEdit">
                                                Business DBA Phone:</td>
                                            <td>
                                                <asp:TextBox ID="BusinessDBAPhone" runat="server" Width="120px" EnableViewState="False"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td class="lblEdit">
                                                Fax:</td>
                                            <td colspan="1">
                                                <asp:TextBox ID="BusinessFax" runat="server" Width="120px" EnableViewState="False"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td class="lblEdit">
                                                Contact Name:</td>
                                            <td>
                                                <asp:TextBox ID="BusinessContact" runat="server" Width="120px" EnableViewState="False"></asp:TextBox></td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </fieldset>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </fieldset>
        <br />
        <uc1:wucMerchants ID="grdMerchants" WidthGrid="715px" runat="server"></uc1:wucMerchants>
        <br />
        <div style="text-align: right;">
            <asp:Button ID="btnSelect" runat="server" Text="Select" OnClick="btnSelect_Click"
                Visible="False" />&nbsp;</div>
    </div>
</asp:Content>
