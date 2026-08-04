<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="FormHome_frmSupport" Title="Contact Us" Codebehind="frmSupport.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <div style="text-align: left;">
        <table cellpadding="3">
            <tr>
                <td>
                    <strong>
                        <asp:Label ID="lblCompanyName" runat="server" Text="Paysafe"></asp:Label></strong><br/>
                    <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label></td>
            </tr>
            <asp:Literal runat="server" ID="ltrlPrimaryContact" EnableViewState="false" Mode="PassThrough"></asp:Literal>
            <tr>
                <td>
                    <strong>Phone:</strong>
                    <asp:Label ID="lblPhone" runat="server" Text="888-851-7558"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <strong>Customer Service: </strong><span class="defaultmenu">
                        <asp:HyperLink ID="lnkEmail" NavigateUrl="mailto:client.services@paysafe.com"
                            runat="server">client.services@paysafe.com</asp:HyperLink></span></td>
            </tr>
            <tr>
                <td>
                    <span><em>E-mail requests will receive a response within one business day.</em></span>
                    <br />
                    <br />
                    <p>
                        You may now submit a ticket or question directly to us. Tickets submitted will
                        receive a response within 24-48 hours. You will receive a response via email to
                        the contact email address we have on file.</p>
                    <p>
                        <asp:HyperLink ID="HyperLink5" NavigateUrl="~/FormTickets/frmTicketDetail.aspx?adding=true"
                                                        runat="server">&nbsp;Create New Ticket</asp:HyperLink><br />
                        This is where you can initiate a question or ticket to us. We have provided
                        a drop down box with the subject heading most common to questions merchants have.
                        In addition, based on the subject heading we will let you know the procedure and
                        what may be required.</p>
                    <p>
                        <asp:HyperLink ID="HyperLink1" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=open"
                                                        runat="server">&nbsp;Open Tickets</asp:HyperLink><br />
                        These are tickets that you have opened that have yet to be assigned. Tickets are
                        normally assigned within two hours.
                    </p>
                    <p>
                        <asp:HyperLink ID="HyperLink6" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=requiring"
                                                        runat="server">&nbsp;Requiring Attention</asp:HyperLink><br />
                        This applies to tickets that you have opened that we have a follow up question for
                        you about. Until we receive an answer to the follow up question we will not be able
                        to supply you with an answer to the initial question.
                    </p>
                    <p>
                        <asp:HyperLink ID="HyperLink2" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=inprogress"
                                                        runat="server">&nbsp;In Progress</asp:HyperLink><br />
                        This means the ticket you have submitted has been assigned to somebody who is researching
                        the answer.
                    </p>
                    <p>
                        <asp:HyperLink ID="HyperLink3" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=closed"
                                                        runat="server">&nbsp;Closed Tickets</asp:HyperLink><br />
                        This is where you can look up previous tickets that you have submitted that we have
                        provided answers to.
                    </p>
                    <p>
                        <asp:HyperLink ID="HyperLink4" NavigateUrl="~/FormTickets/frmTicketSearch.aspx?action=search"
                                                        runat="server">&nbsp;Search Tickets</asp:HyperLink><br />
                        This is where you can find all the tickets that you have ever created, whether they
                        are currently Open, Requiring Attention, In Progress or Closed.
                    </p>
                </td>
            </tr>
        </table>
        <br />
        <br />
        <br />
    </div>
</asp:Content>
