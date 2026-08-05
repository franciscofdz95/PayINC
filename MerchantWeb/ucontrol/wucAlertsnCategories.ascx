<%@ Control Language="C#" AutoEventWireup="True"
    Inherits="wucAlertsnCategories" Codebehind="wucAlertsnCategories.ascx.cs" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="igl" %>

<%@ Register Src="~/ucontrol/wucAlertContacts.ascx" TagName="wucContacts"
    TagPrefix="uc1" %>

<script language="JavaScript" type="text/javascript">
        function CollapseExpand(object,txt,object1)
        {
            var div = document.getElementById(object); 
            var object2 = document.getElementById(object1);   
            if(txt == null)
            {
                if(div.style.display == "none")
                {
                   div.style.display = "inline";
                   object2.src = "../../Images/close.gif";
                }
                else
                {
                   div.style.display = "none";
                   object2.src = "../../Images/open.gif";
                }   
            }
            else
            {
                div.style.display = txt;
                if(txt == 'none')
                    object2.src = "../../Images/open.gif";
                else
                    object2.src = "../../Images/close.gif";
            }
        }
        
        function expandAll(txt)
        {            
            var gridViewCtlId = document.getElementById('<%=grdCat.ClientID%>');
            if (null != gridViewCtlId)
            {
             
                var i = 0;
                var j = 2;
                for(;i<(gridViewCtlId.rows.length);i=i+1)
                {  
                    if(txt == '1')                    
                    {                    
                      if(j<10)
                       j ='0'+j;                        
                      CollapseExpand(gridViewCtlId.id+'_ctl'+j+'_div1','inline',gridViewCtlId.id+'_ctl'+j+'_img1');
                      j++;
                    }
                    else
                    {
                      if(j<10)
                        j ='0'+j; 
                      CollapseExpand(gridViewCtlId.id+'_ctl'+j+'_div1','none',gridViewCtlId.id+'_ctl'+j+'_img1'); 
                      j++;
                    }
                }
            }
      }

      function CloseMCC() {
          oWebDialogWindow1 = $find('<% =dlgAlertContacts.ClientID %>');
          oWebDialogWindow1.set_windowState($IG.DialogWindowState.Hidden);
      }
</script>

<asp:Label ID="lblError" runat="server" Font-Size="10pt" ForeColor="Red"></asp:Label>
<fieldset>
   <legend>Merchant Alerts</legend>
    <%-- <br />
    <div style="width: 100%">
        <div class="buckethdrleft">
            <asp:Panel runat="server" ID="pnl1">
                <a id="lnkExpandAll" onmouseover="this.style.cursor='pointer';" onclick="expandAll('1')">
                    Expand All</a> | <a id="lnkCollapseAll" onmouseover="this.style.cursor='pointer';"
                        onclick="expandAll('0')">Collapse All</a>
            </asp:Panel>
        </div>
        <div class="buckethdright">
            &nbsp;</div>
    </div>
    <hr />--%>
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
                            <asp:Label Text='<% # Eval("Name") %>' runat="server" ID="lblName" ForeColor="#0a94d6"
                                Font-Bold="true"></asp:Label>
                            <hr class="line" />
                        </div>
                        <div id="div1" style="display: inline; padding: 0px 0px 10px 0px;" runat="server">
                            <asp:GridView ID="gvAlerts" runat="server" GridLines="none" Font-Names="Verdana" OnRowCommand="gvAlerts_OnRowCommand"
                                Font-Size="x-small" OnRowDataBound="gvAlerts_RowDataBound" EmptyDataText="No Alerts..." style="table-layout: fixed;"
                                Width="100%" AutoGenerateColumns="false" DataKeyNames="CategoryID,AlertID" CssClass="mGrid">
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <HeaderStyle HorizontalAlign="center" />
                                <Columns>
                                    <asp:BoundField DataField="Name" HeaderText="Alert Name" HeaderStyle-Width="125px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="125px" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" HeaderStyle-Width="225px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="225px" />
                                    <asp:TemplateField HeaderText="Enable" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="50px" >
                                        <ItemTemplate>
                                            <asp:HiddenField runat="server" ID="hdnCurrentContacts" Value='<%#Eval("ContactEmailIds") %>' />
                                            <asp:HiddenField runat="server" ID="hdnUpdateContacts" Value='<%#Eval("ContactEmailIds") %>' />
                                            <asp:CheckBox runat="server" ID="Ischecked" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-Width="15px" HeaderStyle-Width="15px" ItemStyle-VerticalAlign="Top">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="lnkEmailTo" Text="To:" CausesValidation="false" Enabled="false" CommandName="EmailTo" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                     <asp:TemplateField HeaderText="Email" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"  >
                                        <ItemTemplate>
                                            <div style="word-wrap: break-word;"><asp:Label runat="server" ID="lblEmailTo" Text='<%#Eval("EmailTo") %>'></asp:Label></div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <igl:WebDialogWindow ID="dlgAlertContacts" runat="server" Height="450px" InitialLocation="Centered"
                    Modal="True" Width="800px" WindowState="Hidden">
            <ContentPane ScrollBars="Hidden">
                <Template>
                    <uc1:wucContacts ID="pnlAlertContacts" runat="server" />
                </Template>
            </ContentPane>
            <Header CaptionText="Alert Options"></Header>
        </igl:WebDialogWindow>
    </asp:Panel>
    <asp:Label runat="server" ID="noData" Text="No Data..."></asp:Label>
</fieldset>
