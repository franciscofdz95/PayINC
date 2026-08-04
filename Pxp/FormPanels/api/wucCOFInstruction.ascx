<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucCOFInstruction.ascx.cs" Inherits="pxp.FormPanels.api.wucCOFInstruction" %>

<div class="firstpad">
    <div class="bigspace"></div>
    <div id="menu_cof_credential_file" class="display_none">
        <h1>Credential-on-File (COF)/Stored Credential Support</h1>
        <strong style="font-size: 1.15em">Introduction</strong>
        <p>Credentials-on-File allows the billing party to store consumer card information for future use. The API user must do this compliantly by following the steps outlined for COF.
        </p>
        <ul>
            <li><p>Cardholder must give permission to store card for future use.</p></li>
            <li><p>The stored credential is only stored through an initial successful transaction, where the InitialTransactionID should be stored by the user.</p></li>
            <li><p>The InitialTransactionID must referenced when StoredCredentialIndicator is ‘Used’.</p></li>
        </ul>
        <br><br>
        <strong style="font-size: 1.15em">Customer vs Merchant Initiated</strong>
        <ul>
            <li><p><span style="text-decoration: underline">Customer initiated</span> - Customer is actively engaged in the order process and can controls the specific scheduled charge.</p></li>
            <li><p><span style="text-decoration: underline">Merchant initiated</span> - Customer isn’t actively engaged but has agreed with the merchant to be charged at a future date, where the merchant controls the schedule of charges.</p></li>
        </ul>
        <strong style="font-size: 1.15em">Stored Credential vs Used Credential</strong>
        <ul>
            <li><p>Considered 'stored' when processing the initial transaction in which you are storing a customer's payment details (customer credentials) in the Customer Vault or other third-party payment storage system.</p>
                <ol style="list-style-type: lower-latin;">
                    <li>Additional Parameters required
                        <ol style="list-style-type: upper-roman;">
                            <li>InitiatedBy</li>
                            <li>StoredCredentialIndicator</li>
                            <li>ScheduleIndicator</li>
                            <li>MarketSegment</li>
                        </ol>
                    </li>
                </ol>
            </li>
        </ul>
        <ul>
            <li><p>Considered 'used' when processing a subsequent or follow-up transaction using the customer payment details (customer credentials) you have already stored to the Customer Vault or third-party payment storage method.</p>
                <ol style="list-style-type: lower-latin;">
                    <li>Additional Parameters required
                        <ol style="list-style-type: upper-roman;">
                            <li>InitiatedBy</li>
                            <li>StoredCredentialIndicator</li>
                            <li>ScheduleIndicator</li>
                            <li>MarketSegment</li>
                        </ol>
                    </li>
                </ol>
            </li>
        </ul>
        <strong style="font-size: 1.15em">Supported COF scenarios:</strong>
        <ul>
            <li>
                <p>Straight Sale/One Time Sale, Unscheduled.</p>
                <ul>
                    <li>Consumer orders product from merchant, ad hoc. The terms and conditions of the order are specific to the order itself. There are no related or subsequent orders related to the ad hoc, unscheduled order. Consumer is in complete control and has not given the merchant permission to bill them in the future.</li>
                </ul>
            </li>
            <li>
                <p>Recurring.</p>
                <ul>
                    <li>Consumer enters into an agreement with the merchant where consumer is expected to be billing on a recurring/regular basis until subscription period ends or cancels.</li>
                </ul>
            </li>
            <li>
                <p>Free Trial.</p>
                <ul>
                    <li>Consumer enters into an agreement with the merchant where consumer tries a product and upon trial period expiry, is expecting to be billing on a recurring/regular basis until subscription period ends or cancels.</li>
                </ul>
            </li>
        </ul>
        <strong style="font-size: 1.15em">Notes:</strong>
        <ul>
            <li><p>COF Fields in API methods are highlighted by double asterisk, **.</p></li>
            <li><p>COF fields are optional however, if submitting as credentials-on-file, ALL COF related fields must be sent with valid values. If COF fields are missing or do not contain the correct value combination, the transaction request will be submitted as a regular, non-credential-on-file transaction.</p></li>
            <li><p>COF is supported on Ecommerce or MOTO at this time.</p></li>
        </ul>
        <h2>Request</h2>
        <table>
            <tbody>
                <tr>
                    <th class="variable">Parameters</th>
                    <th></th>
                    <th>Description</th>
                </tr>
                <tr>
                    <td>InitiatedBy</td>
                    <td>
                        Who initiated the transaction.
                        <br />
                        Values: 'customer' or 'merchant'
                    </td>
                    <td>Required to qualify for COF</td>
                </tr>
                <tr>
                    <td>StoredCredentialIndicator</td>
                    <td>
                        The indicator of the stored credential.
                        <br />
                        Values: 'stored' or 'used'
                        <br />
                        <br />
                        Use 'stored' when processing the initial transaction in which you are storing a customer's payment details (customer credentials) in the Customer Vault or other third-party payment storage system.
                        <br />
                        Use 'used' when processing a subsequent or follow-up transaction using the customer payment details (customer credentials) you have already stored to the Customer Vault or third-party payment storage method.
                    </td>
                    <td>Required to qualify for COF</td>
                </tr>
                <tr>
                    <td>ScheduleIndicator</td>
                    <td>Values: 'Scheduled' or 'Unscheduled'</td>
                    <td>Required to qualify for COF</td>
                </tr>
                <tr>
                    <td>MarketSegment</td>
                    <td>Values: 'Ecommerce' or 'Retail' or 'Moto'</td>
                    <td>Required to qualify for COF</td>
                <tr>
                    <td>InitialTransactionID</td>
                    <td>Original PXP payment gateway transaction id, from the transaction response.</td>
                    <td>
                        InitialTransactionID is required when StoredCredentialIndicator = ‘Used’
                        <br />
                        Transactions sent in without a valid InitialTransactionID where StoredCredentialIndicator = ‘Used’ will be sent to the processor as a regular, non-COF transaction.
                    </td>
                </tr>
            </tbody>
        </table>
        <h2>Response</h2>
        <table>
            <tbody>
                <tr>
                    <th class="variable">Parameters</th>
                    <th></th>
                    <th>Description</th>
                </tr>
                <tr>
                    <td>IsStoredCredentialEnabled</td>
                    <td>Values: True or False</td>
                    <td>
                        Parameter indicating if a transaction was accepted by the processor as credential-on-file (True) or regular transaction (False).
                    </td>
                </tr>
            </tbody>
        </table>
        <h2>Examples:</h2>
        <br />
        <strong style="font-size: 1.15em">Notes:</strong>
        <ul>
            <li>
                <p>Examples provided are the most common credential on file scenarios supported. This does not cover ALL possible scenarios.</p>
            </li>
        </ul>
        <table class="table-examples">
            <tbody>
                <tr>
                    <th class="variable">Case #</th>
                    <th>Scenario Description</th>
                    <th>Example</th>
                    <th>Credential Store Phase</th>
                    <th>Amount</th>
                    <th>CRM Billing Model</th>
                    <th>Billing Method**</th>
                    <th>Initiated By**</th>
                    <th>Stored Credential Indicator**</th>
                    <th>Schedule Indicator**</th>
                    <th>Initial Transaction Id**</th>
                    <th>Market Segment**</th>
                    <th>Is Recurring</th>
                </tr>
                <tr class="row-example-1">
                    <td>1</td>
                    <td>Consumer initiates first txn, then maintains control of re-order, non-recurring.</td>
                    <td>Buying a TV.</td>
                    <td>When storing credential for the first time.</td>
                    <td>$55.00</td>
                    <td>StraightSale</td>
                    <td>NULL</td>
                    <td>Customer</td>
                    <td>Stored</td>
                    <td>Unscheduled</td>
                    <td>NULL</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>0</td>
                </tr>
                <tr class="row-example-1">
                    <td>1a</td>
                    <td>Consumer initiates first txn, then maintains control of re-order, non-recurring.</td>
                    <td>Buying a shirt, separate from the TV order.</td>
                    <td>Subsequent transaction with already stored .</td>
                    <td>$10.00</td>
                    <td>StraightSale</td>
                    <td>NULL</td>
                    <td>Customer</td>
                    <td>Used</td>
                    <td>Unscheduled</td>
                    <td>NULL</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>0</td>
                </tr>
                <tr class="row-example-2">
                    <td>2</td>
                    <td>Consumer initiates free trial, then merchant maintains rebills.</td>
                    <td>Consumer consents to free trial for 'T Shirts'.</td>
                    <td>Storing Credentials for the first time.</td>
                    <td>$6.25</td>
                    <td>Freetrial</td>
                    <td>initial_recurring</td>
                    <td>Customer</td>
                    <td>Stored</td>
                    <td>Unscheduled</td>
                    <td>NULL</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>0</td>
                </tr>
                <tr class="row-example-2">
                    <td>2a</td>
                    <td>Consumer initiates free trial, then merchant maintains rebills.</td>
                    <td>Company 'T Shirts' charges cardholder on a recurring basis with stored credentials.</td>
                    <td>Recurring – subsequent transaction with already stored credential on file.</td>
                    <td>$55.11</td>
                    <td>Freetrial</td>
                    <td>firstrecurring</td>
                    <td>Merchant</td>
                    <td>Used</td>
                    <td>Scheduled</td>
                    <td>Required</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>1</td>
                </tr>
                <tr class="row-example-2">
                    <td>2b</td>
                    <td>Consumer initiates free trial, then merchant maintains rebills.</td>
                    <td>Company 'T Shirts' charges cardholder on a recurring basis with stored credentials.</td>
                    <td>Recurring – subsequent transaction with already stored credential on file.</td>
                    <td>$55.11</td>
                    <td>Freetrial</td>
                    <td>recurring</td>
                    <td>Merchant</td>
                    <td>Used</td>
                    <td>Scheduled</td>
                    <td>Required</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>1</td>
                </tr>
                <tr class="row-example-1">
                    <td>3</td>
                    <td>Consumer initiates order where, then merchant maintains re-order, but order is spontaneous and separate.</td>
                    <td>Consumer opts into a gym membership with initiation fees.</td>
                    <td>Unscheduled – first transaction.</td>
                    <td>$87.44</td>
                    <td>Recurring</td>
                    <td>
                        initial_recurring
                        <br />
                        NULL
                    </td>
                    <td>Customer</td>
                    <td>Stored</td>
                    <td>Unscheduled</td>
                    <td>NULL</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>0</td>
                </tr>
                <tr class="row-example-1">
                    <td>3a</td>
                    <td>Consumer initiates order where, then merchant maintains re-order, but order is spontaneous and separate.</td>
                    <td>Gym company charges consumer for a gym add-on, palates one-time special, NON recurring.</td>
                    <td>Unscheduled – subsequent transaction with already stored credential on file.</td>
                    <td>$11.44</td>
                    <td>Recurring</td>
                    <td>
                        recurring
                        <br />
                        firstrecurring
                    </td>
                    <td>Merchant</td>
                    <td>Used</td>
                    <td>Unscheduled</td>
                    <td>Required</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>1</td>
                </tr>
                <tr class="row-example-2">
                    <td>4</td>
                    <td>Consumer initiates order and agrees to terms where they are billed at a fixed amount and frequency, the merchant maintains first order and rebills.</td>
                    <td>Consumer locks into a $30 monthly subscription of beef products at Stanley’s Meat Mart. Consumer is scheduled to be billed exactly $30 a month every month until the subscription expires/cancels.</td>
                    <td>Storing Credentials for the first time (Can be Ecommerce or MOTO).</td>
                    <td>$30.00</td>
                    <td>Recurring</td>
                    <td>initial_recurring</td>
                    <td>Customer</td>
                    <td>Stored</td>
                    <td>Unscheduled</td>
                    <td>NULL</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>0</td>
                </tr>
                <tr class="row-example-2">
                    <td>4a</td>
                    <td>Consumer initiates order and agrees to terms where they are billed at a fixed amount and frequency, the merchant maintains first order and rebills.</td>
                    <td>Consumer locks into a $30 monthly subscription of beef products at Stanley’s Meat Mart. Consumer is scheduled to be billed exactly $30 a month every month until the subscription expires/cancels.</td>
                    <td>First Recurring - using credentials that were previously stored.</td>
                    <td>$30.00</td>
                    <td>Recurring</td>
                    <td>firstrecurring</td>
                    <td>Merchant</td>
                    <td>Used</td>
                    <td>Scheduled</td>
                    <td>Required</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>1</td>
                </tr>
                <tr class="row-example-2">
                    <td>4b</td>
                    <td>Consumer initiates order and agrees to terms where they are billed at a fixed amount and frequency, the merchant maintains first order and rebills.</td>
                    <td>Consumer locks into a $30 monthly subscription of beef products at Stanley’s Meat Mart. Consumer is scheduled to be billed exactly $30 a month every month until the subscription expires/cancels.</td>
                    <td>Subsequent Recurring – using credentials that were previously stored.</td>
                    <td>$30.00</td>
                    <td>Recurring</td>
                    <td>recurring</td>
                    <td>Merchant</td>
                    <td>Used</td>
                    <td>Scheduled</td>
                    <td>Required</td>
                    <td>
                        Ecommerce
                        <br />
                        Moto
                    </td>
                    <td>1</td>
                </tr>
            </tbody>
        </table>
    </div>
</div>