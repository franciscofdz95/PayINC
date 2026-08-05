<%@ Page Language="C#" MasterPageFile="~/MasterPageService.master" AutoEventWireup="true" Inherits="frmApplications" Title="Merchant Forms" Codebehind="frmApplications.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageService.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    
    <div class="pageheader">
        Merchant Forms
    </div>
    
    <div style="padding-left: 10px;">
        <fieldset>
            <legend>Account Maintenance and Requests</legend>
            <br />
            <asp:GridView ID="grdForms" runat="server" AutoGenerateColumns="False" DataSourceID="odsFormsSource"
                AllowSorting="True" PageSize="15" CssClass="mGrid" Font-Size="X-Small" Font-Names="Verdana" OnRowDataBound="grdForms_RowDataBound">
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <Columns>
                    <asp:HyperLinkField DataNavigateUrlFields="Name,Type,Path" DataNavigateUrlFormatString="{2}/{0}.{1}"
                        Target="_blank" DataTextField="Name" HeaderText="Account Maintenance and Requests Forms" SortExpression="Name" />                                 
                </Columns>
            </asp:GridView>
            <asp:ObjectDataSource ID="odsFormsSource" runat="server" OldValuesParameterFormatString="original_{0}"
                SelectMethod="GetForms" TypeName="LocalForms">
                <SelectParameters>
                    <asp:Parameter DefaultValue="~/forms/Account Maintenance and Requests" Name="Path" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </fieldset>
        <br />
        <fieldset>
            <legend>Equipment</legend>
            <br />
            <asp:GridView ID="grdEquipment" runat="server" AutoGenerateColumns="False" DataSourceID="odsEquipment"
                AllowSorting="True" PageSize="15" CssClass="mGrid" Font-Size="x-small" Font-Names="Verdana" OnRowDataBound="grdForms_RowDataBound">
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <Columns>
                    <asp:HyperLinkField DataNavigateUrlFields="Name,Type,Path" DataNavigateUrlFormatString="{2}/{0}.{1}"
                        Target="_blank" DataTextField="Name" HeaderText="Equipment Forms" SortExpression="Name" />                 
                </Columns>
            </asp:GridView>
            <asp:ObjectDataSource ID="odsEquipment" runat="server" OldValuesParameterFormatString="original_{0}"
                SelectMethod="GetForms" TypeName="LocalForms">
                <SelectParameters>
                    <asp:Parameter DefaultValue="~/forms/Equipment" Name="Path" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </fieldset>
        <%-- Ali Khan PXP-6638 21/09/2018 --%>
        <fieldset>
            <legend>Misc</legend>
            <br />
             <asp:GridView ID="grdInformational" runat="server" AutoGenerateColumns="False" DataSourceID="odsInformational"
                AllowSorting="True" PageSize="15" CssClass="mGrid" Font-Size="x-small" Font-Names="Verdana" OnRowDataBound="grdForms_RowDataBound">
                <PagerStyle CssClass="pgr" />
                <AlternatingRowStyle CssClass="alt" />
                <Columns>                
                    <asp:HyperLinkField DataNavigateUrlFields="Name,Type,Path" DataNavigateUrlFormatString="{2}/{0}.{1}"
                        Target="_blank" DataTextField="Name" HeaderText="Misc Forms" SortExpression="Name" />                 
                </Columns>
            </asp:GridView>
            <asp:ObjectDataSource ID="odsInformational" runat="server" OldValuesParameterFormatString="original_{0}"
                SelectMethod="GetForms" TypeName="LocalForms">
                <SelectParameters>
                    <asp:Parameter DefaultValue="~/forms/Information" Name="Path" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </fieldset>
         <%-- End Ali Khan PXP-6638 21/09/2018 --%>
    </div>
</asp:Content>
