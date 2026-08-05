<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBRulesetGridPricePoint" Codebehind="wucCBRulesetGridPricePoint.ascx.cs" %>
<%@ Register Src="wucCBEditPricePoint.ascx" TagName="wucCBEditPricePoint" TagPrefix="uc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<asp:HiddenField ID="HiddenField1" runat="server" />
<asp:HiddenField ID="hidMerchantID" runat="server" />
<asp:GridView ID="GridView1" CssClass="mGrid" OnRowDataBound="GridView1_RowDataBound"
    OnRowCommand="GridView1_RowCommand" runat="server" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="alt" />
    <Columns>
        <asp:TemplateField>
            <ItemTemplate>
                <asp:LinkButton ID="lnkView" runat="server" CommandArgument='<%# Bind("RecordUID") %>'
                    CommandName="View">View</asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:BoundField HeaderText="Price Point" DataField="PricePoint" />
        <asp:BoundField HeaderText="Price Operator" DataField="PriceOperator" />
        <asp:BoundField HeaderText="Response Text" DataField="PricePointMessage" />
        <asp:BoundField HeaderText="Sort Order" DataField="SortOrder" />
        <asp:TemplateField>
            <ItemTemplate>
                <asp:LinkButton ID="lblDelete" runat="server" OnClientClick="return confirm('Are you sure you want to delete this rule?')"
                    CommandArgument='<%# Bind("RecordID") %>' OnClick="lblDelete_Click">Delete</asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <EmptyDataTemplate>
        No Templates Defined.<%-- <asp:LinkButton runat="server" ID="lbImport" OnClick="lbImport_Click">Import standard rules template</asp:LinkButton>--%>
    </EmptyDataTemplate>
</asp:GridView>
