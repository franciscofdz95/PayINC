<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucSample_TokenBack.ascx.cs" Inherits="pxp.FormPanels.api.wucSample_TokenBack" %>
<!--PXP-7686:Api Changes by Sanidhya Kumar-->
<div class="codebox dotnetsample">
                        <p>Credit Card Charge Example: <i>(.Net)</i></p>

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

        string token = Request[&quot;Token&quot;];

        //Sample credit card charge
        Hashtable prms = new Hashtable();
        prms.Add(&quot;TransactionType&quot;,&quot;CreditCardCharge&quot;);
        prms.Add(&quot;MerchantID&quot;,&quot;10012&quot;);
        prms.Add(&quot;MerchantKey&quot;,&quot;69711A34-5B4C-49E3-816D-F3840004F0D7&quot;);
        prms.Add(&quot;Token&quot;,&quot;token&quot;);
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

<!--PXP-7686:Api Changes by Sanidhya Kumar-->
<div class="codebox pythonsample">
                        <p>Credit Card Charge Example: <i>(Python)</i></p>
                        <pre><code>import httplib
import urllib
import urlparse

# establish connection
conn = httplib.HTTPSConnection('webservice.paymentxp.com', 443)

# NOTE: this all depends on your framework.
token = request.POST.get['token']                            

# set parameters
params = urllib.urlencode({
    "Token":token,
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

<!--PXP-7686:Api Changes by Sanidhya Kumar-->
<div class="codebox phpsample">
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

        $token = $_REQUEST['token'];

        //Set Post Array
        $postArray = array
        (
            //Post Parameters
            &quot;TransactionType&quot; =&gt; &quot;CreditCardCharge&quot;,
            &quot;MerchantID&quot; =&gt; &quot;10012&quot;,
            &quot;MerchantKey&quot; =&gt; &quot;69711A34-5B4C-49E3-816D-F3840004F0D7&quot;,
            &quot;Token&quot; =&gt; $token,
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