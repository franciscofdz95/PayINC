<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="APIResourceDetails.aspx.cs"
    Inherits="API.APIResourceDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Meritus Application Programming Interface: Resource Details</title>
    <link type="text/css" rel="Stylesheet" href="../../css/Style.css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div class="Title">
            <table style="width: 100%; padding: 0px; margin: 0px;">
                <tr>
                    <td align="left" style="padding: 0px; margin: 0px;">
                        Meritus Application Programming Interface: Resource Details
                    </td>
                    <td align="right" style="padding: 0px; margin: 0px;">
                        <a href="javascript:window.history.back()"><span style="font-weight: normal;">&lt;&lt;&nbsp;Back
                            to ResourceList</span></a>
                    </td>
                </tr>
            </table>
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
            <div>
                <asp:Label ID="ResourceName" CssClass="Title" ForeColor="#5189C9" runat="server"></asp:Label>
            </div>
            <div>
                Short Description:
                <asp:Label ID="ShortDescription" runat="server"></asp:Label>
            </div>
            <div>
                Full Description:
                <asp:Label ID="FullDescription" runat="server"></asp:Label>
            </div>
            <div>
                &nbsp;
            </div>
            <div class="Header">
                Request Parameters
            </div>
            <div>
                &nbsp;
            </div>
            <div>
                <asp:GridView ID="ApiParameters" runat="server" EnableViewState="false" AutoGenerateColumns="false"
                    OnRowDataBound="ApiParameters_RowDataBound" >
                    <HeaderStyle BackColor="#B8CCE4" Font-Bold="false" />
                    <AlternatingRowStyle BackColor="#F6FCFB" />
                    <Columns>
                        <asp:BoundField Visible="true" DataField="Description" />
                        <asp:BoundField HeaderStyle-Font-Bold="false" HeaderText="Internal Parameter Name"
                            DataField="InternalName" />
                        <asp:BoundField ItemStyle-Width="150" HeaderStyle-Font-Bold="false" HeaderText="Parameter Name" DataField="ExternalName" />
                        <asp:TemplateField HeaderText="Description" HeaderStyle-Font-Bold="false">
                            <ItemTemplate>
                                <asp:Label ID="ShortDescriptionLabel" runat="server"></asp:Label>&nbsp;<asp:HyperLink
                                    ID="ParameterValuesLink" runat="server"></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderStyle-Font-Bold="false" HeaderText="Type" DataField="ParameterType"
                            ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderStyle-Font-Bold="false" HeaderText="Required" DataField="IsRequired"
                            ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField HeaderStyle-Font-Bold="false" HeaderText="Is Public" DataField="IsPublic"
                            ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                </asp:GridView>
            </div>
            <div>
                &nbsp;
            </div>
            <div class="Header">
              Response Fields
            </div>
              <div>
                &nbsp;
            </div>
            <div>
                <asp:PlaceHolder runat="server" ID="ApiFields"></asp:PlaceHolder>
            </div>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
