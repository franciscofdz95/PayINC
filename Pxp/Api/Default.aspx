<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="pxp.Api.Default" %>

<%@ Register Src="~/FormPanels/api/wucSample_CreditCardSale.ascx" TagName="wucSample_CreditCardSale" TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/api/wucSample_ACHSale.ascx" TagName="wucSample_ACHSale" TagPrefix="uc2" %>
<%@ Register Src="~/FormPanels/api/wucSample_Refund.ascx" TagName="wucSample_Refund" TagPrefix="uc3" %>
<%@ Register Src="~/FormPanels/api/wucSample_CreditCardSettle.ascx" TagName="wucSample_CreditCardSettle" TagPrefix="uc4" %>
<%@ Register Src="~/FormPanels/api/wucSample_TokenFront.ascx" TagName="wucSample_TokenFront" TagPrefix="uc5" %>
<%@ Register Src="~/FormPanels/api/wucSample_TokenBack.ascx" TagName="wucSample_TokenBack" TagPrefix="uc6" %>
<%@ Register Src="~/FormPanels/api/wucSample_CustomerAdd.ascx" TagName="wucSample_CustomerAdd" TagPrefix="uc7" %>
<%@ Register Src="~/FormPanels/api/wucSample_CustomerCharge.ascx" TagName="wucSample_CustomerCharge" TagPrefix="uc8" %>
<%@ Register Src="~/FormPanels/api/wucSample_Recurring.ascx" TagName="wucSample_Recurring" TagPrefix="uc9" %>
<%@ Register Src="~/FormPanels/api/wucApiHeader.ascx" TagName="wucApiHeader" TagPrefix="uc10" %>
<%@ Register Src="~/FormPanels/api/wucSample_Paysafe_TokenFront.ascx" TagName="wucSample_Paysafe_TokenFront" TagPrefix="uc11" %>
<%@ Register Src="~/FormPanels/api/wucGatewayApi.ascx" TagName="wucGatewayApi" TagPrefix="uc15" %>
<%@ Register Src="~/FormPanels/api/wucCOFInstruction.ascx" TagName="wucCOFInstruction" TagPrefix="uc16" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<!--PXP-7539:API Documentation Rebranding Sanidhya Kumar:Start-->
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=11" />
    <!--PXP-7686:Api Changes by Sanidhya Kumar-->
    <link href="../css/fontawesome.min.css" rel="stylesheet" />
    <link href="../css/bootstrap.min.3.3.7.css" rel="stylesheet" />
    <link rel='stylesheet' type='text/css' href='../css/Api.css' />
    <link rel="stylesheet" type="text/css" href="../css/apistyle.css?v3" />


