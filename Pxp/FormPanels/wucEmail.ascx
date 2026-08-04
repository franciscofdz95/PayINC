<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucEmail" Codebehind="wucEmail.ascx.cs" %>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<table>
	<tr>
		<td style="text-align: right; text-transform: none; white-space: nowrap">
			Email Receipt To:</td>
		<td>
			<asp:TextBox ID="txtEmailAddress" runat="server" Width="165px"></asp:TextBox></td>
		<td>
			<asp:Button ID="btnSendEmail" CssClass="button" runat="server" OnClientClick="return ValidateForm();"
				Text="Send" OnClick="btnSendEmail_Click" /></td>
		<td>
			<asp:Label ID="lblStatus" runat="server" Font-Bold="True" ForeColor="Green"></asp:Label>
		</td>
	</tr>
</table>

<script language="Javascript" type="text/javascript">
/* DHTML email validation script. Courtesy of SmartWebby.com (http://www.smartwebby.com/dhtml/) */

    function echeck(str) 
    {
		var at="@";
		var dot=".";
		var lat=str.indexOf(at);
		var lstr=str.length;
		var ldot=str.indexOf(dot);
		if (str.indexOf(at)==-1)
		{
		   alert("Invalid E-mail ID");
		   return false;
		}

		if (str.indexOf(at)==-1 || str.indexOf(at)==0 || str.indexOf(at)==lstr)
		{
		   alert("Invalid E-mail ID");
		   return false;
		}

		if (str.indexOf(dot)==-1 || str.indexOf(dot)==0 || str.indexOf(dot)==lstr)
		{
		    alert("Invalid E-mail ID");
		    return false;
		}

		 if (str.indexOf(at,(lat+1))!=-1)
		 {
		    alert("Invalid E-mail ID");
		    return false;
		 }

		 if (str.substring(lat-1,lat)==dot || str.substring(lat+1,lat+2)==dot)
		 {
		    alert("Invalid E-mail ID");
		    return false;
		 }

		 if (str.indexOf(dot,(lat+2))==-1)
		 {
		    alert("Invalid E-mail ID");
		    return false;
		 }
		
		 if (str.indexOf(" ")!=-1)
		 {
		    alert("Invalid E-mail ID");
		    return false;
		 }

 		 return true;					
	}

    function ValidateForm()
    {
    
//	    var emailID = document.getElementById('<%=txtEmailAddress.ClientID%>');
//			
//	    if ((emailID.value==null)||(emailID.value==""))
//	    {
//		    alert("Please Enter your email address ");
//		    emailID.focus();
//		    return false;
//	    }
//	    if (echeck(emailID.value)==false)
//	    {
//		    emailID.value="";
//		    emailID.focus();
//		    return false;
//	    }
	    
	    return true;
    }
    
</script>

