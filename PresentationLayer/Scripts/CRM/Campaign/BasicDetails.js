var stakeholders = null;
$(document).ready(function () {
    $("#Campaign_Type").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "70%"
    });
    $("#Wave").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });
    $("#Campaign_Brand").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });
    $("#Project_Owner").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose"//,
        //width: "50%"
    })
    $("#Stakeholder").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose"//,
        //width: "50%"
    })
    $("#Campaign_Recurrence_Type").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "40%"
    });
    $("#ddlYearly_Yearly_CalendarMonth").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Month",
        width: "15%"
    });
    $("#Sample_Selection").chosen({
        inherit_select_classes: false,
        placeholder_text_single: "Choose",
        width: "80%",
    });
    if ($("#Campaign_Type").val() != "") { $("#Campaign_Type").prop('disabled', true).trigger("chosen:updated"); }
    if (parseInt($("#hdnCampaignID").val()) != 0) { $("#Sample_Selection").prop('disabled', true).trigger("chosen:updated"); }

    $.validator.setDefaults({ ignore: ":hidden:not(select)" });

    jQuery.validator.addMethod("greaterThanToday", function (value, element) {
        if (CheckUrlSubstring('EditBasicDetails') == null) {
            var today = getDateValue(new Date());
            return (value >= today);
        }
        return true;
    });
    jQuery.validator.addMethod("greaterThanStartDate", function (value, element) {
        var startDate = $("#Start_Date").val();
        return (value > startDate);
    });

    /* Multiple Email validation with semicolon*/
    jQuery.validator.addMethod("ValidateMultipleEmails", function (value, element) {
        var rexp = /^(([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5}){1,25})+([;.](([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5}){1,25})+)*$/;
        return rexp.test(value);
    });

    $("#formCampaignBasicDetail").validate({
        rules: {
            Campaign_Name: { required: true },
            Campaign_Type: {
                required: true,
            },
            Campaign_Brand: {
                required: true,
            },
            //Wave: {
            //    required: true,
            //},
            Start_Date: {
                required: true,
                greaterThanToday: true
            },
            Sample_Selection: { required: true },
            Project_Owner: {
                required: true
            },
            Stakeholder: {
                //ValidateMultipleEmails: true
                required: true
            },
            ExpiryDate: {
                required: true,
                greaterThanStartDate: true
            },
            chosen: "required"
        },
        messages: {
            Campaign_Name: "Please enter a valid Campaign Name",
            Campaign_Type: "Please select a valid Campaign Type",
            Campaign_Brand: "Please select a valid Campaign Brand",
            Campaign_Recurrence_Type: "Please select a valid Recurrence Type",
            //Wave: "Please select a valid Waves",
            Start_Date: "Please enter a valid Start Date",
            Sample_Selection: "Please select a valid Sample Selection",
            Project_Owner: "Please select a Project Owner",
            Stakeholder: "Please select at least one stakeholder",
            ExpiryDate: "Please enter a valid Expiry Date",
        }
    });

    $('#Campaign_Recurrence_Type').on('change', function (evt, params) {
        manageRecurrenceConfig(evt, params);
    });

    $('#Stakeholder').on('change', function (evt, params) {
        stakeholders = $("#Stakeholder option:selected").map(function () {
            return $(this).val();
        });
    });

    if (CheckUrlSubstring('EditBasicDetails') != null && getUrlParameter("campaignID")) {
        $('#Campaign_Brand').val($("#hdnCampaign_Brand").val()).trigger("chosen:updated");
        $('#Campaign_Recurrence_Type').trigger("chosen:updated");
        var recurrenceType = $('#Campaign_Recurrence_Type').val();
        var recurrencePattern = $('#Campaign_Recurrence_Pattern').val();
        if (['CRT003', 'CRT004', 'CRT005'].indexOf(recurrenceType) > -1) {
            var splitValuesArray = recurrencePattern.split('|')
            if (recurrenceType === 'CRT003') {
                var recurrentWeekly_val = splitValuesArray[0].split(':')[1];
                $("#txtMonthly_Week").val(recurrentWeekly_val);
                var i = 1;
                for (; i < splitValuesArray.length; i++) {
                    var recurrentWeekly_weekday_whole = splitValuesArray[i];
                    var recurrentWeekly_weekday_dayPart = recurrentWeekly_weekday_whole.split(':')[0];
                    var recurrentWeekly_weekday_checkedPart = recurrentWeekly_weekday_whole.split(':')[1];
                    switch (recurrentWeekly_weekday_dayPart) {
                        case "Sunday":
                            $("#chkSunday").prop('checked', true);
                            break;
                        case "Monday":
                            $("#chkMonday").prop('checked', true);
                            break;
                        case "Tuesday":
                            $("#chkTuesday").prop('checked', true);
                            break;
                        case "Wednesday":
                            $("#chkWednesday").prop('checked', true);
                            break;
                        case "Thursday":
                            $("#chkThursday").prop('checked', true);
                            break;
                        case "Friday":
                            $("#chkFriday").prop('checked', true);
                            break;
                        case "Saturday":
                            $("#chkSaturday").prop('checked', true);
                            break;
                    }
                }
            }
            else if (recurrenceType === 'CRT004') {
                var recurrentMonthly_day_val = splitValuesArray[0].split(':')[1];
                var recurrentMonthly_month_val = splitValuesArray[1].split(':')[1];
                $("#txtMonthly_Monthly_Day").val(recurrentMonthly_day_val);
                $("#txtMonthly_Monthly_Month").val(recurrentMonthly_month_val);
            }
            else if (recurrenceType === 'CRT005') {
                var recurrentYearly_year_val = splitValuesArray[0].split(':')[1];
                var recurrentYearly_calendarMonth_val = splitValuesArray[1].split(':')[1];
                var recurrentYearly_day_val = splitValuesArray[2].split(':')[1];
                $("#txtYearly_Yearly_Year").val(recurrentYearly_year_val);
                $("#ddlYearly_Yearly_CalendarMonth").val(recurrentYearly_calendarMonth_val).trigger('chosen:updated');
                $("#txtYearly_Yearly_MonthDay").val(recurrentYearly_day_val);
            }

            //$('#Campaign_Recurrence_Type').val(recurrenceType).trigger("chosen:updated");
            manageRecurrenceConfig(null, null);
        }

        $('#Project_Owner').val($("#hdnProject_Owner").val()).trigger("chosen:updated");
        $('#Stakeholder').val($("#hdnStakeholder").val().split(',')).trigger("chosen:updated");
    }

    $("#formCampaignBasicDetail").submit(function (event) {
        event.preventDefault();
    });

    $("#btnNext").click(function () {
        submitButtonClick();
    });

    function getData() {
        var recurrenceType = $("#Campaign_Recurrence_Type").val();
        var recurrencePattern = '';
        if (recurrenceType === 'CRT002') {
            recurrencePattern = 'Daily';
        } else if (recurrenceType === 'CRT003') {
            var recurrenceEveryWeek = $("#txtMonthly_Week").val();
            var recurrenceEverySunday = $("#chkSunday").is(":checked");
            var recurrenceEveryMonday = $("#chkMonday").is(":checked");
            var recurrenceEveryTuesday = $("#chkTuesday").is(":checked");
            var recurrenceEveryWednesday = $("#chkWednesday").is(":checked");
            var recurrenceEveryThursday = $("#chkThursday").is(":checked");
            var recurrenceEveryFriday = $("#chkFriday").is(":checked");
            var recurrenceEverySaturday = $("#chkSaturday").is(":checked");
            recurrencePattern = 'Weekly:' + recurrenceEveryWeek;
            if (recurrenceEverySunday)
                recurrencePattern += "|Sunday:1";
            if (recurrenceEveryMonday)
                recurrencePattern += "|Monday:1";
            if (recurrenceEveryTuesday)
                recurrencePattern += "|Tuesday:1";
            if (recurrenceEveryWednesday)
                recurrencePattern += "|Wednesday:1";
            if (recurrenceEveryThursday)
                recurrencePattern += "|Thursday:1";
            if (recurrenceEveryFriday)
                recurrencePattern += "|Friday:1";
            if (recurrenceEverySaturday)
                recurrencePattern += "|Saturday:1";
        } else if (recurrenceType === 'CRT004') {
            var recurrenceMonthly_Day = $("#txtMonthly_Monthly_Day").val();
            var recurrenceMonthly_Month = $("#txtMonthly_Monthly_Month").val();
            recurrencePattern = 'Day:' + recurrenceMonthly_Day + '|Month:' + recurrenceMonthly_Month;
        } else if (recurrenceType === 'CRT005') {
            var recurrenceYearly_Year = $("#txtYearly_Yearly_Year").val();
            var recurrenceYearly_Month = $("#ddlYearly_Yearly_CalendarMonth").val();
            var recurrenceYearly_Day = $("#txtYearly_Yearly_MonthDay").val();
            recurrencePattern = 'Year:' + recurrenceYearly_Year + '|CalendarMonth:' + recurrenceYearly_Month + '|Day:' + recurrenceYearly_Day;
        }

        var model = {
            Campaign_ID: $("#hdnCampaignID").val(),
            Campaign_Name: $("#Campaign_Name").val(),
            Campaign_Type: $("#Campaign_Type").val(),
            Campaign_Brand: $("#Campaign_Brand").val(),
            Campaign_Recurrence_Type: recurrenceType,
            Campaign_Recurrence_Pattern: recurrencePattern,
            Wave: '0',
            Start_Date: $("#Start_Date").val(),
            Project_Owner: $("#Project_Owner").val(),
            Stakeholder: stakeholders === null ? $("#hdnStakeholder").val() : stakeholders.get().toString(), //$("#Stakeholder").val(),
            Sample_Selection: $("#Sample_Selection").val(),
            ExpiryDate: $("#ExpiryDate").val()
        };

        return model;
    }

    function submitButtonClick() {
        if ($("#formCampaignBasicDetail").valid()) {
            var model = getData();
            var campaignId = parseInt($("#hdnCampaignID").val());

            $.ajax({
                contentType: 'application/json; charset=utf-8',
                type: 'POST',
                url: '/Campaign/Save',
                data: JSON.stringify(model),
                //dataType: 'json',
                success: function (response, textStatus, jqXHR) {

                    // console.log(response);
                    campaignId = response.campaignId;
                    //console.log(response);
                    //status =
                },
                failure: function (jqXHR, textStatus, errorThrown) {
                    //isDone = false;
                    //message = response.status + ". " + response.description;
                },
                error: function (jqXHR, textStatus, errorThrown) {

                },
                complete: function () {
                    if (CheckUrlSubstring('EditBasicDetails') != null && model.Sample_Selection == "SS002") {
                        window.location.href = `/Campaign/CustomerList?campaignID=${campaignId}&campaignType=${model.Campaign_Type}`;
                    }
                    else {

                        if (CheckUrlSubstring('EditBasicDetails') == null)
                            window.location.href = `/Campaign/FilterCriteria?campaignID=${campaignId}&type=1&campaignType=${model.Campaign_Type}`;
                        else
                            window.location.href = `/Campaign/FilterCriteria?campaignID=${campaignId}&type=2&campaignType=${model.Campaign_Type}`;
                    }
                    //console.log(model);
                    //if (status == "Update Success")
                    //    window.location.href = `/Campaign/CustomerList?campaignID=${campaignId}`;
                    //else

                    //}
                }
            })
        }
    }

    $("#emailpreview").click(function () {
        /*
        var winHtml = `
    <!DOCTYPE html>
    <html>
    <head>
    <title>Email Preview- Template 1</title>
    </head>
    <body>
    To: test@test.com</br>
    Cc:</br>
    Subject: This is subject of an email</br></br>
    
    Hello Enduser,</br></br>
    
    This is an test email preview. I hope you are doing well.</br></br></br>
    
    
    Regards,</br>
    XYZ Co.
    
    </body>`;
    
        var winUrl = URL.createObjectURL(new Blob([winHtml], { type: "text/html" }));
       
        */

        //var winUrl = window.location.origin+"/Template/EmailTemplate.html";
        //        window.open(winUrl, "win", `width=800,height=400,screenY=100,screenX=100`);



        var campaign_Type = $("#Campaign_Type").val();
        if (campaign_Type == '') {
            alert('please select campaign type'); return;
        }

        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'GET',
            url: '/Campaign/GetEmailTemplate',
            data: { campaignType: campaign_Type },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                if (response != '') {

                    var winUrl = URL.createObjectURL(new Blob([response], { type: "text/html" }));
                    window.open(winUrl, "win", `width=800,height=400,screenY=100,screenX=100`);
                }
            },
            failure: function (jqXHR, textStatus, errorThrown) {
                //isDone = false;
                //message = response.status + ". " + response.description;
            },
            error: function (jqXHR, textStatus, errorThrown) {

            },
            complete: function () { }
        })


    });
});

function manageRecurrenceConfig(evt, params) {
    // getStateInfo();
    var recurrenceType = $('#Campaign_Recurrence_Type').val();
    $("#divRecurrenceWeekly").hide();
    $("#divRecurrenceMonthly").hide();
    $("#divRecurrenceYearly").hide();
    if (recurrenceType === 'CRT003') {
        $("#divRecurrenceWeekly").show();
    } else if (recurrenceType === 'CRT004') {
        $("#divRecurrenceMonthly").show();
    } else if (recurrenceType === 'CRT005') {
        $("#divRecurrenceYearly").show();
    }
}

function navigateBackToCampaignList() {
    window.location.href = "/Campaign/Search?recordType=CT001";
}