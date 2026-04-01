$(document).ready(function () {
    $("#SearchField1").chosen();

    var mode = getUrlParameter('mode');
    if (mode === false || (mode !== false && mode !== "Edit")) {
        $("#liCustomer").attr('class', 'list-group-item list-group-item-warning');
        $("#liCustomer").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liCustomer").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
    else {
        $("#liCustomerSearch").attr('class', 'list-group-item list-group-item-warning');
        $("#liCustomerSearch").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liCustomerSearch").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }

    hideResultArea();

    $("#formCustDetail_Search").submit(function (event) {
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
            { "targets": 3, "title": "Detail", "className": "dt-body-center", "className": "dt-head-center dt-body-center" },
            { "targets": 4, "title": "Find Lead(s)", "className": "dt-head-center dt-body-center" }
        ];

        var aoColumns = [
            { "mDataProp": "FirstName" },
            { "mDataProp": "LastName" },
            { "mDataProp": "Zip" },
            {
                mRender: function (data, type, row) {
                    return '<a id="aLinkToDetailPage" href="/CustomerDetails/Open?custDetailId=' + row["CustDetail_ID"] +
                        (isEditMode ? "&mode=Edit" : "") + '&start=CustomerSearch\"' + ">" +
                        '<svg width= "1em" height= "1em" viewBox= "0 0 16 16" class="bi bi-pen-fill" fill= "currentColor" xmlns= "http://www.w3.org/2000/svg" >' +
                        '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
                        '</svg >' +
                        '</a >';
                }
            },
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
                "url": "/CustomerDetails/GetData",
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
        $("#formCustDetail_Search").trigger('reset');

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
        { "targets": 0, "title": "Status", "className": "dt-head-center"  },
        { "targets": 1, "title": "Created Date", "className": "dt-head-center"  },
        { "targets": 2, "title": "Last Updated Date", "className": "dt-head-center"  },
        { "targets": 3, "title": "Detail", "className": "dt-head-center dt-body-center" },
        { "targets": 4, "title": "Interaction Count", "className": "dt-head-center dt-body-center" },
        { "targets": 5, "title": "Interaction Details", "className": "dt-head-center dt-body-center" }
    ];
    if (!isEditMode)
        columns.push({ "targets": 6, "title": "Add an Interaction", "className": "dt-head-center dt-body-center" });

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
        {
            mRender: function (data, type, row) {
                return '<a id="aLinkToDetailPage" href="/CustomerLeads/Add?custLeadId=' + row["CustLead_ID"] + 
                    (isEditMode ? "&mode=Edit" : "") + '&start=CustomerSearch\"' + ">" +
                    '<svg width= "1em" height= "1em" viewBox= "0 0 16 16" class="bi bi-pen-fill" fill= "currentColor" xmlns= "http://www.w3.org/2000/svg" >' +
                    '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
                    '</svg >' +
                    '</a >';
            }
        },
        { "mDataProp": "InteractionCount" },
        {
            //mRender: function (data, type, row) {
            //    return '<a id="aLinkToCustLeads" href="javascript:navigateToInteractions(' + row["CustLead_ID"] + ')">' +
            //        '<svg class="svg-icon search-icon" aria-labelledby="title desc" role="img" xmlns="http://www.w3.org/2000/svg" viewBox = "0 0 19.9 19.7">' +
            //        '<title id = "title" > Search Icon</title ><desc id="desc">A magnifying glass icon.</desc>' +
            //        '<g class="search-path" fill="none" stroke="#848F91">' +
            //        '<path stroke-linecap="square" d="M18.5 18.3l-5.4-5.4" /><circle cx="8" cy="8" r="7" />' +
            //        '</g >' +
            //        '</svg > ' +
            //        '</a >';
            //}
            mRender: function (data, type, row) {
                //if (row["InteractionCount"] === 0) {
                //    //return '<a id="aLinkToCustLeads" href="/CallInteractions/Add?custLeadId=' + row["CustLead_ID"] + '">' +
                //    //    '<svg fill = "#68a932" viewBox = "0 0 19.7 19.7" xmlns = "http://www.w3.org/2000/svg" stroke = "#68a932">' +
                //    //    '<title id = "title" >Add</title ><desc id="desc">Add Interaction</desc>' +
                //    //    '<g id = "SVGRepo_bgCarrier" stroke - width="0" />' + 
                //    //    '<g id="SVGRepo_tracerCarrier" stroke-linecap="round" stroke-linejoin="round" />' +
                //    //    '<path d="M 27.9883 47.7344 C 29.1367 47.7344 30.0976 46.8203 30.0976 45.6953 L 30.0976 30.1094 L 45.2383 30.1094 C 46.3633 30.1094 47.3476 29.1484 47.3476 28 C 47.3476 26.8516 46.3633 25.9141 45.2383 25.9141 L 30.0976 25.9141 L 30.0976 10.3047 C 30.0976 9.1797 29.1367 8.2656 27.9883 8.2656 C 26.8398 8.2656 25.9024 9.1797 25.9024 10.3047 L 25.9024 25.9141 L 10.7617 25.9141 C 9.6367 25.9141 8.6524 26.8516 8.6524 28 C 8.6524 29.1484 9.6367 30.1094 10.7617 30.1094 L 25.9024 30.1094 L 25.9024 45.6953 C 25.9024 46.8203 26.8398 47.7344 27.9883 47.7344 Z"/>' +
                //    //    '</g >' +
                //    //    '</svg > ' +
                //    //    '</a >';
                //    return '<a id="aLinkToCustLeads" href="/CallInteractions/Add?custLeadId=' + row["CustLead_ID"] + '">' +
                //        '<span style="font-weight: bold">+</span>' +
                //        '</a >';
                //}
                //else {
                //    return '<a id="aLinkToCustLeads" href="/CallInteractions/Search?custLeadId=' + row["CustLead_ID"] + '">' +
                //        '<svg class="svg-icon search-icon" aria-labelledby="title desc" role="img" xmlns="http://www.w3.org/2000/svg" viewBox = "0 0 19.9 19.7">' +
                //        '<title id = "title" > Search Icon</title ><desc id="desc">A magnifying glass icon.</desc>' +
                //        '<g class="search-path" fill="none" stroke="#848F91">' +
                //        '<path stroke-linecap="square" d="M18.5 18.3l-5.4-5.4" /><circle cx="8" cy="8" r="7" />' +
                //        '</g >' +
                //        '</svg > ' +
                //        '</a >';
                //}
                return 'N/A';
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
        "ajax":
        {
            "type": "POST",
            "url": "/CustomerDetails/GetCustomerLeadsData",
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

    window.location.href = '/CustomerDetails/Add' + (urlParams !== '' ? "?searchParams=" + urlParams + "" : '');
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
