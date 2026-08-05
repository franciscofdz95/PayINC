<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" Title="RDR Rule Change Request" AutoEventWireup="true" CodeBehind="frmRDRRulesChangeRequest.aspx.cs" Inherits="frmRDRRulesChangeRequest" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.UltraChart.Data" TagPrefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.UltraChart.Resources.Appearance" TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>

<%@ MasterType VirtualPath="~/MasterPage.master" %>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor" TagPrefix="uc4" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
  <link href="<%=ResolveUrl("~/css/ProductsRule.css") %>" rel="stylesheet" type="text/css" />
 <asp:Panel ID="PanelRDRRulesChangeEdit" runat="server" Visible="true">
     <div class="container container-fluid">
        <div class="pageheader" style="padding-bottom: 5px; padding-left: 10px;">
            RDR RULE CHANGE REQUEST
        </div>
        <p class="rdrInformation">
            Complete the below Rule Change Request Form with your desired Rapid Dispute Resolution Rules. Your current rules have been automatically copied over for easy editing. 
            You may clear the form via the “Clear All Rules” button.
            <font color="red">The rules on this form are not finalized until submitted by pushing the “Submit Rule Change” button. 
            Any edits made on this form will be lost if you leave this page without finalizing your rules. </font>
            Once submitted, your new rules can take up to 10 business days to go into effect. 
            You may view your newly selected rules immediately after submitting them via the RDR Rules Page.
        </p>
        <p class="rdrInformation">
            Rule changes submitted within 10 business days of enrollment and/or last rule change request could result in a delay in your request being completed.
        </p>
        <p class="rdrInformation">
            You may reach our Merchant Support Team at 888-851-7558, Monday – Friday from 6:00am - 5:00pm PST for any assistance in completing this form.
        </p>
        <p class="rdrInformation">
            <i>Please note that the ‘+ Add Rules’ button and the ‘Submit Rule Change’ button are not available when there are rules in edit mode. If these buttons are greyed out, 
                please either press the save or cancel button for any rules in edit mode.</i>
        </p>
    </div>
    <div class="container container-fluid">
        <uc4:wucRDRProductRulesSetup runat="server" ID="wucMerchantProductRuleSetup2" />
    </div>
     </asp:Panel>
    
    <asp:Panel ID="PanelRuleChangeRequestSubmitted" runat="server" Visible="false">
    <div style="margin: 10px 10px 10px 10px;">
        <fieldset>
            <legend>Rule Change Request Submitted</legend>
            <p> 
                <%--<asp:Label ID="Label1" runat="server"></asp:Label>! --%>
                <span style="margin-top: 10px; margin-bottom: 10px;">
                    <asp:Label ID="Label2" runat="server">Your request to have your RDR Rules updated has been submitted. 
                        You may view the new rule(s) you've requested on the RDR Rules page found in this portal. </asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="Label3" runat="server">Please note that although you can view your newly selected rules immediately, 
                        it can take up to 10 business days for your new rules to go into effect.</asp:Label>
                    <br />
                    <br />
                    <asp:Label ID="Label4" runat="server">
                        We will reach out to you at  <asp:Label runat="server" ID="lblMainEmail" ></asp:Label>, the primary email address we have on file for your merchant account, 
                        should we have any questions or if there are any issues with your request. 
                        <asp:Label ID="Label5" runat="server"></asp:Label>
                        <br />
                        <br />
                        You may reach out to Merchant Support by email at client.services@paysafe.com or by phone at 888-851-7558, Monday - Friday from 6:00am - 5:00pm 
                        PST if you have any questions.
                        
                    </asp:Label>
                </span>
            </p>
        </fieldset>
    </div>
</asp:Panel>
</asp:Content>

