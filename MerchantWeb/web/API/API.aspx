<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="API.aspx.cs" Inherits="API.API" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Meritus Application Programming Interface Help Page</title>
    <link type="text/css" rel="Stylesheet" href="../../css/Style.css" />
</head>
<body>
    <form id="form1" runat="server">
    <div class="Title">
        Meritus Application Programming Interface: Resource List
    </div>
    <div class="internalflag">
        &nbsp;<asp:Literal ID="InternalFlag" runat="server"></asp:Literal>
    </div>
    <asp:Panel ID="ErrorPanel" runat="server">
        <div>
            <asp:Label ID="ErrorMessage" runat="server"></asp:Label>
        </div>
    </asp:Panel>
    <asp:Panel ID="ApiDetailPanel" runat="server">
        <div class="AdditionalInfoHeader">
            Instructions:
        </div>
        <div class="instructions">
            Meritus Payment Solutions provides CBMS for merchants that is exposed through an API.
            Below is a list of actions that are available for the CBMS API.
        </div>
        <div>
            &nbsp;
        </div>
        <div>
            <asp:GridView ID="Grid" runat="server" AutoGenerateColumns="false" OnRowDataBound="Grid_RowDataBound"
                EnableViewState="false">
                <HeaderStyle BackColor="#B8CCE4" Font-Bold="false" />
                <AlternatingRowStyle BackColor="#F6FCFB" />
                <Columns>
                    <asp:BoundField HeaderStyle-Font-Bold="false" HeaderText="Action" Visible="true"
                        DataField="ResourceName" />
                    <asp:BoundField HeaderStyle-Font-Bold="false" HeaderText="Url" DataField="ResourceUrl" />
                    <asp:BoundField HeaderStyle-Font-Bold="false" HeaderText="Short Description" DataField="ShortDescription" />
                    <asp:BoundField HeaderStyle-Font-Bold="false" HeaderText="Full Description" DataField="FullDescription" />
                    <asp:HyperLinkField DataNavigateUrlFields="ApiResourceID" DataNavigateUrlFormatString="APIResourceDetails.aspx?ApiResourceID={0}"
                        Text="View Details" />
                    <asp:BoundField HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Is Public" DataField="IsPublic" />
                </Columns>
            </asp:GridView>
        </div>
        <div>
            &nbsp;
        </div>
        <div class="AdditionalInfoHeader">
            Integration Method:
        </div>
        <div class="instructions">
            HTTPS POST/GET
        </div>
       <%-- <div class="url">
            URL:&nbsp;<asp:Literal ID="ApiBaseUrl" runat="server"></asp:Literal>
        </div>--%>
        <div>
            &nbsp;
        </div>
        <div class="AdditionalInfoHeader">
            Test Credentials:
        </div>
       <%-- <div class="url">
            MerchantID:&nbsp;<asp:Literal ID="Literal1" runat="server" Text="14358"></asp:Literal>
        </div>
        <div class="url">
            MerchantKey:&nbsp;<asp:Literal ID="Literal2" runat="server" Text="E3788AA9-6E40-4271-BD9B-0A50571BC7FA"></asp:Literal>
        </div>--%>
        <div>
            &nbsp;
        </div>
        <div class="AdditionalInfoHeader">
            Example using GET:
        </div>
      <%--  <div class="url">
            <asp:Literal ID="ExampleUrl" runat="server"></asp:Literal>
        </div>--%>
        <div>
            &nbsp;
        </div>
        <div class="AdditionalInfoHeader">
            Security:
        </div>
        <div class="instructions">
            Note: For security reasons, the GET HTTPS method is only supported for testing.
            You will need to use the POST method when requesting live reports.
        </div>
        <div>
            &nbsp;
        </div>
        <%--<div class="AdditionalInfoHeader">
            Performance Enhancements:
        </div>
        <div class="instructions">
            For performance reasons, most reports support 'paging' through record sets. Parameters
            such as CurrentPage and PageSize will configure how much data (PageSize) and which
            subset (CurrentPage) you are retrieving per each request. To page through a record
            set of 140, you may post the following values per request.
            <ul>
                <li>Request #1: ...PageSize=50&CurrentPage=1 (retrieves the first 50 records)</li>
                <li>Request #2: ...PageSize=50&CurrentPage=2 (retrieves the next 50 records)</li>
                <li>Request #3: ...PageSize=50&CurrentPage=3 (will retrieve the remaining 40 records)</li>
            </ul>
            The maximum PageSize is 10,000.<br />
            Example: PageSize=10000
        </div>
        <div>
            &nbsp;
        </div>--%>
        <div class="AdditionalInfoHeader">
            Questions?
        </div>
        <div class="instructions">
            If you have any questions, please contact Meritus Support at 888-851-7558.
        </div>
    </asp:Panel>
    </form>
</body>
</html>
