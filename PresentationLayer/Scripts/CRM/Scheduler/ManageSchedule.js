$(document).ready(function () {
    $("#leftSideMenu").hide();
    //$("#pageContent").attr("class", "col-md-12");

    $("#divSearchResults").hide();

    $("#SearchField1").chosen({
        placeholder_text_single: "Select record type",
        inherit_select_classes: true,
        width: "100%"
    });

    $("#formScheduler_Manage").submit(function (event) {
        event.preventDefault();
    })

    $("#btnSearch").on("click", ShowRecords);
    $("#btnReset").on("click", ResetForm);
    //showScheduledRecords();

    $("#btnSendMail").on("click", function () {
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'GET',
            url: '/Scheduler/SendMail',
            //data: JSON.stringify(model),
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                if (response.data >= 0) {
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

            }//,
            //complete: function () {
            //    //alert(message);
            //    if (isDone) {
            //        if (route !== "") {
            //            window.location.href = route;
            //        }
            //    }
            //    //return false;
            //}
        })
    })
})

function ResetForm() {
    $("#formScheduler_Manage").trigger('reset');

    $("#SearchField1").val(-1).trigger("chosen:updated");
    $("#divSearchResults").hide();

    // if customer detail grid is populated, destroy it first
    if ($.fn.DataTable.isDataTable('#tblScheduler')) {
        $('#tblScheduler').DataTable().destroy();
        $('#tblScheduler').empty();
    }

        // hide result area
        //hideResultArea();
}

function ShowRecords() {
    var recordType = $("#SearchField1").val();
    if (recordType === '' || recordType === null)
        alert('Please select record type');
    else
        showScheduledRecords(recordType);
}

