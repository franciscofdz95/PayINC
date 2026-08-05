var _allAttributes = [];
var _allOperators = [];
var _allcontrolValues = [];

function GetAllAttributes() {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: "frmProducts.aspx/GetRuleAttributes",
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
            url: "frmProducts.aspx/GetRuleOperators",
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
            url: "frmProducts.aspx/GetRuleControlValues",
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
        var _optionAttribute = '<select class="form-select form-select-sm mb-2" id="SelectAttribute_' + tableID + '"  onchange="SetOperatorOptionsByAttribute(this.value,\'' + tableID + '\')"><option value="0" disabled selected>Select Attribute </option>';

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

        var _optionAttribute = '<select class="form-select form-select-sm mb-2" id="SelectOperator_' + ruleID + '"><option value="0" disabled selected>Select Operator</option>';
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
            _element += '<input class="form-control form-control-sm" type="date" id="inputValueAttribute_' + ruleID + '" />';
        } else if (attribute == 3) { // Transaction Amount
            _element += '<input class="form-control form-control-sm" type="number" id="inputValueAttribute_' + ruleID + '" />';
        } else if (attribute == 1) { // BIN
            _element += '<input class="form-control form-control-sm" onKeyUp="ValidateBINLength(this.value, this.id)" type="number" id="inputValueAttribute_' + ruleID + '" />';
        }
        else {
            _element = '<select class="form-select form-select-sm mb-2" id="SelectValueControl_' + ruleID + '"><option value="0" disabled selected>Select Value</option>';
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

function _getRulesByProducID() {
    return new Promise((success, rejected) => {
        $.ajax({
            type: "POST",
            url: "frmProducts.aspx/GetRulesByProducID",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (value) {
                success(value.d);
            },
            error: function (dataError) { rejected(dataError); }
        });
    });
}
function _DeleteProductRuleDetail(MerchantRuleDetailID) {
    return new Promise((success, rejected) => {
        $.ajax({
            type: "POST",
            url: "frmProducts.aspx/DeleteProductRuleDetail",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ ruleDetailId: MerchantRuleDetailID.split("_")[1] }),
            dataType: "json",
            success: function (value) {
                success(value.d);
            },
            error: function (dataError) { rejected(dataError); }
        });
    });
}
function _promiseSaveAttributesByRuleID(orderId, attribute, operator, rule, controlvalue, controlid, UIcontrolID) {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: "frmProducts.aspx/InsertProductRuleDetail",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ orderID: orderId, productRuleId: rule, attributeID: attribute, operatorID: operator, controlvalueID: controlid, controlValue: controlvalue, controlID: UIcontrolID }),
            dataType: "json",
            success: function (data) {
                mySuccess(data.d);// New data with Id's
            },
            error: function (dataError) { myReject(dataError); }
        });
    })
}
function _promiseUpdateAttributesByID(ID, orderID, attribute, operator, controlvalue, controlid, UIcontrolID, idRule, ruleName) {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: "frmProducts.aspx/UpdateProductRuleDetail",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ ruleDetailid: ID, orderId: orderID, attributeId: attribute, operatorId: operator, controlValueId: controlid, controlValue: controlvalue, controlID: UIcontrolID, productRuleId: idRule, ruleName: ruleName }),
            dataType: "json",
            success: function (data) {
                mySuccess(1);// New data with Id's
            },
            error: function (dataError) { myReject(dataError); }
        });
    })
}
function _promiseDeleteRuleID(idRule) {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: "frmProducts.aspx/DeleteProductRule",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ ruleId: idRule }),
            dataType: "json",
            success: function (data) {
                mySuccess(true);
            },
            error: function (dataError) {
                myReject(false);
            }
        });
    });
}
function _promiseInsertNewRule(nameRule, order) {
    return new Promise((mySuccess, myReject) => {
        $.ajax({
            type: "POST",
            url: "frmProducts.aspx/InsertProductRule",
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify({ ruleName: nameRule, orderId: order }),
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
    if ($('[ps-name="btnSubmit"]').length == 0) {
        $('[ps-name="RulesPanel"]').css({ display: 'none' });
        $('[ps-name="pnlUpdateXP"]').css({ 'margin-bottom': '15px' });
    } else {
        $("#ctl00_ContentPlaceHolder1_wucProductSubscription1_Submit").after("<br><i id='ruletxtMsg'>At least 1 Rule must be created in order to subscribe.<i/>");
        //Get all rules and settings
        GetAllAttributes().then((values) => {
            _allAttributes = values;
            GetAllOperators().then((values) => {
                _allOperators = values;
                GetAllControlValues().then((values) => {
                    _allcontrolValues = values;

                    RulesUI_Render();
                });
            });
        });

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
});

function RulesUI_Render() {
    _getRulesByProducID().then((jsonData) => {
        if (jsonData.length > 0) {
            jsonData.forEach(function (item, indexUp) {
                let _idTable = AddRule();

                $("#" + _idTable + " tbody tr .inputRuleName").val(item.Name).attr("id", "RuleID_" + item.Id)
                if (item.Id != 0) {
                    $("#" + _idTable + " .hoverChange").hide();
                }
                let _IDButtonAdd = $("#" + _idTable + " tbody tr:last td:last a").attr("id");
                item.RuleDetails.forEach((item, index) => {
                    if (index > 0) {
                        $("#" + _IDButtonAdd).click();
                    }
                    var _tableId = "tableAttributes_" + indexUp + "_" + (Number(index) + 1);
                    SetOperatorOptionsByAttribute(item.AttributeId, _tableId);
                });


            });

            return (jsonData);
        }
    }).then((jsonData) => {
        if (jsonData.length > 0) {
            jsonData.forEach(function (item, indexUp) {
                if (item.Id == 0) {
                    $("#TableRuleID" + indexUp).addClass("ruleIdcss_" + item.Id);
                } else {
                    $("#TableRuleID" + indexUp).addClass("ruleIdcss_" + item.Id).addClass("hasRuleID");
                }
                item.RuleDetails.forEach((item, index) => {

                    var _tableId = "tableAttributes_" + indexUp + "_" + (Number(index) + 1);
                    $("#" + _tableId).addClass("ruleDetail_" + item.Id);
                    $("#" + _tableId).attr("ps-detailid", item.Id);
                    $("#SelectAttribute_" + _tableId + " option[value=" + item.AttributeId + "] ").attr("selected", "selected");
                    $("#SelectOperator_" + _tableId + " option[value=" + item.OperatorId + "] ").attr("selected", "selected");
                    if (item.UIControlId == 2) {
                        $("#inputValueAttribute_" + _tableId).val(item.UIControlValue);
                    } else {
                        $("#SelectValueControl_" + _tableId + " option[value=" + item.ControlValueId + "] ").attr("selected", "selected");
                    }

                });

                $("#firstbuttonAdd_" + indexUp).after(' <a   class="btn btn-outline-warning btn-sm" id="firstbuttonEdit_' + indexUp + '" onclick="EditRuleAttributes(\'' + indexUp + '\')"> <i class="fa fa-pencil-square-o fa-2x" aria-hidde="true"></i></a> ');
                ToggleButtonsAttributes(indexUp, false);
            });
            $(".rulecss  select").prop("disabled", true);
            $(".rulecss  input").prop("disabled", true);
            UnlockSubmit();
        }
    });
}

var _promiseValidateForms = (curentTableID) => {
    return new Promise((Success, Reject) => {
        var _attributes = $("#TableRuleID" + curentTableID + " .tableAttribute table");
        var _errorTransactions = 0;
        var _msjError = "";
        _attributes.each(function (index) {
            var _item = $(this);
            var _attrID = $("#SelectAttribute_" + _item.attr("Id") + " option:selected").val();
            var _operatorID = $("#SelectOperator_" + _item.attr("Id") + " option:selected").val();
            var _controlValue = "";
            var _controlValueId = 0;
            if (_attrID == 2) { // Transaction Date  
                _controlValue = $("#inputValueAttribute_" + _item.attr("Id")).val();
                if (_controlValue.length < 5) {
                    _errorTransactions++;
                    _msjError = "Please select a date";
                }
            } else if (_attrID == 3 || _attrID == 1) { // Transaction  Amount & BIN 
                _controlValue = $("#inputValueAttribute_" + _item.attr("Id")).val();
                if (_controlValue.length < 1 && _operatorID != 5) {
                    _errorTransactions++;
                    _msjError = "Please Insert a value";
                }
                if (_operatorID == 5) {
                    _controlValue = "";
                }
            } else { // ControlValues
                _controlValueId = $("#SelectValueControl_" + _item.attr("Id") + " option:selected").val();
                if (_operatorID != 5) {
                    if (_controlValueId == 0 || _controlValueId == undefined) {
                        _errorTransactions++;
                        _msjError = "Please chooose a value option";
                    }
                }

            }
            if (_attrID == 0 || _operatorID == 0) {
                _errorTransactions++;
                _msjError = "Please choose an Attribute and an Operator";
            }

        });
        // If all good,  lets disabled all as at the beginning
        if (_errorTransactions == 0) {
            Success();
        } else if (_errorTransactions == 1) {
            Reject(_msjError);
        } else {
            Reject("Many attributes should be added, please choose correct values");
        }
    });

}

function SaveRuleAttributes(tableId) {
    var _currentTable = $("#TableRuleID" + tableId).attr("class").split(" ");
    var _attributes = $("#TableRuleID" + tableId + " .tableAttribute table");
    let _nameRule = $("#TableRuleID" + tableId + " tr:eq(1) input").val();

    if (_nameRule.trim().length < 3) {
        return alert("Please add a Name Rule");
    }

    //If has 4 elememts, This has an IDRule
    if ($("#TableRuleID" + tableId).hasClass("hasRuleID")) {

        _promiseValidateForms(tableId).then(() => {
            let _idRule = _currentTable[2].split("_")[1];
            _attributes.each(function (index) {
                var _item = $(this);
                let _attrID = $("#SelectAttribute_" + _item.attr("Id") + " option:selected").val();
                let _operatorID = $("#SelectOperator_" + _item.attr("Id") + " option:selected").val();
                let _controlValue = "";
                let _controlValueId = 0;
                let UIcontrolID = 2;
                if (_attrID == 2 || _attrID == 3 || _attrID == 1) { // Transaction Date   // Transaction  Amount // BIN
                    _controlValue = $("#inputValueAttribute_" + _item.attr("Id")).val();
                } else { // ControlValues
                    UIcontrolID = 1;
                    _controlValueId = $("#SelectValueControl_" + _item.attr("Id") + " option:selected").val();
                }

                if (_operatorID == 5) {
                    _controlValue = "";
                }
                // If this is equals to 1, this means we shlud save it
                if (_item.attr("class").split(" ").length == 1) {
                    var _Id = _promiseSaveAttributesByRuleID(index + 1, _attrID, _operatorID, _idRule, _controlValue, _controlValueId, UIcontrolID); // will get JsonData to apply
                    _Id.then((ID) => {
                        _item.addClass("ruleDetail_" + ID);
                        _item.attr("ps-detailid", ID);
                        UpdateSubscribeButton();
                        ValidateIsBlank(_item, _operatorID, _attrID);
                    });
                } else {
                    // In this section we should update the records
                    var _idRuleDetail = _item.attr("class").split(" ")[1];
                    console.log("_idRuleDetail: ", _idRuleDetail);
                    _promiseUpdateAttributesByID(_idRuleDetail.split("_")[1], index + 1, _attrID, _operatorID, _controlValue, _controlValueId, UIcontrolID, _idRule, _nameRule)
                        .then((response) => {
                            ValidateIsBlank(_item, _operatorID, _attrID);
                        });

                }

            });
            UpdateBehaviorTable(tableId)

        }).catch((msjsError) => {
            alert(msjsError);
        });


    } else {
        //Here we should save a new ReulID with new Attributes
        let _newRule = $("#TableRuleID" + tableId);
        let _ruleNumber = $("#TableRuleID" + tableId).attr("ps-rulenumber")

        _promiseValidateForms(tableId).then(() => {
            // All good,  lets disabled all as at the beginning
            UpdateBehaviorTable(tableId);
            var _idNewRule = _promiseInsertNewRule(_nameRule, _ruleNumber);
            _idNewRule.then((ruleID) => {
                _newRule.removeClass("ruleIdcss_0").addClass("ruleIdcss_" + ruleID).addClass("hasRuleID");
                _attributes.each(function (index) {
                    let _item = $(this);
                    let _attrID = $("#SelectAttribute_" + _item.attr("Id") + " option:selected").val();
                    let _operatorID = $("#SelectOperator_" + _item.attr("Id") + " option:selected").val();
                    let _controlValue = "";
                    let _controlValueId = 0;
                    let UIcontrolID = 2;
                    if (_attrID == 2 || _attrID == 3 || _attrID == 1) { // Transaction Date   // Transaction  Amount // BIN
                        _controlValue = $("#inputValueAttribute_" + _item.attr("Id")).val();
                    } else { // ControlValues
                        UIcontrolID = 1;
                        _controlValueId = $("#SelectValueControl_" + _item.attr("Id") + " option:selected").val();
                    }
                    if (_operatorID == 5) {
                        _controlValue = "";
                    }
                    var _Id = _promiseSaveAttributesByRuleID(index + 1, _attrID, _operatorID, ruleID, _controlValue, _controlValueId, UIcontrolID); // will get JsonData to apply
                    _Id.then((ID) => {
                        _item.addClass("ruleDetail_" + ID);
                        _item.attr("ps-detailid", ID);
                        UpdateSubscribeButton();
                        ValidateIsBlank(_item, _operatorID, _attrID);
                    });
                });
            });
        }).catch((msjs) => {
            alert(msjs);
        });
    }
}

function ValidateIsBlank(_item, _operatorID, _attrID) {
    if (_operatorID == 5 && (_attrID == 2 || _attrID == 3 || _attrID == 1)) {
        $("#inputValueAttribute_" + _item.attr("Id")).val("");
    }
}

function UpdateBehaviorTable(tableId) {
    $("#firstbuttonAdd_" + tableId).after(' <a   class="btn btn-outline-warning btn-sm" id="firstbuttonEdit_' + tableId + '" onclick="EditRuleAttributes(\'' + tableId + '\')"> <i class="fa fa-pencil-square-o fa-2x" aria-hidde="true"></i></a> ');
    $("#TableRuleID" + tableId + " select").prop("disabled", true);
    $("#TableRuleID" + tableId + "  input").prop("disabled", true);
    ToggleButtonsAttributes(tableId, false);
}


function EditRuleAttributes(tableID) {

    $("#TableRuleID" + tableID + "  select").prop("disabled", false);
    $("#TableRuleID" + tableID + "  input").prop("disabled", false);

    ToggleButtonsAttributes(tableID, true);
}
function SetSelectOptionsAttribute(tableRuleID) {
    _promiseSelectAttribute(tableRuleID).then(function (Options) {
        $("#" + tableRuleID).find("tr:last td:first").append(Options);
    });
}
function SetOperatorOptionsByAttribute(attributeID, tableRuleID) {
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
    let _tables = Number($(".rulecss").length);
    let _tablesDes = Number($(".desactiveTable").length);
    let _tablesReal = (_tables - _tablesDes);
    var z = confirm("Are you sure you want to delete this Rule?");
    if (z == true) {
        var _tableDeleted = true;
        if ($(".hasRuleID").not(".desactiveTable").length == 1 && $(".hasRuleID").not(".desactiveTable").prop("id") == tableID) {
            _tableDeleted = false;
            alert("You must have at leat 1 rule added.");
        } else if (_tablesReal <= 3) {
            let _countTableId = 0;
            if (_tablesReal == 2) {
                $(".rulecss ").each(function () {
                    var _table = $(this);
                    if (!_table.hasClass("desactiveTable")) {

                        if (_table.hasClass("hasRuleID")) {
                            _countTableId++;
                        }
                    }
                });
                if (_countTableId == 1) {
                    if ($("#" + tableID).hasClass("hasRuleID")) {
                        _tableDeleted = false;
                        alert("You must have at leat 1 rule added.");
                    } else {
                        $(".btnDeletecss").hide();
                    }
                } else {
                    $(".btnDeletecss").hide();
                }

            } else {
                $(".rulecss ").each(function () {
                    var _table = $(this);
                    if (!_table.hasClass("desactiveTable")) {
                        if (_table.hasClass("hasRuleID")) {
                            _countTableId++;
                        }

                    }
                });
                if (_countTableId == 1) {
                    if (tableID == "TableRuleID0") {
                        _tableDeleted = false;
                        alert("You must have at leat 1 rule added.");
                    }
                }
            }
            if (_tableDeleted) {
                $("#" + tableID).hide().addClass("desactiveTable");
                $("#btnAddRule").show();
            }

        }
        var _idRule = $("#" + tableID).attr("class").split(" ");
        // If we have any Id.. we delete
        if (_idRule.length > 3) {
            if ($(".hasRuleID").length > 1 && _tableDeleted) {
                _promiseDeleteRuleID(_idRule[2].split("_")[1]);
            }
        }
        var _ruleNumber = 0;
        $(".rulecss").each(function (index) {
            var _item = $(this);
            if (!_item.hasClass("desactiveTable")) {
                _ruleNumber++;
                _item.attr("ps-rulenumber", _ruleNumber);
                _item.find("tr:first td:first").text("Rule #" + _ruleNumber);
            }
        });

        UpdateSubscribeButton();
    }


}
function AddButtonsAttributes(tableID, trID, isEditable) {

    let _attributePosotion = $("#TableRuleID" + tableID + " .tableAttribute").length;
    let _id = "tableAttributes_" + tableID + "_" + (Number(_attributePosotion) + 1);

    var _operations =
        '<tr id="trTable_' + _id + '" class="tableAttribute">								' +
        '	<td colspan="12">                                                           ' +
        '		<table id="' + _id + '"  class="table">                                          ' +
        '			<tr class="table-primary">                                      ' +
        '				<th colspan="3" style="width: 200px">Attribute</th>             ' +
        '				<th colspan="3" style="width: 100px">Operator</th>              ' +
        '				<th colspan="3" style="width: 200px">Value</th>                 ' +
        '			</tr>                                                               ' +
        '			<tr>                                                                ' +
        '				<td colspan="3" style="width: 200px">                           ' +
        '				</td>                                                           ' +
        '				<td id="tdOperator_' + _id + '" colspan="3" style="width: 100px"> ' +
        '					<select class="form-select form-select-sm mb-2">                                                    ' +
        '					<option value="0" selected disabled>Select Operator</option>' +
        '					</select>                                                   ' +
        '				</td>                                                           ' +
        '				<td id="tdValue_' + _id + '" colspan="3" style="width: 200px">   ' +
        '					<input type="text" class="form-control form-control-sm"/>                                       ' +
        '					<select hidden>                                             ' +
        '					<option value="0" selected disabled>Select value</option>   ' +
        '					</select>                                                   ' +
        '				</td>                                                           ' +
        '			</tr>																' +
        '		</table>																' +
        '	</td>																		' +
        '</tr>																			';
    $("#TableRuleID" + tableID + " tr:last").before(_operations);
    SetSelectOptionsAttribute(_id);
    let _attributes = $("#TableRuleID" + tableID + " .tableAttribute").length;

    ToggleButtonsAttributes(tableID, isEditable);
}
function DeleteButtonsAttributes(tableID, trID) {
    let _attributes = $("#TableRuleID" + tableID + " .tableAttribute").length;
    // Delete Attribute on DB
    var _idRuleDetail = $("#TableRuleID" + tableID + "  .tableAttribute:last table").attr("class").split(" ");

    if (_idRuleDetail.length > 1) {
        _DeleteProductRuleDetail(_idRuleDetail[1]);
    }
    if (_attributes > 1) {
        $("#TableRuleID" + tableID + " .tableAttribute:last").remove();
    }
    ToggleButtonsAttributes(tableID, true)
}
function AddButtonAttribute(tableID, trID) {
    let _buttonsAttribute =
        '<tr id="trbutton_' + trID + '"> ' +
        '    <td colspan="3"></td>' +
        '    <td colspan="5"></td>' +
        '    <td colspan="3" style="text-align: end;">' +
        ' <a   class="btn btn-outline-success btn-sm" id="firstbuttonAdd_' + tableID + '" onclick="AddButtonsAttributes(\'' + tableID + '\',\'' + trID + '\', true)"> <i class="fa fa-plus fa-2x " aria-hidde="true"></i> </a> ' +
        ' <a  class="btn btn-outline-danger btn-sm" id="firstbuttonDelete_' + tableID + '" onclick="DeleteButtonsAttributes(\'' + tableID + '\',\'' + trID + '\')"><i class="fa fa-trash-o fa-2x " aria-hidde="true"></i> </a></td >    ' +
        '</tr>';
    $("#trTable_" + trID).after(_buttonsAttribute);
    $("#firstbuttonAdd_" + tableID).after(' <a   class="btn btn-outline-primary btn-sm" id="firstbuttonSave_' + tableID + '" onclick="SaveRuleAttributes(\'' + tableID + '\')"> <i class="fa fa-save  fa-2x" aria-hidde="true"></i></a> ');
    ToggleButtonsAttributes(tableID, true);
}
function UpdateSubscribeButton() {
    let _cssNumer = Number($(".rulecss").length);
    let _tablesDesactive = Number($(".desactiveTable").length);
    if ((_cssNumer - _tablesDesactive) > 0) {
        if (Number($(".hasRuleID").length) > 0) {
            $("#ContentPlaceHolder1_wucProductSubscription1_TabControl_tmpl3_rdrGrid_ManageSubscription_0").prop("disabled", false);
        }
    } else {
        $("#ContentPlaceHolder1_wucProductSubscription1_TabControl_tmpl3_rdrGrid_ManageSubscription_0").prop("disabled", true);
        if ($("#ruletxtMsg").length == 0) {
            $("#ContentPlaceHolder1_wucProductSubscription1_TabControl_tmpl3_rdrGrid_ManageSubscription_0").after("<br><i id='ruletxtMsg'>At least 1 Rule must be created in order to subscribe.<i/>");
        }

    }
    UnlockSubmit();
}
function AddRule() {
    var _table = $("#tableDemo").clone();
    let _cssNumer = Number($(".rulecss").length);
    let _numTables = _cssNumer + 1;
    let _tablesDesactive = Number($(".desactiveTable").length);
    let _ruleNumber = _numTables - _tablesDesactive;

    _table.attr("ps-rulenumber", _ruleNumber);
    _table.attr("Id", "TableRuleID" + _cssNumer).addClass("rulecss").removeAttr("hidden").find("tr:first td:first").html("<b>Rule #" + (_numTables - _tablesDesactive) + "</b>");
    _table.find("tr:last td:last").append('<a  class="btn btn-outline-danger btn-sm btnDeletecss" onclick="DeleteRule(\'TableRuleID' + _cssNumer + '\')"> <i class="fa fa-times fa-2x " aria-hidde="true"></i> </a>');

    if ((_ruleNumber) < 3) {
        $("#btnAddRule").show();
    } else {
        $("#btnAddRule").hide();
    }

    if ((_ruleNumber) <= 3) {
        if (_numTables == 1) {
            $("#tableDemo").after(_table);
            _table.find("tr:last td:last a").hide();
        } else {
            $(".rulecss").last().after(_table);
            $(".btnDeletecss").show();
        }
        $(".rulecss").show();
        $(".desactiveTable").hide();
        addRuleOperations(1, _cssNumer);
        UpdateSubscribeButton();
        return "TableRuleID" + _cssNumer;
    }
}
function addRuleOperations(ruleID, tableID) {
    var _id = "tableAttributes_" + tableID + "_" + ruleID;
    var attributetext;
    if (tableID == 0) {
        attributetext = '				<th colspan="3" style="width: 200px">Attribute</th>             ' +
            '<div class="hoverChange">Default/Recommended Rule: A potential starting rule for enrollment has been populated below. You may change the rules desired for enrollment at your discretion. Please note that a minimum of one rule with a rule name must be selected in order to complete your enrollment request.</div>';
    }
    else {
        attributetext = '				<th colspan="3" style="width: 200px">Attribute</th>             ';
    }

    var _operations =
        '<tr id="trTable_' + _id + '" class="tableAttribute">								' +
        '	<td colspan="12">                                                           ' +
        '		<table id="' + _id + '"  class="table">                                          ' +
        '			<tr class="table-primary">                                      ' +
        attributetext +
        '				<th colspan="3" style="width: 100px">Operator</th>              ' +
        '				<th colspan="3" style="width: 200px">Value</th>                 ' +
        '			</tr>                                                               ' +
        '			<tr>                                                                ' +
        '				<td colspan="3" style="width: 200px">                           ' +
        '				</td>                                                           ' +
        '				<td id="tdOperator_' + _id + '" colspan="3" style="width: 100px"> ' +
        '					<select class="form-select form-select-sm mb-2">                                                    ' +
        '					<option value="0" selected disabled>Select Operator</option>' +
        '					</select>                                                   ' +
        '				</td>                                                           ' +
        '				<td id="tdValue_' + _id + '" colspan="3" style="width: 200px">   ' +
        '					<input type="text" class="form-control form-control-sm"/>                                       ' +
        '					<select hidden>                                             ' +
        '					<option value="0" selected disabled>Select value</option>   ' +
        '					</select>                                                   ' +
        '				</td>                                                           ' +
        '			</tr>																' +
        '		</table>																' +
        '	</td>																		' +
        '</tr>																			';


    $("#TableRuleID" + tableID + " tr:last").after(_operations);

    SetSelectOptionsAttribute(_id);
    AddButtonAttribute(tableID, _id);
}

function Unlock() {
    $("#ctl00_ContentPlaceHolder1_wucProductSubscription1_AgreementBox").removeAttr("disabled");
}

function UnlockSubmit() {
    if ($(".hasRuleID").not(".desactiveTable").length >= 1) {
        $("[ps-name='btnSubmit']").removeAttr("disabled");
    } else {
        $("[ps-name='btnSubmit']").attr('disabled', true);
    }
}

function ToggleButtonsAttributes(tableID, isEditable) {
    let _attributes = $("#TableRuleID" + tableID + " .tableAttribute").length;

    if (!isEditable) {
        $("#firstbuttonDelete_" + tableID).hide();
        $("#firstbuttonAdd_" + tableID).hide();
        $("#firstbuttonSave_" + tableID).hide();
        $("#firstbuttonEdit_" + tableID).show();
        return;
    }

    $("#firstbuttonSave_" + tableID).show();
    $("#firstbuttonEdit_" + tableID).hide();

    if (_attributes <= 1) {
        $("#firstbuttonDelete_" + tableID).hide();
    } else {
        $("#firstbuttonDelete_" + tableID).show();
    }

    if (_attributes < 7) {
        $("#firstbuttonAdd_" + tableID).show();
    } else {
        $("#firstbuttonAdd_" + tableID).hide();
    }
}