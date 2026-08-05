<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmBreakdownSummary" Title="Daily Breakdown Summary Report" Codebehind="frmBreakdownSummary.aspx.cs" %>

<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Data" tagprefix="igchartdata" %>
<%@ Register assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.UltraChart.Resources.Appearance" tagprefix="igchartprop" %>

<%@ Register TagPrefix="uc1" TagName="BreadCrumb" Src="~/ucontrol/BreadCrumb.ascx" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page">
        <uc1:BreadCrumb ID="bcBreadCrumbs" runat="server" />
    </div>
    <div class="pageheader">
        Daily Breakdown Summary Report
    </div>
    <div style="padding-left: 10px;">
        <asp:Panel ID="pnlDetail" runat="server" Width="100%">
            <table cellpadding="2" cellspacing="2" border="0" style="text-align: left;">
                <tr>
                    <th class="lblEdit">
                        Trans Date:</th>
                    <td>
                        <asp:DropDownList ID="ddpRun" runat="server" OnSelectedIndexChanged="ddpRun_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                </tr>
                <%-- <tr>
                    <th class="lblEdit">
                        Report Date To:</th>
                    <td>
                        <igsch:WebDateChooser ID="wdcToDate" runat="server"  ToolTip="To Date"
                            Width="130px">
                        </igsch:WebDateChooser>
                    </td>
                </tr>--%>
                <tr>
                    <th class="lblEdit">
                    </th>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />&nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Clear" CausesValidation="False" OnClick="btnReset_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlBatchSummary" runat="server" Visible="False">
            <table cellpadding="2" cellspacing="1" width="80%">
                <tr>
                    <td colspan="2">
                            <asp:GridView ID="grdBreakdownSummary" runat="server" AutoGenerateColumns="False"
                            Font-Names="Verdana" Font-Size="X-Small" DataKeyNames="Date" OnRowDataBound="grdBreakdownSummary_RowDataBound"
                            GridLines="Vertical" ShowFooter="True" OnRowCreated="grd_RowCreated" CssClass="mGrid">
                            <AlternatingRowStyle CssClass="alt" />
                            <PagerStyle CssClass="pgr" />
                            <Columns>
                                <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy mm:ss tt}" />
                                <asp:HyperLinkField DataTextField="VisaCount" HeaderText="Cnt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="VisaAmount" DataTextFormatString="{0:C}" HeaderText="Amt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="MCCount" HeaderText="Cnt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="MCAmount" DataTextFormatString="{0:C}" HeaderText="Amt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="AmexCount" HeaderText="Cnt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="AmexAmount" DataTextFormatString="{0:C}" HeaderText="Amt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="DiscoverCount" HeaderText="Cnt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="DiscoverAmount" DataTextFormatString="{0:C}" HeaderText="Amt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="DebitCount" HeaderText="Cnt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="DebitAmount" DataTextFormatString="{0:C}" HeaderText="Amt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="AdjustmentsCount" HeaderText="Cnt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="AdjustmentsAmount" DataTextFormatString="{0:C}"
                                    HeaderText="Amt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="ACHCount" HeaderText="Cnt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="ACHAmount" DataTextFormatString="{0:C}" HeaderText="Amt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="TotalCnt" HeaderText="Cnt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                                <asp:HyperLinkField DataTextField="TotalVol" DataTextFormatString="{0:C}" HeaderText="Amt">
                                    <ItemStyle HorizontalAlign="Right" />
                                </asp:HyperLinkField>
                            </Columns>
                            <FooterStyle CssClass="footer" />
                        </asp:GridView>
                        <div class="bucketfooter">
                            <div class="bucketfooterleft">
                                <asp:LinkButton ID="btnExcel" runat="server" OnClick="btnExportBatchDeposit_Click">
                                    <span style="height: 25px; vertical-align: middle;">
                                        <asp:Image ID="Image1" runat="server" SkinID="SaveExcel" /></span><span style="margin-left: 5px;">Save
                                            Excel</span></asp:LinkButton>&nbsp;&nbsp;
                                 <asp:LinkButton ID="btnPrint" runat="server" OnClick="btnPrint_Click">
                                    <span style="height: 25px; vertical-align: middle;">
                                        <asp:Image ID="Image2" runat="server" SkinID="SavePDF" /></span><span style="margin-left: 5px;">Print PDF</span></asp:LinkButton>&nbsp;&nbsp;
                            </div>
                        </div>
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="">
            No Records Found...
        </asp:Panel>
    </div>
</asp:Content>
