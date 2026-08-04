<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucIPCountryBlock" Codebehind="wucIPCountryBlock.ascx.cs" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>

                <asp:CheckBox ID="EnableCountryIPBlock" runat="server" Text="Enable IP Country Blocking" />
                
                <asp:UpdatePanel ID="pnlIPCountryBlock" runat="server">
                    <ContentTemplate>
                        <table>
                            <tr>
                                <td>
                                    <fieldset>
                                        <legend>Available Countries</legend>
                                        <asp:ListBox ID="lstCountryIP" runat="server" Height="300px" Width="250px" SelectionMode="Multiple">
                                        </asp:ListBox></fieldset>
                                </td>
                                <td>
                                    <asp:Button ID="btnAdd2" CssClass="button" runat="server" Text=">" Width="50px" OnClick="btnAdd_Click" /><br />
                                    <asp:Button ID="btnAddAll2" CssClass="button" runat="server" Text=">>" Width="50px" OnClick="btnAddAll_Click" /><br />
                                    <asp:Button ID="btnRemoveAll2" CssClass="button" runat="server" Text="<<" Width="50px" OnClick="btnRemoveAll_Click" /><br />
                                    <asp:Button ID="btnRemove2" CssClass="button" runat="server" Text="<" Width="50px" OnClick="btnRemove_Click" />
                                </td>
                                <td>
                                    <fieldset>
                                        <legend>Blocked Countries</legend>
                                        <asp:ListBox ID="lstCountryIPBlocked" runat="server" Height="300px" Width="250px"
                                            SelectionMode="Multiple"></asp:ListBox>
                                    </fieldset>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>