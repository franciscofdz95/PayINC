// Global variables
var _allAttributes = [];
var _allOperators = [];
var _allcontrolValues = [];
var _MaxRules = 10;
var _MaxAttributes = 7;
var _urlBase = "";
var _subscribeButtonId = null;
var _readOnlyMode = false;
var _IsRDRInsgihtChangeRequest = false;
var IsApexFeeTemplatePage = false;
var DeleteRuleDetailIDs = [];
var DeleteRules = [];
var rulesEdit = [];
var rulesAdd = [];
var _clicksEditMode = 0;
var IsClearAllBtnClicked = false;
var RulesLoaded = false;
var _messageBottom = {
    template: "<div id='messageBottom' class='errorSummary mb-4'>{text}</div>",
    text: "",
    visible: false,
    get append() { $('fieldset#fs_RrdRules').after(this.template.replace('{text}', this.text)) },
    get remove() { $('fieldset#fs_RrdRules').parents("table").find('#messageBottom').remove() },
    get update() { $('fieldset#fs_RrdRules #messageBottom').html(this.template.replace('{text}', this.text)) }
};
var FirstLoad = false;
async function pageLoad() {
    if (IsApexFeeTemplatePage) {
        $(".igtab_THContent").css('overflow', '');
        $(".igtab_THContentHolder").css('height', '100%');
        $("#fs_RrdRules").css('min-height', '200px');
    }
    if (FirstLoad) {
        await RulesUI_Render();
        if ($(".rulecss").not(".desactiveTable").find('[id^=firstbuttonCancel]:visible').length > 0) {
            Disabled('#btnAddRule');
        } else {
            Enabled('#btnAddRule');
        }
    }
}

function GetAllAttributes() {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: _urlBase + '/GetRuleAttributes', //"wucMerchantProductRuleSetup.aspx/GetRuleAttributes",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (value) {

                mySuccess(value.d)
            },
            error: function (errordata) {
                myReject("Error process on GetRuleAttributes")
            }
        });
    });
}
function GetAllOperators() {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: _urlBase + '/GetRuleOperators', //"wucMerchantProductRuleSetup.aspx/GetRuleOperators",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (value) {
                mySuccess(value.d)
            },
            error: function (errordata) {
                myReject("Error process on GetRuleOperators")
            }
        });
    });
}
function GetAllControlValues() {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: _urlBase + "/GetRuleControlValues",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (value) {
                mySuccess(value.d)
            },
            error: function (errordata) {
                myReject("Error process on GetRuleControlValues")
            }
        });
    });
}

function _promiseSelectAttribute(tableID) {
    return new Promise((mySuccess, myReject) => {
        var _optionAttribute = '<select class="form-select form-select-sm mb-2" name="Attribute" id="SelectAttribute_' + tableID + '" onchange="SetOperatorOptionsByAttribute(this.value,\'' + tableID + '\')"><option value="0" disabled selected>Select Attribute </option>';

        _allAttributes.forEach((object, index) => {
            _optionAttribute += '<option value="' + object.ID + '">' + object.Name + '</option> '
        });
        _optionAttribute += '</select>';
        mySuccess(_optionAttribute);
    });
};
function _promiseSelectOperatorsByAttributeID(attribute, ruleID) {
    return new Promise((mySuccess, myReject) => {

        let _operators = _allOperators.filter((attr) => attr.AttributeId == attribute);

        var _optionAttribute = '<select class="form-select form-select-sm mb-2" name="Operator" id="SelectOperator_' + ruleID + '"><option value="0" disabled selected>Select Operator</option>';
        _operators.forEach((object, index) => {
            _optionAttribute += '<option value="' + object.ID + '">' + object.Name + '</option> '
        });
        _optionAttribute += '</select>';
        mySuccess(_optionAttribute);
    });
}
function _promiseSelectControlValuesByAttributeID(attribute, ruleID) {
    return new Promise((mySuccess, myReject) => {
        let _controls = _allcontrolValues.filter((attr) => attr.AttributeId == attribute);

        var _element = "";

        if (attribute == 2) { // Transaction Date
            _element += '<input class="form-control form-control-sm" type="date" name="Value" ps-uicontrolid="2" id="inputValueAttribute_' + ruleID + '" />';
        } else if (attribute == 3) { // Transaction Amount
            _element += '<input class="form-control form-control-sm" type="number" name="Value" ps-uicontrolid="2" id="inputValueAttribute_' + ruleID + '" />';
        } else if (attribute == 1) { // BIN
            _element += '<input class="form-control form-control-sm" type="number" name="Value" ps-uicontrolid="2" id="inputValueAttribute_' + ruleID + '" onKeyUp="ValidateBINLength(this.value, this.id)" />';
        } else {
            _element = '<select class="form-select form-select-sm mb-2" name="Value" ps-uicontrolid="1" id="SelectValueControl_' + ruleID + '"><option value="0" disabled selected>Select Value</option>';
            _controls.forEach((object, index) => {
                _element += '<option value="' + object.ID + '">' + object.DefaultValue.trimEnd() + '</option> '
            });
            _element += '</select>';
        }
        mySuccess(_element);
    });
}

function ValidateBINLength(BIN, ID) {
    if (BIN.length > 6) {
        $("#" + ID).val(BIN.substring(0, 6));
    }
}
function _getRulesByMerchant() {
    return new Promise(function (success, rejected) {
        $.ajax({
            type: "POST",
            url: _urlBase + "/GetRulesByProducID",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (value) {
                success(value.d);
            },
            error: function (dataError) { rejected(dataError); }
        });
    })
};
function _promiseSaveAllRules(data) {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: _urlBase + "/SaveAllRules",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ rules: data }),
            dataType: "json",
            success: function (data) {
                mySuccess(data.d);
            },
            error: function (dataError) {
                myReject(false);
            }
        });
    });
}

