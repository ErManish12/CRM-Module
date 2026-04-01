$(document).ready(function () {
    $("#formScheduledCallback_Add").validate({
        rules: {
            Callback_Date: {
                required: true
            },
            Callback_Time: {
                required: true
            },
            //Completion_Time: {
            //    required: true
            //},
            CallBackNumber: {
                required: true,
                minlength: 10,
                maxlength: 10
            },
        },
        messages: {
            Callback_Date: "Please enter a valid Callback Date.",
            Callback_Time: "Please enter a valid Callback Time.",
            //Completion_Time: "Please enter a valid Completion Time.",
            CallBackNumber: "Please enter a valid Callback Number.",
        }
    });

    $("#formScheduledCallback_Add").submit(function (event) {
        event.preventDefault();
    });

    $("#Dispostion_ID").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });

    $("#ReminderType").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });

    $("#Active").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });

    $("#SendReminder").on("change", function () {
        if (this.checked)
            $("#ReminderType").prop("disabled", false).trigger("chosen:updated");
        else
            $("#ReminderType").prop("disabled", true).trigger("chosen:updated");
    })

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

    //var interactionId = getUrlParameter('callbackId');
    //if (interactionId !== false) {
    //    $("#liOpenCallback").attr('class', 'list-group-item list-group-item-primary');
    //}
    //else {
    //    $("#liCreateCallback").attr('class', 'list-group-item list-group-item-primary');
    //}

    $("#btnReset").click(function () {
        //$("#formCustDetail_Manage").trigger("reset");
        $("#formScheduledCallback_Add")[0].reset();
        $("#formScheduledCallback_Add")[0].reset();
        $("#formScheduledCallback_Add")[0].reset();
    })

    var callbackId = getUrlParameter('callbackId');

    if ($("#SendReminder").is(":checked"))
        $("#ReminderType").prop("disabled", false).trigger("chosen:updated");
    else
        $("#ReminderType").prop("disabled", true).trigger("chosen:updated");

    if (callbackId) {
        var reminderType = $("#hdnReminderType").val();
        $("#ReminderType").val(reminderType).trigger("chosen:updated");
    }

    var startFromSeaarch = getUrlParameter('module');
    var mode = getUrlParameter('mode');
    if (mode === false || (mode !== false && mode !== "Edit")) {
        if (startFromSeaarch) {
            $("#liCallback").prevAll().attr('class', 'list-group-item list-group-item-secondary');
            $("#liCustomer").attr("style", "text-decoration: line-through")
            $("#liLead").attr("style", "text-decoration: line-through")
            $("#liInteraction").attr("style", "text-decoration: line-through")
            $("#liCallback").attr('class', 'list-group-item list-group-item-warning');
            $("#liCallback").nextAll().attr('class', 'list-group-item list-group-item-secondary');
        }
        else {
            $("#liCallback").prevAll().attr('class', 'list-group-item list-group-item-success');
            $("#liCallback").attr('class', 'list-group-item list-group-item-warning');
            $("#liCallback").nextAll().attr('class', 'list-group-item list-group-item-secondary');
        }
    }
    else {
        $("#liCallbackSearch").attr('class', 'list-group-item list-group-item-warning');
        $("#liCallbackSearch").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liCallbackSearch").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
});

function submitButtonClick(mode) {
    if ($("#formScheduledCallback_Add").valid()) {
        var model = getDataForScheduledCallback();
        var isDone = false;
        var message = '';
        var route = '';
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'POST',
            url: '/ScheduledCallbacks/Save',
            data: JSON.stringify(model),
            //dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                if (response.rowCount >= 0) {
                    isDone = true;
                    route = '/Login/Index';
                    message = response.status + ". You will now be redirected to the landing page";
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
                if (isDone) {
                    if (route !== "") {
                        window.location.href = route;
                    }
                }
                //return false;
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

function getDataForScheduledCallback() {
    var scheduledCallbackID = $("#ScheduledCallback_ID").val();
    var brandID = $("#BrandID").val();
    var appointmentTypeID = $("#AppointmentTypeID").val();
    var appointmentDate = $("#Appointment_Date").val();
    var callbackDate = $("#Callback_Date").val();
    var callbackText = $("#Callback_Text").val();
    var callbackTime = $("#Callback_Time").val();
    var sendReminder = $("#SendReminder").val();
    var reminderType = $("#ReminderType").val();
    //var appointmentTimeOption = $("#AppointmentTimeOption").val();
    //var custLeadID = $("#CustLead_ID").val();
    //var callInteractionID = $("#CallInteraction_ID").val();
    var priority = $("#Priority").val();
    var agentType = $("#AgentType").val();
    var completionTime = $("#Completion_Time").val();
    var completionAgent = $("#Completion_Agent").val();
    var active = $("#Active").val();
    var appointmentTime2 = $("#AppointmentTime2").val();
    var category = $("#Category").val();
    /* var agentMasterID = $("#AgentMaster_ID").val();*/
    var callBackNumber = $("#CallBackNumber").val();
    var dispostionID = $("#Dispostion_ID").val();

    var model = {
        ScheduledCallback_ID: scheduledCallbackID,
        BrandID: brandID,
        AppointmentTypeID: appointmentTypeID,
        Appointment_Date: appointmentDate,
        Callback_Date: callbackDate,
        Callback_Text: callbackText,
        Callback_Time: callbackTime,
        SendReminder: sendReminder,
        ReminderType: reminderType,
        //AppointmentTimeOption: appointmentTimeOption,
        //CustLead_ID: custLeadID,
        //CallInteraction_ID: callInteractionID,
        Priority: priority,
        AgentType: agentType,
        Completion_Time: completionTime,
        Completion_Agent: completionAgent,
        Active: active,
        AppointmentTime2: appointmentTime2,
        Category: category,
        /*  AgentMaster_ID: agentMasterID,*/
        CallBackNumber: callBackNumber,
        Dispostion_ID: dispostionID

    }

    return model;
}

function navigateBackToSearch() {
    var queryParams = '';
    var sentFromLanding = getUrlParameter('sentFromLanding')
    if (sentFromLanding !== false)
        queryParams = "sentFromLanding=" + sentFromLanding;
    var module = getUrlParameter('module')
    if (module !== false) {
        if (queryParams !== '')
            queryParams += '&'

        queryParams += "module=" + module;
    }
    var mode = getUrlParameter('mode');
    if (mode !== false) {
        if (queryParams !== '')
            queryParams += '&'

        queryParams += "mode=" + mode;
    }

    var urlToNavigateTo = '/ScheduledCallbacks/Search' + (queryParams !== '' ? '?' + queryParams : '');
    if ('referrer' in document)
        window.location = document.referrer;
    //window.location.href = urlToNavigateTo;
}

