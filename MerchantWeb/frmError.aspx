<%@ Page Language="C#" MasterPageFile="~/MasterPageNoMenu.master" AutoEventWireup="true" Inherits="frmError" Title="Error Handler" Codebehind="frmError.aspx.cs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div id="body"> 
    <div class="nosidebar">
        <strong>Error Handler</strong>
        <br /><br />
        <p>
        An error has occurred in the application. The Site Administrator has been Notified. Please try again later.
        </p>
        <br />
        <asp:HyperLink ID="HyperLink1" NavigateUrl="~/frmlogin.aspx" runat="server">Return to Login Page</asp:HyperLink>
        
    </div> 
</div> 

</asp:Content>

