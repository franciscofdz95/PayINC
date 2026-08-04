<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucGatewayApi.ascx.cs" Inherits="pxp.FormPanels.api.wucGatewayApi" %>

<%@ Register Src="~/FormPanels/api/wucWebhostSection.ascx" TagName="wucWebhostSection" TagPrefix="uc1" %>

<div class="firstpad">
    <div id="menu_introduction" class="display_none">
        <div class="bigspace"></div>
        <h1>Introduction</h1>
        <p>
            This document provides technical specifications for processing financial transactions through Paysafe PaymentXP Gateway Host by interfacing with the Gateway API.
        </p>
        <p>
            The audiences of this document are for business analysts and software programmers who design, implement, and support the intended system.
        </p>

        <div class="bigspace"></div>
        <h1>Gateway API</h1>
        <p>
            Gateway API is a server side application that provides a direct link to the Paysafe PaymentXP Gateway Host. All communications between the client machines and the Gateway API takes place over a Hypertext Transfer Protocol (HTTP) over a 128-bit Secure Socket Layer (HTTPS) on the Internet. Any device or platform with the ability to originate an HTTPS connection can perform financial transactions through the Gateway API.
        </p>
        <p>
            The request is constructed using name/value pairs as defined per transaction type. The response received would also be in name/value pairs as defined per transaction type.
        </p>
    </div>
    <div id="menu_testtransactioninformation" class="display_none">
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
                <td>Pre-Prod ID: Contact Paysafe for testing credentials
                                                <br />
                    Prod ID: merchant provided (VAR)
                </td>
                <td>If using Prod, Use Prod Credentials & change gateway settings
                                                <br /><br />
                    PXP Logon > Settings > Gateway Options > General > Edit > Mode = Test > Save
                </td>
            </tr>
            <tr>
                <td>Merchant Key</td>
                <td>Pre-Prod: Please contact Paysafe for testing credentials
                                                <br />
                    Pre-Prod: merchant provided (VAR)
                </td>
                <td></td>
            </tr>
            <tr>
                <td>Hosted Payment Key</td>
                <td>Pre-Prod: Please contact Paysafe for testing credentials
                                                <br />
                    Pre-Prod: merchant provided (VAR)
                </td>
                <td></td>
            </tr>
            <tr>
                <td>Visa</td>
                <td>Card Number: 4111111111111111
                                                <br />
                    4111  1111  1111  1111
                </td>
                <td>CVV: Any 3 numerical digits
                                                <br />
                    EXP: YY that is not expired
                </td>
            </tr>
            <tr>
                <td>MasterCard</td>
                <td>Card Number: 5431111111111111
                                                <br />
                    5431  1111  1111  1111
                </td>
                <td>CVV: Any 3 numerical digits
                                                <br />
                    EXP: YY that is not expired
                </td>
            </tr>
            <tr>
                <td>Discover</td>
                <td>Card Number: 6011601160116611
                                                <br />
                    6011  6011  6011  6611
                </td>
                <td>CVV: Any 3 numerical digits
                                                <br />
                    EXP: YY that is not expired
                </td>
            </tr>
            <tr>
                <td>American Express</td>
                <td>Card Number: 341111111111111
                                                <br />
                    3411  1111  1111 111
                </td>
                <td>CVV: Any 4 numerical digits
                                                <br />
                    EXP: MMYY beyond today’s date
                </td>
            </tr>
            <tr>
                <td>Bank Routing Number*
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
    <div id="menu_tokenmethods" class="display_none">
        <div class="bigspace"></div>

    </div>
    <div id="menu_tokencreditcard" class="display_none">
        <div class="bigspace"></div>
        <h1>Token Methods</h1>
        <h2>Credit Card Transactions</h2>
        <p>
            <b style="color: red;">NOTE: The token will expire in 20 minutes after initialization.</b>
        </p>
        <uc1:wucWebhostSection ID="wucApiGetTokenCC" runat="server" />
    </div>
    <div id="menu_tokenach" class="display_none">
        <div class="bigspace"></div>
        <h2>ACH Transactions</h2>
        <p>
            <b style="color: red;">NOTE: The token will expire in 20 minutes after initialization.</b>
        </p>
        <uc1:wucWebhostSection ID="wucApiGetTokenACH" runat="server" />
    </div>
    <div id="menu_tokenhostedpayment" class="display_none">
        <div class="bigspace"></div>
        <h2>Hosted Payment</h2>

        <p>
            <b style="color: red;">NOTE: The token will expire in 20 minutes after initialization.</b>
        </p>
        <uc1:wucWebhostSection ID="wucApiGetTokenPaymentHosted" runat="server" />
    </div>
    <div id="menu_tokenhostedcustomer" class="display_none">
        <div class="bigspace"></div>
        <h2>Customer Hosted</h2>

        <p>
            <b style="color: red;">NOTE: The token will expire in 20 minutes after initialization.</b>
        </p>
        <uc1:wucWebhostSection ID="wucApiGetTokenCusomerHosted" runat="server" />
    </div>
    <div id="menu_creditcardintegrationmethods" class="display_none">
        <div class="bigspace"></div>
        <h2>Credit Card Methods</h2>
    </div>
    <div id="menu_CreditCardAuthorization" class="display_none">
        <div class="bigspace"></div>
        <h1>Credit Card Methods</h1>
        <h2>CreditCardAuthorization</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardAuthorization" runat="server" />
    </div>
    <div id="menu_CreditCardCapture" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardCapture</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardCapture" runat="server" />
    </div>
    <div id="menu_CreditCardCharge" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardCharge</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardCharge" runat="server" />
    </div>
    <div id="menu_CreditCardCredit" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardCredit</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardCredit" runat="server" />
    </div>
    <div id="menu_CreditCardVoid" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardVoid</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardVoid" runat="server" />
    </div>
    <div id="menu_CreditCardCreditReversal" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardCreditReversal</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardCreditReversal" runat="server" />
    </div>
    <div id="menu_CreditCardAdjust" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardAdjust</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardAdjust" runat="server" />
    </div>
    <div id="menu_CreditCardCaptureOnly" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardCaptureOnly</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardCaptureOnly" runat="server" />
    </div>
    <div id="menu_CreditCardCreditBlind" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardCreditBlind</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardCreditBlind" runat="server" />
    </div>
    <div id="menu_CreditCardCloseBatch" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardCloseBatch</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardCloseBatch" runat="server" />
    </div>
    <div id="menu_AddCustomerCCCharge" class="display_none">
        <div class="bigspace"></div>
        <h2>AddCustomerCCCharge</h2>
        <uc1:wucWebhostSection ID="wucApiAddCustomerCCCharge" runat="server" />
    </div>
    <div id="menu_CreditCardHosted" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardHosted</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardHosted" runat="server" />
    </div>
    <div id="menu_CreditCardReBill" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardReBill</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardReBill" runat="server" />
    </div>
    <div id="menu_CreditCardRecurringCharge" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardRecurringCharge</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardRecurringCharge" runat="server" />
    </div>
    <div id="menu_CreditCardRecurringUpdate" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardRecurringUpdate</h2>
        <uc1:wucWebhostSection ID="wucApiCreditCardRecurringUpdate" runat="server" />
    </div>
    <div id="menu_GetCreditCardTransaction" class="display_none">
        <div class="bigspace"></div>
        <h2>GetCreditCardTransaction</h2>
        <uc1:wucWebhostSection ID="wucApiGetCreditCardTransaction" runat="server" />
    </div>
    <div id="menu_CCBatchUpload" class="display_none">
        <div class="bigspace"></div>

        <h1>Credit Card Batch File Upload</h1>

        <p>
            To use this interface option, all transaction data must be correctly formatted and saved in a batch file. Batch files can be formatted as comma-delimited. Our program polls the FTP directories every fifteen minutes to look for files that have been uploaded for processing.

        </p>
        <p><b>FTP</b></p>
        <p>
            Upon request, we will issue you a test account for development and testing. Once you’ve been certified, a production account will be created for you. The certification process includes the following steps:

        </p>
        <ul>
            <li>Create a test batch file</li>
            <li>Send the test file to Paysafe' FTP server</li>
            <li>Notify Paysafe' Integration Department that the file has been uploaded</li>
            <li>Our developer will validate the batch file by running it against a test database</li>
            <li>If the file contains errors, the developer will notify you; otherwise, you will receive production account via email.</li>
        </ul>

        <p>
            All files sent to us via SFTP shall be encrypted using PGP. Please contact us to obtain a free version of the PGP software and our public PGP key.
        </p>
    </div>
    <div id="menu_ccbatchfile" class="display_none">
        <div class="bigspace"></div>
        <h2>Batch File</h2>

        <p>
            Credit Card File Specification (Comma-Delimited)
        </p>
        <p>
            The following guidelines shall be used for formatting transaction data sent in a comma-delimited batch file.
        </p>


        <table class="mGrid">
            <tr>
                <th>Parameter</th>
                <th>Type</th>
                <th>Length</th>
                <th>Description</th>
            </tr>


            <tr>
                <td>*Description</td>
                <td>Text</td>
                <td>50</td>
                <td>Purpose of transaction.</td>
            </tr>
            <tr class="alt">
                <td>*Trans Code</td>
                <td>Text</td>
                <td>2</td>
                <td>312 = Credit Card Charge, 314 = Credit Card Refund</td>
            </tr>
            <tr>
                <td>*CardNumber</td>
                <td>Text</td>
                <td>76</td>
                <td>Identifies the cardholder’s account number. Not required for a refund transaction.</td>
            </tr>
            <tr class="alt">
                <td>*ExpirationDateMMYY</td>
                <td>Text</td>
                <td>4</td>
                <td>Identifies the cardholder’s account expiration date (format: MMYY).</td>
            </tr>
            <tr>
                <td>*TransactionAmount</td>
                <td>Numeric</td>
                <td>9</td>
                <td>Identifies the transaction’s total amount in US dollars.</td>
            </tr>
            <tr class="alt">
                <td>BillingNameFirst</td>
                <td>Text</td>
                <td>50</td>
                <td>The first name of the cardholder.</td>
            </tr>
            <tr>
                <td>BillingNameLast</td>
                <td>Text</td>
                <td>50</td>
                <td>The last name of the cardholder.</td>
            </tr>
            <tr class="alt">
                <td>BillingAddress</td>
                <td>Text</td>
                <td>50</td>
                <td>The billing address of the cardholder. Used to check for AVS identification.</td>
            </tr>
            <tr>
                <td>BillingCity</td>
                <td>Text</td>
                <td>50</td>
                <td>The billing city of the cardholder.</td>
            </tr>
            <tr class="alt">
                <td>BillingState</td>
                <td>Text</td>
                <td>25</td>
                <td>The billing state of the cardholder.</td>
            </tr>
            <tr>
                <td>BillingZipCode</td>
                <td>Text</td>
                <td>10</td>
                <td>The billing zip code of the cardholder. Used to check for AVS identification.</td>
            </tr>
            <tr class="alt">
                <td>BillingCountry</td>
                <td>Text</td>
                <td>50</td>
                <td>The billing country of the cardholder.</td>
            </tr>
            <tr>
                <td>EmailAddress</td>
                <td>Text</td>
                <td>50</td>
                <td>The e-mail address of the cardholder.</td>
            </tr>
            <tr class="alt">
                <td>PhoneNumber</td>
                <td>Text</td>
                <td>10</td>
                <td>The phone number of the cardholder.</td>
            </tr>
            <tr>
                <td>ClerkID</td>
                <td>Text</td>
                <td>15</td>
                <td>The cashier/clerk who initiated the transaction.</td>
            </tr>
            <tr class="alt">
                <td>ReferenceNumber</td>
                <td>Text</td>
                <td>50</td>
                <td>The merchant/customer transaction identifier.</td>
            </tr>
            <tr>
                <td>OrigTransID</td>
                <td>Numeric</td>
                <td>19</td>
                <td>This is the TransactionID value for the original transaction. (Use for refunds).</td>
            </tr>
            <tr class="alt">
                <td>ShippingAddress1</td>
                <td>Text</td>
                <td>50</td>
                <td>The shipping address for the product(s) purchased in the transaction.</td>
            </tr>
            <tr>
                <td>ShippingAddress2</td>
                <td>Text</td>
                <td>50</td>
                <td>The shipping address for the product(s) purchased in the transaction.</td>
            </tr>
            <tr class="alt">
                <td>ShippingCity</td>
                <td>Text</td>
                <td>50</td>
                <td>The shipping city for the product(s) purchased in the transaction.</td>
            </tr>
            <tr>
                <td>ShippingState</td>
                <td>Text</td>
                <td>25</td>
                <td>The shipping state for the product(s) purchased in the transaction.</td>
            </tr>
            <tr class="alt">
                <td>ShippingZipCode</td>
                <td>Text</td>
                <td>10</td>
                <td>The shipping zip code for the product(s) purchased in the transaction.</td>
            </tr>
            <tr>
                <td>ShippingCountry</td>
                <td>Text</td>
                <td>50</td>
                <td>The shipping country for the product(s) purchased in the transaction.</td>
            </tr>
            <tr class="alt">
                <td>ClientIPAddress</td>
                <td>Text</td>
                <td>25</td>
                <td>The IP address of the client device.</td>
            </tr>
            <tr>
                <td>CustomInfo1</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo2</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo3</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo4</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo5</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo6</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo7</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo8</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo9</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo10</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo11</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo12</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo13</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo14</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo15</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo16</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo17</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo18</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr>
                <td>CustomInfo19</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>CustomInfo20</td>
                <td>Text</td>
                <td>255</td>
                <td>For merchant use.</td>
            </tr>
            <tr class="alt">
                <td>InitiatedBy</td>
                <td>Text</td>
                <td>255</td>
                <td>The acceptable values are: Customer/Merchant.</td>
            </tr>
            <tr class="alt">
                <td>ScheduleIndicator</td>
                <td>Text</td>
                <td>255</td>
                <td>The acceptable values are: Scheduled/Unscheduled.</td>
            </tr>
            <tr class="alt">
                <td>StoredCredentialsIndicator</td>
                <td>Text</td>
                <td>255</td>
                <td>The acceptable values are: Stored/Used.</td>
            </tr>
            <tr class="alt">
                <td>MarketSegment</td>
                <td>Text</td>
                <td>255</td>
                <td>The acceptable values are: Ecommerce/Moto.</td>
            </tr>
        </table>


        <p>
            Note: Transaction data included in the batch file must be in comma-delimited format with quoted text
        </p>
        <p>
            File Naming Convention - The batch file should be saved with an .ccb file extension using the following naming convention.
        </p>

        <table class="mGrid">
            <tr>
                <th>File Name</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>YYMMDDNN.CCB</td>
                <td>
                    <p>YY = Year, MM = Month, DD = Day & NN = Batch No</p>
                    <p>Example: 04111401.ccb Year=2004, Month=11, Day=14 & Batch Number=01</p>
                </td>
            </tr>

        </table>

        <p>
            Note: The batch number is required. This is used to differentiate between batch files when a merchant sends more than one batch on the same day. If only one batch file is sent for a particular date, the batch
                        number will always be entered as 01.
        </p>

    </div>

    <div id="menu_ccresponsefile" class="display_none">
        <div class="bigspace"></div>
        <h2>Response File Format</h2>


        <p>Response files are generated once a day, typically from 11:30 to 3 PM PST. Response file format is the same for both comma-delimited and NACHA batch file format.</p>



        <table class="mGrid">
            <tr>
                <th>Parameter</th>
                <th>Type</th>
                <th>Length</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>RefID</td>
                <td>Text</td>
                <td>50</td>
                <td>Merchant’s unique reference number</td>
            </tr>
            <tr class="alt">
                <td>Amount</td>
                <td>Numeric</td>
                <td>8</td>
                <td>Amount of sale</td>
            </tr>
            <tr>
                <td>TransID</td>
                <td>Numeric</td>
                <td>10</td>
                <td>Unique Key assigned by Paysafe</td>
            </tr>
            <tr class="alt">
                <td>Authcode</td>
                <td>Text</td>
                <td>6</td>
                <td>Authorization Code</td>
            </tr>
            <tr>
                <td>Status</td>
                <td>Text</td>
                <td>25</td>
                <td>Status is APPROVED or DECLINED</td>
            </tr>
            <tr class="alt">
                <td>Reason</td>
                <td>Text</td>
                <td>100</td>
                <td>Reject reason</td>
            </tr>
        </table>

        <p>
            File Naming Convention - The response file will have an .rsp file extension using the following naming convention.
        </p>

        <table class="mGrid">
            <tr>
                <th>File Name</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>YYMMDDNN.RSP</td>
                <td>
                    <p>YY = Year, MM = Month, DD = Day & NN = Batch No</p>
                    <p>Example: 10111401.rsp Year=2010, Month=11, Day=14 & Batch Number=01</p>
                </td>
            </tr>
        </table>

    </div>
    <div id="menu_achintegrationmethods" class="display_none">
        <div class="bigspace"></div>
        <h1>ACH Integration Methods</h1>
        <p>This section describes integration requirements for invoking the HTTPS Post interface with an XML response. Transactions processed using this interface require the user to collect ACH information and sending the transaction data securely (via HTTPS) to our ACH gateway for processing. Through this interface, you can process ACH debits or credits. To use this interface please contact Paysafe for a MerchantID and MerchantKey.</p>
    </div>
    <div id="menu_ACHDebit" class="display_none">
        <div class="bigspace"></div>
        <h2>ACHDebit</h2>
        <uc1:wucWebhostSection ID="wucApiACHDebit" runat="server" />
    </div>
    <div id="menu_ACHCredit" class="display_none">
        <div class="bigspace"></div>
        <h2>ACHCredit</h2>
        <uc1:wucWebhostSection ID="wucApiACHCredit" runat="server" />
    </div>
    <div id="menu_ACHRefund" class="display_none">
        <div class="bigspace"></div>
        <h2>ACHRefund</h2>
        <uc1:wucWebhostSection ID="wucApiACHRefund" runat="server" />
    </div>
    <div id="menu_ACHVoid" class="display_none">
        <div class="bigspace"></div>
        <h2>ACHVoid</h2>
        <uc1:wucWebhostSection ID="wucApiACHVoid" runat="server" />
    </div>
    <div id="menu_AddCustomerACHDebit" class="display_none">
        <div class="bigspace"></div>
        <h2>AddCustomerACHDebit</h2>
        <uc1:wucWebhostSection ID="wucApiAddCustomerACHDebit" runat="server" />
    </div>
    <div id="menu_AddCustomerACHCredit" class="display_none">
        <div class="bigspace"></div>
        <h2>AddCustomerACHCredit</h2>
        <uc1:wucWebhostSection ID="wucApiAddCustomerACHCredit" runat="server" />
    </div>
    <div id="menu_GetAchTransaction" class="display_none">
        <div class="bigspace"></div>
        <h2>GetAchTransaction</h2>
        <uc1:wucWebhostSection ID="wucApiGetAchTransaction" runat="server" />
    </div>
    <div id="menu_ACHRecurringDebitInsert" class="display_none">
        <div class="bigspace"></div>
        <h2>ACHRecurringDebitInsert</h2>
        <uc1:wucWebhostSection ID="wucApiACHRecurringDebitInsert" runat="server" />
    </div>
    <div id="menu_ACHRecurringDebitUpdate" class="display_none">
        <div class="bigspace"></div>
        <h2>ACHRecurringDebitUpdate</h2>
        <uc1:wucWebhostSection ID="wucApiACHRecurringDebitUpdate" runat="server" />
    </div>
    <div id="menu_ACHBatchUpload" class="display_none">
        <div class="bigspace"></div>
        <h1>ACH Batch File Upload Interface</h1>
        <p>To use this interface option, all transaction data must be correctly formatted and saved in a batch file. Batch files can be formatted as either comma-delimited or NACHA (fixed width). Our program polls the FTP directories every fifteen minutes to look for files that have been uploaded for processing.</p>

        <p><b>FTP</b></p>
        <p>Upon request, we will issue you a test account for development and testing. Once you’ve been certified, a production account will be created for you. The certification process includes the following steps:</p>
        <ol>
            <li>Create a test batch file</li>
            <li>Send the test file to Paysafe' FTP server</li>
            <li>Notify Paysafe' Integration Department that the file has been uploaded</li>
            <li>Our developer will validate the batch file by running it against a test database</li>
            <li>If the file contains errors, the developer will notify you; otherwise, you will receive production account via email.</li>
        </ol>
        <p>All files sent to us via SFTP shall be encrypted using PGP. Please contact us to obtain a free version of the PGP software and our public PGP key.</p>
    </div>
    <div id="menu_BatchFileTAB" class="display_none">
        <div class="bigspace"></div>

        <h2>Batch File</h2>

        <p>
            The following guidelines shall be used for formatting transaction data sent in a comma-delimited batch file.
        </p>

        <table class="mGrid">
            <tr>
                <th>Parameter</th>
                <th>Type</th>
                <th>Length</th>
                <th>Description</th>

            </tr>
            <tr>
                <td>*Description</td>
                <td>Text</td>
                <td>10</td>
                <td>Purpose of transaction. Description is required for ACH. This field shows up on customer’s bank statement.</td>
            </tr>
            <tr class="alt">
                <td>*Trans Code</td>
                <td>Text</td>
                <td>2</td>
                <td>27= Debit to checking account, 37= Debit to savings account</td>
            </tr>
            <tr>
                <td>*ABA Expire</td>
                <td>Text</td>
                <td>9</td>
                <td>Routing Number or ABA</td>
            </tr>
            <tr class="alt">
                <td>*Account No</td>
                <td>Text</td>
                <td>17</td>
                <td>Account Number or DDA</td>
            </tr>
            <tr>
                <td>*Account Name</td>
                <td>Text</td>
                <td>22</td>
                <td>Name on account</td>
            </tr>
            <tr class="alt">
                <td>Ref ID</td>
                <td>Text</td>
                <td>50</td>
                <td>User’s unique reference ID (Invoice #, Order # or Acct. No.)</td>
            </tr>
            <tr>
                <td>*Amount</td>
                <td>Numeric</td>
                <td>8</td>
                <td>Transaction Amount (with decimal point)</td>
            </tr>
            <tr class="alt">
                <td>*SECC Code</td>
                <td>Text</td>
                <td>3</td>
                <td>NACHA SECC Code indicating type of transaction. Example:
 PPD = Business to consumer transaction
 CCD = Business to business</td>
            </tr>
            <tr>

                <td>*Company Name</td>
                <td>Text</td>
                <td>16</td>
                <td>Source of the entry or merchant name</td>
            </tr>
        </table>


        <p>Note: Transaction data included in the batch file must be in comma-delimited format with quoted text, as follows. Please remove any spaces before and after the comma delimiter.</p>

        <table class="mGrid">

            <tr>
                <th>Sample business to consumer transaction</th>
            </tr>
            <tr>
                <td>Checking Account Sample:
"Fees","27","123456789","123456","John Doe","1475","140.25","PPD","Company 1"</td>
            </tr>
            <tr>
                <td>Savings Account Sample:
"Fees","37","123456789","123456","John Doe","1475","140.25"," PPD ","Company 1"</td>
            </tr>
        </table>

        <table class="mGrid">

            <tr>
                <th>Sample business to business transaction</th>
            </tr>
            <tr>
                <td>Checking Account Sample:
"Fees","27","123456789","123456","John Doe","1475","140.25","CCD","Company 1"</td>
            </tr>
            <tr>
                <td>Savings Account Sample:
"Fees","37","123456789","123456","John Doe","1475","140.25","CCD","Company 1"</td>
            </tr>
        </table>

        <p>
            File Naming Convention - The batch file should be saved with an .ach file extension using the following naming convention.
        </p>

        <table class="mGrid">
            <tr>
                <th>File Name</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>YYMMDDNN.ACH</td>
                <td>
                    <p>YY = Year, MM = Month, DD = Day & NN = Batch No</p>
                    <p>Example: 04111401.ach Year=2004, Month=11, Day=14 & Batch Number=01</p>
                </td>
            </tr>
        </table>

        <p>Note: The batch number is required. This is used to differentiate between batch files when a merchant sends more than one batch on the same day. If only one batch file is sent for a particular date, the batch number will always be entered as 01.</p>
    </div>
    <div id="menu_BatchFileNACHA" class="display_none">
        <div class="bigspace"></div>

        <h2>Batch File - NACHA Format</h2>

        <p>The following guidelines shall be used for formatting transaction data sent in a NACHA formatted batch file.</p>

        <table class="mGrid">
            <tr>
                <th colspan="4">File Header Record</th>
            </tr>
            <tr>
                <th>No.</th>
                <th>Field Name</th>
                <th>Field Size</th>
                <th>Field Content</th>
            </tr>

            <tr class="alt">
                <td>1  </td>
                <td>Record Type  </td>
                <td>1   </td>
                <td>‘1’  </td>

            </tr>
            <tr>
                <td>2  </td>
                <td>Priority Code  </td>
                <td>2   </td>
                <td>Leave blank  </td>

            </tr>
            <tr class="alt">
                <td>3  </td>
                <td>Immediate Destination  </td>
                <td>10   </td>
                <td>Leave blank  </td>

            </tr>
            <tr>
                <td>4  </td>
                <td>Immediate Origin  </td>
                <td>10   </td>
                <td>Merchant name </td>

            </tr>
            <tr class="alt">
                <td>5  </td>
                <td>Transmit/File Create Date  </td>
                <td>6   </td>
                <td>Leave blank  </td>

            </tr>
            <tr>
                <td>6  </td>
                <td>Transmit/File Create Time  </td>
                <td>4   </td>
                <td>Leave blank  </td>

            </tr>
            <tr class="alt">
                <td>7  </td>
                <td>File Id Modifier  </td>
                <td>1   </td>
                <td>Leave blank  </td>

            </tr>
            <tr>
                <td>8  </td>
                <td>Record Size  </td>
                <td>3   </td>
                <td>‘094’  </td>

            </tr>
            <tr class="alt">
                <td>9  </td>
                <td>Blocking Factor  </td>
                <td>2   </td>
                <td>‘10’  </td>

            </tr>
            <tr>
                <td>10  </td>
                <td>Format Code  </td>
                <td>1   </td>
                <td>‘1’  </td>

            </tr>
            <tr class="alt">
                <td>11  </td>
                <td>Destination Name  </td>
                <td>23   </td>
                <td>Leave blank  </td>

            </tr>
            <tr>
                <td>12  </td>
                <td>Origin Name  </td>
                <td>23   </td>
                <td>Leave blank  </td>

            </tr>
            <tr class="alt">
                <td>13  </td>
                <td>Reference Code  </td>
                <td>8   </td>
                <td>Leave blank  </td>

            </tr>

        </table>

        <table class="mGrid">
            <tr>
                <th colspan="4">Batch Header Record</th>
            </tr>

            <tr>
                <th>No.</th>
                <th>Field Name</th>
                <th>Field Size</th>
                <th>Field Content</th>
            </tr>
            <tr>
                <td>1  </td>
                <td>Record Type  </td>
                <td>1   </td>
                <td>‘5’  </td>
            </tr>
            <tr class="alt">
                <td>2  </td>
                <td>Service Class Code  </td>
                <td>3   </td>
                <td>Leave blank  </td>
            </tr>
            <tr>
                <td>3  </td>
                <td>Company Name  </td>
                <td>16   </td>
                <td>Merchant name  </td>
            </tr>
            <tr class="alt">
                <td>4  </td>
                <td>Company Discretionary Data  </td>
                <td>20   </td>
                <td>Discretionary Data </td>
            </tr>
            <tr>
                <td>5  </td>
                <td>Company ID  </td>
                <td>10   </td>
                <td>Merchant ID  </td>
            </tr>
            <tr class="alt">
                <td>6  </td>
                <td>Standard Entry Class Code  </td>
                <td>3   </td>
                <td>PPD or CCD  </td>
            </tr>
            <tr>
                <td>7  </td>
                <td>Company Entry Description  </td>
                <td>10   </td>
                <td>Purpose of the transaction </td>
            </tr>
            <tr class="alt">
                <td>8  </td>
                <td>Company Descriptive Date  </td>
                <td>6   </td>
                <td>Description Date  </td>
            </tr>
            <tr>
                <td>9  </td>
                <td>Effective Entry Date  </td>
                <td>6   </td>
                <td>Leave blank  </td>
            </tr>
            <tr class="alt">
                <td>10  </td>
                <td>Settlement Date (Julian)  </td>
                <td>3   </td>
                <td>‘1’  </td>
            </tr>
            <tr>
                <td>11  </td>
                <td>Originator Status Code  </td>
                <td>1   </td>
                <td>Leave blank  </td>
            </tr>
            <tr class="alt">
                <td>12  </td>
                <td>Originating DFI Identification  </td>
                <td>8   </td>
                <td>Leave blank  </td>
            </tr>
            <tr>
                <td>13  </td>
                <td>Batch Number  </td>
                <td>7   </td>
                <td>Batch Number  </td>
            </tr>

        </table>


        <table class="mGrid">
            <tr>
                <th colspan="4">Entry Detail Record</th>
            </tr>
            <tr>
                <th>No.</th>
                <th>Field Name</th>
                <th>Field Size</th>
                <th>Field Content</th>
            </tr>
            <tr>
                <td>1  </td>
                <td>Record Type  </td>
                <td>1   </td>
                <td>‘6’  </td>
            </tr>
            <tr class="alt">
                <td>2  </td>
                <td>Transaction Code  </td>
                <td>2   </td>
                <td>27= Debit CK, 37= Debit SA  </td>
            </tr>
            <tr>
                <td>3  </td>
                <td>Receiving DFI Identification  </td>
                <td>8   </td>
                <td>ABA Digits 1 to 8  </td>
            </tr>
            <tr class="alt">
                <td>4  </td>
                <td>Check Digit  </td>
                <td>1   </td>
                <td>ABA Digit 9  </td>
            </tr>
            <tr>
                <td>5  </td>
                <td>Account Number  </td>
                <td>17   </td>
                <td>Account Number (Checking or Savings)  </td>
            </tr>
            <tr class="alt">
                <td>6  </td>
                <td>Amount  </td>
                <td>10   </td>
                <td>Transaction Amount (No decimal point) </td>
            </tr>
            <tr>
                <td>7  </td>
                <td>Individual Identification Number  </td>
                <td>15   </td>
                <td>Leave blank  </td>
            </tr>
            <tr class="alt">
                <td>8  </td>
                <td>Individual Name  </td>
                <td>22   </td>
                <td>Name on account (Checking or Savings) </td>
            </tr>
            <tr>
                <td>9  </td>
                <td>Discretionary Data  </td>
                <td>2   </td>
                <td>Leave blank  </td>
            </tr>
            <tr class="alt">
                <td>10  </td>
                <td>Addenda Record Identification  </td>
                <td>1   </td>
                <td>‘1’ if there is addenda record  </td>
            </tr>
            <tr>
                <td>11  </td>
                <td>Trace Number  </td>
                <td>15   </td>
                <td>Unique reference number  </td>
            </tr>

        </table>

        <table class="mGrid">
            <tr>
                <th colspan="4">Batch Footer Record</th>
            </tr>
            <tr>
                <th>No.</th>
                <th>Field Name</th>
                <th>Field Size</th>
                <th>Field Content</th>
            </tr>
            <tr>
                <td>1  </td>
                <td></td>
                <td>1   </td>
                <td>‘8’  </td>
            </tr>
            <tr class="alt">
                <td>2  </td>
                <td>Service Class Code  </td>
                <td>3   </td>
                <td>‘200’  </td>
            </tr>
            <tr>
                <td>3  </td>
                <td>Entry Addenda Count  </td>
                <td>6   </td>
                <td>Count of detail and addenda records </td>
            </tr>
            <tr class="alt">
                <td>4  </td>
                <td>Entry Hash  </td>
                <td>10   </td>
                <td>Leave blank  </td>
            </tr>
            <tr>
                <td>5  </td>
                <td>Total Debit Amount  </td>
                <td>12   </td>
                <td>Sum of debit amount  </td>
            </tr>
            <tr class="alt">
                <td>6  </td>
                <td>Total Credit Amount  </td>
                <td>12   </td>
                <td>Sum of credit amount  </td>
            </tr>
            <tr>
                <td>7  </td>
                <td>Company Identification  </td>
                <td>10   </td>
                <td>Merchant ID  </td>
            </tr>
            <tr class="alt">
                <td>8  </td>
                <td>Message Authentication Code  </td>
                <td>19   </td>
                <td>Leave blank  </td>
            </tr>
            <tr>
                <td>9  </td>
                <td>Reserved  </td>
                <td>6   </td>
                <td>Leave blank  </td>
            </tr>
            <tr class="alt">
                <td>10  </td>
                <td>Originating DFI Identification  </td>
                <td>8   </td>
                <td>Leave blank  </td>
            </tr>
            <tr>
                <td>11  </td>
                <td>Batch Number  </td>
                <td>7   </td>
                <td>Batch Number  </td>
            </tr>

        </table>

        <table class="mGrid">
            <tr>
                <th colspan="4">File Footer Record</th>
            </tr>
            <tr>
                <th>No.</th>
                <th>Field Name</th>
                <th>Field Size</th>
                <th>Field Content</th>
            </tr>
            <tr>
                <td>1  </td>
                <td>Record Type  </td>
                <td>1   </td>
                <td>‘9’  </td>
            </tr>
            <tr>
                <td>2  </td>
                <td>Batch Count  </td>
                <td>6   </td>
                <td>Number of batches  </td>
            </tr>
            <tr class="alt">
                <td>3  </td>
                <td>Block Count  </td>
                <td>6   </td>
                <td>Leave blank  </td>
            </tr>
            <tr>
                <td>4  </td>
                <td>Entry Addenda Count  </td>
                <td>8   </td>
                <td>Count of detail records  </td>
            </tr>
            <tr class="alt">
                <td>5  </td>
                <td>Entry Hash  </td>
                <td>10   </td>
                <td>Leave blank  </td>
            </tr>
            <tr>
                <td>6  </td>
                <td>Total Debit Amount in File  </td>
                <td>12   </td>
                <td>Sum of debit amount in file  </td>
            </tr>
            <tr class="alt">
                <td>7  </td>
                <td>Total Credit Amount in File  </td>
                <td>12   </td>
                <td>Sum of credit amount in file </td>
            </tr>
            <tr>
                <td>8  </td>
                <td>Reserved  </td>
                <td>39   </td>
                <td>Leave blank  </td>
            </tr>

        </table>

        <p><b>Sample NACHA File:</b></p>
        <asp:Image runat="server" ID="imgNacha" ImageUrl="~/img/sample_nacha.jpg" />

        <p>File Naming Convention - The batch file should be saved with a .nac file extension using the following naming convention.</p>


        <table class="mGrid">
            <tr>
                <th>File Name</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>YYMMDDNN.NAC</td>
                <td>YY = Year, MM = Month, DD = Day & NN = Batch No<br />
                    Example: 04111401.nac Year=2004, Month=11, Day=14 & Batch Number=01</td>
            </tr>

        </table>

        <p>Note: The batch number is required. This is used to differentiate between batch files when a merchant sends more than one batch on the same day. If only one batch file is sent for a particular date, the batch number will always be entered as 01.</p>
    </div>
    <div id="menu_ACHResponseFileFormat" class="display_none">
        <div class="bigspace"></div>

        <h2>Response Format</h2>
        <p>Response files are generated once a day, typically from 11:30 to 3 PM PST. Response file format is the same for both comma-delimited and NACHA batch file format.</p>

        <table class="mGrid">
            <tr>
                <th>Parameter  </th>
                <th>Type  </th>
                <th>Length  </th>
                <th>Description  </th>
            </tr>
            <tr>
                <td>RefID  </td>
                <td>Text  </td>
                <td>50   </td>
                <td>Merchant’s unique reference number  </td>
            </tr>
            <tr class="alt">
                <td>Amount  </td>
                <td>Numeric  </td>
                <td>8   </td>
                <td>Amount of sale  </td>
            </tr>
            <tr>
                <td>TransID  </td>
                <td>Numeric  </td>
                <td>10   </td>
                <td>Unique Key assigned by Paysafe  </td>
            </tr>
            <tr class="alt">
                <td>Reason  </td>
                <td>Text  </td>
                <td>100   </td>
                <td>Reject reason  </td>
            </tr>
            <tr>
                <td>Addenda Information  </td>
                <td>Text  </td>
                <td>100   </td>
                <td>Explanatory Information related to a reject </td>
            </tr>
        </table>

        <p>File Naming Convention - The response file will have an .rsp file extension using the following naming convention.</p>

        <table class="mGrid">
            <tr>
                <th>File Name</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>YYMMDDNN.RSP</td>
                <td>YY = Year, MM = Month, DD = Day & NN = Batch No 
                                    <br />
                    Example: 04111401.rsp Year=2004, Month=11, Day=14 & Batch Number=01</td>
            </tr>
        </table>
        ﻿ 	 	 
  		                        <table class="mGrid">
                                      <tr>
                                          <th>Sample response file</th>

                                      </tr>
                                      <tr>
                                          <td>"113000","140.25","12345678","Declined","Voided Transaction"</td>

                                      </tr>
                                  </table>

    </div>
    <div id="menu_ACHReturnFileFormat" class="display_none">
        <div class="bigspace"></div>

        <h2>Return File Format</h2>


        <table class="mGrid">
            <tr>
                <th>Parameter</th>
                <th>Type</th>
                <th>Length</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>RefID  </td>
                <td>Text  </td>
                <td>50   </td>
                <td>Merchant’s unique reference number </td>
            </tr>
            <tr class="alt">
                <td>TransID  </td>
                <td>Numeric  </td>
                <td>10   </td>
                <td>Unique Key assigned by Paysafe  </td>
            </tr>
            <tr>
                <td>Amount  </td>
                <td>Numeric  </td>
                <td>8   </td>
                <td>Amount of sale  </td>
            </tr>
            <tr class="alt">
                <td>Return Code  </td>
                <td>Text  </td>
                <td>3   </td>
                <td>R01, R02, C01, etc.  </td>
            </tr>
            <tr>
                <td>Return Reason  </td>
                <td>Text  </td>
                <td>100   </td>
                <td>NSF, Account Close etc.  </td>
            </tr>
            <tr class="alt">
                <td>Account Type  </td>
                <td>Text  </td>
                <td>2   </td>
                <td>CK - Checking Account and SA - Savings Account  </td>
            </tr>
            <tr>
                <td>Trans Type  </td>
                <td>Text  </td>
                <td>2   </td>
                <td>27, 22, 37, 32  </td>
            </tr>
            <tr class="alt">
                <td>Corrected Account#  </td>
                <td>Text  </td>
                <td>17   </td>
                <td>Corrected checking or savings account number (ifapplicable)  </td>
            </tr>
            <tr>
                <td>Corrected Trans Route#  </td>
                <td>Text  </td>
                <td>9   </td>
                <td>Corrected routing number (if applicable)  </td>
            </tr>


        </table>

        <p>File Naming Convention - The return file will have an .rtn file extension using the following naming convention.</p>


        <table class="mGrid">
            <tr>
                <th>File Name</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>YYMMDDNN.RTN</td>
                <td>YY = Year, MM = Month, DD = Day & NN = Batch No<br />
                    Example: 04111401.rtn Year=2004, Month=11, Day=14 & Batch Number=01</td>
            </tr>
        </table>
        ﻿ 	 	 
  		                        <table class="mGrid">
                                      <tr>
                                          <th>Sample Return file</th>

                                      </tr>
                                      <tr>
                                          <td>"113000","12345678","40.25","R01","NSF","CK","27","122000661","123654789"</td>

                                      </tr>
                                  </table>
    </div>
    <div id="menu_customervault" class="display_none">
        <div class="bigspace"></div>
        <h2>Customer Vault</h2>
    </div>
    <div id="menu_AddCustomer" class="display_none">
        <div class="bigspace"></div>
        <h1>Customer Vault</h1>
        <h2>AddCustomer</h2>
        <uc1:wucWebhostSection ID="wucApiAddCustomer" runat="server" />
    </div>
    <div id="menu_UpdateCustomer" class="display_none">
        <div class="bigspace"></div>
        <h2>UpdateCustomer</h2>
        <uc1:wucWebhostSection ID="wucApiUpdateCustomer" runat="server" />
    </div>
    <div id="menu_GetCustomer" class="display_none">
        <div class="bigspace"></div>
        <h2>GetCustomer</h2>
        <uc1:wucWebhostSection ID="wucApiGetCustomer" runat="server" />
    </div>
    <div id="menu_CustomerHosted" class="display_none">
        <div class="bigspace"></div>
        <h2>CustomerHosted</h2>
        <uc1:wucWebhostSection ID="wucApiCustomerHosted" runat="server" />
    </div>
    <div id="menu_CardNumberHosted" class="display_none">
        <div class="bigspace"></div>
        <h2>CardNumberHosted</h2>
        <uc1:wucWebhostSection ID="wucApiCardNumberHosted" runat="server" />
    </div>
    <div id="menu_achfrequentlyaskedquestions" class="display_none">
        <div class="bigspace"></div>
        <h1>ACH FAQ</h1>
        <h3>What is the cut-off time for ACH?</h3>
        <p>1 PM PST</p>
        <br />
        <h3>Can I create a batch file and upload it to Paysafe for processing?</h3>
        <p>Paysafe provides 2 batch file formats (comma-delimited and NACHA). Please contact Paysafe for details.</p>
        <br />
        <h3>Can Paysafe generate a response file?</h3>
        <p>Upon request, a merchant can be setup to receive a response file daily on the Paysafe FTP server.</p>
        <br />
        <h3>Can Paysafe generate a return file?</h3>
        <p>Upon request, a merchant can be setup to receive a return file daily on the Paysafe FTP server.</p>
    </div>
    <div id="menu_samplecode" class="display_none">
        <div class="bigspace"></div>
        <h2>Sample Code</h2>
    </div>
    <div id="menu_csharp" class="display_none">
        <div class="bigspace"></div>
        <h1>Sample Code</h1>
        <h2>C#</h2>

        <p>
            File: Default.aspx
        </p>
        <pre><code>
&lt;%@ Page Language=&quot;C#&quot; AutoEventWireup=&quot;true&quot; CodeFile=&quot;Default.aspx.cs&quot; Inherits=&quot;_Default&quot; %&gt;
&lt;!DOCTYPE html PUBLIC &quot;-//W3C//DTD XHTML 1.1//EN&quot; &quot;http://www.w3.org/TR/xhtml11/DTD/xhtml11.dtd&quot;&gt;
&lt;html xmlns=&quot;http://www.w3.org/1999/xhtml&quot;&gt;
&lt;head runat=&quot;server&quot;&gt;
    &lt;title&gt;Untitled Page&lt;/title&gt;
&lt;/head&gt;
&lt;body&gt;
    &lt;form id=&quot;form1&quot; runat=&quot;server&quot;&gt;
        &lt;div&gt;
        &lt;P&gt; This sample code is designed to generate a post using PaymentXP's
        Web Host Interface. Response will be displayed on the screen after post method. &lt;/P&gt;
        &lt;br /&gt;
        &lt;h3&gt;Response:&lt;/h3&gt;
        &lt;asp:Label ID=&quot;lblResponse&quot; runat=&quot;server&quot; Text=&quot;&quot;&gt;&lt;/asp:Label&gt;
        &lt;/div&gt;
    &lt;/form&gt;
&lt;/body&gt;
&lt;/html&gt;                            
</code></pre>

        <p>File: Default.aspx.cs</p>
        <pre><code>
using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.Net;
using System.IO;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string url = &quot;https://webservice.paymentxp.com/wh/webhost.aspx&quot;;

        //Sample credit card charge
        Hashtable prms = new Hashtable();
        prms.Add(&quot;TransactionType&quot;,&quot;CreditCardCharge&quot;);
        prms.Add(&quot;MerchantID&quot;,&quot;10012&quot;);
        prms.Add(&quot;MerchantKey&quot;,&quot;69711A34-5B4C-49E3-816D-F3840004F0D7&quot;);
        prms.Add(&quot;CardNumber&quot;,&quot;4111111111111111&quot;);
        prms.Add(&quot;ExpirationDateMMYY&quot;,&quot;0115&quot;);
        prms.Add(&quot;TransactionAmount&quot;, &quot;19.99&quot;);
        prms.Add(&quot;BillingNameFirst&quot;, &quot;John&quot;);
        prms.Add(&quot;BillingNameLast&quot;,&quot;Doe&quot;);
        prms.Add(&quot;BillingFullName&quot;,&quot;John Doe&quot;);
        prms.Add(&quot;BillingAddress&quot;,&quot;455 Abc Street&quot;);
        prms.Add(&quot;BillingZipCode&quot;,&quot;92708&quot;);
        prms.Add(&quot;BillingCity&quot;,&quot;Santa Ana&quot;);
        prms.Add(&quot;BillingState&quot;,&quot;CA&quot;);

        String postdata = string.Empty;
        foreach (DictionaryEntry prm in prms)
        {
            postdata += prm.Key + &quot;=&quot; + prm.Value + &quot;&amp;&quot;;
        }
        postdata = postdata.TrimEnd('&amp;');

        //Create Request Object
        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        request.Method = &quot;POST&quot;;
        request.ContentLength = postdata.Length;
        request.ContentType = &quot;application/x-www-form-urlencoded&quot;;

        //Post Data
        StreamWriter sw = null;
        sw = new StreamWriter(request.GetRequestStream());
        sw.Write(postdata);
        sw.Close();

        //Get response
        String post_response;
        HttpWebResponse objResponse = (HttpWebResponse)request.GetResponse();
        using (StreamReader responseStream = new StreamReader(objResponse.GetResponseStream()))
        {
            post_response = responseStream.ReadToEnd();
            responseStream.Close();
        }

        lblResponse.Text = post_response;
    }
}
</code></pre>
    </div>
    <div id="menu_classicasp" class="display_none">
        <div class="bigspace"></div>
        <h2>Classic ASP</h2>
        <p>File: Sample.asp</p>
        <pre><code>
