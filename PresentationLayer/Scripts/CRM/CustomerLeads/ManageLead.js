$(document).ready(function () {
    $("#formCustLead_Manage").validate({
        rules: {
            CustDetail_ID: {
                required: true
            },
            CreatedDate: {
                required: true
            },
            CaseStatusCode: {
                required: true
            },
            Source_TFN: {
                required: true
            }
        },
        messages: {
            CustDetail_ID: "Please enter a Customer.",
            CreatedDate: "Please enter Created Date.",
            CaseStatusCode: "Please enter a valid status.",
            Source_TFN: "Please enter a valid Campaign."
        },
        ignore: [] //this will allow validation to act on chosen dropdowns as well
    });

    $("#formCustLead_Manage").submit(function (event) {
        event.preventDefault();
    });

    $("#CaseStatusCode").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });

    $("#EnrolledMedicareAB").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });

    $("#Source_TFN").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "90%"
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

    var custLeadId = getUrlParameter('custLeadId');
    if (custLeadId !== false) {
        var model = [];
        $.ajax({
            type: 'POST',
            url: '/CustomerLeads/GetOne',
            data: { 'custLeadId': custLeadId },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                model = $.parseJSON(response.data);
            },
            failure: function (jqXHR, textStatus, errorThrown) {
            },
            error: function (jqXHR, textStatus, errorThrown) {
            },
            complete: function () {
                var strCreatedDate = getDateValue(model.CreatedDate);
                if (strCreatedDate !== "") {
                    $("#CreatedDate").val(strCreatedDate);
                }
                var strLastUpdate = getDateValue(model.LastUpdate);
                if (strLastUpdate !== "") {
                    $("#LastUpdate").val(strLastUpdate);
                }
                var strMedicareCVG6MTdate = getDateValue(model.MedicareCVG6MT_Date);
                if (strMedicareCVG6MTdate !== "") {
                    $("#MedicareCVG6MT_Date").val(strMedicareCVG6MTdate);
                }

                $("#Source_TFN").val(model.Source_TFN);
                $("#Source_TFN").trigger("chosen:updated");

                $("#CaseStatusCode").val(model.CaseStatusCode);
                $("#CaseStatusCode").trigger("chosen:updated");

                //    $("#liCreateLead").attr('style', 'text-decoration: line-through');
                //    $("#liOpenLead").attr('class', 'list-group-item list-group-item-primary');
            }
        })
    }
    else {
        $("#CaseStatusCode").val("OC001");
        $("#CaseStatusCode").trigger("chosen:updated");
        var todayDate = new Date();
        //var createdDate = $("#CreatedDate").val();
        $("#CreatedDate").val(getDateValue(todayDate));
        //$("#liCreateLead").attr('class', 'list-group-item list-group-item-primary');
    }

    //$("#btnSubmit").click(function () {
    //    if ($("#formCustLead_Manage").valid()) {
    //        var model = getData();
    //        var isDone = false;
    //        var message = '';
    //        $.ajax({
    //            contentType: 'application/json; charset=utf-8',
    //            type: 'POST',
    //            url: '/CustomerLeads/Save',
    //            data: JSON.stringify(model),
    //            //dataType: 'json',
    //            success: function (response, textStatus, jqXHR) {
    //                isDone = true;
    //                if (response.rowCount >= 0) {
    //                    message = response.description;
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
    //                //return false;
    //            }
    //        })
    //    }
    //})

    $("#btnReset").click(function () {
        //$("#formCustDetail_Manage").trigger("reset");
        $("#formCustLead_Manage")[0].reset();
    })

    var mode = getUrlParameter('mode');
    if (mode === false || (mode !== false && mode !== "Edit")) {
        //var startFromSearch = getUrlParameter('module');
        //if (startFromSearch) {
        //    $("#liLead").prevAll().attr('class', 'list-group-item list-group-item-success');
        //    $("#liLead").attr('class', 'list-group-item list-group-item-warning');
        //    $("#liLead").nextAll().attr('class', 'list-group-item list-group-item-secondary');
        //}
        $("#liLead").prevAll().attr('class', 'list-group-item list-group-item-success');
        $("#liLead").attr('class', 'list-group-item list-group-item-warning');
        $("#liLead").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
    else {
        $("#liLeadSearch").attr('class', 'list-group-item list-group-item-warning');
        $("#liLeadSearch").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liLeadSearch").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
});

