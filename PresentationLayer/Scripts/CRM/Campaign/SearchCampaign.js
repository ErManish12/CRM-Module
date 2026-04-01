
$(document).ready(function () {
    $("#Campaign_Type").chosen();
    $.validator.setDefaults({ ignore: ":hidden:not(select)" });

    hideResultArea();
    /*
    $("#formCampaignSearch").validate({
        rules: {
            Campaign_Type: { required: true },
            Start_Date: { required: true },
            chosen: "required"
        },
        messages: {
            Campaign_Type: "Please select a valid Campaign Type.",
            Start_Date: "Please enter a valid Start Date",
        }
    });*/

    $("#btnNewCampaign").click(function () {
        window.location.href = `/Campaign/basicdetails`;
    });

    $("#btnSearch").click(function () {
        var campaignName = $('#Campaign_Name').val();
        var campaignType = $('#Campaign_Type').val();
        var start_Date = $('#Start_Date').val();;

        if (!ValidateSearchCriteria(campaignName, campaignType, start_Date)) {
            var columns = [

                { "targets": 0, "title": "Campaign Name" },
                { "targets": 1, "title": "Campaign Type" },
                //{ "targets": 2, "title": "Wave" },
                { "targets": 2, "title": "Start Date" },
                //{ "targets": 4, "title": "Project Owner" },
                //{ "targets": 5, "title": "Stakeholder" },
                { "targets": 3, "title": "Sample Selection" },
                { "targets": 4, "title": "" },
                { "targets": 5, "title": "" }
            ];

            var aoColumns = [
                { "mDataProp": "Campaign_Name" },
                { "mDataProp": "Campaign_Type" },
                //{ "mDataProp": "Wave" },
                {
                    mRender: function (data, type, row) {
                        var date = row["Start_Date"];
                        return getDateValue(date);
                    }
                },
                //{ "mDataProp": "Project_Owner" },

                //{ "mDataProp": "Stakeholder" },
                { "mDataProp": "Sample_Selection" },
                {
                    mRender: function (data, type, row) {
                        return `<a href="/Campaign/EditBasicDetails?campaignID=${row["Campaign_ID"]}&campaignType=${row["Campaign_Type_Code"]}">  <svg width = "1em" height = "1em" viewBox = "0 0 16 16" class="bi bi-pen-fill" fill = "currentColor" xmlns = "http://www.w3.org/2000/svg" > ' +
                    '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
                    '</svg></a >`;
                    }
                },
                {
                    mRender: function (data, type, row) {
                        return `<a href="/Campaign/CustomerList?campaignID=${row["Campaign_ID"]}&campaignType=${row["Campaign_Type_Code"]}">View Campaign results</a >`;
                    }
                }
            ];

            $('#tblCampaignBasicDetails').DataTable({
                "lengthChange": false,
                "paging": true,
                "ordering": false,
                "filter": false,
                "destroy": true,
                "orderMulti": false,
                "serverSide": true,
                "Processing": true,
                //"searching": true,
                // "dom": 'Bfrtip',
                "ajax":
                {
                    "type": "POST",
                    "url": "/Campaign/GetAllCampaignBasicDetails",
                    "data": {
                        'campaignName': campaignName,
                        'campaignType': campaignType,
                        'start_Date': start_Date
                    },
                    "dataType": "json",
                    "dataSrc": function (json) {
                        if (json != "") {
                            jsonObj = $.parseJSON(json.data);
                        }
                        else { jsonObj = "[]"; }
                        return jsonObj;
                    }
                },
                "initComplete": function (settings, json) {
                    if (json.data.length <= 2) {
                        $("#divCreateNew").show();
                        $("#divSearchData").hide();
                    }
                    else {
                        $("#divCreateNew").hide();
                        $("#divSearchData").show();
                    }
                },
                "columnDefs": columns,
                "aoColumns": aoColumns
            });

        }

    });

    var recordType = getUrlParameter("recordType");
    if (recordType) {
        $('#Campaign_Type').val(recordType).trigger('chosen:updated');
        $("#btnSearch").click();
    }
});



function hideResultArea() {
    // hide search data container
    $("#divSearchData").hide();
    // hide create-new container for customer
    $("#divCreateNew").hide();

}
function ValidateSearchCriteria(campaignName, campaignType, start_Date) {
    //console.log(campaignName + '/' + campaignType + '/' + start_Date);
    if (campaignName == '' && campaignType == '' && start_Date == '') {

        alert('Please select at-least one search criteria');
        return true;
    }
    else
        return false;
}