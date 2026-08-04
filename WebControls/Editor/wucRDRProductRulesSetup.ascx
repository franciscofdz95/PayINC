<%@ Control Language="C#" %>
<%--<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucRDRProductRulesSetup.ascx.cs" Inherits="PaymentXP.WebControls.Editor.wucRDRProductRulesSetup" %>--%>
<asp:HiddenField runat="server" ID="ParentUrlBase" />
<asp:HiddenField runat="server" ID="SubscribeButtonId" />
<asp:HiddenField runat="server" ID="Subcribed" />
<asp:HiddenField runat="server" ID="maxRules" />
<asp:HiddenField runat="server" ID="readOnlyMode" />
<asp:HiddenField runat="server" ID="messageBottom_text" />
<asp:HiddenField runat="server" ID="messageBottom_visible" />
<asp:HiddenField runat="server" ID="attributes_Height" />

<table width="100%" border="0" cellpadding="0" cellspacing="0" class="ps">
    <tr>
        <td style="vertical-align: top;" colspan="2" align="center">
            <fieldset style="min-height: 600px; width:95%" class="dialog" id="fs_RrdRules">
                <legend>Rules Setup</legend>
                <div class="container container-fluid">
                    <div class="row">
                        <div class="col-11 text-left">
                            <a id="btnClearRules" class="btn btn-outline-danger btn-sm" onclick="ClearAllRules_Click()">
                                Clear All Rules
                            </a>
                            <a id="btnAddRule" class="btn btn-outline-success btn-sm" onclick="AddRule()">
                                <i class="fa fa-plus" aria-hidde="true"></i> Add Rule
                            </a>                       
                            <asp:LinkButton ID="SendChangesRules" CssClass="btn btn-sm btn-outline-success pull-right" runat="server" OnClick="SendChangesRules_Click" OnClientClick="return sendChangesRequirement();"><span class="fa fa-send"></span> Submit Rule Change</asp:LinkButton>
                        </div>                        
                    </div>
                </div>
                <hr />

                <table id="tableDemo" class="container-lg" width="100%" border="0" hidden>
                    <tr>
                        <td colspan="3"></td>
                        <td colspan="7"></td>
                        <td colspan="5"></td>

                    </tr>
                    <tr>
                        <td colspan="3" style="width: 130px">
                            <label><b>Rule Name : </b></label>
                        </td>
                        <td colspan="7">
                            <input name='RuleName' type="text" class="form-control form-control-sm inputRuleName" style="width: 380px" maxlength="30"/>
                        </td>
                        <td colspan="5" style="text-align: end;"></td>
                    </tr>
                </table>

            </fieldset>
        </td>
    </tr>
</table>


