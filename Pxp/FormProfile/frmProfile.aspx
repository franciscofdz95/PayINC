<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmProfile" Title="Merchant Profile" Codebehind="frmProfile.aspx.cs" %>

<%@ Register Src="../FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Src="../FormPanels/wucProfileContact.ascx" TagName="wucProfileContact" TagPrefix="pc" %>

<%@ MasterType VirtualPath="~/MasterPageTransactions.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
        The merchant profile contains basic informational data. Note: Please contact client
        services at 888-851-7558 if this information is incorrect.
    </asp:Panel>
    <uc1:wucMessage ID="WucMessage1" runat="server" />
    <br />
    <div style="text-align: left;">
        <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
            <div class="pageheader">
                &nbsp;Business Information
                <hr class="line" />
            </div>
            <table border="0" cellpadding="3" cellspacing="5">
                <tr>
                    <td class="lblEditInd">
                        Merchant ID:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="ID" Width="200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Legal Name:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessLegalName" Width="200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        DBA Name:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessDBAName" Width="200px" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Address:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessAddress" Width="200px" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        City:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessCity" Width="200px" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        State:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessState" Width="200px" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Zip Code:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessZip" Width="200px" runat="server"></asp:TextBox></td>
                </tr>
            </table>
            <div class="pageheader">
                &nbsp;Contact Information
                <hr class="line" />
            </div>
            <pc:wucProfileContact ID="wucMerchantContact" runat="server" />
            <div class="pageheader">
                &nbsp;Mailing Address
                <hr class="line" />
            </div>
            <table border="0" cellpadding="3" cellspacing="5">
                <tr>
                    <td class="lblEditInd">
                        Address:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessMailingAddress" Width="200px" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        City:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessMailingCity" Width="200px" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        State:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessMailingState" Width="200px" runat="server"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="lblEditInd">
                        Zip Code:</td>
                    <td class="lblLeft">
                        <asp:TextBox ID="BusinessMailingZip" Width="200px" runat="server"></asp:TextBox></td>
                </tr>
            </table>
            <asp:Panel runat="server" ID="pnlTransCred">
                <div class="pageheader">
                    &nbsp;Transaction Credentials:
                    <hr class="line" />
                </div>
                <table border="0" cellpadding="3" cellspacing="5">
                    <tr>
                        <td class="lblEditInd">
                            Merchant ID:</td>
                        <td class="lblLeft">
                            <asp:TextBox ID="MerchantID" Width="200px" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td class="lblEditInd">
                            Merchant PIN:</td>
                        <td class="lblLeft">
                            <asp:TextBox ID="MerchantPIN" Width="200px" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td class="lblEditInd">
                            Merchant Key:</td>
                        <td class="lblLeft">
                            <asp:TextBox ID="MerchantKey" Width="200px" runat="server"></asp:TextBox></td>
                    </tr>
                </table>
            </asp:Panel>
          
            <p style="padding: 10px 0px;">
                <b>Note:</b><i>Please contact client services if information is incorrect.</i><br />
            </p>
        </asp:Panel>
        <div align="right">
            <table>
                <tr>
                    <td>
                        <asp:Image ID="Image7" runat="server" SkinID="Required" Visible="False" /></td>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Required field" ForeColor="Red" Visible="False"></asp:Label></td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
