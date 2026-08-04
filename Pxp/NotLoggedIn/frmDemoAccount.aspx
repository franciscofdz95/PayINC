<%@ Page Language="C#" MasterPageFile="~/MasterPageNotLoggedIn.master" AutoEventWireup="true" Inherits="NotLoggedIn_DemoAccount" Title="Demo Account" Codebehind="frmDemoAccount.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="mps-demo-account">
        <span class="mps-label">Demo Account</span>
       <%-- <asp:MultiView ID="mvDemoAccount" ActiveViewIndex="0" runat='server'>
            <asp:View ID="vwForm" runat="server">
                <fieldset>
                    <legend>Sign up for a demo account</legend>
                    <div class="mps-field">
                        <div class="mps-control-label">
                            Full Name:
                        </div>
                        <div class="mps-control">
                            <asp:TextBox ID="txtFullName" runat="server" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtFullName"
                                ErrorMessage="Full name is required." Display="Dynamic" runat="server" />
                        </div>
                    </div>
                    <div class="mps-field">
                        <div class="mps-control-label">
                            Phone Number:</div>
                        <div class="mps-control">
                            <asp:TextBox ID="txtPhoneNumber" runat="server" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtPhoneNumber"
                                ErrorMessage="Phone number is required." Display="Dynamic" runat="server" />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" ControlToValidate="txtPhoneNumber"
                                ErrorMessage="Phone number must be in the correct format." ValidationExpression="\D?(\d{3})\D?\D?(\d{3})\D?(\d{4})"
                                Display="dynamic" runat="server" />
                        </div>
                    </div>
                    <div class="mps-field">
                        <div class="mps-control-label">
                            Email:
                        </div>
                        <div class="mps-control">
                            <asp:TextBox ID="txtEmail" runat="server" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtEmail"
                                ErrorMessage="E-mail is required." Display="Dynamic" runat="server" />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" ControlToValidate="txtEmail"
                                ErrorMessage="Email must be in the correct format." ValidationExpression="[\w-\.]+@([\w-]+\.)+[\w-]{2,4}"
                                Display="dynamic" runat="server" />
                        </div>
                    </div>
                    <div class="mps-field">
                        <div class="mps-control-label">
                            <ig:WebScriptManager ID="WebScriptManager1" runat="server">
                            </ig:WebScriptManager>
                            <ig:WebCaptcha ID="WebCaptcha1" runat="server" Width="250px">
                            </ig:WebCaptcha>                            
                        </div>
                    </div>
                    <div class="mps-field">
                        <div class="mps-control-label">
                            <asp:CheckBox ID="cbxTermsOfUsage" runat="server" />
                            I accept the <a href="javascript:void(0);" onclick="window.open('frmTermsOfUse.aspx', '_blank');">
                                Terms Of Usage</a>
                            <div>
                                <asp:CustomValidator ID="CustomValidator1" Display="Dynamic" ErrorMessage="You have to agree to the Terms Of Usage to continue."
                                    OnServerValidate="cvTermsOfUsage_ServerValidate" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div class="mps-field">
                        <div class="mps-control-label">
                            <asp:CheckBox ID="cbxContact" Checked="true" runat="server" Text="Yes, I would like someone to contact me to learn more about Payment XP." />
                        </div>
                    </div>
                    <div class="mps-field">
                        <div class="mps-control-label">
                            <asp:Button ID="btnSubmit" OnClick="btnSubmit_Click" CssClass="button" Text="Submit »"
                                runat="server" />
                        </div>
                    </div>
                </fieldset>
            </asp:View>
            <asp:View ID="vwConfirmation" runat="server">
                <fieldset>
                    <legend>Thank you</legend>Your account has been submitted. Thank you.
                </fieldset>
            </asp:View>
        </asp:MultiView>--%>
    </div>
</asp:Content>
