<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="FormTickets_frmTicketSearch" CodeBehind="frmTicketSearch.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="padding: 0px 0px 20px 10px;">
        <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
            <asp:Literal runat="server" ID="litHelp"></asp:Literal>
        </asp:Panel>
        <asp:Panel runat="server" ID="pnlSearchBox">
            <%--<asp:HiddenField runat="server" ID="StatusID" />--%>
            <fieldset>
                <asp:Panel ID="pnlSearch" runat="server" CssClass="ticketsearch">
                    <asp:HiddenField runat="server" ID="IsFeedBackRequired" />
                    <asp:HiddenField runat="server" ID="StatusUIDList" />
                    <div class="block">
                        <div class="blockleft">
                            Ticket ID:
                        </div>
                        <div class="blockright">
                            <asp:TextBox ID="TicketID" runat="server" Width="100px" EnableViewState="False" MaxLength="7"
                                TabIndex="2"></asp:TextBox>
                        </div>
                    </div>
                    <div class="block">
                        <div class="blockleft">
                            Priority:
                        </div>
                        <div class="blockright">
                            <asp:DropDownList ID="Priority" runat="server" TabIndex="9">
                                <asp:ListItem Value="0">All</asp:ListItem>
                                <asp:ListItem Value="Low">Low</asp:ListItem>
                                <asp:ListItem Value="Medium">Medium</asp:ListItem>
                                <asp:ListItem Value="High">High</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="block">
                        <div class="blockleft">
                            Status:
                        </div>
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
                    <asp:Button ID="btnSearch" CssClass="button" runat="server" Text="Search" AccessKey="h" TabIndex="9"
                        OnClick="btnSearch_Click1" />
                    &nbsp;
                    <asp:Button ID="btnClear" CssClass="button" runat="server" Text="Clear" AccessKey="h" TabIndex="9"
                        OnClick="btnClear_Click1" />
                    &nbsp;
                </div>
            </fieldset>
            <div style="height: 20px;">
                <!-- -->
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlRecords" runat="server" Height="" Width="" Visible="false">
            <table width="100%">
                <tr>
                    <td class="lblLeft">Page Size:
                        <asp:DropDownList ID="cboPageSize" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboPageSize_SelectedIndexChanged">
                            <asp:ListItem Selected="True">10</asp:ListItem>
                            <asp:ListItem>15</asp:ListItem>
                            <asp:ListItem>20</asp:ListItem>
                            <asp:ListItem>25</asp:ListItem>
                            <asp:ListItem>50</asp:ListItem>
                            <asp:ListItem>100</asp:ListItem>
                            <asp:ListItem>250</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="lblRight">Total Records Found:
                        <asp:Label ID="lblRecordCount" SkinID="RecordCount" runat="server" Text="Label"></asp:Label></td>
                </tr>
            </table>
            <div class="generalpadding">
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
                        <asp:TemplateField HeaderText="Problem" SortExpression="Problem">
                            <ItemTemplate>
                                <div style="width: 300px; height: 23px; overflow: auto;">
                                    <asp:Label runat="server" ID="lblProblem" ToolTip='<%# Bind("Problem") %>' Text='<%# Bind("Problem") %>'></asp:Label>
                                </div>
                            </ItemTemplate>
                            <ItemStyle />
                        </asp:TemplateField>
                        <asp:BoundField DataField="UserCreated" HeaderText="User Created" SortExpression="UserCreated">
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
                    TypeName="PaymentXP.DataObjects.DataTicket" EnablePaging="True" MaximumRowsParameterName="PageSize"
                    SelectCountMethod="GetTicketsPagingCount" StartRowIndexParameterName="CurrentPage"
                    OldValuesParameterFormatString="original_{0}" OnSelecting="odsTickets_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="prms" Type="Object" />
                        <asp:Parameter Name="PageSize" Type="Int32" />
                        <asp:Parameter Name="CurrentPage" Type="Int32" />
                        <%--Parameter added for PXP-PXP-3651 [PXP Links Issue] fixed by koshlendra on 12/14/2017 start--%>
                        <asp:Parameter Name="IsGMAAgent" Type="Boolean" />
                     <%--Parameter added for PXP-PXP-3651 [PXP Links Issue] fixed by koshlendra on 12/14/2017 end--%>
                    </SelectParameters>
                </asp:ObjectDataSource>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlNoRecords" runat="server" Height="" Width="" Visible="true">
            No Tickets Found...
        </asp:Panel>
    </div>
</asp:Content>
