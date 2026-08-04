<%@ Page Language="C#" MasterPageFile="~/MasterPageLogin.master" AutoEventWireup="true" Inherits="frmChangePassword" Theme="" Title="Change Password" CodeBehind="frmChangePassword.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <script language='JavaScript' type="text/javascript">
        
        function CheckLabel() {

            if (Page_ClientValidate()) {
                return true;
            }
            var lblError = $('#<%=lblError.ClientID %>');
             if (lblError.length > 0) {
                 lblError.text('');
                 lblError.hide();
             }
             return false;
         }           

    </script>
    <asp:Label ID="lblError" CssClass="errorSpan col-md-6 col-sm-6 col-12 offset-md-3 offset-sm-3 form-group" runat="server" Text=""></asp:Label>
    <asp:ValidationSummary CssClass="error col-md-6 col-sm-6 col-12 offset-md-3 offset-sm-3 form-group" ID="ValidationSummary1" runat="server" />
    <div class="col-md-12 col-lg-6 col-sm-6 col-12 offset-lg-3 page-right text-center resetForm">
        <h1 class="page-title">Change Password</h1>
        <div class="row">
            <div class="col-lg-12 col-12">
                <div class="form-group">
                    <asp:TextBox ID="txtOldPassword" CssClass="form-control" placeholder="Old Password" runat="server" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtOldPassword"
                        Display="None" ErrorMessage="Must enter your old password."></asp:RequiredFieldValidator>&nbsp;
                            <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToCompare="txtOldPassword"
                                ControlToValidate="txtNewPassword" Display="None" ErrorMessage="New password cannot be the same as old password."
                                Operator="NotEqual"></asp:CompareValidator>
                </div>
                <div class="form-group">
                    <asp:TextBox ID="txtNewPassword" CssClass="form-control" placeholder="New Password" runat="server" TextMode="Password"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtNewPassword" Display="None" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNewPassword"
                        Display="None" ErrorMessage="Must enter a new password."></asp:RequiredFieldValidator>
                </div>
                <div class="form-group">
                       <asp:TextBox ID="txtConfirmation" CssClass="form-control"  placeholder="Confirmation"  runat="server" TextMode="Password"></asp:TextBox>
                    <asp:CompareValidator ID="CompareValidator1" runat="server" Display="None" ErrorMessage="Confirmation password does not match new password."
                                        ControlToCompare="txtNewPassword" ControlToValidate="txtConfirmation"></asp:CompareValidator>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtConfirmation"
                                        Display="None" ErrorMessage="Must enter a confirmation."></asp:RequiredFieldValidator>
                    </div>
                <div class="form-group">
                      <asp:Button ID="btnChange" runat="server" CssClass="btn btn-primary" Text="Change" OnClientClick="return CheckLabel();" OnClick="btnChange_Click" />&nbsp;<asp:Button
                                        ID="btnCancel" CssClass="btn btn-primary" runat="server" OnClientClick="Page_ValidationActive =false;" CausesValidation="false"  Text="Cancel" OnClick="btnCancel_Click" />
                </div>
                </div>
            </div>
        </div>
</asp:Content>
