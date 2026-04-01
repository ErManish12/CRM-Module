$(document).ready(function () {
    $("#formSales_Manage").validate({
        rules: {
            HICN_MBI: {
                required: true
            }//,
            //ConfirmationNumber: {
            //    required: true
            //}
        },
        messages: {
            HICN_MBI: "Please enter a valid Medicare Number."//,
            //ConfirmationNumber: "Please enter a valid Effective Date.",
        }
    });

    $("#formSales_Manage").submit(function (event) {
        event.preventDefault();
    })

    var submitButton = $("#btnSubmit");
    if (submitButton.length > 0) {
        $("#btnSubmit").click(function () {
            submitButtonClick("edit");
        });
    }

    //$("#Status").chosen({
    //    inherit_select_classes: true,
    //    placeholder_text_single: "Select a status",
    //    width: "60%"
    //});

    //$("#btnReset").click(function () {
    //    //$("#formCustDetail_Manage").trigger("reset");
    //    $("#formCustQuotation_Manage")[0].reset();
    //})

    var startFromSeaarch = getUrlParameter('module');
    if (startFromSeaarch) {
        $("#liCustomer").hide();
        $("#liLead").hide();
        $("#liInteraction").hide();
        //$("#liQuotation").hide();
    }

    $("#liSubmitQuote").attr('class', 'list-group-item list-group-item-warning');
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

function getData() {
    var planType = $("#PlanType").val();
    var hicn_mbi = $("#HICN_MBI").val();
    var contractNumber = $("#ContractNumber").val();
    var pbpNumber = $("#PBPNumber").val();
    var confirmationNumber = $("#ConfirmationNumber").val();
    var policyNumber = $("#PolicyNumber").val();
    //var copayBase_Riders = $("#SubmitStatus").val();
    //var quoted_Rate = $("#Quoted_Rate").val();
    //var coverage_Amount = $("#Coverage_Amount").val();
    //var snp = $("#SNP").val();
    //var status = $("#Status").val();

    var model = {
        PlanType: planType,
        HICN_MBI: hicn_mbi,
        ContractNumber: contractNumber,
        PBPNumber: pbpNumber,
        ConfirmationNumber: confirmationNumber,
        PolicyNumber: policyNumber
    }

    return model;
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

function validate(model) {

}

function submitButtonClick(mode) {
    if ($("#formSales_Manage").valid()) {
        var model = getData();
        var isDone = false;
        var message = '';
        var route = '';
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'POST',
            url: '/Sales/Save',
            data: JSON.stringify(model),
            //dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                if (response.rowCount >= 0) {
                    message = response.status + ". Generated Enrollment-ID is " + response.description + ". You will now be redirected to landing page";
                    isDone = true;
                        route = '/Login/Index';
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

            },
            complete: function () {
                //alert(message);
                if (isDone) {
                    if (route !== '') {
                        window.location.href = route;
                    }
                }
            }
        })
    }
}