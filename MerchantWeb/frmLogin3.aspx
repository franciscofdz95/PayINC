<%@ Page Language="C#" AutoEventWireup="true" Inherits="frmLogin3" Theme="Blue"  Codebehind="frmLogin3.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title>Meritus Payment Solutions - Merchant Login</title>    
</head>
<body onload="javascript:document.form1.txtLoginID.focus();">
    <form id="form1" runat="server">
        <br />
<br />
<br />
<br />
<br />


<div style="width:425px">
        <asp:Image ID="Image1" runat="server" AlternateText="Meritus Payment Solutions" ImageUrl="~/images/logotype_200.jpg" />        
    </div>
    <br />
<div class="bucket" style="width:425px">
	<div class="buckethdr">
	    <strong>Please Login!</strong></div>
	<div class="bucketbdy"> 
	    <br />
        <table cellspacing="3">           
            <tr>
                <td class="lblRight"><strong>Login ID:</strong>
                </td>
                <td>
                    <asp:TextBox ID="txtLoginID" runat="server"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="lblRight">
                <strong>Password:</strong></td>
                <td>
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox></td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Button ID="btnLogin" runat="server" Text="Log In" OnClick="btnLogin_Click" /></td>
            </tr>
            
        </table>
        
        <br />
        
	</div> 
</div>
<br />  
<strong>NOTE:</strong> Internet Explorer 5.0 or higher is required to use this website. 
<p>&nbsp;</p>        

<p>

    <span class="defaultmenu"><a href="#" onclick="OpenNewWindow('TermofUse.htm');" >Term of Use</a></span>&nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
    <span class="defaultmenu"><a href="#" onclick="OpenNewWindow('PrivacyPolicy.htm');" >Privacy Policy</a></span>
</p>
        
    </form>
</body>
</html>