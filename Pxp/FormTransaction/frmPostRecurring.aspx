<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true"
    Inherits="frmPostRecurring" Title="Post Recurring" CodeBehind="frmPostRecurring.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc4" %>
<%@ Register Src="../FormPanels/wucTransactionRecurring.ascx" TagName="wucTransactionRecurring"
    TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucConfirmPayment.ascx" TagName="Confirm" TagPrefix="uc3" %>
<%@ Register Src="../FormPanels/wucShedule.ascx" TagName="wucShedule" TagPrefix="uc2" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<%@ Register Src="../FormPanels/wucScheduleSimple.ascx" TagName="wucScheduleSimple"
    TagPrefix="uc5" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cphHeader" runat="server">

    <script type="text/javascript">

        $(document).ready(function () {
            load();
        });


        function load() {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        }

        function EndRequestHandler() {
            SetupAutoComplete();
            /* add functions as needed! */

            if ($("#ContentPlaceHolder1_pnlCC_BillingAddress").attr("readonly") != "readonly") {

                MPSAddressAutoComplete.init("#ContentPlaceHolder1_pnlCC_BillingAddress",
                                        "#ContentPlaceHolder1_pnlCC_BillingCity",
                                        "#ContentPlaceHolder1_pnlCC_BillingState",
                                        "#ContentPlaceHolder1_pnlCC_BillingZip",
                                        "");
            }

        }
    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The Virtual terminal will allow you to process sales, refunds, schedule recurring
        transactions and more. This page is specifically for scheduling a recurring transaction.
    </asp:Panel>
    <uc4:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
        <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text="Label"></asp:Label>
        <uc1:wucTransactionRecurring ID="pnlCC" runat="server" />
        <br />

        <uc5:wucScheduleSimple ID="wucScheduleSimple1" runat="server" />
        <br />
        <center>
            <p>
                <input type="button" class="button" id="myclick" runat="server" value="Submit" />
                <asp:Button ID="btnSubmit" CssClass="button" Visible="false" runat="server" Text="Submit" OnClick="btnSubmit_Click"
                 CausesValidation="true" TabIndex="4000"  UseSubmitBehavior="False" />
                &nbsp;
                <asp:Button ID="btnReset" CssClass="button" runat="server" Text="Reset" OnClick="btnReset_Click"
                    CausesValidation="False" TabIndex="4010" />
            </p>
        </center>

    </asp:Panel>
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />

    <asp:HiddenField runat="server" ID="CardTokenID" />

    <script type='text/javascript' src="../js/bootstrap.min.js"></script>
    <script type='text/javascript' src="../js/MPSAddressAutoComplete.js"></script>
    <script type="text/javascript">

        if ($("#ContentPlaceHolder1_pnlCC_BillingAddress").attr("readonly") != "readonly") {

            MPSAddressAutoComplete.init("#ContentPlaceHolder1_pnlCC_BillingAddress",
                                    "#ContentPlaceHolder1_pnlCC_BillingCity",
                                    "#ContentPlaceHolder1_pnlCC_BillingState",
                                    "#ContentPlaceHolder1_pnlCC_BillingZip",
                                    "");
        }


    </script>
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
