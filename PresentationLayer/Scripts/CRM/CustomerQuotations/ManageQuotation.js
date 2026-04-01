$(document).ready(function () {
    $("#formCustQuotation_Manage").validate({
        rules: {
            Carrier: {
                required: true
            },
            Effective_Date: {
                required: true
            },
            Plan_Name: {
                required: true
            },
            Quoted_PlanType: {
                required: true
            },
            Quoted_PolicyType: {
                required: true
            },
            Quoted_Rate: {
                required: true
            },
            SNP: {
                required: true
            },
            Status: {
                required: true
            }
        },
        messages: {
            Carrier: "Please enter a valid Carrier.",
            Effective_Date: "Please enter a valid Effective Date.",
            Plan_Name: "Please enter a valid Plan Name.",
            Quoted_PlanType: "Please enter a valid Quoted Plan Type.",
            Quoted_PolicyType: "Please enter a valid Quoted Policy Type.",
            Quoted_Rate: "Please enter a valid Quoted Rate.",
            SNP: "Please enter a valid SNP.",
            Status: "Please enter a valid Status."
        },
        ignore: [] //this will allow validation to act on chosen dropdowns as well
    });

    $("#formCustQuotation_Manage").submit(function (event) {
        event.preventDefault();
    })

    var nextButton = $("#btnNext");
    var submitButton = $("#btnSubmit");

    if (submitButton.length > 0) {
        $("#btnSubmit").click(function () {
            submitButtonClick("edit");
        });
    }
    else if (nextButton.length > 0) {
        $("#btnNext").click(function () {
            submitButtonClick("new");
        });
    }

    $("#Status").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "60%"
    });

    $('#Status').on('change', function (evt, params) {
        statusChanged(evt, params);
    });

    //var startFromSeaarch = getUrlParameter('module');
    //if (startFromSeaarch) {
    //    //$("#liCustomer").hide();
    //    //$("#liLead").hide();
    //    //$("#liInteraction").hide();
    //    //$("#liQuotation").hide();
    //}

    //var custQuoteId = getUrlParameter('custQuoteId');
    //if (custQuoteId !== false) {
    //    $("#liQuotation").attr('class', 'list-group-item list-group-item-warning');
    //}
    //else {
    //    $("#liQuotation").attr('class', 'list-group-item list-group-item-warning');
    //}

    //var custDetailId = getUrlParameter('custDetailId');
    //if (custDetailId !== false) {
    //    var model = [];
    //    $.ajax({
    //        type: 'POST',
    //        url: '/CustomerDetails/Find',
    //        data: { 'custDetailId': custDetailId },
    //        dataType: 'json',
    //        success: function (response, textStatus, jqXHR) {
    //            model = $.parseJSON(response.data);
    //        },
    //        failure: function (jqXHR, textStatus, errorThrown) {
    //        },
    //        error: function (jqXHR, textStatus, errorThrown) {
    //        },
    //        complete: function () {
    //            var strDob = getDateValue(model.DOB);
    //            if (strDob !== "") {
    //                $("#DOB").val(strDob);
    //            }
    //            var strPartAEffectiveDate = getDateValue(model.PartA_EffectiveDate);
    //            if (strPartAEffectiveDate !== "") {
    //                $("#PartA_EffectiveDate").val(strPartAEffectiveDate);
    //            }
    //            var strPartBEffectiveDate = getDateValue(model.PartB_EffectiveDate);
    //            if (strPartBEffectiveDate !== "") {
    //                $("#PartB_EffectiveDate").val(strPartBEffectiveDate);
    //            }

    //            $("#Gender").val(model.Gender);
    //            $("#Gender").trigger("chosen:updated");
    //            $("#ContactPreference").val(model.ContactPreference);
    //            $("#ContactPreference").trigger("chosen:updated");
    //        }
    //    })
    //}

    $("#btnReset").click(function () {
        //$("#formCustDetail_Manage").trigger("reset");
        $("#formCustQuotation_Manage")[0].reset();
    })

    $("#liQuotation").prevAll().attr('class', 'list-group-item list-group-item-success');
    $("#liCallback").attr("class", "list-group-item list-group-item-secondary")
    $("#liCallback").attr("style", "text-decoration: line-through")
    $("#liQuotation").attr('class', 'list-group-item list-group-item-warning');
    $("#liQuotation").nextAll().attr('class', 'list-group-item list-group-item-secondary');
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

function statusChanged(evt, params) {
    var statusCode = $("#Status").val();
    if (statusCode === "DS001" || statusCode === "DS003") //DS001 - Quotation provided, DS003 - Not Interested; in both cases the flow will save and redirect back to landing page
        $("#btnNext").attr("value", "Submit");
    else
        $("#btnNext").attr("value", "Next");
}

function getData() {
    var effectiveDate = $("#Effective_DateString").val();
    var planName = $("#Plan_Name").val();
    var quoted_PlanType = $("#Quoted_PlanType").val();
    var quoted_PolicyType = $("#Quoted_PolicyType").val();
    var carrier = $("#Carrier").val();
    var riders = $("#Riders").val();
    var copayBase_Riders = $("#CopayBase_Riders").val();
    var quoted_Rate = $("#Quoted_Rate").val();
    var coverage_Amount = $("#Coverage_Amount").val();
    var snp = $("#SNP").val();
    var status = $("#Status").val();

    var model = {
        Effective_DateString: effectiveDate,
        Plan_Name: planName,
        Quoted_PlanType: quoted_PlanType,
        Quoted_PolicyType: quoted_PolicyType,
        Carrier: carrier,
        Riders: riders,
        CopayBase_Riders: copayBase_Riders,
        Quoted_Rate: quoted_Rate,
        Coverage_Amount: coverage_Amount,
        SNP: snp,
        Status: status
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
    if ($("#formCustQuotation_Manage").valid()) {
        var model = getData();
        var isDone = false;
        var message = '';
        var route = '';
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'POST',
            url: '/CustomerQuotations/Save',
            data: JSON.stringify(model),
            //dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                if (response.rowCount >= 0) {
                    message = response.status;
                    isDone = true;
                    var statusFlag = model.Status;
                    var callInteractionId = response.callInteractionId;
                    var quoteID = response.description;
                    if (statusFlag === "DS001") {
                        //DS001 = 'Quotation provided'
                        route = '/Login/Index';
                        message = response.status + ". Your quotation ID is " + quoteID + ". You will now be redirected to the landing page";
                    }
                    else if (statusFlag === "DS002") {
                        //DS002 = 'Callback scheduled'
                        route = '/ScheduledCallbacks/Add?callInteractionId=' + callInteractionId;
                        message += ". Your quotation ID is " + quoteID + ". You will now be redirected to add a Callback";
                    }
                    else if (statusFlag === "DS003") {
                        //DS003 = 'Not interested'
                        route = '/Login/Index';
                        message += ". Thank you for updating the customer response. You will now be redirected to landing page";
                    }
                    else if (statusFlag === 'DS004') {
                        //DS004 = 'Enrolled'
                        route = '/Sales/Add';
                        message += ". You will now be redirected to final page to confirm and submit the details";
                    }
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
                //return false;
            }
        })
    }
}