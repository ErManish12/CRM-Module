$(document).ready(function () {
    var formValidator =
        $("#formScheduledCallbacks_Prerequisites").validate({
            rules: {
                CustDetail_ID: {
                    required: true
                },
                Campaign_ID: {
                    required: true
                },
                PlanID: {
                    required: true
                }
            },
            messages: {
                CustDetail_ID: "Please choose an existing Customer.",
                Campaign_ID: "Please choose a Campaign.",
                PlanID: "Please choose a Plan."
            }
        });

    $("#formScheduledCallbacks_Prerequisites").submit(function (event) {
        event.preventDefault();
    });

    $("#btnNext").hide();

    $("#CustDetail_ID").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "100%"
    });
    $("#Campaign_ID").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "100%"
    });
    $("#PlanID").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "100%"
    });

    $("#liCallback").prevAll().attr('class', 'list-group-item list-group-item-dark');
    $("#liCustomer").attr("style", "text-decoration: line-through")
    $("#liLead").attr("style", "text-decoration: line-through")
    $("#liInteraction").attr("style", "text-decoration: line-through")
    $("#liCallback").attr('class', 'list-group-item list-group-item-warning');
    $("#liCallback").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    //$("#liCustomer").hide();
    //$("#liLead").hide();
    //$("#liInteraction").hide();
    //$("#liCallback").attr('class', 'list-group-item list-group-item-warning');
    //$("#liQuotation").hide();
    //$("#liSubmitQuote").hide();

    setCustomerDropdown();

    $('#CustDetail_ID').on('change', function (evt, params) {
        customerSelectionChanged(evt, params);
    });

    $("#btnNext").click(function () {
        submitButtonClick("new");
    });
})

function setCustomerDropdown() {
    var frontDropdown = "";
    $.ajax({
        url: "/ScheduledCallbacks/FetchCustomers",
        type: "GET",
        //async: true,
        dataType: 'json',
        success: function (response, textStatus, jqXHR) {
            result = $.parseJSON(response.data);
            //frontDropdown += "<option value='null'>Choose</option>";
            $.each(result, function (i, data) {
                frontDropdown += "<option" + " value=" + data.CustDetail_ID + ">" + (data.LastName + ", " + data.FirstName) + " | Phone - " + data.Phone + " | Zip - " + data.Zip + "</option>";
            })
            $('#CustDetail_ID').append(frontDropdown).trigger('chosen:updated').css("width", "auto");
        },
        error: function () {
            //alert("An error occurred !");
        }
    });
}

function customerSelectionChanged(evt, params) {
    var customerDetails = $("#CustDetail_ID option:selected").text();
    var customerDetailParts = customerDetails.split("|");
    $("#CustomerName").val(customerDetailParts[0]);
    $("#CustomerPhone").val(customerDetailParts[1].replace('Phone - ',''));
    $("#CustomerAddressZip").val(customerDetailParts[2].replace('Zip - ', ''));

    if ($("#CustDetail_ID").val() !== "") {
        var custDetailID = $("#CustDetail_ID").val();
        setLeadsDropdown(custDetailID);
        $('#Campaign_ID').on('change', function (evt, params) {
            tfnSelectionChanged(evt, params);
        });
    }
}

function setLeadsDropdown(custDetailID) {
    var frontDropdown = "";
    $('#Campaign_ID').empty(); // this will ensure that the dropdown does not keep the existing items and empties its content before filling items
    $.ajax({
        url: "/ScheduledCallbacks/FetchOpenCustomerLeads",
        type: "GET",
        data: { 'custDetailID': custDetailID },
        //async: true,
        dataType: 'json',
        success: function (response, textStatus, jqXHR) {
            result = $.parseJSON(response.data);
            $("#hdnIsNewLead").val(response.newLead);
            if (!response.newLead) {
                //frontDropdown += "<option value='null'>Choose</option>";
                $.each(result, function (i, data) {
                    frontDropdown += "<option" + " value=" + data.CustLead_ID + ">" + data.Source_Campaign + " | TFN - " + data.Source_TFN + "</option>";
                })
            }
            else {
                $.each(result, function (i, data) {
                    frontDropdown += "<option" + " value=" + data.Campaign_ID + ">" + data.Source_Campaign + " | TFN - " + data.Source_TFN + "</option>";
                })
            }
            $('#Campaign_ID').append(frontDropdown);
            $('#Campaign_ID').val(-1).trigger('chosen:updated').css("width", "auto"); // this is to set the selected item as none and trigger the chosen:updated so that its attached handler can fire
        },
        error: function () {
            //alert("An error occurred !");
        }
    });
}

