<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true"
    Inherits="frmLevelDataOptions" Title="L2/L3 Default Values" CodeBehind="frmLevelDataOptions.aspx.cs" %>

<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>--%>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>
<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor"
    TagPrefix="pxp" %>
<%@ Register Src="../FormPanels/FraudXP/wucReviewSettings.ascx" TagName="wucReviewTrans"
    TagPrefix="rt1" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<%@ Register Src="~/FormPanels/Level2nLevel3Data/wucDefaultLevelData.ascx" TagName="wucDefaultLevalData" TagPrefix="uc2" %>
<asp:Content ContentPlaceHolderID="cphHeader" runat="server">
    <link href="../css/jquery-theme.css" rel="Stylesheet" />
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <asp:Panel runat="server" ID="pnlAddLevelData">

        <uc2:wucDefaultLevalData id="DefaultLevalData1" runat="server" />

    </asp:Panel>
   
</asp:Content>
