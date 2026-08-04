<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucProductSubscription.ascx.cs"
    Inherits="wucProductSubscription" %>
<script type="text/javascript">
    function clickSubmit() {
        if (document.getElementById('<%= AgreementBox.ClientID%>').checked)
            return confirm("You are about to submit your request. Do you want to proceed?");
        else {
            alert("You cannot subscribe without confirming that you agree to the Terms & Conditions. 'I Agree' is unchecked.");
            return false;
        }
    }
    </script>

<asp:Panel ID="ProductListPanel" runat="server">
    <div style="padding: 10px 10px 0px 10px;">
        The subscribe button below will take you to the product details page. From there, you will be able to learn more about what the product has to offer.
    </div>
    <div style="padding: 20px 10px 20px 10px;">
        <asp:Repeater ID="ProductGrid" runat="server" OnItemDataBound="ProductGrid_ItemDataBound">
            <ItemTemplate>
                <div>
                    &nbsp;<asp:HiddenField ID="ProductIDControl" runat="server" Value='<%#Eval("ProductID") %>' />
                </div>
                <div class="SubHeading">
                    <%#Eval("Name") %></div>
                <div class="MarketingContent">
                    <%#Eval("Description")%></div>
                <div style="text-align: right">
                    <asp:Button CssClass="button" Width="100" ID="SubscriptionLink" runat="server" /></div>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Panel ID="NoData" runat="server">
            We currently do not have any products available.</asp:Panel>
    </div>
</asp:Panel>
<asp:Panel ID="ProductDetailPanel" runat="server">
    <asp:Panel ID="ErrorPanel" runat="server">
        <div style="width: 100%;">
            <asp:Label Width="100%" CssClass="errorlist" ID="ErrorMessage" runat="server"></asp:Label></div>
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
                    <asp:BoundField DataField="MerchantCost" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Left"
                         HeaderText="Cost">
                        <ItemStyle HorizontalAlign="Right" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
            <asp:Panel runat="server" ID="pnlUpdateXP" Visible="false">
                *Charges may incur after product is disabled <br />
                ** Applicable when approval obtained through Recurring Manager REBILL
            </asp:Panel>
        </div>
    </asp:Panel>
    <asp:Panel ID="AgreementPanel" runat="server">
        <div class="SubHeading" style="margin-top: 40px;">
            Agreements</div>
        <div style="margin-top: 20px;">
            <asp:CheckBox ID="AgreementBox" runat="server" /></div>
        <div style="text-align: right; margin: 20px;">
            <asp:Button ID="Submit" CssClass="button" Text="I Agree" runat="server" OnClick="Submit_Click">
            </asp:Button></div>
    </asp:Panel>
</asp:Panel>
<asp:Panel ID="ConfirmationPanel" runat="server">
    <div style="margin: 10px 10px 10px 10px;">
        <fieldset>
            <legend>Subscription Activated</legend>
            <p>
                Thank you for choosing
                <asp:Label ID="PrivateLabelDBAName" runat="server"></asp:Label>! <span style="margin-top: 10px;
                    margin-bottom: 10px;">Your request was successfully completed.
                    <asp:Label ID="WelcomePacketInfo" runat="server"></asp:Label>                    
                    <br />
                    <br />
                    If you need immediate assistance, please feel free to contact our Client Services
                    department at
                    <br /><asp:Label ID="PrivateLabelPhoneNumber" runat="server"></asp:Label>
                    during our normal business hours of 7am PST – 6pm PST. </span>
            </p>
        </fieldset>
    </div>
</asp:Panel>
