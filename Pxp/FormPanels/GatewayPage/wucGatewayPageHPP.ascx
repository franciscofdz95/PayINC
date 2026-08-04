<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucGatewayPageHPP.ascx.cs" Inherits="pxp.FormPanels.GatewayPage.wucGatewayPageHPP" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<asp:Panel runat="server" ID="pnlSettings">
    <asp:UpdatePanel ID="pnlCustomerInfo" runat="server">
        <ContentTemplate>



            <br />
            <div class="pageheaderalt">
                <a class="tooltipclean" href="#">ORDER INFORMATION:<span>Order Information</span></a>
                <hr class="line" />
            </div>

            <br />

            <asp:GridView ID="gvOrder" CellPadding="5" OnRowDataBound="gvCommon_RowDataBound"
                CellSpacing="2" runat="server" AutoGenerateColumns="False" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="FieldName" HeaderStyle-Width="160" />

                    <asp:TemplateField HeaderText="Required">
                        <ItemTemplate>
                            <asp:CheckBox ID="IsRequire" runat="server" AutoPostBack="true" Checked='<%# Bind("IsRequire") %>'
                                OnCheckedChanged="IsRequire_CheckedChanged" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Display">
                        <ItemTemplate>
                            <asp:CheckBox ID="IsVisible" runat="server" AutoPostBack="true" Checked='<%# Bind("IsVisible") %>'
                                OnCheckedChanged="IsVisible_CheckedChanged" />

                            <asp:HiddenField runat="server" ID="hidGatewayPageFieldMappingID" Value='<%# Bind("GatewayPageFieldMappingID") %>' />


                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>


            <br />
            <div class="pageheaderalt">
                <a class="tooltipclean" href="#">BILLING INFORMATION:<span>Billing Information</span></a>
                <hr class="line" />
            </div>

            <asp:GridView ID="gvBilling" CellPadding="5" OnRowDataBound="gvCommon_RowDataBound"
                CellSpacing="2" runat="server" AutoGenerateColumns="False" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="FieldName" HeaderStyle-Width="160" />

                    <asp:TemplateField HeaderText="Required">
                        <ItemTemplate>
                            <asp:CheckBox ID="IsRequire" runat="server" AutoPostBack="true" Checked='<%# Bind("IsRequire") %>'
                                OnCheckedChanged="IsRequire_CheckedChanged" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Display">
                        <ItemTemplate>
                            <asp:CheckBox ID="IsVisible" runat="server" AutoPostBack="true" Checked='<%# Bind("IsVisible") %>'
                                OnCheckedChanged="IsVisible_CheckedChanged" />

                            <asp:HiddenField runat="server" ID="hidGatewayPageFieldMappingID" Value='<%# Bind("GatewayPageFieldMappingID") %>' />


                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>


            
            <br />
            <div class="pageheaderalt">
                <a class="tooltipclean" href="#">SHIPPING INFORMATION:<span>Shipping Information</span></a>
                <hr class="line" />
            </div>

            <asp:GridView ID="gvShipping" CellPadding="5" OnRowDataBound="gvCommon_RowDataBound"
                CellSpacing="2" runat="server" AutoGenerateColumns="False" GridLines="None">
                <Columns>
                    <asp:BoundField DataField="FieldName" HeaderStyle-Width="160" />

                    <asp:TemplateField HeaderText="Required">
                        <ItemTemplate>
                            <asp:CheckBox ID="IsRequire" runat="server" AutoPostBack="true" Checked='<%# Bind("IsRequire") %>'
                                OnCheckedChanged="IsRequire_CheckedChanged" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Display">
                        <ItemTemplate>
                            <asp:CheckBox ID="IsVisible" runat="server" AutoPostBack="true" Checked='<%# Bind("IsVisible") %>'
                                OnCheckedChanged="IsVisible_CheckedChanged" />

                            <asp:HiddenField runat="server" ID="hidGatewayPageFieldMappingID" Value='<%# Bind("GatewayPageFieldMappingID") %>' />


                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>


        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
<asp:Panel ID="Panel1" runat="server" Height="" Width="" Style="padding: 30px;">
    <center>
    
        <asp:Button ID="btnEdit2" CssClass="button" runat="server" Text="Edit" CausesValidation="False" OnClick="btnEdit_Click" />&nbsp;
                <asp:Button ID="btnSave2" CssClass="buttondisabled" runat="server" Text="Save" Enabled="False" OnClick="btnSave_Click" />&nbsp;
                <asp:Button ID="btnCancel2" CssClass="buttondisabled" runat="server" Text="Cancel" CausesValidation="False" Enabled="False" OnClick="btnCancel_Click" />&nbsp;
                <asp:Button ID="btnReset2" CssClass="buttondisabled" runat="server" Text="Reset" CausesValidation="False" OnClick="btnReset_Click" Enabled="False" />
    
        </center>

</asp:Panel>
