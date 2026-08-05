<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="~/MasterPageNoMenu.master" Inherits="frmContactUs" Title="Contact Us" Codebehind="~/ContactForms/frmContactUs.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageNoMenu.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="width: 600px; margin:0px auto;" id="tabInfo"
        class="ui-tabs ui-widget ui-widget-content ui-corner-all">
        <div style="height: 25px; padding-top: 10px;" class="ui-tabs-nav ui-helper-reset ui-helper-clearfix ui-widget-header ui-corner-all">
            Contact Us</div>
        <div style="text-align: left; padding:10px; font-family: Arial,Helvetica,sans-serif; font-size: 12px; line-height: 1.4em;">
            <p>
                We are dedicated to providing the best quality credit card payment processing services
                for our customers. Customer service is important to us and we are committed to responding
                to your inquiry as quickly as possible.
            </p>
            <p>
                <asp:Label runat="server" ID="Company"> 
                    <b>Paysafe Payment Solutions</b><br />
                    1901 E. Alton Avenue 2nd Floor<br />
                    Santa Ana, CA 92705
                </asp:Label>
            </p>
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
                   Client Services: <a href="mailto:ClientServices@paysafe.com">ClientServices@paysafe.com</a>
                </asp:Label>
            </p>
            
        </div>
    </div>
    <div style="height:30px;"><!-- --></div>
</asp:Content>