&lt;!DOCTYPE HTML PUBLIC &quot;-//W3C//DTD HTML 4.01 Transitional//EN&quot;
&quot;http://www.w3.org/TR/html4/loose.dtd&quot;&gt;
&lt;HTML lang='en'&gt;
&lt;HEAD&gt;
&lt;TITLE&gt; Web Host Sample &lt;/TITLE&gt;
&lt;/HEAD&gt;
    &lt;BODY&gt;
    &lt;P&gt; This sample code is designed to connect to PaymentXP using the Web Host Interface. Response will be displayed on the screen after post method. &lt;/P&gt;
    &lt;HR /&gt;
    &lt;%
        'Set URL
        Dim postURL
        postURL = &quot;https://webservice.paymentxp.com/wh/webhost.aspx&quot;
        Dim postArray
        Set postArray = CreateObject(&quot;Scripting.Dictionary&quot;)
        postArray.CompareMode = vbTextCompare

        'Set Post Array
        postArray.Add &quot;TransactionType&quot;, &quot;CreditCardCharge&quot;
        postArray.Add &quot;MerchantID&quot;, &quot;10012&quot;
        postArray.Add &quot;MerchantKey&quot;,&quot;69711A34-5B4C-49E3-816D-F3840004F0D7&quot;
        postArray.Add &quot;CardNumber&quot;, &quot;4111111111111111&quot;
        postArray.Add &quot;ExpirationDateMMYY&quot;, &quot;0115&quot;
        postArray.Add &quot;TransactionAmount&quot;,&quot;19.99&quot;
        postArray.Add &quot;BillingNameFirst&quot;,&quot;John&quot;
        postArray.Add &quot;BillingNameLast&quot;, &quot;Doe&quot;
        postArray.Add &quot;BillingFullName&quot;, &quot;John Doe&quot;
        postArray.Add &quot;BillingAddress&quot;,&quot;455 Abc Street&quot;
        postArray.Add &quot;BillingZipCode&quot;, &quot;92708&quot;
        postArray.Add &quot;BillingCity&quot;, &quot;Santa Ana&quot;
        postArray.Add &quot;BillingState&quot;, &quot;CA&quot;

        'Generate post string
        Dim postString
        postString = &quot;&quot;
        For Each Key In postArray
            postString=postString &amp; Key &amp; &quot;=&quot; &amp; Server.URLEncode(postArray(Key)) &amp; &quot;&amp;&quot;
        Next
        postString = Left(postString,Len(postString)-1)

        'Use xmlHTTP to perform and HTTP POST
        Dim objRequest, postReponse
        Set objRequest = Server.CreateObject(&quot;Microsoft.XMLHTTP&quot;)
        objRequest.open &quot;POST&quot;, postURL &amp; &quot;?&quot; &amp; postString &amp; &quot;&quot; , false
        objRequest.send
        postReponse = objRequest.responseText
        Set objRequest = nothing

        'Write response
        Response.Write(postReponse)
    %&gt;
