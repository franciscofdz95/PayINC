using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Threading.Tasks;
using Meritus.AppXP.Apps;
using Meritus.Logging;

namespace Meritus.AppXP.Documents.DocuSign
{
    public class DocuSignService
    {
        private IDocuSignRepository _Repository;
        private DocuSignCredential _Credential;
        private ILogging _Log = new Log();
        private const string JSON_CONTENT_TYPE = "application/json";

        public DocuSignService(IDocuSignRepository repository)
        {
            this._Repository = repository;
        }

        public DocuSignService(IDocuSignRepository repository, ILogging log)
        {
            this._Repository = repository;
            this._Log = log;
        }

        public DocuSignService(IDocuSignRepository repository, DocuSignCredential credential)
        {
            this._Repository = repository;
            this._Credential = credential;
        }

        public DocuSignService(IDocuSignRepository repository, DocuSignCredential credential, ILogging log)
        {
            this._Repository = repository;
            this._Credential = credential;
            this._Log = log;
        }

        /// <summary>
        /// creates the DocuSign document with prepopulated values from the Application and saves the
        /// DocuSign app as an App Document
        /// </summary>
        /// <param name="app"></param>
        public DocuSignDocument CreateDocuSignApp(Application app)
        {
            try
            {
                //create DocuSign document (known as an Envelope in the Docusign context)
                DocuSignDocument doc = this.CreateEnvelope(app);

                //set and create the recipient views
                this.SetRecipientViews(doc);

                //validate the document
                doc.Validate();

                //save the document in the database
                this._Repository.SaveDocument(doc);

                //assign the docusign document to the app
                return doc;
            }
            catch (DocuSignException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("Application ID: {0}", app.ApplicationID);
                this._Log.ErrorFormat("A {0} exception was thrown while attempting to save DocuSign application: {1}", ex.GetType().Name, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to create DocuSign envelope for application [AppID={0}]: {1}", app.ApplicationID, ex.Message), 13002);
            }
        }
        
        /// <summary>
        /// creates a new Docusign Envelope and prepopulates the document with application data. This method
        /// should be called when the merchant submits their app through the App XP short form
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public DocuSignDocument CreateEnvelope(Application app)
        {
            DocuSignDocument doc = new DocuSignDocument(app.DocuSignTemplateUID);
           
            try
            {
                doc.DocumentName = app.BusinessDBAName + " - Application";
                doc.ApplicationID = app.ApplicationID;

                //logon to DocuSign to get the base URL
                string baseUrl = this.DocuSignLogin();

                //we need to figure out who the signers are going 
                //to be based on the business rules and input of the app
                doc.AssignRecipients(app);

                //create the envelope from DocuSign template
                string json = this.CreateEnvelopeRequest(doc);

                string envelopeUri = baseUrl + "/envelopes";

                //init create envelope request 
                HttpWebRequest request = initializeRequest(envelopeUri, "POST", json, this._Credential, JSON_CONTENT_TYPE);

                //send and get response
                string response = getResponseBody(request);

                //deserialize the response
                var serializer = new JavaScriptSerializer();

                EnvelopeResponse resp = serializer.Deserialize<EnvelopeResponse>(response);

                doc.DocumentUID = Guid.Parse(resp.envelopeId);
                doc.FilePath = baseUrl + resp.uri;
            }
            catch (DocuSignException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("Application ID: {0}", app.ApplicationID);
                this._Log.ErrorFormat("A {0} exception was thrown while attempting to create a DocuSign envelope: {1}", ex.GetType().Name, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to create DocuSign envelope for application [AppID={0}]: {1}", app.ApplicationID, ex.Message), 13003);
            }

            return doc;
        }

        /// <summary>
        /// creates recipient views for signers. we'll assign a url to the view 
        /// so that the recipient can navigate to the url and sign their app
        /// </summary>
        /// <param name="doc"></param>
        protected void SetRecipientViews(DocuSignDocument doc)
        {
            try
            {
                foreach (IDocuSignView docView in doc.RecipientViews)
                {
                    this._Log.InfoFormat("Creating DocuSign recipient view for '{0}' [AppID={1}]......", docView.Email, doc.ApplicationID);

                    //url we'll post to in order to create a recipient view
                    string uri = doc.FilePath + "/views/recipient";

                    //create json payload
                    SendView view = new SendView()
                    {
                        authenticationMethod = "email",
                        clientUserId = docView.ClientUserID,
                        email = docView.Email,
                        returnUrl = "http://www.merituspayment.com",
                        userName = docView.UserName
                    };

                    var serializer = new JavaScriptSerializer();

                    string json = serializer.Serialize(view);

                    this._Log.InfoFormat("DocuSign recipient view request: {0}", json);

                    //get response
                    HttpWebRequest request = initializeRequest(uri, "POST", json, this._Credential, JSON_CONTENT_TYPE);

                    //send and get response
                    string response = getResponseBody(request);

                    this._Log.InfoFormat("DocuSign recipient view response: {0}", response);

                    ViewResponse resp = serializer.Deserialize<ViewResponse>(response);

                    //assign the view url and document uid
                    docView.ViewUrl = resp.url;
                    docView.DocumentUID = doc.DocumentUID;

                    this._Log.InfoFormat("DocuSign recipient view for '{0}' [AppID={1}] created: {2}", docView.Email, doc.ApplicationID, resp.url);
                }
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("Application ID: {0}", doc.ApplicationID);
                this._Log.ErrorFormat("DocuSign UID: {0}", doc.DocumentUID);
                this._Log.ErrorFormat("A {0} exception was thrown while attempting to create DocuSign recipient views: {1}", ex.GetType().Name, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to create DocuSign recipient views for application [AppID={0}]: {1}", doc.ApplicationID, ex.Message), 13014);
            }
        }

        /// <summary>
        /// this method will create a merchant app in Zeus based on the completed
        /// published envelope received from DocuSign. when a sales partner signs off 
        /// on a DocuSign app, DocuSign will push the form data to a Meritus hosted
        /// Web Service which will in turn call this method to complete the app
        /// </summary>
        /// <param name="json">json payload</param>
        public void CreateMerchantApp(Application app)
        {

        }

        /// <summary>
        /// retrieves envelope audit events from DocuSign and sets/populates the History
        /// property of the DocuSignDocument object passed in. be aware that if you have
        /// the History property already set, calling this method will overwrite the
        /// existing History
        /// </summary>
        /// <param name="doc">DocuSignDocument object to load the envelope audit events</param>
        public void LoadEnvelopeHistory(DocuSignDocument doc)
        {
            try
            {
                this._Log.InfoFormat("Loading history for application [AppID={0}]......", doc.ApplicationID);

                //logon to DocuSign to get the base URL
                string baseUrl = this.DocuSignLogin();
                baseUrl += "/envelopes/" + doc.DocumentUID.ToString() + "/audit_events";

                this._Log.InfoFormat("Base URL for envelope audit events: {0}", baseUrl);

                //create the envelope from DocuSign template
                doc.History = this.GetEnvelopeAuditEvents(baseUrl);

                this._Log.InfoFormat("Audit Events retrieved for application [AppID={0}]: {1}", doc.ApplicationID, doc.History.auditEvents.Count);
            }
            catch (DocuSignException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("Application ID: {0}", doc.ApplicationID);
                this._Log.ErrorFormat("A {0} exception was thrown while attempting to retreive envelope audit events: {1}", ex.GetType().Name, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to load envelope audit events for application [AppID={0}]: {1}", doc.ApplicationID, ex.Message), 13004);
            }
        }

        #region DocuSign Helper Methods

        /// <summary>
        /// logs onto DocuSign and returns the base URL we need to be able to issue
        /// calls to the DocuSign API
        /// </summary>
        /// <returns>base url</returns>
        private string DocuSignLogin()
        {
            if (this._Credential == null)
            {
                throw new DocuSignException("No DocuSign credentials were provided", 13005);
            }

            string baseUrl = "";

            try
            {
                this._Log.InfoFormat("Logging onto DocuSign '{0}' as {1}......", this._Credential.Email, this._Credential.LoginURL);

                HttpWebRequest request = initializeRequest(this._Credential.LoginURL, "GET", null, this._Credential, JSON_CONTENT_TYPE);

                string response = getResponseBody(request);

                this._Log.InfoFormat("Response received: {0}", response);

                //get the base url from the response and assign it
                var serializer = new JavaScriptSerializer();
                LoginAccounts accounts = serializer.Deserialize<LoginAccounts>(response);

                if (accounts.loginAccounts.Count == 0)
                {
                    throw new DocuSignException("Log on to DocuSign failed", 13006);
                }

                baseUrl = accounts.loginAccounts[0].baseUrl;

                this._Log.InfoFormat("Login successful, Base URL assigned: {0}", baseUrl);
            }
            catch (DocuSignException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("Login: {0}", this._Credential.Email);
                this._Log.ErrorFormat("Login URL: {0}", this._Credential.LoginURL);
                this._Log.ErrorFormat("A {0} exception was thrown while attempting to logon to DocuSign: {1}", ex.GetType().Name, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException("Failed to logon to DocuSign: " + ex.Message, 13007);
            }

            return baseUrl;
        }

        /// <summary>
        /// initializes the request call and returns an HttpWebRequest
        /// </summary>
        /// <param name="method">the HTTP method (GET, POST, PUT, DELETE, etc.)</param>
        /// <param name="body">the xml/json string that will store the payload</param>
        /// <param name="credential">DocuSign credential</param>
        /// <param name="contentType">content type (either xml or json)</param>
        /// <returns></returns>
        private HttpWebRequest initializeRequest(string url, string method, string body, DocuSignCredential credential, string contentType)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = method;
            addRequestHeaders(request, credential, contentType);

            if (body != null)
                addRequestBody(request, body);

            return request;
        }

        /// <summary>
        /// creates request headers for the call the DocuSign
        /// </summary>
        /// <param name="request"></param>
        /// <param name="credential"></param>
        /// <param name="contentType"></param>
        private void addRequestHeaders(HttpWebRequest request, DocuSignCredential credential, string contentType)
        {
            // authentication header can be in JSON or XML format.  XML used for this walkthrough:
            string authenticateStr =
                "<DocuSignCredentials>" +
                    "<Username>" + credential.Email + "</Username>" +
                    "<Password>" + credential.Password + "</Password>" +
                    "<IntegratorKey>" + credential.IntegratorKey + "</IntegratorKey>" + // global (not passed)
                    "</DocuSignCredentials>";

            request.Headers.Add("X-DocuSign-Authentication", authenticateStr);
            request.Accept = contentType;
            request.ContentType = contentType;
        }

        /// <summary>
        /// adds the body content to the request
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestBody"></param>
        private void addRequestBody(HttpWebRequest request, string requestBody)
        {
            // create byte array out of request body and add to the request object
            byte[] body = System.Text.Encoding.UTF8.GetBytes(requestBody);
            Stream dataStream = request.GetRequestStream();
            dataStream.Write(body, 0, requestBody.Length);
            dataStream.Close();
        }
        
        /// <summary>
        /// gets the response text received from DocuSign when an API call is made
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private string getResponseBody(HttpWebRequest request)
        {
            // read the response stream into a local string
            HttpWebResponse webResponse = (HttpWebResponse)request.GetResponse();
            StreamReader sr = new StreamReader(webResponse.GetResponseStream());
            string responseText = sr.ReadToEnd();
            return responseText;
        }

        /// <summary>
        /// creates the json string needed to create a DocuSign envelope
        /// </summary>
        /// <param name="app">the application object</param>
        /// <returns>json string</returns>
        private string CreateEnvelopeRequest(DocuSignDocument doc)
        {
            string json = "";

            try
            {
                this._Log.InfoFormat("Creating Envelope request for application [AppID={0}]......", doc.ApplicationID);

                //instantiate the docusign envelope and assign properties accordingly.
                //we'll serialize the envelope using the json serializer
                DocuSignEnvelope env = new DocuSignEnvelope()
                {
                    status = "sent",
                    templateId = doc.DocuSignTemplateUID.ToString()
                };

                //create a docusign role for the merchant. right now the role name is hard coded
                //but we'll need to store this some how in the database and map it to an application
                //we'll also need to create a role name for the sale partner. the purpose of the role
                //is to set permissions for what the user is allowed to see. an example would be the fees
                //we may want to only display the fees to the sales parter and not the merchant, we'd 
                //configure a role in docusign to say that only the sale partner can see and modify the fees
                //and maybe the merchant can see the fees but the tab/field is locked and they can't edit
                //the fees on the PDF. roles are also used to figure out where we are in the signing
                //process flow
                foreach (IDocuSignView view in doc.RecipientViews)
                {
                    TemplateRole role = new TemplateRole()
                    {
                        clientUserId = view.ClientUserID,
                        email = view.Email,
                        name = view.UserName,
                        roleName = view.RoleName,
                        accessCode = view.PIN,
                        recipientId = "1",
                        tabs = new Tab()
                    };


                    //retrieve the tabs/fields the merchant can edit and see and assign it to their role
                    //List<IDocuSignField> fields = this._Repository.GetDocumentFields(view.ApplicationID);
                    //role.tabs.textTabs = fields.Where<IDocuSignField>(p => p.Type == DocuSignTabType.Text).ToList<IDocuSignField>();
                    //role.tabs.checkboxTabs = fields.Where<IDocuSignField>(p => p.Type == DocuSignTabType.Checkbox).ToList<IDocuSignField>();

                    //add the merchant role to the envelope
                    env.templateRoles.Add(role);
                }

                this._Log.InfoFormat("Serializing DocuSignEnvelope [AppID={0}]......", doc.ApplicationID);

                var serializer = new JavaScriptSerializer();

                //return the json string to create the envelope
                json = serializer.Serialize(env);

                this._Log.InfoFormat("DocuSignEnvelope [AppID={0}] object serialized.", doc.ApplicationID);
            }
            catch (DocuSignException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("Application ID: {0}", doc.ApplicationID);
                this._Log.ErrorFormat("A {0} exception was thrown while attempting to logon to DocuSign: {1}", ex.GetType().Name, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to create envelope request for application [AppID={0}]: {1}", doc.ApplicationID, ex.Message), 13008);
            }

            return json;
        }

        /// <summary>
        /// retreives audit events for an Envelope
        /// </summary>
        /// <param name="baseUrl">the base url to make the REST call should include envelope UID</param>
        /// <returns>IDocuSignEnvelopeHistory</returns>
        private IDocuSignEnvelopeHistory GetEnvelopeAuditEvents(string baseUrl)
        {
            DocuSignEnvelopeHistory audit = null;

            try
            {
                //init envelope audit event request 
                HttpWebRequest request = initializeRequest(baseUrl, "GET", null, this._Credential, JSON_CONTENT_TYPE);

                //send and get response
                string response = getResponseBody(request);

                var serializer = new JavaScriptSerializer();

                //serial response to DocuSignEnvelopeHistory object
                audit = serializer.Deserialize<DocuSignEnvelopeHistory>(response);
            }
            catch (Exception ex)
            {
                this._Log.ErrorFormat("Base URL: {0}", baseUrl);
                this._Log.ErrorFormat("A {0} exception was thrown while attempting to retrieve DocuSign envelope audit events: {1}", ex.GetType().Name, ex.Message);
                this._Log.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new DocuSignException(string.Format("Failed to retrieve Envelope audit events for application: {0}", ex.Message), 13009);
            }

            return audit;
        }

        #endregion

    }

    internal class LoginAccounts
    {
        public List<DocuSignLogin> loginAccounts
        {
            get;
            set;
        }
    }

    internal class DocuSignLogin
    {
        public DocuSignLogin()
        {

        }

        public string accountId
        {
            get;
            set;
        }

        public string baseUrl
        {
            get;
            set;
        }

        public string email
        {
            get;
            set;
        }

        public bool isDefault
        {
            get;
            set;
        }

        public string name
        {
            get;
            set;
        }

        public string userId
        {
            get;
            set;
        }

        public string userName
        {
            get;
            set;
        }

        public string siteDescription
        {
            get;
            set;
        }
    }

    internal class DocuSignEnvelope
    {
        private List<TemplateRole> _templateRoles = new List<TemplateRole>();

        public DocuSignEnvelope()
        {

        }

        public string status
        {
            get;
            set;
        }

        public string templateId
        {
            get;
            set;
        }

        public List<TemplateRole> templateRoles
        {
            get
            {
                return this._templateRoles;
            }
            set
            {
                this._templateRoles = value;
            }
        }
    }

    internal class TemplateRole
    {
        public string email
        {
            get;
            set;
        }

        public string name
        {
            get;
            set;
        }

        public string roleName
        {
            get;
            set;
        }

        public string clientUserId
        {
            get;
            set;
        }

        public string recipientId
        {
            get;
            set;
        }

        public string accessCode
        {
            get;
            set;
        }

        public Tab tabs
        {
            get;
            set;
        }
    }

    internal class Tab
    {
        private List<IDocuSignField> _textTabs = new List<IDocuSignField>();
        private List<IDocuSignField> _checkboxTabs = new List<IDocuSignField>();

        public Tab()
        {

        }

        public List<IDocuSignField> textTabs
        {
            get
            {
                return this._textTabs;
            }
            set
            {
                this._textTabs = value;
            }
        }

        public List<IDocuSignField> checkboxTabs
        {
            get
            {
                return this._checkboxTabs;
            }
            set
            {
                this._checkboxTabs = value;
            }
        }
    }

    internal class SendView
    {
        public string authenticationMethod
        {
            get;
            set;
        }

        public string email
        {
            get;
            set;
        }

        public string returnUrl
        {
            get;
            set;
        }

        public string userName
        {
            get;
            set;
        }

        public string clientUserId
        {
            get;
            set;
        }
    }

    internal class EnvelopeResponse
    {
        public string envelopeId
        {
            get;
            set;
        }

        public string uri
        {
            get;
            set;
        }
        
        public string status
        {
            get;
            set;
        }

        public DateTime statusDateTime
        {
            get;
            set;
        }
    }

    internal class ViewResponse
    {
        public string url
        {
            get;
            set;
        }
    }
}
