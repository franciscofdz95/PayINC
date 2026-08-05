<%@ Page Language="C#" MasterPageFile="~/MasterPageTicket.master" AutoEventWireup="true" Inherits="web_SecureContactForms_frmContactUs"
    Title="Contact Us" Codebehind="frmContactUs.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageTicket.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Contact Us</div>
    <div style="text-align: left; padding: 0px 10px 10px 10px; font-family: Arial,Helvetica,sans-serif;
        font-size: 12px; line-height: 1.4em;">
        <p>
            We are dedicated to providing the best quality credit card payment processing services
            for our customers. Customer service is important to us and we are committed to responding
            to your inquiry as quickly as possible.
        </p>
        <p>
            <asp:Label runat="server" ID="Company"> 
                    <b>Paysafe</b><br />
                    2600 Michelson Dr suite 1600<br />
                    Irvine, CA 92612
            </asp:Label>
        </p>
        <asp:Literal runat="server" ID="ltrlPrimaryContact" EnableViewState="false" Mode="PassThrough"></asp:Literal>
        <p>
            <b>Phone Contacts:</b><br />
            <asp:Label runat="server" ID="Phone">
                    Local: 888.851.7558<br />
                    Fax: 714.242.7586
            </asp:Label>
        </p>
        <p>
            <b>E-Mail Contacts:</b><br />
            <asp:Label runat="server" ID="Email">
                   Client Services: <a href="mailto:Clientservices@paysafe.com">clientservices@paysafe.com</a>
            </asp:Label>
            
            
            <p>
                        You may now submit a “Ticket” or question directly to us. Tickets submitted will
                        receive a response within 24-48 hours. You will receive a response via email to
                        the contact email address we have on file.</p>
                    <p>
                        <asp:HyperLink ID="HyperLink5" NavigateUrl="~/web/SecureTicketForms/frmTicketDetail.aspx?adding=true"
                                                        runat="server">&nbsp;Create New Ticket</asp:HyperLink><br />
                        This is where you can initiate a question or “Ticket” to <asp:Label runat="server" ID="companyName">Paysafe</asp:Label>. We have provided
                        a drop down box with the subject heading most common to questions merchants have.
                        In addition, based on the subject heading we will let you know the procedure and
                        what may be required.</p>
                    <p>
                        <asp:HyperLink ID="HyperLink1" NavigateUrl="~/web/SecureTicketForms/frmTicketSearch.aspx?action=open"
                                                        runat="server">&nbsp;Open Tickets</asp:HyperLink><br />
                        These are tickets that you have opened that have yet to be assigned. Tickets are
                        normally assigned within two hours.
                    </p>
                   <%-- <p>
                        <asp:HyperLink ID="HyperLink6" NavigateUrl="~/web/SecureTicketForms/frmTicketSearch.aspx?action=requiring"
                                                        runat="server">&nbsp;Requiring Attention</asp:HyperLink><br />
                        This applies to tickets that you have opened that we have a follow up question for
                        you about. Until we receive an answer to the follow up question we will not be able
                        to supply you with an answer to the initial question.
                    </p>--%>
                    <p>
                        <asp:HyperLink ID="HyperLink2" NavigateUrl="~/web/SecureTicketForms/frmTicketSearch.aspx?action=inprogress"
                                                        runat="server">&nbsp;In Progress</asp:HyperLink><br />
                        This means the ticket you have submitted has been assigned to somebody who is researching
                        the answer.
                    </p>
                    <p>
                        <asp:HyperLink ID="HyperLink3" NavigateUrl="~/web/SecureTicketForms/frmTicketSearch.aspx?action=closed"
                                                        runat="server">&nbsp;Closed Tickets</asp:HyperLink><br />
                        This is where you can look up previous tickets that you have submitted that we have
                        provided answers to.
                    </p>
                    <p>
                        <asp:HyperLink ID="HyperLink4" NavigateUrl="~/web/SecureTicketForms/frmTicketSearch.aspx?action=search"
                                                        runat="server">&nbsp;Search Tickets</asp:HyperLink><br />
                        This is where you can find all the tickets that you have ever created, whether they
                        are currently Open, Requiring Attention, In Progress or Closed.
                    </p>
                    
        </p>
    </div>
    <div style="height: 30px;">
        <!-- -->
    </div>
</asp:Content>
