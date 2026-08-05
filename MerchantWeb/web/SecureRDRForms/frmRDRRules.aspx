<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" Inherits="frmRDRRules" Title="RDR Rules" CodeBehind="frmRDRRules.aspx.cs" %>

<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.UltraChart.Data" TagPrefix="igchartdata" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.UltraChart.Resources.Appearance" TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>

<%@ MasterType VirtualPath="~/MasterPage.master" %>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor" TagPrefix="uc4" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<link href="<%=ResolveUrl("~/css/ProductsRule.css") %>" rel="stylesheet" type="text/css" />
   
    <div class="container container-fluid">
        <div class="pageheader" style="padding-bottom: 5px;  padding-left: 10px;"> 
            RDR Rules 
        </div>
        <p style="padding-bottom: 20px; padding-left: 10px;">
            Changes to RDR Rules are displayed here upon initial request. Please note that it generally takes up to 10 business days before RDR Rules go into effect.
        </p>
    </div>
    <div class="container container-fluid">
       <uc4:wucRDRProductRulesSetup runat="server" ID="wucMerchantProductRuleSetup1" />
    </div>
    


</asp:Content>
