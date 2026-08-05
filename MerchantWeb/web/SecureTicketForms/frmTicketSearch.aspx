<%@ Page Language="C#" MasterPageFile="~/MasterPageTicket.master" AutoEventWireup="true"
    Inherits="web_SecureTicketForms_frmTicketSearch" Title="Tickets" CodeBehind="frmTicketSearch.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageTicket.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        <asp:Literal runat="server" ID="litH1"></asp:Literal><br />
        <span style="font-size: 11px;">
            <asp:Literal runat="server" ID="Literal1"></asp:Literal></span>
    </div>
    <div style="padding: 0px 0px 20px 10px;">
        <asp:Panel runat="server" ID="pnlSearchBox">
            <%--<asp:HiddenField runat="server" ID="StatusID" />--%>
            <fieldset>
                <asp:Panel ID="pnlSearch" runat="server" CssClass="ticketsearch">
                    <asp:HiddenField runat="server" ID="IsFeedBackRequired" />
                    <asp:HiddenField runat="server" ID="StatusUIDList" />
                    <div class="block">
                        <div class="blockleft">
                            Ticket ID:</div>
                        <div class="blockright">
                            <asp:TextBox ID="TicketID" runat="server" Width="100px" EnableViewState="False" MaxLength="7"
                                TabIndex="2"></asp:TextBox></div>
                    </div>
                    <div class="block">
                        <div class="blockleft">
                            Priority:</div>
                        <div class="blockright">
                            <asp:DropDownList ID="Priority" runat="server" TabIndex="9">
                                <asp:ListItem Value="0">All</asp:ListItem>
                                <asp:ListItem Value="Low">Sev 3 - Low</asp:ListItem>
                                <asp:ListItem Value="Medium">Sev 2 - Medium</asp:ListItem>
                                <asp:ListItem Value="High">Sev 1 - High</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="block">
                        <div class="blockleft">
                            Status:</div>
                        <div class="blockright">
                            <asp:DropDownList ID="StatusID" runat="server" TabIndex="10">
                            </asp:DropDownList>
                        </div>
                    </div>
                </asp:Panel>
                <div style="clear: both;">
                    <!-- -->
                </div>
                <div style="text-align: center;">
                    <br />
                    <asp:Button runat="server" ID="btnSearch" Text="Search" AccessKey="h" TabIndex="9"
                        OnClick="btnSearch_Click" />
                    &nbsp; &nbsp;
                    <asp:Button runat="server" ID="btnClear" Text="Clear" AccessKey="l" TabIndex="10"
                        OnClick="btnClear_Click" />
                </div>
            </fieldset>
            <div style="height: 20px;">
                <!-- -->
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="">
            <table width="100%">
                <tr>
                    <td class="lblLeft">
                        Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                            <asp:ListItem Selected="True">10</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                            <asp:ListItem>20</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>50</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="lblRight">
                        Total Records Found:
                        <asp:Label ID="lblRecordCount" SkinID="RecordCount" runat="server" Text="Label"></asp:Label>
                    </td>
                </tr>
            </table>
                <asp:GridView ID="grd" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                    Font-Names="Verdana" Font-Size="X-Small" CssClass="mGrid" PagerStyle-CssClass="pgr"
                    AlternatingRowStyle-CssClass="alt" DataKeyNames="TicketUID" OnRowDataBound="grd_RowDataBound"
                    OnRowCommand="grd_RowCommand" OnPageIndexChanging="grd_PageIndexChanging" AllowSorting="True"
                    OnSorting="grd_Sorting" DataSourceID="odsTickets">
                    <PagerSettings Mode="NumericFirstLast" FirstPageText="&#171;" LastPageText="&#187;" />
                    <Columns>
                        <asp:TemplateField HeaderText="ID" SortExpression="TicketID">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnTicketID" runat="server" CommandName="ID"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle />
                        </asp:TemplateField>
                        <asp:BoundField DataField="DBAName" HeaderText="DBA Name" SortExpression="DBAName">
                            <ItemStyle />
                        </asp:BoundField>
                        <asp:BoundField DataField="Category" HeaderText="Category" SortExpression="Category">
                            <ItemStyle />
                        </asp:BoundField>
                        <asp:BoundField DataField="AgentFullName" HeaderText="Sales Partner" SortExpression="AgentFullName">
                            <ItemStyle />
                        </asp:BoundField>
                        <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status">
                            <ItemStyle />
                        </asp:BoundField>
                        <asp:BoundField DataField="TicketUID" HeaderText="Ticket UID" Visible="False" />
                        <asp:TemplateField HeaderText="Date Created" SortExpression="DateCreated">
                            <ItemTemplate>
                                <asp:Label ID="lblDateCreated" runat="server" Text='<%# Bind("DateCreated") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Date Modified" SortExpression="DateModified">
                            <ItemTemplate>
                                <asp:Label ID="lblDateModified" runat="server" Text='<%# Bind("DateModified") %>'>></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="75px" />
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="pgr" />
                    <AlternatingRowStyle CssClass="alt" />
                </asp:GridView>
                <asp:ObjectDataSource ID="odsTickets" runat="server" SelectMethod="GetTicketsPaging"
                    TypeName="DataGridPaging" EnablePaging="True" MaximumRowsParameterName="PageSize"
                    SelectCountMethod="GetTicketsPagingCount" StartRowIndexParameterName="CurrentPage"
                    OldValuesParameterFormatString="original_{0}" OnSelecting="odsTickets_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                        <asp:Parameter Name="ControlID" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="">
            No data...
        </asp:Panel>
    </div>
</asp:Content>
