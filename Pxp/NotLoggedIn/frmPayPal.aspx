<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmPayPal" Title="Untitled Page" Codebehind="frmPayPal.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphHead" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="Server">
    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
    »
    <asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
        runat="server">Products</asp:HyperLink>
    » PayPal
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- PayPal Logo -->
    <a href="#" onclick="javascript:window.open('https://www.paypal.com/cgi-bin/webscr?cmd=xpt/Marketing/popup/OLCWhatIsPayPal-outside','olcwhatispaypal','toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=yes, resizable=yes, width=400, height=350');">
        <img src="https://www.paypal.com/en_US/i/bnr/bnr_nowAccepting_150x60.gif" border="0"
            alt="PayPal Logo" /></a>
    <!-- PayPal Logo -->
    <br />
    <br />
    <span class="mps-label">PayPal Express Checkout</span>
    <br />
    <br />
    <p>
        The safer, easier way to pay online.
    </p>
    <p>
        Expand your sales opportunity with 160 million PayPal account holders and watch
        your sales grow.
    </p>
    <p>
        At <%= BusinessDBAName %>, our goal is to make your integration simple. Through one fast, easy
        and simple integration of <%= BusinessDBAName %>, you have access to a suite of payment
        offerings. Integrate PayPal today and additional products tomorrow. The best part
        about PayPal is, we support PayPal Express Checkout. With our real time reporting, you can watch your sales grow to new levels!
    </p>
    <p>
        Here are some benefits you can look to forward when accepting PayPal:
    </p>
    <ul>
        <li>Increased sales and conversions by upwards of 15%</li>
        <li>Grow Customer loyalty by providing 160 million PayPal accountholders a new site to shop at with their account</li>
        <li>Access to over $2 Billion in stored value from PayPal accounts</li>
    </ul>
    <p>
        And here is what you can expect from <%= BusinessDBAName %>:
    </p>
    <ul>
        <li>Real-time reporting through our simple online user website</li>
        <li>Customized integrations for dozens of shopping cart, order management systems and platforms</li>
        <li>Industry Recognized Customer Service and Integration Team</li>
        <li>Access to all payment brands through your integration</li>
        
    </ul>
    <p>
</asp:Content>
