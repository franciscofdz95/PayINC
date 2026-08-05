<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmCBReportSummaryUniversal"
    Title="Chargeback Code Summary" Codebehind="frmCBReportSummaryUniversal.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Chargeback Code Summary
        </div>
        <div class="intro">
            This report will combine chargeback disputes across all card types to a universal
            reason description. Use this report to quickly analyze the general cause of cardholder
            disputes.
        </div>
        <asp:Panel ID="pnlFilter" Visible="true" runat="server">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <table border="0">
                        <tr>
                            <td>
                                Date Range:</td>
                            <td>
                                <asp:DropDownList runat="server" AutoPostBack="true" ID="ddlDateRange" OnSelectedIndexChanged="ddlTimeFrame_SelectedIndexChanged"
                                    Width="130px">
                                    <asp:ListItem Value="-1">Select Time Frame</asp:ListItem>
                                    <asp:ListItem Value="1">Last 30 days</asp:ListItem>
                                    <asp:ListItem Value="2">Last 60 days</asp:ListItem>
                                    <asp:ListItem Value="3">Last 90 days</asp:ListItem>
                                    <asp:ListItem Value="4">Last Month</asp:ListItem>
                                    <asp:ListItem Value="5">Month to Date</asp:ListItem>
                                    <asp:ListItem Selected="True" Value="6">From Beginning</asp:ListItem>
                                </asp:DropDownList></td>
                        </tr>
                        <tr>
                            <td>
                                Begin Date:</td>
                            <td>
                                <ig:WebDatePicker ID="SearchBeginDate" runat="server" ToolTip="From Date" Width="130px"
                                    Nullable="False">
                                </ig:WebDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                End Date:</td>
                            <td>
                                <ig:WebDatePicker ID="SearchEndDate" runat="server" ToolTip="To Date" Width="130px"
                                    Nullable="False">
                                </ig:WebDatePicker>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:Button runat="server" ID="btnFilter" Text="Search" OnClick="btnSearch_Click" />
        </asp:Panel>
        <br />
        <asp:Panel runat="server" ID="pnlReport" Visible="false">
            <asp:GridView ID="GridView1" ShowFooter="True" CssClass="mGrid" OnRowDataBound="GridView1_RowDataBound"
                runat="server" AutoGenerateColumns="False">
                <AlternatingRowStyle CssClass="alt" />
                <FooterStyle BackColor="#e5e5e5" Font-Bold="true" />
                <Columns>
                    <asp:TemplateField HeaderText="Chargeback Reason">
                        <ItemTemplate>
                            <%-- <asp:Label ID="hypReasonCode" CssClass="tooltipclean discrete" runat="server"></asp:Label>--%>
                            <asp:HyperLink Style="text-decoration: none;" ID="hypUniversalDescription" CssClass="tooltipclean discrete"
                                Text='<%# Bind("UniversalDescription") %>' runat="server"></asp:HyperLink>
                        </ItemTemplate>
                        <FooterTemplate>
                            Totals:
                        </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("count") %>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="lblCountTotals" runat="server"></asp:Label>
                        </FooterTemplate>
                        <ItemStyle HorizontalAlign="Right" />
                        <FooterStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Amount">
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("amount", "{0:c}") %>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="lblAmountTotals" runat="server"></asp:Label>
                        </FooterTemplate>
                        <ItemStyle HorizontalAlign="Right" />
                        <FooterStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="% of Count">
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("PercentofCBCount", "{0:0.00%}") %>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="lblPerCountTotals" runat="server"></asp:Label>
                        </FooterTemplate>
                        <ItemStyle HorizontalAlign="Right" />
                        <FooterStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="% of Amount">
                        <ItemTemplate>
                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("PercentofCBAmount", "{0:0.00%}") %>'></asp:Label>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="lblPerAmountTotals" runat="server"></asp:Label>
                        </FooterTemplate>
                        <ItemStyle HorizontalAlign="Right" />
                        <FooterStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <div class="bucketfooter">
                <div class="bucketfooterleft">
                    <table width="100%">
                        <tr>
                            <td align="left">
                                <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                                    <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                    <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                    <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                    <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                                </asp:DropDownList>
                                <asp:Button ID="btnExport" runat="server" Text="Begin Export" OnClick="btnExport_Click" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlNoRecords">
            No Records Found..
        </asp:Panel>
    </div>
</asp:Content>
