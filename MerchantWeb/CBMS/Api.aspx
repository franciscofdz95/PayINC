<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Api.aspx.cs" Inherits="MerchantWeb.CBMS.Api" %>

<%@ Register Src="../ucontrol/wucApiSection.ascx" TagName="wucApiSection" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CBMS API</title>

    <link type='text/css' href='../App_Themes/Blue/Blue.css' rel='stylesheet' />
    <link rel="stylesheet" href="../css/bootstrap.css" />



    <style type="text/css">
        #fixedmenu
        {
            position: fixed;
            left: 0px;
            top: 0px;
            padding-right: 20px;
            padding-left: 10px;
        }

            #fixedmenu li a:hover
            {
                color: red;
            }

            #fixedmenu li.active a
            {
                color: green;
            }

        .bigspace
        {
            height: 100px;
        }

        #globalapi table
        {
            border: solid 1px #ababab;
        }

        #globalapi th
        {
            font-weight: bold;
            padding: 5px;
            text-align: left;
        }

        #globalapi td
        {
            padding: 5px;
            text-align: left;
            border: solid 1px #ababab;
        }

        #globalapi h2
        {
            font-size: 22px;
            font-weight: bold;
            border-bottom: solid 1px #ababab;
        }

        #globalapi h3
        {
            font-size: 18px;
            font-weight: bold;
        }

        .fakeh3
        {
            font-weight: bold;
            display: block;
            margin-top: 10px;
            padding-top: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">



        <div class="container-fluid">
            <div class="row">
                <div class="span3">


                    <div id="fixedmenu">
                        <h1>CBMS API
                        </h1>
                        <ul>
                            <li><a href="#menu_overview">Overview</a></li>

                            <li><a href='#menu_documentationstandards'>Documentation Standards</a>
                                <ul>
                                    <li><a href='#menu_requiredfields'>Required Fields</a></li>
                                    <li><a href='#menu_datatypes'>Data Types</a></li>
                                </ul>
                            </li>

                            <li><a href='#menu_apistandards'>API Standards</a>

                                <ul>
                                    <li><a href='#menu_httpversionsupport'>HTTP Version Support</a></li>
                                    <li><a href='#menu_apiurl'>API URL</a></li>
                                    <li><a href='#menu_encoding'>Encoding</a></li>
                                    <li><a href='#menu_authentication'>Authentication</a></li>
                                    <li><a href='#menu_responses'>HTTP Responses</a></li>


                                </ul>
                            </li>

                            <li><a href='#menu_searching'>Searching</a>
                            </li>

                            <li><a href='#menu_queues'>Queues</a>
                                <ul>
                                    <li><a href='#menu_new'>New</a></li>
                                    <li><a href='#menu_working'>Working</a></li>
                                    <li><a href='#menu_senttobank'>Sent to Bank</a></li>
                                    <li><a href='#menu_won'>Won</a></li>
                                    <li><a href='#menu_lost'>Lost</a></li>
                                    <li><a href='#menu_accepted'>Accepted</a></li>

                                </ul>
                            </li>

                            <li><a href='#menu_cases'>Cases</a>
                                <ul>
                                    <li><a href='#menu_viewcase'>View Case</a></li>
                                    <li><a href='#menu_disputecase'>Dispute Case</a></li>
                                    <li><a href='#menu_acceptcase'>Accept Case</a></li>
                                    <li><a href='#menu_updatecase'>Update Case</a></li>
                                    <li><a href='#menu_submitcase'>Submit Case</a></li>
                                    <li><a href='#menu_viewcasedocument'>View Case Document</a></li>

                                </ul>
                            </li>

                            <li><a href='#menu_documenthandling'>Document Handling</a>
                                <ul>
                                    <li><a href='#menu_getfilelisting'>Get file listings</a></li>
                                    <li><a href='#menu_addafile'>Add a file</a></li>
                                    <li><a href='#menu_getfilebinary'>Get file binary</a></li>
                                    <li><a href='#menu_deleteafile'>Delete a file</a></li>
                                    <li><a href='#menu_getfileinfo'>Get File Info</a></li>
                                    <li><a href='#menu_updatefileinfo'>Update File Info</a></li>

                                </ul>
                            </li>

                            <li><a href='#menu_errorresponses'>Error Responses</a></li>

                            <li><a href='#menu_integrationtesting'>Integration Testing</a></li>

                            <li><a href='#menu_reference'>Reference</a></li>


                        </ul>

                    </div>


                </div>
                <div class="span10" id="globalapi" data-target="#fixedmenu" data-spy="scroll">

                    <h2 id="menu_overview">Overview</h2>
                    <p>
                        The Chargeback Management System (CBMS) API enables merchants to effectively handle their chargeback dispute and retrieval cases. 
                    </p>
                    <p>
                        The entire chargeback dispute effort can be controlled from the API
                    </p>


                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h2 id="menu_documentationstandards">Documentation Standards</h2>

                    <h3 id="menu_requiredfields">Required Fields</h3>

                    <table class='mGrid'>
                        <tr>
                            <th>Code</th>
                            <th>Name</th>
                            <th>Description</th>

                        </tr>

                        <tr>
                            <td>Y</td>
                            <td>Required</td>
                            <td>Required to process transaction.</td>

                        </tr>
                        <tr class='alt'>
                            <td>N</td>
                            <td>Not Required</td>
                            <td>Not Required to process transaction.</td>

                        </tr>
                        <tr>
                            <td>R</td>
                            <td>Recommended</td>
                            <td>Field is recommended for advanced processing such as address verification, cardholder verification and fraud scoring.</td>

                        </tr>
                        <tr class='alt'>
                            <td>C</td>
                            <td>Conditional</td>
                            <td>Field is conditionally required based on the transaction type.</td>

                        </tr>

                    </table>

                    <h3 id="menu_datatypes">Data Types</h3>
                    <table class='mGrid'>
                        <tr>

                            <th>Name</th>
                            <th>Description</th>
                            <th>Example</th>

                        </tr>

                        <tr>

                            <td>Decimal</td>
                            <td>Only decimals are allowed.</td>
                            <td><i>3.14</i> or <i>4.0</i></td>

                        </tr>
                        <tr class='alt'>

                            <td>String</td>
                            <td>Alpha and Numeric data is allowed.</td>
                            <td><i>Hello world</i></td>
                        </tr>
                        <tr>

                            <td>Number</td>
                            <td>Only numeric data is allowed.</td>
                            <td><i>100</i> or <i>2</i></td>

                        </tr>


                        <tr class='alt'>

                            <td>Boolean</td>
                            <td>Boolean values only</td>
                            <td><i>1</i> or <i>0</i></td>
                        </tr>


                    </table>

                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>


                    <h2 id="menu_apistandards">API Standards</h2>

                    <p>
                        The CBMS API follows a RESTful API Implementation. The API enables synchronous processing of requests leveraging the HTTP Status Codes to indicate how the system is handling the request.
Successful synchronous requests will result in a HTTP Status of 200 returned on the response. 
                    </p>

                    <h3 id="menu_httpversionsupport">HTTP Version Support</h3>
                    <p>
                        The CBMS API supports HTTP/1.1 calls only
                    </p>

                    <h3 id="menu_apiurl">API URL</h3>

                    <p>
                        Partner will integrate to the following CBMS Endpoint URL. The version of the API is included as part of the URL.
                    </p>
                    <ul>
                        <li>https://www.merituspayment.com/cbmsapi/</li>
                    </ul>

                    <p>
                        Example URL to view a case
                    </p>

                    <ul>
                        <li>https://www.merituspayment.com/cbmsapi/v1/case/123456</li>

                    </ul>




                    <h3 id="menu_encoding">Encoding</h3>
                    <p>
                        UTF-8 encoding will be used on all messaging.
                    </p>

                    <h3 id="menu_authentication">Authentication</h3>

                    <p>
                        API requests are authorized using Basic Authorization. The header parameter will contain a Base64 encoded representation of the Partner's assigned MerchantID:MerchantKey credential. This credential is allocated during account setup and will be provided to the Merchant.
                    </p>
                    <p>
                        All requests must be made over HTTPS.
                    </p>
                    <p>
                        If authentication fails, then an HTTP Status of <b>401 (Unauthorized)</b> will be returned.
                    </p>


                    <%--                    When the user agent wants to send the server authentication credentials it may use the Authorization header.[7]
The Authorization header is constructed as follows:[8]
Username and password are combined into a string "username:password"
The resulting string literal is then encoded using Base64
The authorization method and a space i.e. "Basic " is then put before the encoded string.
For example, if the user agent uses 'Aladdin' as the username and 'open sesame' as the password then the header is formed as follows:.
Authorization: Basic QWxhZGRpbjpvcGVuIHNlc2FtBmU=--%>



                    <h3 id="menu_responses">HTTP Responses</h3>
                    <p>
                        All responses are of Mime Type: <b>application/json</b>
                    </p>
                    <p>
                        All requests that success will return an HTTP Status of <b>200 (OK)</b>
                    </p>
                    <p>
                        If authorization fails, then an HTTP Status of <b>401 (Unauthorized)</b> will be returned.
                    </p>
                    <p>
                        All requests that fail will return an HTTP Status of <b>400 (Bad Request)</b>.
                    </p>
                    <p>
                        See Section <a href='#menu_errorresponses'>Error Responses</a> for a detailed list of possible errors.
                    </p>




                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h2 id="menu_searching">Searching</h2>
                    <uc1:wucApiSection ID="wucApiSearch" runat="server" />


                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>


                    <h2 id="menu_queues">Queues</h2>
                    <h3 id="menu_new">New</h3>
                    <uc1:wucApiSection ID="wucApiQueueNew" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>


                    <h3 id="menu_working">Working</h3>
                    <uc1:wucApiSection ID="wucApiQueueWorking" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_senttobank">Sent to Bank</h3>
                    <uc1:wucApiSection ID="wucApiQueueSent" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_won">Won</h3>
                    <uc1:wucApiSection ID="wucApiQueueWon" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_lost">Lost</h3>
                    <uc1:wucApiSection ID="wucApiQueueLost" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_accepted">Accepted</h3>
                    <uc1:wucApiSection ID="wucApiQueueAccepted" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>




                    <h2 id="menu_cases">Cases</h2>

                    <h3 id="menu_viewcase">View Case</h3>
                    <uc1:wucApiSection ID="wucApiCasesView" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_disputecase">Dispute Case</h3>
                    <uc1:wucApiSection ID="wucApiCasesDispute" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_acceptcase">Accept Case</h3>
                    <uc1:wucApiSection ID="wucApiCasesAccept" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_updatecase">Update Case</h3>
                    <p>
                        <b>Content-Type:</b> application/x-www-form-urlencoded 
                    </p>
                    <uc1:wucApiSection ID="wucApiCasesUpdate" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>



                    <h3 id="menu_submitcase">Submit Case</h3>
                    <uc1:wucApiSection ID="wucApiCasesSubmit" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_viewcasedocument">View Case Document</h3>
                    <uc1:wucApiSection ID="wucApiCasesViewCaseDoc" runat="server" />
                    <h3>Response</h3>
                    <p>
                        On Success: HTTP Status (200) OK. Returns back the PDF Document in binary. Mimetype: <b>Application/PDF</b>
                    </p>
                    <p>
                        On Error: HTTP Status: 400 (Bad Request). See Error Responses
                    </p>

                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>


                    <h2 id="menu_documenthandling">Document Handling</h2>


                    <h3 id="menu_getfilelisting">Get file listings</h3>
                    <uc1:wucApiSection ID="wucApiGetFileListing" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_addafile">Add a file</h3>
                    <p>
                        You can only upload a file to a case with CBCaseStatusID of 1 (Pending)
                    </p>
                    <p>
                        <b>Content-Type:</b> application/x-www-form-urlencoded 
                    </p>
                    <uc1:wucApiSection ID="wucApiAddAFile" runat="server" />



                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_getfilebinary">Get file binary</h3>
                    <uc1:wucApiSection ID="wucApiGetFileBinary" runat="server" />
                    <h3>Response</h3>
                    <p>
                        Returns back the document in binary format. The mimetype will be the original mimetype determined on upload.
                    </p>
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_deleteafile">Delete a file</h3>
                    <uc1:wucApiSection ID="wucApiDeleteAFile" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_getfileinfo">Get File Info</h3>
                    <uc1:wucApiSection ID="wucApiGetFileInfo" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                    <h3 id="menu_updatefileinfo">Update File Info</h3>
                    <uc1:wucApiSection ID="wucApiUpdateFileInfo" runat="server" />
                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>




                    <h2 id="menu_errorresponses">Error Responses</h2>
                    <br />
                    <p>
                        A failed request will result in an HTTP Status of 400 (Bad Request). Below is a sample error response:
                    </p>

                    <pre>
{
    CBCaseID: "22332"
    RequestDate: "8/26/2013 10:20:44"
    MerchantID: "8888888888888888"
    StatusID: "424"
    StatusName: "CaseNotFound"
    StatusDesc: "Case not found"
}</pre>
                    <br />
                    <br />
                    <p>
                        If the request returns an HTTP Status of 400 (Bad Request), then there will be a StatusID field within the message describing the error.
                    </p>


                    <table class='mGrid'>
                        <tr>
                            <th>StatusID</th>
                            <th>StatusName</th>
                            <th>StatusDesc</th>
                            <th>Actions to Take</th>
                        </tr>
                        <tr>
                            <td>400</td>
                            <td>BadRequest
                            </td>
                            <td>Http spec for bad request
                            </td>
                            <td></td>
                        </tr>

                        <tr class='alt'>
                            <td>421 </td>
                            <td>ParseError </td>
                            <td>Could not parse values sent in by merchant </td>
                            <td>Invalid parameters passed in</td>
                        </tr>


                        <tr>
                            <td>422 </td>
                            <td>InvalidParameterType </td>
                            <td>the value passed in does not match the type descrtion in apiparam </td>
                            <td></td>
                        </tr>

                        <tr class='alt'>
                            <td>423 </td>
                            <td>ConditionsNotMet </td>
                            <td>the required conditions were not sufficiently met to perform this operation </td>
                            <td></td>
                        </tr>

                        <tr>
                            <td>424 </td>
                            <td>CaseNotFound </td>
                            <td>the specified case for this merchant could not be found </td>
                            <td></td>
                        </tr>


                        <tr class='alt'>
                            <td>425 </td>
                            <td>FileReturnError </td>
                            <td>Error returning file </td>
                            <td></td>
                        </tr>

                        <tr>
                            <td>426 </td>
                            <td>FileDeleteError </td>
                            <td>Error Deleting File </td>
                            <td></td>
                        </tr>

                        <tr class='alt'>
                            <td>427 </td>
                            <td>FileUpdateError </td>
                            <td>Could not update file </td>
                            <td></td>
                        </tr>

                        <tr>
                            <td>428 </td>
                            <td>FileUploadError </td>
                            <td>Could not upload file(s) </td>
                            <td></td>
                        </tr>


                        <tr class='alt'>
                            <td>429 </td>
                            <td>FaxDeliveryFailed </td>
                            <td>Fax Delivery Failed </td>
                            <td></td>
                        </tr>



                    </table>





                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>
                    <h2 id="menu_integrationtesting">Integration Testing</h2>

                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>


                    <h2 id="menu_reference">Reference</h2>


                    <br />
                    <br />
                    <p id="ref_amountoperator"><b>AmountOperator Options</b></p>

                    <table class="mGrid">
                        <tr>
                            <th>Value</th>
                            <th>Description</th>
                        </tr>
                        <tr class="alt">
                            <td>1</td>
                            <td>Less Than (&lt;) </td>
                        </tr>
                        <tr>
                            <td>2</td>
                            <td>Less Than or Equal To (&lt;=) </td>
                        </tr>
                        <tr class="alt">
                            <td>3</td>
                            <td>Equal To (=) </td>
                        </tr>
                        <tr>
                            <td>4</td>
                            <td>Greater Than or Equal To (&gt;=) </td>
                        </tr>
                        <tr class="alt">
                            <td>5</td>
                            <td>Greater Than (&gt;) </td>
                        </tr>

                    </table>

                    <br />
                    <br />
                    <p id="ref_sortorder"><b>SortOrder Options</b></p>

                    <table class="mGrid">
                        <tr>
                            <td>REPORTDATE</td>
                        </tr>
                        <tr>
                            <td class='alt'>TRANSDATE</td>
                        </tr>
                        <tr>
                            <td>CASEDATE</td>
                        </tr>
                        <tr>
                            <td class='alt'>AUTHCODE</td>
                        </tr>
                        <tr>
                            <td>CBTYPEDESCRIPTION</td>
                        </tr>
                        <tr>
                            <td class='alt'>CBREASONCODENAME</td>
                        </tr>
                        <tr>
                            <td>CBTRANSTYPENAME</td>
                        </tr>
                        <tr>
                            <td class='alt'>CARDTYPE</td>
                        </tr>
                        <tr>
                            <td>CBTYPE</td>
                        </tr>
                        <tr>
                            <td class='alt'>CARDNUMBER</td>
                        </tr>
                        <tr>
                            <td>CBAMOUNT</td>
                        </tr>
                        <tr>
                            <td class='alt'>CBAMOUNT2</td>
                        </tr>
                        <tr>
                            <td>RESPONDBYDATE</td>
                        </tr>
                        <tr>
                            <td class='alt'>CBCASESTATUSID</td>
                        </tr>
                        <tr>
                            <td>CBSEQUENCENUMBER</td>
                        </tr>
                        <tr>
                            <td class='alt'>RESPONDBYDATE2</td>
                        </tr>

                    </table>

                    <br />
                    <br />
                    <p id="ref_sortdirection"><b>SortDirection Options:</b></p>


                    <table class="mGrid">
                        <tr>
                            <th>Value</th>
                            <th>Direction</th>
                        </tr>
                        <tr class=''>
                            <td>0</td>
                            <td>Ascending</td>
                        </tr>
                        <tr class='alt'>
                            <td>1</td>
                            <td>Descending</td>
                        </tr>
                    </table>

                    <br />
                    <br />
                    <p id="ref_cardtype"><b>CardType Options:</b></p>

                    <table class="mGrid">
                        <tr>
                            <th>Value  </th>
                            <th>Card Type  </th>
                        </tr>
                        <tr>
                            <td>1 </td>
                            <td>Visa </td>
                        </tr>
                        <tr class="alt">
                            <td>2 </td>
                            <td>MasterCard	 </td>
                        </tr>
                        <tr>
                            <td>3 </td>
                            <td>American Express	 </td>
                        </tr>
                        <tr class="alt">
                            <td>4 </td>
                            <td>Discover </td>
                        </tr>
                        <tr>
                            <td>6 </td>
                            <td>Diner's Club </td>
                        </tr>
                        <tr class="alt">
                            <td>7 </td>
                            <td>JCB </td>
                        </tr>

                    </table>

                    <br />
                    <br />
                    <p id="ref_cbtranstype"><b>CBTransType Options:</b></p>

                    <table class="mGrid">
                        <tr>
                            <th>Value</th>
                            <th>Description</th>
                        </tr>
                        <tr class=''>
                            <td>1  </td>
                            <td>Sale             </td>
                        </tr>
                        <tr class='alt'>
                            <td>2  </td>
                            <td>Return           </td>
                        </tr>
                        <tr class=''>
                            <td>3  </td>
                            <td>Cash Advance     </td>
                        </tr>
                    </table>


                    <br />
                    <br />
                    <p id="ref_cbtype"><b>CBType Options:</b></p>

                    <table class="mGrid">
                        <tr>
                            <th>Value</th>
                            <th>Description</th>
                        </tr>
                        <tr class=''>
                            <td>1 </td>
                            <td>First Chargeback </td>
                        </tr>
                        <tr class='alt'>
                            <td>2 </td>
                            <td>Second Presentment </td>
                        </tr>
                        <tr class=''>
                            <td>3  </td>
                            <td>Arbitration Chargeback </td>
                        </tr>
                    </table>


                    <br />
                    <br />
                    <p id="ref_datesearchby"><b>DateSearchBy Options:</b></p>

                    <table class="mGrid">
                        <tr>
                            <th>Value</th>
                            <th>Description</th>
                        </tr>
                        <tr class=''>
                            <td>ReportDate  </td>
                            <td>Date Entered System  </td>
                        </tr>
                        <tr class='alt'>
                            <td>TransDate  </td>
                            <td>Date of original sale  </td>
                        </tr>
                        <tr class=''>
                            <td>RespondByDate  </td>
                            <td>Respond By Date  </td>
                        </tr>
                        <tr class='alt'>
                            <td>CaseDate  </td>
                            <td>Date Inserted into CBMS  </td>
                        </tr>
                    </table>



                    <br />
                    <br />
                    <p id="ref_recordtype"><b>RecordType Options:</b></p>

                    <table class="mGrid">
                        <tr>
                            <th>Value</th>
                            <th>Description</th>
                        </tr>
                        <tr class=''>
                            <td>C  </td>
                            <td>Chargebacks Only  </td>
                        </tr>
                        <tr class='alt'>
                            <td>R  </td>
                            <td>Retrievals Only  </td>
                        </tr>
                        <tr class=''>
                            <td>B  </td>
                            <td>Both Chargebacks and Retrievals  </td>
                        </tr>
                    </table>

                    <br />
                    <br />
                    <p id="ref_cbreasoncode"><b>CBReasonCode Options:</b></p>


                    <table class="mGrid">
                        <tr>
                            <th>Value</th>
                            <th>Card Type</th>
                            <th>Name</th>
                            <th>Description</th>
                        </tr>
                        <tr class="alt">
                            <td>AL</td>
                            <td>DIS </td>
                            <td>Cardholder challenges</td>
                            <td>Cardholder challenges the validity of an airline Card Sale.</td>
                        </tr>
                        <tr>
                            <td>AP</td>
                            <td>DIS </td>
                            <td>Cardholder challenges</td>
                            <td>Cardholder challenges the validity of multiple Recurring Payments Card Sales after expiration or cancellation of the Recurring Payments Plan agreement.</td>
                        </tr>
                        <tr class="alt">
                            <td>AW</td>
                            <td>DIS </td>
                            <td>Challenge amount</td>
                            <td>Cardholder alleges that the amount of a Card Transaction was altered without the Cardholder’s consent or direction. </td>
                        </tr>
                        <tr>
                            <td>CA</td>
                            <td>DIS </td>
                            <td>Cash over transactions</td>
                            <td>Cardholder challenges the validity of a Cash Advance or Cash Over transaction, other than a Discover Network ATM Transaction.</td>
                        </tr>
                        <tr class="alt">
                            <td>CD</td>
                            <td>DIS </td>
                            <td>Wrong transactio type</td>
                            <td>Cardholder challenges the validity of a Card Transaction because the transaction should have resulted in a Credit rather than a Card Sale.</td>
                        </tr>
                        <tr>
                            <td>CR</td>
                            <td>DIS </td>
                            <td>Reservation cancelled</td>
                            <td>Cardholder challenges the validity of a Card Transaction because the Cardholder cancelled the underlying reservation with the Merchant.</td>
                        </tr>
                        <tr class="alt">
                            <td>DA</td>
                            <td>DIS </td>
                            <td>Declined Authorization</td>
                            <td>Issuer challenges the validity of a Card Sale because the Merchant received a declined Authorization Response and the Issuer cannot collect the Card Sale amount from the Cardholder.</td>
                        </tr>
                        <tr>
                            <td>DP</td>
                            <td>DIS </td>
                            <td>Duplicate processing</td>
                            <td>Cardholder alleges that a single Card Sale was posted more than once to the Cardholder’s Account.</td>
                        </tr>
                        <tr class="alt">
                            <td>DP1</td>
                            <td>DIS </td>
                            <td>ATM Duplicate Processing</td>
                            <td>ATM Duplicate Processing</td>
                        </tr>
                        <tr>
                            <td>EX</td>
                            <td>DIS </td>
                            <td>Card Expired</td>
                            <td>Cardholder or Issuer challenges the validity of a Card Sale because the Card had expired at the time the Card Sale was processed. </td>
                        </tr>
                        <tr class="alt">
                            <td>IC</td>
                            <td>DIS </td>
                            <td>Missing card imprint</td>
                            <td>Cardholder or Issuer disputes a Card Sale because Transaction Documentation received in response to a Ticket Retrieval Request is either illegible or is missing a valid legible Card imprint.</td>
                        </tr>
                        <tr>
                            <td>IN</td>
                            <td>DIS </td>
                            <td>Issuer disputes</td>
                            <td>Issuer disputes a Card Transaction because the Card Number provided by the Merchant is not valid. Issuer must provide valid legible proof that the Card Number is neither assigned nor valid.</td>
                        </tr>
                        <tr class="alt">
                            <td>IS</td>
                            <td>DIS </td>
                            <td>No signature</td>
                            <td>Cardholder or Issuer disputes a Card Sale because Transaction Documentation received in response to a Ticket Retrieval Request does not include a valid legible Cardholder signature.</td>
                        </tr>
                        <tr>
                            <td>LP</td>
                            <td>DIS </td>
                            <td>Issuer disputes</td>
                            <td>Cardholder or Issuer disputes a Card Sale because the Acquirer or Merchant submitted Sales Data for the Card Sale more than 30 calendar days after the Authorization Request.</td>
                        </tr>
                        <tr class="alt">
                            <td>N</td>
                            <td>DIS </td>
                            <td>Discover Network ATM Tran</td>
                            <td>Discover Network ATM Transaction - No Funds Dispensed</td>
                        </tr>
                        <tr>
                            <td>NA</td>
                            <td>DIS </td>
                            <td>Issuer disputes</td>
                            <td>Issuer disputes a Card Sale because the Merchant did not obtain a positive Authorization Response and the Issuer cannot collect the Card Sale amount from the Cardholder.</td>
                        </tr>
                        <tr class="alt">
                            <td>NC</td>
                            <td>DIS </td>
                            <td>Cardholder dispute - not </td>
                            <td>Cardholder challenges the validity of a Card Sale and no other Reason Code applies.</td>
                        </tr>
                        <tr>
                            <td>NR</td>
                            <td>DIS </td>
                            <td>Non-Response to Ticket Re</td>
                            <td>Non-Response to Ticket Retrieval Request</td>
                        </tr>
                        <tr class="alt">
                            <td>P</td>
                            <td>DIS </td>
                            <td>Discover Network ATM Tran</td>
                            <td>Discover Network ATM Transaction - Partial Funds Dispensed</td>
                        </tr>
                        <tr>
                            <td>RG</td>
                            <td>DIS </td>
                            <td>Cardholder dispute - not </td>
                            <td>Cardholder challenges the validity of a Card Sale due to non-receipt of goods and/or services.</td>
                        </tr>
                        <tr class="alt">
                            <td>RM</td>
                            <td>DIS </td>
                            <td>Services or Merchandise N</td>
                            <td>Cardholder challenges the validity of a Card Sale because the goods and/or services delivered by the Merchant were not of the quality or condition agreed upon.</td>
                        </tr>
                        <tr>
                            <td>RN</td>
                            <td>DIS </td>
                            <td>Credit Not Processed</td>
                            <td>Cardholder alleges that an expected Credit from the Merchant was not received or was insufficient in amount</td>
                        </tr>
                        <tr class="alt">
                            <td>RN1</td>
                            <td>DIS </td>
                            <td>Additional Credit Request</td>
                            <td>Additional Credit Requested</td>
                        </tr>
                        <tr>
                            <td>RN2</td>
                            <td>DIS </td>
                            <td>Credit Not Processed</td>
                            <td>Credit Not Processed</td>
                        </tr>
                        <tr class="alt">
                            <td>SV</td>
                            <td>DIS </td>
                            <td>Issuer disputes</td>
                            <td>Cardholder or Issuer disputes a Prepaid Gift Card Transaction because the Merchant did not obtain a positive Authorization Response for the total amount of the disputed Card Sale.</td>
                        </tr>
                        <tr>
                            <td>TF</td>
                            <td>DIS </td>
                            <td>Non compliance</td>
                            <td>Discover Network initiates a Chargeback of a Card Transaction because the Acquirer or Merchant did not comply with the applicable Operating Regulations.</td>
                        </tr>
                        <tr class="alt">
                            <td>TNM</td>
                            <td>DIS </td>
                            <td>ATM – Cardholder does not</td>
                            <td>Cardholder challenges the validity of the Cash Advance because the Cardholder does not recognize the transaction billed to the Account</td>
                        </tr>
                        <tr>
                            <td>UA01</td>
                            <td>DIS </td>
                            <td>No Authorization</td>
                            <td>No Authorization</td>
                        </tr>
                        <tr class="alt">
                            <td>UA02</td>
                            <td>DIS </td>
                            <td>Declined Authorization</td>
                            <td>Declined Authorization</td>
                        </tr>
                        <tr>
                            <td>UA03</td>
                            <td>DIS </td>
                            <td>Sale Exceeds Authorizatio</td>
                            <td>Sale Exceeds Authorization Amount</td>
                        </tr>
                        <tr class="alt">
                            <td>UA10</td>
                            <td>DIS </td>
                            <td>Request Receipt</td>
                            <td>Request Transaction Receipt for Swiped Card Transaction.</td>
                        </tr>
                        <tr>
                            <td>UA11</td>
                            <td>DIS </td>
                            <td>Swiped Card Transaction -</td>
                            <td>Swiped Card Transaction - No Signature</td>
                            <tr class="alt">
                            </tr>
                            <td>UA12</td>
                            <td>DIS </td>
                            <td>Swiped Card Transaction -</td>
                            <td>Swiped Card Transaction - Invalid Signature</td>
                        </tr>
                        <tr>
                            <td>UA18</td>
                            <td>DIS </td>
                            <td>Swiped Card Transaction -</td>
                            <td>Swiped Card Transaction - Illegible Copy</td>
                        </tr>
                        <tr class="alt">
                            <td>UA20</td>
                            <td>DIS </td>
                            <td>Request Documentation</td>
                            <td>Request Transaction Documentation for Keyed Card Transaction.</td>
                        </tr>
                        <tr>
                            <td>UA21</td>
                            <td>DIS </td>
                            <td>Keyed Card Transaction - </td>
                            <td>Keyed Card Transaction - No Signature</td>
                        </tr>
                        <tr class="alt">
                            <td>UA22</td>
                            <td>DIS </td>
                            <td>Keyed Card Transaction - </td>
                            <td>Keyed Card Transaction - Invalid Signature</td>
                        </tr>
                        <tr>
                            <td>UA23</td>
                            <td>DIS </td>
                            <td>Keyed Card Transaction - </td>
                            <td>Keyed Card Transaction - Invalid Imprint</td>
                        </tr>
                        <tr class="alt">
                            <td>UA28</td>
                            <td>DIS </td>
                            <td>Keyed Card Transaction - </td>
                            <td>Keyed Card Transaction - Illegible Copy</td>
                        </tr>
                        <tr>
                            <td>UA30</td>
                            <td>DIS </td>
                            <td>Request Documentation</td>
                            <td>Request Transaction Documentation for Card Not Present Card Transaction.</td>
                        </tr>
                        <tr class="alt">
                            <td>UA31</td>
                            <td>DIS </td>
                            <td>Invalid Proof of Delivery</td>
                            <td>Card Not Present Card Transaction – Invalid Proof of Delivery obtained by Acquirer or Merchant</td>
                        </tr>
                        <tr>
                            <td>UA32</td>
                            <td>DIS </td>
                            <td>Cardholder disputes</td>
                            <td>Cardholder or Issuer challenges the validity of a Card Not Present Card Transaction.</td>
                        </tr>
                        <tr class="alt">
                            <td>UA38</td>
                            <td>DIS </td>
                            <td>Card Not Present Card Tra</td>
                            <td>Card Not Present Card Transaction  - Illegible Copy</td>
                        </tr>
                        <tr>
                            <td>UA99</td>
                            <td>DIS </td>
                            <td>Non Compliance with Opera</td>
                            <td>Non Compliance with Operating Regulations</td>
                        </tr>
                        <tr class="alt">
                            <td>2000</td>
                            <td>MC  </td>
                            <td>General; Invalid chargeba</td>
                            <td>General; Invalid chargeback (incoming only)</td>
                        </tr>
                        <tr>
                            <td>2001</td>
                            <td>MC  </td>
                            <td>Invalid acquirer referenc</td>
                            <td>Invalid acquirer reference data on chargeback; documentation was not received or was not required</td>
                        </tr>
                        <tr class="alt">
                            <td>2002</td>
                            <td>MC  </td>
                            <td>Nonreceipt of required do</td>
                            <td>Nonreceipt of required documentation to support chargeback</td>
                        </tr>
                        <tr>
                            <td>2003</td>
                            <td>MC  </td>
                            <td>Correct transaction date </td>
                            <td>Correct transaction date provided</td>
                        </tr>
                        <tr class="alt">
                            <td>2004</td>
                            <td>MC  </td>
                            <td>Invalid acquirer referenc</td>
                            <td>Invalid acquirer reference data on chargeback; documentation was received</td>
                        </tr>
                        <tr>
                            <td>2005</td>
                            <td>MC  </td>
                            <td>Correct merchant location</td>
                            <td>Correct merchant location/description provided</td>
                        </tr>
                        <tr class="alt">
                            <td>2008</td>
                            <td>MC  </td>
                            <td>Issuer authorized transac</td>
                            <td>Issuer authorized transaction</td>
                        </tr>
                        <tr>
                            <td>2011</td>
                            <td>MC  </td>
                            <td>Credit previously issued</td>
                            <td>Credit previously issued</td>
                        </tr>
                        <tr class="alt">
                            <td>2700</td>
                            <td>MC  </td>
                            <td>Chargeback remedied; See </td>
                            <td>Chargeback remedied; See corresponding documentation</td>
                        </tr>
                        <tr>
                            <td>2701</td>
                            <td>MC  </td>
                            <td>Duplicate chargeback</td>
                            <td>Duplicate chargeback</td>
                        </tr>
                        <tr class="alt">
                            <td>2702</td>
                            <td>MC  </td>
                            <td>Past chargeback time limi</td>
                            <td>Past chargeback time limit</td>
                        </tr>
                        <tr>
                            <td>2703</td>
                            <td>MC  </td>
                            <td>Requested transaction inf</td>
                            <td>Requested transaction information not received (requires hardship variance)</td>
                        </tr>
                        <tr class="alt">
                            <td>2704</td>
                            <td>MC  </td>
                            <td>Invalid member message te</td>
                            <td>Invalid member message text</td>
                        </tr>
                        <tr>
                            <td>2705</td>
                            <td>MC  </td>
                            <td>Correct MCC provided</td>
                            <td>Correct MCC provided</td>
                        </tr>
                        <tr class="alt">
                            <td>2706</td>
                            <td>MC  </td>
                            <td>Authorization advised sus</td>
                            <td>Authorization advised suspicious</td>
                        </tr>
                        <tr>
                            <td>2707</td>
                            <td>MC  </td>
                            <td>No authorization required</td>
                            <td>No authorization required or attempted</td>
                        </tr>
                        <tr class="alt">
                            <td>2708</td>
                            <td>MC  </td>
                            <td>Account was not listed on</td>
                            <td>Account was not listed on the applicable warning bulletin as of the transaction date</td>
                        </tr>
                        <tr>
                            <td>2709</td>
                            <td>MC  </td>
                            <td>Documentation received wa</td>
                            <td>Documentation received was illegible</td>
                        </tr>
                        <tr class="alt">
                            <td>2710</td>
                            <td>MC  </td>
                            <td>Documentation received wa</td>
                            <td>Documentation received was invalid/incomplete</td>
                        </tr>
                        <tr>
                            <td>2713</td>
                            <td>MC  </td>
                            <td>Invalid chargeback</td>
                            <td>Invalid chargeback</td>
                        </tr>
                        <tr class="alt">
                            <td>2870</td>
                            <td>MC  </td>
                            <td>Chip liability shift</td>
                            <td>Chip Liability Shift</td>
                        </tr>
                        <tr>
                            <td>2871</td>
                            <td>MC  </td>
                            <td>Chip/PIN liability shift</td>
                            <td>Chip/PIN Liability Shift</td>
                        </tr>
                        <tr class="alt">
                            <td>4800</td>
                            <td>MC  </td>
                            <td>First Presentment (FDR co</td>
                            <td>First Presentment (FDR code)</td>
                        </tr>
                        <tr>
                            <td>4801</td>
                            <td>MC  </td>
                            <td>Requested transaction inf</td>
                            <td>Requested transaction information not received</td>
                        </tr>
                        <tr class="alt">
                            <td>4802</td>
                            <td>MC  </td>
                            <td>Requested/required inform</td>
                            <td>Requested/required information illegible or missing</td>
                        </tr>
                        <tr>
                            <td>4807</td>
                            <td>MC  </td>
                            <td>Warning bulletin file</td>
                            <td>Warning bulletin file</td>
                        </tr>
                        <tr class="alt">
                            <td>4808</td>
                            <td>MC  </td>
                            <td>Requested/required author</td>
                            <td>Requested/required authorization not obtained</td>
                        </tr>
                        <tr>
                            <td>4812</td>
                            <td>MC  </td>
                            <td>Account number not on fil</td>
                            <td>Account number not on file</td>
                        </tr>
                        <tr class="alt">
                            <td>4831</td>
                            <td>MC  </td>
                            <td>Transaction amount differ</td>
                            <td>Transaction amount differs</td>
                        </tr>
                        <tr>
                            <td>4834</td>
                            <td>MC  </td>
                            <td>Duplicate processing</td>
                            <td>Duplicate processing</td>
                        </tr>
                        <tr class="alt">
                            <td>4835</td>
                            <td>MC  </td>
                            <td>Card not valid or expired</td>
                            <td>Card not valid or expired</td>
                        </tr>
                        <tr>
                            <td>4837</td>
                            <td>MC  </td>
                            <td>No cardholder authorizati</td>
                            <td>No cardholder authorization</td>
                        </tr>
                        <tr class="alt">
                            <td>4840</td>
                            <td>MC  </td>
                            <td>Fraudulent processing of </td>
                            <td>Fraudulent processing of transactions</td>
                        </tr>
                        <tr>
                            <td>4841</td>
                            <td>MC  </td>
                            <td>Cancelled Recurring Trans</td>
                            <td>Cancelled Recurring Transaction</td>
                        </tr>
                        <tr class="alt">
                            <td>4842</td>
                            <td>MC  </td>
                            <td>Late Presentment</td>
                            <td>Late Presentment</td>
                        </tr>
                        <tr>
                            <td>4846</td>
                            <td>MC  </td>
                            <td>Correct transaction curre</td>
                            <td>Correct transaction currency code not provided</td>
                        </tr>
                        <tr class="alt">
                            <td>4847</td>
                            <td>MC  </td>
                            <td>Exceeds floor limit - not</td>
                            <td>Exceeds floor limit - not authorized and fraudulent transaction</td>
                        </tr>
                        <tr>
                            <td>4849</td>
                            <td>MC  </td>
                            <td>Questionable merchant act</td>
                            <td>Questionable merchant activity</td>
                        </tr>
                        <tr class="alt">
                            <td>4850</td>
                            <td>MC  </td>
                            <td>Credit posted as purchase</td>
                            <td>Credit posted as purchase</td>
                        </tr>
                        <tr>
                            <td>4853</td>
                            <td>MC  </td>
                            <td>Cardholder dispute - defe</td>
                            <td>Cardholder dispute - defective/not as described</td>
                        </tr>
                        <tr class="alt">
                            <td>4854</td>
                            <td>MC  </td>
                            <td>Cardholder dispute - not </td>
                            <td>Cardholder dispute - not elsewhere classified (U.S. only)</td>
                        </tr>
                        <tr>
                            <td>4855</td>
                            <td>MC  </td>
                            <td>Non-receipt of merchandis</td>
                            <td>Non-receipt of merchandise</td>
                        </tr>
                        <tr class="alt">
                            <td>4857</td>
                            <td>MC  </td>
                            <td>Card-activated telephone </td>
                            <td>Card-activated telephone transaction</td>
                        </tr>
                        <tr>
                            <td>4859</td>
                            <td>MC  </td>
                            <td>Services not rendered</td>
                            <td>Services not rendered</td>
                        </tr>
                        <tr class="alt">
                            <td>4860</td>
                            <td>MC  </td>
                            <td>Credit Not Processed</td>
                            <td>Credit Not Processed</td>
                        </tr>
                        <tr>
                            <td>4862</td>
                            <td>MC  </td>
                            <td>Counterfeit transaction; </td>
                            <td>Counterfeit transaction; magnetic stripe POS fraud</td>
                        </tr>
                        <tr class="alt">
                            <td>4863</td>
                            <td>MC  </td>
                            <td>Cardholder does not recog</td>
                            <td>Cardholder does not recognize - potential fraud (U.S. only)</td>
                        </tr>
                        <tr>
                            <td>4871</td>
                            <td>MC  </td>
                            <td>Chip/PIN liability shift</td>
                            <td>Chip/PIN Liability Shift</td>
                        </tr>
                        <tr class="alt">
                            <td>4900</td>
                            <td>MC  </td>
                            <td>General, invalid chargeba</td>
                            <td>General, invalid chargeback (incoming only)</td>
                        </tr>
                        <tr>
                            <td>4901</td>
                            <td>MC  </td>
                            <td>Required documentation no</td>
                            <td>Required documentation not received to support prior second presentment/1240</td>
                        </tr>
                        <tr class="alt">
                            <td>4902</td>
                            <td>MC  </td>
                            <td>Documentation received wa</td>
                            <td>Documentation received was illegible</td>
                        </tr>
                        <tr>
                            <td>4903</td>
                            <td>MC  </td>
                            <td>Documentation received wa</td>
                            <td>Documentation received was invalid/incomplete</td>
                        </tr>
                        <tr class="alt">
                            <td>4905</td>
                            <td>MC  </td>
                            <td>Invalid acquirer referenc</td>
                            <td>Invalid acquirer reference data on second presentment/1240; documentation was not received or was not required</td>
                        </tr>
                        <tr>
                            <td>4908</td>
                            <td>MC  </td>
                            <td>Invalid acquirer referenc</td>
                            <td>Invalid acquirer reference data on second presentment/1240; documentation was received</td>
                        </tr>
                        <tr class="alt">
                            <td>0030</td>
                            <td>VISA</td>
                            <td>Services Not Provided or </td>
                            <td>Services Not Provided or Merchandise Not Received</td>
                        </tr>
                        <tr>
                            <td>0041</td>
                            <td>VISA</td>
                            <td>Cancelled Recurring Trans</td>
                            <td>Cancelled Recurring Transaction</td>
                        </tr>
                        <tr class="alt">
                            <td>0053</td>
                            <td>VISA</td>
                            <td>Not as Described or Defec</td>
                            <td>Not as Described or Defective Merchandise</td>
                        </tr>
                        <tr>
                            <td>0057</td>
                            <td>VISA</td>
                            <td>Fraudulent Multiple Trans</td>
                            <td>Fraudulent Multiple Transactions</td>
                        </tr>
                        <tr class="alt">
                            <td>0060</td>
                            <td>VISA</td>
                            <td>Requested Copy Illegible </td>
                            <td>Illegible Fulfillment</td>
                        </tr>
                        <tr>
                            <td>0062</td>
                            <td>VISA</td>
                            <td>Counterfeit Transaction</td>
                            <td>Counterfeit Transaction</td>
                        </tr>
                        <tr class="alt">
                            <td>0070</td>
                            <td>VISA</td>
                            <td>Card Recovery Bulletin or</td>
                            <td>Card Recovery Bulletin or Exception File</td>
                        </tr>
                        <tr>
                            <td>0071</td>
                            <td>VISA</td>
                            <td>Declined Authorization</td>
                            <td>Declined Authorization</td>
                        </tr>
                        <tr class="alt">
                            <td>0072</td>
                            <td>VISA</td>
                            <td>No Authorization</td>
                            <td>No Authorization</td>
                        </tr>
                        <tr>
                            <td>0073</td>
                            <td>VISA</td>
                            <td>Expired Card</td>
                            <td>Expired Card</td>
                        </tr>
                        <tr class="alt">
                            <td>0074</td>
                            <td>VISA</td>
                            <td>Late Presentment</td>
                            <td>Late Presentment</td>
                        </tr>
                        <tr>
                            <td>0075</td>
                            <td>VISA</td>
                            <td>Transaction Not Recognize</td>
                            <td>Transaction Not Recognized</td>
                        </tr>
                        <tr class="alt">
                            <td>0076</td>
                            <td>VISA</td>
                            <td>Incorrect Currency or Tra</td>
                            <td>Incorrect Currency or Transaction Code or Domestic Transaction Processing Violation</td>
                        </tr>
                        <tr>
                            <td>0077</td>
                            <td>VISA</td>
                            <td>Non-Matching Account Numb</td>
                            <td>Non-Matching Account Number</td>
                        </tr>
                        <tr class="alt">
                            <td>0078</td>
                            <td>VISA</td>
                            <td>Service Code Violation</td>
                            <td>Service Code Violation</td>
                        </tr>
                        <tr>
                            <td>0079</td>
                            <td>VISA</td>
                            <td>Requested Transaction Inf</td>
                            <td></td>
                        </tr>
                        <tr class="alt">
                            <td>0080</td>
                            <td>VISA</td>
                            <td>Incorrect Transaction Amo</td>
                            <td>Incorrect Transaction Amount or Account Number</td>
                        </tr>
                        <tr>
                            <td>0081</td>
                            <td>VISA</td>
                            <td>Fraud - Card Present Envi</td>
                            <td>Fraud - Card Present Environment</td>
                        </tr>
                        <tr class="alt">
                            <td>0082</td>
                            <td>VISA</td>
                            <td>Duplicate Processing</td>
                            <td>Duplicate Processing</td>
                        </tr>
                        <tr>
                            <td>0083</td>
                            <td>VISA</td>
                            <td>Fraud - Card Absent Envir</td>
                            <td>Fraud - Card Absent Environment</td>
                        </tr>
                        <tr class="alt">
                            <td>0085</td>
                            <td>VISA</td>
                            <td>Credit Not Processed</td>
                            <td>Credit Not Processed</td>
                        </tr>
                        <tr>
                            <td>0086</td>
                            <td>VISA</td>
                            <td>Paid By Other Means</td>
                            <td>Paid By Other Means</td>
                        </tr>
                    </table>



                    <br />
                    <br />
                    <p id="ref_rrreasoncode"><b>RRReasonCode Options:</b></p>

                    <table class="mGrid">
                        <tr>
                            <th>Value</th>
                            <th>Card Type</th>
                            <th>Name</th>
                            <th>Description</th>
                        </tr>
                        <tr class="alt">
                            <td>01</td>
                            <td>DIS </td>
                            <td>Transaction Documentation Request</td>
                            <td>The Cardholder/Issuer requests a copy of Transaction Documentation</td>
                        </tr>
                        <tr>
                            <td>02</td>
                            <td>DIS </td>
                            <td>Transaction Documentation Request – T&E</td>
                            <td>The Cardholder/Issuer requests Transaction Documentation pertaining to a Card Transaction conducted by a Merchant in the travel or entertainment industry</td>
                        </tr>
                        <tr class="alt">
                            <td>03</td>
                            <td>DIS </td>
                            <td>Transaction Documentation Request Due to Cardholder Dispute</td>
                            <td>The Cardholder/Issuer requests Transaction Documentation for a Card Transaction that the Cardholder alleges is invalid</td>
                        </tr>
                        <tr>
                            <td>04</td>
                            <td>DIS </td>
                            <td>Transaction Documentation Request for Fraud Analysis</td>
                            <td>The Issuer's security personnel requests Transaction Documentation in connection with a fraud investigation of a Card Transaction</td>
                        </tr>
                        <tr class="alt">
                            <td>05</td>
                            <td>DIS </td>
                            <td>Good Faith Investigation</td>
                            <td>The Cardholder/Issuer challeges the validity of a Card Transaction after the expiration of the standard Dispute initiation time frames. No additional Dispute rights apply to Good Faith Investigations.</td>
                        </tr>
                        <tr>
                            <td>5</td>
                            <td>MC  </td>
                            <td>Cardholder Does Not Agree with Amount Billed</td>
                            <td>Cardholder Does Not Agree with Amount Billed</td>
                        </tr>
                        <tr class="alt">
                            <td>21</td>
                            <td>MC  </td>
                            <td>Cardholder Does Not Recognize Transaction</td>
                            <td>Cardholder Does Not Recognize Transaction</td>
                        </tr>
                        <tr>
                            <td>22</td>
                            <td>MC  </td>
                            <td>Transaction Certificate</td>
                            <td>Transaction Certificate</td>
                        </tr>
                        <tr class="alt">
                            <td>23</td>
                            <td>MC  </td>
                            <td>Transaction Information Document Needed For Cardholder's Personal Records Expense Reporting</td>
                            <td>Transaction Information Document Needed For Cardholder's Personal Records Expense Reporting</td>
                        </tr>
                        <tr>
                            <td>24</td>
                            <td>MC  </td>
                            <td>No Reason Code</td>
                            <td>No Reason Code</td>
                        </tr>
                        <tr class="alt">
                            <td>41</td>
                            <td>MC  </td>
                            <td>Fraud Investigation</td>
                            <td>Fraud Investigation</td>
                        </tr>
                        <tr>
                            <td>42</td>
                            <td>MC  </td>
                            <td>Potential Chargeback or Compliance Documentation</td>
                            <td>Potential Chargeback or Compliance Documentation</td>
                        </tr>
                        <tr class="alt">
                            <td>43</td>
                            <td>MC  </td>
                            <td>Legal/Fraud - Imprint Verification</td>
                            <td>Legal/Fraud - Imprint Verification</td>
                        </tr>
                        <tr>
                            <td>6305</td>
                            <td>MC  </td>
                            <td>Cardholder Does Not Agree with Amount Billed</td>
                            <td>Cardholder Does Not Agree with Amount Billed</td>
                        </tr>
                        <tr class="alt">
                            <td>6321</td>
                            <td>MC  </td>
                            <td>Cardholder Does Not Recognize Transaction</td>
                            <td>Cardholder Does Not Recognize Transaction</td>
                        </tr>
                        <tr>
                            <td>6323</td>
                            <td>MC  </td>
                            <td>Transaction Information Document Needed For Cardholder's Personal Records Expense Reporting</td>
                            <td>Transaction Information Document Needed For Cardholder's Personal Records Expense Reporting</td>
                        </tr>
                        <tr class="alt">
                            <td>6341</td>
                            <td>MC  </td>
                            <td>Fraud Investigation</td>
                            <td>Fraud Investigation</td>
                        </tr>
                        <tr>
                            <td>6342</td>
                            <td>MC  </td>
                            <td>Potential Chargeback or Compliance Documentation</td>
                            <td>Potential Chargeback or Compliance Documentation</td>
                        </tr>
                        <tr class="alt">
                            <td>28</td>
                            <td>VISA</td>
                            <td>Request for copy bearing signature</td>
                            <td>Request for copy bearing signature</td>
                        </tr>
                        <tr>
                            <td>29</td>
                            <td>VISA</td>
                            <td>T&E Document request</td>
                            <td>Travel & Entertainment Document request</td>
                        </tr>
                        <tr class="alt">
                            <td>30</td>
                            <td>VISA</td>
                            <td>Cardholder request due to dispute</td>
                            <td>Cardholder request due to dispute</td>
                        </tr>
                        <tr>
                            <td>33</td>
                            <td>VISA</td>
                            <td>Fraud analysis request</td>
                            <td>Fraud analysis request</td>
                        </tr>
                        <tr class="alt">
                            <td>34</td>
                            <td>VISA</td>
                            <td>Legal process request</td>
                            <td>Legal process request</td>
                        </tr>


                    </table>

                    <div class="bigspace">
                        <!-- ---------------------------------------------- -->
                    </div>

                </div>
            </div>
        </div>



    </form>


    <script type='text/javascript' src="../js/jquery-1.10.2.min.js"></script>
    <script type='text/javascript' src="../js/bootstrap.min.js"></script>
    <script type='text/javascript' src="../js/bootstrap-scrollspy.js"></script>

    <script type='text/javascript'>
        $(document).ready(function () {
            $('#fixedmenu').scrollspy();
        });
    </script>

</body>
</html>
