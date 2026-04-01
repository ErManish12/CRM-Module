$(document).ready(function () {
    $("#formCallInteraction_Manage").validate({
        rules: {
            IssueCode: {
                required: true
            },
            PlanName: {
                required: true
            }
            //CreatedDate: {
            //    required: true
            //},
            //CaseStatusCode: {
            //    required: true
            //}
        },
        messages: {
            IssueCode: "Please choose a Disposition.",
            PlanName: "Please choose a Plan"
            //CreatedDate: "Please enter Created Date.",
            //CaseStatusCode: "Please enter a valid status."
        },
        ignore: [] //this will allow validation to act on chosen dropdowns as well
    });

    $("#formCallInteraction_Manage").submit(function (event) {
        event.preventDefault();
    });

    $("#IssueCode").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });

    $("#PlanName").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "100%"
    });

    $('#PlanName').on('change', function (evt, params) {
        planNameChange(evt, params);
    });

    var nextButton = $("#btnNext");
    var submitButton = $("#btnSubmit");

    if (submitButton.length > 0) {
        $("#btnSubmit").click(function () {
            submitButtonClick("edit");
        });
    }
    else if (nextButton.length > 0) {
        $("#btnNext").click(function () {
            submitButtonClick("new");
        });
    }

    var mode = getUrlParameter('mode');
    if (mode === false || (mode !== false && mode !== "Edit")) {
        //var startFromSearch = getUrlParameter('module');
        //if (startFromSearch) {
        //    $("#liSearchCust").hide();
        //    $("#liCreateCust").hide();
        //    $("#liOpenCust").hide();
        //    $("#liSearchLeads").hide();
        //    $("#liCreateLead").hide();
        //    $("#liOpenLead").hide();
        //    $("#liOpenInteraction").hide();
        //    $("#liSearchCallbacks").hide();
        //    $("#liOpenCallback").hide();
        //    $("#liOpenQuote").hide();
        //}
        $("#liInteraction").prevAll().attr('class', 'list-group-item list-group-item-success');
        $("#liInteraction").attr('class', 'list-group-item list-group-item-warning');
        $("#liInteraction").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
    else {
        $("#liInteractionSearch").attr('class', 'list-group-item list-group-item-warning');
        $("#liInteractionSearch").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liInteractionSearch").nextAll().attr('class', 'list-group-item list-group-item-secondary');

        $("#btnReset").hide();
        if ($("#btnNext").length > 0)
            $("#btnNext").hide();
        else if ($("#btnSubmit").length > 0)
            $("#btnSubmit").hide();
    }

    var interactionId = getUrlParameter('callInteractionId');
    if (interactionId !== false) {
        var model = [];
        $.ajax({
            type: 'POST',
            url: '/CallInteractions/GetOne',
            data: { 'callInteractionId': interactionId },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                model = $.parseJSON(response.data);
            },
            failure: function (jqXHR, textStatus, errorThrown) {
            },
            error: function (jqXHR, textStatus, errorThrown) {
            },
            complete: function () {
                var strInteractionDate = getDateValue(model.InteractionDate);
                if (strInteractionDate !== "") {
                    $("#InteractionDate").val(strInteractionDate);
                }
                //$("#liOpenInteraction").attr('class', 'list-group-item list-group-item-primary');
                $("#PlanName").val(model.PlanId);
                $("#PlanName").trigger("chosen:updated");
                $("#PlanName").attr('disabled', true).trigger("chosen:updated");
                $("#IssueCode").attr('disabled', true).trigger("chosen:updated");
                $("#Notes").attr('disabled', true);
                $("#Notify").attr('disabled', true);
            }
        })
    }
    else {
        //$("#CaseStatusCode").val("");
        //$("#CaseStatusCode").trigger("chosen:updated");
        if ($("#PlanName").val() !== "") {
            $("#PlanName").trigger("chosen:updated");
        }

        //$("#liCreateInteraction").attr('class', 'list-group-item list-group-item-primary');
    }

    //$("#btnSubmit").click(function () {
    //    if ($("#formCallInteraction_Manage").valid()) {
    //        var model = getData();
    //        var isDone = false;
    //        var message = '';
    //        var controller = '';
    //        var actionMethod = '';
    //        var params = '';
    //        var custLeadId, callInteractionId;
    //        $.ajax({
    //            contentType: 'application/json; charset=utf-8',
    //            type: 'POST',
    //            url: '/CallInteractions/Save',
    //            data: JSON.stringify(model),
    //            //dataType: 'json',
    //            success: function (response, textStatus, jqXHR) {
    //                isDone = true;
    //                if (response.rowCount === 0) {
    //                    isDone = false;
    //                    message = response.status + ". " + response.description;
    //                }
    //                else if (response.rowCount > 0) {
    //                    message = response.status;
    //                    custLeadId = response.custLeadId;
    //                    callInteractionId = response.description;
    //                    var addOnMsg = '';
    //                    if (["D001", "D002"].indexOf(model.IssueCode) > -1) {
    //                        if (model.IssueCode === "D001") {
    //                            //set parameters for navigation to Callback Add
    //                            controller = "ScheduledCallbacks";
    //                            actionMethod = "Add";
    //                            params = 'custLeadId=' + custLeadId + '&callInteractionId=' + callInteractionId;
    //                            addOnMsg = "add a Callback";
    //                        }
    //                        else if (model.IssueCode === "D002") {
    //                            //set parameters for navigation to Quotation add
    //                            controller = "CustomerQuotations";
    //                            actionMethod = "Add";
    //                            params = 'custLeadId=' + custLeadId + '&callInteractionId=' + callInteractionId;
    //                            addOnMsg = "create a Quotation";
    //                        }
    //                        message += ". You will now be redirected to " + addOnMsg;
    //                    }
    //                }
    //                else if (response.rowCount < 0) {
    //                    isDone = false;
    //                    message = response.status + ". " + response.description;
    //                }
    //            },
    //            failure: function (jqXHR, textStatus, errorThrown) {
    //                isDone = false;
    //                message = response.status + ". " + response.description;
    //            },
    //            error: function (jqXHR, textStatus, errorThrown) {

    //            },
    //            complete: function () {
    //                alert(message);
    //                if (isDone) {
    //                    if (["D001", "D002"].indexOf(model.IssueCode) > -1) {
    //                        //do the actual navigation based on params set above
    //                        window.location.href = '/' + controller + '/' + actionMethod + '?' + params;
    //                    }
    //                    else if (model.IssueCode === "D003") {
    //                        //todo: close the lead, and mark disposition as 'not interested'. update db entries
    //                    }
    //                }
    //            }
    //        })
    //    }
    //})

    $("#btnReset").click(function () {
        //$("#formCustDetail_Manage").trigger("reset");
        $("#formCallInteraction_Manage")[0].reset();
    })

});

