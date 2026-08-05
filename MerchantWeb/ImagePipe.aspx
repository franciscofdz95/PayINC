<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ImagePipe.aspx.cs" Inherits="MerchantWeb.ImagePipe" %>

<%@ Register Assembly="Infragistics45.WebUI.UltraWebChart.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igchart" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
        <igchart:SecureImagePipe ID="SecureImagePipe1" runat="server">
        </igchart:SecureImagePipe>
    </form>
</body>
</html>
