<%@ Page Language="C#" MasterPageFile="~/MasterPageAlerts.master" AutoEventWireup="true" Inherits="FormHome_frmAlerts" Title="Alerts" Codebehind="~/FormHome/frmAlerts.aspx.cs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<center>
<h3><asp:Label ID="lblTitle" runat="server" Text=""></asp:Label></h3>
            </center>
        <asp:Label ID="lblHTML" runat="server" Text=""></asp:Label>
        <br />
        <asp:Button ID="btnContinue" runat="server" Text="Continue" Visible="false" OnClick="btnContinue_Click" />
       
</asp:Content>

