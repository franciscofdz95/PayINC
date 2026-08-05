<%@ Control Language="C#" AutoEventWireup="true"
    Inherits="ucontrol_wucCBEditPricePoint" Codebehind="wucCBEditPricePoint.ascx.cs" %>
<%@ Register Src="~/ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<div style="padding: 5px 5px;">
    <div class="tbrtools">
        <div class="tbrtoolsleft">
            <table>
                <tr>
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
        </div>
    </div>
</div>
<uc1:wucMessage ID="WucMessage1" runat="server" />
<asp:Panel runat="server" ID="pnlDetails" Style="padding-left: 10px; padding-bottom: 20px;
    width: 750px;">
    <fieldset>
        <legend>Price Point Response </legend>
        <table>
            <tr>
                <td>
                    If Price Point is:</td>
                <td style="width: 450px">
                    <asp:DropDownList ID="ddlPriceOperator" runat="server">
                        <asp:ListItem Value="">Select Operator</asp:ListItem>
                        <asp:ListItem Value="1">Less Than</asp:ListItem>
                        <asp:ListItem Value="2">Less Than or Equal To</asp:ListItem>
                        <asp:ListItem Value="3">Equal To</asp:ListItem>
                        <asp:ListItem Value="4">Greater Than or Equal To</asp:ListItem>
                        <asp:ListItem Value="5">Greater Than</asp:ListItem>
                    </asp:DropDownList>
                    <ig:WebCurrencyEditor ID="PricePoint" DataMode="decimal" runat="server" Width="80px"
                        MinValue="0.00" MaxValue="999999.99" MaxLength="8">
                    </ig:WebCurrencyEditor>
                </td>
            </tr>
            <tr>
                <td>
                    Then display this message:</td>
                <td>
                    <asp:TextBox ID="PricePointMessage" runat="server" TextMode="multiline" Height="100px"
                        Width="100%"></asp:TextBox>
                    <asp:HiddenField runat="server" ID="HidUID" Value="" />
                </td>
            </tr>
            <tr>
                <td>
                    Sort Order:</td>
                <td>
                    <asp:TextBox ID="SortOrder" runat="server"></asp:TextBox>
                    (leave blank for default)</td>
            </tr>
        </table>
    </fieldset>
</asp:Panel>
