$(document).ready(function () {
    $("#SearchField1").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose Case Status",
        width: "100%"
    });

    hideResultArea();

    var mode = getUrlParameter('mode');
    if (mode === false || (mode !== false && mode !== "Edit")) {
        $("#liLead").attr('class', 'list-group-item list-group-item-warning');
        $("#liLead").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liLead").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
    else {
        $("#liLeadSearch").attr('class', 'list-group-item list-group-item-warning');
        $("#liLeadSearch").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liLeadSearch").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }

    $("#formCustLead_Search").submit(function (event) {
        event.preventDefault();
    })

    $("#btnSearch").click(function () {
        hideResultArea();

        var searchParam1Code = $("#SearchField1").val();
        //var searchParam1Value = $("#SearchField1Value").val();
        var SearchParamsList = [];
        if (searchParam1Code !== '') {
            SearchParamsList.push({ ParamGroup: 'CustLdSrchPrm2', ParamCode: 'CL003', ParamField: "", ParamVal: searchParam1Code });
        }

        //$("#SearchParams2").find("input").each(function () {
        //    var _paramCode = $(this)[0].id;
        //    var _paramVal = $(this).val();
        //    if (_paramVal !== '') {
        //        SearchParamsList.push({ ParamGroup: 'CustDtlSrchPrm2', ParamCode: _paramCode, ParamField: "", ParamVal: _paramVal });
        //    }
        //});

        if (SearchParamsList.length == 0) {
            alert('Please fill in a search param!');
            return;
        }

        var columns = [
            { "targets": 0, "title": "Status", "width": "5%" },
            { "targets": 1, "title": "Customer Name", "width": "15%" },
            { "targets": 2, "title": "Customer Zipcode", "width": "5%" },
            { "targets": 3, "title": "Source Campaign", "width": "15%" },
            { "targets": 4, "title": "Created Date", "width": "15%" },
            { "targets": 5, "title": "Last Updated Date", "width": "15%" },
            { "targets": 6, "title": "Edit", "align": "center", "width": "5%" }//,
            /*{ "targets": 4, "title": "Percentage" },
            { "targets": 5, "title": "Compliance Status" },
            { "targets": 6, "title": "Disposition" },
            { "targets": 7, "title": "Contact ID" },
            { "targets": 8, "title": "NewAni" },
            { "targets": 9, "title": "Call Date" },
            { "targets": 10, "title": "Call Duration" },
            { "targets": 11, "title": "Product" },
            { "targets": 12, "title": "Agent Name" },
            { "targets": 13, "title": "Manager" },
            { "targets": 14, "title": "Team Captain" },
            { "targets": 15, "title": "Assigned To" },
            { "targets": 16, "title": "Record ID" }*/
        ];

        var aoColumns = [
            {
                mRender: function (data, type, row) {
                    var statusString = '';
                    if (row["CaseStatusCode"] === 'OC002') {
                        statusString = "Closed";
                    }
                    else if (row["CaseStatusCode"] === 'OC001') {
                        statusString = "Open";
                    }

                    return statusString;
                }
            },
            { "mDataProp": "CustomerName" },
            { "mDataProp": "CustomerAddressZip" },
            { "mDataProp": "Source_Campaign" },
            { "mDataProp": "CreatedDateString" },
            { "mDataProp": "LastUpdateDateString" },
            {
                mRender: function (data, type, row) {
                    return '<a id="aLinkToDetailPage" href="/CustomerLeads/Add?custLeadId=' + row["CustLead_ID"] + '&custDetailId=null&mode=Edit&start=LeadSearch">' +
                            '<svg width= "1em" height= "1em" viewBox= "0 0 16 16" class="bi bi-pen-fill" fill= "currentColor" xmlns= "http://www.w3.org/2000/svg" >' +
                        '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
                        '</svg >' +
                        '</a >';
                }
            }//,
            /*{ "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" },
            { "mDataProp": "Zip" }*/
        ];

        var table = $('#tblCustomerLeads').DataTable({
            "lengthChange": false,
            "paging": true,
            "ordering": false,
            "filter": false,
            "destroy": true,
            "orderMulti": false,
            "serverSide": true,
            "Processing": true,
            "autoWidth": false,
            //"searching": true,
            //"dom": 'Bfrtip',
            "ajax":
            {
                "type": "POST",
                //"url": "/CustomerLeads/GetAnyUsingCustomerDetails",
                //"data": {
                //    'searchParams': SearchParamsList
                //},
                "url": "/CustomerLeads/GetLeadsByOtherParams",
                "data": {
                    'caseStatusCode': searchParam1Code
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
                if (json.wasCustomerFound) {
                    if (json.data.length <= 2) {
                        $("#tblCustomerDetails").hide();
                        $("#divCreateNew").show();
                    }
                    else {
                        $("#tblCustomerDetails").show();
                        $("#divSearchData").show();
                    }
                }
                else {
                    alert('No customer was found with the search filter given, for whom existing lead could be found. Please try with a different search filter');
                }
            },
            "columnDefs": columns,
            "aoColumns": aoColumns
        });

        //var things = JSON.stringify({ 'searchParams': SearchParamsList });
        //$.ajax({
        //    contentType: 'application/json; charset=utf-8',
        //    type: 'POST',
        //    url: '/CustomerDetails/Search',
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
        $("#formCustLead_Search").trigger('reset');

        //// if customer detail grid is populated, destroy it first
        //if ($.fn.DataTable.isDataTable('#tblCustomerDetails')) {
        //    $('#tblCustomerDetails').DataTable().destroy();
        //    $('#tblCustomerDetails').empty();
        //}
        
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
    // hide create-new container
    $("#divCreateNew").hide();
    //// hide customer leads container
    //$("#divCustomerLeadsData").hide();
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
