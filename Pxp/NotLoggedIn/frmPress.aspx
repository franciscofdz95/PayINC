<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_frmPress" Title="Press Releases" CodeBehind="frmPress.aspx.cs" %>

<asp:Content ContentPlaceHolderID="cphHead" runat="server">

    <script>
        function ShowNews(index) {
            $("#mps-press").css("display", "none");
            $("#mps-press-detail").css("display", "block");
            $("#news" + index).css("display", "block");
        }

        function ShowSummary() {
            $("#mps-press").css("display", "block");
            $("#mps-press-detail").css("display", "none");
            $(".news-detail").css("display", "none");
        }
    </script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <span class="mps-label">Press</span>
    <div id="mps-press">
        <div class="news-item">
            <div class="left">
                <div class="title">
                    <a href="javascript:void(0);" onclick="ShowNews(2)">Paysafe Solutions Announces
                        Launch of Chargeback Management System</a>
                </div>
                <div class="date">
                    <span class="mps-strong">9/25/2012</span> - Paysafe Solutions, an ISO specializing
                    in global payments and risk management, today announces the release of Chargeback
                    Management System (CBMS). CBMS gives merchants the tools, tips, and documentation
                    to fight chargebacks, allowing merchants to increase profitability and business
                    performance.
                </div>
            </div>
            <div class="right">
                <a href="javascript:void(0);" onclick="ShowNews(2)">Read More</a>
            </div>
            <div style="clear: both;">
            </div>
        </div>
        <div class="news-item">
            <div class="left">
                <div class="title">
                    <a href="javascript:void(0);" onclick="ShowNews(1)">Paysafe Solutions Announces
                        Partnership with Junction Solutions to Expand Reach into E-Commerce and Multi-channel
                        Retail Industries</a>
                </div>
                <div class="date">
                    <span class="mps-strong">6/26/2012</span> - Paysafe Solutions, a global
                    payments service provider, today announces a partnership with Junction Solutions...
                </div>
            </div>
            <div class="right">
                <a href="javascript:void(0);" onclick="ShowNews(1)">Read More</a>
            </div>
            <div style="clear: both;">
            </div>
        </div>
        <div class="news-item">
            <div class="left">
                <div class="title">
                    <a href="javascript:void(0);" onclick="ShowNews(0)">Paysafe Solutions Announces
                        New Release of Gateway PaymentXP</a>
                </div>
                <div class="date">
                    <span class="mps-strong">4/24/2012</span> - Paysafe Solutions, an ISO specializing
                    in global payments, risk management and card-not-present solutions, today announces
                    a new release of proprietary gateway Payment XP.
                </div>
            </div>
            <div class="right">
                <a href="javascript:void(0);" onclick="ShowNews(0)">Read More</a>
            </div>
            <div style="clear: both;">
            </div>
        </div>
    </div>
    <div id="mps-press-detail">
        <a href="javascript:void(0);" class="back-button" onclick="ShowSummary();">« Back</a>
        <div id="news2" class="news-detail">
            <div>
                Contact:
            </div>
            <div>
                Marketing
            </div>
            <div>
                Paysafe Solutions
            </div>
            <div>
                949 788 1010
            </div>
            <div>
                Irvine.marketing@paysafe.com
            </div>
            <br />
            <br />
            <p style="text-align: center; font-weight: bold;">
                Paysafe Solutions Announces Launch of Chargeback Management System
            </p>
            <p>
                SANTA ANA, California – (September 25, 2012) – Paysafe Solutions, an ISO
                specializing in global payments and risk management, today announces the release
                of Chargeback Management System (CBMS). CBMS gives merchants the tools, tips, and
                documentation to fight chargebacks, allowing merchants to increase profitability
                and business performance.
            </p>
            <p>
                CBMS is an integrated platform that allows merchants to respond to chargebacks and
                Requests for Information (RFI). Merchants have the ability to review chargeback
                reason codes, learn how to prevent future similar chargebacks and bulk upload documentation
                to fight the chargeback. CBMS features the progressive technology of dynamic case
                management, which intuitively prioritizing cases based on severity. Paysafe' established
                processor and direct bank relationships allow for seamless data transfer ensuring
                swift resolution and real-time review.
            </p>
            <p>
                "Chargeback Management System was a direct response to feedback from our merchants.
                Paysafe champions a client-first mentality which is why we built a solution that
                not only helps merchants react, but also educates them," says Alan Kleinman, Principal
                of Paysafe Solutions. "We hope to empower merchants to take a proactive
                stance against chargebacks and we've received very positive feedback on the product."
            </p>
            <p>
                CBMS is part of a suite of card-not-present solutions available within Paysafe'
                proprietary merchant portal Insight for proprietary gateway Payment XP.
            </p>
            <p style="font-weight: bold">
                About Paysafe Solutions
            </p>
            <p>
                Paysafe Solutions is the trusted global payment partner. With a client-first
                mentality, Paysafe provides a breadth of payment and transaction processing solutions
                that include mobile, credit and debit cards, gift and loyalty cards, Electronic
                Benefit Transfer (EBT), Automated Clearing House (ACH), Check 21 and more. Built
                on a foundation of dedication, initiative, and collaboration, Paysafe strives to
                shape the payment processing industry.
            </p>
            <p>
                Learn more about Paysafe Solutions at <a href="http://Paysafe.com">Paysafe.com</a>
            </p>
            <p>
                Learn more about Payment XP at <a href="http://www.paymentxp.com">www.paymentxp.com</a>
            </p>
        </div>
        <div id="news1" class="news-detail">
            <div>
                Contact:
            </div>
            <%--As she is no longer with us, removing the email address for the US # 11164 <div>
                Kathy Jaucian</div>--%>
            <div>
                Paysafe Solutions
            </div>
            <div>
                https://www.paysafe.com/paysafegroup/contact/
            </div>

            <%--<div>
                949 788 1010 x 141</div>--%>
            <%--<div>
                kjaucian@merituspayment.com</div>--%>
            <br />
            <br />
            <p style="text-align: center; font-weight: bold;">
                Paysafe Solutions Announces Partnership with Junction Solutions to Expand
                Reach into E-Commerce and Multi-channel Retail Industries
            </p>
            <p>
                SANTA ANA, CA — June 26, 2012 — Paysafe Solutions, a global payments service
                provider, today announces a partnership with Junction Solutions, a provider of vertical
                specific on-premise and on-demand software applications and services for the multi-channel
                retail, distribution and food & beverage industries built in Microsoft Dynamics®
                AX. Under the agreement, Junction Solutions will extend their eCommerce offerings
                to include the single-source payments products and services of Paysafe Solutions.
            </p>
            <p>
                Paysafe Solutions provides a breadth of payment and transaction processing
                solutions that include mobile, credit and debit cards, gift and loyalty cards, Electronic
                Benefit Transfer (EBT), Automated Clearing House (ACH), Check 21 and more. Paysafe
                Payment Solutions also develops proprietary tools including gateway Payment XP,
                merchant-defined risk engine Fraud XP, and Chargeback Management System.
            </p>
            <p>
                "We are excited to be partnering with such a forward-thinking company," says Alan
                Kleinman, Principal of Paysafe Solutions. "Both companies have grown along
                similar paths; delving into their clients' businesses and developing specific end-to-end
                solutions. Aside from the technical competencies, Paysafe looks forward to providing
                superior customer service to Junction Solutions' clients and is dedicated to one-call
                resolution."
            </p>
            <p>
                Junction Solutions will integrate their Junction eCommerce on Demand (JunctionEOD)
                solution into Paysafe' proprietary gateway Payment XP. JunctionEOD is a fully-featured
                eCommerce solution, delivered in a Software as a Service (SaaS) model. This provides
                retailers with a flexible, stable solution to drive business growth online.
            </p>
            <p>
                "Junction Solutions and Paysafe Solutions share the same business philosophies
                focused on providing comprehensive products and services," says Mike Wachner, Vice
                President eCommerce Division of Junction Solutions. "Paysafe offers powerful and
                intuitive payment management tools, including fraud prevention, charge back management,
                and robust dashboard reporting. These tools will provide our clients with greater
                control and insights to better manage their electronic payments. In addition, the
                integration with Payment XP proved to be straightforward, with an API that is well
                documented and easy to use."
            </p>
            <p style="font-weight: bold">
                About Paysafe Solutions
            </p>
            <p>
                Paysafe Solutions is the trusted global payment partner. With a client-first
                mentality, Paysafe provides a breadth of payment and transaction processing solutions
                that include mobile, credit and debit cards, gift and loyalty cards, Electronic
                Benefit Transfer (EBT), Automated Clearing House (ACH), Check 21 and more. Built
                on a foundation of dedication, initiative, and collaboration, Paysafe strives to
                shape the payment processing industry. Learn more about Paysafe Solutions
                at https://Paysafe.com.
            </p>
            <p style="font-weight: bold">
                About Junction Solutions
            </p>
            <p>
                With offices throughout North America, Junction Solutions provides vertical-specific
                on-premise and on-demand software applications and services that help organizations
                enhance operational performance, reduce costs, expand delivery channels and strengthen
                relationships. Built on Microsoft Dynamics AX and designed specifically for Food
                & Beverage and Multi-Channel Retail companies, Junction Solutions' innovative offerings
                focus on enterprise resource planning, (ERP), supply chain management (SCM – demand,
                order, warehouse, and distribution management), production and planning optimization,
                mobile sales force automation, online source and safety tracking, cross-channel
                merchandising, point-of-sale operations, order entry management, and call-center/customer
                service management. For more information, visit www.junctionsolutions.com.
            </p>
        </div>
        <div id="news0" class="news-detail">
            <div>
                Contact:
            </div>
            <%--As she is no longer with us, removing the email address for the US # 11164 <div>
                Kathy Jaucian</div>--%>
            <div>
                Paysafe Solutions
            </div>
            <div>
                https://www.paysafe.com/paysafegroup/contact/
            </div>

            <%--<div>
                949 788 1010 x 141</div>--%>
            <%--<div>
                kjaucian@merituspayment.com</div>--%>
            <br />
            <br />
            <p style="text-align: center; font-weight: bold;">
                Paysafe Solutions Announces New Release of Gateway Payment XP
            </p>
            <p>
                SANTA ANA, California – April 24, 2012 – Paysafe Solutions, an ISO specializing
                in global payments, risk management and card-not-present solutions, today announces
                a new release of proprietary gateway Payment XP. The new release includes certification
                with First Data Nashville Platform and First Data Omaha Platform and IVR.
            </p>
            <p>
                The First Data Nashville Platform handles authorization and settlement for bankcard
                processing, via host capture for point of sale and ecommerce. The First Data Omaha
                Platform features offline transaction flexibility, and real-time access to account
                activity. Both platforms feature real-time capture, multiple cut-off times, next-day
                funding and Discover and AmEx full acquiring is supported.
            </p>
            <p>
                Payment XP's IVR allows a merchant to process transactions over the phone. Merchants
                call into a toll-free number and process a transaction directly to their Payment
                XP account.
            </p>
            <p>
                Payment XP allows merchants to accept all forms of payment through their website
                or application. Features include recurring billing, tokenization, secure credit
                card storage, customizable fraud protection, advanced reporting and authorization
                and settlement in multiple international currencies. Payment XP is intelligent payments.
                Learn more at www.paymentxp.com
            </p>
        </div>
    </div>
</asp:Content>
