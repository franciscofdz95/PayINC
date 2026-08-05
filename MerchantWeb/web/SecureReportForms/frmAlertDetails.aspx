<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" Title="Alert Details Report" AutoEventWireup="true" CodeBehind="frmAlertDetails.aspx.cs" Inherits="frmAlertDetails" %>

<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../../ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Alert Details
    </div>
    <uc1:wucMessage ID="wucMessage1" runat="server" />
    <asp:ValidationSummary ID="ValidationSummary1" runat="server" />
    <br />
    <div style="padding-left: 10px;">
        <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch">
            <table>
                <tr>
                    <td class="lblEdit">From:
                    </td>
                    <td>
                        <asp:TextBox ID="SearchBeginDate" runat="server" Width="120px"></asp:TextBox>
                        <cc1:CalendarExtender ID="calSearchBeginDate" runat="server" Enabled="True" PopupButtonID="imgSearchBeginDate"
                            TargetControlID="SearchBeginDate">
                        </cc1:CalendarExtender>
                        <asp:ImageButton ID="imgSearchBeginDate" runat="Server" AlternateText="Click to show calendar"
                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="SearchBeginDate"
                            Display="None" ErrorMessage="From date must be between 1/1/1950 to 1/1/2079"
                            MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="SearchBeginDate"
                            Display="None" ErrorMessage="Please enter FROM date."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="lblEdit">To:
                    </td>
                    <td>
                        <asp:TextBox ID="SearchEndDate" runat="server" Width="120px"></asp:TextBox>
                        <cc1:CalendarExtender ID="calSearchEndDate" runat="server" Enabled="True" PopupButtonID="imgSearchEndDate"
                            TargetControlID="SearchEndDate">
                        </cc1:CalendarExtender>
                        <asp:ImageButton ID="imgSearchEndDate" runat="Server" AlternateText="Click to show calendar"
                            CausesValidation="false" ImageUrl="~/images/Calendar_scheduleHS.png" />
                        <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="SearchEndDate"
                            Display="None" ErrorMessage="To date must be between 1/1/1950 to 1/1/2079"
                            MaximumValue="1/1/2079" MinimumValue="1/1/1950" Type="Date"></asp:RangeValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="SearchEndDate"
                            Display="None" ErrorMessage="Please enter TO date."></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="SearchEndDate"
                            Display="None" ErrorMessage="TO date should be greater than FROM date." ControlToCompare="SearchBeginDate" Type="Date" Operator="GreaterThanEqual"></asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td class="lblEdit">Outcome:
                    </td>
                    <td>
                        <asp:DropDownList runat="server" ID="ddlOutcome" Width="130px"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;<asp:Button
                            CssClass="button" ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"
                            CausesValidation="False" /></td>
                </tr>
            </table>
        </asp:Panel>
        <br />

        <asp:Panel runat="server" Visible="false" ID="pnlRecords">
            <div>
                <div style="float: right;">
                    Record Count:
                        <asp:Label ID="lblSummary" runat="server" Text="0"></asp:Label>
                </div>
                <div>
                    Page Size:
                                                <asp:DropDownList ID="cboSummary" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboSummary_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True">10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>50</asp:ListItem>
                                                    <asp:ListItem>100</asp:ListItem>
                                                    <asp:ListItem>250</asp:ListItem>
                                                </asp:DropDownList>
                </div>
            </div>
            <asp:GridView ID="grdSummary" OnSorting="GridView1_Sorting" runat="server" DataSourceID="ods" AutoGenerateColumns="False" OnRowDataBound="grdSummary_RowDataBound" Font-Names="Verdana" OnRowCommand="grdSummary_RowCommand"
                AllowPaging="True" ShowHeaderWhenEmpty="true" OnPageIndexChanging="grd1_PageIndexChanging" Font-Size="X-Small" CssClass="mGrid" AllowSorting="true">
                <AlternatingRowStyle CssClass="alt" />
                <PagerStyle CssClass="pgr" />
                <Columns>
                    <asp:BoundField DataField="AlertID" Visible="true" SortExpression="AlertID" HeaderText="Alert ID">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="DateCreated" SortExpression="AlertID" HeaderText="Alert Date" DataFormatString="{0:MM/dd/yyy}">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="TransDate" HeaderText="Trans Date" DataFormatString="{0:MM/dd/yyy}">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="AlertReasonDescription" HeaderText="Description">
                        <ItemStyle HorizontalAlign="Left" Width="200" />
                    </asp:BoundField>
                    <asp:BoundField DataField="TransID" HeaderText="Trans ID">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="CardNumberMask" HeaderText="Card Number">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="TransAmt" DataFormatString="{0:C}" HeaderText="Amount">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Outcome">
                        <ItemTemplate>
                            <asp:Panel runat="server" ID="pnlActions" CssClass="lnbwidth">
                                <asp:LinkButton OnClientClick="return confirm('Are you sure you want to mark this record as NOT FOUND?')" runat="server" CommandArgument='<%# Bind("CaseID") %>' CausesValidation="false" ID="lbNotFound" CssClass="fakebutton boxenabled" OnClick="lbNotFound_Click">Not&nbsp;Found</asp:LinkButton>&nbsp;<asp:LinkButton runat="server" OnClientClick="return confirm('Are you sure you want to mark this record as REFUNDED?')" CommandArgument='<%# Bind("CaseID") %>' CausesValidation="false" ID="lbRefunded" CssClass="fakebutton boxenabled" OnClick="lbRefunded_Click">Refunded</asp:LinkButton>
                            </asp:Panel>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("Outcome") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="StatusDate" HeaderText="Status Date" DataFormatString="{0:MM/dd/yyy}">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                     <asp:BoundField DataField="MerchantID" HeaderText="ZID">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                     <asp:BoundField DataField="Descriptor" HeaderText="Descriptor">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                </Columns>
                <EmptyDataTemplate>
                    No Records Found

                </EmptyDataTemplate>
                <FooterStyle CssClass="footer" />
            </asp:GridView>
            <asp:ObjectDataSource ID="ods" runat="server" SelectMethod="GetAlertDetailsPaging"
                EnablePaging="True" MaximumRowsParameterName="PageSize" SelectCountMethod="GetAlertDetailsPagingCount"
                StartRowIndexParameterName="CurrentPage" OldValuesParameterFormatString="original_{0}"
                OnSelecting="ods_Selecting" TypeName="DataGridPaging">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                    <asp:Parameter Name="PageSize" Type="Int32" />
                    <asp:Parameter Name="CurrentPage" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <div style="text-align: right;">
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
                <asp:Button ID="btnExp" runat="server" CssClass="button" Text="Begin Export" OnClick="btnExp_Click" />
            </div>
        </asp:Panel>
    </div>
</asp:Content>