$(document).ready(function () {
    _urlBase = document.getElementById('ParentUrlBase').value;
    _readOnlyMode = document.getElementById('readOnlyMode').value;
    _subscribeButtonId = document.getElementById('SubscribeButtonId').value;
    _IsRDRInsgihtChangeRequest = window.location.href.includes("frmRDRRulesChangeRequest.aspx");
    IsApexFeeTemplatePage = window.location.href.includes("frmOnlineAgentFeeTemplates.aspx");
    if (document.getElementById('maxRules') != null && document.getElementById('maxRules').value != '' && !isNaN(document.getElementById('maxRules').value)) {
        _MaxRules = document.getElementById('maxRules').value;
    }
    if (document.getElementById('messageBottom_text') != null && document.getElementById('messageBottom_text').value != '') {
        _messageBottom.text = document.getElementById('messageBottom_text').value;
    }
    if (document.getElementById('messageBottom_visible') != null && document.getElementById('messageBottom_visible').value != '') {
        _messageBottom.visible = (document.getElementById('messageBottom_visible').value.toLowerCase() === 'true');
    }
    if (_messageBottom.visible) {
        _messageBottom.append;
    }
    // Next 6 lines of code are for Insight app
    if ($('[ps-name="btnSubmit"]').length == 0) {
        $('[ps-name="RulesPanel"]').css({ display: 'none' });
        $('[ps-name="pnlUpdateXP"]').css({ 'margin-bottom': '15px' });
    } else {
        $("#ctl00_ContentPlaceHolder1_wucProductSubscription1_Submit").after("<br><i id='ruletxtMsg'>At least 1 Rule must be created in order to subscribe.<i/>");
        $('[ps-name="btnSubmit"]').val("Subscribe"); // DM-4024 .- Change "I agree" instead of "Subscribe"
        $('[ps-name="btnSubmit"]').on('click', function (e) {
            if (!$('[ps-name="AgreementBox"]').find('input').prop('checked')) {
                e.preventDefault();
                if ($(".rulecss").not(".hasRuleID").not(".desactiveTable").length >= 1) {
                    return alert("One or more rules are not saved");
                }
                else if ($(".rulecss > table").not("[ps-detailid]").length >= 1) {
                    return alert("One or more attribute are not saved");
                }
                else {
                    $('[ps-name="btnAgree"]').prop('disabled', true);
                    $('[ps-name="myModal"]').css({ display: 'block' });
                    $('[ps-name="pdfViewContent"]').css({ 'overflow': 'hidden' });
                    setTimeout(() => {
                        $('[ps-name="pdfViewContent"]').css({ 'overflow': 'scroll' });
                        $('[ps-name="pdfViewContent"]').scrollTop(0);
                    }, 1000);
                }
            }
        });

        $('[ps-name="btnCancel"]').on('click', function (e) {
            $('[ps-name="myModal"]').css({ display: 'none' });
        });

        $('[ps-name="btnAgree"]').on('click', function (e) {
            $('[ps-name="AgreementBox"]').find('input').prop('disabled', false);
            $('[ps-name="AgreementBox"]').find('input').prop('checked', true);
            $('[ps-name="btnSubmit"]').trigger("click");
        });

        $('[ps-name="pdfViewContent"]').scroll(function () {
            if ($('[ps-name="pdfViewContent"]').scrollTop() >= 5900) {
                $('[ps-name="btnAgree"]').prop('disabled', false);
            }
        });
    }
    UpdateRulesUI(() => FirstLoad = true);

    $('[ps-name="btnSaveRule"]').on('click', function (e) {
        SaveRules();
    });

    $("#fs_RrdRules .btn, #fs_RrdRules button, #fs_RrdRules a").on("click", function (event) {
        if ($(event.target).hasClass('disabled') || event.target.hasAttribute('disabled')) {
            event.preventDefault();
        }
    });
});

