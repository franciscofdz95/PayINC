<%@ Control Language="C#" AutoEventWireup="true" Inherits="ucontrol_wucCBQueue" Codebehind="wucCBQueue.ascx.cs" %>
<%@ Register Src="wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<asp:Panel ID="pnlChargebackDay" runat="server" Visible="False">
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <table width="100%">
        <tr>
            <td class="lblRight">
                Total Records Found: <asp:Label ID="lblRecordCount" Text="0" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gvExport" AutoGenerateColumns="false" ShowFooter="true" OnRowDataBound="grdCCChargebackDetail_RowDataBoundExportOnly"
                    runat="server">
                    <Columns>
                        
                        <asp:BoundField DataField="ReportDate" HeaderText="Case Date" />
                        <asp:BoundField DataField="CBCaseStatusName" HeaderText="Case Status" />
                        <asp:BoundField DataField="TransDate" HeaderText="Trans Date" />
                        <asp:BoundField DataField="casenumber" HeaderText="Case Number" ItemStyle-CssClass="lnbwidth" />
                        <asp:BoundField DataField="CardType" HeaderText="Card Type" SortExpression="CARDTYPE" />
                        <asp:BoundField DataField="CardNumber" HeaderText="Card Number" />
                        <asp:BoundField DataField="CBReasonCode" HeaderText="Reason Code" />
                        
                        <asp:BoundField DataField="CBReasonCodeDesc" HeaderText="Reason Code Desc" />
                        <asp:TemplateField HeaderText="Case Type" SortExpression="CBTYPE">
                            <ItemTemplate>
                                <asp:Label ID="lblCBType" runat="server" Text='<%# Bind("CBType") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount" SortExpression="CBAmount2">
                            <ItemTemplate>
                                <asp:Label ID="btnAmount" runat="server"></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblGTAmount" runat="server"></asp:Label>
                            </FooterTemplate>
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterStyle HorizontalAlign="Right" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Respond By" SortExpression="RESPONDBYDATE2">
                            <ItemTemplate>
                                <asp:Label ID="lblRespondByDate" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Recommended Respond By" SortExpression="RECOMMENDEDRESPONDBYDATE">
                            <ItemTemplate>
                                <asp:Label ID="lblRecommendedRespondBy" runat="server" Text='<%# Bind("RecommendedRespondBy", "{0:MM/dd/yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ReferenceNumber" HeaderText="ARN" />
                    </Columns>
                </asp:GridView>
                <asp:GridView ID="grdCCChargebackDetail" runat="server" AutoGenerateColumns="False"
                    OnSorting="grdCCChargebackDetail_Sorting" AllowPaging="True" AllowSorting="True"
                    OnRowCommand="grdCCChargebackDetail_RowCommand" CssClass="mGrid" Font-Names="Verdana"
                    Font-Size="X-Small" DataSourceID="odsChargeBack" CellPadding="3" DataKeyNames="CardNo,REPORTDATE"
                    OnRowDataBound="grdCCChargebackDetail_RowDataBound" OnPageIndexChanging="grdCCChargebackDetail_PageIndexChanging"
                    ShowFooter="True">
                    <FooterStyle CssClass="footer" />
                    <PagerStyle CssClass="pgr" />
                    <AlternatingRowStyle CssClass="alt" />
                    <PagerSettings FirstPageText="&#171;" LastPageText="&#187;" Mode="NumericFirstLast" />
                    <Columns>
                        <asp:TemplateField HeaderText="Case Type" SortExpression="RecordType">
                            <ItemTemplate>
                                <asp:Label ID="lblRecordType" runat="server" Text='<%# Bind("RecordType") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Case Date" SortExpression="REPORTDATE">
                            <ItemTemplate>
                                <asp:Label ID="lblReportDate" runat="server" Text='<%# Bind("ReportDate", "{0:MM/dd/yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                Grand&nbsp;Total:
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="TransDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False"
                            HeaderText="Trans Date" SortExpression="TRANSDATE"></asp:BoundField>
                        <asp:TemplateField HeaderText="Case No" ItemStyle-CssClass="lnbwidth">
                            <ItemTemplate>
                                <asp:HyperLink ID="hypCaseNumber" CssClass="lbb" runat="server" Text='<%# Bind("casenumber") %>'></asp:HyperLink>
                                <asp:Literal runat="server" ID="litCBTypeDescrition"></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                       
                        <asp:TemplateField HeaderText="Case Type" SortExpression="CBTYPE">
                            <ItemTemplate>
                                <asp:Label ID="lblCBType" runat="server" Text='<%# Bind("CBType") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reason">
                            <ItemTemplate>
                                <%--<asp:HyperLink runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("CBReasonCode") %>' ID="hypCBReasonCode"></asp:HyperLink>--%>
                                <asp:Label runat="server" CssClass="tooltipclean discrete" Text='<%# Bind("CBReasonCode") %>'
                                    ID="lblCBReasonCode"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Card No" SortExpression="CARDNUMBER">
                            <ItemTemplate>
                                <asp:Literal ID="litCard" runat="server"></asp:Literal><asp:Label ID="lblCardNumber"
                                    runat="server" Text='<%# Bind("CardNumber") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount" SortExpression="CBAmount2">
                            <ItemTemplate>
                                <asp:Label ID="btnAmount" runat="server"></asp:Label>
                                <asp:Label ID="lblCBTransTypeName" runat="server"></asp:Label>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="lblGTAmount" runat="server"></asp:Label>
                            </FooterTemplate>
                            <ItemStyle HorizontalAlign="Right" />
                            <FooterStyle HorizontalAlign="Right" />
                        </asp:TemplateField>                        
                         <asp:TemplateField HeaderText="Respond By" SortExpression="RESPONDBYDATE2">
                            <ItemTemplate>
                                <asp:Label ID="lblRespondByDate" CssClass="tooltipclean discrete" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField> 
                         <asp:TemplateField HeaderText="Recommended Respond By" SortExpression="RECOMMENDEDRESPONDBYDATE">
                            <ItemTemplate>
                                <asp:Label ID="lblRecommendedRespondBy" runat="server" Text='<%# Bind("RecommendedRespondBy", "{0:MM/dd/yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField SortExpression="CBCaseStatusID" HeaderText="Case Status">
                            <ItemTemplate>
                                <asp:Label ID="lblCaseStatus" runat="server">
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <div>
                                    <asp:HyperLink runat="server" ID="hypView" CssClass="boxenabled lbb fakebutton" style="text-decoration:none; width:40px;" Visible="false">View</asp:HyperLink>

                                    <asp:Label runat="server" ID="lblNone" CssClass="lbb" Style="color: #ababab; width:40px;">None</asp:Label>

                                    <asp:LinkButton runat="server" CommandName="accept" CssClass="boxenabled lbb fakebutton" style="text-decoration:none; width:40px;" CommandArgument='<%# Bind("UID") %>'
                                        OnClientClick="return confirm('Are you sure you want to accept this chargeback and assume responsibility?')"
                                        ID="lbAccept">Accept<br />Liability</asp:LinkButton>

                                    <asp:HyperLink runat="server" CssClass="boxenabled lbb fakebutton" style="text-decoration:none; width:40px;" ID="hypOpenCase">Dispute<br />Case</asp:HyperLink>

                                    <asp:LinkButton runat="server" CommandName="reopen_cb" CssClass="boxenabled lbb fakebutton" style="text-decoration:none; width:40px;" CommandArgument='<%# Bind("UID") %>' Visible="false"
                                        OnClientClick="return confirm('Are you sure you want to re-open this case?')"
                                        ID="btnReOpenCase">Re-Open</asp:LinkButton>


                                </div>
                            </ItemTemplate>
                            <ItemStyle Width="110px" />
                        </asp:TemplateField>
                        <asp:BoundField Visible="False" DataField="CardType" HeaderText="Card Type" SortExpression="CARDTYPE" />
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>
                <div class="bucketfooter">
                    <table width="100%">
                        <tr>
                            <td align="left">
                                <asp:DropDownList ID="ddlRange" runat="server">
                                    <asp:ListItem Value="Current">Export Current Page</asp:ListItem>
                                    <asp:ListItem Value="All">Export All Pages</asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList ID="ddlSelectExportFormat" runat="server">
                                    <asp:ListItem Value="excel">in Excel Format</asp:ListItem>
                                    <asp:ListItem Value="pdf">in PDF Format</asp:ListItem>
                                    <asp:ListItem Value="csv">in CSV Format</asp:ListItem>
                                    <asp:ListItem Value="tab">in Tab Delimited Format</asp:ListItem>
                                </asp:DropDownList>
                                <asp:Button ID="btnExport" runat="server" Text="Begin Export" OnClick="btnExport_Click" />
                            </td>
                            <td align="right">
                                Page Size:
                                <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                                    <asp:ListItem Selected="True">10</asp:ListItem>
                                    <asp:ListItem>25</asp:ListItem>
                                    <asp:ListItem>50</asp:ListItem>
                                    <asp:ListItem>100</asp:ListItem>
                                    <asp:ListItem>250</asp:ListItem>
                                    <asp:ListItem>500</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>
    <asp:ObjectDataSource ID="odsChargeBack" runat="server" SelectMethod="GetChargebackDetailPaging"
        EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetChargebackDetailPagingCount"
        StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
        OnSelecting="odsChargeBack_Selecting" TypeName="PaymentXP.DataObjects.DataCBCase">
        <SelectParameters>
            <asp:Parameter Name="prms" Type="Object" />
            <asp:Parameter Name="PageSize" Type="Int32" />
            <asp:Parameter Name="CurrentPage" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Panel>
<asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="false">
    No Records Found...</asp:Panel>
