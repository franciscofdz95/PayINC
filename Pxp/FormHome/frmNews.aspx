<%@ Page Language="C#" MasterPageFile="~/MasterPageNews.master" AutoEventWireup="true" Inherits="FormHome_frmNews" Title="News" Codebehind="~/FormHome/frmNews.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <center>
        <h3>
            <asp:Label ID="lblTitle" runat="server" Text=""></asp:Label></h3>
    </center>
    <asp:Label ID="lblHTML" runat="server" Text=""></asp:Label>
    
</asp:Content>
