<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmCorporateSummary"
    Title="Corporate Merchant Summary" Codebehind="~/web/SecureReportForms/frmCorporateSummary.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Corporate Merchant Summary
    </div>
    <div style="padding-left: 10px;">
        <asp:Panel ID="pnlSearch" runat="server">
            <table>
                <%--<tr>
                            <td valign="top">
                                <table align="center">
                                     <tr>
                                        <td class="lblEdit">
                                            DBA Name:</td>
                                        <td>
                                            <asp:TextBox ID="BusinessDBAName" runat="server" EnableViewState="False" Width="120px"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">
                                            Legal Name:</td>
                                        <td>
                                            <asp:TextBox ID="BusinessLegalName" runat="server" EnableViewState="False" Width="120px"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">
                                            ZID:</td>
                                        <td>
                                            <asp:TextBox ID="MerchantID" runat="server" EnableViewState="False" Width="120px"
                                                MaxLength="10"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="MerchantID"
                                                Display="dynamic" Text="Invalid ZID" ErrorMessage="Invalid ZID" MaximumValue="2147483647"
                                                MinimumValue="1" Type="Integer"></asp:RangeValidator></td>
                                    </tr>--%>
                <tr>
                    <td class="lblEdit">
                        Begin Date:</td>
                    <td>
                        <ig:WebDatePicker ID="wdcFromDate" runat="server"  ToolTip="From Date"
                            Width="130px" Nullable="False">
                        </ig:WebDatePicker>
                    </td>
                </tr>
                <tr>
                    <td class="lblEdit">
                        End Date:</td>
                    <td>
                        <ig:WebDatePicker ID="wdcToDate" runat="server"  ToolTip="From Date"
                            Width="130px" Nullable="False">
                        </ig:WebDatePicker>
                    </td>
                </tr>
                <tr>
                    <td class="lblEdit">
                        MID:</td>
                    <td>
                        <%-- <asp:TextBox ID="SettlePlatformMid" runat="server" EnableViewState="False" Width="120px"></asp:TextBox>--%>
                        <asp:DropDownList runat="server" ID="SettlePlatformMid" Width="132px">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="lblEdit">
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                            ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False" />
                    </td>
                </tr>
                <%--  </table>
                            </td>
                            <td valign="top" style="width: 50%">
                                <fieldset>
                                    <legend>Advanced Options</legend>
                                    <asp:Panel ID="Panel2" runat="server" Height="75px" ScrollBars="Vertical">
                                        <table>
                                            <tr>
                                                <td class="lblEdit">
                                                    Phone:</td>
                                                <td>
                                                    <asp:TextBox ID="BusinessPhone" runat="server" Width="120px" EnableViewState="False"></asp:TextBox></td>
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
                        </tr>--%>
            </table>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
            <fieldset style="width: 760px;">
                <legend>Search Results</legend>
                <table>
                    <tr>
                        <td class="lblLeft">
                            <asp:UpdateProgress ID="UpdateProgress1" runat="server" DisplayAfter="1">
                                <ProgressTemplate>
                                    <b>Loading...</b>&nbsp;&nbsp;<asp:Image ID="aspImg1" runat="server" ImageUrl="~/images/ajax-loader4.GIF" />
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </td>
                        <td class="lblRight">
                            <asp:Label ID="lblRecordCount" runat="server" Text=""></asp:Label></td>
                    </tr>
                </table>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                            CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                            OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                            DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                            OnSorting="grd_Sorting">
                            <Columns>
                                <%--<asp:TemplateField HeaderText="ZID" SortExpression="ID">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkZID" runat="server" CommandName="ZID" CausesValidation="false"></asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle Width="45px" />
                                </asp:TemplateField>--%>
                                <asp:BoundField DataField="ID" HeaderText="ZID" SortExpression="ID">
                                    <ItemStyle Width="45px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="SettlePlatformMid" HeaderText="MID" SortExpression="SettlePlatformMid">
                                    <ItemStyle Width="65px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="BusinessDBAName" HeaderText="DBA Name" SortExpression="BusinessDBAName">
                                    <ItemStyle Width="150px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ReportDate" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy}"
                                    SortExpression="ReportDate">
                                    <ItemStyle Width="50px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="TransactionTotal" HeaderText="Transaction Summary" DataFormatString="{0:c}"
                                    SortExpression="TransactionTotal">
                                    <ItemStyle Width="50px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="BatchSummary" HeaderText="Batch Summary" SortExpression="BatchSummary"
                                    DataFormatString="{0:c}">
                                    <ItemStyle Width="50px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="AdjustmentTotal" HeaderText="Adjustment Summary" SortExpression="AdjustmentTotal"
                                    DataFormatString="{0:c}">
                                    <ItemStyle Width="50px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ChargebacksTotal" HeaderText="Chargeback Summary" SortExpression="ChargebacksTotal"
                                    DataFormatString="{0:c}">
                                    <ItemStyle Width="50px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="RetrievalTotal" HeaderText="Retrieval Summary" SortExpression="RetrievalTotal"
                                    DataFormatString="{0:c}">
                                    <ItemStyle Width="50px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="ACHTotal" HeaderText="ACH Summary" SortExpression="ACHTotal"
                                    DataFormatString="{0:c}">
                                    <ItemStyle Width="50px" />
                                </asp:BoundField>
                                <asp:BoundField DataField="DepositTotal" HeaderText="Deposit Summary" SortExpression="DepositTotal"
                                    DataFormatString="{0:c}">
                                    <ItemStyle Width="50px" />
                                </asp:BoundField>
                            </Columns>
                            <PagerStyle CssClass="pgr" />
                            <FooterStyle CssClass="footer" />
                            <AlternatingRowStyle CssClass="alt" />
                            <PagerSettings Mode="NumericFirstLast" />
                        </asp:GridView>
                        <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                            OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage"
                            TypeName="DataGridPaging">
                            <SelectParameters>
                                <asp:Parameter Name="prms" Type="Object" />
                                <asp:Parameter Name="PageSize" Type="Int32" />
                                <asp:Parameter Name="CurrentPage" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div class="bucketfooter">
                    <table width="100%">
                        <tr>
                            <td align="left" style="width: 33%;">
                                <asp:LinkButton ID="btnExpExcel" runat="server" OnClick="btnExpExcel_Click">
                                    <span style="height: 25px; vertical-align: middle;">
                                        <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                <%-- <asp:LinkButton ID="btnExport" runat="server" OnClick="btnExport_Click" Visible="false">
                                    <span style="height: 25px; vertical-align: middle;">
                                        <asp:Image ID="Image5" runat="server" SkinID="SavePDF" /></span> <span style="margin-left: 5px;">
                                            Save PDF</span></asp:LinkButton>--%>
                            </td>
                            <td align="right">
                                Export:&nbsp;</td>
                            <td align="left">
                                <asp:RadioButtonList ID="rdExport" runat="server" RepeatColumns="2">
                                    <asp:ListItem Selected="true" Value="0">Current Page</asp:ListItem>
                                    <asp:ListItem Value="1">All Pages</asp:ListItem>
                                </asp:RadioButtonList></td>
                            <td align="right" style="width: 33%;">
                                Page Size:
                                <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                    <asp:ListItem Selected="True">10</asp:ListItem>
                                    <asp:ListItem>15</asp:ListItem>
                                    <asp:ListItem>25</asp:ListItem>
                                    <asp:ListItem>50</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </div>
            </fieldset>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No Records Found...
        </asp:Panel>
    </div>
</asp:Content>