</head>
<body class="custom">
    <uc10:wucApiHeader ID="wucApiHeader" runat="server" />
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <table>
            <tr class="flex-row">
                <td style="vertical-align: top; width: 300px;" class="flex-col">
                    <div id="fixedmenu" class="scroll_fixed" data-spy="scroll">
                        <div class="panel-group" id="accordion1" role="tablist" aria-multiselectable="true">
                            <br />
                            <div class="panel">
                                <div class="panel-heading">
                                    <h4 class="panel-title">
                                        <a data-toggle="collapse" id="section1" data-parent="#accordion1" href="#collapseOne" class="collapsed" aria-controls="collapseOne">Getting Started</a>
                                        <%--<a href="#GetStarted" class="noicn">Getting Started</a>--%>
                                    </h4>
                                </div>
                                <div id="collapseOne" class="panel-collapse accordion-submenu collapse">
                                    <div class="panel-body">
                                        <ul class="over-padd left-padd">
                                            <li><a href="#menu_overview" class="menuopt">Overview</a></li>
                                            <li><a href="#menu_testinformation" class="menuopt">Test Information</a></li>
                                        </ul>
                                    </div>

                                </div>
                            </div>

                            <div class="panel">
                                <div class="panel-heading">
                                    <h4 class="panel-title">
                                        <a data-toggle="collapse" data-parent="#accordion1" href="#collapseTwo" class="collapsed">Tutorial</a>
                                    </h4>
                                </div>
                                <div id="collapseTwo" class="panel-collapse collapse">
                                    <div class="panel-body">
                                        <div class="panel-group" id="accordion21">
                                            <div class="panel">
                                                <h4 class="panel-title">
                                                    <a data-toggle="collapse" data-parent="#accordion21" class="netcode collapsed" href="#collapseTwoOne">.Net</a>
                                                </h4>
                                                <div id="collapseTwoOne" class="panel-collapse collapse accordion-submenu">
                                                    <div class="panel-body">
                                                        <h4 class="panel-title"><a href="#menu_creditcardsale" class="menuopt">Credit Card Sale</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_achsale" class="menuopt">ACH Sale</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_refundpayment" class="menuopt">Refund Payment</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_addacustomer" class="menuopt">Add a Customer</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_chargeacustomer" class="menuopt">Charge a Customer</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_createarecurringcharge" class="menuopt">Create a Recurring Charge</a></h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <h4 class="panel-title">
                                                    <a data-toggle="collapse" class="phpcode collapsed" data-parent="#accordion21" href="#collapseTwoTwo">PHP</a>
                                                </h4>
                                                <div id="collapseTwoTwo" class="panel-collapse collapse accordion-submenu">
                                                    <div class="panel-body">
                                                        <h4 class="panel-title"><a href="#menu_creditcardsale" class="menuopt">Credit Card Sale</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_achsale" class="menuopt">ACH Sale</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_refundpayment" class="menuopt">Refund Payment</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_addacustomer" class="menuopt">Add a Customer</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_chargeacustomer" class="menuopt">Charge a Customer</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_createarecurringcharge" class="menuopt">Create a Recurring Charge</a></h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel ">
                                                <h4 class="panel-title">
                                                    <a data-toggle="collapse" data-parent="#accordion21" class="python collapsed" href="#collapseTwoele">Python</a>
                                                </h4>
                                                <div id="collapseTwoele" class="panel-collapse collapse accordion-submenu">
                                                    <div class="panel-body">
                                                        <h4 class="panel-title"><a href="#menu_creditcardsale" class="menuopt">Credit Card Sale</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_achsale" class="menuopt">ACH Sale</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_refundpayment" class="menuopt">Refund Payment</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_addacustomer" class="menuopt">Add a Customer</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_chargeacustomer" class="menuopt">Charge a Customer</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_createarecurringcharge" class="menuopt">Create a Recurring Charge</a></h4>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="panel">
                                <div class="panel-heading">
                                    <h4 class="panel-title">
                                        <a data-toggle="collapse" id="tokenizationHeader" data-parent="#accordion1" href="#collapseTwofive" class="collapsed">Tokenization</a>
                                    </h4>
                                </div>
                                <!--PXP-7686:Api Changes by Sanidhya Kumar:Start-->
                                <div id="collapseTwofive" class="panel-collapse collapse">
                                    <div class="panel-body">
                                        <ul class="over-padd left-padd">
                                            <li><a href="#menu_Tokenization" class="menuopt">When should I use a token?</a></li>
                                        </ul>
                                        <div class="panel-group" id="accordion31">
                                            <div class="panel">
                                                <h4 class="panel-title">
                                                    <a data-toggle="collapse" class="collapsed" id="meritusJSHeader" data-parent="#accordion31" href="#collapseThreeOne">Meritus.js
                                                    </a>
                                                </h4>
                                                <div id="collapseThreeOne" class="panel-collapse collapse left-padd">
                                                    <div class="panel-body subchild-margin">
                                                        <div class="panel-body">
                                                            <ul class="over-padd">
                                                                <li><a href="#menu_meritusjsCode" class="menuopt">Client Side</a></li>
                                                            </ul>
                                                            <div class="panel-group" id="accordion311">
                                                                <div class="panel">
                                                                    <h4 class="panel-title">
                                                                        <a data-toggle="collapse" class="collapsed server-sample-code" data-parent="#accordion311" href="#collapseThreeOneOne">Server Side
                                                                        </a>
                                                                    </h4>
                                                                    <div id="collapseThreeOneOne" class="panel-collapse collapse accordion-submenu">
                                                                        <div class="panel-body pxp-code-margin">
                                                                            <h4 class="panel-title"><a href="#menu_serverTestCode" class="charp-sample menuopt">.Net</a></h4>
                                                                            <h4 class="panel-title"><a href="#menu_serverTestCode" class="python-sample menuopt">Python</a></h4>
                                                                            <h4 class="panel-title"><a href="#menu_serverTestCode" class="php-sample menuopt">PHP</a></h4>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <h4 class="panel-title">
                                                    <a data-toggle="collapse" class="collapsed" id="paysafeJSHeader" data-parent="#accordion31" href="#collapseThreeTwo">PaysafePXP.js
                                                    </a>
                                                </h4>
                                                <div id="collapseThreeTwo" class="panel-collapse collapse left-padd">
                                                    <div class="panel-body pxp-margin">
                                                        <ul class="over-padd">
                                                            <li><a href="#menu_paysafePXPjsCode" class="menuopt">Client Side</a></li>
                                                        </ul>
                                                        <div class="panel-group" id="accordion312">
                                                            <div class="panel">
                                                                <h4 class="panel-title">
                                                                    <a data-toggle="collapse" class="collapsed server-sample-code" data-parent="#accordion312" href="#collapseThreeOneTwo">Server Side
                                                                    </a>
                                                                </h4>
                                                                <div id="collapseThreeOneTwo" class="panel-collapse collapse accordion-submenu">
                                                                    <div class="panel-body pxp-code-margin">

                                                                        <h4 class="panel-title"><a href="#menu_serverTestCode" class="charp-sample menuopt">.Net</a></h4>
                                                                        <h4 class="panel-title"><a href="#menu_serverTestCode" class="python-sample menuopt">Python</a></h4>
                                                                        <h4 class="panel-title"><a href="#menu_serverTestCode" class="php-sample menuopt">PHP</a></h4>

                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <!--PXP-7686:Api Changes by Sanidhya Kumar:End-->
                            </div>
                            <div class="panel">
                                <div class="panel-heading">
                                    <h4 class="panel-title">
                                        <a data-toggle="collapse" id="gatewayapiheader" data-parent="#accordion1" href="#collapseTwosix" class="collapsed">Gateway API Reference </a>
                                    </h4>
                                </div>
                                <div id="collapseTwosix" class="panel-collapse collapse">
                                    <div class="panel-body">
                                        <ul class="over-padd left-padd">
                                            <li><a href="#menu_introduction" class="menuopt">Introduction</a></li>
                                        </ul>
                                        <div class="panel-group" id="accordion32">
                                            <div class="panel">
                                                <h4 class="panel-title">
                                                    <a class="collapsed" data-toggle="collapse" data-parent="#accordion32" href="#collapseOneGateway" aria-expanded="false" aria-controls="collapseOne">Gateway Interface</a>
                                                </h4>
                                                <div id="collapseOneGateway" class="panel-collapse collapse accordion-submenu">
                                                    <div class="panel-body">
                                                        <h4 class="panel-title"><a href="#menu_testtransactioninformation" class="menuopt">Test Transaction Info</a></h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" id="headingTwo">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" data-toggle="collapse" data-parent="#accordion32" href="#collapseTwoGateway" aria-expanded="false" aria-controls="collapseTwo">Token Methods</a>
                                                    </h4>
                                                </div>
                                                <div id="collapseTwoGateway" class="panel-collapse collapse accordion-submenu" aria-labelledby="headingTwo">
                                                    <div class="panel-body">
                                                        <h4 class="panel-title"><a href="#menu_tokencreditcard" class="menuopt">Credit Card Transactions</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_tokenach" class="menuopt">ACH Transactions</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_tokenhostedpayment" class="menuopt">Hosted Payment</a></h4>
                                                        <h4 class="panel-title"><a href="#menu_tokenhostedcustomer" class="menuopt">Customer Hosted</a></h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" role="tab" id="headingThree">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" data-toggle="collapse" data-parent="#accordion32" href="#collapseThree" aria-expanded="false" aria-controls="collapseThree">Credit Card Method</a>
                                                    </h4>
                                                </div>
                                                <div id="collapseThree" class="panel-collapse collapse accordion-submenu" role="tabpanel" aria-labelledby="headingThree">
                                                    <div class="panel-body">

                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardAuthorization" class="menuopt">CreditCardAuthorization</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardCapture" class="menuopt">CreditCardCapture</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardCharge" class="menuopt">CreditCardCharge</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardCredit" class="menuopt">CreditCardCredit</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardVoid" class="menuopt">CreditCardVoid</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardCreditReversal" class="menuopt">CreditCardCreditReversal</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardAdjust" class="menuopt">CreditCardAdjust</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardCaptureOnly" class="menuopt">CreditCardCaptureOnly</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardCreditBlind" class="menuopt">CreditCardCreditBlind</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardCloseBatch" class="menuopt">CreditCardCloseBatch</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_AddCustomerCCCharge" class="menuopt">AddCustomerCCCharge</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardHosted" class="menuopt">CreditCardHosted</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardReBill" class="menuopt">CreditCardReBill</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardRecurringCharge" class="menuopt">CreditCardRecurringCharge</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CreditCardRecurringUpdate" class="menuopt">CreditCardRecurringUpdate</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_GetCreditCardTransaction" class="menuopt">GetCreditCardTransaction</a>
                                                        </h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" role="tab" id="headingfour">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" data-toggle="collapse" data-parent="#accordion32" href="#collapsefour" aria-expanded="false" aria-controls="collapsefour">Credit Card Batch File Upload</a>
                                                    </h4>
                                                </div>
                                                <div id="collapsefour" class="panel-collapse collapse accordion-submenu" role="tabpanel" aria-labelledby="headingfour">
                                                    <div class="panel-body">
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CCBatchUpload" class="menuopt">Credit Card Batch File Upload</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ccbatchfile" class="menuopt">Batch File</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ccresponsefile" class="menuopt">Response File Format</a>
                                                        </h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" role="tab" id="headingfive">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" id="section5" data-toggle="collapse" data-parent="#accordion32" href="#collapsefive" aria-expanded="false" aria-controls="collapsefive">ACH Integration Methods</a>
                                                    </h4>
                                                </div>
                                                <div id="collapsefive" class="panel-collapse collapse accordion-submenu" role="tabpanel" aria-labelledby="headingfive">
                                                    <div class="panel-body">

                                                        <h4 class="panel-title">
                                                            <a href="#menu_ACHDebit" class="menuopt">ACHDebit</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ACHCredit" class="menuopt">ACHCredit</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ACHRefund" class="menuopt">ACHRefund</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ACHVoid" class="menuopt">ACHVoid</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_AddCustomerACHDebit" class="menuopt">AddCustomerACHDebit</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_AddCustomerACHCredit" class="menuopt">AddCustomerACHCredit</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_GetAchTransaction" class="menuopt">GetAchTransaction</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ACHRecurringDebitInsert" class="menuopt">ACHRecurringDebitInsert</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ACHRecurringDebitUpdate" class="menuopt">ACHRecurringDebitUpdate</a>
                                                        </h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" role="tab" id="headingsix">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" id="section6" data-toggle="collapse" data-parent="#accordion32" href="#collapsesix" aria-expanded="false" aria-controls="collapsesix">ACH Batch File Upload Interface</a>
                                                    </h4>
                                                </div>
                                                <div id="collapsesix" class="panel-collapse collapse accordion-submenu" role="tabpanel" aria-labelledby="headingsix">
                                                    <div class="panel-body">

                                                        <h4 class="panel-title">
                                                            <a href="#menu_BatchFileTAB" class="menuopt">Batch File</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_BatchFileNACHA" class="menuopt">Batch File - NACHA Format</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ACHResponseFileFormat" class="menuopt">Response Format</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_ACHReturnFileFormat" class="menuopt">Return File Format</a>
                                                        </h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" role="tab" id="headingseven">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" data-toggle="collapse" data-parent="#accordion32" href="#collapseseven" aria-expanded="false" aria-controls="collapseseven">Customer Vault</a>
                                                    </h4>

                                                </div>
                                                <div id="collapseseven" class="panel-collapse collapse accordion-submenu" role="tabpanel" aria-labelledby="headingseven">
                                                    <div class="panel-body">

                                                        <h4 class="panel-title">
                                                            <a href="#menu_AddCustomer" class="menuopt">AddCustomer</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_UpdateCustomer" class="menuopt">UpdateCustomer</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_GetCustomer" class="menuopt">GetCustomer</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CustomerHosted" class="menuopt">CustomerHosted</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_CardNumberHosted" class="menuopt">CardNumberHosted</a>
                                                        </h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color accordion-submenu" role="tab" id="headingACH">
                                                    <h4 class="panel-title">
                                                        <a href="#menu_achfrequentlyaskedquestions" class="menuopt">ACH FAQ</a>
                                                    </h4>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" role="tab" id="heading8">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" data-toggle="collapse" data-parent="#accordion32" href="#collapse8" aria-expanded="false" aria-controls="collapseeight">Sample Code</a>
                                                    </h4>
                                                </div>
                                                <div id="collapse8" class="panel-collapse collapse accordion-submenu" role="tabpanel" aria-labelledby="heading8">
                                                    <div class="panel-body">
                                                        <h4 class="panel-title">
                                                            <a href="#menu_csharp" class="menuopt">C#</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_classicasp" class="menuopt">Classic ASP</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_phpsample" class="menuopt">PHP Sample</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_creditcardhosted" class="menuopt">CreditCardHosted() Sample</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_gettokencsharp" class="menuopt">CreditCardCharge w/ Token</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_gettokencsharphosted" class="menuopt">CreditCardHosted w/ Token</a>
                                                        </h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" role="tab" id="heading9">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" data-toggle="collapse" data-parent="#accordion32" href="#collapsenine" aria-expanded="false" aria-controls="collapsenine">Appendix</a>
                                                    </h4>
                                                </div>
                                                <div id="collapsenine" class="panel-collapse collapse accordion-submenu" role="tabpanel" aria-labelledby="heading9">
                                                    <div class="panel-body">

                                                        <h4 class="panel-title">
                                                            <a href="#menu_appendix_a" class="menuopt">A. CC Response StatusID </a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_appendix_b" class="menuopt">B. CVV2 Response Code </a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_appendix_c" class="menuopt">C. AVS Response Code </a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_appendix_d" class="menuopt">D. CC Response Codes </a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_appendix_e" class="menuopt">E. ACH Response Status </a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_appendix_f" class="menuopt">F. TransType</a>
                                                        </h4>
                                                        <h4 class="panel-title">
                                                            <a href="#menu_appendix_g" class="menuopt">G. TransactionStatusID</a>
                                                        </h4>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="panel">
                                                <div class="panel-heading text-color" role="tab" id="heading10">
                                                    <h4 class="panel-title">
                                                        <a class="collapsed" data-toggle="collapse" data-parent="#accordion32" href="#collapseten" aria-expanded="false" aria-controls="collapsenine">COF Instruction</a>
                                                    </h4>
                                                </div>
                                                <div id="collapseten" class="panel-collapse collapse accordion-submenu" role="tabpanel" aria-labelledby="heading10">
                                                    <div class="panel-body">
                                                        <h4 class="panel-title">
                                                            <a href="#menu_cof_credential_file" class="menuopt">Credential on File Information</a>
                                                        </h4>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            </div>
                        </div>                               
                </td>
                <td class="flex-col">
                    <div id="globalapi" style="width: 950px" data-target="#fixedmenu" data-spy="scroll">
                        <div class="firstpad">
                            <div id="Div2">
                                <div id="not_found" class="display_none">
                                    <div class="bigspace"></div>
                                    <h1>Page not found</h1>
                                </div>
                                <div id="menu_overview" class="display_content">
                                    <div class="bigspace"></div>
                                    <h1>Getting Started</h1>
                                    <h2>Overview</h2>
                                    <p>
                                        This document provides technical specifications for processing financial transactions through Paysafe PaymentXP gateway. We have written this specifically for web designers and professionals who design, implement and support the intended systems. We use HTTPS POST to transmit and receive data.   
                                    </p>
                                    <p>
                                        Please explore our payment gateway through our demonstration account with given test credentials.
                                    </p>
                                </div>
                                <div id="menu_testinformation" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>Test Information</h2>
                                    <p>
                                        To verify your transactions processed successfully, log on to the Payment XP gateway at www.paymentxp.com. The credentials are below.
                                    </p>
                                    <table class="mGrid">
                                        <tr>
                                            <th>Field</th>
                                            <th>Pre-production</th>
                                            <th>Production + Test Mode</th>
                                        </tr>
                                        <tr>
                                            <td>URL</td>
                                            <td>https://preprod.paymentxp.com</td>
                                            <td>https://paymentxp.com</td>
                                        </tr>
                                        <tr>
                                            <td>Username</td>
                                            <td>Contact Paysafe for testing credentials</td>
                                            <td>PXP User (VAR Sheet)</td>
                                        </tr>
                                        <tr>
                                            <td>Password</td>
                                            <td>Contact Paysafe for testing credentials</td>
                                            <td>PXP Password (VAR Sheet)</td>
                                        </tr>
                                    </table>
                                    <br />
                                    <p><strong>Disclaimer: </strong>If you process live activity with the gateway mode to ‘test’, everything will appear as normal however, none of the activity will be sent to the processor. Please be sure mode is updated to ‘LIVE’ when ready.</p>
                                    <p><strong>Notes: </strong>Activity will NOT reach the processor(s) in test mode or pre-production environments. Some functionality may be limited such as, but not limited to, credit transactions, real-time processor responses, etc.</p>
                                    <br />
                                    <p>Test values can be used with the pre-production demo account OR the merchant’s account in test mode.</p>
                                    <ul>
                                        <li>In test mode, transaction amounts at or over $1.00 to trigger an approved transaction response code</li>
                                        <li>In test mode, transaction amounts under $1.00 to trigger a declined transaction response code</li>
                                    </ul>
                                    <br />
                                    <p>Test transactions can be submitted with the following information:</p>
                                    <table class="mGrid">
                                        <tr>
                                            <th>Card Type</th>
                                            <th>Details</th>
                                            <th>Additional Details</th>
                                        </tr>
                                        <tr>
                                            <td>Merchant ID</td>
                                            <td>
                                                Pre-Prod ID: Contact Paysafe for testing credentials
                                                <br />
                                                Prod ID: merchant provided (VAR)
                                            </td>
                                            <td>
                                                If using Prod, Use Prod Credentials & change gateway settings
                                                <br /><br />
                                                PXP Logon > Settings > Gateway Options > General > Edit > Mode = Test > Save
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Merchant Key</td>
                                            <td>
                                                Pre-Prod: Please contact Paysafe for testing credentials
                                                <br />
                                                Pre-Prod: merchant provided (VAR)
                                            </td>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>Hosted Payment Key</td>
                                            <td>
                                                Pre-Prod: Please contact Paysafe for testing credentials
                                                <br />
                                                Pre-Prod: merchant provided (VAR)
                                            </td>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>Visa</td>
                                            <td>
                                                Card Number: 4111111111111111
                                                <br />
                                                4111  1111  1111  1111
                                            </td>
                                            <td>
                                                CVV: Any 3 numerical digits
                                                <br />
                                                EXP: YY that is not expired
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>MasterCard</td>
                                            <td>
                                                Card Number: 5431111111111111
                                                <br />
                                                5431  1111  1111  1111
                                            </td>
                                            <td>
                                                CVV: Any 3 numerical digits
                                                <br />
                                                EXP: YY that is not expired
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Discover</td>
                                            <td>
                                                Card Number: 6011601160116611
                                                <br />
                                                6011  6011  6011  6611
                                            </td>
                                            <td>
                                                CVV: Any 3 numerical digits
                                                <br />
                                                EXP: YY that is not expired
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>American Express</td>
                                            <td>
                                                Card Number: 341111111111111
                                                <br />
                                                3411  1111  1111 111
                                            </td>
                                            <td>
                                                CVV: Any 4 numerical digits
                                                <br />
                                                EXP: MMYY beyond today’s date
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Bank Routing Number*
                                                <br />
                                                <i>You may use the routing number provided here
                                                or any other valid routing number</i>
                                            </td>
                                            <td>325070760</td>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>ACH Account Number</td>
                                            <td>1234567890</td>
                                            <td></td>
                                        </tr>
                                    </table>
                                    <br />
                                    <h3>How to settle a Transaction to Test Refunds</h3>
                                    <ol type="1">
                                        <li>Login into paymentxp.com</li>
                                        <li>Click on Reports>Transaction Detail</li>
                                        <li>Locate the transaction you would like to settle in order to test a refund</li>
                                        <li>Click on the Transaction ID number</li>
                                        <li>Click the Settle button</li>
                                        <li>Proceed with refund request</li>
                                    </ol>
                                </div>
                            </div>
                            <div id="Div3">
                                <div id="menu_creditcardsale" class="display_none">
                                    <div class="bigspace"></div>
                                    <h1>Create a Sale</h1>
                                    <p>
                                        A sale can be created in many ways: either by charging a credit card, or debiting from an account using the ACH System.
                                    </p>
                                    <h2>Credit Card Sale</h2>
                                    <p>
                                        This operation will charge the credit card. This method performs both authorization and capture into one operation.
                                    </p>
                                    <uc1:wucSample_CreditCardSale ID="wucSample_CreditCardSale2" runat="server" />
                                    <p>
                                        Related Functions:
                                    </p>
                                    <ul>
                                        <li><a href="#menu_CreditCardAuthorization" class="menuopt">CreditCardAuthorization</a></li>
                                        <li><a href="#menu_CreditCardCapture" class="menuopt">CreditCardCapture</a></li>
                                        <li><a href="#menu_CreditCardCredit" class="menuopt">CreditCardCredit</a></li>
                                        <li><a href="#menu_CreditCardVoid" class="menuopt">CreditCardVoid</a></li>
                                        <li><a href="#menu_CreditCardCreditReversal" class="menuopt">CreditCardCreditReversal</a></li>
                                        <li><a href="#menu_CreditCardAdjust" class="menuopt">CreditCardAdjust</a></li>
                                        <li><a href="#menu_CreditCardCaptureOnly" class="menuopt">CreditCardCaptureOnly</a></li>
                                        <li><a href="#menu_CreditCardCreditBlind" class="menuopt">CreditCardCreditBlind</a></li>
                                        <li><a href="#menu_CreditCardCloseBatch" class="menuopt">CreditCardCloseBatch</a></li>
                                        <li><a href="#menu_AddCustomerCCCharge" class="menuopt">AddCustomerCCCharge</a></li>
                                        <li><a href="#menu_CreditCardHosted" class="menuopt">CreditCardHosted</a></li>
                                        <li><a href="#menu_CreditCardReBill" class="menuopt">CreditCardReBill</a></li>
                                        <li><a href="#menu_CreditCardRecurringCharge" class="menuopt">CreditCardRecurringCharge</a></li>
                                        <li><a href="#menu_GetCreditCardTransaction" class="menuopt">GetCreditCardTransaction</a></li>
                                    </ul>
                                </div>
                                <div id="menu_achsale" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>ACH Sale</h2>
                                    <uc2:wucSample_ACHSale ID="wucSample_ACHSale2" runat="server" />
                                    <p>
                                        Related Functions:
                                    </p>
                                    <ul>
                                        <li><a href="#menu_ACHCredit" class="menuopt">ACHCredit</a></li>
                                        <li><a href="#menu_ACHRefund" class="menuopt">ACHRefund</a></li>
                                        <li><a href="#menu_ACHVoid" class="menuopt">ACHVoid</a></li>
                                        <li><a href="#menu_AddCustomerACHDebit" class="menuopt">AddCustomerACHDebit</a></li>
                                        <li><a href="#menu_AddCustomerACHCredit" class="menuopt">AddCustomerACHCredit</a></li>
                                        <li><a href="#menu_GetAchTransaction" class="menuopt">GetAchTransaction</a></li>
                                    </ul>
                                </div>
                                <div id="menu_refundpayment" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>Refund Payment</h2>
                                    <p>
                                        You can refund the entire amount of the original transaction, or a partial amount.
                                    </p>
                                    <uc3:wucSample_Refund ID="wucSample_Refund2" runat="server" />
                                    <p>
                                        Related Functions:
                                    </p>
                                    <ul>
                                        <li><a href="#menu_CreditCardCredit" class="menuopt">CreditCardCredit</a></li>
                                        <li><a href="#menu_CreditCardVoid" class="menuopt">CreditCardVoid</a></li>
                                        <li><a href="#menu_ACHCredit" class="menuopt">ACHCredit</a></li>
                                        <li><a href="#menu_ACHVoid" class="menuopt">ACHVoid</a></li>
                                        <li><a href="#menu_ACHRefund" class="menuopt">ACHRefund</a></li>
                                    </ul>
                                </div>
                                <div id="menu_addacustomer" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>Add a new Customer</h2>
                                    <p>Creates a new customer in the Customer Vault. </p>
                                    <uc7:wucSample_CustomerAdd ID="wucSample_CustomerAdd2" runat="server" />
                                    <p>Related Functions:</p>
                                    <ul>
                                        <li><a href="#menu_AddCustomerCCCharge" class="menuopt">AddCustomerCCCharge</a></li>
                                        <li><a href="#menu_AddCustomerACHDebit" class="menuopt">AddCustomerACHDebit</a></li>
                                        <li><a href="#menu_AddCustomerACHCredit" class="menuopt">AddCustomerACHCredit</a></li>
                                        <li><a href="#menu_UpdateCustomer" class="menuopt">UpdateCustomer</a></li>
                                        <li><a href="#menu_GetCustomer" class="menuopt">GetCustomer</a></li>
                                        <li><a href="#menu_CustomerHosted" class="menuopt">CustomerHosted</a></li>
                                    </ul>
                                </div>
                                <div id="menu_chargeacustomer" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>Charge a Customer</h2>
                                    <p>Create transactions from saved customers stored in the Customer Vault.</p>
                                    <uc8:wucSample_CustomerCharge ID="wucSample_CustomerCharge2" runat="server" />
                                </div>
                                <div id="menu_createarecurringcharge" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>Create a Recurring Charge</h2>
                                    <p>Create recurring transactions</p>
                                    <uc9:wucSample_Recurring ID="wucSample_Recurring2" runat="server" />
                                </div>
                            </div>
                            <div id="Div4">
                                <div id="menu_Tokenization" class="display_none">
                                    <div class="bigspace"></div>
                                    <h1>Tokenization</h1>
                                    <h2>When should I use a token?</h2>
                                    <p>You should use a token whenever you want to process a transaction, but don't want to handle the sensitive data on your servers.</p>
                                    <p>You'll want to use a Token for all transactions if you want to remove yourself from PCI Scope.</p>
                                </div>
                                <div id="menu_meritusjs" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>Meritus.js</h2>
                                    <p>
                                        <asp:HyperLink runat="server" ID="meritusJS">Meritus.js</asp:HyperLink>
                                        is the jQuery library that sends the sensitive information to Paysafe, and returns back a single use Token for processing.
                                    </p>
                                    <p>
                                        <b style="color: red;">NOTE: The token will expire in 20 minutes after initialization.</b>
                                    </p>
                                    <div class="yellow-box">
                                        <div class="yellow-box-icon">
                                            <i class="fa fa-check-circle-o" aria-hidden="true"></i>
                                        </div>
                                        <div class="yellow-content">
                                            <p>Meritus.js is no longer supported by Paysafe. Although it is still functional, we recommend all new and existing customers use our PaysafePXP.js product.</p>
                                        </div>
                                    </div>
                                </div>
                                <!--PXP-7686:Api Changes by Sanidhya Kumar:Start-->
                                <div id="menu_paysafePXPjs" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>PaysafePXP.js</h2>
                                    <p>
                                        <asp:HyperLink runat="server" ID="paysafePXPjs">PaysafePXP.js</asp:HyperLink>
                                        is the jQuery library that sends the sensitive information to Paysafe, and returns back a single use Token for processing.
                                    </p>
                                    <p>
                                        <b style="color: red;">NOTE: The token will expire in 20 minutes after initialization.</b>
                                    </p>
                                </div>
                                <div id="menu_meritusjsCode" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>Credit Card Tokens</h2>
                                    <p>
                                        Processing a Credit Card transaction with tokens requires the following steps:
                                    </p>
                                    <p>
                                        Step 1) Collect sensitive information and use <b>Meritus.js</b> to convert that information into a Token (client side)
                                    </p>
                                    <uc5:wucSample_TokenFront ID="wucSample_TokenFront2" runat="server" />
                                </div>
                                <div id="menu_paysafePXPjsCode" class="display_none">
                                    <div class="bigspace"></div>
                                    <h2>Credit Card Tokens</h2>
                                    <p>
                                        Processing a Credit Card transaction with tokens requires the following steps:
                                    </p>
                                    <p>
                                        Step 1) Collect sensitive information and use <b>PaysafePXP.js</b> to convert that information into a Token (client side)
                                    </p>
                                    <uc11:wucSample_Paysafe_TokenFront ID="wucSample_Paysafe_TokenFrontPaysafePXP" runat="server" />
                                </div>
                                <div id="menu_serverTestCode" class="display_none">
                                    <div class="bigspace"></div>
                                    <p>
                                        Step 2) Use that token to process the transaction (server side)
                                    </p>
                                    <uc6:wucSample_TokenBack ID="wucSample_TokenBack2" runat="server" />
                                    <!--PXP-7686:Api Changes by Sanidhya Kumar:End-->
                                    <p>Related Functions:</p>
                                    <ul>
                                        <li><a href="#menu_ACHDebit" class="menuopt">ACH Transactions</a></li>
                                        <li><a href="#menu_CreditCardHosted" class="menuopt">Hosted Payment</a></li>
                                        <li><a href="#menu_CustomerHosted" class="menuopt">Customer Hosted</a></li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                        <uc15:wucGatewayApi ID="wucGatewayApi" runat="server" />
                        <uc16:wucCOFInstruction ID="wucCOFInstruction" runat="server" />
                    </div>
                </td>
            </tr>
        </table>
    </form>
    <%--PXP-12078 Start by Sanidhya Kumar--%>
    <script src="../js/jquery-3.7.1.min.js" type="text/javascript"></script>
    <script src="../js/jquery-migrate-3.4.0.min.js" type="text/javascript"></script>
    <%--PXP-12078 End by Sanidhya Kumar--%>
    <script src="../js/bootstrap.min.3.3.7.js" type="text/javascript"></script>
    <script type='text/javascript' src="../js/jquery.cookie.js"></script>
    <script type="text/javascript">
        //DM-4189 alamadrid
        $(function () {
            loadPath();
        });
        //End DM-4189 alamadrid
        $("#fixedmenu").css('top', $(".header").height() + 18);
        $(window).resize(function () {
            $("#fixedmenu").css('top', $(".header").height() + 18);
        });
        $(".phpcode").on("click",function () {
            window.location.hash = "menu_creditcardsale";
            $(".exphp").css("display", "block");
            $(".exdotnet").css("display", "none");
            $(".expython").css("display", "none");
        });
        $(".python").on("click",function () {
            window.location.hash = "menu_creditcardsale";
            $(".exphp").css("display", "none");
            $(".exdotnet").css("display", "none");
            $(".expython").css("display", "block");
        });

        $(".netcode").on("click",function () {
            window.location.hash = "menu_creditcardsale";
            $(".exphp").css("display", "none");
            $(".exdotnet").css("display", "block");
            $(".expython").css("display", "none");
        });
        $("#tokenizationHeader").on("click",function () {
            window.location.hash = "menu_Tokenization";
        });
        $("#section1").on("click",function () {
            window.location.hash = "menu_overview";
        });
        //PXP-7686:Api Changes by Sanidhya Kumar:Start

        $(".server-sample-code").on("click",function () {
            window.location.hash = "menu_serverTestCode";
            $(".dotnetsample").css("display", "block");
            $(".pythonsample").css("display", "none");
            $(".phpsample").css("display", "none");
        });
        $(".charp-sample").on("click",function () {
            $(".dotnetsample").css("display", "block");
            $(".pythonsample").css("display", "none");
            $(".phpsample").css("display", "none");
        });
        $(".python-sample").on("click",function () {
            $(".dotnetsample").css("display", "none");
            $(".pythonsample").css("display", "block");
            $(".phpsample").css("display", "none");
        });
        $(".php-sample").on("click",function () {
            $(".dotnetsample").css("display", "none");
            $(".pythonsample").css("display", "none");
            $(".phpsample").css("display", "block");
        });
        //PXP-7686:Api Changes by Sanidhya Kumar:End
        $("#section5").on("click",function () {
            window.location.hash = "menu_achintegrationmethods";
            display("#menu_achintegrationmethods");
        });
        $("#section6").on("click",function () {
            window.location.hash = "menu_ACHBatchUpload";
            display("#menu_ACHBatchUpload");
        });
        //DM-4189 alamadrid
        $(".menuopt").on("click",function () {
            var href = $(this).attr('href');
            display(href);
        });

        $("#meritusJSHeader").on("click",function () {
            window.location.hash = "menu_meritusjs";
            display("#menu_meritusjs");
        });

        $("#paysafeJSHeader").on("click",function () {
            window.location.hash = "menu_paysafePXPjs";
            display("#menu_paysafePXPjs");
        });

        $(window).bind('hashchange', function () {
            loadPath();
        });

        function loadPath() {
            var href = $(location).attr('href');
            var i = href.search("#")
            var id;
            if (i != -1) {
                id = href.substring(i);
            }
            else {
                id = "#menu_overview";
            }
            display(id);
        }

        function display(href) {
        jQuery.fn.exists = function(){return this.length>0;}

        if (!$(href).exists()) {
            href = "#not_found"
        }
            $(".display_content").addClass("display_none");
            $(".display_none").removeClass("display_content");
            $(href).removeClass("display_none");
            $(href).addClass("display_content");
        }
        //End DM-4189 alamadrid

        var leftInit = $(".scroll_fixed").offset().left;
        var top = $('.scroll_fixed').offset().top - parseFloat($('.scroll_fixed').css('margin-top').replace(/auto/, 0));
        $(window).scroll(function (event) {
            var x = 0 - $(this).scrollLeft();
            var y = $(this).scrollTop();

            // whether that's below the form
            if (y >= top) {
                // if so, ad the fixed class
                $('.scroll_fixed').addClass('fixed');
            } else {
                // otherwise remove it
                $('.scroll_fixed').removeClass('fixed');
            }

            $(".scroll_fixed").offset({
                left: (x + leftInit)
            });
        });
    </script>
</body>
</html>
<!--PXP-7539:API Documentation Rebranding Sanidhya Kumar:End-->
