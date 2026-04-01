$(document).ready(function () {
    $("#formScheduledCallback_Search").submit(function (event) {
        event.preventDefault();
    })

    hideResultArea();

    $("#CaseStatusCode").chosen({
        inherit_select_classes: true,
        //placeholder_text_single: "Choose",
        width: "100%"
    });

    $("#AgentList").chosen({
        inherit_select_classes: true,
        //placeholder_text_single: "Choose",
        width: "100%"
    });


    var sentFromLanding = getUrlParameter('sentFromLanding');
    if (sentFromLanding !== false) {
        processSearchAndShowRecords();
    }

    $("#btnSearch").click(function () {
        hideResultArea();
        processSearchAndShowRecords();
    });

    $("#btnReset").click(function () {
        $("#formScheduledCallback_Search").trigger('reset');

        // if customer detail grid is populated, destroy it first
        if ($.fn.DataTable.isDataTable('#tblScheduledCallbackDetails')) {
            $('#tblScheduledCallbackDetails').DataTable().destroy();
            $('#tblScheduledCallbackDetails').empty();
        }

        hideResultArea();
    });

    var startFromSearch = getUrlParameter('module');
    var mode = getUrlParameter('mode');
    if (mode === false || (mode !== false && mode !== "Edit")) {
        if (startFromSearch) {
            $("#liCallback").prevAll().attr('class', 'list-group-item list-group-item-secondary');
            $("#liCustomer").attr("style", "text-decoration: line-through")
            $("#liLead").attr("style", "text-decoration: line-through")
            $("#liInteraction").attr("style", "text-decoration: line-through")
            $("#liCallback").attr('class', 'list-group-item list-group-item-warning');
            $("#liCallback").nextAll().attr('class', 'list-group-item list-group-item-secondary');
        }
        $("#divCallbackSearchFields").hide();
    }
    else {
        $("#liCallbackSearch").attr('class', 'list-group-item list-group-item-warning');
        $("#liCallbackSearch").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liCallbackSearch").nextAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#divCallbackSearchFields").show();
    }
    //$("#liSearchCallbacks").attr('class', 'list-group-item list-group-item-primary');
});

