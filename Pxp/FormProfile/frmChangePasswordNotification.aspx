<%@ Page Language="C#" MasterPageFile="~/MasterPageLogin.master" Theme="" AutoEventWireup="true" Inherits="frmChangePasswordNotification" Title="Change Password Notification" CodeBehind="frmChangePasswordNotification.aspx.cs" %>

<%-- Update Design for PXP-6983 by Ali Khan--%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="col-md-12 col-lg-6 col-sm-6 col-12 offset-lg-3 page-right text-center">

        <h2 class="page-title">
            <asp:Label ID="lblMessage" runat="server" Text="Label"></asp:Label></></h2>

        <div class="row">
            <div class="col-lg-12 col-12">
                <div class="form-group">
                    <asp:Button ID="btnChangeNow" runat="server" CssClass="btn btn-primary" Text="Change Now" OnClick="btnChangeNow_Click" />
                </div>
                <div class="form-group">
                    <asp:Button ID="btnChangeLater" runat="server" Text="Change Later" CssClass="btn btn-primary" OnClick="btnChangeLater_Click" />
                </div>

            </div>
        </div>
    </div>
</asp:Content>
