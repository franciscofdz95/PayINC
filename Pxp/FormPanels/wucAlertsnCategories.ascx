<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucAlertsnCategories.ascx.cs"
    Inherits="wucAlertsnCategories" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="igl" %>
<%--<%@ Register Assembly="Infragistics2.WebUI.WebDataInput.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>--%>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>--%>
<%@ Register Src="~/FormPanels/wucContacts.ascx" TagName="wucContacts"
    TagPrefix="uc1" %>
<%@ Register Src="~/FormPanels/GatewayPage/wucGatewayPageURN.ascx" TagName="wucGatewayPageURN" TagPrefix="uc2" %>
<%@ Register Src="~/FormPanels/wucMessage.ascx" TagName="wucMessage" TagPrefix="uc3" %>

<script language="JavaScript" type="text/javascript">

    function CollapseExpand(object, txt, object1) {
        var div = document.getElementById(object);
        var object2 = document.getElementById(object1);
        if (txt == null) {
            if (div.style.display == "none") {
                div.style.display = "inline";
                object2.src = "../Images/close2.gif";
                object2.title = "open";
            }
            else {
                div.style.display = "none";
                object2.src = "../Images/open2.gif";
                object2.title = "close";
            }
        }
        else {
            div.style.display = txt;
            if (txt == 'none') {
                object2.src = "../Images/open2.gif";
                object2.title = "close";
            }
            else {
                object2.src = "../Images/close2.gif";
                object2.title = "open";
            }
        }
    }

    function expandAll(txt) {
        var gridViewCtlId = document.getElementById('<%=grdCat.ClientID%>');
        if (null != gridViewCtlId) {

            var i = 0;
            var j = 2;
            for (; i < (gridViewCtlId.rows.length) ; i = i + 1) {
                if (txt == '1') {
                    if (j < 10)
                        j = '0' + j;
                    CollapseExpand(gridViewCtlId.id + '_ctl' + j + '_div1', 'inline', gridViewCtlId.id + '_ctl' + j + '_img1');
                    j++;
                }
                else {
                    if (j < 10)
                        j = '0' + j;
                    CollapseExpand(gridViewCtlId.id + '_ctl' + j + '_div1', 'none', gridViewCtlId.id + '_ctl' + j + '_img1');
                    j++;
                }
            }
        }
    }

    function CloseMCC() {
        oWebDialogWindow1 = $find('<% =dlgContacts.ClientID %>');
        oWebDialogWindow1.set_windowState($IG.DialogWindowState.Hidden);
    }
</script>
<div>
    <uc3:wucMessage runat="server" ID="wucMessage1" />
    <br />
</div>
<asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:Panel ID="pnlDetail" runat="server" Height="" Width="100%">
        <asp:GridView ID="grdCat" AutoGenerateColumns="false" runat="server" AllowSorting="true"
            HorizontalAlign="left" OnSorting="grd_Sorting" Font-Names="Verdana" Font-Size="X-Small" 
            OnRowDataBound="grdCat_RowDataBound" DataKeyNames="CategoryID" ShowHeader="false" BorderColor="white"
            BorderStyle="None" GridLines="none" BorderWidth="0px" Width="100%">
            <Columns>
                <asp:TemplateField HeaderText="Category" SortExpression="Name">
                    <ItemTemplate>
                        <br />
                        <div class="title" style="width: 100%;">
                            <img runat="server" id='img1' src="~/Images/close2.gif" onmouseover="this.style.cursor='pointer';"
                                alt="img" title="open" />&nbsp;
                            <asp:Label Text='<% # Eval("Name")%>' runat="server" ID="lblName" ForeColor="#0a94d6"
                                Font-Bold="true"></asp:Label>
                            <hr class="line" />
                        </div>
                        <div id="div1" style="display: inline; padding: 0px 0px 10px 0px;" runat="server">
                            <asp:GridView ID="gvAlerts" runat="server" GridLines="none" Font-Names="Verdana" 
                                Font-Size="x-small" OnRowDataBound="gvAlerts_RowDataBound" EmptyDataText="No Alerts..." 
                                Width="100%" AutoGenerateColumns="false" DataKeyNames="CategoryID,AlertID" style="table-layout:fixed;"
                                CssClass="mGrid" OnRowCommand="gvAlerts_OnRowCommand">
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <Columns>
                                    <asp:BoundField DataField="Name" HeaderText="Alert Name" HeaderStyle-Width="125px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="125px" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" HeaderStyle-Width="225px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="225px" />
                                    <asp:TemplateField HeaderText="Enable" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:HiddenField runat="server" ID="hdnCurrentContacts" Value='<%#Eval("ContactEmailIds") %>' />
                                            <asp:HiddenField runat="server" ID="hdnUpdateContacts" Value='<%#Eval("ContactEmailIds") %>' />
                                            <asp:CheckBox runat="server" ID="Ischecked" AutoPostBack="true" OnCheckedChanged="chkEnable_CheckedChanged" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-Width="15px" HeaderStyle-Width="15px" ItemStyle-VerticalAlign="Top">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="lnkEmailTo" Text="To:" CausesValidation="false" Enabled="false" CommandName="EmailTo" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Email" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="150px">
                                        <ItemTemplate>
                                            <div style="word-wrap: break-word;">
                                                <asp:Label runat="server" ID="lblEmailTo" Text='<%#Eval("EmailTo") %>'></asp:Label>
                                            </div>    
                                            </td> </tr>  
                                            <asp:Panel runat="server" ID="myuniquerecurringtable" Visible="false">
                                                <tr runat="server"> 
                                                    <td colspan="5">
                                                            <uc2:wucGatewayPageURN ID="wucGatewayPageURN1" runat="server" />                                                   
                                                    </td>
                                                </tr>
                                           </asp:Panel>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>                        
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <igl:WebDialogWindow ID="dlgContacts" runat="server" Height="450px" InitialLocation="Centered"
                    Modal="True" Width="800px" WindowState="Hidden">
            <ContentPane ScrollBars="Hidden">
                <Template>
                    <uc1:wucContacts ID="pnlAlertContacts" runat="server" />
                </Template>
            </ContentPane>
            <Header CaptionText="Credit Card Transaction"></Header>
        </igl:WebDialogWindow>
    </asp:Panel>
    <asp:Label runat="server" ID="noData" Text="No Data..."></asp:Label>
    </ContentTemplate>
</asp:UpdatePanel>
