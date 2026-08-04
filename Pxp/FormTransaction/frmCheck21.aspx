<%@ Page Language="C#" AutoEventWireup="true" Inherits="frmCheck21" Codebehind="frmCheck21.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Check21</title>
</head>
<body onload="LoadFrame()" style="background-color:#0f1923">


<form id="form2" method="post" action="https://www.myonlinereports.com/webui/remotelogin.aspx" target="mainFrame">
    <div>

    
    
        <div style="background-color:#0f1923">
           

                <div style="width:30%;float:left; text-align:left;">
<asp:Image ID="imgLogo" runat="server" ImageUrl="~/Images/logo.jpg" />
                    </div>
               
                <div style="width:40%;float:left; text-align:center "><asp:Label ID="lblTitle" Font-Size="Small" runat="server" Text=""></asp:Label></div>

                <div style="width:30%;float:left; text-align:right;"></div>

            
            

            
          </div>
       
        

        <div id="body2">
            <div class="nosidebarnoborder">
            <input type="button" value="Back" onclick="window.location.href='../FormHome/frmDesktop.aspx'" /> 

<table width="100%" cellspacing="0" cellpadding="0">
 
        <tr>
            <td>
                
                <input id="txtTokenHolder" runat="server" type="hidden" name="TokenHolder" value="1234" />
                <input id="txtToken" type="hidden" name="Token" value="<%=txtTokenHolder.Value%>" />
                
                
            </td>
        </tr>
        <tr>
            <td colspan="1">
                <iframe height="800" width="100%" id="mainFrame" name="mainFrame" scrolling="auto"
                    frameborder="0"></iframe>
            </td>
        </tr>
    </table>
                </div>
        </div> 
    </div> 
</form>    
    <script type="text/javascript">
    
    function LoadFrame()
    {
        document.forms[0].submit();
    }
    </script>


    
</body>
</html>