&lt;/BODY&gt;
&lt;/HTML&gt;
</code></pre>
    </div>
    <div id="menu_phpsample" class="display_none">
        <div class="bigspace"></div>
        <h2>PHP Sample</h2>
        <p>File: Sample.php</p>
        <pre><code>
&lt;!DOCTYPE HTML PUBLIC &quot;-//W3C//DTD HTML 4.01 Transitional//EN&quot;
&quot;http://www.w3.org/TR/html4/loose.dtd&quot;&gt;
&lt;HTML lang='en'&gt;
&lt;HEAD&gt;
    &lt;TITLE&gt; Web Host Sample &lt;/TITLE&gt;
&lt;/HEAD&gt;
&lt;BODY&gt;
    &lt;P&gt; This sample code is designed to connect to PaymentXP using the Web Host Interface. Response will be displayed on the screen after post method. &lt;/P&gt;
    &lt;HR /&gt;
    &lt;?PHP
        // Post URL
        $postURL = &quot;https://webservice.paymentxp.com/wh/webhost.aspx&quot;;

        //Set Post Array
        $postArray = array
        (
            //Post Parameters
            &quot;TransactionType&quot; =&gt; &quot;CreditCardCharge&quot;,
            &quot;MerchantID&quot; =&gt; &quot;10012&quot;,
            &quot;MerchantKey&quot; =&gt; &quot;69711A34-5B4C-49E3-816D-F3840004F0D7&quot;,
            &quot;CardNumber&quot; =&gt; &quot;4111111111111111&quot;,
            &quot;ExpirationDateMMYY&quot; =&gt; &quot;0115&quot;,
            &quot;TransactionAmount&quot; =&gt; &quot;19.99&quot;,
            &quot;BillingNameFirst&quot; =&gt; &quot;John&quot;,
            &quot;BillingNameLast&quot; =&gt; &quot;Doe&quot;,
            &quot;BillingFullName&quot; =&gt; &quot;John Doe&quot;,
            &quot;BillingAddress&quot; =&gt; &quot;455 Abc Street&quot;,
            &quot;BillingZipCode&quot; =&gt; &quot;92708&quot;,
            &quot;BillingCity&quot; =&gt; &quot;Santa Ana&quot;,
            &quot;BillingState&quot; =&gt; &quot;CA&quot;,
        );

        //Generate post String
        $postString = &quot;&quot;;
        foreach( $postArray as $key =&gt; $value )
        { 
            $postString .= &quot;$key=&quot; . urlencode( $value ) . &quot;&amp;&quot;; 
        }
        $postString = rtrim( $postString, &quot;&amp; &quot; );

        // This sample code uses the CURL library for php to establish an HTTP POST
        // To find out if Curl is enabled. Include code below on your page. Then searh for the word Curl.
        // &lt;?php phpinfo(); ?&gt;
        $request = curl_init($postURL); // Initiate
        curl_setopt($request, CURLOPT_HEADER, 0);
        curl_setopt($request, CURLOPT_RETURNTRANSFER, 1);
        curl_setopt($request, CURLOPT_POSTFIELDS, $postString); //HTTP POST
        curl_setopt($request, CURLOPT_SSL_VERIFYPEER, FALSE);
        $post_response = curl_exec($request); // Execute
        curl_close ($request); // Close

        //Write reponse
        echo $post_response
    ?&gt;