function planNameChange(evt, params) {
    var planId = $("#PlanName").val();
    $.ajax({
        //contentType: 'application/json; charset=utf-8',
        type: 'POST',
        url: '/CallInteractions/GetPlanDetails',
        data: { 'planID': planId },
        //dataType: 'json',
        success: function (response, textStatus, jqXHR) {
            $("#Product").val(response.product);
            $("#ContractNumber").val(response.contractNumber);
            $("#PBP_Number").val(response.pbpNumber);
            //isDone = true;
            //if (response.rowCount === 0) {
            //    isDone = false;
            //    message = response.status + ". " + response.description;
            //}
            //else if (response.rowCount > 0) {
            //    message = response.status;
            //    custLeadId = response.custLeadId;
            //    callInteractionId = response.description;
            //    var addOnMsg = '';
            //    if (["D001", "D002"].indexOf(model.IssueCode) > -1) {
            //        if (model.IssueCode === "D001") {
            //            //set parameters for navigation to Callback Add
            //            controller = "ScheduledCallbacks";
            //            actionMethod = "Add";
            //            params = 'custLeadId=' + custLeadId + '&callInteractionId=' + callInteractionId;
            //            addOnMsg = "add a Callback";
            //        }
            //        else if (model.IssueCode === "D002") {
            //            //set parameters for navigation to Quotation add
            //            controller = "CustomerQuotations";
            //            actionMethod = "Add";
            //            params = 'custLeadId=' + custLeadId + '&callInteractionId=' + callInteractionId;
            //            addOnMsg = "create a Quotation";
            //        }
            //        message += ". You will now be redirected to " + addOnMsg;
            //    }
            //}
            //else if (response.rowCount < 0) {
            //    isDone = false;
            //    message = response.status + ". " + response.description;
            //}
        },
        failure: function (jqXHR, textStatus, errorThrown) {
            //isDone = false;
            //message = response.status + ". " + response.description;
        },
        error: function (jqXHR, textStatus, errorThrown) {

        },
        complete: function () {
            //alert(message);
            //if (isDone) {
            //    if (["D001", "D002"].indexOf(model.IssueCode) > -1) {
            //        //do the actual navigation based on params set above
            //        window.location.href = '/' + controller + '/' + actionMethod + '?' + params;
            //    }
            //    else if (model.IssueCode === "D003") {
            //        //todo: close the lead, and mark disposition as 'not interested'. update db entries
            //    }
            //}
        }
    })
}

