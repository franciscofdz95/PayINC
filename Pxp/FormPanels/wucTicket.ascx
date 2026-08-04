<%@ Control Language="C#" AutoEventWireup="true" Inherits="FormPanels_wucTicket" Codebehind="wucTicket.ascx.cs" %>
<%@ Register Src="wucMessage.ascx" TagName="wucMessage" TagPrefix="uc1" %>
<%--<%@ Register Assembly="Infragistics2.WebUI.WebDataInput.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>--%>
<%--<%@ Register Assembly="Infragistics2.Web.v11.2, Version=11.2.20112.2055, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>--%>

<script id="Infragistics" type="text/javascript">

    function KeyDownHandler(btn)
    {
        var btn1 = document.getElementById(btn);
        if (event.keyCode == 13)
        {
            event.returnValue=false;
            event.cancel = true;
            btn1.trigger("click");
        }
    }

</script>

<style type="text/css">
  
    .RequiresFeedBack {
        font-size:10px;
        line-height:16px;
        text-align:center;
        display:block;
        color:green;
        font-weight:bold;
    }
    
    .ticketclosed {
        border:solid 1px #ADC3DE;
        background-color:#DDE5F9;
        padding:10px;
    }
    
    .ticketclosed a {
        font-weight:bold;
        color:#1F61FF;
    }

    .gen_error
    {
	    color: red;
	    font-size: 10pt;
    }

    .ticketgrid
    {
    }

    .ticketgrid .ti_title
    {
	    height: 30px;
	    line-height: 30px;
	    background-color: #FFF7D7;
	    padding: 0px 10px;
    }

    .ticketgrid .datedisplay
    {
	    line-height: 30px;
	    float: right;
    }

    .ticketgrid .ti_body
    {
	    padding: 10px;
    }

    .ticketgrid .ticketsolution .ti_title
    {
	    background-color: green;
    }


    .ticketgrid .ticketitem
    {
	    border: solid 1px #FAD163;
	    margin: 3px 0;
	    width: 100%;
    }

    .ticketgrid .ticketsolution
    {
	    border: solid 1px green;
    }
    
    .ticketgrid .external {
        border:solid 1px #ADC3DE;
    }

    .ticketgrid .external .ti_title {
        background-color:#DDE5F9;
        
    }

    .generalpadding {
        padding:15px;
    }
    
    .ticketinfo
    {
        
    }

    .ticketinfo .item
    {
	    width: 360px;
	    height: 25px;
	    display: block;
    }

    .ticketinfo .itemvarheight
    {    	
	    display: block;
    }

    .ticketinfo .itemvarheight .ticategorydescription
    {
	    margin-left:100px;	   
	    color:Red;
    }

    .ticketinfo .tilabel
    {
	    width: 100px;
	    float: left;
	    height: 25px;
    }

    .ticketinfo .tiinput
    {
	    width: 260px;
	    float: left;
	    height: 25px;    	
    }

    .ticketinfo .tiinput > input
    {
	    height:18px;
    }

    .ticketinfo .titextarea
    {
	    float: left;
	    height: 75px;
    }
       
    #fldSH
    {
	    display: block;
		margin: 0px 0px 0px 0px;
	    list-style: none;
    }

    #fldSH  ul
    {
        padding:5px 15px 15px 15px;
    }

    #fldSH li
    {
        padding: 0px;
        margin: 0px;
        list-style:none;
    }

    .tnOuter
    {

    }

    .tnOuter .tnInner  
    {
        margin-left:10px;
    }

    #fldTN
    {
        display: block;
    }

    .smalltable  {
        border-left:solid 1px #ababab;
    }

    .smalltable td {
        padding:5px 0px;
    }

    .smalltable .stleft {
        font-weight:bold;
        white-space:nowrap;
        padding-right: 10px;
        padding-left: 10px;
        text-align:left;
    }
    
    .required {
        color:red;
    }
        
