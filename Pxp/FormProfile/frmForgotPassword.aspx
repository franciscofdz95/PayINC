<%@ Page Language="C#" AutoEventWireup="true" Inherits="frmForgotPassword" Codebehind="frmForgotPassword.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Forgot Password</title>
</head>
<body>
    <form id="form1" runat="server">
<div id="header" class="guest">
  <div class="wrapper">


<div style="width:30%;float:left; text-align:left;">
            <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/logo.gif" /></div>
       
    <div style="width:30%;float:left; text-align:left"><asp:Label ID="lblTitle" runat="server" Text=""></asp:Label></div>
    <div style="width:40%;float:left; text-align:right;margin-top:45px">
    
    <ul id="nav-utility">
          
          <li id="nav-utility-what"><a href="./frmLogin.aspx" >Log In</a></li>
          <li id="nav-utility-auth"><a href="./frmContactUs.aspx" >Contact Us</a></li>
               
        </ul>
        
    </div>
            
        
             
  </div>
</div>
    </form>
</body>
</html>
