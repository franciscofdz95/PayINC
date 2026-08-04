<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucIPNegativeList.ascx.cs"
    Inherits="pxp.FormPanels.FraudXP.wucIPNegativeList" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<div class="fxppageheader">
    IP Blacklist
</div>
<span class="fxpdescription">IP Address Negative blocking allows you to block transactions
    originating from specific IP Addresses</span>
<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlIsIPBlocked">
                <asp:LinkButton runat="server" ID="lbIsIPBlocked" CssClass="fxpslideron" Enabled="false"
                    OnClick="lbIsIPBlocked_Click">Enable</asp:LinkButton>
                When a transaction arrives from a blocked ip,
                <asp:DropDownList runat="server" ID="ddlIsIPBlocked">
                    <asp:ListItem Value="19">Decline</asp:ListItem>
                    <asp:ListItem Value="33">Review</asp:ListItem>
                </asp:DropDownList>
                the transaction.
            </asp:Panel>
            <asp:Label runat="server" ID="lblMyMess">IP Addresses that are currently being blocked:</asp:Label>
            <span style="float:right">Page Size:<asp:DropDownList runat="server" ID="ddlPageSize" OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged" AutoPostBack="True">
                <asp:ListItem Selected="True" Value="10" Text="10"></asp:ListItem>
                <asp:ListItem Value="25" Text="25"></asp:ListItem>
                <asp:ListItem Value="50" Text="50"></asp:ListItem>
            </asp:DropDownList>
            </span>
            <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" Font-Names="Verdana" AllowPaging="True" 
                CssClass="mGrid" DataSourceID="odsIPBlocking" Width="100%" DataKeyNames="IPBlockID"
                OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound" >
                <Columns>
                    <asp:BoundField DataField="IPAddress" HeaderText="IP Address" ItemStyle-Width="50px" />
                    <asp:BoundField DataField="UserUpdated" HeaderText="Added By" ItemStyle-Width="75px" />
                    <asp:BoundField DataField="DateUpdated" HeaderText="Date Added" ItemStyle-Width="100px" />
                    <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="150px" />
                    <asp:BoundField DataField="ReasonDesc" HeaderText="Comments" ItemStyle-Width="200px" />
                    <asp:BoundField DataField="IPBlockID" Visible="False" />
                    <asp:TemplateField ItemStyle-Width="30px">
                        <ItemTemplate>
                            <asp:Button ID="btnDelete" CssClass="button" runat="server" Text="Delete" CommandName="delete_ipaddress"
                                OnClientClick="return confirm('Are you sure you want to delete this IP Address from the blocked list?')"
                                CommandArgument='<%# Bind("IPBlockID") %>' OnClick="btnDelete_Click" CausesValidation="false" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <FooterStyle CssClass="footer" />
                <PagerSettings Mode="NumericFirstLast" />
            </asp:GridView>
            <asp:ObjectDataSource ID="odsIPBlocking" runat="server" SelectMethod="GetMerchantIPBlockPaging" TypeName="DataGridPaging" 
                OldValuesParameterFormatString="original_{0}" SelectCountMethod="GetMerchantIPBlockCount"
                MaximumRowsParameterName="PageSize" StartRowIndexParameterName="CurrentPage" EnablePaging="true"
                OnSelecting="odsIPBlocking_Selecting">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                    <asp:Parameter Name="PageSize" Type="Int32" />
                    <asp:Parameter Name="CurrentPage" Type="Int32" />
                    <asp:Parameter Name="ControlID" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <asp:Button runat="server" ID="btnIPAddress" Text="Add IP Address" Enabled="false"
                CssClass="button" OnClick="btnAddIPAddress_Click" />
            <ig:WebDialogWindow ID="dlgTransaction" runat="server" Font-Size="12px" Height="225px"
                InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
                <ContentPane ScrollBars="Hidden">
                    <Template>
                        <asp:ValidationSummary runat="server" ShowMessageBox="true" ShowSummary="false" ID="validSumamry"
                            ValidationGroup="uc3" />
                        <div class="dialog">
                            <table>
                                <tr>
                                    <td class="lblEditInd2">
                                        Trans ID:
                                    </td>
                                    <td colspan="5">
                                        <asp:TextBox ID="TransID" runat="server" MaxLength="19" AutoPostBack="true" Width="200px" OnTextChanged="TransID_TextChanged"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEditInd2">
                                        IP Address:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="A1" runat="server" Width="35px" MaxLength="3" ValidationGroup="uc3"></asp:TextBox>.
                                    </td>
                                    <td>
                                        <asp:TextBox ID="A2" runat="server" Width="35px" MaxLength="3" ValidationGroup="uc3"></asp:TextBox>.
                                    </td>
                                    <td>
                                        <asp:TextBox ID="A3" runat="server" Width="35px" MaxLength="3" ValidationGroup="uc3"></asp:TextBox>.
                                    </td>
                                    <td>
                                        <asp:TextBox ID="A4" runat="server" Width="35px" MaxLength="3" ValidationGroup="uc3"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="A1"
                                            ErrorMessage="Octet1 is required" Display="None" ValidationGroup="uc3"></asp:RequiredFieldValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="A2"
                                            ErrorMessage="Octet2 is required" Display="None" ValidationGroup="uc3"></asp:RequiredFieldValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="A3"
                                            ErrorMessage="Octet3 is required" Display="None" ValidationGroup="uc3"></asp:RequiredFieldValidator>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="A4"
                                            ErrorMessage="Octet4 is required" Display="None" ValidationGroup="uc3"></asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="A1" ErrorMessage="Octet1 must be between 0 to 255"
                                            MaximumValue="255" MinimumValue="0" Type="Integer" Display="None" ValidationGroup="uc3">                           
                                        </asp:RangeValidator>
                                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="A2" ErrorMessage="Octet2 must be between 0 to 255"
                                            MaximumValue="255" MinimumValue="0" Type="Integer" Display="None" ValidationGroup="uc3"></asp:RangeValidator>
                                        <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="A3" ErrorMessage="Octet3 must be between 0 to 255"
                                            MaximumValue="255" MinimumValue="0" Type="Integer" Display="None" ValidationGroup="uc3"></asp:RangeValidator>
                                        <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="A4" ErrorMessage="Octet4 must be between 0 to 255"
                                            MaximumValue="255" MinimumValue="0" Type="Integer" Display="None" ValidationGroup="uc3"></asp:RangeValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEditInd2">
                                        Reason:
                                    </td>
                                    <td colspan="5">
                                        <asp:DropDownList runat="Server" ID="ReasonID" Width="205px">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="lblEditInd2">
                                        Comments:
                                    </td>
                                    <td colspan="4">
                                        <asp:TextBox ID="ReasonDesc" runat="server" Width="200px" TextMode="MultiLine" MaxLength="255"></asp:TextBox>
                                    </td>
                                    <td align="left" valign="bottom">
                                        <asp:Button ID="btnAddIP" CssClass="button" runat="server" Text="Add IP" OnClick="btnAddIP_Click"
                                            ValidationGroup="uc3" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                    <td colspan="5">
                                        <asp:Label runat="server" ID="lblError" EnableViewState="false" Font-Bold="true" ForeColor="Red"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="Add New IP Address">
                </Header>
            </ig:WebDialogWindow>
             
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
