<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucSample_Paysafe_TokenFront.ascx.cs" Inherits="pxp.FormPanels.api.wucSample_Paysafe_TokenFront" %>
<!--PXP-7686:Api Changes.added by Sanidhya Kumar-->
<pre><code>&lt;!DOCTYPE html&gt;

&lt;html lang=&quot;en&quot; xmlns=&quot;http://www.w3.org/1999/xhtml&quot;&gt;
&lt;head&gt;
    &lt;meta charset=&quot;utf-8&quot; /&gt;
    &lt;title&gt;Meritus Credit Card Token sample&lt;/title&gt;

    &lt;script type=&quot;text/javascript&quot; src=&quot;https://ajax.googleapis.com/ajax/libs/jquery/1.8.2/jquery.min.js&quot;&gt;&lt;/script&gt;
    <!--PXP-7686:Url changes by sanidhya kumar-->
    &lt;script type=&quot;text/javascript&quot; src=&quot;<%=ConfigurationManager.AppSettings["PaysafePXPJsUrl"]%>&quot;&gt;&lt;/script&gt;


    &lt;script type=&quot;text/javascript&quot;&gt;
        $(document).ready(function () {

            // attaches a function to the submit event on the form
            $(&quot;#form1&quot;).submit(function (event) {

                // disable button to prevent multiple clicks
                $('.submit-button').attr(&quot;disabled&quot;, &quot;disabled&quot;);

                // create token
                Paysafe.createToken({
                    merchantid: $('.merchantid').val(),
                    cardnumber: $('.cardnumber').val(),
                    cvv2: $('.cvv2').val(),
                    expmonth: $('.expmonth').val(),
                    expyear: $('.expyear').val()
                }, paysafePXPResponseHandler);

                // prevent default action.
                return false;
            });

            // this is the callback function that Meritus.createToken() calls after creating the token
            function paysafePXPResponseHandler(token, statusid) {
                if (statusid != &quot;0&quot;) {

                    // show the errors on the form
                    alert(&quot;Error: StatusID: &quot; + statusid);

                    // enable button so you can process again.
                    $(&quot;.submit-button&quot;).removeAttr(&quot;disabled&quot;);

                } else {

                    // locate our form
                    var myform = $(&quot;#form1&quot;);

                    // insert our token into our form. we'll be using this to process the transaction
                    myform.append(&quot;&lt;input type='hidden' name='Token' value='&quot; + token + &quot;'/&gt;&quot;);

                    // for debugging
                    $(&quot;#mytoken&quot;).text(token);

                    // submit the form
                    myform.get(0).submit();
                }
            }
        });
    &lt;/script&gt;

&lt;/head&gt;
&lt;body&gt;
    &lt;form id=&quot;form1&quot; &gt;
        &lt;div&gt;
            &lt;div&gt;
                &lt;label&gt;MerchantID&lt;/label&gt;

                &lt;!-- This is the merchantid issued to you from Paysafe. 
                     Use 10012 for testing. --&gt;
                &lt;input type=&quot;text&quot; class=&quot;merchantid&quot; value=&quot;10012&quot; /&gt;
            &lt;/div&gt;
            &lt;div&gt;
                &lt;label&gt;Card Number&lt;/label&gt;

                &lt;!-- notice that there are no &quot;name&quot; attributes. this ensures that 
                     these sensitive values are never communicated back to your 
                     server on postback --&gt;
                &lt;input type=&quot;text&quot; size=&quot;20&quot; autocomplete=&quot;off&quot; 
                       value=&quot;4242424242424242&quot; class=&quot;cardnumber&quot; /&gt;
            &lt;/div&gt;
            &lt;div&gt;
                &lt;label&gt;CVV2&lt;/label&gt;
                &lt;input type=&quot;text&quot; size=&quot;4&quot; autocomplete=&quot;off&quot; 
                       value=&quot;123&quot; class=&quot;cvv2&quot; /&gt;
            &lt;/div&gt;
            &lt;div&gt;
                &lt;label&gt;Expiration (MM/YY)&lt;/label&gt;
                &lt;input type=&quot;text&quot; size=&quot;2&quot; class=&quot;expmonth&quot; value=&quot;01&quot; /&gt;
                &lt;span&gt;/ &lt;/span&gt;
                &lt;input type=&quot;text&quot; size=&quot;4&quot; class=&quot;expyear&quot; value=&quot;15&quot; /&gt;
            &lt;/div&gt;
            &lt;button type=&quot;submit&quot; class=&quot;submit-button&quot;&gt;
                Submit Payment
            &lt;/button&gt;
        &lt;/div&gt;

        &lt;!-- for debugging --&gt;
        &lt;div id=&quot;mytoken&quot;&gt;&lt;/div&gt;

    &lt;/form&gt;
&lt;/body&gt;
&lt;/html&gt;
</code></pre>