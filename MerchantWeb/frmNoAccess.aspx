<%@ Page Language="C#" MasterPageFile="~/MasterPageNoMenu.master" AutoEventWireup="true" Inherits="frmNoAccess" Title="Untitled Page" Codebehind="frmNoAccess.aspx.cs" %>
<%@ Register Src="~/ucontrol/masterheader.ascx" TagName="masterheader" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="contentpage">
        <div>
          <asp:LinkButton ID="lnlSelect" runat="server" Text="Select Merchant" Font-Bold="true"
            CausesValidation="false" OnClick="lnlSelect_Click" Visible="false"></asp:LinkButton>
        </div>

        <div style="height: 400px; vertical-align: middle; text-align: center">
            <h2>               
                <div></div>
                You do not have access to this page! </h2>
        </div>
    </div>
</asp:Content>
