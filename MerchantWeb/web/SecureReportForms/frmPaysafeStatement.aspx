<%@ Page Language="C#" AutoEventWireup="true"
    Inherits="frmPaysafeStatement" Title="Statements" Codebehind="frmPaysafeStatement.aspx.cs" %>


<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Statements View</title>
</head>
<body>
    <form id="form1" runat="server">
        <div style="text-align: center">
            <p>
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <asp:Label ID="lblMessage" runat="server" ForeColor="red"></asp:Label>
            </p>
            
            <rsweb:ReportViewer ID="rptViewer" runat="server" Font-Names="Verdana" 
                Font-Size="8pt" InteractiveDeviceInfos="(Collection)" 
                WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="100%">
                <LocalReport ReportPath="web\SecureReportForms\Reports\PaysafeStatement.rdlc">
                </LocalReport>
            </rsweb:ReportViewer>
            
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData"
                TypeName="DataSet1TableAdapters.sp_SelectMerchantMonthlyInvoiceTableAdapter"></asp:ObjectDataSource>
        </div>
    </form>
</body>
</html>
