/// <reference path="basicdetails.js" />

$(document).ready(function () {
    bindDatatable();
    /*
    $('#tblCampaignFilterCustomerList').DataTable({
       // "lengthChange": false,
       // "paging": true,
        "ordering": false,
        "filter": false,
        "destroy": true,
        //"orderMulti": false,
        //    "serverSide": true,
        //"Processing": true,
        "scrollX": true,
        //"scrollY": true,
        "paging": true,
        "pageLength":10,
        "pagingType":"simple",
        info: true,
        //"paging": true,
    });*/

    $("#Campaign_CustomerList").submit(function (event) {
        event.preventDefault();
    });
    $('#btnSave').click(function () {
        var campaignID = $("#hdnCampaign_ID").val();
        //console.log(campaignID);

        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'POST',
            url: '/Campaign/SaveCampaignCustomerList',
            data: JSON.stringify({ campaignID: campaignID }),
            dataType: 'json',
            success: function (response) {
                var res = JSON.stringify(response);
                console.log(res);
                //if (response.data == true) {

                campaignId = res.campaignId;
                // alert(campaignId);
                window.location.href = `/Login/Index`;
                //}
            },
            failure: function (response) {
                //alert(response);
            },
            error: function (jqXHR, textStatus, errorThrown) {
                //alert(textStatus + errorThrown);
            },
        });
    });
});
function bindDatatable() {
    var campaignID = $("#hdnCampaign_ID").val();
    var columns = [
        { "targets": 0, "title": "Customer Name" },
        { "targets": 1, "title": "Customer Address" },
        { "targets": 2, "title": "Customer City" },
        { "targets": 3, "title": "Customer State" },
        { "targets": 4, "title": "Customer Zipcode" },
        { "targets": 5, "title": "Customer Phone" },
        { "targets": 6, "title": "Customer Email" },
        { "targets": 7, "title": "Customer Type" },
        { "targets": 8, "title": "Opt-In" },
        { "targets": 9, "title": "Product" },
        { "targets": 10, "title": "Decile" },
        { "targets": 11, "title": "Tenure" },
        { "targets": 12, "title": "Mail Preview" }
    ];

    var aoColumns = [
        { "mDataProp": "Customer_Name" },
        { "mDataProp": "Customer_Address1" },
        { "mDataProp": "Customer_City" },
        { "mDataProp": "Customer_State" },
        { "mDataProp": "Customer_Zipcode" },
        { "mDataProp": "Customer_Phone" },
        { "mDataProp": "Customer_Email" },
        { "mDataProp": "CustomerTypeText" },
        { "mDataProp": "OptIn" },
        { "mDataProp": "Product" },
        { "mDataProp": "Decile" },
        { "mDataProp": "Tenure" },
        {
            mRender: function (data, type, row) {
                return '<a id="aLinkToPreview" href="javascript:showMailPreview(' + campaignID + ', ' + encodeURIComponent(JSON.stringify(row)) + ')">Preview</a >';
            }
        }
    ];

    $('#tblCampaignCustomerList').DataTable({
        "lengthChange": false,
        "paging": true,
        "ordering": false,
        "filter": false,
        "destroy": true,
        "orderMulti": false,
        "serverSide": true,
        "Processing": true,
        "scrollX": true,
        //"searching": true,
        // "dom": 'Bfrtip',
        "ajax":
        {
            "type": "POST",
            "url": "/Campaign/GetCampaignCustomerList",
            "data": {
                'campaignID': campaignID
            },
            "dataType": "json",
            "dataSrc": function (json) {
                if (json.data != "") {
                    jsonObj = $.parseJSON(json.data);
                }
                else { jsonObj = "[]"; }
                return jsonObj;
            }
        },
        "initComplete": function (settings, json) {
           // alert(json.data);

            if (json.recordsTotal <= 0) {
                $("#div_NoCustomer").show(); $("#divCustomerData").hide();
                $("#div_Save").hide();}
            else { $("#div_NoCustomer").hide(); $("#divCustomerData").show(); }

            var target = $("#hdntarget_volume").val();
            target = (target == '') ? 0 : parseInt(target);
            if (target <= json.recordsTotal) {
                $("#div_Save").show();
                $("#div_TargetMsg").hide();
            }
            else {
              
                $("#div_TargetMsg").show();
                $("#div_Save").hide();
            }
            
        },
        "columnDefs": columns,
        "aoColumns": aoColumns,
        "defaultContent":null
    });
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

function showMailPreview(campaignID, row) {
    //row = JSON.parse(decodeURIComponent(row));
    var campType = getUrlParameter("campaignType");
    var campaignCustomer = {
        Campaign_Type: campType,
        Campaign_ID: campaignID,
        //public string Campaign_Table { get; set; }        
        Customer_Name: row["Customer_Name"],
        Customer_Address1: row["Customer_Address1"],
        Customer_City: row["Customer_City"],
        Customer_State: row["Customer_State"],
        Customer_Zipcode: row["Customer_Zipcode"],
        Customer_Phone: row["Customer_Phone"],
        Customer_Email: row["Customer_Email"],
        //CustomerTypeText: row["CustomerType"],
        OptIn: row["OptIn"],
        Product: row["Product"],
        Decile: row["Decile"],
        Tenure: row["Tenure"],
        CustomerTypeText: row["CustomerTypeText"]
    }
    var custDetail = JSON.stringify(campaignCustomer);
    $.ajax({
        contentType: 'application/json; charset=utf-8',
        type: 'POST',
        url: '/Campaign/GetMailPreviewForCustomer',
        data: custDetail,
        //dataType: 'json',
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
}
