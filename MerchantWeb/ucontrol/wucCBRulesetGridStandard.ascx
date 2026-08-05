<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBRulesetGridStandard" Codebehind="wucCBRulesetGridStandard.ascx.cs" %>
<%--<%@ Register Src="wucCBEditStandard.ascx" TagName="wucCBEditStandard" TagPrefix="uc1" %>--%>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Reference Control="~/ucontrol/wucCBEditStandard.ascx" %>


        <asp:HiddenField ID="hidMerchantID" runat="server" />
        <asp:GridView ID="GridView1" CssClass="mGrid" OnRowDataBound="GridView1_RowDataBound" OnRowCommand="GridView1_RowCommand"
            runat="server" AutoGenerateColumns="False">
            <AlternatingRowStyle CssClass="alt" />
            <Columns>
                <asp:TemplateField >
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkView" runat="server" CommandName="TransID" width="40px">View</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Card Type">
                    <ItemTemplate>
                        <asp:Label ID="lblCardType" runat="server"  Text='<%# Bind("CardTypeID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Reason Code">
                    <ItemTemplate>
                        <asp:Label ID="lblReasonCode" runat="server"  Text='<%# Bind("CBReasonCodeID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Response Text" DataField="StandardMessage" />
                <asp:TemplateField Visible="false">
                    <ItemTemplate>
                        <asp:LinkButton ID="lblDelete" Visible="false" runat="server" OnClientClick="return confirm('Are you sure you want to delete this rule?')"
                            CommandArgument='<%# Bind("RecordID") %>' OnClick="lblDelete_Click">Delete</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                No Templates Defined.
                <%--<asp:LinkButton runat="server" ID="lbImport" OnClick="lbImport_Click">Import standard rules template</asp:LinkButton>--%>
            </EmptyDataTemplate>
        </asp:GridView>
     
