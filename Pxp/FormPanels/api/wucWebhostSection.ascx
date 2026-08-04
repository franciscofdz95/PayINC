<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucWebhostSection.ascx.cs" Inherits="pxp.FormPanels.api.wucWebhostSection" %>
<p>
    <b>Description:</b>
    <asp:Label runat="server" ID="lblDescription"></asp:Label>
</p>
<p>
    <b>Resource Url:</b>
    <asp:Label runat="server" ID="lblUrl"></asp:Label>
</p>
<%--<p>
    <b>Name:</b>
    <asp:Label runat="server" ID="lblName"></asp:Label>
</p>--%>

<p>
    <b>Method:</b>
    <asp:Label runat="server" ID="lblMethod"></asp:Label>
</p>


<strong style="font-size: 1.15em">Notes:</strong>

<ul>
    <li>Parameters in bold are required in the request for example, <strong>BillingNameFirst</strong></li>
</ul>

<%--PXP-12185 anuj kumar--%>
<asp:Label runat="server" ID="lblCofsupport"></asp:Label>
<h3>Request</h3>





<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <asp:GridView ID="gvRequest" AutoGenerateColumns="False" CssClass="mGrid" OnRowDataBound="gvRequest_RowDataBound" OnSorting="gvRequest_Sorting" AllowSorting="True" runat="server">
            <Columns>
                <asp:TemplateField HeaderText="Parameter" SortExpression="ExternalName">
                    <ItemTemplate>
                        <asp:Label ID="lblExternalName" runat="server" Text='<%# Bind("ExternalName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Is Required" SortExpression="IsRequired">
                    <ItemTemplate>
                        <asp:Label ID="lblIsRequired" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Data Type" SortExpression="DataTypeID">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblDataType"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Max Length">
                    <ItemTemplate>
                        <asp:Label ID="lblFieldSize" runat="server" Text='<%# Bind("FieldSize") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Description">

                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Description") %>'></asp:Label>

                        <asp:HyperLink ID="hypMore" runat="server" Visible="false">See Possible Values</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                No additional request parameters required.
            </EmptyDataTemplate>
            <AlternatingRowStyle CssClass="alt" />
        </asp:GridView>
    </ContentTemplate>
</asp:UpdatePanel>


<asp:Panel runat="server" ID="pnlResponse" Visible="false">
    <h3>Response</h3>
    <div>
        <asp:GridView ID="gvResponse" AutoGenerateColumns="False" CssClass="mGrid" runat="server">
            <Columns>
                <asp:BoundField DataField="ExternalName" HeaderText="Field Name" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <%--<asp:BoundField DataField="HasChildren" HeaderText="Is Nested" />--%>
            </Columns>
            <AlternatingRowStyle CssClass="alt" />
            <EmptyDataTemplate>
                No response fields.
            </EmptyDataTemplate>
        </asp:GridView>
        <asp:PlaceHolder ID="ph" runat="server"></asp:PlaceHolder>
        <br />

    </div>

</asp:Panel>
