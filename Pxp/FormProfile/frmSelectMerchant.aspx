<%@ Page Language="C#" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="true" Inherits="frmSelectMerchant" Title="Select Merchant" Codebehind="frmSelectMerchant.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMerchants.ascx" TagName="wucMerchants" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlSearch" runat="server" Height="" Width="">
        <table width="100%">
            <tr><td colspan="2">
                 <asp:ValidationSummary ID="ValidationSummary1" runat="server"></asp:ValidationSummary>
                </td></tr>
            <tr>
                <td valign="top">
                    <table>
                        <tr>
                            <td class="lblEdit">
                                DBA:</td>
                            <td>
                                <asp:TextBox ID="BusinessDBAName" runat="server" EnableViewState="False" Width="120px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Legal:</td>
                            <td>
                                <asp:TextBox ID="BusinessLegalName" runat="server" EnableViewState="False" Width="120px"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                ZID:</td>
                            <td>
                                <asp:TextBox ID="MerchantID" runat="server" EnableViewState="False" Width="120px"></asp:TextBox>
                                <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="MerchantID"
                                    Display="None" ErrorMessage="Invalid ZID" MaximumValue="2147483647" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator></td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                AID:</td>
                            <td>
                                <asp:TextBox ID="AchID" runat="server" EnableViewState="False" Width="120px"></asp:TextBox><asp:RangeValidator
                                    ID="RangeValidator2" runat="server" ControlToValidate="AchID" Display="None"
                                    ErrorMessage="Please enter a valid AID." MaximumValue="100000" MinimumValue="1"
                                    Type="Integer"></asp:RangeValidator></td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                Contact Name:</td>
                            <td>
                                <asp:TextBox ID="BusinessContact" runat="server" Width="120px" EnableViewState="False"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td class="lblEdit">
                                MID:</td>
                            <td>
                                <asp:TextBox ID="SettlePlatformMid" runat="server" EnableViewState="False" Width="120px"></asp:TextBox></td>
                        </tr>
                    </table>
                </td>
                <td valign="top" style="width: 50%">
                    <fieldset>
                        <legend>Advanced Options</legend>
                        <asp:Panel ID="Panel2" runat="server">
                            <table class="advtablesmall">
                                <tr>
                                    <td class="lblEdit">
                                        Phone:</td>
                                    <td>
                                        <asp:TextBox ID="BusinessPhone" runat="server" Width="100px" EnableViewState="False"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td class="lblEdit">
                                        Fax:</td>
                                    <td colspan="1">
                                        <asp:TextBox ID="BusinessFax" runat="server" Width="100px" EnableViewState="False"></asp:TextBox></td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </fieldset>
                </td>
            </tr>
        </table>
        <div class="pagefooter">
            <table width="100%">
                <tr>
                    <td style="width: 43%">
                        <center>
                            <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button CssClass="button"
                                ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False" /></center>
                    </td>
                    <td align="right">
                        Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                            <asp:ListItem Selected="True">10</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>50</asp:ListItem>
                            <asp:ListItem>100</asp:ListItem>
                            <asp:ListItem>250</asp:ListItem>
                        </asp:DropDownList></td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <uc1:wucMerchants ID="grdMerchants" runat="server" />
    <br />
    <div style="text-align: right;">
        <asp:Button ID="btnSelect" CssClass="button" runat="server" Text="Select" OnClick="btnSelect_Click"
            Visible="False" />&nbsp;</div>
</asp:Content>
