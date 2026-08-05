<%@ Control Language="C#" AutoEventWireup="true" Inherits="ucontrol_HeadInit" Codebehind="HeadInit.ascx.cs" %>
<meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
<meta http-equiv="X-UA-Compatible" content="IE=11" />
<script type="text/javascript">

  var _gaq = _gaq || [];
  _gaq.push(['_setAccount', 'UA-31956554-1']);
  _gaq.push(['_trackPageview']);

  (function() {
    var ga = document.createElement('script'); ga.type = 'text/javascript'; ga.async = true;
    ga.src = ('https:' == document.location.protocol ? 'https://ssl' : 'http://www') + '.google-analytics.com/ga.js';
    var s = document.getElementsByTagName('script')[0]; s.parentNode.insertBefore(ga, s);
  })();

</script>

<script type="text/javascript">
    
        ///// COOKIE DETECTION BEGIN
    
        var cookieEnabled=(navigator.cookieEnabled)? true : false

        //if not IE4+ nor NS6+
        if (typeof navigator.cookieEnabled=="undefined" && !cookieEnabled) { 
            document.cookie="testcookie"
            cookieEnabled=(document.cookie.indexOf("testcookie")!=-1)? true : false
        }

        if (cookieEnabled) { 
            //if cookies are enabled on client's browser
        } else {
            alert('Cookies must be enabled');
        }
        
        ///// COOKIE DETECTION END
        
    
        function OpenNewWindow(page)
        {
            window.open(page,null,'toolbar=no, location=no, directories=no, status=no, menubar=no, scrollbars=yes, resizable=no, copyhistory=no');
        }
</script>

<%--add all includes here!!!--%>
<asp:Literal runat="server" ID="litInclude"></asp:Literal>
 

<meta http-equiv="X-UA-Compatible" content="IE=Edge" />