&lt;/BODY&gt;
&lt;/HTML&gt;
</code></pre>
    </div>
    <div id="menu_creditcardhosted" class="display_none">
        <div class="bigspace"></div>


        <h2>CreditCardHosted() Sample</h2>
        <p>Copy the HTML code below and create a file call sample.html. Open the file and click the submit button to post your transaction to our secure hosted page.</p>
        <p>File: Sample.html</p>
        <pre><code>
&lt;HTML&gt;
&lt;HEAD&gt;
    &lt;TITLE&gt; Hosted Payment Page Test &lt;/TITLE&gt;
    &lt;META NAME=&quot;Generator&quot; CONTENT=&quot;Meritus&quot;&gt;
    &lt;META NAME=&quot;Author&quot; CONTENT=&quot;&quot;&gt;
    &lt;META NAME=&quot;Keywords&quot; CONTENT=&quot;&quot;&gt;
    &lt;META NAME=&quot;Description&quot; CONTENT=&quot;&quot;&gt;
&lt;/HEAD&gt;
&lt;BODY&gt;
&lt;form action=&quot;https://webservice.paymentxp.com/wh/EnterPayment.aspx&quot; method=&quot;post&quot;&gt;
&lt;table border=&quot;1&quot;&gt;
    &lt;tr&gt;&lt;th colspan=&quot;2&quot;&gt; CreditCardHosted &lt;/th&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;TransactionType&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;TransactionType&quot; value=&quot;CreditCardHosted&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;MerchantID&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;MerchantID&quot; value=&quot;10012&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;MerchantKey&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;MerchantKey&quot; value=&quot;69711A34-5B4C-49E3-816D-F3840004F0D7&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;TransactionAmount&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;TransactionAmount&quot; value=&quot;1.00&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;BillingFirstName&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;BillingNameFirst&quot; value=&quot;John&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;BillingLastName&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;BillingNameLast&quot; value=&quot;Doe&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;BillingFullName&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;BillingFullName&quot; value=&quot;John Doe&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;BillingZipCode&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;BillingZipCode&quot; value=&quot;92705&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;BillingCity&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;BillingCity&quot; value=&quot;Santa Ana&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;BillingState&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;BillingState&quot; value=&quot;CA&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;BillingEmail&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;EmailAddress&quot; value=&quot;test@test.com&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;BillingPhone&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;PhoneNumber&quot; value=&quot;123-456-7899&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ShippingAddress1&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ShippingAddress1&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ShippingAddress2&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ShippingAddress2&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ShippingCity&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ShippingCity&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ShippingState&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ShippingState&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ShippingZip&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ShippingZipCode&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ShippingCountry&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ShippingCountry&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ClientIPAddress&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ClientIPAddress&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ClerkID&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ClerkID&quot; value=&quot;clerk123&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;ReferenceNumber&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;ReferenceNumber&quot; value=&quot;123456&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;CustomInfo1&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;CustomInfo1&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;CustomInfo2&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;CustomInfo2&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;CustomInfo3&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;CustomInfo3&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;PaymentMemo&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;PaymentMemo&quot; value=&quot;&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
    &lt;tr&gt;&lt;td&gt;PostBackURL&lt;/td&gt;&lt;td&gt;&lt;input type=&quot;text&quot; name=&quot;PostBackURL&quot; value=&quot;https://webservice.paymentxp.com/wh/EnterPayment_Test.aspx&quot; /&gt;&lt;/td&gt;&lt;/tr&gt;
