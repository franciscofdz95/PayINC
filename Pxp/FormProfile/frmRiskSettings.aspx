<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmRiskSettings" Title="Risk Settings" Codebehind="frmRiskSettings.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel ID="pnlSettings" runat="server" Height="" Width="" Enabled="false">
        <asp:Panel ID="pnlAVS" runat="server" Height="" Width="">
            <fieldset>
                <legend>AVS Settings - REJECT Transactions If AVS Response Is...</legend>
                <asp:CheckBoxList ID="lstAVS" runat="server">
                </asp:CheckBoxList>
            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlCVV2" runat="server" Height="" Width="">
            <fieldset>
                <legend>CVV2 Settings - REJECT Transactions If CVV2 Response Is...</legend>
                <asp:CheckBoxList ID="lstCVV2" runat="server">
                </asp:CheckBoxList>
            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlDup" runat="server" Height="" Width="">
            <fieldset>
                <legend>Duplicate Velocity Controls - Check For Duplicates If This Option Is Enabled...</legend>
                <table>
                    <tr>
                        <td>
                            Enable Duplicate Checking</td>
                        <td>
                            <asp:CheckBox ID="DuplicateCheck" runat="server" /></td>
                    </tr>
                    <tr>
                        <td>
                            Duplicate Threshold</td>
                        <td>
                            <asp:TextBox ID="DuplicateThreshold" runat="server"></asp:TextBox>
                            (in seconds)
                            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="DuplicateThreshold"
                                Display="Dynamic" ErrorMessage="Duplicate threshold must be between 1 and 604800."
                                MaximumValue="604800" MinimumValue="0" Type="Integer"></asp:RangeValidator></td>
                    </tr>
                </table>
            </fieldset>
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
    <asp:Panel ID="pnlNoSettings" runat="server" Height="" Width="" Visible="true">
        <h2>
            Risk settings are not enabled on your account. Please contact your account representative
            to enable this service.</h2>
    </asp:Panel>
    <asp:Panel ID="pnlTools" runat="server" Height="" Width="">
        <center>
            <p>
                <asp:Button ID="btnEdit" runat="server" Text="Edit" CausesValidation="False" OnClick="btnEdit_Click" />
                &nbsp;
                <asp:Button ID="btnSave" runat="server" Text="Save" Enabled="False" OnClick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False"
                    Enabled="False" OnClick="btnCancel_Click" />&nbsp;
                <asp:Button ID="btnReset" runat="server" Text="Reset" CausesValidation="False" OnClick="btnReset_Click"
                    Enabled="False" />
            </p>
        </center>
    </asp:Panel>
</asp:Content>
