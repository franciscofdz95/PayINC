<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucProductSubscription.ascx.cs"
    Inherits="wucProductSubscription" %>
<%--<%@ Register Src="~/ucontrol/wucMerchantProductRuleSetup.ascx" TagName="wucMerchantProductRuleSetup" TagPrefix="uc4" %>--%>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor" TagPrefix="uc4" %>
<link href="<%=ResolveUrl("~/css/ProductsRule.css") %>" rel="stylesheet" type="text/css" /> 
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
        The subscribe button will take you to the product details page. From there, you will be able to learn more about what the product has to offer.
    </div>
    <div style="padding: 20px 10px 20px 10px;">
        <asp:Repeater ID="ProductGrid" runat="server" OnItemDataBound="ProductGrid_ItemDataBound">
            <ItemTemplate>
                <div>
                    &nbsp;<asp:HiddenField ID="ProductIDControl" runat="server" Value='<%#Eval("ProductID") %>' />
                </div>
                <div class="SubHeading">
                    <%#Eval("Name") %>
                </div>
                <div class="MarketingContent">
                    <%#Eval("Description")%>
                </div>
                <div style="text-align: right">
                    <asp:Button CssClass="button86" Width="88" ID="SubscriptionLink" runat="server" />
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Panel ID="NoData" runat="server">
            We currently do not have any products available.
        </asp:Panel>
    </div>
</asp:Panel>
<asp:Panel ID="ProductDetailPanel" runat="server">
    <asp:Panel ID="ErrorPanel" runat="server">
        <div style="width: 100%;">
            <asp:Label Width="100%" CssClass="error" ID="ErrorMessage" runat="server"></asp:Label>
        </div>
    </asp:Panel>
    <div style="margin-top: 20px;" class="SubHeading">
        <asp:Label ID="ProductName" runat="server"></asp:Label>
    </div>
    <div class="justified_text" style="margin-top: 20px;">
        <asp:Label ID="MarketingContent" runat="server"></asp:Label>
    </div>
    <div>
        &nbsp;
    </div>
    <asp:Panel ID="FeePanel" runat="server">
        <div class="SubHeading">
            Fee Schedule
        </div>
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
            <asp:Panel runat="server" ID="pnlUpdateXP" ps-name="pnlUpdateXP" Visible="false">
            </asp:Panel>
        </div>
    </asp:Panel>
    <asp:Panel ID="RulesPanel" runat="server" ps-name="RulesPanel">
        <%--<uc4:wucMerchantProductRuleSetup ID="wucMerchantProductRuleSetup1" runat="server" />--%>
        <uc4:wucRDRProductRulesSetup runat="server" ID="WucRDRProductRulesSetup1" />
        <div class="ps">
    <div ps-name="myModal" class="modal">
        <div ps-name="myPopup" class="modal-content" style="width: 893px; height: 467px;">
            <div style="align-self: center;">
                <h6>You must agree to the Terms & Conditions before you can subscribe:</h6>
                <div ps-name="pdfViewContent" style="overflow: scroll; width: 853px; height: 383px;">
                    <embed ps-name="pdfView" src="../../resources/RDRTermsAndConditions.pdf#toolbar=0&scrollbar=0" style="overflow: hidden; width: 100%; height: 6451px;">
                </div>
                <div style="margin-top: 11px; margin-bottom: 11px;">
                    <input ps-name="btnAgree" type="button" class="btn-agree" style="margin-left: 34%; margin-right: 43px" value="I Agree" />
                    <input ps-name="btnCancel" type="button" class="btn-cancel" value="Cancel" />
                </div>
                <span>When you agree, a copy of these T&Cs will be emailed.</span>
            </div>
        </div>
    </div>
</div>
    </asp:Panel>
    <asp:Panel ID="AgreementPanel" runat="server">
        <div id="AgreementDiv" runat="server" class="SubHeading" style="margin-top: 40px;">
            Agreements
        </div>
        <div style="margin-top: 20px;" class="ps">
            <asp:CheckBox ID="AgreementBox" runat="server" ps-name="AgreementBox" CssClass="box-agree" />
        </div>
        <div style="text-align: right; margin: 20px;">
            <asp:Button ID="Submit" runat="server" ps-name="btnSubmit" CssClass="button86" Width="88" Text="I Agree" OnClick="Submit_Click"></asp:Button>
        </div>
    </asp:Panel>
</asp:Panel>
<asp:Panel ID="ConfirmationPanel" runat="server">
    <div style="margin: 10px 10px 10px 10px;">
        <fieldset>
            <legend>Subscription Activated</legend>
            <p>
                Thank you for choosing
                <asp:Label ID="PrivateLabelDBAName" runat="server"></asp:Label>! 
                <span style="margin-top: 10px; margin-bottom: 10px;">
                    <asp:Label ID="SuccessCompletedInfo" runat="server">Your request was successfully completed.</asp:Label>
                    <asp:Label ID="WelcomePacketInfo" runat="server"></asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="AssistanceInfo" runat="server">If you need immediate assistance, please feel free to contact our Client Services
                        department at
                        <asp:Label ID="PrivateLabelPhoneNumber" runat="server"></asp:Label>
                        during our normal business hours of 7am PST – 6pm PST. 
                        <a href="emailto:">content</a>
                    </asp:Label>
                </span>
            </p>
        </fieldset>
    </div>
</asp:Panel>