function submitButtonClick(mode) {
    if ($("#formCustLead_Manage").valid()) {
        var model = getData();
        var isDone = false;
        var message = '';
        var newRecord = false;
        var custLeadId = '';
        //var callInteractionId = '';
        var custDetailId = '';
        var route = "";
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'POST',
            url: '/CustomerLeads/Save',
            data: JSON.stringify(model),
            //dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                isDone = true;
                if (response.rowCount >= 0) {
                    newRecord = response.newRecord === '1';
                    custLeadId = response.custLeadId;
                    //callInteractionId = response.callInteractionId;
                    custDetailId = response.custDetailId;
                    //message = response.description;
                    message = response.status + (newRecord ? ". You will now be redirected to create a Interaction" : ". You will now be redirected back to customer search");
                    if (newRecord) {
                        route = "/CallInteractions/Add?custLeadId=" + custLeadId;
                    }
                    else {
                        route = "/CustomerDetails/Search";
                    }
                }
                else if (response.rowCount < 0) {
                    isDone = false;
                    message = response.status + ". " + response.description;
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
                //return false;
                window.location.href = route;
            }
        })
    }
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
    //var brandID = $("#BrandID").val();
    //var custDetail_ID = $("#CustDetail_ID").val();
    var sourceTFN = $("#Source_TFN").val();
    var issueType = $("#IssueType").val();
    var issueID = $("#IssueID").val();
    var subIssueID = $("#SubIssueID").val();
    var prevCaseStatusID = $("#PrevCaseStatusID").val();
    var caseStatusCode = $("#CaseStatusCode").val();
    var createdDate = $("#CreatedDate").val();
    var lastUpdate = $("#LastUpdate").val();
    var prevTier = $("#PrevTier").val();
    var notes = $("#Notes").val();
    var tier = $("#Tier").val();
    var priorityID = $("#PriorityID").val();
    var classification = $("#Classification").val();
    var urgency = $("#Urgency").val();
    var impactID = $("#ImpactID").val();
    var caseType = $("#CaseType").val();
    var ruleTicker = $("#RuleTicker").val();
    var session_ID = $("#Session_ID").val();
    var enrolledMedicareAB = $("#EnrolledMedicareAB").val();
    var medicareCVG6mt = $("#MedicareCVG6mt").val();
    var medicareCVG6MT_Date = $("#MedicareCVG6MT_Date").val();

    var model = {
        //CustDetail_ID: custDetail_ID,
        //BrandID: brandID,
        Source_TFN: sourceTFN,
        IssueType: issueType,
        IssueID: issueID,
        SubIssueID: subIssueID,
        PrevCaseStatusID: prevCaseStatusID,
        CaseStatusCode: caseStatusCode,
        CreatedDate: createdDate,
        LastUpdate: lastUpdate,
        PrevTier: prevTier,
        Notes: notes,
        Tier: tier,
        PriorityID: priorityID,
        Classification: classification,
        Urgency: urgency,
        ImpactID: impactID,
        CaseType: caseType,
        RuleTicker: ruleTicker,
        Session_ID: session_ID,
        EnrolledMedicareAB: enrolledMedicareAB,
        MedicareCVG6mt: medicareCVG6mt,
        MedicareCVG6MT_Date: medicareCVG6MT_Date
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

function navigateBackToSearch() {
    //$.ajax({
    //    type: 'POST',
    //    url: '/CustomerLeads/ClearSidebarAndNavigateBack',
    //    success: function (response, textStatus, jqXHR) {
    //        isDone = true;
    //        var mode = getUrlParameter('mode');
    //        //var isEditMode = mode !== false && mode === "Edit";
    //        var start = getUrlParameter('start');
    //        //var isStartPresent = start !== false;
    //        if (mode !== false && mode === "Edit") {
    //            if (start === "LeadSearch")
    //                route = "/CustomerLeads/Search?mode=Edit";
    //            else
    //                route = "/CustomerDetails/Search?mode=Edit";
    //        }
    //        else
    //            route = "/CustomerDetails/Search";
    //    },
    //    failure: function (jqXHR, textStatus, errorThrown) {
    //        isDone = false;
    //        //message = response.status + ". " + response.description;
    //    },
    //    error: function (jqXHR, textStatus, errorThrown) {

    //    },
    //    complete: function () {
    //        //alert(message);
    //        if (route !== "") {
    //            window.location.href = route;
    //        }
    //    }
    //})
    window.history.back();
}