&lt;/table&gt;
&lt;input type=&quot;submit&quot; value=&quot;Submit&quot; /&gt;
&lt;/form&gt;
&lt;/BODY&gt;
&lt;/HTML&gt;
</code></pre>
    </div>
    <div id="menu_gettokencsharp" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardCharge w/ Token</h2>
        <p>Performing a CreditCardCHarge() with GetTOken(), C# Sample</p>
        <p>File: CreditCardForm.aspx</p>

        <pre><code>
&lt;%@ Page Language=&quot;C#&quot; AutoEventWireup=&quot;true&quot; CodeFile=&quot;CreditCardForm.aspx.cs&quot; Inherits=&quot;CreditCardForm&quot; %&gt;
&lt;!DOCTYPE html PUBLIC &quot;-//W3C//DTD XHTML 1.0 Transitional//EN&quot; &quot;http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd&quot;&gt;
&lt;html xmlns=&quot;http://www.w3.org/1999/xhtml&quot;&gt;
&lt;head id=&quot;Head1&quot; runat=&quot;server&quot;&gt;
    &lt;title&gt;&lt;/title&gt;
    &lt;script type=&quot;text/javascript&quot; src=&quot;https://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js&quot;&gt;&lt;/script&gt;
    &lt;script type=&quot;text/javascript&quot; src=&quot;https://webservice.paymentxp.com/js/Meritus.js&quot;&gt;&lt;/script&gt;
    &lt;script type=&quot;text/javascript&quot;&gt;
    $(document).ready(function () {
        $(&quot;#&lt;%= form1.ClientID %&gt;&quot;).submit(function (event) {

            // disable the submit button to prevent repeated clicks
            $('.submit-button').attr(&quot;disabled&quot;, &quot;disabled&quot;);
            Meritus.createToken({
                merchantid: $('.merchantid').val(),
                cardnumber: $('.cardnumber').val(),
                cvv2: $('.cvv2').val(),
                expmonth: $('.expmonth').val(),
                expyear: $('.expyear').val()
                }, meritusResponseHandler);

            // prevent the form from submitting with the default action
            return false;
        });

        function meritusResponseHandler(token, statusid) {
            if (statusid != &quot;0&quot;) {
                // show the errors on the form
                alert(&quot;Error: StatusID: &quot; + statusid);
                $(&quot;.submit-button&quot;).removeAttr(&quot;disabled&quot;);
            } else {
                var form$ = $(&quot;#&lt;%= form1.ClientID %&gt;&quot;);
                // insert the token into the form so it gets submitted to the server
                form$.append(&quot;&lt;input type='hidden' name='Token' value='&quot; + token + &quot;'/&gt;&quot;);
                // and submit
                form$.get(0).submit();
            }
        }
    });
    &lt;/script&gt;