function submitButtonClick(mode) {
    if ($("#formCallInteraction_Manage").valid()) {
        var model = getData();
        var isDone = false;
        var message = '';
        var controller = '';
        var actionMethod = '';
        var params = '';
        var custLeadId, callInteractionId;
        var route = '';
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'POST',
            url: '/CallInteractions/Save',
            data: JSON.stringify(model),
            //dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                isDone = true;
                if (response.rowCount <= 0) {
                    isDone = false;
                    message = response.status + ". " + response.description;
                }
                else if (response.rowCount > 0) {
                    message = response.status;
                    custLeadId = response.custLeadId;
                    callInteractionId = response.description;
                    var addOnMsg = '';
                    if (["D001", "D002", "D003", "D004"].indexOf(model.IssueCode) > -1) {
                        if (model.IssueCode === "D001") {
                            //set parameters for navigation to Callback Add
                            controller = "ScheduledCallbacks";
                            actionMethod = "Add";
                            params = 'custLeadId=' + custLeadId + '&callInteractionId=' + callInteractionId;
                            addOnMsg = "add a Callback";
                        }
                        else if (model.IssueCode === "D002") {
                            //set parameters for navigation to Quotation add
                            controller = "CustomerQuotations";
                            actionMethod = "Add";
                            params = 'custLeadId=' + custLeadId + '&callInteractionId=' + callInteractionId;
                            addOnMsg = "create a Quotation";
                        }
                        else if (model.IssueCode === "D003") {
                            controller = "Sales";
                            actionMethod = "Add";
                            addOnMsg = "confirm and submit details for enrollment";
                        }
                        else if (model.IssueCode === "D004") {
                            controller = "Login";
                            actionMethod = "Index";
                            message += ". Thank you for updating the details";
                            addOnMsg = "landing page";
                        }
                        message += ". You will now be redirected to " + addOnMsg;
                    }
                }
            },
            failure: function (jqXHR, textStatus, errorThrown) {
                isDone = false;
                message = response.status + ". " + response.description;
            },
            error: function (jqXHR, textStatus, errorThrown) {

            },
            complete: function () {
                //alert(message);
                if (isDone) {
                    var module = getUrlParameter('module');
                    if (module) {
                        params += '&module=' + module;
                    }

                    if (["D001", "D002"].indexOf(model.IssueCode) > -1) {
                        //do the actual navigation based on params set above
                        window.location.href = '/' + controller + '/' + actionMethod + '?' + params;
                    }
                    else if (["D003", "D004"].indexOf(model.IssueCode) > -1) {
                        //close the lead, and mark disposition as 'not interested'. 
                        //todo: update db entry for cust lead
                        window.location.href = '/' + controller + '/' + actionMethod;
                    }
                }
            }
        })
    }
}

