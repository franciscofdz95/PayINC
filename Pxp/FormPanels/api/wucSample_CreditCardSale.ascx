<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucSample_CreditCardSale.ascx.cs" Inherits="pxp.FormPanels.api.wucSample_CreditCardSale" %>
 <div class="codebox exdotnet">
                        <p>Credit Card Charge Example: <i>(C#)</i></p>

                        <p>
                            <b>File: Default.aspx</b>
                        </p>
                        <pre><code>&lt;%@ Page Language=&quot;C#&quot; AutoEventWireup=&quot;true&quot; CodeFile=&quot;Default.aspx.cs&quot; Inherits=&quot;_Default&quot; %&gt;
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

                        <p><b>File: Default.aspx.cs</b></p>
                        <pre><code>using System;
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
                    <div class="codebox expython">
                        <p>Credit Card Charge Example: <i>(Python)</i></p>
                        <pre><code>import httplib
import urllib
import urlparse

# establish connection
conn = httplib.HTTPSConnection('webservice.paymentxp.com', 443)

# set parameters
params = urllib.urlencode({
    "CardNumber":'4111111111111111',
    "ExpirationDateMMYY":'0615',
    "MerchantID":'10012',
    "MerchantKey":'69711A34-5B4C-49E3-816D-F3840004F0D7',
    "TransactionAmount":'2.34',
    "TransactionType":'CreditCardCharge',
    "BillingFirstName":"john", #optional
    "BillingLastName":"smith", #optional
    "BillingFullName":"john smith", #optional
    "BillingZipCode":"90210", #optional
    })

# set headers
headers = {"Content-type": "application/x-www-form-urlencoded",
           "Accept": "text/plain",
           "Content-Length": "%d"%(len(params))}

# post request
conn.request("POST", '/wh/webhost.aspx', params, headers)

# retrieve response
resp = conn.getresponse()

if resp.status == 200 and resp.reason == "OK":

    # parse return value into dictionary
    resp_dict = urlparse.parse_qs(resp.read(), True)

    if str(resp_dict["StatusID"]) == "['0']":
        print "good" # transaction good!
    else:
        print "bad" # invalid transaction, handle accordingly

    conn.close()
else:
    # could not connect
    print "could not connect"</code></pre>


                    </div>

                    <div class="codebox exphp">
                        <p>Credit Card Charge Example: <i>(PHP)</i></p>
                        <pre><code>&lt;!DOCTYPE HTML PUBLIC &quot;-//W3C//DTD HTML 4.01 Transitional//EN&quot;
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