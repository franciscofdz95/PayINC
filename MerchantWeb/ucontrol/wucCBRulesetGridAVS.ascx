<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBRulesetGridAVS" Codebehind="wucCBRulesetGridAVS.ascx.cs" %>
<%@ Register Src="wucCBEditAVS.ascx" TagName="wucCBEditAVS" TagPrefix="uc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<asp:HiddenField ID="hidMerchantID" runat="server" />
<asp:GridView ID="GridView1" CssClass="mGrid" OnRowDataBound="GridView1_RowDataBound"
    OnRowCommand="GridView1_RowCommand" runat="server" AutoGenerateColumns="False">
    <AlternatingRowStyle CssClass="alt" />
    <Columns>
        <asp:TemplateField ControlStyle-CssClass="lnbwidth">
            <ItemTemplate >
                <asp:LinkButton ID="lnkView" runat="server" CommandArgument='<%# Bind("RecordUID") %>'
                    CommandName="View" width="40px">View</asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="AVS Code">
            <ItemTemplate>
                <asp:Label ID="lblAVSCode" runat="server" Text='<%# Bind("AVSResponseCode") %>'></asp:Label>
            </ItemTemplate>
            <ItemStyle VerticalAlign="top" />
        </asp:TemplateField>
        <asp:BoundField HeaderText="Response Text" DataField="AVSMessage" />
        <asp:TemplateField Visible="false">
            <ItemTemplate>
                <asp:LinkButton Visible="false" ID="lblDelete" runat="server" OnClientClick="return confirm('Are you sure you want to delete this rule?')"
                    CommandArgument='<%# Bind("RecordID") %>' OnClick="lblDelete_Click">Delete</asp:LinkButton>
            </ItemTemplate>
            <ItemStyle VerticalAlign="top" />
        </asp:TemplateField>
    </Columns>
    <EmptyDataTemplate>
        No Templates Defined.
        <%--<asp:LinkButton runat="server" ID="lbImport" OnClick="lbImport_Click">Import standard rules template</asp:LinkButton>--%>
    </EmptyDataTemplate>
</asp:GridView>
