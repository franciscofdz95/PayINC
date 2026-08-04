<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true"
    Inherits="frmPostSale" Title="Post Sale" CodeBehind="frmPostSale.aspx.cs" %>

<%@ Register Src="../FormPanels/wucTransactionSale.ascx" TagName="wucTransactionSale"
    TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/wucConfirmPayment.ascx" TagName="Confirm" TagPrefix="uc2" %>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc3" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<%@ Reference Control="~/FormPanels/wucTransactionSale.ascx" %>
<asp:Content ID="Content2" ContentPlaceHolderID="cphHeader" runat="server">

    <script type="text/javascript">

        function showButtons(istrue) {
            var hidField = $find('ContentPlaceHolder1_pnlCC_hidIsPurchaseCard');
            if (istrue == 'true') {

                $('#<%= btnAdd.ClientID%>').show();
                $('#<%= btnCalculate.ClientID%>').show();
                if (hidField != null) { hidField.val('true'); }
            }
            else {
                $('#<%= btnAdd.ClientID%>').hide();
                $('#<%= btnCalculate.ClientID%>').hide();
                if (hidField != null) { hidField.val(''); }
            }
        }

        $(document).ready(function () {
            load();

        });


        //        this is a really stupid bug. basically, when you're using jquery calls mixed with microsoft ajax (ie update panel stuff), the jquery calls dont work
        //        anymore after and update panel is triggered. because the jquery does not know when the request ended. so the fix is to manually call the jquery code
        //        when the end request event is fired by the update panel.
        //        
        //        http://zeemalik.wordpress.com/2007/11/27/how-to-call-client-side-javascript-function-after-an-updatepanel-asychronous-ajax-request-is-over/

        function load() {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        }

        function EndRequestHandler() {
            SetupAutoComplete();
            /* add functions as needed! */

            var hidField = $('#ContentPlaceHolder1_pnlCC_hidIsPurchaseCard');
            if (hidField != null && hidField.val() == 'true') {
                $('#<%= btnAdd.ClientID%>').show();
                $('#<%= btnCalculate.ClientID%>').show();
            }
            else {
                $('#<%= btnAdd.ClientID%>').hide();
                $('#<%= btnCalculate.ClientID%>').hide();
            }

            if ($("#ContentPlaceHolder1_pnlCC_BillingAddress").attr("readonly") != "readonly") {

                MPSAddressAutoComplete.init("#ContentPlaceHolder1_pnlCC_BillingAddress",
                                        "#ContentPlaceHolder1_pnlCC_BillingCity",
                                        "#ContentPlaceHolder1_pnlCC_BillingState",
                                        "#ContentPlaceHolder1_pnlCC_BillingZip",
                                        "");
            }
        }

        function disableBtn() {
            var hidField = $find('ContentPlaceHolder1_pnlCC_hidIsPurchaseCard');
            if (hidField != null)
                hidField.val('');
            $('#<%= btnAdd.ClientID%>').hide();
            $('#<%= btnCalculate.ClientID%>').hide();
            $('#<%= btnSave.ClientID%>').hide();
            $('#<%= btnCancel.ClientID%>').hide();
        }

    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="intro">
        The Virtual terminal will allow you to process sales, refunds, schedule recurring
        transactions and more. This page is specifically for creating a new sale transaction.
    </div>
    <%--<asp:UpdatePanel runat="server" ID="pnlPost" UpdateMode="Always">
        <ContentTemplate>--%>
    <asp:Label ID="lblError" SkinID="ErrorLabel" runat="server" Text="Label"></asp:Label>
    <uc3:wucMessage ID="WucMessage1" runat="server" />
    <asp:Panel ID="pnlDetails" runat="server">
        <table>
            <tr>
                <td>
                    <uc1:wucTransactionSale ID="pnlCC" runat="server" setReadOnly="false" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="pnlFooter" runat="server" Height="" Width="" HorizontalAlign="Center">
                        <table align="center">
                            <tr>
                                <td>
                                    <input type="button" class="button" id="myclick" runat="server" value="Submit" />
                                    <asp:Button ID="btnSubmit" CssClass="button" runat="server" Visible="false" Text="Submit" CausesValidation="true"
                                        OnClick="btnSubmit_Click" TabIndex="4000" UseSubmitBehavior="False" />
                                    &nbsp;
                            
                                    <script type="text/javascript">

                                        // this prevents the submit button from being clicked multiple times.
                                        $('#<%= myclick.ClientID %>').bind("click", function (event) {
                                           
                                            $(this).unbind(event);
                                            $(this).attr('value', 'Processing...');
                                            $(this).prop("disabled", true);
                                            <%= GetSubmitPostBack() %>;
                                        });



                                        // this prevents the enter key from submitting the form multiple times.

                                        $("#<%= trans_panel_id %> input").keypress(function (e) {

                                            //console.log('keypress: ' + event.which);

                                            oWebDialogWindow3 = $find('ContentPlaceHolder1_pnlCC_dwSwipe');

                                            var isSwipeWindowOpen = false;

                                            if (oWebDialogWindow3.get_windowState() == $IG.DialogWindowState.Hidden) {
                                                isSwipeWindowOpen = false;
                                            } else {
                                                isSwipeWindowOpen = true;
                                            }

                                            //console.log('is window swipe open: ' + isSwipeWindowOpen);

                                            if (((e.which && e.which == 13) || (e.keyCode && e.keyCode == 13)) && isSwipeWindowOpen == false) {                                                //if (  (e.which && e.which == 13)    ) {

                                                $('#<%= myclick.ClientID %>').trigger("click");
                                                return false;
                                            } else {
                                                return true;
                                            }
                                        });
                                        //                 

                                    </script>
                                </td>
                                <td>
                                    <asp:Button ID="btnReset" CssClass="button" runat="server" Text="Reset" OnClick="btnReset_Click"
                                        CausesValidation="False" TabIndex="4010" UseSubmitBehavior="False" OnClientClick="disableBtn()" />&nbsp;                            
                                </td>

                                <td>
                                    <asp:Button ID="btnCalculate" runat="server" Text="ReCalculate" CausesValidation="False" CssClass="button" TabIndex="730" UseSubmitBehavior="False"
                                        OnClick="btnCalculate_Click" />&nbsp;

                                </td>
                                <td>
                                    <asp:Button runat="server" Text="Add Item" ID="btnAdd" CausesValidation="false" CssClass="button" TabIndex="700" OnClick="btnAdd_Click" UseSubmitBehavior="False" />
                                    &nbsp;
                                </td>
                                <td>
                                    <asp:Button ID="btnSave" runat="server" Text="Save Item" CausesValidation="False" CssClass="button" TabIndex="730" UseSubmitBehavior="False"
                                        OnClick="btnSave_Click" />&nbsp;

                                </td>
                                <td>
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel Item" CausesValidation="False" CssClass="button" TabIndex="730" UseSubmitBehavior="False"
                                        OnClick="btnCancel_Click" />&nbsp;

                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </asp:Panel>

    <script type='text/javascript' src="../js/bootstrap.min.js"></script>
    <script type='text/javascript' src="../js/MPSAddressAutoComplete.js"></script>

    <script type="text/javascript">

        $(document).ready(function () {


            if ($("#ContentPlaceHolder1_pnlCC_BillingAddress").attr("readonly") != "readonly") {

                MPSAddressAutoComplete.init("#ContentPlaceHolder1_pnlCC_BillingAddress",
                                        "#ContentPlaceHolder1_pnlCC_BillingCity",
                                        "#ContentPlaceHolder1_pnlCC_BillingState",
                                        "#ContentPlaceHolder1_pnlCC_BillingZip",
                                        "");
            }
        });

        function funcion(event) {
            if (event.key == "Backspace")
                return;
            let val = event.target.value;
            let length = val.length;
            console.log(event);
            if (length < 10) {
                switch (length) {
                    case 2:
                        let month = val.slice(0, 2);
                        if (isNum(month))
                            document.getElementById(event.target.id).value += "/";
                        break;
                    case 5:
                        let day = val.slice(3, 4);
                        if (isNum(day))
                            document.getElementById(event.target.id).value += "/";
                        break;
                }
            }
        }

    </script>
</asp:Content>
