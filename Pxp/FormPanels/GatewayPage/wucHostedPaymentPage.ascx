<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucHostedPaymentPage.ascx.cs" Inherits="pxp.FormPanels.GatewayPage.wucHostedPaymentPage" %>
<%@ Register Assembly="PaymentXP.WebControls" Namespace="PaymentXP.WebControls.Editor"
    TagPrefix="pxp" %>
<div class="dialog">


    <div class="pageheaderalt">
        <a class="tooltipclean" href="#">SAVED THEMES:<span>All saved themes</span></a>
        <hr class="line" />
    </div>

    <asp:Panel runat="server" ID="pnlGrid">

        <asp:GridView ID="gvThemes" CssClass="mGrid" AlternatingRowStyle-CssClass="alt" AutoGenerateColumns="False"
            EmptyDataText="There are currently no themes" DataKeyNames="ThemeID" OnRowDataBound="gvThemes_RowDataBound"
            OnSelectedIndexChanging="gvThemes_SelectedIndexChanging" runat="server">
            <SelectedRowStyle BackColor="#fffacd" />
            <AlternatingRowStyle CssClass="alt" />
            <Columns>
                <asp:CommandField ButtonType="Link" ItemStyle-HorizontalAlign="Center" SelectText="Select" ShowSelectButton="true">
                    <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:TemplateField HeaderText="Active">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblActive"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

    </asp:Panel>


    <asp:Panel runat="server" Visible="false" ID="pnlEdit">

        <p>
            Wondering how to customize the look of your page? It's easy !
                                <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Documents/CheatSheet.pdf" Target="_blank" runat="server">View this CSS properties guide</asp:HyperLink>
        </p>

        <p>
            Theme name:<asp:TextBox ID="txtThemeName" runat="server" />
        </p>

        <pxp:CSSEditor ID="cePage" IncludejQuery="false" AllowLogoUpload="false" OnExtensionFailed="cePage_ExtensionFailed"
            OnLogoUploading="cePage_LogoUploading" OnLogoDeleted="cePage_LogoDeleted" runat="server" />


        <asp:Button ID="btnPreview" CausesValidation="false" CssClass="Button" OnClick="btnPreview_Click"
            Text="Preview" runat="server" />&nbsp;
                                <asp:Button ID="btnActivateTheme" Text="Activate Theme" OnClick="btnActivateTheme_Click"
                                    runat="server" />
        <asp:Panel ID="pnlTools" runat="server">
            &nbsp;
                                    <asp:Button ID="btnEditTheme" ValidationGroup="Themes" CssClass="buttondisabled"
                                        runat="server" Text="Edit" Enabled="False" OnClick="btnEditTheme_Click" />
            &nbsp;
                                    <asp:Button ID="btnSave" ValidationGroup="Themes" CssClass="buttondisabled" runat="server"
                                        Text="Save" Enabled="False" OnClick="btnSave_Click" />
            &nbsp;
                                    <asp:Button ID="btnCancel" CssClass="buttondisabled" runat="server" Text="Cancel"
                                        CausesValidation="False" Enabled="False" OnClick="btnCancel_Click" />&nbsp;
                                    <asp:Button ID="btnReset" CssClass="buttondisabled" runat="server" Text="Reset" CausesValidation="False"
                                        OnClick="btnReset_Click" Enabled="False" />


        </asp:Panel>



    </asp:Panel>

    <asp:Button ID="btnAddTheme" CssClass="button" runat="server" Text="Add New Theme" CausesValidation="false"
        OnClick="btnAddTheme_Click" Visible="true" />

</div>