function sendChangesRequirement() {
    var msjAlert = 'You are about send to these rule changes to Verifi. Please press OK to continue.';
    if (_IsRDRInsgihtChangeRequest) {
        msjAlert = 'You are about to complete your request for a Rule Change for Rapid Dispute Resolution.The rules you entered as part of this request will replace your current rules.This request may have a significant impact on the way the Rapid Dispute Resolution product functions.Please ensure that you have reviewed your changes prior to submitting.Rule changes generally take 10 business days to go into effect.'
    }
    var z = confirm(msjAlert);
    if (z == true) {
        if (_IsRDRInsgihtChangeRequest){
            _promiseSaveAllRules({
                RulesDelete: DeleteRules,
                RulesEdit: rulesEdit,
                RulesAdd: rulesAdd,
                DetailsDelete: DeleteRuleDetailIDs,
                IsClearAllBtnClicked: IsClearAllBtnClicked,
            }).then((rs) => {
                IsClearAllBtnClicked = false;
                return true;
            });
        } else {
            return true;
        }
    } else {
        return false;
    }
}
async function RulesUI_Render() {
    //Get all rules
    RulesLoaded = false;
    _getRulesByMerchant()
        .then((jsonData) => {
            if (jsonData.length > 0) {
                jsonData.forEach(function (item, indexUp) {

                    let _idTable = AddRule();

                    $("#" + _idTable + " tbody tr .inputRuleName").val(item.Name).attr("id", "RuleID_" + item.Id);
                    $("#" + _idTable).attr("ps-ruleid", item.Id)

                    let _IDButtonAdd = $("#" + _idTable + " tbody tr:last td:last a").attr("id");
                    item.RuleDetails.forEach((item, index) => {
                        //AddAttribute(_tableId)
                        if (index > 0) {
                            $("#" + _IDButtonAdd).trigger("click");
                        }
                        var _tableId = "tableAttributes_" + indexUp + "_" + (Number(index) + 1);
                        SetOperatorOptionsByAttribute(item.AttributeId, _tableId);
                    });
                });
                return (jsonData);
            }
        })
        .then((jsonData) => {
            setTimeout( () => {
                if (jsonData.length > 0) {
                    jsonData.forEach(function (item, indexUp) {
                        if (item.Id == 0) {
                            $("#TableRuleID" + indexUp).addClass("ruleIdcss_" + item.Id);
                            Disabled("#btnAddRule");
                            $("#TableRuleID" + indexUp + " .hoverChange").show();
                        } else {
                            $("#TableRuleID" + indexUp).addClass("ruleIdcss_" + item.Id).addClass("hasRuleID");
                            $("#TableRuleID" + indexUp + " .hoverChange").hide();
                            Enabled("#btnAddRule");
                        }
                        item.RuleDetails.forEach((itemDetail, index) => {

                            var _tableId = "tableAttributes_" + indexUp + "_" + (Number(index) + 1);
                            $("#" + _tableId).addClass("ruleDetail_" + itemDetail.Id);
                            $("#" + _tableId).attr("ps-ruleid", item.Id).attr("ps-detailid", itemDetail.Id);
                            $("#SelectAttribute_" + _tableId + " option[value=" + itemDetail.AttributeId + "] ").attr("selected", "selected");
                            $("#SelectOperator_" + _tableId + " option[value=" + itemDetail.OperatorId + "] ").attr("selected", "selected");
                            if (itemDetail.UIControlId == 2) {
                                $("#inputValueAttribute_" + _tableId).attr("ps-uicontrolid", "2").val(itemDetail.UIControlValue);
                            } else {
                                $("#SelectValueControl_" + _tableId).attr("ps-uicontrolid", "1");
                                $("#SelectValueControl_" + _tableId + " option[value=" + itemDetail.ControlValueId + "] ").attr("selected", "selected");
                            }
                        });
                        UpdateBehaviorTable(indexUp, false);

                        if (jsonData.every((item) => item.Id != 0)) {
                            _messageBottom.remove;
                        }
                    });
                }
                setTimeout(() => {
                    RulesLoaded = true;
                    ResizedvProductsInformation()                    
                }, 200);
            }, 800);
            return (jsonData);
        })
        .then((jsonData) => {

            if (jsonData.length < _MaxRules) {
                Enabled("#btnAddRule");
            }
            UpdateSubscribeButton();
            if ($('table[id^="TableRuleID"] .hoverChange:visible').length > 0) {
                Disabled("#btnAddRule");
            }
        });
}

async function UpdateRulesUI(callback = () => { return;}) {
    //Get all rules and settings
    GetAllAttributes().then((values) => {
        _allAttributes = values;
        GetAllOperators().then((values) => {
            _allOperators = values;
            GetAllControlValues().then((values) => {
                _allcontrolValues = values;

                RulesUI_Render().then(() => callback());

            });
        });
    });
}

function SaveRules(tableId) {
    if (validateRules(tableId)) {
        return;
    }


    var obj = {};
    obj.Id = $("#TableRuleID" + tableId).attr("ps-ruleid");
    obj.OrderId = $("#TableRuleID" + tableId).find('[name="orderid"]').attr("ps-order");
    obj.Name = $("#TableRuleID" + tableId).find(".inputRuleName").val();
    obj.RuleDetails = [];

    $("#TableRuleID" + tableId).find(".tableAttribute").each((id, eld) => {
        var detail = {};
        if (!$("#" + eld.id).hasClass("hideAttribute")) {

            detail.Id = $(eld).find('[ps-detailid]').attr('ps-detailid');
            detail.ProdcutRuleId = obj.Id;
            detail.OrderId = $(eld).attr('ps-detailorderid');
            detail.AttributeId = $(eld).find('[name="Attribute"]').val();
            detail.OperatorId = $(eld).find('[name="Operator"]').val();
            detail.UIControlId = $(eld).find('[name="Value"]').attr("ps-uicontrolid");
            detail.UIControlValue = "";
            detail.ControlValueId = 0;
            if (detail.UIControlId == 2) {
                detail.UIControlValue = $(eld).find('[name="Value"]').val();
            } else {
                detail.ControlValueId = $(eld).find('[name="Value"]').val();
            }
            //if is black
            if (detail.OperatorId == 5) {
                detail.UIControlValue = "";
                detail.ControlValueId = 0;
            }
            if (!detail.Id) {
                detail.id = 0
            }
            obj.RuleDetails.push(detail);
        }

    });
    if (_IsRDRInsgihtChangeRequest) {
        if (!obj.Id || obj.Id == "0") {
            obj.Id = 0;
            rulesAdd = rulesAdd.filter(item => item.Name != $("#TableRuleID" + tableId + " tbody tr .inputRuleName").val());
            rulesAdd.push(obj);
        } else {
            rulesEdit = rulesEdit.filter(item => item.Id != obj.Id)
            rulesEdit.push(obj);
        }
        UpdateBehaviorTable(tableId);
        Enabled('#btnAddRule');
        Enabled('#SendChangesRules');
        $("#TableRuleID0 .hoverChange").hide();
        _messageBottom.remove;
    } else {
        let ruleAdd = [];
        let ruleEdit = [];
        if (!obj.Id || obj.Id == "0") {
            obj.Id = 0
            ruleAdd.push(obj);
        } else {
            ruleEdit.push(obj);
        }


        _promiseSaveAllRules({
            RulesDelete: [],
            RulesEdit: ruleEdit,
            RulesAdd: ruleAdd,
            DetailsDelete: DeleteRuleDetailIDs,
            IsClearAllBtnClicked: IsClearAllBtnClicked,
        }).then((rs) => {
            DeleteRuleDetailIDs = [];
            IsClearAllBtnClicked = false;
            if (rs && rs.RulesAdd.length > 0) {
                $("#TableRuleID" + tableId).addClass("ruleIdcss_" + rs.RulesAdd[0].Id).addClass("hasRuleID").attr("ps-ruleid", rs.RulesAdd[0].Id)
                for (var i = 0; i < rs.RulesAdd[0].RuleDetails.length; i++) {
                    var aItem = rs.RulesAdd[0].RuleDetails[i];
                    $("#TableRuleID" + tableId).find("[ps-detailorderid='" + aItem.OrderId + "']").find(".table")
                        .addClass("ruleDetail_" + aItem.Id)
                        .attr("ps-ruleid", aItem.ProductRuleId)
                        .attr("ps-detailid", aItem.Id)
                }
            }
            if (rs && rs.RulesEdit.length > 0) {
                for (var i = 0; i < rs.RulesEdit[0].RuleDetails.length; i++) {
                    var eItem = rs.RulesEdit[0].RuleDetails[i];
                    $("#TableRuleID" + tableId).find("[ps-detailorderid='" + eItem.OrderId + "']").find(".table")
                        .addClass("ruleDetail_" + eItem.Id)
                        .attr("ps-ruleid", eItem.ProductRuleId)
                        .attr("ps-detailid", eItem.Id)
                }
            }
            UpdateBehaviorTable(tableId);
            Enabled('#btnAddRule');
            Enabled('#SendChangesRules');
            $("#TableRuleID0 .hoverChange").hide();
            _messageBottom.remove;
            ResizedvProductsInformation();
        });
    }
}

