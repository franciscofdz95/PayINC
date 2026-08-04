<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmUpdateXP.aspx.cs" MasterPageFile="~/MasterPageNotLoggedIn.master" Inherits="NotLoggedIn_frmUpdateXP" Title="Update XP" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
		runat="server">Products</asp:HyperLink>
	» Update XP
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Update XP</span>
	<div class="pageheader" style="margin-top: 20px;">
		&nbsp;Overview
		<hr class="line" />
	</div>
	<div style="margin: 0px 20px">
		<p>
            Update XP works automatically with major card associations to continually update customer card account information to increase revenue and prevent payment interruptions due to data breaches, lost or stolen cards, and credit card updates.
		</p>
        <b class="not-loggedin-header">Features</b>
        <div class="news">
            <ul>
                <li><b>Continuous –</b> Checks for card account changes and updates daily</li>

                <li><b>Seamless – </b>Provides a seamless payment experience for both the merchant and customer</li>

                <li><b>Transparent – </b>Process creates a positive purchasing environment</li>

                <li><b>Maximize Revenue – </b>Recover revenue and increase customer retention </li>
            </ul>
        </div>
        <br />
        <b class="not-loggedin-header">How it Works</b>
        <div class="news">
          <p>
              Update XP allows merchants to receive continual updates on changes to customers' card accounts. When a consumer receives a new credit card number or their card expires, Update XP will send this data to the merchant upon request. By subscribing to Update XP, the merchant's recurring transactions can continue without interruption, despite changes to customers' accounts.
          </p>
        </div>
        <br />
        <b class="not-loggedin-header">Who’s it for?</b>
        <div class="news">
            <ul>
                <li><b>Recurring Billing</b></li>

                <li><b>Subscription Payments</b></li>

                <li><b>Installment Payments</b></li>

                <li><b>Membership Clubs</b></li>
            </ul>
        </div>
        <br />
        <b class="not-loggedin-header">Learn More</b>
        <div class="news">
            <ul> 
                <%--<li><a href="http://marketing.merituspayment.com/acton/attachment/2205/f-01ea/1/-/-/-/-/Update%20XP.pdf">Product Sheet</a></li>--%>
               <%-- Modify by Anuj for PXP-8057--%>
                <li><a href="~/Documents/UpdateXP.pdf" target="_blank" runat="server">Product Sheet</a></li>               
            </ul>
        </div>
        <br />		
	</div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cphHead" runat="server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="cphSideMenu" runat="server">
</asp:Content>

