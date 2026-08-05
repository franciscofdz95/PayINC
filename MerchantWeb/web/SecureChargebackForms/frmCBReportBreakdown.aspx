<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmCBReportBreakdown"
    Title="Chargeback Breakdown Report" Codebehind="frmCBReportBreakdown.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucCBBreakdown.ascx" TagName="wucCBBreakdown" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="commonpadding">
        <div class="pageheader">
            Chargeback Breakdown Report
        </div>
        
            <asp:Panel ID="pnlFilter" Visible="true" runat="server">
                <table border="0">
                
                    <tr>
                        <td>Date Range:</td>
                        <td><asp:DropDownList runat="server" AutoPostBack="true" ID="ddlDateRange"  OnSelectedIndexChanged="ddlTimeFrame_SelectedIndexChanged" Width="130px">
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
                        <td>Begin Date:</td>
                        <td> <ig:WebDatePicker ID="SearchBeginDate" runat="server" ToolTip="From Date" Width="130px"
                                Nullable="False">
                            </ig:WebDatePicker></td>
                    </tr>
                    <tr>
                        <td>End Date:</td>
                        <td><ig:WebDatePicker ID="SearchEndDate" runat="server" ToolTip="To Date" Width="130px"
                                Nullable="False">
                            </ig:WebDatePicker></td>
                    </tr>
                    <tr>
                        <td>&nbsp;</td>
                        <td><asp:Button runat="server" ID="btnFilter" Text="Search" OnClick="btnFilter_Click" /></td>
                    </tr>
                   
                </table>
            </asp:Panel>
        
        <br />
        <fieldset>
            <legend>VISA</legend>
            <uc1:wucCBBreakdown ID="WucCBBreakdownVisa" runat="server" />
        </fieldset>
        <br />
        <fieldset>
            <legend>MasterCard</legend>
            <uc1:wucCBBreakdown ID="WucCBBreakdownMaster" runat="server" />
        </fieldset>
        <br />
        <fieldset>
            <legend>Discover</legend>
            <uc1:wucCBBreakdown ID="WucCBBreakdownDiscover" runat="server" />
        </fieldset>
    </div>
</asp:Content>
