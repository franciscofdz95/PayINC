<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmPaymentGateway"
    Title="Payment Gateway" Codebehind="frmPaymentGateway.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
    »
    <asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
        runat="server">Products</asp:HyperLink>
    » Payment gateway
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <span class="mps-label">Payment Gateway</span>
    <br />
    <br />
    <div class="pageheader">
        &nbsp;Features
        <hr class="line" />
    </div>
    <div style="margin: 0 20px 10px 20px;">
        <p>
            Process transactions from anywhere in the world through our virtual terminal/gateway
            <%# ProductName %>
            .
        </p>
        <p>
            Run your business with only a web browser and Internet access. Our safe and secure
            connection means there is no software to download and no code to install.</p>
        <p>
            An easy-to-use and intuitive system that accepts everything from credit cards, debit
            cards, gift cards, checks, subscriptions, ACH, Check 21, and more.</p>
        <p>
            <b class="not-loggedin-header">HOW IT WORKS</b><br />
            Customers visit your website > select items for purchase > enter their payment information
            > confirm purchase > payment and secure information is all processed through
            <%# ProductName %>
            .
        </p>
        <p>
            Nearly instantaneous transaction times mean lower shopping cart abandonment rates
            and you can be rest assured your transaction is secure with our <a href="frmPCIDDSCompliance.aspx?selected=Services&item=PCI DSS">
                PCI DSS</a> compliant technology.
        </p>
        <p>
            <%# ProductName %>
            supports Level I and Level II transactions meaning optimal interchange rates.</p>
        <p>
            Storing customer information in the <a href="frmCustomerVault.aspx?selected=Products&item=Customer Vault">
                Customer Vault</a> - not the individual PC - is not only more secure, it also
            makes repeat transactions, repeat customers and recurring billing effortless.</p>
        <p>
            <%# ProductName %>
            is a solution that can be integrated into your application or built to your specifications.</p>
        <b class="not-loggedin-header">PROPRIETARY SYSTEM</b>
        <br />
        <div class="news">
            <ul>
                <li>An internally developed system means we can respond immediately to changes in the
                    industry and to individual merchant needs.</li>
                <li>High bandwidth ensures 99.9% reliability and seamless and secure connectivity</li>
                <li>Supports unrestricted number of users</li>
            </ul>
        </div>
        <br />
        <b class="not-loggedin-header">CUSTOMIZABLE</b>
        <br />
        <div class="news">
            <ul>
                <li>Capture extra merchant-defined information on each transaction</li>
                <li>Define reporting details for customized reports</li>
                <li>Customizable email notifications including recurring subscriptions, processed payments,
                    thank you notifications, expired card information, and more</li>
                <li>Recurring billing and schedule payments functionality</li>
                <li>Customizable merchant-branded receipts</li>
            </ul>
        </div>
        <br />
        <p>
            <b class="not-loggedin-header">VIRTUAL TERMINAL (VT)</b>
            <br />
            <%# ProductName %>
            offers a dashboard and register for interaction with all transactions processed.
            You will have the ability to run any type of transaction from authorization only,
            authorization with capture, voids and credits. These actions can be performed on
            specific transactions or in bulk to save you valuable time and energy.</p>
        <b class="not-loggedin-header">SEAMLESS INTEGRATION</b>
        <div class="news">
            <ul>
                <li>Easy to integrate into existing website</li>
                <li>Customized embedded interface maintains look and feel of existing application</li>
            </ul>
        </div>
        <br />
      
    </div>
</asp:Content>
