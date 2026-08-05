<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageProducts.master" AutoEventWireup="true"
    CodeBehind="frmProductDetails.aspx.cs" Inherits="frmProductDetails" %>

<%@ MasterType VirtualPath="~/MasterPageProducts.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="ErrorPanel" runat="server">
        <div>
            <asp:Label CssClass="errorlist" ID="ErrorMessage" runat="server"></asp:Label></div>
    </asp:Panel>
    <div style="margin-top: 20px;" class="SubHeading">
        <asp:Label ID="ProductName" runat="server"></asp:Label></div>
    <div class="justified_text" style="margin-top: 20px;">
        <asp:Label ID="MarketingContent" runat="server"></asp:Label></div>
    <div>
        &nbsp;</div>
    <asp:Panel ID="FeePanel" runat="server">
        <div class="SubHeading">
            Fee Schedule</div>
        <div>
            <asp:GridView Width="400" ID="FeeGrid" CssClass="mGrid" AutoGenerateColumns="false"
                Font-Size="X-Small" Font-Names="Verdana" runat="server">
                <AlternatingRowStyle CssClass="alt" />
                <Columns>
                    <asp:BoundField DataField="FeeName" HeaderStyle-HorizontalAlign="Left" HeaderText="Fee Type">
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="MerchantCost" ItemStyle-Width="100" HeaderStyle-HorizontalAlign="Left"
                        DataFormatString="{0:C}" HeaderText="Cost">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        </div>
    </asp:Panel>
    <asp:Panel ID="AgreementPanel" runat="server">
        <div class="SubHeading" style="margin-top: 40px;">
            Agreements</div>
        <div style="margin-top: 20px;">
            <asp:CheckBox ID="AgreementBox" runat="server" /></div>
        <div style="margin-top: 20px;">
            <asp:CheckBox ID="BillingAuthBox" Text="Billing Authorization: I (we) hereby authorize Paysafe to one of Paysafe's payment partners to withdraw incorrued monthly fees from my (our) account as specified above. I further authorize Paysafe to debit said account for such amount allowed by law in the event a debit entry is rejected by the bank. Paysafe reserves the right to terminate any and all products and services upon non-payment of any sum due to Paysafe or Paysafe's payment partners. <br/>Please Note: All payment gateway debits will be display on your bank statement as GATEWAY SERVICES."
                runat="server" /></div>
        <div style="text-align: right; margin: 20px;">
            <asp:LinkButton ID="Submit" Text="I Agree" runat="server" OnClick="Submit_Click"></asp:LinkButton></div>
    </asp:Panel>
</asp:Content>
