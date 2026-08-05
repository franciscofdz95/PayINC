<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="wucMerchantProductRuleSetup.ascx.cs" Inherits="MerchantWeb.ucontrol.wucMerchantProductRuleSetup" %>
<%@ Register Assembly="Infragistics45.WebUI.WebDataInput.v19.2, Version=19.2.20192.8, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebDataInput" TagPrefix="igtxt" %>
<link href="../../css/StyleCustom.css" rel="stylesheet" />
<link href="../../css/ProductsRule.css" rel="stylesheet" />
<link href="../../css/font-awesome-4.2.0/css/font-awesome.min.css" rel="stylesheet" />
<script src="../../js/ProductsRule.js"></script>
<table width="100%" border="0" cellpadding="0" cellspacing="0">
    <tr>
        <td style="vertical-align: top;" colspan="2" align="center">
            <fieldset style="min-height: 600px" class="dialog">
                <legend>Rules Setup</legend>
                <div class="container-fluid">
                    <div class="row">
                        <div class="col-11 text-left">
                            <%--<a id="btnSaveRule" class="btn btn-outline-primary btn-sm">
                                <i class="fa fa-save fa-2x-1 " aria-hidde="true"></i> Save
                            </a>
                            <a id="btnEditRule" class="btn btn-outline-warning btn-sm" onclick="">
                                <i class="fa fa-pencil-square-o fa-1x" aria-hidde="true"></i> Edit
                            </a>--%>
                            <a id="btnAddRule" class="btn btn-outline-success btn-sm" style="display: none;" onclick="AddRule()">
                                <i class="fa fa-plus fa-1x " aria-hidde="true"></i>Add
                            </a>
                            <asp:LinkButton ID="SendChangesRules" CssClass="btn btn-sm btn-outline-success pull-right" runat="server" OnClick="SendChangesRules_Click" OnClientClick="return confirm('You are about send to these rule changes to Verifi. Please press OK to continue.');"><span class="fa fa-send"></span> Send Changes</asp:LinkButton>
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
                            <input type="text" class="form-control form-control-sm  inputRuleName" style="width: 380px" maxlength="30" />
                        </td>
                        <td colspan="5" style="text-align: end;"></td>
                    </tr>
                </table>

            </fieldset>
        </td>
    </tr>
</table>
<div class="ps">
    <div ps-name="myModal" class="modal">
        <div ps-name="myPopup" class="modal-content" style="width: 893px; height: 467px;">
            <div style="align-self: center;">
                <h6>You must agree to the Terms & Conditions before you can subscribe:</h6>
                <div ps-name="pdfViewContent" style="overflow: scroll; width: 853px; height: 383px;">
                    <embed ps-name="pdfView" src="../../resources/RDRTermsAndConditions.pdf#toolbar=0&scrollbar=0" style="overflow: hidden; width: 100%; height: 6451px;">
                </div>
                <div style="margin-top: 11px; margin-bottom: 11px;">
                    <input ps-name="btnAgree" type="button" class="btn-agree" style="margin-left: 34%; margin-right: 43px" value="I Agree" />
                    <input ps-name="btnCancel" type="button" class="btn-cancel" value="Cancel" />
                </div>
                <span>When you agree, a copy of these T&Cs will be emailed.</span>
            </div>
        </div>
    </div>
</div>
