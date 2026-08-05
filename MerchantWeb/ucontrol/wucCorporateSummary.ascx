<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="wucCorporateSummary" Codebehind="wucCorporateSummary.ascx.cs" %>
<asp:Panel runat="server" ID="pnlRecords" Height="" Width="700px" Visible="false"
    Style="margin: 0px 5px 0px 5px;">
    <table width="100%">
        <tr>
            <td class="lblRight">
                Total Records Found: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                    OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound"
                    DataSourceID="odsTransactions" OnRowCommand="grd_RowCommand" AllowSorting="True"
                    OnSorting="grd_Sorting" ShowFooter="true">
                    <Columns>
                        <asp:TemplateField HeaderText="ZID" SortExpression="ID">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkZID" Width="35px" runat="server" CommandName="ZID" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="35px" />
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="ID" HeaderText="ZID" SortExpression="ID">
                <ItemStyle Width="45px" HorizontalAlign="left" />
            </asp:BoundField>
                        <asp:BoundField DataField="SettlePlatformMid" HeaderText="MID" Visible="false" SortExpression="SettlePlatformMid">
                            <ItemStyle Width="65px" HorizontalAlign="left" />
                        </asp:BoundField>--%>
                        <asp:BoundField DataField="BusinessDBAName" HeaderText="DBA Name" SortExpression="BusinessDBAName">
                            <ItemStyle Width="150px" HorizontalAlign="left" />
                        </asp:BoundField>
                        <%--  <asp:BoundField DataField="ReportDate" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy}" Visible="false"
                            SortExpression="ReportDate">
                            <ItemStyle Width="50px" HorizontalAlign="left" />
                        </asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Transaction Summary" SortExpression="TransactionTotal">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkTransTotal" runat="server" CommandName="Trans" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="50px" HorizontalAlign="right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Batch Summary" SortExpression="BatchSummary">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkBatchTotal" runat="server" CommandName="Batch" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="50px" HorizontalAlign="right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Chargeback Summary" SortExpression="ChargebacksTotal">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkChargebacksTotal" runat="server" CommandName="Chargeback"
                                    CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="50px" HorizontalAlign="right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Retrieval Summary" SortExpression="RetrievalTotal">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkRetrievalTotal" runat="server" CommandName="Retrieval" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="50px" HorizontalAlign="right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Adjustment Summary" SortExpression="AdjustmentTotal">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkAdjustTotal" runat="server" CommandName="Adjust" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="50px" HorizontalAlign="right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ACH Summary" SortExpression="ACHTotal">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkACHTotal" runat="server" CommandName="ACH" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="50px" HorizontalAlign="right" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Deposit Summary" SortExpression="DepositTotal">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDepositTotal" runat="server" CommandName="Deposit" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle Width="50px" HorizontalAlign="right" />
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                    <FooterStyle CssClass="footer" />
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerSettings Mode="NumericFirstLast" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsTransactions" runat="server" EnablePaging="True" MaximumRowsParameterName="PageSize"
                    OnSelecting="odsTransactions_Selecting" StartRowIndexParameterName="CurrentPage"
                    TypeName="DataGridPaging" SelectCountMethod="GetCorporateSummaryPagingRowCount"
                    SelectMethod="GetCorporateSummaryPaging">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <div class="bucketfooter">
                    <table width="100%">
                        <tr>
                            <td align="left" style="width: 33%;">
                                <asp:LinkButton ID="btnExpExcel" runat="server" OnClick="btnExpExcel_Click">
                                    <span style="height: 25px; vertical-align: middle;">
                                        <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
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
            </td>
        </tr>
    </table>
</asp:Panel>
<br />
<asp:Panel ID="pnlNoRecords" runat="server" Height="30px" Visible="true" Width=""
    HorizontalAlign="left">
    No Records Found...
</asp:Panel>