function validateRules(tableId) {
    $("#TableRuleID" + tableId).find("input").removeClass("error");
    $("#TableRuleID" + tableId).find("select").removeClass("error");
    var mError = false;

    $("#TableRuleID" + tableId).find("[name='RuleName']:visible").each((i, el) => {
        var mVal = $(el).val().trim();
        if (!mVal) {
            $(el).addClass("error");
            mError = true;
        }
    });

    $("#TableRuleID" + tableId).find("[name='Attribute']:visible").each((i, el) => {
        var mVal = $(el).val();
        if (!mVal) {
            $(el).addClass("error");
            mError = true;
        }
    });

    $("#TableRuleID" + tableId).find("[name='Operator']:visible").each((i, el) => {
        var mVal = $(el).val();
        if (!mVal) {
            $(el).addClass("error");
            mError = true;
        }
    });

    $("#TableRuleID" + tableId).find("[name='Value']:visible").each((i, el) => {
        var operatorId = $(el).closest('tr').find("[name='Operator']:visible").val();
        if (operatorId == 5) {
            var elType = $(el).prop('nodeName');
            if (elType == 'SELECT') {
                $(el).val(0);
            } else {
                $(el).val("");
            }
        } else {
            var mVal = $(el).val();
            if (!mVal) {
                $(el).addClass("error");
                mError = true;
            }
        }
    });
    return mError;
}

function UpdateBehaviorTable(tableId) {
    $("#TableRuleID" + tableId + " select").prop("disabled", true);
    $("#TableRuleID" + tableId + "  input").prop("disabled", true);
    if (window.location.href.includes("frmRDRRules.aspx") || _readOnlyMode === "True") {
        $("#fs_RrdRules .btn").hide()
    } else {
        toggleBtnAddRule();
        if ($("#firstbuttonEdit_" + tableId).length == 0) {
            $("#firstbuttonAdd_" + tableId).after('<a class="btn btn-outline-warning" id="firstbuttonEdit_' + tableId + '" onclick="EditRuleAttributes(\'' + tableId + '\')"> <i class="fa fa-pencil-square-o fa-2x" aria-hidde="true"></i></a>');
        }
        $("#firstbuttonAdd_" + tableId).hide();
        $("#firstbuttonSave_" + tableId).hide();
        $("#firstbuttonCancel_" + tableId).hide();
        $("[id^='firstbuttonEdit_']").show();
        if (_IsRDRInsgihtChangeRequest) {
            $("#TableRuleID" + tableId + " table a").hide();
            $("#buttonDeleteRule_TableRuleID" + tableId).hide();
        } else {
            if ($("#TableRuleID" + tableId).hasClass("hasRuleID")) {
                $("#TableRuleID" + tableId + " table a").hide();
                $("#buttonDeleteRule_TableRuleID" + tableId).hide();
            }
        }


    }
    UpdateSubscribeButton();
    //if (_IsFrmOnlineAgentFeeTemplates) {
    //    if ($("#ctl00_ContentPlaceHolder1_TabControl_tmpl1_Settings1_YesCheckBox").is(':checked')) {
    //        document.getElementById('RulesProduct').style.display = ''
    //    } else {
    //        document.getElementById('RulesProduct').style.display = 'none'
    //    }
    //}
}
function EditRuleAttributes(tableID) {
    _clicksEditMode = _clicksEditMode + 1; // counting clicks on Edit button
    let _attributesVisibles = $("#TableRuleID" + tableID + " .tableAttribute:not(.hideAttribute) a");
    if (_attributesVisibles.length < _MaxAttributes) {
        $("#firstbuttonAdd_" + tableID).show();
    }

    $("#firstbuttonSave_" + tableID).show();
    $("#firstbuttonCancel_" + tableID).show();
    if ($("#TableRuleID" + tableID + " .tableAttribute").length > 1) {
        $("#firstbuttonCancel_" + tableID).show();
    }
    $("#buttonDeleteRule_TableRuleID" + tableID).show();
    $("#TableRuleID" + tableID + " table a").show();
    $("#TableRuleID" + tableID + "  select").prop("disabled", false);
    $("#TableRuleID" + tableID + "  input").prop("disabled", false);
    $("[id^='firstbuttonEdit_']").hide();
    Disabled('#SendChangesRules');
    Disabled('#btnAddRule');
    if (_attributesVisibles.length == 1) {
        _attributesVisibles.hide();
    } else {
        _attributesVisibles.each(function (index, item) {
            $(item).show();
        });
    }
    ResizedvProductsInformation();
}

