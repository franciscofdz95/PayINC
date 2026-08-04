<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmDesktop" Title="Desktop" Codebehind="frmDesktop.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="../FormPanels/wucOpenACHBatch.ascx" TagName="wucOpenACHBatch" TagPrefix="uc4" %>

<%@ Register Src="../FormPanels/wucOpenCCBatch.ascx" TagName="wucOpenCCBatch" TagPrefix="uc3" %>

<%@ Register Src="../FormPanels/wucMeritusNews.ascx" TagName="wucMeritusNews" TagPrefix="uc2" %>
<%@ Register Src="../FormPanels/wucMeritusAlerts.ascx" TagName="wucMeritusAlerts"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
   <div class="title13">
            <%--<asp:DynamicHyperLink runat="server" ID="hyBanner" NavigateUrl="https://www.vmc.mcaginc.com/?code=PSAFEN" target="_blank" >
                                <img id="Img1" src="~/Images/Visa-Mastercard-ClaimBanner.png" runat="server" alt="" />
            </asp:DynamicHyperLink>--%>
       <img src="~/Images/blank_banner.png" runat="server" alt="" /> 
        </div>
<%--     <div class="intro">
        This is your desktop. Here, you will get a quick snapshot of your transactions,
        batches and ACH activity. If you need help with an issue related to your account,
        please refer to the
        <asp:HyperLink runat="server" NavigateUrl="~/NotLoggedIn/frmSupport.aspx" ID="hypSupport">Support</asp:HyperLink>
        page.
    </div>--%>
    <div style="text-align: left;">
        
        <asp:Panel ID="pnlCreditCard" runat="server" Height="" Width="" Visible="false">
            <div class="pageheader">
                &nbsp;Credit Card Activities
            </div>
            <asp:GridView ID="grdCC" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                OnRowDataBound="grd_RowDataBound" OnRowCreated="grdCC_RowCreated">
                <Columns>
                    <asp:BoundField DataField="Description" HeaderText="Type" ItemStyle-Width="55px" HeaderStyle-Width="55px" />
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkTodayCount" runat="server" Visible="false"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="TodayAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkYesterdayCount" runat="server" Visible="false"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="YesterdayAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkMTDCount" runat="server" Visible="false"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="MTDAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkYTDCount" runat="server" Visible="false"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="YTDAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                </Columns>
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <PagerSettings Position="TopAndBottom" />
                <HeaderStyle BorderColor="#525252" BorderStyle="Solid" BorderWidth="1px" />
            </asp:GridView>
            <br />
            <uc3:wucOpenCCBatch ID="WucOpenCCBatch1" runat="server" />
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlACH" runat="server" Height="" Width="" Visible="false">
            <div class="pageheader">
                &nbsp;ACH Activities
            </div>
            <asp:GridView ID="grdACH" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                OnRowCreated="grdACH_RowCreated" OnRowDataBound="grdACH_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="Description" HeaderText="Type" />
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkTodayCount" runat="server" Visible="false"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="TodayAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkYesterdayCount" runat="server" Visible="false"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="YesterdayAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkMTDCount" runat="server" Visible="false"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="MTDAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkYTDCount" runat="server" Visible="false"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="YTDAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                </Columns>
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <PagerSettings Position="TopAndBottom" />
                <HeaderStyle BorderColor="#525252" BorderStyle="Solid" BorderWidth="1px" />
            </asp:GridView>
            <br />
           <uc4:wucOpenACHBatch ID="WucOpenACHBatch1" runat="server" />
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlPayPal" runat="server" Visible="false">
        <div class="pageheader">
                &nbsp;PayPal Activities
            </div>
             <asp:GridView ID="grdPayPal" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                OnRowDataBound="grd_RowDataBound" OnRowCreated="grdCC_RowCreated">
                <Columns>
                    <asp:BoundField DataField="Description" HeaderText="Type" />
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkTodayCount" runat="server"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="TodayAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkYesterdayCount" runat="server"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="YesterdayAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkMTDCount" runat="server"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="MTDAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Count">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkYTDCount" runat="server"></asp:HyperLink>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="65px" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="YTDAmount" HeaderText="Amount" DataFormatString="{0:N}">
                        <ItemStyle HorizontalAlign="Right" Width="90px" />
                    </asp:BoundField>
                </Columns>
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <PagerSettings Position="TopAndBottom" />
                <HeaderStyle BorderColor="#525252" BorderStyle="Solid" BorderWidth="1px" />
            </asp:GridView>
            
        </asp:Panel>      
    </div>
    <ig:WebDialogWindow ID="dlgMessage" runat="server" Height="200px" Width="400px" Modal="True"
        InitialLocation="Centered" WindowState="Hidden" Moveable="False">
        <ContentPane>
            <Template>
                <center>
                    <p style="font-size: 12px; padding: 0px 15px 0px 15px">
                        <b>
                            <br />
                            <br />
                            Please contact us at
                            <asp:Label ID="lblEmail" runat="server" Text="clientservices@paysafe.com"></asp:Label>
                            or call us at
                            <asp:Label ID="lblPhone" runat="server" Text="888-851-7558"></asp:Label>
                            to have your payment services enabled.</b>
                    </p>
                    <br />
                    <asp:Button ID="btnClose" runat="server" Text="Close" OnClick="btnClose_Click" /></center>
            </Template>
        </ContentPane>
        <Header Visible="False">
            <CloseBox Visible="False" />
        </Header>
    </ig:WebDialogWindow>
</asp:Content>
