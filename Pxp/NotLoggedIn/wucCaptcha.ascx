<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucCaptcha.ascx.cs" Inherits="pxp.NotLoggedIn.wucCaptcha" %>

<a onclick="refreshPage()" href="" class="button" style="font-style: unset; color: #fff;">Refresh</a>
<br />
<br />
<asp:Image ID="imgCaptchaImage" runat="server" ImageUrl="~/NotLoggedIn/PageImageCaptcha.aspx" />
<br />
<br />
<asp:TextBox ID="txtCaptchaCode" runat="server"></asp:TextBox>
<asp:RequiredFieldValidator SetFocusOnError="true" ID="RequiredFieldValidatorCaptcha" ControlToValidate="txtCaptchaCode" ErrorMessage="Captcha is required" runat="server" />
<br />
<asp:Label ID="lblError" runat="server" Visible="false" style="color: red;"></asp:Label>

<script>
    var refreshPage = function(e) {
        e.preventDefault();
        window.location.reload();
    }
</script>