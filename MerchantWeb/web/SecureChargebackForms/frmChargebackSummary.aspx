<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmChargebackSummary"
    Title="Untitled Page" Codebehind="frmChargebackSummary.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ MasterType VirtualPath="~/MasterPage.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Chargeback Summary
    </div>
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel ID="pnlDetail" runat="server" Width="100%">
        <table cellpadding="2" cellspacing="2" border="0" style="text-align: left">
            <tr>
                <td class="lblEdit">
                    Report Date From:
                </td>
                <td>
                    <ig:WebDatePicker ID="wdcFromDate" runat="server" ToolTip="From Date" Width="130px"
                        Nullable="False">
                    </ig:WebDatePicker>
                </td>
            </tr>
            <tr>
                <td class="lblEdit">
                    Report Date To:
                </td>
                <td>
                    <ig:WebDatePicker ID="wdcToDate" runat="server" ToolTip="To Date" Width="130px" Nullable="False">
                    </ig:WebDatePicker>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td style="text-align: left;">
                    <asp:Button ID="Button1" runat="server" Text="Search" OnClick="Button1_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:GridView ID="GridView1" runat="server" Width="100%" CssClass="mGrid" AutoGenerateColumns="true">
    </asp:GridView>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="SearchCBSummary"
        TypeName="PaymentXP.DataObjects.DataCBCase">
        <SelectParameters>
            <asp:Parameter Name="MerchantID" Type="String" />
            <asp:Parameter Name="StartDate" Type="String" />
            <asp:Parameter Name="EndDate" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
