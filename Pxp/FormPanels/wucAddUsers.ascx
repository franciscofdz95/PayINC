<%@ Control Language="C#" AutoEventWireup="true" Inherits="wucAddUsers" CodeBehind="wucAddUsers.ascx.cs" %>
<%@ Register Src="wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<script language="javascript" type="text/javascript">
    function CheckPermissions(thisObj) {
        $('.permissions input').each(function () {
            if ($(thisObj).attr('checked')) {
                $(this).attr('checked', $(thisObj).attr('checked'));
            } else {
                $(this).attr('checked', false);
            }
        });
    }
</script>
<asp:Panel runat="server" ID="pnlIntro" CssClass="intro">
    Administrators have the ability to create additional subusers to access Payment
    XP. Set user control permission levels here
</asp:Panel>
<uc1:wucMessage ID="wucMessage1" runat="server" />
<asp:ValidationSummary CssClass="error" runat="server" DisplayMode="BulletList" ID="vs" />
<asp:TextBox ID="txtCustomError" Width="99%" Height="15px" Font-Bold="true" CssClass="error" runat="server" MaxLength="500" Visible="false"></asp:TextBox>
<asp:Panel ID="pnlDetail" runat="server" Height="" Width="">
    <table width="100%" cellpadding="5px">
        <tr>
            <td style="width: 50%;">
                <span class="title">Users </span>
            </td>
            <td>
                <span class="title">Permissions </span>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <asp:ListBox ID="uwtUsers" runat="server" Width="100%" Height="200px" AutoPostBack="true"
                    OnSelectedIndexChanged="uwtUsers_SelectedIndexChanged"></asp:ListBox>
                <br />
                <asp:Label ID="ParentUID" runat="server" Visible="False"></asp:Label>
                <hr />
                <table cellspacing="3">
                    <tr>
                        <td align="left">
                        </td>
                        <td colspan="2">
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit">
                            Active:
                        </td>
                        <td>
                            <asp:CheckBox ID="HasDBAccess" runat="server" />
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit">
                            <asp:Image ID="Image1" runat="server" SkinID="Required" />
                            User Name:
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="UserName" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="UserName"
                                Display="none" ErrorMessage="UserName is required."></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit">
                            <asp:Image ID="Image2" runat="server" SkinID="Required" />Password:
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="Password" runat="server" Width="200px" MaxLength="100"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator runat="server" ID="rfv1" ControlToValidate="Password"
                                Display="none" ErrorMessage="Password is required."></asp:RequiredFieldValidator>
                            <asp:CustomValidator ID="cvPassword" Display="Dynamic" Enabled="false" runat="server">*</asp:CustomValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit">
                            <asp:Image ID="Image3" runat="server" SkinID="Required" />First Name:
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="FirstName" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" ControlToValidate="FirstName"
                                Display="none" ErrorMessage="FirstName is required."></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit">
                            <asp:Image ID="Image5" runat="server" SkinID="Required" />Last Name:
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="LastName" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                        </td>
                        <td>
                            <asp:CustomValidator runat="Server" ID="CV2" ControlToValidate="UserName" Display="None"
                                ErrorMessage="Username already exists in the system. Please enter a new user name."
                                OnServerValidate="FormDataCheck"></asp:CustomValidator>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="LastName"
                                Display="none" ErrorMessage="Last name is required."></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit">
                            <asp:Image ID="Image4" runat="server" SkinID="Required" />Email:
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="Email" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" ControlToValidate="Email"
                                Display="none" ErrorMessage="Email address is required."></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEditInd">
                            Email receipt?
                        </td>
                        <td valign="top">
                            <asp:CheckBox ID="EmailReceipt" runat="server"></asp:CheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit" valign="top">
                            Portals:
                        </td>
                        <td valign="top">
                            <asp:CheckBoxList ID="lstPortals" runat="server">
                            </asp:CheckBoxList>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit">
                        </td>
                        <td>
                            <asp:TextBox ID="HookTableKeyUID" runat="server" Visible="False"></asp:TextBox>
                            <asp:TextBox ID="HookTableUID" runat="server" Visible="False"></asp:TextBox>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit" colspan="1">
                            
                        </td>
                        <td class="lblEdit" colspan="2">
                            <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="Password"
                                Display="none" ErrorMessage="Password must be 8 characters long, contains letters and numbers, and at least 1 uppercase letter."
                                ValidationExpression="^(?=.{8,})(?=.*[a-z])(?=.*[A-Z])(?!.*\s).*$"></asp:RegularExpressionValidator>--%>
                        </td>
                    </tr>
                    <tr>
                        <td class="lblEdit" colspan="2">
                        </td>
                        <td class="lblEdit" colspan="1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td colspan="2">
                            &nbsp;
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="pnlCustomer" runat="server" Height="" Width="" Visible="false">
                    <fieldset>
                        <legend>Create Login for customer:</legend>
                        <table>
                            <tr>
                                <td class="lblEdit">
                                    Customer:
                                </td>
                                <td>
                                    <asp:DropDownList ID="CustomerUID" runat="server" Width="255px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </asp:Panel>
                <asp:Panel ID="pnlTools" runat="server">
                    <center>
                        <asp:Button ID="btnNew" CssClass="button" runat="server" Text="New" CausesValidation="False"
                            OnClick="tbrTools_ButtonClicked" />&nbsp;
                        <asp:Button ID="btnEdit" CssClass="button" runat="server" Text="Edit" CausesValidation="False"
                            OnClick="tbrTools_ButtonClicked" />
                        &nbsp;
                        <asp:Button ID="btnSave" CssClass="button" runat="server" Text="Save" Enabled="False"
                            OnClick="tbrTools_ButtonClicked" />
                        &nbsp;
                        <asp:Button ID="btnCancel" CssClass="button" runat="server" Text="Cancel" CausesValidation="False"
                            Enabled="False" OnClick="tbrTools_ButtonClicked" />
                    </center>
                </asp:Panel>
            </td>
            <td valign="top">
                <asp:GridView ID="grdObject" runat="server" AutoGenerateColumns="False" OnRowDataBound="grdObject_RowDataBound"
                    CssClass="mGrid" DataKeyNames="UserRoleObjectUID,UserUID,FormRefUID,ObjectUID,RoleUID,Visible">
                    <PagerStyle CssClass="pgr" />
                    <RowStyle HorizontalAlign="left" />
                    <AlternatingRowStyle CssClass="alt" />
                    <FooterStyle CssClass="footer" />
                    <Columns>
                        <asp:BoundField Visible="False" HeaderText="UserRoleObjectUID"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="UserUID"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="ObjectUID"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="RoleUID"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="FormUID"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="ParentUID"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="Form ID"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="Control ID"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="Portal"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="Role"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="Form"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="Form Ref"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="FormRefUID"></asp:BoundField>
                        <asp:BoundField HeaderText="Control"></asp:BoundField>
                        <asp:BoundField Visible="False" HeaderText="Item Key"></asp:BoundField>
                        <asp:TemplateField Visible="False" HeaderText="Visible">
                            <ItemTemplate>
                                <asp:CheckBox runat="server" ID="Visible" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                            <HeaderTemplate>
                                <asp:CheckBox runat="server" ID="EnableAll" onclick="CheckPermissions(this)" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox runat="server" ID="Enabled" CssClass="permissions" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
        <td colspan="2">* denotes a product specific page that may not be enabled on your account. For more information, please contact Client Services.</td>
        </tr>
    </table>
    <%-- <div style="text-align: right;">
            <asp:HyperLink runat="server" ID="hypChangeLogs">View Change Logs</asp:HyperLink>
        </div>--%>
</asp:Panel>
