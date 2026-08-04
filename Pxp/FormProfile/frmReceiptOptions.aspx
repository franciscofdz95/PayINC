<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="True"
    Inherits="frmReceiptOptions" Title="Custom Receipt" CodeBehind="frmReceiptOptions.aspx.cs" %>

<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor"
    TagPrefix="pxp" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="server">
    <script type="text/javascript">

        $(document).ready(function () {
            $(".ActiveRadioButtons input").on("click",function () {
                $(".ActiveRadioButtons input").prop("checked", false);

                $(this).prop("checked", true);
            });
        });

        function OpenPreview() {
            window.open("frmWebHostPreview.aspx", "WebHostPreview", "width: 860px, height: 800px, scrollbars=1");
        }
    </script>
    <link href="../css/jquery-theme.css" rel="Stylesheet" />
    <style type="text/css">
        .receipt_options_left_col
        {
            width: 40px;
        }

        .receipt_options_label
        {
            /*
            width: 100px;
            vertical-align: top;
            text-align: right;
            padding-right: 4px;
                */
            vertical-align: top;
            text-align: right;
            font-weight: bold;
            padding: 5px 10px;
        }

        .receipt_options_textbox
        {
            width: 190px;
        }

        /*
        textarea : Body
        {
            font-size: 14px;
        }
            */

        .receipt_options_checkbox
        {
            /*nothing*/
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <br />
    <asp:Panel ID="pnlTools" runat="server" Height="" Width="">
        <center>
            <p>
                <asp:Button ID="btnEdit" runat="server" CssClass="button" Text="Edit" Enabled="true"
                    CausesValidation="False" OnClick="btnEdit_Click" />&nbsp;
                <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" Enabled="False"
                    OnClick="btnSave_Click" />&nbsp;
                <asp:Button ID="btnCancel" runat="server" CssClass="button" Text="Cancel" Enabled="False"
                    CausesValidation="False" OnClick="btnCancel_Click" />&nbsp;
                <asp:Button ID="btnReset" runat="server" CssClass="button" Text="Reset" Enabled="False"
                    CausesValidation="False" OnClick="btnReset_Click" />
            </p>
        </center>
    </asp:Panel>
    <div style="text-align: left;">
        <asp:Panel ID="pnlSettings" runat="server" Height="" Width="">
            <div class="pageheader">
                &nbsp;Email Options
                <hr class="line" />
            </div>
            <b>Note:</b>&nbsp;<i>This page provides options to email a copy of the Receipt to your
                customer. It can also send a separate receipt to you. You can specify the To, CC,
                and BCC of where to send the Merchant Copy.</i>*PLEASE NOTE that the Receipt Option 
            feature does not apply for ACH Voids and ACH Declines*<br />
            <br />
            <div style="padding-left: 5px;">
                <asp:Panel ID="PanelDetail" runat="server">
                    <table>
                        <tr>
                            <td>
                                <table>
                                    <tr>
                                        <td>
                                            <table border="0">
                                                <tr>
                                                    <td colspan="4" style="font-weight: bold">Send Copy of Receipt to Customer for:
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 150px">
                                                        <asp:CheckBox ID="EnableCopyToCustomer" runat="server" CssClass="receipt_options_checkbox"
                                                            Text="Approved Transactions" />
                                                    </td>
                                                    <td style="width: 150px">
                                                        <asp:CheckBox ID="EnableVoidToCustomer" runat="server" CssClass="receipt_options_checkbox"
                                                            Text="Void Transactions" />
                                                    </td>
                                                    <td style="width: 150px">
                                                        <asp:CheckBox ID="EnableCreditToCustomer" runat="server" CssClass="receipt_options_checkbox"
                                                            Text="Credit Transactions" />
                                                    </td>
                                                    <td style="width: 150px">
                                                        <asp:CheckBox ID="EnableDeclinedToCustomer" runat="server" CssClass="receipt_options_checkbox"
                                                            Text="Declined Transactions" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4">&nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <table style="background-color: #F8F8F8">
                                            <tr>
                                                <td>
                                                    <table border="0">
                                                        <tr>
                                                            <td colspan="4" style="font-weight: bold">Send Copy of Receipt to Merchant for:
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">
                                                                <asp:CheckBox ID="EnableCopyToMerchant" CssClass="receipt_options_checkbox" runat="server"
                                                                    Text="Approved Transactions" AutoPostBack="True" OnCheckedChanged="HandleCheckedChanged" />
                                                            </td>
                                                            <td style="width: 150px">
                                                                <asp:CheckBox ID="EnableVoidToMerchant" CssClass="receipt_options_checkbox" runat="server"
                                                                    Text="Void Transactions" AutoPostBack="True" OnCheckedChanged="HandleCheckedChanged" />
                                                            </td>
                                                            <td style="width: 150px">
                                                                <asp:CheckBox ID="EnableCreditToMerchant" CssClass="receipt_options_checkbox" runat="server"
                                                                    Text="Credit Transactions" AutoPostBack="True" OnCheckedChanged="HandleCheckedChanged" />
                                                            </td>
                                                            <td style="width: 150px">
                                                                <asp:CheckBox ID="EnableDeclinedToMerchant" CssClass="receipt_options_checkbox" runat="server"
                                                                    Text="Declined Transactions" AutoPostBack="True" OnCheckedChanged="HandleCheckedChanged" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4">&nbsp;
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Panel ID="pnlEmail" runat="server">
                                                        <table>
                                                            <tr>
                                                                <td class="receipt_options_left_col">&nbsp;
                                                                </td>
                                                                <td class="receipt_options_label">Set To Email:
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="MerchantEmailCsvTo" CssClass="receipt_options_textbox" runat="server"
                                                                        ReadOnly="true" TextMode="MultiLine" Width="300px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="receipt_options_left_col">&nbsp;
                                                                </td>
                                                                <td class="receipt_options_label">Set CC Email:
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="MerchantEmailCsvCc" CssClass="receipt_options_textbox" runat="server"
                                                                        ReadOnly="true" TextMode="MultiLine" Width="300px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td class="receipt_options_left_col">&nbsp;
                                                                </td>
                                                                <td class="receipt_options_label">Set BCC Email:
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="MerchantEmailCsvBcc" CssClass="receipt_options_textbox" runat="server"
                                                                        ReadOnly="true" TextMode="MultiLine" Width="300px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="3">
                                                                    <b>Note:</b>&nbsp;You can add one or more email addresses followed by a semi-colon
                                                                    (;).<br />
                                                                    For example: john@merchant.com;jane@merchant.com
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
            <br />
            <br />
            <div class="pageheader">
                &nbsp;Thermal Printing
                <hr class="line" />
            </div>
            <table border="0" style="margin-left: 5px;">

                <tr>
                    <td style="width:159px;" class="receipt_options_label">Thermal Printing:
                    </td>
                    <td>
                        <asp:CheckBox ID="EnableThermalPrinting" CssClass="receipt_options_checkbox" runat="server"
                            Text="Enable Button: Print (Thermal Version)" AutoPostBack="False" />
                    </td>
                </tr>
            </table>

            <br />
            <br />
            <div class="pageheader">
                &nbsp;Receipt Content
                <hr class="line" />
            </div>

            <table border="0" style="margin-left: 5px;">

                <tr>
                    <td class="receipt_options_label">Header:
                    </td>
                    <td>
                        <asp:TextBox ID="EmailHeader" MaxLength="4000" CssClass="receipt_options_textbox"
                            runat="server" TextMode="MultiLine" ReadOnly="true" Rows="4" Width="300px"></asp:TextBox>
                    </td>
                </tr>


                <tr>
                    <td class="receipt_options_label">Transaction Information:</td>
                    <td>
                        <asp:GridView ID="gvTransaction" CellPadding="5" OnRowDataBound="gvCommon_RowDataBound"
                            CellSpacing="2" runat="server" AutoGenerateColumns="False" GridLines="None">
                            <Columns>


                                <asp:TemplateField HeaderText="Display">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="IsVisible" runat="server" AutoPostBack="false" Text='<%# Bind("FieldName") %>' Checked='<%# Bind("IsVisible") %>' />

                                        <asp:HiddenField runat="server" ID="hidGatewayPageFieldMappingID" Value='<%# Bind("GatewayPageFieldMappingID") %>' />


                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>

                <tr>
                    <td class="receipt_options_label">Customer Information:</td>
                    <td>
                        <asp:GridView ID="gvCustomer" CellPadding="5" OnRowDataBound="gvCommon_RowDataBound"
                            CellSpacing="2" runat="server" AutoGenerateColumns="False" GridLines="None">
                            <Columns>


                                <asp:TemplateField HeaderText="Display">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="IsVisible" runat="server" AutoPostBack="false" Text='<%# Bind("FieldName") %>' Checked='<%# Bind("IsVisible") %>' />

                                        <asp:HiddenField runat="server" ID="hidGatewayPageFieldMappingID" Value='<%# Bind("GatewayPageFieldMappingID") %>' />


                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td class="receipt_options_label">Order Information:</td>
                    <td>
                        <asp:GridView ID="gvOrder" CellPadding="5" OnRowDataBound="gvCommon_RowDataBound"
                            CellSpacing="2" runat="server" AutoGenerateColumns="False" GridLines="None">
                            <Columns>
                                <asp:TemplateField HeaderText="Display">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="IsVisible" runat="server" AutoPostBack="false" Text='<%# Bind("FieldName") %>' Checked='<%# Bind("IsVisible") %>' />

                                        <asp:HiddenField runat="server" ID="hidGatewayPageFieldMappingID" Value='<%# Bind("GatewayPageFieldMappingID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td class="receipt_options_label">Merchant Defined Fields:</td>
                    <td>
                        <asp:GridView ID="gvMerchant" CellPadding="5" OnRowDataBound="gvCommon_RowDataBound"
                            CellSpacing="2" runat="server" AutoGenerateColumns="False" GridLines="None">
                            <Columns>
                                <asp:TemplateField HeaderText="Display">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="IsVisible" runat="server" AutoPostBack="false" Checked='<%# Bind("IsVisible") %>' />
                                        <asp:HiddenField runat="server" ID="hidGatewayPageFieldMappingID" Value='<%# Bind("GatewayPageFieldMappingID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td class="receipt_options_label">Signature:</td>
                    <td style="padding: 8px;">
                        <asp:CheckBox ID="IncludeSignatureLine" CssClass="receipt_options_checkbox" runat="server"
                            Enabled="false" Text="Include Signature Line" />
                    </td>
                </tr>
                <tr>
                    <td class="receipt_options_label">Footer:
                    </td>
                    <td>
                        <asp:TextBox ID="EmailFooter" MaxLength="4000" CssClass="receipt_options_textbox"
                            runat="server" TextMode="MultiLine" ReadOnly="true" Rows="4" Width="300px"></asp:TextBox>
                    </td>
                </tr>
                  <tr>
                    <td class="receipt_options_label">First 6 digits of the card number:
                    </td>
                    <td>
                        <asp:CheckBox ID="MaskCardNumber" CssClass="receipt_options_checkbox" Text ="Mask card number"
                            runat="server" Enabled="false"></asp:CheckBox>
                    </td>
                </tr>
            </table>
            <br />
            <br />
            <div class="pageheader">
                &nbsp;Receipt Preview
                <hr class="line" />
            </div>
            <div style="padding-left: 5px;">
                <br />
                <table border="0">
                    <tr>
                        <td colspan="3">
                            <asp:HyperLink Visible="false" ID="PreviewEmail" runat="server" Target="_blank" NavigateUrl="~/FormTransaction/frmCCReceipt.aspx"
                                Text="Preview Receipt"></asp:HyperLink>
                            <br />
                            <asp:HyperLink ID="PreviewEmailV2" runat="server" Target="_blank" NavigateUrl="~/FormTransaction/frmCCReceiptV2.aspx" Text="Preview Receipt"></asp:HyperLink>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
        <br />
    </div>
</asp:Content>
