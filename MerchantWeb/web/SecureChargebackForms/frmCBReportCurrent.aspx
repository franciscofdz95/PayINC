<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmCBReportCurrent"
    Title="Chargeback Current Status Report" Codebehind="frmCBReportCurrent.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucCBCurrent.ascx" TagName="wucCBCurrent" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="commonpadding">
        <div class="pageheader">
            Chargeback Current Status Report
        </div>
        
        <fieldset>
            <legend>VISA</legend>
            <uc1:wucCBCurrent ID="WucCBCurrentVisa" runat="server" />
        </fieldset>
        <br />
        <fieldset>
            <legend>MasterCard</legend>
            <uc1:wucCBCurrent ID="WucCBCurrentMC" runat="server" />
        </fieldset>
        <br />
        <fieldset>
            <legend>Discover</legend>
            <uc1:wucCBCurrent ID="WucCBCurrentDiscover" runat="server" />
        </fieldset>
    </div>
</asp:Content>
