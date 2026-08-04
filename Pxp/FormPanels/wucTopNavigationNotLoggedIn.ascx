<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="FormPanels_wucTopNavigationNotLoggedIn" Codebehind="wucTopNavigationNotLoggedIn.ascx.cs" %>

<script>
        function show(element)
        {
			var listElement = $(element.parentNode);
			
			$(".mps-nested-level").fadeOut();
			
			listElement.find(".mps-nested-level").fadeIn();
        }
        $(document).ready(function()
        {
			$(".mps-nested-item").mouseover(function()
			{
				$(this.parentNode).show();
			});
			
			$(".mps-top-level").mouseout(function()
			{
				$(".mps-nested-level").hide();
			});
        });
</script>

<div id="mps-secondaryNavigation">
    <ul class="mps-top-level">
        <li class="mps-top-item">
            <asp:HyperLink ID="HyperLink3" NavigateUrl="~/frmLogin.aspx" runat="server">
                <asp:Image ID="Image5" ImageUrl="~/Images/navbarlogin.gif" runat="server" />
            </asp:HyperLink>
        </li>
        <li class="mps-top-item" style="padding-left: 20px;">
            <asp:HyperLink ID="lnkProducts" onmouseover="show(this);" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
                runat="server">
                <asp:Image ID="Image1" ImageUrl="~/Images/navbarproducts.gif" runat="server" />
            </asp:HyperLink>
            <ul class="mps-nested-level">
                <li class="mps-nested-item">
                    <asp:HyperLink ID="HyperLink1" CssClass="nested-link" NavigateUrl="~/NotLoggedin/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
                        runat="server">Payment Gateway</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink9" NavigateUrl="~/NotLoggedin/frmRecurringBilling.aspx?selected=Products&item=Recurring Billing"
                        runat="server">Recurring Billing</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink4" NavigateUrl="~/NotLoggedin/frmTokenization.aspx?selected=Products&item=Tokenization"
                        runat="server">Tokenization</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink10" NavigateUrl="~/NotLoggedin/frmCustomerVault.aspx?selected=Products&item=Customer Vault"
                        runat="server">Customer Vault</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink2" NavigateUrl="~/NotLoggedin/frmFraudXP.aspx?selected=Products&item=Fraud XP"
                        runat="server">Fraud XP</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink11" NavigateUrl="~/NotLoggedin/frmReporting.aspx?selected=Products&item=Reporting"
                        runat="server">Reporting</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink12" NavigateUrl="~/NotLoggedin/frmGlobalProcessing.aspx?selected=Products&item=Global Processing"
                        runat="server">Global Processing</asp:HyperLink></li>
          <%--      <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink5" NavigateUrl="~/NotLoggedin/frmPayPal.aspx?selected=Products&item=PayPal"
                        runat="server">PayPal Express Checkout</asp:HyperLink></li>--%>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink6" NavigateUrl="~/NotLoggedin/frmChargebackManagement.aspx?selected=Products&item=Chargeback Management"
                        runat="server">Chargeback Management</asp:HyperLink></li>
                <li class="mps-nested-item">
                <asp:HyperLink ID="hlUpdateXP" NavigateUrl="~/NotLoggedIn/frmUpdateXP.aspx?selected=Products&item=Update XP"
                                runat="server">Update XP</asp:HyperLink></li>     
            </ul>
        </li>
        <li class="mps-top-item">
            <asp:HyperLink ID="lnkDevelopers" onmouseover="show(this);" NavigateUrl="~/NotLoggedIn/frmRiskManagement.aspx?selected=Services&item=Risk Management"
                runat="server">
                <asp:Image ID="Image2" ImageUrl="~/Images/navbarservices.gif" runat="server" />
            </asp:HyperLink>
            <ul class="mps-nested-level">
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink13" NavigateUrl="~/NotLoggedin/frmRiskManagement.aspx?selected=Services&item=Risk Management"
                        runat="server">Risk Management</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink14" NavigateUrl="~/NotLoggedin/frmPCIDDSCompliance.aspx?selected=Services&item=PCI DSS Compliance"
                        runat="server">PCI DSS Compliance</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink15" NavigateUrl="~/NotLoggedin/frmClientServices.aspx?selected=Services&item=Client Services"
                        runat="server">Client Services</asp:HyperLink></li>
            </ul>
        </li>
        <li class="mps-top-item">
            <asp:HyperLink ID="lnkResources" onmouseover="show(this);" NavigateUrl="~/NotLoggedIn/frmSupport.aspx?selected=Resources&item=Contact Us"
                runat="server">
                <asp:Image ID="Image4" ImageUrl="~/Images/navbarresources.gif" runat="server" />
            </asp:HyperLink>
            <ul class="mps-nested-level">
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink16" NavigateUrl="~/NotLoggedIn/frmNews.aspx" runat="server">News</asp:HyperLink>
                </li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink17" NavigateUrl="~/NotLoggedin/frmSupport.aspx?selected=Resources&item=Contact Us"
                        runat="server">Contact Us</asp:HyperLink></li>
                <li class="mps-nested-item">
                    <asp:HyperLink CssClass="nested-link" ID="HyperLink18" NavigateUrl="~/NotLoggedin/frmDevelopers.aspx?selected=Resources&item=Developers"
                        runat="server">Developers</asp:HyperLink></li>
            </ul>
        </li>
    </ul>
    <div style="clear: both;">
    </div>
</div>