function SetSelectOptionsAttribute(tableRuleID) {
    _promiseSelectAttribute(tableRuleID).then(function (Options) {
        $("#" + tableRuleID).find("tr:last td:first").append(Options);
    });
}
function SetOperatorOptionsByAttribute(attributeID, tableRuleID) {
    $("#SelectAttribute_" + tableRuleID).removeClass("error");
    _promiseSelectOperatorsByAttributeID(attributeID, tableRuleID).then((selectOperators) => {
        $("#tdOperator_" + tableRuleID + " select").remove();
        $("#tdOperator_" + tableRuleID).append(selectOperators);
    });
    _promiseSelectControlValuesByAttributeID(attributeID, tableRuleID).then((valuesOptions) => {
        $("#tdValue_" + tableRuleID + " select").remove();
        $("#tdValue_" + tableRuleID + " input").remove();
        $("#tdValue_" + tableRuleID).append(valuesOptions);
    });
}

function DeleteRule(tableID) {
    var z = confirm("You are about to delete this rule and its associated attributes");
    if (z == true) {
        if ($(".hasRuleID").not(".desactiveTable").length == 1 && $(".hasRuleID").not(".desactiveTable").prop("id") == tableID) {
            alert("You must have at leat 1 rule added.");
            return;
        } else if ($(".rulecss").not(".desactiveTable").length == 1) {
            alert("You must have at leat 1 rule added.");
            return;
        }

        DeleteRuleConfirmed(tableID);
        Enabled('#btnAddRule');
        Enabled('#SendChangesRules');
        $("[id^='firstbuttonEdit_']").show();
    }

}
function DeleteRuleConfirmed(tableID) {
    var obj = {};
    obj.Id = $("#" + tableID).attr("ps-ruleid");
    obj.RuleDetails = [];

    $("#" + tableID).find(".tableAttribute").each((id, eld) => {
        var detail = {};
        if (!$("#" + eld.id).hasClass("hideAttribute")) {
            detail.Id = $(eld).find('[ps-detailid]').attr('ps-detailid');
            if (detail.id) {
                obj.RuleDetails.push(detail.Id);
            }
        }
    });

    if (!obj.Id || obj.Id == "0") {
        $("#" + tableID).hide().addClass("desactiveTable");
        rulesAdd = rulesAdd.filter(item => item.Name != $("#" + tableID + " tbody tr .inputRuleName").val());
        //toggleBtnDelete();
        toggleBtnAddRule();

        $(".rulecss").not(".desactiveTable").each(function (index, el) {
            $(el).find("tr:first td:first").attr("name", "orderid").attr("ps-order", "" + (index + 1)).html("<b>Rule #" + (index + 1) + "</b>");
        });
        setTimeout(() => {
            ResizedvProductsInformation();
        }, 200);
    } else {
        DeleteRules = [];
        DeleteRules.push(obj.Id);
        if (_IsRDRInsgihtChangeRequest) {
            $("#" + tableID).hide().addClass("desactiveTable");

            //toggleBtnDelete();
            toggleBtnAddRule();

            $(".rulecss").not(".desactiveTable").each(function (index, el) {
                $(el).find("tr:first td:first").attr("name", "orderid").attr("ps-order", "" + (index + 1)).html("<b>Rule #" + (index + 1) + "</b>");
            });
        } else {
            _promiseSaveAllRules({
                RulesDelete: DeleteRules,
                RulesEdit: [],
                RulesAdd: [],
                DetailsDelete: [],
                IsClearAllBtnClicked: IsClearAllBtnClicked,
            }).then(() => {
                IsClearAllBtnClicked = false;
                $("#" + tableID).hide().addClass("desactiveTable");

                //toggleBtnDelete();
                toggleBtnAddRule();

                $(".rulecss").not(".desactiveTable").each(function (index, el) {
                    $(el).find("tr:first td:first").attr("name", "orderid").attr("ps-order", "" + (index + 1)).html("<b>Rule #" + (index + 1) + "</b>");
                });
                ResizedvProductsInformation();
            });
        }
    }
}

