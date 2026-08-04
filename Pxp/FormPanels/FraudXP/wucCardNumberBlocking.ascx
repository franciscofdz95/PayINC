<%@ Control Language="C#" AutoEventWireup="true" Inherits="pxp.FormPanels.FraudXP.wucCardNumberBlocking"
    CodeBehind="wucCardNumberBlocking.ascx.cs" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Src="wucCardNumberBlockingAdd.ascx" TagName="wucCardNumberBlockingAdd"
    TagPrefix="uc2" %>

<uc1:wucMessage ID="wucMessage1" DisplayMessages="false" runat="server" />
<div class="fxppageheader">
    <asp:Label ID="lblTitle" runat="server" Text="Credit Card Number BlackList"></asp:Label>
</div>
<span class="fxpdescription">
    <asp:Label ID="lblFXPDesc" runat="server" Text="Credit Card Number Blocking allows you to block specific
    credit card numbers."></asp:Label></span>
<asp:Panel runat="server" CssClass="fxpcontrolmain" ID="pnlMain">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Panel runat="server" CssClass="fxpfinal" Visible="false" ID="pnlIsCardNumberBlocked">
                <asp:LinkButton runat="server" ID="lbIsCardNumberBlocked" CssClass="fxpslideron"
                    Enabled="false" OnClick="lbIsCardNumberBlocked_Click">Enable</asp:LinkButton>
                <span ID="pnlRuleOption" runat="server" >
                When a transaction matches a card on the list,
                <asp:DropDownList runat="server" ID="ddlIsCardNumberBlocked">
                    <asp:ListItem Value="19">Decline</asp:ListItem>
                    <asp:ListItem Value="33">Review</asp:ListItem>
                </asp:DropDownList>
                the transaction.
                </span> 
            </asp:Panel>
            <asp:Label runat="server" ID="lblError" Visible="false" SkinID="errorLabel"></asp:Label>
            <asp:Label runat="server" ID="lblMyMess" Text="Credit Cards that are currently being blocked:"></asp:Label>
            <span style="float:right">Page Size:<asp:DropDownList runat="server" ID="ddlPageSize" OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged" AutoPostBack="True">
                <asp:ListItem Selected="True" Value="10" Text="10"></asp:ListItem>
                <asp:ListItem Value="25" Text="25"></asp:ListItem>
                <asp:ListItem Value="50" Text="50"></asp:ListItem>
            </asp:DropDownList>
            
            </span>
            <asp:GridView ID="grd" runat="server" AutoGenerateColumns="False" Font-Names="Verdana" AllowPaging="True" 
                CssClass="mGrid" Width="100%" DataKeyNames="CardNumberBlockID" DataSourceID="odsCardNumberBlocking"
                OnPageIndexChanging="grd_PageIndexChanging" OnRowDataBound="grd_RowDataBound" >
                <Columns>
                    <asp:BoundField DataField="CardNumberMask" HeaderText="Card Number" ItemStyle-Width="50px" />
                    <asp:BoundField DataField="UserUpdated" HeaderText="Added By" ItemStyle-Width="75px" />
                    <asp:BoundField DataField="DateUpdated" HeaderText="Date Added" ItemStyle-Width="100px" />
                    <asp:BoundField DataField="Reason" HeaderText="Reason" ItemStyle-Width="150px" />
                    <asp:BoundField DataField="ReasonDesc" HeaderText="Comments" ItemStyle-Width="200px" />
                    <asp:BoundField DataField="CardNumberBlockID" Visible="False" />
                    <asp:TemplateField ItemStyle-Width="30px">
                        <ItemTemplate>
                            <asp:Button ID="btnDelete" CssClass="button" runat="server" Text="Delete Card" CommandName="delete_card"
                                CommandArgument='<%# Bind("CardNumberBlockID") %>' OnClick="btnDelete_Click" 
                                CausesValidation="false" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <FooterStyle CssClass="footer" />
                <PagerSettings Mode="NumericFirstLast" />
            </asp:GridView>
            
            <asp:ObjectDataSource ID="odsCardNumberBlocking" runat="server" TypeName="DataGridPaging" SelectCountMethod="GetMerchantCardNumberBlocksCount"
                MaximumRowsParameterName="PageSize" OnSelecting="odsCardBlocking_Selecting" SelectMethod="GetMerchantCardNumberBlocksPaging"
                StartRowIndexParameterName="CurrentPage" EnablePaging="true">
                <SelectParameters>
                    <asp:Parameter Name="prms" Type="Object" />
                    <asp:Parameter Name="PageSize" Type="Int32" />
                    <asp:Parameter Name="CurrentPage" Type="Int32" />
                    <asp:Parameter Name="ControlID" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <div style="padding: 0px 0px;">
                <asp:Button runat="server" ID="btnAddCard" Text="Add New Credit Card" Enabled="false" CssClass="button" OnClick="btnAddCard_Click" />
            </div>
            <ig:WebDialogWindow ID="dlgTransaction" runat="server" Font-Size="12px" Height="225px"
                InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
                <ContentPane ScrollBars="Hidden">
                    <Template>
                    <uc2:wucCardNumberBlockingAdd ID="wucCardNumberBlockingAdd1" runat="server" />
                    </Template>
                </ContentPane>
                <Header CaptionText="Add New Credit Card to Block List">
                </Header>
            </ig:WebDialogWindow>
            
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Panel>
