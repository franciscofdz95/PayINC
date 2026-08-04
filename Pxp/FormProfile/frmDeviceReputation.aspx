<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmDeviceReputation" Title="Device Reputation" Codebehind="frmDeviceReputation.aspx.cs" %>

<%@ Register Src="../FormPanels/wucDeviceBlocking.ascx" TagName="wucDeviceBlocking"
    TagPrefix="uc1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <div style="text-align: left;">
        <asp:Panel ID="pnlSettings" runat="server" Height="" Width="">
            <div class="pageheader">
                &nbsp;Device Reputation Rules
                <hr class="line" />
            </div>
            <b>Note: </b><i>You can decline transactions that are linked to high risk devices. This feature is
                available if you are using our Hosted Payment Page Solution.</i><br />
            <br />
            <asp:Panel ID="Panel1" runat="server">
                <table width="100%" cellpadding="5">
                    <tr>
                        <td style="width: 400px">
                            Transactions associated with fraud</td>
                        <td>
                            <asp:CheckBox ID="DeviceDeclineResult" runat="server" Text="" /><a class="tooltip"
                                href="#" tabindex="1000"> Decline<span>Decline transaction if device is associated with fraud.</span></a></td>
                    </tr>
                    <tr runat="server" visible="false">
                        <td style="width: 400px">
                            Transactions with a REVIEW response</td>
                        <td>
                            <asp:CheckBox ID="DeviceReviewResult" runat="server" Text="" /><a class="tooltip"
                                href="#" tabindex="1000"> Decline<span>Add description</span></a></td>
                    </tr>
                </table>
            </asp:Panel>
            <br />
            <br />
            <div class="pageheader">
                &nbsp;Device Reputation Threshold Setting
                <hr class="line" />
            </div>
            <b>Note: </b><i>The settings below allow you to prevent duplicate transactions originated
                from the same device. </i>
            <br />
            <br />
            <asp:Panel ID="Panel2" runat="server">
                <table width="100%" cellpadding="5">
                    <tr>
                        <td style="width: 400px">
                            Enable Duplicate Device Threshold Check</td>
                        <td>
                            <asp:CheckBox ID="EnableDuplicateDeviceThreshold" Text="" runat="server" /></td>
                    </tr>
                    <tr>
                        <td style="width: 400px">
                            Duplicate device threshold</td>
                        <td>
                            <asp:TextBox ID="DuplicateDeviceThreshold" runat="server" Width="75px"></asp:TextBox>
                            (in seconds)<asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="DuplicateDeviceThreshold"
                                Display="None" ErrorMessage="Amount must be between 0 and 10000000" MaximumValue="10000000"
                                MinimumValue="0" Type="Integer"></asp:RangeValidator></td>
                    </tr>
                </table>
            </asp:Panel>
            <br />
            <br />
            <div class="pageheader">
                &nbsp;High Risk Device Negative List
                <hr class="line" />
            </div>
            <b>Note: </b><i>You can add devices that you think are linked to high risk activities.
            </i>
            <br />
            <br />
            <asp:Panel ID="pnlDeviceBlocking1" runat="server">
                <uc1:wucDeviceBlocking ID="WucDeviceBlocking1" runat="server" />
            </asp:Panel>
        </asp:Panel>
        <br />
        <div align="right">
            <table>
                <tr>
                    <td>
                        <asp:Image ID="Image7" runat="server" SkinID="Required" Visible="False" /></td>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Required field" ForeColor="Red" Visible="False"></asp:Label></td>
                </tr>
            </table>
        </div>
    </div>
    <asp:Panel ID="pnlTools" runat="server" Height="" Width="">
        <center>
            <p>
                <asp:Button ID="btnEdit" CssClass="button" runat="server" Text="Edit" CausesValidation="False" OnClick="btnEdit_Click" />
                &nbsp;
                <asp:Button ID="btnSave" CssClass="button" runat="server" Text="Save" Enabled="False" OnClick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnCancel" CssClass="button" runat="server" Text="Cancel" CausesValidation="False"
                    Enabled="False" OnClick="btnCancel_Click" />&nbsp;
            </p>
        </center>
    </asp:Panel>
</asp:Content>
