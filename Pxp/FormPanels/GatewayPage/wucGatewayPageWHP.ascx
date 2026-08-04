<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucGatewayPageWHP.ascx.cs" Inherits="pxp.FormPanels.GatewayPage.wucGatewayPageWHP" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor"
    TagPrefix="pxp" %>

<div class="dialog">
    <div class="pageheaderalt">
        &nbsp; <a class="tooltipclean" href="#">CURRENT THEME:<span> Currently loaded theme.</span></a>
        <hr class="line" />
    </div>
    <div style="padding: 5px;">
        <asp:PlaceHolder ID="phExtensionFailed" Visible="false" runat="server">
            <div>
                <span style="color: Red;">The logo has an invalid extension and could not be uploaded.</span>
            </div>
        </asp:PlaceHolder>
        <div style="margin-top: 10px; margin-bottom: 10px;">
            Wondering how to customize the look of your page? It's easy !
                                <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Documents/CheatSheet.pdf" Target="_blank" runat="server">View this CSS properties guide</asp:HyperLink>
        </div>
        <asp:PlaceHolder ID="phThemeName" runat="server">Theme Name:<span style="padding-left: 20px;">
            <asp:TextBox ID="txtThemeName" runat="server" /></span>&nbsp;
        </asp:PlaceHolder>
        <pxp:CSSEditor ID="cePage" IncludejQuery="true" AllowLogoUpload="false" OnExtensionFailed="cePage_ExtensionFailed"
            OnLogoUploading="cePage_LogoUploading" OnLogoDeleted="cePage_LogoDeleted" runat="server" />
        <div>
            <asp:Button ID="btnPreview" CausesValidation="false" CssClass="Button" OnClick="btnPreview_Click"
                Text="Preview" runat="server" />&nbsp;
                                <asp:Button ID="btnActivateTheme" Text="Activate Theme" OnClick="btnActivateTheme_Click"
                                    runat="server" />
        </div>
    </div>
    <div class="pageheaderalt" style="margin-top: 10px;">
        &nbsp; <a class="tooltipclean" href="#">THEME HISTORY:<span> This is a list of saved
                                themes. </span></a>
        <hr class="line" />
    </div>
    <div style="padding: 5px;">
        <asp:GridView ID="gvThemes" CssClass="mGrid" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="false"
            EmptyDataText="There are currently no themes" DataKeyNames="ThemeID" OnRowDataBound="gvThemes_RowDataBound"
            OnSelectedIndexChanging="gvThemes_SelectedIndexChanging" runat="server">
            <SelectedRowStyle BackColor="#fffacd" />
            <Columns>
                <asp:CommandField ItemStyle-HorizontalAlign="Center" ButtonType="Link" SelectText="Select"
                    ShowSelectButton="true" />
                <asp:BoundField HeaderText="Name" DataField="Name" />
                <asp:TemplateField HeaderText="Image Logo">
                    <ItemTemplate>
                        <asp:Image ID="imgLogo" ImageUrl="~/Images/attachment.png" runat="server" Visible="false" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    <asp:Panel ID="pnlTools" runat="server" Height="" Width="" HorizontalAlign="Center">
        <p>
            <asp:Button ID="btnAddTheme" CssClass="button" runat="server" Text="Add" CausesValidation="false"
                OnClick="btnAddTheme_Click" Visible="true" />&nbsp;
                               <%--  <asp:Button ID="btnEditTheme" ValidationGroup="Themes" CssClass="buttondisabled"
                                        runat="server" Text="Edit" Enabled="False" OnClick="btnEditTheme_Click" />
                                    &nbsp;--%>
            <asp:Button ID="btnSave" ValidationGroup="Themes" CssClass="buttondisabled" runat="server"
                Text="Save" Enabled="False" OnClick="btnSave_Click" />
            &nbsp;
                                    <asp:Button ID="btnCancel" CssClass="buttondisabled" runat="server" Text="Cancel"
                                        CausesValidation="False" Enabled="False" OnClick="btnCancel_Click" />&nbsp;
                                    <asp:Button ID="btnReset" CssClass="buttondisabled" runat="server" Text="Reset" CausesValidation="False"
                                        OnClick="btnReset_Click" Enabled="False" />
        </p>
    </asp:Panel>
</div>
