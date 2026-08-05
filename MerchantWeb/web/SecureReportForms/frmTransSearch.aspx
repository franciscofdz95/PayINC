<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="frmTransSearch" Title="Transactions Search" Codebehind="frmTransSearch.aspx.cs" %>

<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<h2>Credit Card Transaction Search</h2>
<table cellpadding="2" cellspacing="2" border="1" style="text-align:left">
    <tr>
        <th>Merchant ID:</th>
        <td><ig:WebNumericEditor ID="wneMerchantID" runat="server" Width="175px"></ig:WebNumericEditor></td>
    </tr>
    <tr>
        <th>Transaction Type:</th>
        <td>
            <asp:DropDownList ID="ddlTransType" runat="server" Width="130px">
                <asp:ListItem Value="1,2,3,4,5,6,7" Selected="True">All</asp:ListItem>
                <asp:ListItem Value="1">Sale</asp:ListItem>    
                <asp:ListItem Value="2">Return</asp:ListItem>    
                <asp:ListItem Value="3">Authorization</asp:ListItem>    
                <asp:ListItem Value="4">Rev</asp:ListItem>    
                <asp:ListItem Value="5">Void</asp:ListItem>    
                <asp:ListItem Value="6">Void Return</asp:ListItem>    
                <asp:ListItem Value="7">Void Sale</asp:ListItem>                    
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <th>Authorization Code:</th>
        <td><ig:WebTextEditor ID="wteAuthCode" runat="server" MaxLength="6" SelectionOnFocus="SelectAll" ToolTip="Authorization Code" Width="125px"></ig:WebTextEditor></td>
    </tr>
    <tr>
        <th>Last 4 Digit of Card No.:</th>
        <td>
            <asp:TextBox ID="tbxLastFour" runat="server" MaxLength="4" Width="125px"></asp:TextBox></td>
    </tr>
    <tr>
        <th>Card Type:</th>
        <td>
            <asp:DropDownList ID="ddlCardType" runat="server" Width="130px">
                <asp:ListItem Value="0,1,2,3,4,5,7" Selected="True">All</asp:ListItem>
                <asp:ListItem Value="1">Visa</asp:ListItem>    
                <asp:ListItem Value="2">Mastercard</asp:ListItem>    
                <asp:ListItem Value="3">American Express</asp:ListItem>    
                <asp:ListItem Value="4">Discover/Novus</asp:ListItem>    
                <asp:ListItem Value="5">Debit</asp:ListItem>    
                <asp:ListItem Value="6">Diners</asp:ListItem>    
                <asp:ListItem Value="7">JCB</asp:ListItem>                    
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <th>Transaction Amount</th>
        <td><ig:WebCurrencyEditor ID="wceTransAmount" runat="server" MaxLength="8" MaxValue="99999.99" MinValue="0.01" Width="125px"></ig:WebCurrencyEditor></td>
    </tr>
    <tr>
        <th>From:</th>
        <td><ig:WebDatePicker ID="wdcFromDate" runat="server"  ToolTip="From Date" Width="130px" Nullable="False"></ig:WebDatePicker></td>
    </tr>
    <tr>
        <th>To:</th>
        <td><ig:WebDatePicker ID="wdcToDate" runat="server"  ToolTip="To Date" Width="130px" Nullable="False"></ig:WebDatePicker></td>
    </tr>
    <tr>
        <td colspan="2" align="right"><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
        </td>        
    </tr>
</table>
<asp:Panel ID="pnlResults" runat="server" Height="" Width="" Visible="false">
<h3><asp:Label ID="lblReportType" runat="server"></asp:Label></h3>
<table cellpadding="2" cellspacing="2" border="1" style="text-align:left">
    <tr>
        <td>
            <div>
                
                <asp:GridView ID="grdSearchResult" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical" SkinID="grid">
                    <Columns>
                        <asp:BoundField DataField="TransDateTime" DataFormatString="{0:MM/dd/yyyy mm:ss tt}"
                            HeaderText="Date" />
                        <asp:BoundField DataField="TransType" HeaderText="Trans Type" />
                        <asp:BoundField DataField="CardType" HeaderText="Card Type" />
                        <asp:BoundField DataField="CardNumber" HeaderText="Card Number" />
                        <asp:BoundField DataField="AuthCode" HeaderText="Auth Code" />
                        <asp:BoundField DataField="TransAmount" DataFormatString="{0:C}"  HeaderText="Amount" >
                            <ItemStyle HorizontalAlign="Right" />
                        </asp:BoundField>
                    </Columns>
                    <FooterStyle BackColor="#CCCCCC" ForeColor="Black" Font-Bold="True" Font-Italic="True" HorizontalAlign="Right" />
                    <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                    <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <HeaderStyle BackColor="#000084" Font-Bold="True" ForeColor="White" />
                    <AlternatingRowStyle BackColor="Gainsboro" />                
                </asp:GridView>
                
<div class="bucketfooter">
<div class="bucketfooterleft">
<asp:LinkButton ID="btnExportTrans" runat="server" OnClick="btnExportTrans_Click"><span style="height:25px;vertical-align:middle;"><asp:Image ID="Image3" runat="server" SkinID="SaveExcel" /></span><span style="margin-left:5px;">Save Excel</span></asp:LinkButton>&nbsp;&nbsp;
</div>
</div>
                
            </div>
        </td>
    </tr>
</table>
 </asp:Panel> 
</asp:Content>

