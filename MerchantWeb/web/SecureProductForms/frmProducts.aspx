<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageProducts.master" AutoEventWireup="True"
    CodeBehind="frmProducts.aspx.cs" Inherits="frmProducts" %>

<%@ MasterType VirtualPath="~/MasterPageProducts.master" %>
<%@ Register Src="~/ucontrol/wucProductSubscription.ascx" TagName="wucProductSubscription" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <uc1:wucProductSubscription ID="wucProductSubscription1" runat="server" />
    <script type="text/javascript" language="javascript">
        function isNumber(n) {
            return !isNaN(parseFloat(n)) && isFinite(n);
        }

        function validateNumericEntry(n) {
            if (!isNumber(n.value)) {
                n.value = "";
                n.style.border = "1px solid #ff0000";
            }
            else {
                n.style.border = "1px solid #ADAEB1";
            }
        }

        function expandProdDesc() {
            $('.prodDesc').show();
        }

        function collapseProdDesc() {
            $('.prodDesc').hide();
        }        
    </script>
</asp:Content>
