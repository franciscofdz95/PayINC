<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBEditStandard" Codebehind="wucCBEditStandard.ascx.cs" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="~/ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>

<div class="overridefonts">
    <div class="tbrtools">
        <div class="tbrtoolsleft">
        
            <table>
                <tr>
                    <td>
                        <igtxt:WebImageButton Visible="false" ID="btnAdd" runat="server" Text="Add" CommandName="Add"
                            AccessKey="e" OnClick="tbrTools_ButtonClicked" CausesValidation="False">
                            <Appearance>
                                <Image Url="~/Images/add2.png" />
                            </Appearance>
                        </igtxt:WebImageButton>
                    </td>
                    <td>
                        <igtxt:WebImageButton ID="btnEdit" runat="server" Text="Edit" CommandName="Edit"
                            AccessKey="e" OnClick="tbrTools_ButtonClicked" CausesValidation="False">
                            <Appearance>
                                <Image Url="~/Images/edit.png" />
                            </Appearance>
                        </igtxt:WebImageButton>
                    </td>
                    <td>
                        <igtxt:WebImageButton ID="btnSave" runat="server" Text="Save" Enabled="false" AccessKey="s"
                            CausesValidation="False" CommandName="Save" OnClick="tbrTools_ButtonClicked"
                            ClickOnEnterKey="false" ClickOnSpaceKey="false" TabIndex="123">
                            <Appearance>
                                <Image Url="~/Images/disk_blue.png" />
                            </Appearance>
                            <ClientSideEvents Click="btnSave_Click" />
                        </igtxt:WebImageButton>
                    </td>
                    <td>
                        <igtxt:WebImageButton ID="btnSaveAdd" Visible="false" runat="server" Text="Save, Add New"
                            Enabled="false" AccessKey="s" CausesValidation="False" CommandName="SaveAdd"
                            OnClick="tbrTools_ButtonClicked" ClickOnEnterKey="false" ClickOnSpaceKey="false"
                            TabIndex="123">
                            <Appearance>
                                <Image Url="~/Images/disk_blue.png" />
                            </Appearance>
                            <ClientSideEvents Click="btnSave_Click" />
                        </igtxt:WebImageButton>
                    </td>
                    <td>
                        <igtxt:WebImageButton ID="btnCancel" runat="server" Text="Cancel" Enabled="false"
                            AccessKey="c" CommandName="Cancel" OnClick="tbrTools_ButtonClicked" CausesValidation="False"
                            TabIndex="124">
                            <Appearance>
                                <Image Url="~/Images/disk_blue_error.png" />
                            </Appearance>
                        </igtxt:WebImageButton>
                    </td>
                    <td>
                        <igtxt:WebImageButton ID="btnRefresh" runat="server" Text="Refresh" CommandName="Refresh"
                            AccessKey="r" OnClick="tbrTools_ButtonClicked" CausesValidation="False" TabIndex="125">
                            <Appearance>
                                <Image Url="~/Images/refresh.png" />
                            </Appearance>
                        </igtxt:WebImageButton>
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
            <%--  <asp:HyperLink runat="server" ID="hypBack" NavigateUrl="~/web/secureChargebackForms/frmChargebackRuleset.aspx"
                Visible="False">Back To Ruleset Listing</asp:HyperLink>--%>
        </div>
    </div>

<uc1:wucMessage ID="WucMessage1" runat="server" />
<div style="padding: 13px">
    Chargeback Details:
    <ul>
        <asp:Label ID="litDetails" runat="server"></asp:Label>
    </ul>
    Dispute Instructions:
    <ul>
        <asp:Label ID="litDispute" runat="server"></asp:Label>
    </ul>
</div>
<asp:Panel runat="server" ID="pnlDetails" Style="padding-left: 10px; padding-bottom: 20px;
    width: 750px;">
    <fieldset>
        <legend>Standard Response </legend>
        <table width="100%">
            <tr>
                <td width="150">
                    Card Type:</td>
                <td>
                    <%--<asp:RadioButtonList ID="CardTypeID" runat="server" OnSelectedIndexChanged="rblCardType_SelectedIndexChanged"
                        AutoPostBack="true">
                        <asp:ListItem Value="1">Visa</asp:ListItem>
                        <asp:ListItem Value="2">Mastercard</asp:ListItem>
                        <asp:ListItem Value="4">Discover</asp:ListItem>
                    </asp:RadioButtonList>
                    --%>
                    <asp:Label runat="server" ID="CardTypeID"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Response Code:</td>
                <td>
                    <%--<asp:DropDownList ID="CBReasonCodeID" Width="600px" runat="server">
                        <asp:ListItem>Select a Card Type First</asp:ListItem>
                    </asp:DropDownList>
                    --%>
                    <asp:Label runat="server" ID="CBReasonCodeID"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    Standard Message:</td>
                <td>
                    <asp:TextBox ID="StandardMessage" runat="server" TextMode="multiline" Height="100px"
                        Width="600px"></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
</asp:Panel>
</div>