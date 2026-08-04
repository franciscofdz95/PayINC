<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmGlobalProcessing"
	Title="Global Processing" Codebehind="frmGlobalProcessing.aspx.cs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphBreadCrumbs" runat="server">
	<asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmLogin.aspx" runat="server">Home</asp:HyperLink>
	»
	<asp:HyperLink ID="HyperLink2" NavigateUrl="~/NotLoggedIn/frmPaymentGateway.aspx?selected=Products&item=Payment Gateway"
		runat="server">Products</asp:HyperLink>
	» Global processing
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">Global Processing </span>
	<p>
		<%# ProductName %> has a comprehensive suite of credit/debit card payment processing solutions
		in cooperation with several major European banks.
	</p>
	<div class="pageheader">
		Sell goods or services in 150 currencies. Settle in 20 currencies.<hr class="line" />
	</div>
	<p>
		<%# ProductName %> enables merchants and customers to transact in their own currencies,
		at guaranteed prices. Customers view prices in local currencies (e.g. Euro) on the
		merchant’s website and are charged with the exact amount displayed on-screen, while
		the merchant continues to operate and receive settlement in its base currency (e.g.
		USD). <%# ProductName %> simplifies the complex procedures and eliminates the foreign exchange
		risks that are associated with foreign currency management.
	</p>
	<div class="pageheader" style="margin-top: 20px;">
		Multi-currency Conversion enables merchants to:<hr class="line" />
	</div>
	<div class="news">
	<p>
		<ul style="margin-top: 0;">
			<li>Sell in multiple currencies.</li>
			<li>Offer on-screen dynamic pricing in local currencies without assuming or imposing
				currency risks on international customers.</li>
			<li>Conduct business and receive payment in their operating currency, thus avoiding
				the complex banking, accounting and technical issues related to selling in multiple
				currencies.</li>
			<li>Monitor international sales activity through comprehensive reports, which reconcile
				all global transactions and currencies into one report.</li>
		</ul>
		</p>
	</div>
	<div class="pageheader">
		Authorization currencies:
		<hr class="line" />
	</div>
	<p>
		AED, ARS, AUD, BGN, BRL, CAD, CHF, CLP, CNY, CZK, DKK, EEK, EUR, GBP, HKD, HRK,
		HUF, ISK, INR, IDR, ILS, JPY, KRW, LVL, LTL, MYR, MXN, NZD, NOK, PHP, PLN, RON,
		RUB, SEK, SGD, SKK, THB, TRY, TWD, UAH, USD, VND, ZAR
	</p>
	<div class="pageheader">
		Settlement currencies:
		<hr class="line" />
	</div>
	<p>
		AUD, BRL, CAD, CHF, CZK, DKK, EUR, GBP, HUF, ISK, JPY, MXN, NOK, PLN, SEK, SKK,
		THB, TRY, USD, ZAR
	</p>
</asp:Content>
