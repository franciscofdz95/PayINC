<%@ Page Language="C#" MasterPageFile="~/MasterPageService.master" AutoEventWireup="true"
    Inherits="frmMerchantClub" Title="Merchant Club" CodeBehind="frmMerchantClub.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageService.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="pageheader">
        Merchant Club
    </div>
    <div style="padding-left: 10px; padding-top: 0px; width: 450px">
        <asp:Literal ID="lit1" runat="server">
        <p>
            
            Effective January 1, 2009, Paysafe will begin offering a merchant club program for
            those merchants that process credit and debit cards through Paysafe. Members of
            the merchant club will be entitled to submit one order every two months for up to
            nine (9) rolls of paper and two (2) ribbons. In addition, merchants will be able
            to receive additional card association signage and two (2) packages of imprinter
            slips per order.
            
        </p>
        <p>
            In addition, to the free supplies, a member of the merchant club will be entitled
            to an enhanced warranty program for all equipment that has been purchased from Paysafe.
        </p>
        <p>

            Equipment purchased from Paysafe and manufacture warranty has
            not lapsed, will be replaced free of charge including overnight shipping to merchant.
            If the equipment warranty has lapsed, we will repair/replace terminal for a nominal
            fee.*
        </p>
        </asp:Literal>
        <p>
            <table cellspacing="3">
                <tr>
                    <td>
                        <span class="defaultmenu1"><b>Dial only terminal - $150</b></span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="defaultmenu1"><b>IP & Dial terminal - $300</b></span>
                    </td>
                </tr>
                <tr>
                    <td>
                        <span class="defaultmenu1"><b>Wireless terminal - $600</b></span>
                    </td>
                </tr>
            </table>
        </p>
        <p>
            *Equipment will be replaced with refurbished equipment if cost of repair exceeds
            fee noted for each terminal class. *</p>
        <p>
            All Supplies will be shipped via Ground shipping. Expedited services are available
            for a nominal fee.</p>
    </div>
</asp:Content>
