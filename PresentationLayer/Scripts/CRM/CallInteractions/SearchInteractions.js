$(document).ready(function () {
    $("#SearchField1").chosen();

    var mode = getUrlParameter('mode');
    if (mode === false || (mode !== false && mode !== "Edit")) {
        $("#liInteraction").attr('class', 'list-group-item list-group-item-warning');
        $("#liInteraction").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liInteraction").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
    else {
        $("#liInteractionSearch").attr('class', 'list-group-item list-group-item-warning');
        $("#liInteractionSearch").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liInteractionSearch").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }

    hideResultArea();

    $("#formCallInteractions_Search").submit(function (event) {
        event.preventDefault();
    })

    $("#btnSearch").click(function () {
        hideResultArea();

        var mode = getUrlParameter('mode');
        var isEditMode = mode !== false && mode === "Edit";
        var searchParam1Code = $("#SearchField1").val();
        var searchParam1Value = $("#SearchField1Value").val();
        var SearchParamsList = [];
        if (searchParam1Value !== '') {
            SearchParamsList.push({ ParamGroup: 'CustDtlSrchPrm1', ParamCode: searchParam1Code, ParamField: "", ParamVal: searchParam1Value });
        }

        $("#SearchParams2").find("input").each(function () {
            var _paramCode = $(this)[0].id;
            var _paramVal = $(this).val();
            if (_paramVal !== '') {
                SearchParamsList.push({ ParamGroup: 'CustDtlSrchPrm2', ParamCode: _paramCode, ParamField: "", ParamVal: _paramVal });
            }
        });

        if (SearchParamsList.length == 0) {
            alert('Please fill in a search param!');
            return;
        }

        var columns = [
            { "targets": 0, "title": "First Name", "className": "dt-head-center" },
            { "targets": 1, "title": "Last Name", "className": "dt-head-center" },
            { "targets": 2, "title": "Zip", "className": "dt-head-center dt-body-center" },
            { "targets": 3, "title": "Find Lead(s)", "className": "dt-head-center dt-body-center" }
        ];

        var aoColumns = [
            { "mDataProp": "FirstName" },
            { "mDataProp": "LastName" },
            { "mDataProp": "Zip" },
            {
                mRender: function (data, type, row) {
                    return '<a id="aLinkToCustLeads" href="javascript:showCustLeads(' + row["CustDetail_ID"] + ')">' +
                        '<svg class="svg-icon search-icon" aria-labelledby="title desc" role="img" xmlns="http://www.w3.org/2000/svg" viewBox = "0 0 19.9 19.7">' +
                        '<title id = "title" > Search Icon</title ><desc id="desc">A magnifying glass icon.</desc>' +
                        '<g class="search-path" fill="none" stroke="#848F91">' +
                        '<path stroke-linecap="square" d="M18.5 18.3l-5.4-5.4" /><circle cx="8" cy="8" r="7" />' +
                        '</g >' +
                        '</svg > ' +
                        '</a >';
                }
            }
        ];

        var table = $('#tblCustomerDetails').DataTable({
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
                "url": "/CallInteractions/GetData",
                "data": {
                    'searchParams': SearchParamsList
                },
                "dataType": "json",
                "dataSrc": function (json) {
                    // Settings.  
                    jsonObj = $.parseJSON(json.data);
                    // Data  
                    return jsonObj;
                }
            },
            "initComplete": function (settings, json) {
                if (json.data.length <= 2) {
                    if (!isEditMode) {
                        $("#divCreateNew").show();
                        $("#divSearchData").hide();
                    }
                    else {
                        $("#divCreateNew").hide();
                        $("#divSearchData").show();
                    }
                }
                else {
                    $("#divCreateNew").hide();
                    $("#divSearchData").show();
                }
            },
            "columnDefs": columns,
            "aoColumns": aoColumns
        });
    });

    $("#btnReset").click(function () {
        $("#formCallInteractions_Search").trigger('reset');

        // if customer detail grid is populated, destroy it first
        if ($.fn.DataTable.isDataTable('#tblCustomerDetails')) {
            $('#tblCustomerDetails').DataTable().destroy();
            $('#tblCustomerDetails').empty();
        }

        // if customer leads grid is populated, destroy it first
        if ($.fn.DataTable.isDataTable('#tblCustomerLeads')) {
            $('#tblCustomerLeads').DataTable().destroy();
            $('#tblCustomerLeads').empty();
        }

        // hide result area
        hideResultArea();
    });
});

function hideResultArea() {
    // hide search data container
    $("#divSearchData").hide();
    // hide create-new container for customer
    $("#divCreateNew").hide();
    // hide customer leads container
    $("#divCustomerLeadsData").hide();
    // hide create-new container for customer leads 
    $("#divCreateNewLead").hide();
    // hide call interactions container
    $("#divCallInteractionsData").hide();
    // hide create-new container for call interactions 
    $("#divCreateNewInteraction").hide();
}

function showCustLeads(custDetailId) {
    $("#divCustomerLeadsData").hide();

    var mode = getUrlParameter('mode');
    var isEditMode = mode !== false && mode === "Edit";

    // if customer leads grid is populated, destroy it first
    if ($.fn.DataTable.isDataTable('#tblCustomerLeads')) {
        $('#tblCustomerLeads').DataTable().destroy();
        $('#tblCustomerLeads').empty();
    }

    var columns = [
        { "targets": 0, "title": "Status", "className": "dt-head-center" },
        { "targets": 1, "title": "Created Date", "className": "dt-head-center" },
        { "targets": 2, "title": "Last Updated Date", "className": "dt-head-center" },
        //{ "targets": 3, "title": "Detail", "className": "dt-head-center dt-body-center" },
        { "targets": 3, "title": "Interaction Count", "className": "dt-head-center dt-body-center" },
        { "targets": 4, "title": "Find Interactions", "className": "dt-head-center dt-body-center" }
    ];
    if (!isEditMode)
        columns.push({ "targets": 5, "title": "Add an Interaction", "className": "dt-head-center dt-body-center" });

    var statusOpenCode = "OC001";
    var statusClosedCode = "OC002";
    var aoColumns = [
        {
            mRender: function (data, type, row) {
                var statusString = '';
                if (row["CaseStatusCode"].toString() === statusClosedCode) {
                    statusString = "Closed";
                }
                else if (row["CaseStatusCode"].toString() === statusOpenCode) {
                    statusString = "Open";
                }

                return statusString;
            }
        },
        {
            mRender: function (data, type, row) {
                var createdDate = row["CaseCreatedDate"];
                createdDate = getDateValue(createdDate);
                return createdDate;
            }
        },
        {
            mRender: function (data, type, row) {
                var lastUpdatedDate = row["CaseLastUpdatedOn"];
                lastUpdatedDate = getDateValue(lastUpdatedDate);
                return lastUpdatedDate;
            }
        },
        //{
        //    mRender: function (data, type, row) {
        //        return '<a id="aLinkToDetailPage" href="/CustomerLeads/Add?custLeadId=' + row["CustLead_ID"] +
        //            (isEditMode ? "&mode=Edit" : "") + '&start=CustomerSearch\"' + ">" +
        //            '<svg width= "1em" height= "1em" viewBox= "0 0 16 16" class="bi bi-pen-fill" fill= "currentColor" xmlns= "http://www.w3.org/2000/svg" >' +
        //            '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
        //            '</svg >' +
        //            '</a >';
        //    }
        //},
        { "mDataProp": "InteractionCount" },
        {
            mRender: function (data, type, row) {
                return '<a id="aLinkToCustLeads" href="javascript:showCallInteractions(' + row["CustLead_ID"] + ')">' +
                    '<svg class="svg-icon search-icon" aria-labelledby="title desc" role="img" xmlns="http://www.w3.org/2000/svg" viewBox = "0 0 19.9 19.7">' +
                    '<title id = "title" > Search Icon</title ><desc id="desc">A magnifying glass icon.</desc>' +
                    '<g class="search-path" fill="none" stroke="#848F91">' +
                    '<path stroke-linecap="square" d="M18.5 18.3l-5.4-5.4" /><circle cx="8" cy="8" r="7" />' +
                    '</g >' +
                    '</svg > ' +
                    '</a >';
            }
        }
    ];
    if (!isEditMode)
        aoColumns.push(
            {
                mRender: function (data, type, row) {
                    return '<a id="aLinkToCustLeads" href="/CallInteractions/Add?custLeadId=' + row["CustLead_ID"] + '">' +
                        '<span style="font-weight: bold">+</span>' +
                        '</a >';
                }
            }
        );

    var table = $('#tblCustomerLeads').DataTable({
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
        //"pageLength": 5,
        "ajax":
        {
            "type": "POST",
            "url": "/CallInteractions/GetCustomerLeadsData",
            "data": {
                'custDetailId': custDetailId
            },
            "dataType": "json",
            "dataSrc": function (json) {
                // Settings.  
                jsonObj = $.parseJSON(json.data);
                // Data  
                return jsonObj;
            }
        },
        "initComplete": function (settings, json) {
            if (json.data.length <= 2) {
                $("#divCustomerLeadsData").hide();
                $("#divCreateNewLead").show();
                //$("#custID").val(custDetailId);
            }
            else {
                $("#divCustomerLeadsData").show();
                $("#divCreateNewLead").hide();
            }
        },
        "columnDefs": columns,
        "aoColumns": aoColumns
    });
}


function showCallInteractions(custLeadId) {
    $("#divCallInteractionsData").hide();

    var mode = getUrlParameter('mode');
    var isEditMode = mode !== false && mode === "Edit";

    // if customer leads grid is populated, destroy it first
    if ($.fn.DataTable.isDataTable('#tblCallInteractions')) {
        $('#tblCallInteractions').DataTable().destroy();
        $('#tblCallInteractions').empty();
    }

    var columns = [
        { "targets": 0, "title": "Status", "className": "dt-head-center dt-body-center" },
        { "targets": 1, "title": "Date", "className": "dt-head-center dt-body-center" },
        { "targets": 2, "title": "Call Duration", "className": "dt-head-center dt-body-center" },
        { "targets": 3, "title": "Plan", "className": "dt-head-center dt-body-center" },
        { "targets": 4, "title": "Product", "className": "dt-head-center dt-body-center" },
        { "targets": 5, "title": "Details", "className": "dt-head-center dt-body-center" }
    ];
    //if (!isEditMode)
    //    columns.push({ "targets": 6, "title": "Add an Interaction", "className": "dt-head-center dt-body-center" });

    var statusnCode_Callback = "D001";
    var statusCode_Quotation = "D002";
    var statusCode_Enrollment = "D003";
    var statusCode_NotIntersted = "D004";
    var aoColumns = [
        {
            mRender: function (data, type, row) {
                var statusString = '';
                if (row["IssueCode"].toString() === statusnCode_Callback) {
                    statusString = "Callback";
                }
                else if (row["IssueCode"].toString() === statusCode_Quotation) {
                    statusString = "Quotation";
                }
                else if (row["IssueCode"].toString() === statusCode_Enrollment) {
                    statusString = "Enrollment";
                }
                else if (row["IssueCode"].toString() === statusCode_NotIntersted) {
                    statusString = "Not Interested";
                }

                return statusString;
            }
        },
        {
            mRender: function (data, type, row) {
                var interactionDate = row["InteractionDateString"];
                interactionDateString = getDateValue(interactionDate);
                return interactionDateString;
            }
        },
        {
            mRender: function (data, type, row) {
                var interactionDurationString = row["InteractionDurationString"];
                return interactionDurationString;
            }
        },
        { "mDataProp": "PlanName" },
        { "mDataProp": "Product" },
        {
            mRender: function (data, type, row) {
                return '<a id="aLinkToDetailPage" href="/CallInteractions/Add?callInteractionId=' + row["CallInteraction_ID"] +
                    (isEditMode ? "&mode=Edit" : "") + '&start=InteractionSearch\"' + ">" +
                    '<svg width= "1em" height= "1em" viewBox= "0 0 16 16" class="bi bi-pen-fill" fill= "currentColor" xmlns= "http://www.w3.org/2000/svg" >' +
                    '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
                    '</svg >' +
                    '</a >';
            }
        }
    ];
    //if (!isEditMode)
    //    aoColumns.push(
    //        {
    //            mRender: function (data, type, row) {
    //                return '<a id="aLinkToCustLeads" href="/CallInteractions/Add?custLeadId=' + row["CustLead_ID"] + '">' +
    //                    '<span style="font-weight: bold">+</span>' +
    //                    '</a >';
    //            }
    //        }
    //    );

    jQuery.fn.dataTableExt.pager.numbers_length = 5;
    var table = $('#tblCallInteractions').DataTable({
        "lengthChange": false,
        "paging": true,
        "ordering": false,
        "filter": false,
        "destroy": true,
        "orderMulti": false,
        "serverSide": true,
        "processing": true,
        "autoWidth": false,
        //"searching": true,
        //"dom": 'Bfrtip',
        //"iDisplayLength": 5,
        "pageLength": 5,
        //"bPaginate": true,
        //"sPaginationType": "full_numbers",
        //"iDisplayLength": 10,
        "ajax":
        {
            "type": "POST",
            "url": "/CallInteractions/GetInteractions",
            "data": {
                'custLeadId': custLeadId
            },
            "dataType": "json",
            "dataSrc": function (json) {
                // Settings.  
                jsonObj = $.parseJSON(json.data);
                // Data  
                return jsonObj;
            }
        },
        "initComplete": function (settings, json) {
            if (json.data.length <= 2) {
                $("#divCallInteractionsData").hide();
                $("#divCreateNewInteraction").show();
            }
            else {
                $("#divCallInteractionsData").show();
                $("#divCreateNewInteraction").hide();
            }
        },
        "columnDefs": columns,
        "aoColumns": aoColumns
    });
}

function routeToAddNewCustomer() {
    var searchParam1Code = $("#SearchField1").val();
    var searchParam1Value = $("#SearchField1Value").val();

    //var SearchParamsList = [];

    var searchParam1 = "";
    if (searchParam1Code !== "" && searchParam1Value !== "") {
        searchParam1 = searchParam1Code + ":" + searchParam1Value;
    }

    var searchParam2 = "";
    $("#SearchParams2").find("input").each(function () {
        var _paramCode = $(this)[0].id;
        var _paramVal = $(this).val();
        if (_paramVal !== '') {
            //SearchParamsList.push({ ParamGroup: 'CustDtlSrchPrm2', ParamCode: _paramCode, ParamField: "", ParamVal: _paramVal });
            if (searchParam2 !== "") {
                searchParam2 += "$";
            }
            searchParam2 += _paramCode + ":" + _paramVal;
        }
    });

    var urlParams = "";
    if (searchParam1 !== "" || searchParam2 !== "") {
        if (searchParam1 !== "") {
            urlParams = searchParam1;
        }
        if (searchParam2 != "") {
            if (urlParams !== "") {
                urlParams += "$";
            }
            urlParams += searchParam2;
        }
    }

    window.location.href = '/CallInteractions/Add' + (urlParams !== '' ? "?searchParams=" + urlParams + "" : '');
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
