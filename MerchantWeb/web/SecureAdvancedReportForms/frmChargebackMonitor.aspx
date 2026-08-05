<%@ Page Language="C#" AutoEventWireup="true"
    Title="Chargeback Monitor" Inherits="frmChargebackMonitor" MasterPageFile="~/MasterPageReport.master" Codebehind="frmChargebackMonitor.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Chargeback Monitor
            <div class="headerDesc">
                This report will help you forecast your expected chargeback count for the month
                and provide data on how to reach your target ratio.
            </div>
        </div>
        <asp:Panel ID="pnlDetail" runat="server">
            <table cellpadding="2" cellspacing="2" border="0" style="text-align: left;">
                <tr>
                    <td colspan="2">
                        <br />
                        This Report was pulled as of
                        <% =DateTime.Now %>
                        <br />
                    </td>
                </tr>
                <tr>
                    <th class="lblEdit">
                        Report Date:</th>
                    <td>
                        <asp:DropDownList ID="ddpRun" runat="server" Width="100px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <th class="lblEdit">
                        Target Rato:</th>
                    <td>
                        <%--<asp:TextBox runat="server" ID="txtTarget" Width="95px"></asp:TextBox>--%>
                        <ig:WebPercentEditor MaxValue="100" ID="txtTarget" MinDecimalPlaces="2" runat="server"
                            ValueText="1.00" Width="95px">
                        </ig:WebPercentEditor>
                    </td>
                </tr>
                <%--   <tr>
                    <th class="lblEdit">
                        Report Date To:</th>
                    <td>
                        <igsch:WebDateChooser ID="wdcToDate" runat="server"  ToolTip="To Date"
                            Width="130px">
                        </igsch:WebDateChooser>
                    </td>
               </tr>
                <tr>
                    <th class="lblEdit">
                        Batch Number:</th>
                    <td>
                        <asp:TextBox ID="txtBatchNumber" runat="server" MaxLength="10" Width="125px"></asp:TextBox>
                        <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="txtBatchNumber"
                            Display="dynamic" Text="Invalid Batch" ErrorMessage="Invalid Batch" MaximumValue="2147483647"
                            MinimumValue="1" Type="Integer"></asp:RangeValidator>
                    </td>
                </tr>--%>
                <tr>
                    <th class="lblEdit">
                    </th>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click"
                            PostBackUrl="~/web/SecureAdvancedReportForms/frmChargebackMonitor.aspx" />
                    </td>
                </tr>
            </table>
            <hr />
            <asp:Label runat="server" ID="lblText" CssClass="lblEdit"></asp:Label>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlVisa" runat="server" Visible="False" Width="100%">
            <div class="title1">
                Visa Chargebacks<br />
                <hr class="line" />
            </div>
            <asp:GridView ID="grdV" AutoGenerateColumns="False" CssClass="mGrid" OnRowDataBound="grdV_RowDataBound"
                OnRowCreated="grdV_RowCreated" runat="server">
                <Columns>
                    <asp:TemplateField HeaderText="MID">
                        <ItemTemplate>
                            <asp:Label ID="lblDBA" Text='<%# Bind("MID") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Sales Count" ItemStyle-HorizontalAlign="Right" DataField="VisaCurrentSales"
                        DataFormatString="{0:N0}" />
                    <asp:BoundField HeaderText="CB Count" ItemStyle-HorizontalAlign="Right" DataField="VisaCurrentCB"
                        DataFormatString="{0:N0}" />
                    <asp:TemplateField HeaderText="CB Ratio">
                        <ItemTemplate>
                            <asp:Label ID="lblCBRatio" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sales Count">
                        <ItemTemplate>
                            <asp:Label ID="lblMEFSalesCount" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CB Count">
                        <ItemTemplate>
                            <asp:Label ID="lblMEFCBCount" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Max CB Cnt">
                        <ItemTemplate>
                            <asp:Label ID="lblMET1MaxCBCnt" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CB Ratio">
                        <ItemTemplate>
                            <asp:Label ID="lblMET1CBRatio" runat="server"></asp:Label>%
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Min Sales Cnt">
                        <ItemTemplate>
                            <asp:Label ID="lblMET2MinSalesCnt" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CB Ratio">
                        <ItemTemplate>
                            <asp:Label ID="lblMET2CBRatio" runat="server"></asp:Label>%
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </asp:Panel>
        <br />
        <br />
        <asp:Panel ID="pnlMC" runat="server" Visible="False" Width="100%">
            <div class="title1">
                Mastercard Chargebacks
                <hr class="line" />
            </div>
            *For Mastercard, CB Ratio is calculated from Prior month sales count.
            <asp:GridView ID="grdM" AutoGenerateColumns="False" CssClass="mGrid" OnRowDataBound="grdM_RowDataBound"
                OnRowCreated="grdM_RowCreated" runat="server">
                <Columns>
                    <asp:TemplateField HeaderText="MID">
                        <ItemTemplate>
                            <asp:Label ID="lblDBA" Text='<%# Bind("MID") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Prior Sales Count">
                        <ItemTemplate>
                            <asp:Label ID="lblPriorSalesCount" Text='<%# Bind("MCPriorSales") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Sales Count" ItemStyle-HorizontalAlign="Right" DataField="MCCurrentSales"
                        DataFormatString="{0:N0}" />
                    <asp:BoundField HeaderText="CB Count" ItemStyle-HorizontalAlign="Right" DataField="MCCurrentCB"
                        DataFormatString="{0:N0}" />
                    <asp:TemplateField HeaderText="* CB Ratio">
                        <ItemTemplate>
                            <asp:Label ID="lblCBRatio" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sales Count">
                        <ItemTemplate>
                            <asp:Label ID="lblMEFSalesCount" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CB Count">
                        <ItemTemplate>
                            <asp:Label ID="lblMEFCBCount" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="* CB Ratio">
                        <ItemTemplate>
                            <asp:Label ID="lblMEFCBRatio" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Max CB Cnt">
                        <ItemTemplate>
                            <asp:Label ID="lblMETMaxCBCnt" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="* CB Ratio">
                        <ItemTemplate>
                            <asp:Label ID="lblMETCBRatio" runat="server"></asp:Label>%
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Max CB Cnt">
                        <ItemTemplate>
                            <asp:Label ID="lblNextMETMaxCBCnt" runat="server"></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="* CB Ratio">
                        <ItemTemplate>
                            <asp:Label ID="lblNextMETCBRatio" runat="server"></asp:Label>%
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="right" />
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </asp:Panel>
    </div>
</asp:Content>