</style>
<div>
    <asp:UpdatePanel ID="pnl" runat="server">
        <ContentTemplate>
            <%--   <div class="tbrtools">
                <div class="tbrtoolsleft">
                    <igtxt:WebImageButton ID="btnEdit" runat="server" Text="Edit" CommandName="Edit"
                        AccessKey="e" OnClick="tbrTools_ButtonClicked" CausesValidation="False">
                    </igtxt:WebImageButton>
                    &nbsp;&nbsp;
                  
                    <igtxt:WebImageButton ID="btnSave" runat="server" Text="Submit" Enabled="false" AccessKey="s"
                        CausesValidation="True" CommandName="Save" OnClick="tbrTools_ButtonClicked" ClickOnEnterKey="false"
                        ClickOnSpaceKey="false" TabIndex="108">
                        
                    </igtxt:WebImageButton>
                    &nbsp;&nbsp;
                    <igtxt:WebImageButton ID="btnCancel" runat="server" Text="Cancel" Enabled="false"
                        AccessKey="c" CommandName="Cancel" OnClick="tbrTools_ButtonClicked" CausesValidation="False"
                        TabIndex="109">
                    </igtxt:WebImageButton>
                    &nbsp;&nbsp;
                    <igtxt:WebImageButton ID="btnRefresh" runat="server" Text="Refresh" CommandName="Refresh"
                        AccessKey="r" OnClick="tbrTools_ButtonClicked" CausesValidation="False" TabIndex="19">
                    </igtxt:WebImageButton>
                </div>
            </div>--%>
            <div style="height: 10px;">
                <!-- -->
            </div>
            <asp:Panel runat="server" ID="pnlClosed" CssClass="ticketclosed">
                This ticket is closed. If you feel that this is not the correct solution, you have
                the ability to
                <asp:LinkButton runat="server" ID="lbReopen" OnClientClick="return confirm('Are you sure you want to reopen this ticket?')"
                    OnClick="lbReopen_Click">reopen</asp:LinkButton>
                the ticket.
            </asp:Panel>
            <asp:ValidationSummary ID="ValidationSummary1" DisplayMode="BulletList" ShowMessageBox="false"
                ShowSummary="true" runat="server" />
            <asp:Label ID="lblError" runat="server" CssClass="gen_error"></asp:Label>
            <uc1:wucMessage ID="WucMessage1" runat="server"></uc1:wucMessage>
            <br />
            <asp:Panel ID="pnlDetail" runat="server">
                <fieldset class="ticketinfo">
                    <legend>Ticket Information</legend>
                    <div class="generalpadding">
                        <asp:HiddenField runat="server" ID="MerchantAppUID" />
                        <asp:HiddenField runat="server" ID="StatusUID" />
                        <table>
                            <tr>
                                <td>
                                    <div class="item">
                                        <div class="tilabel">
                                            Department: <span class="required">*</span>
                                        </div>
                                        <div class="tiinput">
                                            <asp:DropDownList ID="DepartmentID" runat="server" AutoPostBack="true" Width="240px"
                                                TabIndex="102" OnSelectedIndexChanged="DepartmentID_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="DepartmentID"
                                                MinimumValue="0" MaximumValue="9999999" ErrorMessage="Please Select a Department">*</asp:RangeValidator>
                                        </div>
                                    </div>
                                    <asp:Panel runat="server" ID="pnlCategory" CssClass="itemvarheight" Visible="false">
                                        <div class="tilabel">
                                            Category: <span class="required">*</span>
                                        </div>
                                        <div class="tiinput">
                                            <asp:DropDownList runat="server" TabIndex="103" ID="ParentID" Width="240px" AutoPostBack="true"
                                                OnSelectedIndexChanged="ParentID_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="ParentID"
                                                MinimumValue="0" MaximumValue="9999999" ErrorMessage="Category Required">*</asp:RangeValidator>
                                        </div>
                                        <div style="clear: both;">
                                            <!-- -->
                                        </div>                          
                                    </asp:Panel>
                                    <asp:Panel runat="server" ID="pnlSubCategory" CssClass="itemvarheight" Visible="false">
                                        <div class="tilabel">
                                            Sub-Category: <span class="required">*</span>
                                        </div>
                                        <div class="tiinput">
                                            <asp:DropDownList runat="server" TabIndex="103" ID="CategoryID" AutoPostBack="true"
                                                Width="240px" OnSelectedIndexChanged="CategoryID_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="CategoryID"
                                                MinimumValue="0" MaximumValue="9999999" ErrorMessage="Category Required">*</asp:RangeValidator>
                                        </div>
                                        <div style="clear: both;">
                                            <!-- -->
                                        </div>
                                        <div class="ticategorydescription">
                                            <asp:Label runat="server" ID="lbCategoryDescription"></asp:Label>
                                        </div>
                                    </asp:Panel>
                                    <div class="item">
                                        <div class="tilabel">
                                            Severity:<span class="required">*</span>
                                        </div>
                                        <div class="tiinput">
                                            <asp:DropDownList ID="Priority" runat="server" Width="240px" TabIndex="101">
                                                <asp:ListItem Value="Low">Sev 3 - Low</asp:ListItem>
                                                <asp:ListItem Value="Medium">Sev 2 - Medium</asp:ListItem>
                                                <asp:ListItem Value="High">Sev 1 - High</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="item" style="width: 360px; height: 75px;">
                                        <div class="tilabel">
                                            Description: <span class="required">*</span>
                                        </div>
                                        <div class="titextarea">
                                            <asp:TextBox runat="server" TextMode="MultiLine" Width="240px" TabIndex="104" Height="70px"
                                                ID="Problem"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="Problem"
                                                runat="server" ErrorMessage="Please Provide a Description of the Problem">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </td>
                                <td valign="top">
                                    <asp:Panel ID="pnlAuxInfo" runat="server">
                                        <table style="width: 170px;" class="smalltable">
                                            <tr>
                                                <td class="stleft">
                                                    Ticket #:</td>
                                                <td>
                                                    <asp:Label ID="TicketID" runat="server" Width="130px"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td class="stleft">
                                                    Date Created:</td>
                                                <td>
                                                    <asp:Label ID="DateCreated" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td class="stleft">
                                                    User Created:</td>
                                                <td>
                                                    <asp:Label ID="UserCreated" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td class="stleft">
                                                    Status:</td>
                                                <td>
                                                    <asp:Label Style="display: none;" runat="server" ID="StatusID"></asp:Label>
                                                    <asp:Label runat="server" ID="Status"></asp:Label></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                        <div style="clear: both;">
                            <!-- -->
                        </div>
                        <div style="font-weight: bold;">
                            Responses will be submitted to:
                            <asp:Label runat="server" ID="lblEmailText"></asp:Label>
                        </div>
                        <div style="text-align: center; width: 356px; padding-top: 10px;">
                            <asp:Button CssClass="button" runat="server" ID="btnSubmit" Text="Submit Ticket" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </fieldset>
                <asp:HiddenField ID="TicketSource" runat="server" Value="m" />
                <div style="height: 10px; clear: both;">
                    <!-- -->
                </div>
                <asp:Panel runat="server" ID="pnlTN">
                    <div class="tnInner">
                        <fieldset id="fldTN">
                            <legend>Ticket Notes</legend>
                            <div class="bucketbdy" style="padding: 5px;">
                                <asp:Panel ID="pnlNotes" runat="server">
                                    <asp:Panel ID="pnlSolution" runat="server" CssClass="solutionbox">
                                        <b>Solution:</b><br />
                                        <div>
                                            <asp:Literal ID="Solution" runat="server"></asp:Literal>
                                        </div>
                                    </asp:Panel>
                                    <div>
                                        Add Notes:
                                        <asp:TextBox ID="Description" runat="server" TextMode="MultiLine" Width="100%" Height="50px"
                                            TabIndex="14"></asp:TextBox>
                                        <div style="height: 10px;">
                                            <!-- -->
                                        </div>
                                        <asp:Button CssClass="button" ID="btnAddNotes" runat="server" Text="Add Notes" OnClick="btnAddNotes_Click"
                                            Width="90px" CausesValidation="False" TabIndex="15" />
                                        <asp:Button CssClass="button" ID="btnClear" runat="server" Text="Clear Notes" OnClick="btnClearNotes_Click"
                                            Width="90px" CausesValidation="False" TabIndex="16" />
                                    </div>
                                    <div style="height: 20px;">
                                        <!-- -->
                                    </div>
                                    <asp:GridView ID="grdTicketNotes" runat="server" AutoGenerateColumns="False" GridLines="None"
                                        Width="100%" ShowHeader="False" DataKeyNames="TicketNotesUID" Font-Names="Verdana"
                                        Font-Size="X-Small" CssClass="ticketgrid" PagerStyle-CssClass="pgr" PageSize="5"
                                        AlternatingRowStyle-CssClass="alt" AllowPaging="False" OnPageIndexChanging="grdTicketNotes_PageIndexChanging"
                                        OnRowDataBound="grdTicketNotes_RowDataBound">
                                        <PagerSettings FirstPageText="&#171;" LastPageText="&#187;" />
                                        <Columns>
                                            <asp:BoundField HeaderText="UID" DataField="TicketNotesUID" Visible="False"></asp:BoundField>
                                            <asp:TemplateField HeaderText="MyTemplate">
                                                <ItemTemplate>
                                                    <asp:Panel runat="server" ID="pnlBlock">
                                                        <div class="ti_title">
                                                            <div>
                                                                <%--<asp:CheckBox ID="chkIsSolution" runat="server" AutoPostBack="true" OnCheckedChanged="chkIsSolution_CheckedChanged" />--%>
                                                                <asp:Literal runat="server" ID="litUserCreated"></asp:Literal>
                                                                says...
                                                                <asp:Label runat="server" CssClass="datedisplay" ID="labDateCreated"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <asp:Label runat="server" ID="lblFeedBackRequired" CssClass="RequiresFeedBack"><%--<img src="/images/lightning.png" alt="attention" />--%>Requires Attention</asp:Label>
                                                        <div class="ti_body">
                                                            <asp:Literal runat="server" ID="litBody"></asp:Literal>
                                                        </div>
                                                    </asp:Panel>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <PagerStyle CssClass="pgr" />
                                        <AlternatingRowStyle CssClass="alt" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </fieldset>
                    </div>
                </asp:Panel>
                <div style="height: 10px; clear: both;">
                    <!-- -->
                </div>
                <asp:Panel runat="server" ID="pnlSH">
                    <fieldset id="fldSH">
                        <legend>Status History</legend>
                        <asp:Panel ID="pnlHistory" runat="server">
                            <asp:BulletedList ID="statusHistory" runat="server">
                            </asp:BulletedList>
                        </asp:Panel>
                    </fieldset>
                </asp:Panel>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
