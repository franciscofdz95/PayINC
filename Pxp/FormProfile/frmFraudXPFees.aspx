<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmFraudXPFees" Title="Fraud XP Fee Schedule" Codebehind="frmFraudXPFees.aspx.cs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <div style="text-align: left;">
        <asp:Panel ID="pnlSettings" runat="server" Height="" Width="">
        
        
                <div class="pageheader">
                    &nbsp;Fraud XP
                    <hr class="line" />
                </div>
                <div style="padding-left: 5px;">
                <i>Fraud XP is a rule-set based fraud management utility that allows merchants to configure extensive 
                filters to help them in detecting fraud and screening suspicious transactions. Fraud XP looks at 
                transactions both before and after processing and can 
                decline transactions before and after authorization. The successful implementation and reduction in 
                chargebacks across numerous merchants has been a testament to the effectiveness of this product.</i><br />
                <br />
                
                <b>Sign-up Process</b><br />
                In order to activate the products or services listed below, you must authorize <asp:Literal runat="server" ID="lblCompanyName">Paysafe Payment Solutions</asp:Literal> to withdraw fees from your account. 
                Please review your company and billing information. If you need assistance or have any questions or comments, please contact support at <asp:Literal runat="server" ID="lblEmail">clientservices@paysafe.com</asp:Literal>.<br /><br />
               
                To sign-up for Fraud XP, please agree to the terms below and click the I Agree button below. 

                </div>
            
            
            <br /><br />
            
        
              <asp:Panel ID="pnlDetails" runat="server" Height="" Width="">
            <div class="pageheader">
                &nbsp;Merchant Information
                <hr class="line" />
            </div>
            
            
            <table border="0" cellpadding="3" cellspacing="5">
                <tr>
                    <td>
                        Merchant ID:</td>
                    <td class="lblLeft" style="width: 149px">
                        <asp:Label ID="ID" runat="server" Font-Bold="True"></asp:Label>
                    </td>
                    <td>
                        Address:</td>
                    <td class="lblLeft">
                        <asp:Label ID="BusinessAddress" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr>
                    <td>
                        Legal Name:</td>
                    <td class="lblLeft" style="width: 149px">
                        <asp:Label ID="BusinessLegalName" runat="server" Font-Bold="True"></asp:Label>
                    </td>
                    <td>
                        City:</td>
                    <td class="lblLeft">
                        <asp:Label ID="BusinessCity" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr>
                    <td>
                        DBA Name:</td>
                    <td class="lblLeft" style="width: 149px">
                        <asp:Label ID="BusinessDBAName" runat="server" Font-Bold="True"></asp:Label>
                    </td>
                    <td>
                        State:</td>
                    <td class="lblLeft">
                        <asp:Label ID="BusinessState" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr>
                    <td>
                        Contact Name:</td>
                    <td class="lblLeft" style="width: 149px">
                        <asp:Label ID="BusinessContact" runat="server" Font-Bold="True"></asp:Label></td>
                    <td>
                        Zip Code:</td>
                    <td class="lblLeft">
                        <asp:Label ID="BusinessZip" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr>
                    <td>
                        Contact Title:</td>
                    <td class="lblLeft" style="width: 149px">
                        <asp:Label ID="BusinessContactTitle" runat="server" Font-Bold="True"></asp:Label>
                    </td>
                    <td>
                        Email:</td>
                    <td class="lblLeft">
                        <asp:Label ID="BusinessEmailAddress" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
                <tr>
                    <td>
                        Phone:</td>
                    <td class="lblLeft" style="width: 149px">
                        <asp:Label ID="BusinessPhone" runat="server" Font-Bold="True"></asp:Label></td>
                    <td>
                        Fax:</td>
                    <td class="lblLeft">
                        <asp:Label ID="BusinessFax" runat="server" Font-Bold="True"></asp:Label></td>
                </tr>
            </table>
           
        </asp:Panel>
        
           
            <br /><br />
            
          <div class="pageheader">
                &nbsp;Billing Fee Schedule Information
                <hr class="line" />
            </div>
            
            
           <table width="100%" cellpadding="5">
                <tr>
                    <td style="width: 400px">
                        Fraud XP Setup Fee</td>
                    <td>
                        $0.00</td>
                </tr>
                <tr>
                    <td style="width: 400px">
                        Fraud XP Monthly Fee</td>
                    <td>
                        $0.00</td>
                </tr>
                <tr>
                    <td style="width: 400px">
                        Fraud XP Per Transaction Fee</td>
                    <td>
                        $0.15</td>
                </tr>
            </table>
            <br /><br />
                <div class="pageheader">
                &nbsp;Billing Authorization
                <hr class="line" />
            </div>   
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>       
            <asp:CheckBox ID="chkAgree" runat="server" Text=" I hereby authorize Paysafe Payment Solutions to withdraw incurred monthly fees from my account 
            as specified above. I further authorize Paysafe Payment Solutions to debit my account for such amount allowed by law in the event a debit entry 
            is rejected by the bank. Paysafe Payment Solutions reserves the right to terminate any and all products and services upon non-payment of any sum 
            due to Paysafe Payment Solutions." AutoPostBack="True" OnCheckedChanged="chkAgree_CheckedChanged" /> <br />
            <br />
            <center><asp:Button ID="btnAgree" runat="server" Text="I Agree" Enabled="False" CausesValidation="False" OnClick="btnAgree_Click" /> &nbsp;
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClick="btnCancel_Click1" /></center>
                </ContentTemplate>
            </asp:UpdatePanel>  
        </asp:Panel>
        <br />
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