function DeleteAttribute(tableID, tableAttribueID) {


    if ($("#TableRuleID" + tableID + " .tableAttribute:not(.hideAttribute)").length > 1) {
        let detailid = $("#" + tableAttribueID).attr("ps-detailid");
        if (detailid) {
            DeleteRuleDetailIDs.push(detailid);
            if (!$("#firstbuttonEdit_" + tableID).is(":visible")) {
                $("#trTable_" + tableAttribueID).addClass("hideAttribute").hide();
                $("#firstbuttonAdd_" + tableID).show();
                if ($("#TableRuleID" + tableID + " .tableAttribute").length == 1) {
                    $("#firstbuttonDelete_" + tableID).hide();
                }
                let _orderAttribute = 0;
                $("#TableRuleID" + tableID + " .tableAttribute").each(function (index, item) {
                    //$(el).attr("ps-detailorderid", "" + (index + 1));
                    if (!$("#" + item.id).hasClass("hideAttribute")) {
                        _orderAttribute = _orderAttribute + 1;
                        $("#" + item.id).attr("ps-detailorderid", "" + _orderAttribute);
                    } else {
                        $("#" + item.id).removeAttr("ps-detailorderid");
                    }
                });
            }

        } else {
            $("#trTable_" + tableAttribueID).addClass("hideAttribute").hide();
            $("#firstbuttonAdd_" + tableID).show();
            if ($("#TableRuleID" + tableID + " .tableAttribute").length == 1) {
                $("#firstbuttonDelete_" + tableID).hide();
            }
            var _orderAttribute = 0;
            $("#TableRuleID" + tableID + " .tableAttribute").each(function (index, item) {

                if (!$("#" + item.id).hasClass("hideAttribute")) {
                    _orderAttribute = _orderAttribute + 1;
                    $("#" + item.id).attr("ps-detailorderid", "" + _orderAttribute);
                } else {
                    $("#" + item.id).removeAttr("ps-detailorderid");
                }
            });
        }
        let _attributesVisibles = $("#TableRuleID" + tableID + " .tableAttribute:not(.hideAttribute) a");
        if (_attributesVisibles.length == 1) {
            _attributesVisibles.hide();
        }
    }
}

function AddRule() {
    var _table = $("#tableDemo").clone().removeClass("error").removeClass("demo");
    _table.find("input").removeClass("error").removeClass("demo").removeAttr("hidden");
    let _cssNumer = Number($(".rulecss").length);
    let _numTables = $(".rulecss").not(".desactiveTable").length + 1;
    _table.attr("Id", "TableRuleID" + _cssNumer).addClass("rulecss").removeAttr("hidden")
        .find("tr:first td:first").attr("name", "orderid").attr("ps-order", "" + _numTables).html("<b>Rule #" + (_numTables) + "</b>");
    _table.find("tr:last td:last")
        .append('<a id="buttonDeleteRule_TableRuleID' + _cssNumer + '"  class="btn btn-outline-danger btnDeletecss" onclick="DeleteRule(\'TableRuleID' + _cssNumer + '\')"> <i class="fa fa-trash-o fa-2x " aria-hidde="true"></i> </a>');

    let rTable;
    if (_numTables <= _MaxRules) {
        if ($(".rulecss").length == 0) {
            $("#tableDemo").after(_table);
        } else {
            $(".rulecss").last().after(_table);
        }
        $(".desactiveTable").hide();
        $(".rulecss").not(".desactiveTable").show();
        addRuleOperations(1, _cssNumer);
        rTable = "TableRuleID" + _cssNumer;
    }
    toggleBtnDelete();
    toggleBtnAddRule();
    $("[id^='firstbuttonEdit_']").hide();
    UpdateSubscribeButton();
    Disabled('#btnAddRule');
    Disabled('#SendChangesRules');
    if (RulesLoaded) {
        ResizedvProductsInformation();
    }
    return rTable;
}
function AddAttribute(tableID) {

    let _attributePosotion = $("#TableRuleID" + tableID + " .tableAttribute").length;
    let _id = "tableAttributes_" + tableID + "_" + (Number(_attributePosotion) + 1);

    var _operations =
        '<tr id="trTable_' + _id + '" class="tableAttribute">								' +
        '	<td colspan="12">                                                               ' +
        '		<table id="' + _id + '"  class="table">                                     ' +
        '			<tr class="table-primary">                                              ' +
        '				<th colspan="3" style="width: 200px">Attribute</th>                 ' +
        '				<th colspan="3" style="width: 100px">Operator</th>                  ' +
        '				<th colspan="3" style="width: 200px">Value                          ' +
        '               <a class="btn btn-outline-danger btn-sm  pull-right" onclick="DeleteAttribute(\'' + tableID + '\',\'' + _id + '\')" >' + // style="display: none;" btnDeletecss
        '               <i class="fa fa-times" aria-hidde="true"></i> </a></th > ' +
        '			</tr>                                                                   ' +
        '			<tr>                                                                    ' +
        '				<td colspan="3" style="width: 200px">                               ' +
        '				</td>                                                               ' +
        '				<td id="tdOperator_' + _id + '" colspan="3" style="width: 100px">   ' +
        '					<select name="Operator" class="form-select form-select-sm mb-2">                ' +
        '					<option value="0" selected disabled>Select Operator</option>    ' +
        '					</select>                                                       ' +
        '				</td>                                                               ' +
        '				<td id="tdValue_' + _id + '" colspan="3" style="width: 200px">      ' +
        '					<input name="Value" type="text" class="form-control form-control-sm"/>       ' +
        '					<select name="Value" hidden>                                                 ' +
        '					<option value="0" selected disabled>Select value</option>       ' +
        '					</select>                                                       ' +
        '				</td>                                                               ' +
        '			</tr>																    ' +
        '		</table>																    ' +
        '	</td>																		    ' +
        '</tr>																			    ';

    $("#TableRuleID" + tableID + " tr:last").before(_operations);
    SetSelectOptionsAttribute(_id);
    let _attributes = $("#TableRuleID" + tableID + " .tableAttribute:not(.hideAttribute)").length;

    if (_attributes == 1) {
        $("#firstbuttonAdd_" + tableID).show();
        $("#firstbuttonCancel_" + tableID).hide();
        $("#firstbuttonDelete_" + tableID).hide();
    } else if (_attributes > 1 && _attributes < _MaxAttributes) {
        $("#TableRuleID" + tableID + " .tableAttribute:not(.hideAttribute) a").each(function (index, item) {
            $(item).show();
        });
        if ($("#TableRuleID" + tableID).hasClass("hasRuleID")) {
            $("#firstbuttonCancel_" + tableID).show();
        }
        $("#firstbuttonDelete_" + tableID).show();
    } else {
        $("#firstbuttonAdd_" + tableID).hide();
    }
    let _orderAttribute = 0;
    $("#TableRuleID" + tableID + " .tableAttribute").each(function (index, item) {
        // $(el).not("hideAttribute").attr("ps-detailorderid", "" + (index + 1));
        if (!$("#" + item.id).hasClass("hideAttribute")) {
            _orderAttribute = _orderAttribute + 1;
            $("#" + item.id).attr("ps-detailorderid", "" + _orderAttribute);
        } else {
            $("#" + item.id).removeAttr("ps-detailorderid");
        }
    });
    if (RulesLoaded) {
        ResizedvProductsInformation();
    }
}


