<%@ Page Language="C#" MasterPageFile="~/MasterPageReport.master" AutoEventWireup="true" Inherits="web_SecureChargebackForms_frmChargebackRuleset"
    Title="Case Templates" Codebehind="frmChargebackRuleset.aspx.cs" %>

<%@ Register Src="../../ucontrol/wucCBEditStandard.ascx" TagName="wucCBEditStandard"
    TagPrefix="uc5" %>
<%--<%@ Register Src="../../ucontrol/wucCBEditPricePoint.ascx" TagName="wucCBEditPricePoint"
    TagPrefix="uc6" %>--%>
<%@ Register Src="../../ucontrol/wucCBEditAVS.ascx" TagName="wucCBEditAVS" TagPrefix="uc7" %>

    
<%@ Register Src="../../ucontrol/wucCBRulesetGridAVS.ascx" TagName="wucCBRulesetGridAVS"
    TagPrefix="uc2" %>
<%--<%@ Register Src="../../ucontrol/wucCBRulesetGridPricePoint.ascx" TagName="wucCBRulesetGridPricePoint"
    TagPrefix="uc3" %>--%>
<%@ Register Src="../../ucontrol/wucCBRulesetGridStandard.ascx" TagName="wucCBRulesetGridStandard"
    TagPrefix="uc4" %>
    

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
    
<%@ Register Src="../../ucontrol/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>

<%@ MasterType VirtualPath="~/MasterPageReport.master" %>
<%@ Reference Control="~/ucontrol/wucCBRulesetGridStandard.ascx" %>

<asp:Content ID="Content0" ContentPlaceHolderID="cphHeader" runat="server">

    <script type="text/javascript" src="../../js/jquery.cookie.js"></script>

    <script type="text/javascript" src="../../js/jquery.toggle_heading.js"></script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="commonpadding">
                <div class="pageheader">
                    Response Templates
                </div>
                <uc1:wucMessage ID="WucMessage1" runat="server" />
                <asp:Panel runat="server" ID="pnlGrids" Style="padding-left: 0; padding-bottom: 20px;
                    width: 100%">
                    <div style="padding-left: 10px">
                        Response Templates allow you to insert predefined text into your dispute letters.
                        Modify your template messages here to be generated according to corresponding criteria
                        from each of the cases.
                        <br /><br />
                        <ig:WebTab runat="server" ID="TabControl" Enabled="true" Width="700px">
                            <PostBackOptions EnableAjax="True" EnableAsyncUpdateAllTabs="True" />
                            <Tabs>
                                <ig:ContentTabItem Text="Reason Code Template" EnableDynamicUpdatePanel="False" runat="server">
                                    <Template>
                                        <div style="padding: 10px" class="overridefonts">
                                            <uc4:wucCBRulesetGridStandard ID="WucCBRulesetGridStandard1" runat="server" />
                                        </div>
                                    </Template>
                                </ig:ContentTabItem>
                                <ig:ContentTabItem Text="AVS Template" EnableDynamicUpdatePanel="False" runat="server">
                                    <Template>
                                        <div style="padding: 10px" class="overridefonts">
                                            <uc2:wucCBRulesetGridAVS ID="WucCBRulesetGridAVS1" runat="server" />
                                        </div>
                                    </Template>
                                </ig:ContentTabItem>
                                <%--<ig:ContentTabItem Text="Price Point Template" EnableDynamicUpdatePanel="False"  runat="server">
                                    <Template>
                                        <div style="padding: 10px" class="overridefonts">
                                            <asp:Button ID="Button3" runat="server" CommandName="AddPricePoint" Text="Add Price Point Ruleset"
                                                OnClick="ButtonAddPricePoint_Click" />
                                            <uc3:wucCBRulesetGridPricePoint ID="WucCBRulesetGridPricePoint1" runat="server" />
                                        </div>
                                    </Template>
                                </ig:ContentTabItem>--%>
                            </Tabs>
                        </ig:WebTab>
                    </div>
                </asp:Panel>
            </div>
            <ig:WebDialogWindow ID="WebDialogWindow1" runat="server" Height="500px" Width="800px"
                InitialLocation="Centered" Modal="True" WindowState="Hidden">
                <ContentPane>
                    <Template>
                        <uc5:wucCBEditStandard ID="WucCBEditStandard1" runat="server" />
                    </Template>
                </ContentPane>
                <Header CaptionText="Standard">
                </Header>
            </ig:WebDialogWindow>
          <%--  <ig:WebDialogWindow ID="WebDialogWindow2" runat="server" Height="500px" Width="800px"
                InitialLocation="Centered" Modal="True" WindowState="Hidden">
                <ContentPane>
                    <Template>
                        <uc6:wucCBEditPricePoint ID="WucCBEditPricePoint1" runat="server" />
                    </Template>
                </ContentPane>
                <Header CaptionText="Price Point">
                </Header>
            </ig:WebDialogWindow>--%>
            <ig:WebDialogWindow ID="WebDialogWindow3" runat="server" Height="500px" Width="800px"
                InitialLocation="Centered" Modal="True" WindowState="Hidden">
                <ContentPane>
                    <Template>
                        <uc7:wucCBEditAVS ID="WucCBEditAVS1" runat="server" />
                    </Template>
                </ContentPane>
                <Header CaptionText="AVS">
                </Header>
            </ig:WebDialogWindow>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
