<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmPostBlindCredit" Title="Post Blind Credit" Codebehind="frmPostBlindCredit.aspx.cs" %>

<%@ Register Src="../FormPanels/wucTransactionCredit.ascx" TagName="wucTransactionCredit"
    TagPrefix="uc1" %>
    <%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<%@ Register src="../FormPanels/wucMessage.ascx" tagname="wucMessage" tagprefix="uc2" %>
<asp:Content ID="Content2" ContentPlaceHolderID="cphHeader" runat="server">
      
    <script type="text/javascript">
    
        $(document).ready(function() {
            load();
        });
    
     
        function load()
        {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        }
        
        function EndRequestHandler() {
            SetupAutoComplete();
            /* add functions as needed! */
        }
    </script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The Virtual terminal will allow you to process sales, refunds, schedule recurring
        transactions and more. This page is specifically for issuing a blind credit. A blind
        credit will allow you to issue a refund to the customer without the related sale
        transaction.
    </asp:Panel>
    <uc2:wucMessage ID="wucMessage1" runat="server" />
    <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
        <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text="Label"></asp:Label>
        <uc1:wucTransactionCredit ID="pnlCC" runat="server" />
        <asp:Panel ID="pnlFooter" runat="server" Height="" Width="">
            <center>
                <p>
                    <input type="button" class="button" id="myclick" runat="server" value="Submit" />
                    <asp:Button ID="btnSubmit" CssClass="button" runat="server" Text="Submit" OnClick="btnSubmit_Click" CausesValidation="true"
                       visible="false"  TabIndex="4000" UseSubmitBehavior="False"/>
                    &nbsp;
                    <asp:Button ID="btnReset" CssClass="button" runat="server" Text="Reset" OnClick="btnReset_Click" CausesValidation="False"
                        TabIndex="4010" /></p>
            </center>
        </asp:Panel>
    </asp:Panel>
      <script type="text/javascript">
    
        // this prevents the submit button from being clicked multiple times.
    $('#<%= myclick.ClientID %>').bind("click", function (event) {
                                           
        $(this).unbind(event);
        $(this).attr('value', 'Processing...');
        $(this).prop("disabled", true);
        <%= GetSubmitPostBack() %>;
    });
      </script>
</asp:Content>
