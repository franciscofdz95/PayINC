<%@ Page Language="C#" MasterPageFile="~/MasterPageTransactions.master" AutoEventWireup="true" Inherits="frmFraudXPFeesConfirm" Title="Confirmation" Codebehind="frmFraudXPFeesConfirm.aspx.cs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <div style="text-align: left;">
        <asp:Panel ID="pnlSettings" runat="server" Height="" Width="">
        
        
                <div class="pageheader">
                    &nbsp;Confirmation
                    <hr class="line" />
                </div>
                <div style="padding-left: 5px;">
                <h3>Thank you for subscribing to FraudXP.</h3> <br />
                
                    <asp:Button ID="btnStart" runat="server" Text="Start" OnClick="btnStart_Click" />
                </div>
            
            
            <br /><br />
            
        
              
        
           
 
        </asp:Panel>
        <br />
        
    </div>
    
</asp:Content>
