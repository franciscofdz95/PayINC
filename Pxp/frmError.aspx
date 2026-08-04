<%@ Page Language="C#" MasterPageFile="~/MasterPageLogin.master" AutoEventWireup="true" Theme="" Inherits="frmError" Title="Error Handler" CodeBehind="frmError.aspx.cs" %>
<%-- Update Design for PXP-6983 by Ali Khan --%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="col-md-12 col-lg-6 col-sm-6 col-12 offset-lg-3 page-right text-center">

        <h2 class="page-title">Error Handler</h2>

        <div class="row">
            <div class="col-lg-12 col-12">
                <div class="form-group">
                    An error has occurred in the application. The Site Administrator has been Notified. Please try again later.
                </div>
                <div class="form-group">
                    <asp:HyperLink ID="HyperLink1"  NavigateUrl="~/frmlogin.aspx" runat="server">Return to Login Page</asp:HyperLink>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