&lt;/head&gt;
&lt;body&gt;
&lt;form id=&quot;form1&quot; runat=&quot;server&quot;&gt;
    &lt;div&gt;
        &lt;div class=&quot;form-row&quot;&gt;
            &lt;label&gt;MerchantID&lt;/label&gt;
            &lt;input type=&quot;text&quot; class=&quot;merchantid&quot; value=&quot;10012&quot; /&gt;
        &lt;/div&gt;
        &lt;div class=&quot;form-row&quot;&gt;
            &lt;label&gt;Card Number&lt;/label&gt;
            &lt;input type=&quot;text&quot; size=&quot;20&quot; autocomplete=&quot;off&quot; value=&quot;4242424242424242&quot; class=&quot;cardnumber&quot; /&gt;
        &lt;/div&gt;
        &lt;div class=&quot;form-row&quot;&gt;
            &lt;label&gt;CVV2&lt;/label&gt;
            &lt;input type=&quot;text&quot; size=&quot;4&quot; autocomplete=&quot;off&quot; value=&quot;123&quot; class=&quot;cvv2&quot; /&gt;
        &lt;/div&gt;
        &lt;div class=&quot;form-row&quot;&gt;
            &lt;label&gt;Expiration (MM/YY)&lt;/label&gt;
            &lt;input type=&quot;text&quot; size=&quot;2&quot; class=&quot;expmonth&quot; value=&quot;01&quot; /&gt;
            &lt;span&gt;/ &lt;/span&gt;
            &lt;input type=&quot;text&quot; size=&quot;4&quot; class=&quot;expyear&quot; value=&quot;15&quot; /&gt;
        &lt;/div&gt;
        &lt;button type=&quot;submit&quot; class=&quot;submit-button&quot;&gt;Submit Payment&lt;/button&gt;
    &lt;/div&gt;
    &lt;asp:Label runat=&quot;server&quot; ID=&quot;lblResponse&quot;&gt;&lt;/asp:Label&gt;
