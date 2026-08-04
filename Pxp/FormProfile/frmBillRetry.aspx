<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true"
    Inherits="frmBillRetry" Title="Recurring Transactions Manager" CodeBehind="frmBillRetry.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor"
    TagPrefix="pxp" %>
<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        Your declined recurring payments will be rebilled according to the configurations below.
        <br />
        <br />
        For more information, view our <asp:HyperLink runat="server" NavigateUrl="~/Resources/RecurringTransManagerQRG.pdf" ID="hypReferenceGuide" Target="_blank">Quick Reference Guide</asp:HyperLink>.

    </asp:Panel>
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <br />
    <asp:Panel ID="pnlTools" runat="server" Height="" Width="">
        <center>
            <p>
                <asp:Button ID="btnEdit" runat="server" CssClass="button" Text="Edit" 
                    CausesValidation="False" OnClick="btnEdit_Click" />&nbsp;
                <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" 
                    OnClick="btnSave_Click" />&nbsp;
                <asp:Button ID="btnCancel" runat="server" CssClass="button" Text="Cancel" 
                    CausesValidation="False" OnClick="btnCancel_Click" />&nbsp;
                <asp:Button ID="btnReset" runat="server" CssClass="button" Text="Reset" 
                    CausesValidation="False" OnClick="btnReset_Click" />
            </p>
        </center>
    </asp:Panel>
    <asp:Panel ID="pnlSettings" runat="server" Height="" Width="">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="pageheader">
                    &nbsp;After the 1st attempt declines...
                    <hr class="line" />
                    <br />
                    <asp:DropDownList ID="Attempt1DayInterval" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Attempt1DayInterval_SelectedIndexChanged">
                        <asp:ListItem Value="-1">Do Nothing</asp:ListItem>
                        <asp:ListItem Value="1">Rebill transaction in 1 day</asp:ListItem>
                        <asp:ListItem Value="2">Rebill transaction in 2 days</asp:ListItem>
                        <asp:ListItem Value="3">Rebill transaction in 3 days</asp:ListItem>
                        <asp:ListItem Value="4">Rebill transaction in 4 days</asp:ListItem>
                        <asp:ListItem Value="5">Rebill transaction in 5 days</asp:ListItem>
                        <asp:ListItem Value="6">Rebill transaction in 6 days</asp:ListItem>
                        <asp:ListItem Value="7">Rebill transaction in 7 days</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <br />
                <br />
                <div class="pageheader">
                    &nbsp;After the 2nd attempt declines...
                    <hr class="line" />
                    <br />
                    <asp:DropDownList ID="Attempt2DayInterval" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Attempt2DayInterval_SelectedIndexChanged">
                        <asp:ListItem Value="-1">Do Nothing</asp:ListItem>
                        <asp:ListItem Value="1">Rebill transaction in 1 day</asp:ListItem>
                        <asp:ListItem Value="2">Rebill transaction in 2 days</asp:ListItem>
                        <asp:ListItem Value="3">Rebill transaction in 3 days</asp:ListItem>
                        <asp:ListItem Value="4">Rebill transaction in 4 days</asp:ListItem>
                        <asp:ListItem Value="5">Rebill transaction in 5 days</asp:ListItem>
                        <asp:ListItem Value="6">Rebill transaction in 6 days</asp:ListItem>
                        <asp:ListItem Value="7">Rebill transaction in 7 days</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <br />
                <br />
                <div class="pageheader">
                    &nbsp;After the 3rd attempt declines...
                    <hr class="line" />
                    <br />
                    <asp:DropDownList ID="Attempt3DayInterval" runat="server">
                        <asp:ListItem Value="-1">Do Nothing</asp:ListItem>
                        <asp:ListItem Value="1">Rebill transaction in 1 day</asp:ListItem>
                        <asp:ListItem Value="2">Rebill transaction in 2 days</asp:ListItem>
                        <asp:ListItem Value="3">Rebill transaction in 3 days</asp:ListItem>
                        <asp:ListItem Value="4">Rebill transaction in 4 days</asp:ListItem>
                        <asp:ListItem Value="5">Rebill transaction in 5 days</asp:ListItem>
                        <asp:ListItem Value="6">Rebill transaction in 6 days</asp:ListItem>
                        <asp:ListItem Value="7">Rebill transaction in 7 days</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <br />
                <br />
                <div class="pageheader">
                    &nbsp;If all attempts to rebill have failed, then finally...
                    <hr class="line" />
                    <br />
                    <asp:DropDownList ID="BillRetryActionID" runat="server">
                        <asp:ListItem Value="-1">Continue to bill recurring rule on next charge date</asp:ListItem>
                        <asp:ListItem Value="1">Cancel recurring rule now</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <br />
                <br />
            </ContentTemplate>
        </asp:UpdatePanel>
        <div class="pageheader">
            &nbsp;Selected the decline codes below to rebill...
            <hr class="line" />
            <br />
            <asp:GridView ID="DeclineCodes" runat="server" CssClass="mGrid" AutoGenerateColumns="false"
                OnRowDataBound="DeclineCodes_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Activate" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:CheckBox ID="ChkDeclineCode" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField HeaderText="Payment Type" DataField="PaymentType" ItemStyle-HorizontalAlign="Center">
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Code" DataField="Code" ItemStyle-HorizontalAlign="Center">
                    </asp:BoundField>
                    <asp:BoundField HeaderText="Code Description" DataField="DeclineDescription" ItemStyle-HorizontalAlign="Left">
                    </asp:BoundField>
                </Columns>
                <RowStyle HorizontalAlign="left" />
                <AlternatingRowStyle CssClass="alt" />
                <FooterStyle CssClass="footer" />
            </asp:GridView>
        </div>
    </asp:Panel>
</asp:Content>
