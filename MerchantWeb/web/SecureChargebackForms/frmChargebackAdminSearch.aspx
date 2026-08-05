<%@ Page Language="C#" MasterPageFile="~/MasterPageSelect.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmChargebackAdminSearch"
    Title="CBMS Admin Search" Codebehind="frmChargebackAdminSearch.aspx.cs" %>

<%@ Register Src="~/ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ MasterType VirtualPath="~/MasterPageSelect.master" %>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    <div class="pageheader">
        Chargeback Search</div>
    <fieldset style="width: 800px;">
        <legend>Search Chargeback Cases</legend>
        <asp:Panel runat="server" ID="pnlSearch">
            <table border="0" width="100%">
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td class="lblRight">
                                    Date Search By:
                                </td>
                                <td>
                                    <asp:DropDownList runat="server" ID="ddlDateSearchBy" Width="140px">
                                        <asp:ListItem Value="ReportDate">Report Date</asp:ListItem>
                                        <asp:ListItem Value="TransDate">Trans Date</asp:ListItem>
                                        <asp:ListItem Value="CaseDate">Case Date</asp:ListItem>
                                        <%--  <asp:ListItem Value="RespondByDate">Respond By Date</asp:ListItem>--%>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblRight">
                                    Begin Date:
                                </td>
                                <td>
                                    <ig:WebDatePicker ID="StartDate" runat="server" Width="140px" BackColor="#EFF3FF"
                                        BorderStyle="Solid" BorderWidth="1px" Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblRight">
                                    End Date:</td>
                                <td>
                                    <ig:WebDatePicker ID="EndDate" runat="server" Width="140px" BackColor="#EFF3FF" BorderStyle="Solid"
                                        BorderWidth="1px" Nullable="False">
                                    </ig:WebDatePicker>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblRight">
                                    Case Number:
                                </td>
                                <td>
                                    <asp:TextBox runat="server" ID="tbCaseNumber" Width="135px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblRight">
                                    MID:
                                </td>
                                <td>
                                    <asp:TextBox runat="server" ID="MID" Width="135px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblRight">
                                    DBA:
                                </td>
                                <td>
                                    <asp:TextBox runat="server" ID="tbMerchantDBA" Width="135px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblRight">
                                    ZID:
                                </td>
                                <td>
                                    <asp:TextBox runat="server" ID="ZID" Width="135px"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                        <asp:TextBox runat="server" Visible="false" ID="CBCaseID"></asp:TextBox>
                    </td>
                    <td valign="top">
                        <table>
                            <tr>
                                <td class="lblRight">
                                    Status ID:</td>
                                <td align="left">
                                    <asp:DropDownList ID="CBCaseStatusID" runat="server" Width="250px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td class="lblRight">
                                    Reason Code:</td>
                                <td align="left">
                                    <asp:DropDownList ID="CBReasonCode" runat="server" Width="250px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button runat="server" ID="btnSearch" Text="Search" OnClick="btnSearch_Click1" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click1" /></td>
                </tr>
            </table>
        </asp:Panel>
    </fieldset>
    &nbsp;
    <fieldset style="width: 800px;">
        <legend>Search Results</legend>
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
            <table width="100%">
                <tr>
                    <td class="lblLeft">
                    </td>
                    <td class="lblRight">
                        Total Records Found: <asp:Label ID="lblRecordCount" SkinID="RecordCount" runat="server" Text="0"></asp:Label></td>
                </tr>
            </table>
            <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                OnRowDataBound="GridView1_RowDataBound" Font-Names="Verdana" Font-Size="X-Small"
                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                AllowSorting="true" OnPageIndexChanging="grd_PageIndexChanging" OnRowCommand="grd_RowCommand"
                DataSourceID="ods">
                <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                <Columns>
                    <%--  <asp:TemplateField HeaderText="CBID">
                        <ItemTemplate>
                            <asp:HyperLink ID="hypCBID" runat="server" Text='<%# Bind("CBCaseID") %>' NavigateUrl='<%# "~/SecureRiskForms/frmChargebackQueueDetails.aspx?CBCaseUID=" + Eval("CBCaseUID").ToString() + "&MID=" + Eval("MID").ToString()  %>'></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField SortExpression="RecordType" HeaderText="Record Type">
                        <ItemTemplate>
                      <%--      <asp:LinkButton CommandName="ZID" CommandArgument='<%# Bind("ZID") %>' ID="lbZID"
                                runat="server" Text='<%# Bind("ZID") %>'></asp:LinkButton>--%>
                                
                                 <asp:Literal runat="server" ID="RecordType" Text='<%# Bind("RecordType") %>' ></asp:Literal>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--<asp:BoundField DataField="BusinessDBAName" SortExpression="BusinessDBAName" HeaderText="DBA" />--%>
                    <asp:BoundField DataField="TransDate" SortExpression="TransDate" DataFormatString="{0:M/d/yyyy}"
                        HeaderText="Trans Date" />
                    <asp:BoundField DataField="ReportDate" SortExpression="ReportDate" DataFormatString="{0:M/d/yyyy}"
                        HeaderText="Report Date" />
                    <asp:TemplateField SortExpression="casenumber" HeaderText="Case Number">
                        <ItemTemplate>
                            <asp:HyperLink ID="hypCBSN" runat="server" Text='<%# Bind("casenumber") %>'
                                NavigateUrl='<%# "~/web/SecureChargebackForms/frmChargebackAdminDetails.aspx?CBCaseUID=" + Eval("CBCaseUID").ToString() + "&MID=" + Eval("MerchantID").ToString()  %>'></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                       <asp:BoundField DataField="MerchantID" SortExpression="MerchantID" HeaderText="MID" />
                    
                    
                    <asp:TemplateField HeaderText="CB Reason">
                        <ItemTemplate>
                            <asp:Label ID="lblReason" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CBAmount" ItemStyle-HorizontalAlign="right" SortExpression="CBAmount" DataFormatString="${0:F2}"
                        HeaderText="Amount" />
                    <asp:BoundField DataField="RespondByDate" SortExpression="RespondByDate" HeaderText="Respond By Date"
                        DataFormatString="{0:M/d/yyyy}" />
                    <asp:TemplateField SortExpression="CBCaseStatusID" HeaderText="Case Status">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblCSN" Text='<%# Bind("CBCaseStatusID") %>' Visible="false"></asp:Label>
                             <asp:Label runat="server" ID="LblCBCaseStatusNameNice" Text='<%# Bind("CBCaseStatusNameNice") %>'></asp:Label>
                            <asp:HyperLink runat="server" ID="hypFax" Target="_blank" Visible="false">Submit Fax</asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--<asp:BoundField DataField="CreatedDate" HeaderText="Case Created" DataFormatString="{0:M/d/yyyy}" />--%>
                </Columns>
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
            </asp:GridView>
            <asp:ObjectDataSource runat="server" ID="ods" EnablePaging="true" MaximumRowsParameterName="PageSize"
                StartRowIndexParameterName="CurrentPage" OnSelecting="ods_Selecting" SelectCountMethod="GetChargebackDetailPagingCount"
                SelectMethod="GetChargebackDetailPaging" TypeName="PaymentXP.DataObjects.DataCBCase">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                    <asp:Parameter Name="PageSize" Type="Int32" />
                    <asp:Parameter Name="CurrentPage" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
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
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No data...
        </asp:Panel>
    </fieldset>
    &nbsp;
</asp:Content>