&lt;/form&gt;
&lt;/body&gt;
&lt;/html&gt;
</code></pre>

        <p>File: CreditCardForm.aspx.cs</p>
        <pre><code>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Collections;
using System.Net;
using System.IO;

public partial class CreditCardForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
        {
            string token = Request[&quot;Token&quot;];
            string url = &quot;https://webservice.paymentxp.com/wh/webhost.aspx&quot;;

            //Sample credit card charge
            Hashtable prms = new Hashtable();
            prms.Add(&quot;TransactionType&quot;, &quot;CreditCardCharge&quot;);
            prms.Add(&quot;MerchantID&quot;, &quot;10012&quot;);
            prms.Add(&quot;MerchantKey&quot;, &quot;69711A34-5B4C-49E3-816D-F3840004F0D7&quot;);
            prms.Add(&quot;Token&quot;, token);
            prms.Add(&quot;TransactionAmount&quot;, &quot;19.99&quot;);
            prms.Add(&quot;BillingNameFirst&quot;, &quot;John&quot;);
            prms.Add(&quot;BillingNameLast&quot;, &quot;Doe&quot;);
            prms.Add(&quot;BillingFullName&quot;, &quot;John Doe&quot;);
            prms.Add(&quot;BillingAddress&quot;, &quot;455 Abc Street&quot;);
            prms.Add(&quot;BillingZipCode&quot;, &quot;92708&quot;);
            prms.Add(&quot;BillingCity&quot;, &quot;Santa Ana&quot;);
            prms.Add(&quot;BillingState&quot;, &quot;CA&quot;);
            String postdata = string.Empty;
            foreach (DictionaryEntry prm in prms)
            {
                postdata += prm.Key + &quot;=&quot; + prm.Value + &quot;&amp;&quot;;
            }
            postdata = postdata.TrimEnd('&amp;');

            //Create Request Object
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = &quot;POST&quot;;
            request.ContentLength = postdata.Length;
            request.ContentType = &quot;application/x-www-form-urlencoded&quot;;

            //Post Data
            StreamWriter sw = null;
            sw = new StreamWriter(request.GetRequestStream());
            sw.Write(postdata);
            sw.Close();

            //Get response
            String post_response;
            HttpWebResponse objResponse = (HttpWebResponse)request.GetResponse();
            using (StreamReader responseStream = new StreamReader(objResponse.GetResponseStream()))
            {
                post_response = responseStream.ReadToEnd();
                responseStream.Close();
            }

            lblResponse.Text = post_response;
        }
    }
}

</code></pre>
    </div>
    <div id="menu_gettokencsharphosted" class="display_none">
        <div class="bigspace"></div>
        <h2>CreditCardHosted w/ Token</h2>
        <p>This sample is the "Code Behind" of a C# page.</p>
        <p>We call the GetToken() function first to retrieve out token. Once we successfully have the token, we redirect to the Hosted Payment page with the Token as a url parameter.</p>

        <pre><code>
protected void Page_Load(object sender, EventArgs e)
{
    string token = GetToken();
    string url = &quot;https://webservice.paymentxp.com/wh/EnterPayment.aspx&quot;;
    if (token != &quot;&quot;)
    {
        Response.Redirect(string.Format(&quot;{0}?Token={1}&amp;MerchantID={2}&quot;, url, token, &quot;10012&quot;));
    }
}