function navigateToSearch() {
    //var mode = getUrlParameter('mode');
    //var start = getUrlParameter('start');
    //var controller = "";
    //if (mode !== false && mode === "Edit") {
    //    if (start !== false) {
    //        if (start === "InteractionSearch") {
    //            controller = "CallInteractions";
    //            actionMethod = "Search";
    //            params = "mode=Edit&start=CallInteractions";
    //        }
    //        window.location.href = '/' + controller + '/' + actionMethod + '?' + params;
    //    }
    //}

    //if ('referrer' in document)
    //    window.location = document.referrer;
    window.history.back();
}

function getUrlParameter(sParam) {
    var sPageURL = window.location.search.substring(1),
        sURLVariables = sPageURL.split('&'),
        sParameterName,
        i;

    for (i = 0; i < sURLVariables.length; i++) {
        sParameterName = sURLVariables[i].split('=');
        if (sParameterName[0] === sParam) {
            return typeof sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
        }
    }

    return false;
}

function getData() {
    //var agentMaster_ID = $("#AgentMaster_ID").val();
    var agentName = $("#AgentName").val();
    var planId = $("#PlanName").val();
    var planName = ''; //$("#PlanName").text();
    var product = $("#Product").val();
    var contractNumber = $("#ContractNumber").val();
    var pbp_Number = $("#PBP_Number").val();
    var callInteraction_ID = $("#CallInteraction_ID").val();
    var caseStatusID = $("#CaseStatusID").val();
    var contactTypeID = $("#ContactTypeID").val();
    var interactionDate = $("#InteractionDate").val();
    var custLead_ID = $("#CustLead_ID").val();
    var firstName = $("#FirstName").val();
    var lastName = $("#LastName").val();
    var impactID = $("#ImpactID").val();
    var issueType = $("#IssueType").val();
    var caseStatusCode = $("#CaseStatusID").val();
    var notify = $("#Notify").val();
    var prevCaseStatusID = $("#PrevCaseStatusID").val();
    var prevIssueType = $("#PrevIssueType").val();
    var prevSubIssueID = $("#PrevSubIssueID").val();
    var prevTierID = $("#PrevTierID").val();
    var priority = $("#Priority").val();
    var subIssueID = $("#SubIssueID").val();
    var teleInteractionID = $("#TeleInteractionID").val();
    var phone = $("#Phone").val();
    var tierID = $("#TierID").val();
    var urgencyID = $("#UrgencyID").val();
    var zip = $("#Zip").val();
    var issueCode = $("#IssueCode").val();

    var model = {
        CallInteraction_ID: callInteraction_ID,
        CustLead_ID: custLead_ID,
        //AgentMaster_ID: agentMaster_ID,
        AgentName: agentName,
        PlanID: planId,
        PlanName: planName,
        Product: product,
        ContractNumber: contractNumber,
        PBP_Number: pbp_Number,
        CaseStatusID: caseStatusID,
        ContactTypeID: contactTypeID,
        InteractionDate: interactionDate,
        FirstName: firstName,
        LastName: lastName,
        ImpactID: impactID,
        IssueType: issueType,
        CaseStatusCode: caseStatusCode,
        LastName: lastName,
        Notify: notify,
        PrevCaseStatusID: prevCaseStatusID,
        PrevIssueType: prevIssueType,
        PrevSubIssueID: prevSubIssueID,
        PrevTierID: prevTierID,
        Priority: priority,
        SubIssueID: subIssueID,
        TeleInteractionID: teleInteractionID,
        Phone: phone,
        TierID: tierID,
        UrgencyID: urgencyID,
        Zip: zip,
        IssueCode: issueCode
    }

    return model;
}

function getDateValue(val) {
    var retVal = null;
    if (val !== null && val !== "") {
        var dateVal = new Date(val);
        var twoDigitMonth = dateVal.getMonth() + 1;
        twoDigitMonth = twoDigitMonth < 10 ? "0" + twoDigitMonth : twoDigitMonth;
        var twoDigitDate = dateVal.getDate();
        twoDigitDate = twoDigitDate < 10 ? "0" + twoDigitDate : twoDigitDate;
        retVal = dateVal.getFullYear() + "-" + twoDigitMonth + "-" + twoDigitDate;
    }
    else {
        retVal = "";
    }
    return retVal;
}