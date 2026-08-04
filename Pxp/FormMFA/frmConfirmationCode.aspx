<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPageMFA.Master" AutoEventWireup="true" CodeBehind="frmConfirmationCode.aspx.cs" Inherits="pxp.FormMFA.frmConfirmationCode" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script>

    const COUNTER_KEY = 'my-counter';
    var otpTimer = '<%= PaymentXP.BusinessObjects.Constants.OTP_EXPIRATION_INTERVAL %>'
    function countDown(i, callback) {
        //callback = callback || function(){};
        timer = setInterval(function () {
            minutes = parseInt(i / 60, 10);
            seconds = parseInt(i % 60, 10);

            minutes = minutes < 10 ? "0" + minutes : minutes;
            seconds = seconds < 10 ? "0" + seconds : seconds;

            document.getElementById("demo").innerHTML = "OTP has been generated with validity of  " + minutes + ":" + seconds;

            if ((i--) > 0) {
                window.sessionStorage.setItem(COUNTER_KEY, i);
            }
            else if (i < 0) {
                clearInterval(timer);
                document.getElementById("demo").innerHTML = "";
            }
            else {
                window.sessionStorage.removeItem(COUNTER_KEY);
                clearInterval(timer);
                callback();
            }
        }, 1000);
    }

    window.onload = function () {
        var countDownTime = window.sessionStorage.getItem(COUNTER_KEY) || otpTimer;
        countDown(countDownTime, function () {
            $('#myModal').modal('show');
        });
    };

    function ResendOTP() {
        window.sessionStorage.removeItem(COUNTER_KEY);
        clearInterval(timer);
        callback();
    }

</script>


    <div class="imgLogo">
        <asp:Image ID="imgLogo" runat="server" AlternateText="KORT" ImageUrl="~/images/KortWhiteLogo.png" />
    </div>
    <div class="content">
    
        <div class="box">
            <div class="container">
                <asp:Panel ID="pnlError" runat="server" Visible="false">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server"></asp:ValidationSummary>
                    <div class="spacer-bottom-5"></div>
                </asp:Panel>
                <asp:Panel ID="pnlVerify" runat="server">
                    <asp:Image ID="iconemail" CssClass="icon_email" runat="server" AlternateText="KORT" ImageUrl="~/images/kort_icon_email.png" />
    
                    <h2>Verify with your email</h2>

                     <br />
                     <p id="demo"></p>

                    <div class="alert-warning"">
                        Haven't received an email? 
                        <asp:LinkButton ID="btnSendEmailAgain" runat="server" class="link-btn" OnClick="btnSendAgain_Click" OnClientClick="ResendOTP()">Send again</asp:LinkButton>
                    </div>
                
                    <p>
                        <asp:Label ID="lblEmail" runat="server"></asp:Label></p>
                    <br />
                    <p>We sent an email to you. Enter the code below.</p>
    
                    <br />
                    <div class="center">
                        <asp:CheckBox runat="server" ID="cbKeepLogin" Text="Remember this device"/>
                        <span class="tooltip">You will have up to 100 logins shared across all remembered devices/browsers before re-authentication is required.</span>
                    </div>
                    <br />
                    <div class="center">
                        <asp:TextBox ID="txtCode" runat="server" CssClass="center" Style="text-align: center; font-size: 16px;"></asp:TextBox>
                    </div>
    
    
                    <br />
                    <br />
                    <asp:Button ID="btnVerifyCode" runat="server" class="btn-primary" Text="Verify code" OnClick="btnVerifyCode_Click" />
                    <div class="spacer-bottom-5"></div>
                </asp:Panel>
            </div>
    
        </div>
    </div>

</asp:Content>
