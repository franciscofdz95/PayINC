<%@ Page Language="C#" MasterPageFile="~/MasterPageService.master" AutoEventWireup="true" Inherits="frmCashAdvance" Title="Cash Advance" Codebehind="frmCashAdvance.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageService.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <div class="pageheader">
        Cash Advance
    </div>
    <div style="padding-left: 10px; padding-top: 5px; width: 450px">
        <p>
            When the need arises <asp:Literal runat="Server" ID="company">Paysafe</asp:Literal> can help you secure immediate working
            capital for your business. You can obtain $10,000 to $2,000,000 in less than one
            week to be used at your discretion. Whether you need to renovate, purchase inventory,
            advertise, or cover other emergency needs, we can help you.
            <br />
            <br />
            <br />
        </p>
        <p>
            Our Cash Advance Programs are specifically designed for businesses that:</p>
        <b>
            <table cellspacing="3">
                <tr>
                    <td>
                        <span class="defaultmenu1">Exhaust Traditional Methods of Funding.</span></td>
                </tr>
                <tr>
                    <td>
                        <span class="defaultmenu1">Need Working Capital Immediately.</span></td>
                </tr>
                <tr>
                    <td>
                        <span class="defaultmenu1">Don’t Have The Time or Patience to File Lengthy Paperwork.</span></td>
                </tr>
            </table>
        </b>
        <p class="style11">
            &nbsp;</p>
        <p class="style11">
            <strong>Call Paysafe for further details on our Cash Advance Programs
                and how additional capital can help your business today. </strong>
        </p>
    </div>
</asp:Content>
