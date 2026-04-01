$(document).ready(function () {
    hideResultArea();

    $("#formCallInteractions_Search").submit(function (event) {
        event.preventDefault();
    })

    var custLeadID = getUrlParameter('custLeadId');
    if (custLeadID !== false) {
        var columns = [
            { "targets": 0, "title": "Agent Name", "className": "dt-head-center" },
            { "targets": 1, "title": "Interaction Date", "className": "dt-head-center" },
            { "targets": 2, "title": "Detail", "className": "dt-head-center dt-body-center" }//,
            /*{ "targets": 4, "title": "Percentage" },
            { "targets": 16, "title": "Record ID" }*/
        ];

        var aoColumns = [
            { "mDataProp": "AgentName" },
            {
                mRender: function (data, type, row) {
                    var interactionDate = row["InteractionDate"];
                    interactionDate = getDateValue(interactionDate);
                    return interactionDate;
                }
            },
            {
                mRender: function (data, type, row) {
                    return '<a id="aLinkToDetailPage" href="/CallInteractions/Add?callInteractionId=' + row["CallInteraction_ID"] + '&custLeadId=null">' +
                        '<span style="font-weight: bold">+</span>' +
                        '</a >';
                }
            }//,
            /*{ "mDataProp": "Zip" },
            { "mDataProp": "Zip" }*/
        ];

        var firstName, lastName, zip;
        var table = $('#tblCallInteractions').DataTable({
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
                "url": "/CallInteractions/GetInteractions",
                "data": {
                    'custLeadId': custLeadID
                },
                "dataType": "json",
                "dataSrc": function (json) {
                    // Settings.  
                    jsonObj = $.parseJSON(json.data);
                    //firstName = json.customerFirstName;
                    //lastName = json.customerLastName;
                    //zip = json.customerZip;
                    // Data
                    return jsonObj;
                }//,
                //    "success": function (response, textStatus, jqXHR) {
                //    },
                //    "failure": function (jqXHR, textStatus, errorThrown) {
                //    },
                //    "error": function (jqXHR, textStatus, errorThrown) {
                //    }
            },
            "initComplete": function (settings, json) {
                firstName = json.customerFirstName;
                lastName = json.customerLastName;
                zip = json.customerZip;
                $("#FirstName").val(json.customerFirstName);
                //$("#FirstName").trigger("change");
                $("#LastName").val(json.customerLastName);
                //$("#LastName").trigger("change");
                $("#Zip").val(json.customerZip);
                //$("#Zip").trigger("change");
                $("#divSearchData").show();
                //if (json.data.length <= 2) {
                //    $("#divCreateNew").show();
                //}
                //else {
                //    $("#divSearchData").show();
                //}
            },
            "columnDefs": columns,
            "aoColumns": aoColumns
        });
    }

    $("#btnSearch").click(function () {
        hideResultArea();
        var SearchParamsList = [];

        $("#SearchParams").find("input").each(function () {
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
            { "targets": 0, "title": "Agent Name" },
            { "targets": 1, "title": "Interaction Date" },
            { "targets": 2, "title": "Detail", "className": "dt-head-center dt-body-center" }//,
            /*{ "targets": 4, "title": "Percentage" },
            { "targets": 16, "title": "Record ID" }*/
        ];

        var aoColumns = [
            { "mDataProp": "AgentName" },
            {
                mRender: function (data, type, row) {
                    var interactionDate = row["InteractionDate"];
                    interactionDate = getDateValue(interactionDate);
                    return interactionDate;
                }
            },
            {
                mRender: function (data, type, row) {
                    return '<a id="aLinkToDetailPage" href="/CallInteractions/Add?callInteractionId=' + row["CallInteraction_ID"] + '">' +
                        '<span style="font-weight: bold;">+</span>' +
                        '</a >';
                }
            }//,
            /*{ "mDataProp": "Zip" },
            { "mDataProp": "Zip" }*/
        ];

        var table = $('#tblCallInteractions').DataTable({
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
                "url": "CallInteractions/GetData",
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
                //    "success": function (response, textStatus, jqXHR) {
                //    },
                //    "failure": function (jqXHR, textStatus, errorThrown) {
                //    },
                //    "error": function (jqXHR, textStatus, errorThrown) {
                //    }
            },
            "initComplete": function (settings, json) {
                $("#divSearchData").show();
                //$("#tblCustomerDetails").show();
                //if (json.data.length <= 2) {
                //    $("#divCreateNew").show();
                //}
                //else {
                //    $("#divSearchData").show();
                //}
            },
            "columnDefs": columns,
            "aoColumns": aoColumns
        });

        //var things = JSON.stringify({ 'searchParams': SearchParamsList });

        //$.ajax({
        //    contentType: 'application/json; charset=utf-8',
        //    type: 'POST',
        //    url: '/CallInteractions/Search',
        //    data: things, //JSON.stringify({ 'searchParams': SearchParamsList }),
        //    //dataType: 'json',
        //    success: function (response, textStatus, jqXHR) {
        //    },
        //    failure: function (jqXHR, textStatus, errorThrown) {
        //    },
        //    error: function (jqXHR, textStatus, errorThrown) {
        //    },
        //    complete: function () {
        //        $("#divCreateNew").show();
        //    }
        //})
    });

    $("#btnReset").click(function () {
        $("#formCallInteractions_Search").trigger('reset');

        // if customer detail grid is populated, destroy it first
        if ($.fn.DataTable.isDataTable('#tblCallInteractions')) {
            $('#tblCallInteractions').DataTable().destroy();
            $('#tblCallInteractions').empty();
        }

        // hide result area
        hideResultArea();
    });
});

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

function hideResultArea() {
    // hide search data container
    $("#divSearchData").hide();
    //// hide create-new container
    //$("#divCreateNew").hide();
    //// hide customer leads container
    //$("#divCustomerLeadsData").hide();
}
