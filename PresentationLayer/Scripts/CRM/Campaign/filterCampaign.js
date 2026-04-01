

var state = null;
var product = null;
var decile = null;
var tenure = null;
$(document).ready(function () {
    if (CheckUrlSubstring('EditBasicDetails') != null) {
        $('#Criteria_State').prop('disabled', true).trigger("chosen:updated");
        $('#Criteria_Product').prop('disabled', true).trigger("chosen:updated");
        $('#Criteria_Decile').prop('disabled', true).trigger("chosen:updated");
        $('#Criteria_Tenure').prop('disabled', true).trigger("chosen:updated");
    }
    else {
        $('#Criteria_State').val($("#hdnState").val().split(',')).trigger("chosen:updated");
        $('#Criteria_Product').val($("#hdnProduct").val().split(',')).trigger("chosen:updated");
        $('#Criteria_Decile').val($("#hdnDecile").val().split(',')).trigger("chosen:updated");
        $('#Criteria_Tenure').val($("#hdnTenure").val().split(',')).trigger("chosen:updated");

    }
    $.validator.setDefaults({ ignore: ":hidden:not(select)" });

    $("#btnPrevious").click(function () {
        window.location.href = `/Campaign/EditBasicDetails?campaignID=${$("#hdnCampaign_ID").val()}`;
        //window.history.back();
    });


    $("#campaign_filterCriteria").validate({
        rules: {
            Customer_TableName: "required"//,
            //Criteria_State: "required",
            //Criteria_Product: "required",
            //Criteria_Decile: "required",
            //Criteria_Tenure: "required",
        },
        messages: {
            Customer_TableName: "Please select Campaign Table Name"//,
            //Criteria_State: "Please select Customer State",
            //Criteria_Product: "Please select Product",
            //Criteria_Decile: "Please select Decile",
            //Criteria_Tenure: "Please enter a Tenure.",
        }
    });

    //$('#filter2').css("display", "none");

    $("#campaign_filterCriteria").submit(function (event) {
        event.preventDefault();
    });

    $("#Customer_TableName").chosen({
        inherit_select_classes: true,
        width: "100%"
    });

    $("#Criteria_State").chosen({
        inherit_select_classes: true,
        max_selected_options: 5,
        width: "100%"
    });

    $("#Criteria_Product").chosen({
        inherit_select_classes: true,
        max_selected_options: 5,
        width: "100%"
    });

    $("#Criteria_Tenure").chosen({
        inherit_select_classes: true,
        max_selected_options: 5,
        width: "100%"
    });

    $("#Criteria_Decile").chosen({
        inherit_select_classes: true,
        max_selected_options: 5,
        width: "100%"
    });
    /*
    $("#radioCheck input[name='filter']").change(function () {
        if ($('#uploadfilter').is(':checked')) {
            $('#filter1').css("display", "block");
            $('#filter2').css("display", "none");
        }
        else {
            $('#filter1').css("display", "none");
            $('#filter2').css("display", "block");
        }

    });
    */
    $('#Customer_TableName').on('change', function (evt, params) {
        customerSelectionChanged(evt, params);
    });

    $('#Criteria_State').on('change', function (evt, params) {
        state = $("#Criteria_State option:selected").map(function () {
            return $(this).val();
        });
    });

    $('#Criteria_Product').on('change', function (evt, params) {
        product = $("#Criteria_Product option:selected").map(function () {
            return $(this).val();
        });
    });

    $('#Criteria_Decile').on('change', function (evt, params) {
        decile = $("#Criteria_Decile option:selected").map(function () {
            return $(this).val();
        });
    });

    $('#Criteria_Tenure').on('change', function (evt, params) {
        tenure = $("#Criteria_Tenure option:selected").map(function () {
            return $(this).val();
        });
    });

    $("#uploadSearchfilter").change(function () {
        var selectedText = $("#uploadSearchfilter").val();
        var extension = selectedText.split('.');
        if (extension[1] != "csv") {
            $("#uploadSearchfilter").focus();
            alert("Please choose a .csv file");
            return;
        }
    });

    $('#btnSubmit').click(function () {

        if ($('#hdnSample_Selection').val() == "SS002") {
            UploadCsv();
        } else {
            SaveCampaign();
        }
    });

});


function customerSelectionChanged(evt, params) {
    // getStateInfo();

}

function getStateInfo() {
    var frontDropdown = "";
    $.ajax({
        url: "/Campaign/GetCustStateInfo",
        type: "GET",
        dataType: 'json',
        success: function (response, textStatus, jqXHR) {

            $("#Criteria_State").empty();
            $("#Criteria_State").attr('disabled', false);
            $.each(response.data, function (key, val) {
                frontDropdown += "<option" + " value=" + val.StateShort + ">" + val.StateFull + "</option>";
            })

            $("#Criteria_State").append(frontDropdown).trigger('chosen:updated').css("width", "auto");
            $('#Criteria_State').prop('disabled', false).trigger("chosen:updated");
            $('#Criteria_Product').prop('disabled', false).trigger("chosen:updated");
            $('#Criteria_Decile').prop('disabled', false).trigger("chosen:updated");
            $('#Criteria_Tenure').prop('disabled', false).trigger("chosen:updated");
        },

        error: function () {
            //alert("An error occurred !");
        }
    });

}

function SaveCampaign() {
    if ($("#campaign_filterCriteria").valid()) {
        var Data = JSON.stringify({
            Campaign_ID: parseInt($("#hdnCampaign_ID").val()),
            Customer_TableName: $('#Customer_TableName').val(),
            Criteria_State: state === null ? $("#hdnState").val() : state.get().toString(),
            Criteria_Product: product === null ? $("#hdnProduct").val() : product.get().toString(),
            Criteria_Decile: decile === null ? $("#hdnDecile").val() : decile.get().toString(),
            Criteria_Tenure: tenure === null ? '' : tenure.get().toString(),
            TargetVolume: $('#TargetVolume').val() === '' ? 0 : $('#TargetVolume').val(),
        })
        //console.log(Data);
        //return;

        $.ajax({
            url: "/Campaign/SaveCampaign",
            type: "POST",
            data: Data,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                // var res = JSON.stringify(response);
                //console.log(res);
                var campaignType = getUrlParameter("campaignType");
                if (response.data == true) {

                    campaignId = response.campaignId;
                    window.location.href = `/Campaign/CustomerList?campaignID=${campaignId}&campaignType=${campaignType}`;
                }
            },
            failure: function (response) {
                alert(response);
            }
        });
    }


}

function UploadCsv() {
    var fileUpload = document.getElementById('uploadSearchfilter');
    if (fileUpload.value != null) {
        var uploadFile = new FormData();
        var files = $("#uploadSearchfilter").get(0).files;

        //Add the uploaded file content to the form data collection  
        if (files.length > 0) {
            uploadFile.append(files[0].name, files[0]);
            uploadFile.append("campaignId", parseInt($("#hdnCampaign_ID").val()));
            $.ajax({
                url: "/Campaign/csvFileUpload",
                contentType: false,
                processData: false,
                data: uploadFile,
                type: 'POST',
                success: function (result) {
                    // if (result.data) {
                    //alert("Successfully Added & processed");
                    campaignId = result.campaignId;
                    var campaignType = getUrlParameter("campaignType");
                    window.location.href = `/Campaign/CustomerList?campaignID=${campaignId}&campaignType=${campaignType}`;
                    //}
                }
            });
        }
    }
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