protected string GetToken()
{
    string Token = &quot;&quot;;
    string url = &quot;https://webservice.paymentxp.com/wh/GetToken.aspx&quot;;
    Hashtable prms = new Hashtable();
    prms.Add(&quot;MerchantID&quot;, &quot;10012&quot;);
    prms.Add(&quot;MerchantKey&quot;, &quot;69711A34-5B4C-49E3-816D-F3840004F0D7&quot;);
    prms.Add(&quot;TransactionAmount&quot;, &quot;19.99&quot;);
    String postdata = string.Empty;
    foreach (DictionaryEntry prm in prms)
    {
        postdata += prm.Key + &quot;=&quot; + prm.Value + &quot;&amp;&quot;;
    }
    postdata = postdata.TrimEnd('&amp;');

    //Create Request Object
    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
    request.Method = &quot;POST&quot;;
    request.ContentLength = postdata.Length;
    request.ContentType = &quot;application/x-www-form-urlencoded&quot;;

    //Post Data
    StreamWriter sw = null;
    sw = new StreamWriter(request.GetRequestStream());
    sw.Write(postdata);
    sw.Close();

    //Get response
    String post_response;
    HttpWebResponse objResponse = (HttpWebResponse)request.GetResponse();

    using (StreamReader responseStream = new StreamReader(objResponse.GetResponseStream()))
    {
        post_response = responseStream.ReadToEnd();
        responseStream.Close();
    }

    // NOTE: for the sake of simplicity, we are assuming the response is valid, and therefore not performing error checking.
    // in your production code, you should check for errors during parsing.
    string[] arrResp = post_response.Split(new char[] { '&amp;' });
    string StatusID = arrResp[1].Split(new char[] { '=' })[1];
    string Message = arrResp[2].Split(new char[] { '=' })[1];
    if (StatusID == &quot;0&quot;)
    {
        Token = arrResp[0].Split(new char[] { '=' })[1];
    }
    return Token;
}
</code></pre>
    </div>
    <div id="menu_appendix" class="display_none">
        <div class="bigspace"></div>
        <h2>Appendix</h2>
    </div>
    <div id="menu_appendix_a" class="display_none">
        <div class="bigspace"></div>
        <h2>Appendix A – Credit Card Response StatusID Values</h2>

        <table class="mGrid">
            <tr>
                <th>StatusID  </th>
                <th>Description </th>
            </tr>
            <tr>
                <td>0  </td>
                <td>Success  </td>
            </tr>
            <tr class="alt">
                <td>5  </td>
                <td>System Error  </td>
            </tr>
            <tr>
                <td>8  </td>
                <td>Not Authorized  </td>
            </tr>
            <tr class="alt">
                <td>9  </td>
                <td>Invalid Card Number  </td>
            </tr>
            <tr>
                <td>10  </td>
                <td>Insufficient Funds  </td>
            </tr>
            <tr class="alt">
                <td>16  </td>
                <td>Invalid Transaction  </td>
            </tr>
            <tr>
                <td>19  </td>
                <td>Declined  </td>
            </tr>
            <tr class="alt">
                <td>20  </td>
                <td>Timeout  </td>
            </tr>
            <tr>
                <td>21  </td>
                <td>AVS Zipcode No Match  </td>
            </tr>
            <tr class="alt">
                <td>26  </td>
                <td>CVV No Match  </td>
            </tr>
            <tr>
                <td>32  </td>
                <td>Credit Card Processing Disabled for Merchant  </td>
            </tr>
            <tr class="alt">
                <td>86  </td>
                <td>Invalid Input Data  </td>
            </tr>
            <tr>
                <td>88  </td>
                <td>Invalid Response Data  </td>
            </tr>
            <tr class="alt">
                <td>93  </td>
                <td>Duplicate Transaction  </td>
            </tr>
            <tr>
                <td>99  </td>
                <td>Unknown  </td>
            </tr>

        </table>
    </div>
    <div id="menu_appendix_b" class="display_none">
        <div class="bigspace"></div>
        <h2>Appendix B – CVV2 Response Code Values</h2>
        <table class="mGrid">
            <tr>
                <th>CVV2ResponseCode  </th>
                <th>Description </th>
            </tr>
            <tr>
                <td>M  </td>
                <td>CVV MATCH  </td>
            </tr>
            <tr class="alt">
                <td>N  </td>
                <td>CVV NO MATCH  </td>
            </tr>
            <tr>
                <td>P  </td>
                <td>CVV NOT PROCESSED  </td>
            </tr>
            <tr class="alt">
                <td>U  </td>
                <td>CVV ISSUER NOT REGISTERED  </td>
            </tr>

        </table>
    </div>
    <div id="menu_appendix_c" class="display_none">
        <div class="bigspace"></div>
        <h2>Appendix C – AVS Response Code Values</h2>
        <table class="mGrid">
            <tr>
                <th>AVSResponseCode  </th>
                <th>Card Type  </th>
                <th>Description  </th>
            </tr>
            <tr class="alt">
                <td>X  </td>
                <td>VISA / MC  </td>
                <td>ADDRESS AND 9-DIGIT ZIP MATCH  </td>
            </tr>
            <tr>
                <td rowspan="3">Y  </td>
                <td>VISA / MC  </td>
                <td>ADDRESS AND 5-DIGIT ZIP MATCH  </td>
            </tr>
            <tr>
                <td>AMEX  </td>
                <td>ADDRESS AND ZIP MATCH  </td>
            </tr>
            <tr>
                <td>DISCOVER  </td>
                <td>ADDRESS MATCH ONLY  </td>
            </tr>
            <tr class="alt">
                <td rowspan="3">Z  </td>
                <td>VISA / MC  </td>
                <td>5-DIGIT ZIP MATCH ONLY  </td>
            </tr>
            <tr class="alt">
                <td>AMEX  </td>
                <td>ZIP MATCH ONLY  </td>
            </tr>
            <tr class="alt">
                <td>DISCOVER  </td>
                <td>ZIP MATCH ONLY  </td>
            </tr>
            <tr>
                <td rowspan="2">W  </td>
                <td>VISA / MC  </td>
                <td>9-DIGIT ZIP MATCH ONLY  </td>
            </tr>
            <tr>
                <td>DISCOVER  </td>
                <td>ADDRESS NOT VERIFIED – DOMESTIC TRANSACTION </td>
            </tr>
            <tr class="alt">
                <td rowspan="3">A  </td>
                <td>VISA / MC  </td>
                <td>ADDRESS MATCH ONLY  </td>
            </tr>
            <tr class="alt">
                <td>AMEX  </td>
                <td>ADDRESS MATCH ONLY  </td>
            </tr>
            <tr class="alt">
                <td>DISCOVER  </td>
                <td>ADDRESS AND ZIP MATCH  </td>
            </tr>
            <tr>
                <td rowspan="3">N  </td>
                <td>VISA / MC  </td>
                <td>NEITHER ADDRESS OR ZIP MATCHES  </td>
            </tr>
            <tr>
                <td>AMEX  </td>
                <td>NEITHER ADDRESS OR ZIP MATCHES  </td>
            </tr>
            <tr>
                <td>DISCOVER  </td>
                <td>NEITHER ADDRESS OR ZIP MATCHES  </td>
            </tr>
            <tr class="alt">
                <td>E  </td>
                <td>VISA  </td>
                <td>INELIGIBLE TRANSACTION OR THE MESSAGE CONTAINS A CONTENTERROR  </td>
            </tr>
            <tr>
                <td>G  </td>
                <td>VISA  </td>
                <td>ADDRESS NOT VERIFIED – INTERNATIONAL TRANSACTION  </td>
            </tr>
            <tr class="alt">
                <td rowspan="2">R  </td>
                <td>VISA / MC  </td>
                <td>SYSTEM UNAVAILABLE OR SYSTEM TIMED OUT  </td>
            </tr>
            <tr class="alt">
                <td>AMEX  </td>
                <td>SYSTEM UNAVAILABLE OR SYSTEM TIMED OUT  </td>
            </tr>
            <tr>
                <td rowspan="2">S  </td>
                <td>VISA / MC  </td>
                <td>THE ISSUER DOES NOT SUPPORT ADDRESS VERIFICATION  </td>
            </tr>
            <tr>
                <td>AMEX  </td>
                <td>THE ISSUER DOES NOT SUPPORT ADDRESS VERIFICATION  </td>
            </tr>
            <tr class="alt">
                <td rowspan="3">U  </td>
                <td>VISA / MC  </td>
                <td>ADDRESS NOT VERIFIED – DOMESTIC TRANSACTION  </td>
            </tr>
            <tr class="alt">
                <td>AMEX  </td>
                <td>ADDRESS NOT VERIFIED – DOMESTIC TRANSACTION  </td>
            </tr>
            <tr class="alt">
                <td>DISCOVER  </td>
                <td>SYSTEM UNAVAILABLE OR SYSTEM TIMED OUT  </td>
            </tr>

        </table>
    </div>
    <div id="menu_appendix_d" class="display_none">
        <div class="bigspace"></div>
        <h2>Appendix D – Credit Card Response Codes Values</h2>
        <table class="mGrid">

            <tr>
                <th>ResponseCode  </th>
                <th>ResponseMsg </th>
            </tr>
            <tr>
                <td>00  </td>
                <td>APPROVED  </td>
            </tr>
            <tr class="alt">
                <td>01  </td>
                <td>REFER TO CARD ISSUER  </td>
            </tr>
            <tr>
                <td>03  </td>
                <td>INVALID MERCHANT  </td>
            </tr>
            <tr class="alt">
                <td>04  </td>
                <td>PICK UP CARD  </td>
            </tr>
            <tr>
                <td>05  </td>
                <td>DECLINED  </td>
            </tr>
            <tr class="alt">
                <td>13  </td>
                <td>INVALID AMOUNT  </td>
            </tr>
            <tr>
                <td>14  </td>
                <td>INVALID CARD NUMBER  </td>
            </tr>
            <tr class="alt">
                <td>16  </td>
                <td>INVALID_TRANSACTION  </td>
            </tr>
            <tr>
                <td>20  </td>
                <td>TIMEOUT  </td>
            </tr>
            <tr class="alt">
                <td>21  </td>
                <td>AVS ERROR  </td>
            </tr>
            <tr>
                <td>26  </td>
                <td>CVV ERROR  </td>
            </tr>
            <tr class="alt">
                <td>51  </td>
                <td>DECLINED  </td>
            </tr>
            <tr>
                <td>54  </td>
                <td>EXPIRED CARD  </td>
            </tr>
            <tr class="alt">
                <td>55  </td>
                <td>INCORRECT PIN  </td>
            </tr>
            <tr>
                <td>57  </td>
                <td>TRANSACTION NOT PERMITTED BY CARDHOLDER  </td>
            </tr>
            <tr class="alt">
                <td>75  </td>
                <td>EXCESSIVE PIN ATTEMPTS  </td>
            </tr>
            <tr>
                <td>86  </td>
                <td>INVALID_INPUT_DATA  </td>
            </tr>
            <tr class="alt">
                <td>92  </td>
                <td>COMMUNICATION LINK DOWN  </td>
            </tr>

        </table>
    </div>
    <div id="menu_appendix_e" class="display_none">
        <div class="bigspace"></div>
        <h2>Appendix E – ACH Response Status Values</h2>
        <table class="mGrid">

            <tr>
                <th>No.  </th>
                <th>Status Code  </th>
                <th>Description </th>
            </tr>
            <tr>
                <td>1  </td>
                <td>0  </td>
                <td>Denied  </td>
            </tr>
            <tr class="alt">
                <td>2  </td>
                <td>1  </td>
                <td>Approved  </td>
            </tr>
            <tr>
                <td>3  </td>
                <td>2  </td>
                <td>Timeout  </td>
            </tr>
            <tr class="alt">
                <td>4  </td>
                <td>3  </td>
                <td>Cancel  </td>
            </tr>


        </table>
    </div>
    <div id="menu_appendix_f" class="display_none">
        <div class="bigspace"></div>
        <h2>Appendix F – TransTypeID Values</h2>
        <table class="mGrid">
            <tr>
                <th>Type  </th>
                <th>Status Code  </th>
                <th>Description  </th>
            </tr>

            <tr>
                <td>ACH  </td>
                <td>21  </td>
                <td>Credit Checking Return </td>
            </tr>
            <tr class="alt">
                <td>ACH  </td>
                <td>22  </td>
                <td>Credit Checking  </td>
            </tr>
            <tr>
                <td>ACH  </td>
                <td>26  </td>
                <td>Debit Checking Return  </td>
            </tr>
            <tr class="alt">
                <td>ACH  </td>
                <td>27  </td>
                <td>Debit Checking  </td>
            </tr>
            <tr>
                <td>ACH  </td>
                <td>28  </td>
                <td>Pre-Note Checking  </td>
            </tr>
            <tr class="alt">
                <td>ACH  </td>
                <td>31  </td>
                <td>Credit Savings Return  </td>
            </tr>
            <tr>
                <td>ACH  </td>
                <td>32  </td>
                <td>Credit Savings  </td>
            </tr>
            <tr class="alt">
                <td>ACH  </td>
                <td>36  </td>
                <td>Debit Saving Return  </td>
            </tr>
            <tr>
                <td>ACH  </td>
                <td>37  </td>
                <td>Debit Savings  </td>
            </tr>
            <tr class="alt">
                <td>ACH  </td>
                <td>38  </td>
                <td>Pre-Note Savings  </td>
            </tr>
            <tr>
                <td>Credit Card  </td>
                <td>310  </td>
                <td>Auth Only  </td>
            </tr>
            <tr class="alt">
                <td>Credit Card  </td>
                <td>311  </td>
                <td>Settle  </td>
            </tr>
            <tr>
                <td>Credit Card  </td>
                <td>312  </td>
                <td>Sale  </td>
            </tr>
            <tr class="alt">
                <td>Credit Card  </td>
                <td>313  </td>
                <td>Void  </td>
            </tr>
            <tr>
                <td>Credit Card  </td>
                <td>314  </td>
                <td>Credit  </td>
            </tr>
            <tr class="alt">
                <td>Credit Card  </td>
                <td>315  </td>
                <td>CommTest  </td>
            </tr>
            <tr>
                <td>Credit Card  </td>
                <td>316  </td>
                <td>TimeOutReversal  </td>
            </tr>
            <tr class="alt">
                <td>Credit Card  </td>
                <td>317  </td>
                <td>VoidTransaction  </td>
            </tr>
            <tr>
                <td>Credit Card  </td>
                <td>326  </td>
                <td>CreditBlind  </td>
            </tr>


        </table>
    </div>
    <div id="menu_appendix_g" class="display_none">
        <div class="bigspace"></div>
        <h2>Appendix G – TransactionStatusID Values</h2>
        <table class="mGrid">
            <tr>
                <th>Type</th>
                <th>Status Code</th>
                <th>Description</th>
            </tr>
            <tr>
                <td>ACH</td>
                <td>0</td>
                <td>Open</td>
            </tr>
            <tr class="alt">
                <td>ACH</td>
                <td>2</td>
                <td>Batch Pending</td>
            </tr>
            <tr>
                <td>ACH</td>
                <td>3</td>
                <td>Cancel</td>
            </tr>
            <tr class="alt">
                <td>ACH</td>
                <td>4</td>
                <td>Closed</td>
            </tr>
            <tr>
                <td>ACH</td>
                <td>7</td>
                <td>Journal Pending</td>
            </tr>
            <tr class="alt">
                <td>ACH</td>
                <td>9</td>
                <td>Returned</td>
            </tr>
            <tr>
                <td>ACH</td>
                <td>10</td>
                <td>Correction</td>
            </tr>
            <tr class="alt">
                <td>ACH</td>
                <td>11</td>
                <td>Rejected</td>
            </tr>
        </table>
    </div>
</div>
