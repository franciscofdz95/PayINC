<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmChargebackQueues"
    Title="Case Queues" CodeBehind="frmChargebackQueues.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc2" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ Register Src="../../ucontrol/wucCBQueue.ascx" TagName="wucCBQueue" TagPrefix="uc1" %>
<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<asp:Content ID="Content0" ContentPlaceHolderID="cphHeader" runat="server">

    <script type="text/javascript" src="../../js/jquery.cookie.js"></script>

    <script type="text/javascript" src="../../js/jquery.toggle_heading.js"></script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="outer13">
        <div class="pageheader13">
            Case Queues
        </div>
        <uc2:wucMessage ID="WucMessage1" runat="server" />
        <%-- code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-04-2018 start--%>
        <p style="color: red; text-align: justify">
            "Pre-Resolved cases are not disputable chargebacks and are therefore omitted from the Chargeback Management Tool. <br />
            Please see the Pre-Resolved Detail Report for details on your Pre-Resolved cases."
        </p>
        <p style="text-align: justify">
            “Beginning in April 2018, Visa Claims Resolution guidelines dictate that Visa allocation disputes be handled through pre-arbitration. Filing a pre-arbitration request may cost $500 if you lose the case.  To initiate a pre-arbitration request, please fax case details and compelling evidence to
            <asp:Label ID="lblFaxNumber" runat="server" Text=""></asp:Label>."
        </p>
        <%-- code added by Koshlendra for pxp-4624[VCR Project: Display Fax number dynamically on Case Queues and Case Search page] on 05-04-2018 start--%>
        <%-- Start : code added by Satyajit for PXP-13245 [Placeholder (MDR) - Display static message in CBMS for filing prearb cases] on 06-09-2020--%>
            <p style="text-align: justify">
             "Beginning July 2020, Mastercard Dispute Resolution guidelines require pre-arbitration cases for the following reason codes to be initiated by issuing banks, as opposed to merchants: 4837 (Fraud), 4853 (Cardholder Disputes), and 4834 (Point of Interaction Errors). The cost of pre-arbitration varies, dependent upon merchant action and case result. To inquire regarding a pre-arbitration case related to the reason codes above, please reach out to your bank via fax at
            <asp:Label ID="lblMDRFaxNumber" runat="server" Text=""></asp:Label>."
            </p>            
        <%-- End   : code added by Satyajit for PXP-13245 [Placeholder (MDR) - Display static message in CBMS for filing prearb cases] on 06-09-2020--%>
        <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">

            <p>
                These queues will allow you to monitor the progress of your case representments.
                Cases will move through the queues until they are resolved.
            </p>
            <ul>
                <li>New – New cases that are received will appear in this queue.</li>
                <li>Working – Cases that are currently being worked on will appear in this queue.</li>
                <li>Sent to Bank – Cases that have been submitted to be reviewed will appear in this queue.
                </li>
            </ul>
        </asp:Panel>
        <div style="padding: 10px 0px;">
            Case Type:
            <asp:RadioButtonList runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal"
                AutoPostBack="true" ID="rblRecordType" OnSelectedIndexChanged="rblRecordType_SelectedIndexChanged">
                <asp:ListItem Selected="true" Value="C">Chargeback</asp:ListItem>
                <asp:ListItem Value="R">Retrieval</asp:ListItem>
                <asp:ListItem Value="B">Both</asp:ListItem>
            </asp:RadioButtonList>
        </div>
        <fieldset>
            <legend class="toggle_heading" id="lgNEW">
                <img alt="toggle open/close" src='../../images/open.gif' />New
                <asp:Label ID="lblNew" runat="server"></asp:Label>
            </legend>
            <asp:Panel runat="server" ID="pnl1">
                <uc1:wucCBQueue ID="WucCBQueue1" ShowRecordType="True" RecordType="B" ShowRespondBy="True" ShowRecommendedRespondBy="True"
                    UseAsQueue="True" ShowActions="true" runat="server" />
            </asp:Panel>
        </fieldset>
        <br />
        <fieldset>
            <legend class="toggle_heading" id="Legend1">
                <img alt="toggle open/close" src='../../images/open.gif' />Working
                <asp:Label ID="lblPending" runat="server"></asp:Label>
            </legend>
            <asp:Panel runat="server" ID="Panel1">
                <uc1:wucCBQueue ID="WucCBQueue2" ShowRecordType="True" RecordType="B" ShowRespondBy="True" ShowRecommendedRespondBy="True"
                    UseAsQueue="True" ShowActions="true" runat="server" />
            </asp:Panel>
        </fieldset>
        <br />
        <fieldset>
            <legend class="toggle_heading" id="Legend2">
                <img alt="toggle open/close" src='../../images/open.gif' />Sent to Bank
                <asp:Label ID="lblInProcMeritus" runat="server"></asp:Label>
            </legend>
            <asp:Panel runat="server" ID="Panel2">
                <uc1:wucCBQueue ID="WucCBQueue8" ShowRecordType="True" RecordType="B" ShowRespondBy="False" ShowRecommendedRespondBy="False"
                    UseAsQueue="True" ShowActions="false" runat="server" />
            </asp:Panel>
        </fieldset>

    </div>
</asp:Content>
