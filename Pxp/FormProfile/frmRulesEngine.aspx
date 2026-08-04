<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPageTransactions.master"
    Title="Rules Engine" Inherits="frmRulesEngine" Codebehind="frmRulesEngine.aspx.cs" %>

<%@ Register Assembly="Infragistics45.Web.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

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
                   object2.src = "../Images/minus.JPG";
                }
                else
                {
                   div.style.display = "none";
                   object2.src = "../Images/plus.JPG";
                }   
            }
            else
            {
                div.style.display = txt;
                if(txt == 'none')
                    object2.src = "../Images/plus.JPG";
                else
                    object2.src = "../Images/minus.JPG";
            }
        }
        
        function expandAll(txt)
        {            
            var gridViewCtlId = document.getElementById('<%=grdRules.ClientID%>');
            if (null != gridViewCtlId)
            {                           
                var i = 1;
                var j = 2;                
                for(;i<(gridViewCtlId.rows.length - 1);i=i+2)
                {   
                    if(txt == '1')                    
                    {                  
                      if(j<10)
                      j ='0'+j;                       
                      CollapseExpand(gridViewCtlId.rows[i].cells[2].innerText,'inline',gridViewCtlId.id+'_ctl'+j+'_img3');
                      j++;
                    }
                    else
                    {
                      if(j<10)
                        j ='0'+j; 
                      CollapseExpand(gridViewCtlId.rows[i].cells[2].innerText,'none',gridViewCtlId.id+'_ctl'+j+'_img3'); 
                      j++;
                    }
                }
            }
        }
        
        function PriorityDown(ruleId,rowId)
        {
            var gridViewCtlId = document.getElementById('<%=grdRules.ClientID%>');
            document.getElementById('<%=RulesID.ClientID%>').value = ruleId;

            if(rowId == ((gridViewCtlId.rows.length - 1)/2) - 1)
            {
                alert("This rule has the least priority");
                 return false;
            }   
            else
            {
                document.getElementById('<%=btnImg1.ClientID%>').trigger("click");
            }         
        }
        
        function PriorityUp(ruleId,rowId)
        {
            var gridViewCtlId = document.getElementById('<%=grdRules.ClientID%>');
            document.getElementById('<%=RulesID.ClientID%>').value = ruleId;
            if(rowId == 0)
            {
                alert("This rule has the highest priority");
                return false;
            }            
            else
            { 
                document.getElementById('<%=btnImg2.ClientID%>').trigger("click");
            }            
        }
        
    </script>

    <div class="title">
        <h5>
            View of Advanced Rules Engine Screen</h5>
    </div>
    <asp:UpdatePanel runat="server" ID="pnl1">
        <ContentTemplate>
            <div style="border: solid 1px black;">
                <table width="100%">
                    <tr>
                        <td>
                            <div class="buckethdrleft" style="height: 15px;">
                                <asp:Panel runat="server" ID="pnlExpand" Visible="false" Height="15px">
                                    <a id="lnkExpandAll" onmouseover="this.style.cursor='pointer';" onclick="expandAll('1')">
                                        Expand All</a> | <a id="lnkCollapseAll" onmouseover="this.style.cursor='pointer';"
                                            onclick="expandAll('0')">Collapse All</a>
                                </asp:Panel>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label runat="server" ID="lblNoData" Text=" No Records" Visible="false"></asp:Label>
                            <asp:GridView ID="grdRules" runat="server" CssClass="mGrid" Width="98%" Font-Names="Verdana"
                                HorizontalAlign="center" Font-Size="X-Small" AutoGenerateColumns="False" AllowPaging="True"
                                OnRowDataBound="grdRules_RowDataBound" OnRowCommand="grdRules_RowCommand">
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <FooterStyle CssClass="footer" />
                                <SelectedRowStyle BackColor="#fffacd" />
                                <Columns>
                                    <asp:TemplateField ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <img id='img1' runat="server" src="../Images/arrow_down.gif" onmouseover="this.style.cursor='pointer';"
                                                alt="" />
                                            <img id='img2' runat="server" src="../Images/arrow_up.gif" onmouseover="this.style.cursor='pointer';"
                                                alt="" />
                                            <img id='img3' runat="server" src="../Images/plus.JPG" onmouseover="this.style.cursor='pointer';"
                                                alt="" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Priority" HeaderText="Row" ItemStyle-Width="30px" />
                                    <asp:BoundField DataField="RuleID" HeaderText="Rule ID" ItemStyle-Width="60px" />
                                    <asp:BoundField DataField="RuleName" HeaderText="Name" ItemStyle-Width="80px" />
                                    <asp:BoundField DataField="RuleDescription" HeaderText="Description" ItemStyle-Width="100px" />
                                    <asp:BoundField HeaderText="Action" DataField="ActionType" ItemStyle-Width="60px" />
                                    <asp:BoundField HeaderText="Response" DataField="ResponseMessage" ItemStyle-Width="110px" />
                                    <asp:TemplateField HeaderText="Actions" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRule" Width="20px" style="text-align:center;"><asp:Image id="Img6" runat="server" ImageUrl="../Images/edit.png" ToolTip="Edit" ImageAlign="middle" /></asp:LinkButton>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRule"
                                                OnClientClick="return confirm('Are you sure you want to delete this rule?');" style="text-align:center;"
                                                Width="20px"><asp:Image id="Img4" runat="server" ImageUrl="../Images/delete.png" ToolTip="Delete" ImageAlign="middle" /></asp:LinkButton>
                                            <asp:LinkButton ID="lnkDisable" runat="server" CommandName="DisableRule" style="text-align:center;"
                                                Width="20px"><asp:Image id="Img5" runat="server" ImageUrl="~/Images/Disable.JPG" ToolTip="Disable" ImageAlign="middle" /></asp:LinkButton>
                                            </td> </tr>
                                            <tr>
                                                <td>
                                                </td>
                                                <td colspan="7">
                                                    <div id='<%#Eval("RuleID") %>' style="display: none;">
                                                        <asp:GridView ID="gvConditions" runat="server" AutoGenerateColumns="false" GridLines="Both"
                                                            Width="84.5%" HeaderStyle-Font-Size="Smaller" ShowHeader="true" Font-Names="Verdana"
                                                            Font-Size="x-small" EmptyDataText="No records found." OnRowCreated="grdRuleConditions_RowCreated">
                                                            <Columns>
                                                                <asp:BoundField HeaderText="Field Name" DataField="FieldName" ItemStyle-Width="100px" />
                                                                <asp:BoundField HeaderText="Comparison" DataField="OperatorName" ItemStyle-Width="80px">
                                                                </asp:BoundField>
                                                                <asp:BoundField HeaderText="Value" DataField="FieldValue" ItemStyle-Width="80px"></asp:BoundField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>                            
                            <ig:WebDialogWindow ID="dlgConfiguration" runat="server" Height="580px" Width="650px"
                                Modal="True" InitialLocation="Centered" WindowState="hidden">
                                <ContentPane>
                                    <Template>
                                        <asp:Panel runat="server" ID="pnlDetail" Width="" Height="" DefaultButton="btnSave">
                                            <div class="title" style="padding-left: 10px; width: 95%;">
                                                <h5>
                                                    View of Configuration of Rule</h5>
                                            </div>
                                            <asp:Label runat="server" ID="lblMessage" Font-Bold="true" Font-Size="Small" ForeColor="Green" />
                                            <center>
                                                <div style="border: solid 1px black; width: 95%;">
                                                    <table width="100%" align="center">
                                                        <tr>
                                                            <th align="right" style="width: 10%;">
                                                                Rule Name:
                                                            </th>
                                                            <td align="left">
                                                                <asp:HiddenField runat="server" ID="RulesID" />
                                                                <asp:TextBox runat="server" ID="RuleName" Width="160px"></asp:TextBox>
                                                            </td>
                                                            <th align="right">
                                                                Rule Description:
                                                            </th>
                                                            <td align="left">
                                                                <asp:TextBox runat="server" ID="RuleDescription" Width="160px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <th align="right" style="width: 10%;">
                                                                Rule Action:
                                                            </th>
                                                            <td align="left">
                                                                <asp:DropDownList runat="server" ID="RuleAction" Width="165px">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <th valign="top" align="right">
                                                                Response Text:
                                                            </th>
                                                            <td align="left">
                                                                <asp:TextBox runat="server" ID="ResponseMessage" TextMode="MultiLine" Width="160px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <th colspan="2" align="left">
                                                                <h5>
                                                                    Rule Conditions
                                                                </h5>
                                                            </th>
                                                        </tr>
                                                        <tr>
                                                            <th align="right" style="width: 10%;">
                                                                Field Name:
                                                            </th>
                                                            <td align="left">
                                                                <asp:DropDownList runat="server" ID="FieldName" Width="175px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <th align="right">
                                                                Comparison:
                                                            </th>
                                                            <td align="left">
                                                                <asp:DropDownList runat="server" ID="FieldComparison" Width="175px">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <th align="right">
                                                                Value:
                                                            </th>
                                                            <td align="left">
                                                                <asp:TextBox runat="server" ID="FieldValue" Width="170px"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="2">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                            </td>
                                                            <td colspan="3" align="left">
                                                                <asp:Button runat="server" ID="btnAdd" Text="Add Rule Condition" OnClick="btnAdd_Click"
                                                                    Width="150px" Enabled="false" />
                                                                &nbsp; &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" align="left">
                                                                <br />
                                                                <asp:GridView runat="server" ID="grdRuleConditions" CssClass="mGrid" AutoGenerateColumns="false" AllowPaging="true"
                                                                    OnRowDataBound="grdRuleConditions_RowDataBound" OnRowCreated="grdRuleConditions_RowCreated"
                                                                    Width="90%" OnRowCancelingEdit="grdRuleConditions_RowCancelingEdit" OnRowDeleting="grdRuleConditions_RowDeleting"
                                                                    OnRowEditing="grdRuleConditions_RowEditing" OnRowUpdating="grdRuleConditions_RowUpdating"
                                                                    DataKeyNames="ConditionID" OnPageIndexChanging="grdRuleConditions_PageIndexChanging" PageSize="5">
                                                                    <AlternatingRowStyle CssClass="alt" />
                                                                    <PagerStyle CssClass="pgr" />
                                                                    <Columns>
                                                                        <asp:TemplateField ItemStyle-Width="100px" HeaderText="Field Name">
                                                                            <ItemTemplate>
                                                                                <asp:Label runat="server" ID="lblField" Text='<%#Eval("FieldName")%>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:DropDownList runat="server" ID="dpFieldName">
                                                                                </asp:DropDownList>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField ItemStyle-Width="100px" HeaderText="Comparison">
                                                                            <ItemTemplate>
                                                                                <asp:Label runat="server" ID="lblOperator" Text='<%#Eval("OperatorName")%>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:DropDownList runat="server" ID="dpFieldComparison">
                                                                                </asp:DropDownList>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField ItemStyle-Width="100px" HeaderText="Value">
                                                                            <ItemTemplate>
                                                                                <asp:Label runat="server" ID="lblFieldValue" Text='<%#Eval("FieldValue")%>'></asp:Label>
                                                                            </ItemTemplate>
                                                                            <EditItemTemplate>
                                                                                <asp:TextBox runat="server" ID="dpFieldValue" Text='<%#Eval("FieldValue")%>'></asp:TextBox>
                                                                            </EditItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:CommandField ButtonType="Image" ShowEditButton="true" ShowDeleteButton="true"
                                                                            DeleteImageUrl="~/Images/delete.png" EditImageUrl="~/Images/edit.png" UpdateImageUrl="~/Images/save.gif"
                                                                            CancelImageUrl="~/Images/cancel.png" CancelText="Cancel" DeleteText="Delete"
                                                                            EditText="Edit" UpdateText="Update" HeaderText="Action"
                                                                            ItemStyle-HorizontalAlign="Right" ItemStyle-Width="50px" ItemStyle-VerticalAlign="Middle" />
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" align="left">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" style="border-top: solid 1px black;" align="left">
                                                                <br />
                                                                <asp:Button runat="server" ID="btnSave" Text="Save" OnClick="btnSave_Click" />
                                                                <asp:Button runat="server" ID="btnClose" Text="Close" OnClick="btnClose_Click" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </center>
                                        </asp:Panel>
                                    </Template>
                                </ContentPane>
                                <Header CaptionText="Rule Configuration">
                                    <CloseBox Visible="False" />
                                </Header>
                            </ig:WebDialogWindow>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <hr style="color: black; width: 98%" />
                            &nbsp;
                            <asp:Button ID="btnCreate" runat="server" Text="Create Rule" OnClick="btnCreate_Click" />
                            <asp:Button ID="btnImg1" runat="server" OnClick="btnImg1_Click" Style="display: none;" />
                            <asp:Button ID="btnImg2" runat="server" OnClick="btnImg2_Click" Style="display: none;" />
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
