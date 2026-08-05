<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmCBReportPosted"
    Title="Chargeback Posted Report" Codebehind="frmCBReportPosted.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphHeader" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Chargeback Posted Report
        </div>
        <div class="intro">
            <p>
                This report will show all chargeback records received organized by card type and
                reason code.</p>
            <ul>
                <li>First Chargeback - These are the initial cardholder disputes</li>
                <li>Reversal - These are the cardholder disputes that were successfully reversed. </li>
                <li>Prearbitration - These are disputes that have been taken to prearbitration. The
                    reversal dispute was challenged again and sent to the card associations for further
                    review.</li>
            </ul>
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
        <asp:Panel runat="server" ID="pnlReport">
            <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="100%">
                <PostBackOptions EnableAjax="true" EnableAsyncUpdateAllTabs="true" EnableLoadOnDemand="false" />
                <Tabs>
                    <ig:ContentTabItem Text="By Card Type" EnableDynamicUpdatePanel="False" AutoSize="True">
                        <Template>
                            <div class="graphsinglegrid">
                                <asp:Panel runat="server" ID="pnlRecords" Visible="false">
                                    <asp:GridView ID="GridView2" ShowFooter="True" CssClass="mGrid" OnRowCreated="grd_RowCreated"
                                        OnRowDataBound="GridView1_RowDataBound" runat="server" AutoGenerateColumns="False">
                                        <AlternatingRowStyle CssClass="alt" />
                                        <FooterStyle BackColor="#e5e5e5" Font-Bold="true" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Card Type">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCardType" runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    Totals:
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Count">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("Type1Count") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType1CountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Amount">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType1AmountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("Type1Amount", "{0:c}") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Type1CountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Count">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Type1AmountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Amount">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Count">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType2CountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%# Bind("Type2Count") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Amount">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType2AmountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label4" runat="server" Text='<%# Bind("Type2Amount", "{0:c}") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Type2CountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Count">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Type2AmountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Amount">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Count">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType3CountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label5" runat="server" Text='<%# Bind("Type3Count") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Amount">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType3AmountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" runat="server" Text='<%# Bind("Type3Amount", "{0:c}") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Type3CountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Count">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Type3AmountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Amount">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                    <div class="bucketfooter">
                                        <table width="100%">
                                            <tr>
                                                <td align="left">
                                                    <asp:DropDownList ID="DropDownList1" runat="server">
                                                        <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                                        <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                                        <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                                        <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:Button ID="btnExport1" CommandName="By Card Type" runat="server" Text="Begin Export"
                                                        OnClick="btnExport1_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </asp:Panel>
                                <asp:Panel runat="server" ID="pnlNoRecords">
                                    No Records Found..
                                </asp:Panel>
                            </div>
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
                <Tabs>
                    <ig:ContentTabItem Text="By Reason Code" EnableDynamicUpdatePanel="False" AutoSize="True"
                        ScrollBars="hidden">
                        <Template>
                            <div class="graphsinglegrid">
                                <asp:Panel runat="server" ID="pnlRecords1" Visible="false">
                                    <asp:GridView ID="GridView1" ShowFooter="True" CssClass="mGrid" OnRowCreated="grd_RowCreated"
                                        OnRowDataBound="GridView1_RowDataBound" runat="server" AutoGenerateColumns="False">
                                        <AlternatingRowStyle CssClass="alt" />
                                        <FooterStyle BackColor="#e5e5e5" Font-Bold="true" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Card Type">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCardType" runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    Totals:
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reason Code">
                                                <ItemTemplate>
                                                    <asp:Label ID="hypReasonCode" CssClass="tooltipclean discrete" runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Count">
                                                <ItemTemplate>
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("Type1Count") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType1CountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Amount">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType1AmountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("Type1Amount", "{0:c}") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Type1CountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Count">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Type1AmountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Amount">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Count">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType2CountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label3" runat="server" Text='<%# Bind("Type2Count") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Amount">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType2AmountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label4" runat="server" Text='<%# Bind("Type2Amount", "{0:c}") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Type2CountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Count">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Type2AmountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Amount">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="Count">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType3CountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label5" runat="server" Text='<%# Bind("Type3Count") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Amount">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblType3AmountTotals" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="Label6" runat="server" Text='<%# Bind("Type3Amount", "{0:c}") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Right" />
                                                <FooterStyle HorizontalAlign="right" />
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Type3CountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Count">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Type3AmountPercent" DataFormatString="{0:#0.00%}" HeaderText="% of Amount">
                                                <ItemStyle HorizontalAlign="Right" />
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                    <div class="bucketfooter">
                                        <table width="100%">
                                            <tr>
                                                <td align="left">
                                                    <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                                                        <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                                        <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                                        <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                                        <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:Button ID="btnExport" CommandName="By Reason Code" runat="server" Text="Begin Export"
                                                        OnClick="btnExport2_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </asp:Panel>
                                <asp:Panel runat="server" ID="pnlNoRecords1">
                                    No Records Found..
                                </asp:Panel>
                            </div>
                        </Template>
                    </ig:ContentTabItem>
                </Tabs>
            </ig:WebTab>
        </asp:Panel>
    </div>
</asp:Content>