function processSearchAndShowRecords() {
    var mode = getUrlParameter('mode');
    //TODO: get values of From Date, To Date, Case Status and Agent List
    var fromDateVal = getUrlParameter('fromDate');
    if (fromDateVal !== true && ($("#SC001").val() !== ""))
        fromDateVal = $("#SC001").val();

    var toDateVal = getUrlParameter('toDate');
    if (toDateVal !== true && ($("#SC002").val() !== ""))
        toDateVal = $("#SC002").val();

    var callbackId = getUrlParameter('callbackId');
    var SearchParamsList = [];
    if (fromDateVal !== false) {
        SearchParamsList.push({ "ParamGroup": "SchedlclbckPrm1", "ParamCode": "SC001", "ParamField": "Callback_Date", "ParamVal": fromDateVal });
    }
    if (toDateVal !== false) {
        SearchParamsList.push({ "ParamGroup": "SchedlclbckPrm1", "ParamCode": "SC002", "ParamField": "Callback_Date", "ParamVal": toDateVal });
    }
    if (callbackId !== false) {
        SearchParamsList.push({ "ParamGroup": "SchedlclbckPrm2", "ParamCode": "SC005", "ParamField": "ScheduledCallback_ID", "ParamVal": callbackId });
    }
    var columns = [
        { "targets": 0, "title": "Customer Name", "width": "20%" },
        { "targets": 1, "title": "Customer Address Zip" },
        {
            "targets": 2, "title": "Appointment Date"
        },
        {
            "targets": 3, "title": "Callback Date"
        },
        { "targets": 4, "title": "Callback Time" }//,
        //{ "targets": 5, "title": "Open New", "align": "center" }
    ];
    if (mode === false || (mode !== false && mode !== "Edit")) //{
        columns.push({ "targets": 5, "title": "Open New", "align": "center" });
    else
        columns.push({ "targets": 5, "title": "Open", "align": "center" });
    //}

    var aoColumns = [
        { "mDataProp": "CustomerName" },
        { "mDataProp": "CustomerAddressZip" },
        //{ "mDataProp": "Appointment_Date" },
        {
            mRender: function (data, type, row) {
                var date = new Date(row["Appointment_Date"]);
                //console.log("date val", date);
                var month = date.getMonth() + 1;
                return (month.toString().length > 1 ? month : "0" + month) + "/" + date.getDate() + "/" + date.getFullYear();
            }

        },
        //{ "mDataProp": "Callback_Date" },
        {
            mRender: function (data, type, row) {
                var date = new Date(row["Callback_Date"]);
                //console.log("date val", date);
                var month = date.getMonth() + 1;
                return (month.toString().length > 1 ? month : "0" + month) + "/" + date.getDate() + "/" + date.getFullYear();
            }

        },
        { "mDataProp": "Callback_Time" }//,
        //{
        //    mRender: function (data, type, row) {
        //        var customerDetails = row["CustomerFirstName"] + '|' + row["CustomerMiddleName"] + '|' + row["CustomerLastName"] + '|' + row["CustomerAddressZip"] + '|' + row["CustomerMedicareNumber"];
        //        return '<a id="aLinkToDetailPage" href="javascript:confirmAndRouteToInteraction(\'' + customerDetails + '\', ' + row["CustDetail_ID"] + ', ' + row["CustLead_ID"] + ')">' +
        //            '<span style="font-weight: bold">+</span>' +
        //            '</a >';
        //    }
        //}
    ];
    if (mode === false || (mode !== false && mode !== "Edit"))
        aoColumns.push(
            {
                mRender: function (data, type, row) {
                    var customerDetails = row["CustomerFirstName"] + '|' + row["CustomerMiddleName"] + '|' + row["CustomerLastName"] + '|' + row["CustomerAddressZip"] + '|' + row["CustomerMedicareNumber"];
                    return '<a id="aLinkToDetailPage" href="javascript:confirmAndRouteToInteraction(\'' + customerDetails + '\', ' + row["CustDetail_ID"] + ', ' + row["CustLead_ID"] + ')">' +
                        '<span style="font-weight: bold">+</span>' +
                        '</a >';
                }
            }
        );
    else
        aoColumns.push(
            {
                mRender: function (data, type, row) {
                    var calbackId = row["ScheduledCallback_ID"];
                    return '<a id="aLinkToDetailPage" href="javascript:openCallback(' + calbackId + ')">' +
                        '<span style="font-weight: bold">+</span>' +
                        '</a >';
                }
            }
        );


    var table = $('#tblScheduledCallbackDetails').DataTable({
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
        "ajax":
        {
            "type": "POST",
            "url": "/ScheduledCallbacks/GetData",
            "data": {
                'searchParams': SearchParamsList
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
            $("#divScheduledCallbackSearchData").show();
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

function hideResultArea() {
    // hide search data container
    $("#divScheduledCallbackSearchData").hide();
    // hide create-new container
    /*$("#divCreateNew").hide();*/
    // hide customer leads container
    $("#divScheduledCallbacksData").hide();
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

function confirmAndRouteToInteraction(customerDetails, custDetailId, custLeadID) {
    if (confirm('This will open a New Interaction. Click on Ok only if you are sure you want to do this, else click on Cancel')) {
        $.ajax({
            type: 'POST',
            url: '/ScheduledCallbacks/SetCustomerDetails',
            data: { 'customerDetails': customerDetails, 'custDetailId': custDetailId, 'custLeadId': custLeadID },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
            },
            failure: function (jqXHR, textStatus, errorThrown) {
            },
            error: function (jqXHR, textStatus, errorThrown) {
            },
            complete: function () {
                var urlToNavigate = '/CallInteractions/Add?custLeadId=' + custLeadID;
                var module = getUrlParameter('module');
                if (module) {
                    urlToNavigate += '&module=' + module;
                }
                window.location.href = urlToNavigate; //'/CallInteractions/Add?custLeadId=' + custLeadID;
            }
        })

    }
}

function openCallback(callbackId) {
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

    if (queryParams !== '')
        queryParams += '&'

    queryParams += 'callbackId=' + callbackId;

    window.location.href = '/ScheduledCallbacks/Add?' + queryParams;
    //$.ajax({
    //    type: 'POST',
    //    url: '/ScheduledCallbacks/Add',
    //    data: { 'callbackId': callbackId },
    //    //dataType: 'json',
    //    success: function (response, textStatus, jqXHR) {
    //    },
    //    failure: function (jqXHR, textStatus, errorThrown) {
    //    },
    //    error: function (jqXHR, textStatus, errorThrown) {
    //    },
    //    //complete: function () {
    //    //    var urlToNavigate = '/CallInteractions/Add?custLeadId=' + custLeadID;
    //    //    var module = getUrlParameter('module');
    //    //    if (module) {
    //    //        urlToNavigate += '&module=' + module;
    //    //    }
    //    //    window.location.href = urlToNavigate; //'/CallInteractions/Add?custLeadId=' + custLeadID;
    //    //}
    //})
}

//function showScheduledCallbackData(custDetailId) {
//    $("#divCustomerLeadsData").hide();

//    // if scheduledCallbacks grid is populated, destroy it first
//    if ($.fn.DataTable.isDataTable('#tblScheduledCallbacksData')) {
//        $('#tblScheduledCallbacksData').DataTable().destroy();
//        $('#tblScheduledCallbacksData').empty();
//    }

//    var columns = [
//        { "targets": 0, "title": "" },
//        { "targets": 1, "title": " " },
//        { "targets": 2, "title": "" },
//        { "targets": 3, "title": "" }
//    ];

//    var aoColumns = [
//      ,
//        {
//            mRender: function (data, type, row) {
//                var statusString = '';
//                //if (parseInt(row["CaseStatusID"]) === 0) {
//                //    statusString = "Closed";
//                //}
//                //else if (parseInt(row["CaseStatusID"]) === 1) {
//                //    statusString = "Open";
//                //}

//                return statusString;
//            }
//        },
//        { "mDataProp": "" },
//        { "mDataProp": "" },
//        {
//            mRender: function (data, type, row) {
//                return '<a id="aLinkToDetailPage" href="/CustomerLeads/Add?custLeadId=' + row["CustLead_ID"] + '">' +
//                    '<svg width= "1em" height= "1em" viewBox= "0 0 16 16" class="bi bi-pen-fill" fill= "currentColor" xmlns= "http://www.w3.org/2000/svg" >' +
//                    '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
//                    '</svg >' +
//                    '</a >';
//            }
//        }
//    ];

//    var table = $('#tblScheduledCallbacksData').DataTable({
//        "lengthChange": false,
//        "paging": true,
//        "ordering": false,
//        "filter": false,
//        "destroy": true,
//        "orderMulti": false,
//        "serverSide": true,
//        "Processing": true,
//        //"searching": true,
//        //"dom": 'Bfrtip',
//        "ajax":
//        {
//            "type": "POST",
//            "url": "ScheduledCallback/",
//            "data": {
//                '': 
//            },
//            "dataType": "json",
//            "dataSrc": function (json) {
//                // Settings.  
//                jsonObj = $.parseJSON(json.data);
//                // Data  
//                return jsonObj;
//            }//,
//            //    "success": function (response, textStatus, jqXHR) {
//            //    },
//            //    "failure": function (jqXHR, textStatus, errorThrown) {
//            //    },
//            //    "error": function (jqXHR, textStatus, errorThrown) {
//            //    }
//        },
//        "initComplete": function (settings, json) {
//            $("#divCustomerLeadsData").show();
//            //if (json.data.length <= 2) {
//            //    //$("#divCreateNew").show();
//            //}
//            //else {
//            //    //$("#divSearchData").show();
//            //    $("#divCustomerLeadsData").show();

//            //}
//        },
//        "columnDefs": columns,
//        "aoColumns": aoColumns
//    });
//}