function showScheduledRecords(recordType) {
    if ($.fn.DataTable.isDataTable('#tblScheduler')) {
        $('#tblScheduler').DataTable().destroy();
        $('#tblScheduler').empty();
    }

    var columns, aoColumns;
    if (recordType === 'SRT002') {
        columns = [
            { "targets": 0, "title": "Appointment On" },
            //{ "targets": 1, "title": "Campaign For" },
            //{
            //    "targets": 2, "title": "Interval"
            //},
            {
                "targets": 1, "title": "Reminder On"
            },
            {
                "targets": 2, "title": "Reminder Type"
            },
            { "targets": 3, "title": "Customer Name" },
            //{ "targets": 5, "title": "Customer Name", "align": "center" },
            { "targets": 4, "title": "Customer Phone" },
            { "targets": 5, "title": "Customer Email" },
            { "targets": 6, "title": "Agent Name" }//,
            //{ "targets": 8, "title": "Agent ID", "align": "center" },
        ];
        aoColumns = [
            { "mDataProp": "Appointment_DateTime_String" },
            //{ "mDataProp": "Campaign_Name" },
            //{
            //    mRender: function (data, type, row) {
            //        var intrvl = '<input type="text" name="interval' + row["Appointment_ID"] + '" placeholder="receipt" style="width:70%" value="' + row["Reminder_Interval"] + '">' //row["Reminder_Interval"];
            //        return intrvl;
            //    }
            //},
            {
                "mRender": function (data, type, row) {
                    var reminderDate =
                        '<input class="form-control text-box single-line" data-val="true" data-val-date="The field Reminder Date must be a date." id="Reminder' + row["Appointment_ID"] + '" name="DOB" type="date" value="' + row["Reminder_DateTime_String"] + '" />';
                    return reminderDate;
                }
            },
            {
                "mDataProp": "ReminderType_Val_Txt"
            },
            { "mDataProp": "Customer_Name" },
            { "mDataProp": "Customer_Phone" },
            { "mDataProp": "Customer_Email" },
            { "mDataProp": "Agent_Name" }//,
        ];
    }
    else if (recordType === 'SRT001') {
        columns = [
            { "targets": 0, "title": "Campaign Created On" },
            { "targets": 1, "title": "Campaign Name" },
            { "targets": 2, "title": "Campaign Type" },
            { "targets": 3, "title": "Recurrence" },
            { "targets": 4, "title": "Project Owner" },
            { "targets": 5, "title": "Stakeholder(s)" },
            { "targets": 6, "title": "" },
            { "targets": 7, "title": "" }
        ];
        aoColumns = [
            { "mDataProp": "Appointment_DateTime_String" },
            { "mDataProp": "Campaign_Name" },
            { "mDataProp": "Campaign_Type_Text" },
            {
                mRender: function (data, type, row) {
                    var recurrenceTypeVal = row["Campaign_Recurrence_Type"];
                    var recurrencePatternVal = row["Campaign_Recurrence_Pattern"];
                    var recurrenceType = '';
                    var recurrencePattern = '';
                    if (['CRT001', 'CRT002'].indexOf(recurrenceTypeVal) > -1) {
                        switch (row["Campaign_Recurrence_Type"]) {
                            case "CRT001":
                                recurrenceType = 'None';
                                break;
                            case "CRT002":
                                recurrenceType = 'Daily';
                                break;
                        }
                    } else if (['CRT003', 'CRT004', 'CRT005'].indexOf(recurrenceTypeVal) > -1) {
                        var splitValuesArray = recurrencePatternVal.split('|')
                        if (recurrenceTypeVal === 'CRT003') {
                            recurrenceType = 'Weekly';
                            var recurrentWeekly_val = splitValuesArray[0].split(':')[1];
                            recurrencePattern = 'Recur every ' + recurrentWeekly_val + ' week(s) on ';
                            var weekdays = [];
                            var i = 1;
                            for (; i < splitValuesArray.length; i++) {
                                var recurrentWeekly_weekday_whole = splitValuesArray[i];
                                var recurrentWeekly_weekday_dayPart = recurrentWeekly_weekday_whole.split(':')[0];
                                weekdays.push(recurrentWeekly_weekday_dayPart);
                            }
                            if (weekdays.length > 0) {
                                recurrencePattern += weekdays.join(", ");
                            }
                        }
                        else if (recurrenceTypeVal === 'CRT004') {
                            recurrenceType = 'Monthly';
                            var recurrentMonthly_day_val = splitValuesArray[0].split(':')[1];
                            var recurrentMonthly_month_val = splitValuesArray[1].split(':')[1];
                            recurrencePattern = 'Day ' + recurrentMonthly_day_val + ' of every ' + recurrentMonthly_month_val + ' months(s)';
                            //$("#txtMonthly_Monthly_Month").val(recurrentMonthly_month_val);
                        }
                        else if (recurrenceTypeVal === 'CRT005') {
                            recurrenceType = 'Yearly';
                            var recurrentYearly_year_val = splitValuesArray[0].split(':')[1];
                            var recurrentYearly_calendarMonth_val = splitValuesArray[1].split(':')[1];
                            var calendarMonth = '';
                            switch (recurrentYearly_calendarMonth_val) {
                                case "CRM001":
                                    calendarMonth = 'January';
                                    break;
                                case "CRM002":
                                    calendarMonth = 'February';
                                    break;
                                case "CRM003":
                                    calendarMonth = 'March';
                                    break;
                                case "CRM004":
                                    calendarMonth = 'April';
                                    break;
                                case "CRM005":
                                    calendarMonth = 'May';
                                    break;
                                case "CRM006":
                                    calendarMonth = 'June';
                                    break;
                                case "CRM007":
                                    calendarMonth = 'July';
                                    break;
                                case "CRM008":
                                    calendarMonth = 'August';
                                    break;
                                case "CRM009":
                                    calendarMonth = 'September';
                                    break;
                                case "CRM010":
                                    calendarMonth = 'October';
                                    break;
                                case "CRM011":
                                    calendarMonth = 'November';
                                    break;
                                case "CRM012":
                                    calendarMonth = 'December';
                                    break;
                            }
                            recurrencePattern = 'Recur every ' + recurrentYearly_year_val + ' year(s) on ' + calendarMonth + ' ' + recurrentYearly_day_val;
                        }
                    }
                    return recurrenceType + ' (' + recurrencePattern + ')';
                }
            },
            { "mDataProp": "Project_Owner" },
            { "mDataProp": "Project_Stakeholders" },
            {
                mRender: function (data, type, row) {
                    var link = '<a href="/Campaign/EditBasicDetails?campaignID=' + row["Campaign_ID"] + '&campaignType=' + row["Campaign_Type_Code"] + '">Edit Campaign</a>';
                    return link;
                }
            },
            {
                mRender: function (data, type, row) {
                    var link = '<a href="/Campaign/CustomerList?campaignID=' + row["Campaign_ID"] + '&campaignType=' + row["Campaign_Type_Code"] + '">View Campaign Results</a>';
                    return link;
                }
            }
        ];
    }

    var table = $('#tblScheduler').DataTable({
        "lengthChange": false,
        "paging": true,
        "ordering": false,
        "filter": false,
        "destroy": true,
        "orderMulti": false,
        "serverSide": true,
        "Processing": true,
        //"searching": true,
        //"dom": 'Bfrtip',
        "autoWidth": false,
        "ajax":
        {
            "type": "POST",
            "url": "/Scheduler/GetScheduledRecords",
            "data": {
                'recordType': recordType
            },
            "dataType": "json",
            "dataSrc": function (json) {
                // Settings.  
                jsonObj = $.parseJSON(json.data);
                // Data  
                return jsonObj;
            }//,
        },
        "initComplete": function (settings, json) {
            //$("#divScheduledCallbackSearchData").show();
            $("#divSearchResults").show();
            //if (json.data.length <= 2) {
            //    $("#divScheduledCallbackSearchData").show();
            //}
            //else {
            //    $("#divScheduledCallbackSearchData").show();
            //}
        },
        "columnDefs": columns,
        "aoColumns": aoColumns
    });
}
