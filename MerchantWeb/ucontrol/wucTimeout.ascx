<%@ Control Language="C#" AutoEventWireup="true" Inherits="ucontrol_wucTimeout" Codebehind="wucTimeout.ascx.cs" %>
<div id="modalPage">
    <div class="modalBackground">
    </div>
    <div class="modalContainer">
        <div class="modal">
            <div class="titlebar functional">
                <h2>
                    Your session is about to expire!</h2>
            </div>
            <div class="modalTop">
                <br />
                <p>
                    <span id="msg">There has been no server activity for an extended period of time. Your
                        session will time out in <b><font color='red'>2 minutes</font></b>.</span>
                </p>
                <p>
                    Click OK to continue your session, or click logout to end it.
                </p>
                <p>
                    If you do not respond within two minutes your session will be terminated and you
                    will lose any unsaved work on the current page.
                </p>
                <p align="center">
                    <a style="color: #00c7ff;" href="#" onclick="stillHere()">OK</a>&nbsp;&nbsp; <a style="color: #00c7ff;"
                        href="#" onclick="goAway()">Logout</a>
                </p>
            </div>
        </div>
    </div>
</div>