function addRuleOperations(ruleID, tableID) {
    var _id = "tableAttributes_" + tableID + "_" + ruleID;
    var attributetext;
    if (tableID == 0) {
        attributetext = '<th colspan="3" style="width: 200px">Attribute</th> <div class="hoverChange" hidden>Default/Recommended Rule: A potential starting rule for enrollment has been populated below. You may change the rules desired for enrollment at your discretion. Please note that a minimum of one rule with a rule name must be selected in order to complete your enrollment request.</div>';
    }
    else {
        attributetext = '<th colspan="3" style="width: 200px">Attribute</th>                ';
    }

    var _operations =
        '<tr id="trTable_' + _id + '" class="tableAttribute">								' +
        '	<td colspan="12">                                                               ' +
        '		<table id="' + _id + '"  class="table">                                     ' +
        '			<tr class="table-primary" id="rdrmsg">                                  ' + attributetext +
        '				<th colspan="3" style="width: 100px">Operator</th>                  ' +
        '				<th colspan="3" style="width: 200px">Value                          ' +
        '               <a class="btn btn-outline-danger btn-sm  pull-right" style="display: none;" onclick="DeleteAttribute(\'' + tableID + '\',\'' + _id + '\')" >' +
        '               <i class="fa fa-times" aria-hidde="true"></i> </a></th > ' +
        '			</tr>                                                                   ' +
        '			<tr>                                                                    ' +
        '				<td colspan="3" style="width: 200px">                               ' +
        '				</td>                                                               ' +
        '				<td id="tdOperator_' + _id + '" colspan="3" style="width: 100px">   ' +
        '					<select name="Operator" class="form-select form-select-sm mb-2">                ' +
        '					<option value="0" selected disabled>Select Operator</option>    ' +
        '					</select>                                                       ' +
        '				</td>                                                               ' +
        '				<td id="tdValue_' + _id + '" colspan="3" style="width: 200px">      ' +
        '					<input name="Value" type="text" class="form-control form-control-sm"/>       ' +
        '					<select name="Value" hidden>                                                 ' +
        '					<option value="0" selected disabled>Select value</option>       ' +
        '					</select>                                                       ' +
        '				</td>                                                               ' +
        '			</tr>																    ' +
        '		</table>																    ' +
        '	</td>																		    ' +
        '</tr>																			    ';


    $("#TableRuleID" + tableID + " tr:last").after(_operations);

    SetSelectOptionsAttribute(_id);
    AddButtonAttribute(tableID, _id);
    let _orderAttribute = 0;
    $("#TableRuleID" + tableID + " .tableAttribute").each(function (index, item) {
        //$(el).attr("ps-detailorderid", "" + (index + 1));
        if (!$("#" + item.id).hasClass("hideAttribute")) {
            _orderAttribute = _orderAttribute + 1;
            $("#" + item.id).attr("ps-detailorderid", "" + _orderAttribute);
        } else {
            $("#" + item.id).removeAttr("ps-detailorderid");
        }
    });
}
function AddButtonAttribute(tableID, trID) {
    let _buttonsAttribute =
        '<tr id="trbutton_' + trID + '"> ' +
        '<td colspan="12" class="text-right">' +
        ' <a  class="btn btn-outline-success" id="firstbuttonAdd_' + tableID + '" onclick="AddAttribute(\'' + tableID + '\')"> <i class="fa fa-plus fa-2x " aria-hidde="true"></i> </a> ' +
        ' <a  class="btn btn-outline-warning p-2" id="firstbuttonCancel_' + tableID + '" onclick="CancelChanges(\'' + tableID + '\')">Cancel</a></td >    ' +
        '</tr>';
    $("#trTable_" + trID).after(_buttonsAttribute);
    $("#firstbuttonAdd_" + tableID).after(' <a class="btn btn-outline-primary hidden" id="firstbuttonSave_' + tableID + '" onclick="SaveRules(\'' + tableID + '\')"> <i class="fa fa-save  fa-2x" aria-hidde="true"></i></a> ');
    $("#firstbuttonAdd_" + tableID).show();
    $("#firstbuttonSave_" + tableID).show();
    $("#firstbuttonCancel_" + tableID).show();
}

