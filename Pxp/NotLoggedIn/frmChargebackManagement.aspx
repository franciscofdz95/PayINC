<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmChargebackManagement"
    Title="Untitled Page" Codebehind="frmChargebackManagement.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="Server">
    <asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
    »
    <asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
        runat="server">Products</asp:HyperLink>
    » Chargeback Management
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <span class="mps-label">CHARGEBACK MANAGEMENT SYSTEM</span>
    <br />
    <br />
    <div class="pageheader">
        Features
        <hr class="line" />
    </div>
    <p>
        Chargeback Management System provides merchants with descriptions of the chargeback
        and suggested tips, tools and documentation to fight the chargeback. It's an intuitive
        system that helps you take a proactive stance against chargebacks and increase profitability.
    </p>
    <br />
    <div class="pageheader">
        Why Chargeback Management System?
        <hr class="line" />
    </div>
    <p>
        The customer isn't always right. Some chargebacks can be resolved easily without
        the merchant having to lose the sale. By providing additional information, a chargeback
        can be resolved. Fighting a chargeback can be done by simply providing additional
        information about the transaction or about specific actions taken regarding the
        transaction.
    </p>
    <br />
    <div class="pageheader">
        How it Works
        <hr class="line" />
    </div>
    <p>
        Simply log into your reporting portal account and view detailed information regarding
        the chargeback. Review the suggested tips, tools and documentation as you respond
        to your chargeback. Then upload the necessary information to resolve the chargeback
        and submit for review. Chargeback Management System's dynamic case classification
        intuitively prioritizes cases that require immediate attention first. Finally, use
        the data analytics to review the status of disputes and your business profitability
        within one system.
    </p>
</asp:Content>
