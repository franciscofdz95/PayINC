<%@ Page Language="C#" MasterPageFile="~/MasterPageNews.master" AutoEventWireup="true" Inherits="frmNews" Title="News" Codebehind="frmNews.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
	<span class="mps-label">News</span>
    <center>
        <h3>
            <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label></h3>
    </center>
    <asp:Label ID="lblHTML" runat="server" Text=""></asp:Label>
    
</asp:Content>
