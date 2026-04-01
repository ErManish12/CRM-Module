
$(document).ready(function () {

    var columns = [

        { "targets": 0, "title": "Campaign Name", "align": "center", "width": "14%" },
        { "targets": 1, "title": "Campaign Type", "align": "center", "width": "14%" },
        { "targets": 2, "title": "Waves", "align": "center", "width": "5%" },
        { "targets": 3, "title": "Start Date", "align": "center", "width": "14%" },
        { "targets": 4, "title": "Project Owner", "align": "center", "width": "14%" },
        { "targets": 5, "title": "Stakeholder", "align": "center", "width": "14%" },
        { "targets": 6, "title": "Sample Selection", "align": "center", "width": "14%" },
        { "targets": 7, "title": "Edit", "align": "center", "width": "5%" },
        { "targets": 8, "title": "View", "align": "center", "width": "5%" }
    ];

    var aoColumns = [
        //            { "mDataProp": "Campaign_ID" },
        { "mDataProp": "Campaign_Name" },
        { "mDataProp": "Campaign_Type" },
        { "mDataProp": "Waves" },
        {
            mRender: function (data, type, row) {
                var date = row["Start_Date"];
                return getDateValue(date);
            }
        },
        { "mDataProp": "Project_Owner" },
        //{
        //    mRender: function (data, type, row) {
        //        return row["Project_Owner"];
        //    }
        //},
        //{
        //    mRender: function (data, type, row) {
        //        return row["Stakeholder"];
        //    }
        //},
        { "mDataProp": "Stakeholder" },
        { "mDataProp": "Sample_Selection" },
        /*
        {
            mRender: function (data, type, row) {
                return `<a href="/Campaign/EditBasicDetails?campaignID=${row["Campaign_ID"]}">  <svg width = "1em" height = "1em" viewBox = "0 0 16 16" class="bi bi-pen-fill" fill = "currentColor" xmlns = "http://www.w3.org/2000/svg" > ' +
                    '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
                    '</svg></a >`;

                //'<a id="aLinkToDetailPage" href="/CustomerDetails/Open?custDetailId=' + row["CustDetail_ID"] +
                //    (isEditMode ? "&mode=Edit" : "") + '&start=CustomerSearch\"' + ">" +
                //    '<svg width= "1em" height= "1em" viewBox= "0 0 16 16" class="bi bi-pen-fill" fill= "currentColor" xmlns= "http://www.w3.org/2000/svg" >' +
                //    '<path fill-rule="evenodd" d="M13.498.795l.149-.149a1.207 1.207 0 1 1 1.707 1.708l-.149.148a1.5 1.5 0 0 1-.059 2.059L4.854 14.854a.5.5 0 0 1-.233.131l-4 1a.5.5 0 0 1-.606-.606l1-4a.5.5 0 0 1 .131-.232l9.642-9.642a.5.5 0 0 0-.642.056L6.854 4.854a.5.5 0 1 1-.708-.708L9.44.854A1.5 1.5 0 0 1 11.5.796a1.5 1.5 0 0 1 1.998-.001z"></path>' +
                //    '</svg >' +
                //    '</a >';
            }
        },
        {
            mRender: function (data, type, row) {

                return '<a href="#"> View</a >';
                //'<a id="aLinkToCustLeads" href="javascript:showCustLeads(' + row["CustDetail_ID"] + ')">' +
                //    '<svg class="svg-icon search-icon" aria-labelledby="title desc" role="img" xmlns="http://www.w3.org/2000/svg" viewBox = "0 0 19.9 19.7">' +
                //    '<title id = "title" > Search Icon</title ><desc id="desc">A magnifying glass icon.</desc>' +
                //    '<g class="search-path" fill="none" stroke="#848F91">' +
                //    '<path stroke-linecap="square" d="M18.5 18.3l-5.4-5.4" /><circle cx="8" cy="8" r="7" />' +
                //    '</g >' +
                //    '</svg > ' +
                //    '</a >';
            }
        }
        */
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
            "url": "/Campaign/GetAllCampaignCustomerBasicDetails",
            //"data": {
            //    'campaignName': campaignName,
            //    'campaignType': campaignType,
            //    'start_Date': start_Date
            //},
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
                $("#divCustomerData").hide();
            }
            else {
                $("#divCreateNew").hide();
                $("#divCustomerData").show();
            }
        },
        "columnDefs": columns,
        "aoColumns": aoColumns
    });

    
});