function tfnSelectionChanged(evt, params) {
    if ($("#Campaign_ID").val() !== "") {
        var custDetailID = $("#Campaign_ID").val();
        setPlanDropdown(custDetailID);
        $('#PlanID').on('change', function (evt, params) {
            planSelectionChanged(evt, params);
        });
    }
}

function setPlanDropdown(custDetailID) {
    var frontDropdown = "";
    $('#PlanID').empty(); // this will ensure that the dropdown does not keep the existing items and empties its content before filling items
    $.ajax({
        url: "/ScheduledCallbacks/FetchPlans",
        type: "GET",
        //data: { 'custDetailID': custDetailID },
        //async: true,
        dataType: 'json',
        success: function (response, textStatus, jqXHR) {
            result = $.parseJSON(response.data);
            //frontDropdown += "<option value='null'>Choose</option>";
            $.each(result, function (i, data) {
                frontDropdown += "<option" + " value=" + data.Key + ">" + data.Value + "</option>";
            })
            $('#PlanID').append(frontDropdown);
            $('#PlanID').val(-1).trigger('chosen:updated').css("width", "auto"); // this is to set the selected item as none and trigger the chosen:updated so that its attached handler can fire
        },
        error: function () {
            //alert("An error occurred !");
        }
    });
}

function planSelectionChanged(evt, params) {
    //var customerDetails = $("#PlanID option:selected").text();
    //var customerDetailParts = customerDetails.split("|");
    //$("#CustomerName").val(customerDetailParts[0]);
    //$("#CustomerPhone").val(customerDetailParts[1].replace('Phone - ', ''));
    //$("#CustomerAddressZip").val(customerDetailParts[2].replace('Zip - ', ''));

    if ($("#PlanID").val() !== "") {
        //var custDetailID = $("#Campaign_ID").val();
        //$("#PlanID").chosen({
        //    inherit_select_classes: true,
        //    placeholder_text_single: "Choose",
        //    width: "100%"
        //});

        //setPlanDropdown(custDetailID);

        //$('#PlanID').on('change', function (evt, params) {
        //    planSelectionChanged(evt, params);
        //});

        $("#btnNext").show();
    }
}

function submitButtonClick(mode) {
    if ($("#formScheduledCallbacks_Prerequisites").valid()) {
        var model = getData();
        var isDone = false;
        var message = '';
        var controller = '';
        var actionMethod = '';
        var params = '';
        var custLeadId, callInteractionId;
        var route = '';
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'POST',
            url: '/ScheduledCallbacks/SavePrerequisiteInfo',
            data: JSON.stringify(model),
            //dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                if (response.rowCount <= 0) {
                    isDone = false;
                    message = response.status + ". " + response.description;
                }
                else if (response.rowCount > 0) {
                    isDone = true;
                    message = response.status;
                    if (response.description.includes('|')) {
                        var parts = response.description.split('|');
                        callInteractionId = parts[0].split(':')[1];
                        custLeadId = parts[1].split(':')[1];
                    }
                    else {
                        custLeadId = model.CustLead_ID;
                        callInteractionId = response.description.split(':')[1];
                    }
                    controller = "ScheduledCallbacks";
                    actionMethod = "Add";
                    params = 'custLeadId=' + custLeadId + '&callInteractionId=' + callInteractionId;
                    var module = getUrlParameter('module');
                    if (module) {
                        params += '&module=' + module;
                    }
                    var addOnMsg = 'create a Callback';
                    message = response.status + '. You will be redirected to ' + addOnMsg;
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
                window.location.href = '/' + controller + '/' + actionMethod + '?' + params;
            }
        })
    }
}

function getData() {
    var custDetailID = $("#CustDetail_ID").val();
    var custLeadID = null;
    var sourceTFN = null;
    var isNewLead = $("#hdnIsNewLead").val();
    if (isNewLead === "false") {
        custLeadID = $("#Campaign_ID").val();
    }
    else {
        sourceTFN = $("#Campaign_ID").val();
    }
    var planID = $("#PlanID").val();

    var model = {
        CustDetail_ID: custDetailID,
        IsNewLead: isNewLead,
        CustLead_ID: custLeadID,
        Campaign_ID: sourceTFN,
        PlanID: planID,
    }

    return model;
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
