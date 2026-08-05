<%@ Page Language="C#" MasterPageFile="~/MasterPageAdmin.master" EnableEventValidation="false"
    AutoEventWireup="true" Inherits="frmAddUser" Title="Add Users" CodeBehind="frmAddUser.aspx.cs" %>

<%@ MasterType VirtualPath="~/MasterPageAdmin.master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ValidationSummary CssClass="error" runat="server" DisplayMode="BulletList" ID="vs" />
    <asp:TextBox ID="txtCustomError" Width="937px" Height="15px" Font-Bold="true" CssClass="error" runat="server" MaxLength="500" Visible="false"></asp:TextBox>
    <div id="m_content">
        <div class="dialog">
            <fieldset>
                <legend>User Information</legend>
                <table width="100%">
                    <tr>
                        <td style="width: 45%;" valign="top">
                            <br />
                            <div class="title">
                                <h3>Users
                                </h3>
                            </div>
                            <asp:ListBox ID="uwtUsers" runat="server" Width="100%" Height="150px" AutoPostBack="true"
                                OnSelectedIndexChanged="uwtUsers_SelectedIndexChanged"></asp:ListBox>
                        </td>
                        <td style="width: 5%;"></td>
                        <td style="width: 50%;" valign="top">
                            <asp:Panel ID="pnlDetail" runat="server" Height="" Width="">
                                <table cellspacing="5">
                                    <tr>
                                        <td class="lblEdit"></td>
                                        <td>
                                            <div class="title">
                                                <h5>
                                                    <asp:Label ID="ParentUID" runat="server" Visible="False"></asp:Label>
                                                </h5>
                                            </div>
                                        </td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">Active</td>
                                        <td>
                                            <asp:CheckBox ID="HasDBAccess" runat="server" /></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">User Name<span class="required">*</span></td>
                                        <td>
                                            <asp:TextBox ID="UserName" runat="server" Width="250px"></asp:TextBox></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit" colspan="2">
                                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="UserName"
                                                Display="none" ErrorMessage="UserName is required."></asp:RequiredFieldValidator>
                                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" ControlToValidate="Password"
                                                Display="none" ErrorMessage="Password is required."></asp:RequiredFieldValidator>
                                            <asp:CustomValidator ID="cvPassword" Display="Dynamic" Enabled="false" runat="server">*</asp:CustomValidator>
                                        </td>
                                        <td class="lblEdit" colspan="1"></td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">Password<span class="required">*</span></td>
                                        <td>
                                            <asp:TextBox ID="Password" runat="server" Width="250px"></asp:TextBox></td>
                                        <td>
                                            <asp:RequiredFieldValidator runat="server" ID="rfv1" ControlToValidate="Password"
                                                Display="none" ErrorMessage="Password is required."></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">First Name<span class="required">*</span></td>
                                        <td>
                                            <asp:TextBox ID="FirstName" runat="server" Width="250px"></asp:TextBox></td>
                                        <td>
                                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" ControlToValidate="FirstName"
                                                Display="none" ErrorMessage="FirstName is required."></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">Last Name<span class="required">*</span></td>
                                        <td>
                                            <asp:TextBox ID="LastName" runat="server" Width="250px"></asp:TextBox></td>
                                        <td>
                                            <asp:CustomValidator runat="Server" ID="CV2" ControlToValidate="UserName" Display="None"
                                                ErrorMessage="Username already exists in the system. Please enter a new user name."
                                                OnServerValidate="FormDataCheck"></asp:CustomValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit" colspan="2"></td>
                                        <td class="lblEdit" colspan="1">
                                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" ControlToValidate="Email"
                                                Display="none" ErrorMessage="Email address is required."></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">Email<span class="required">*</span></td>
                                        <td>
                                            <asp:TextBox ID="Email" runat="server" Width="250px"></asp:TextBox></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit">Portals</td>
                                        <td align="left">
                                            <asp:CheckBoxList ID="lstPortals" runat="server">
                                            </asp:CheckBoxList></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td class="lblEdit"></td>
                                        <td>
                                            <asp:TextBox ID="HookTableKeyUID" runat="server" Visible="False"></asp:TextBox>
                                            <asp:TextBox ID="HookTableUID" runat="server" Visible="False"></asp:TextBox>
                                        </td>
                                        <td></td>
                                    </tr>
                                </table>
                            </asp:Panel>         
                            <center>
                                <asp:Button ID="btnNew" runat="server" Text="New" CausesValidation="False" OnClick="tbrTools_ButtonClicked" />&nbsp;
                                <asp:Button ID="btnEdit" runat="server" Text="Edit" CausesValidation="False" OnClick="tbrTools_ButtonClicked" />
                                &nbsp;
                                <asp:Button ID="btnSave" runat="server" Text="Save" Enabled="False" OnClick="tbrTools_ButtonClicked" />
                                &nbsp;
                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False"
                                    Enabled="False" OnClick="tbrTools_ButtonClicked" />&nbsp;
                            </center>
                            <br />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </div>
    </div>
</asp:Content>
