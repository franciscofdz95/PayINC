<%@ Page Language="C#" MasterPageFile="~/MasterPageLogin.master" AutoEventWireup="true" Theme="" Inherits="GetPassword" Title="Get Password" Codebehind="GetPassword.aspx.cs" %>
 <%-- Update Design for PXP-6983 by Anuj Kumar --%>
<%@ Register Src="FormPanels/ResetPassword.ascx" TagName="ResetPassword" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">			
			<uc1:ResetPassword ID="ResetPassword1" runat="server" />		
</asp:Content>