function toggleBtnAddRule() {
    if ($(".rulecss").not(".desactiveTable").length >= _MaxRules) {
        $("#btnAddRule").hide();
    } else {
        $("#btnAddRule").show();
    }
}
function toggleBtnDelete() {
    if ($(".rulecss").not(".desactiveTable").length > 1) {
        $(".btnDeletecss").show();
    }
    $(".rulecss").each(function (index, item) {
        if ($("#firstbuttonEdit_" + (index)).is(":visible")) {
            $("#buttonDeleteRule_TableRuleID" + (index)).hide();
        }
    });

    if ($(".hasRuleID").not(".desactiveTable").length == 1) {
        $(".hasRuleID").not(".desactiveTable").find(".btnDeletecss").hide()
    } else if ($(".rulecss").not(".desactiveTable").length == 1) {
        $(".btnDeletecss").show();
    }
}

function UpdateSubscribeButton() {
    let _cssNumer = Number($(".rulecss").length);
    let _tablesDesactive = Number($(".desactiveTable").length);
    let hasRules = (_cssNumer - _tablesDesactive) > 0 && $(".hasRuleID").length > 0;

    let subscribed = $("#Subcribed")[0].value == "True";
    if (_subscribeButtonId != "" && _subscribeButtonId != undefined) {
        $("#" + _subscribeButtonId)
            .prop("disabled", !hasRules)
            .after($('#ruletxtMsg').length == 0 ? "<br><i id='ruletxtMsg'>At least 1 Rule must be created in order to subscribe.<i/>" : "");
        $("#SendChangesRules").toggle(hasRules && subscribed);
    }
    UnlockSubmit();
}

function UnlockSubmit() {

    if ($(".hasRuleID").not(".desactiveTable").length >= 1) {
        $("[ps-name='btnSubmit']").removeAttr("disabled");
    } else {
        $("[ps-name='btnSubmit']").attr('disabled', true);
    }
}
async function CancelChanges(tableID) {
    $('[id^=TableRuleID]').remove();
    UpdateRulesUI();
    setTimeout(function () { Enabled('#SendChangesRules'); }, 700);
}

function ClearAllRules_Click() {
    var textClenAllRules = "This will delete all displayed rules on this page";
    if (_IsRDRInsgihtChangeRequest) {
        textClenAllRules = "This will delete all displayed rules on this form, leaving a single recommended rule that you may edit.";
    }
    var z = confirm(textClenAllRules);
    if (z == true) {
        IsClearAllBtnClicked = true;
        if (_IsRDRInsgihtChangeRequest) {
            DeleteRules = [];
            $(".hasRuleID").not("desactiveTable").each((index, item) => {
                DeleteRules.push($("#" + item.id).attr("ps-ruleid")); // Saving ID of Rule to delete 
            });
            $(".rulecss").remove(); // Remove all UI tables
            Enabled('#btnAddRule');
            Disabled('#SendChangesRules');
            let _idTable = AddRule();
            var _tableId = "tableAttributes_0_1"; // Id by Default
            SetOperatorOptionsByAttribute("3", _tableId);
            setTimeout(function () {
                $("#" + _idTable + " tbody tr .inputRuleName").val("Rule 1").attr("id", "RuleID_0");
                $("#" + _idTable).attr("ps-ruleid", "0");
                $("#" + _tableId).addClass("ruleDetail_0");
                $("#" + _tableId).attr("ps-ruleid", "0").attr("ps-detailid","0");
                $("#SelectAttribute_" + _tableId + " option[value=3] ").attr("selected", "selected");
                $("#SelectOperator_" + _tableId + " option[value=6] ").attr("selected", "selected");
                $("#SelectValueControl_" + _tableId).attr("ps-uicontrolid", "1");
                $("#SelectValueControl_" + _tableId + " option[value=''] ").attr("selected", "selected");
            }, 1000);
        } else {
            DeleteAllRules();
        }

    }
}

function Enabled(selector) {
    $(selector).removeClass("disabled").prop("disabled", false);
};
function Disabled(selector) {
    $(selector).addClass("disabled").prop("disabled", true);
};
function toggleEnabled(selector) {
    $(selector).addClass("disabled").prop("disabled", true);
};

function DeleteAllRules() {

    var rulesDelete = [];
    $(".hasRuleID").not("desactiveTable").each((index, item) => {
        rulesDelete.push($("#" + item.id).attr("ps-ruleid"));
    });

    _promiseSaveAllRules({
        RulesDelete: rulesDelete,
        RulesEdit: [],
        RulesAdd: [],
        DetailsDelete: [],
        IsClearAllBtnClicked: IsClearAllBtnClicked,
    }).then(() => {
        IsClearAllBtnClicked = false;
        $(".rulecss").remove();
        RulesUI_Render();

        Enabled('#btnAddRule');
        Disabled('#SendChangesRules');
    }).then(() => {
        setTimeout(function (){
            UnlockSubmit();
            EditRuleAttributes('0');
            ResizedvProductsInformation();
        }, 1000);
    });
}

function ResizedvProductsInformation() {
    if (IsApexFeeTemplatePage) {
        $("#fs_RrdRules").css('min-height', '200px');
        if ($('.ps-rules-product').is(":visible")) {
            var extra = 190;
            if ($('.ps-fieldset').outerHeight(true) < 1200) {
                extra = 80;
            } else if ($('.ps-fieldset').outerHeight(true) < 2000) {
                extra = 160;
            }
            $('.ps-fieldset-main').css('height', ($('.ps-fieldset').outerHeight(true) + extra) + 'px');
            $("#attributes_Height").val(($('.ps-fieldset').outerHeight(true) + extra));
        }
    }
}