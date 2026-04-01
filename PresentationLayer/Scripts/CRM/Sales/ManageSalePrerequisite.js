$(document).ready(function () {
    /*$.validator.setDefaults({ignore: ":hidden:not(select)" });*/
    var formValidator =
        $("#formSales_Prerequisites").validate({
            rules: {
                CustDetail_ID: {
                    //required: {
                    //    depends: function (element) {
                    //        alert(!($("#IsNewCustomer").is(":checked")));
                    //        return !($("#IsNewCustomer").is(":checked"));
                    //    }
                    //}
                    required: true
                },
                FirstName: {
                    required: true
                },
                LastName: {
                    required: true
                },
                Phone: {
                    required: true
                },
                Zip: {
                    required: true
                },
                DOB: {
                    required: true
                },
                Medicare_Number: {
                    required: true
                },
                Campaign_ID: {
                    required: true
                },
                PlanID: {
                    required: true
                },
                Product: {
                    required: true
                },
                ContractNumber: {
                    required: true
                },
                PBPNumber: {
                    required: true
                },
                Coverage_Amount: {
                    required: true
                },
                Carrier: {
                    required: true
                },
                Effective_Date: {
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
            },
            messages: {
                CustDetail_ID: "Please select an existing customer to click on New Customer to create a new one.",
                FirstName: "Please enter a valid First Name.",
                LastName: "Please enter a valid Last Name.",
                Phone: "Please enter a valid Phone.",
                Zip: "Please enter a valid Zip.",
                DOB: "Please enter a valid DOB.",
                Medicare_Number: "Please enter a valid Medicare Number.",
                Campaign_ID: "Please enter a Campaign.",
                PlanID: "Please enter a valid Plan.",
                Product: "Please enter a valid Product.",
                ContractNumber: "Please enter a valid Contract Number.",
                PBPNumber: "Please enter a valid PBP Number.",
                Coverage_Amount: "Please enter a valid Coverage Amount.",
                Carrier: "Please enter a valid Carrier.",
                Effective_Date: "Please enter a valid Effective Date.",
                Quoted_PlanType: "Please enter a valid Plan Type.",
                Quoted_PolicyType: "Please enter a valid Policy Type.",
                Quoted_Rate: "Please enter a valid Quotation Rate.",
            },
            ignore: [] //this will allow validation to act on chosen dropdowns as well
        });

    $("#formSales_Prerequisites").submit(function (event) {
        event.preventDefault();
    });

    $("#btnNext").click(function () {
        submitButtonClick("new");
    });

    $("#btnReset").click(function () {
        //$("#formCustDetail_Manage").trigger("reset");
        $("#formSales_Prerequisites")[0].reset();
        $('#CustDetail_ID').val(-1).trigger('chosen:updated').css("width", "auto");
        $('#Campaign_ID').val(-1).trigger('chosen:updated').css("width", "auto");
        $('#PlanID').val(-1).trigger('chosen:updated').css("width", "auto");
    })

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

    setCustomerDropdown();

    $('#CustDetail_ID').on('change', function (evt, params) {
        customerSelectionChanged(evt, params, formValidator);
    });

    $("#DOB").on('blur', function (evt, params) {
        dobChanged(evt, params, formValidator);
    });

    $('#IsNewCustomer').on('change', function (evt) {
        customerTypeChanged(evt, formValidator);
    });

    $('#Campaign_ID').on('change', function (evt, params) {
        tfnSelectionChanged(evt, params, formValidator);
    });

    $('#Zip').on('blur', function (evt, params) {
        fillCityStateCountryFromZip(evt, params, formValidator);
    });

    $('#PlanID').on('change', function (evt, params) {
        planSelectionChanged(evt, params, formValidator);
    });

    $("#liEnrollment").prevAll().attr('class', 'list-group-item list-group-item-dark');
    $("#liCustomer").attr("style", "text-decoration: line-through")
    $("#liLead").attr("style", "text-decoration: line-through")
    $("#liInteraction").attr("style", "text-decoration: line-through")
    $("#liCallback").attr("style", "text-decoration: line-through")
    $("#liQuotation").attr("style", "text-decoration: line-through")
    $("#liEnrollment").attr('class', 'list-group-item list-group-item-warning');

    // empty the numeric fields as by default they show 0.00 as value
    $("#Quoted_Rate").val("");
    $("#Coverage_Amount").val("");
})

function setCustomerDropdown() {
    var frontDropdown = "";
    $.ajax({
        url: "/Sales/FetchCustomers",
        type: "GET",
        //async: true,
        dataType: 'json',
        success: function (response, textStatus, jqXHR) {
            result = $.parseJSON(response.data);
            //frontDropdown += "<option value='null'>Choose</option>";
            $.each(result, function (i, data) {
                frontDropdown += "<option" + " value=" + data.CustDetail_ID + ">" + (data.LastName + ", " + data.FirstName) + " | Zip-" + data.Zip + " | Phone-" + data.Phone + "</option>"; //" | Email-" + data.Email + " | DOB-" + data.DOB_string + " | Medicare No.-" + data.Medicare_Number + 
            })
            $('#CustDetail_ID').append(frontDropdown).trigger('chosen:updated').css("width", "auto");
        },
        error: function () {
            //alert("An error occurred !");
        }
    });
}

function customerSelectionChanged(evt, params, formValidator) {
    //formValidator.resetForm();
    var custDetailID = params.selected; //$("#CustDetail_ID option:selected").text();
    if (custDetailID != null)
        $("#hdnIsNewCustomer").val(false);
    $.ajax({
        url: "/Sales/FetchCustomerDetails",
        type: "GET",
        data: { 'custDetailId': custDetailID },
        dataType: 'json',
        success: function (response, textStatus, jqXHR) {
            result = $.parseJSON(response.data);
            $("#FirstName").val(result.FirstName);
            $("#MiddleName").val(result.MiddleName);
            $("#LastName").val(result.LastName);
            $("#Phone").val(result.Phone);
            $("#Email").val(result.Email);
            $("#Zip").val(result.Zip);
            $("#City").val(result.City);
            $("#State").val(result.State);
            $("#Country").val(result.Country);
            $("#DOB").val(result.DOB_string);
            $("#PartA_EffectiveDate").val(result.PartA_EffectiveDate_String);
            $("#Medicare_Number").val(result.Medicare_Number);
            if (result.Medicare_Number === "" || (result.Medicare_Number !== null && result.Medicare_Number !== undefined && (result.Medicare_Number.length < 11))) {
                $("#Medicare_Number").attr("readonly", false);
            }
            else {
                $("#Medicare_Number").attr("readonly", true);
            }
        },
        error: function () {
            //alert("An error occurred !");
        }
    });

    setLeadsDropdown(custDetailID, false);

    //$('#Campaign_ID').on('change', function (evt, params) {
    //    tfnSelectionChanged(evt, params);
    //});
}

function dobChanged(evt, params, formValidator) {
    formValidator.resetForm
    if ($("#DOB").val() !== "") {
        var dob = getDateValue($("#DOB").val());
        var dobDate = new Date(dob);
        var medicareAdate = new Date(dobDate.getFullYear() + 65, dobDate.getMonth(), dobDate.getDate());
        var medicareAdateStr = getDateValue(medicareAdate);
        $("#PartA_EffectiveDate").val(medicareAdateStr);
    }
}

function customerTypeChanged(evt, formValidator) {
    //formValidator.resetForm();
    var isNewCustomer = evt.currentTarget.checked;
    $("#hdnIsNewCustomer").val(isNewCustomer);
    if (isNewCustomer) {
        $('#CustDetail_ID').prop("readonly", true).trigger("chosen:updated");
        $("#FirstName").attr("readonly", false);
        $("#MiddleName").attr("readonly", false);
        $("#LastName").attr("readonly", false);
        $("#Phone").attr("readonly", false);
        $("#Email").attr("readonly", false);
        $("#Zip").attr("readonly", false);
        //$("#City").attr("disabled", false);
        //$("#State").attr("disabled", false);
        //$("#Country").attr("disabled", false);
        $("#DOB").attr("readonly", false);
        $("#PartA_EffectiveDate").attr("readonly", false);
        $("#Medicare_Number").attr("readonly", false);

        setLeadsDropdown(null, false);
        $('#Campaign_ID').on('change', function (evt, params) {
            tfnSelectionChanged(evt, params);
        });
    }
    else {
        $('#CustDetail_ID').prop("readonly", false).trigger("chosen:updated");
        $("#FirstName").attr("readonly", true);
        $("#MiddleName").attr("readonly", true);
        $("#LastName").attr("readonly", true);
        $("#Phone").attr("readonly", true);
        $("#Email").attr("readonly", true);
        $("#Zip").attr("readonly", true);
        //$("#City").attr("disabled", true);
        //$("#State").attr("disabled", true);
        //$("#Country").attr("disabled", true);
        $("#DOB").attr("readonly", true);
        $("#PartA_EffectiveDate").attr("readonly", true);
        $("#Medicare_Number").attr("readonly", true);

        setLeadsDropdown(null, true);
    }

    $("#FirstName").val('');
    $("#MiddleName").val('');
    $("#LastName").val('');
    $("#Phone").val('');
    $("#Email").val('');
    $("#Zip").val('');
    $("#City").val('');
    $("#State").val('');
    $("#Country").val('');
    $("#DOB").val('');
    $("#PartA_EffectiveDate").val('');
    $("#Medicare_Number").val('');
}

function setLeadsDropdown(custDetailID, emptyDropdown) {
    var frontDropdown = "";
    $('#Campaign_ID').empty();
    if (!emptyDropdown) {
        $.ajax({
            url: "/Sales/FetchOpenCustomerLeads",
            type: "GET",
            data: { 'custDetailID': custDetailID },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                result = $.parseJSON(response.data);
                $("#hdnIsNewLead").val(response.newLead);
                if (!response.newLead) {
                    $.each(result, function (i, data) {
                        frontDropdown += "<option" + " value=" + data.CustLead_ID + ">" + data.Source_Campaign + "</option>";
                    })
                }
                else {
                    $.each(result, function (i, data) {
                        frontDropdown += "<option" + " value=" + data.Campaign_ID + ">" + data.Source_Campaign + "</option>";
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
    else {
        $('#Campaign_ID').empty().append('<option></option>').trigger('chosen:updated').css("width", "auto");
    }
}

function tfnSelectionChanged(evt, params, formValidator) {
    //formValidator.resetForm();
    var custDetailID = params.selected; //$("#Campaign_ID").val();
    if (custDetailID !== "") {
        //$("#PlanID").chosen({
        //    inherit_select_classes: true,
        //    placeholder_text_single: "Choose",
        //    width: "100%"
        //});

        setPlanDropdown(custDetailID);

        //$('#PlanID').on('change', function (evt, params) {
        //    planSelectionChanged(evt, params);
        //});
    }
}

function setPlanDropdown(custDetailID) {
    var frontDropdown = "";
    $('#PlanID').empty();
    var result = null;
    $.ajax({
        url: "/Sales/FetchPlans",
        type: "GET",
        dataType: 'json',
        success: function (response, textStatus, jqXHR) {
            result = $.parseJSON(response.data);
        },
        error: function () {
            //alert("An error occurred !");
        },
        complete: function () {
            $.each(result, function (i, data) {
                frontDropdown += "<option" + " value=" + data.Key + ">" + data.Value + "</option>";
            })
            $('#PlanID').append(frontDropdown);
            $('#PlanID').val(-1).trigger('chosen:updated').css("width", "auto"); // this is to set the selected item as none and trigger the chosen:updated so that its attached handler can fire
        }
    });
}

function planSelectionChanged(evt, params, formValidator) {
    //formValidator.resetForm();
    if ($("#PlanID").val() !== "") {
        var planID = params.selected; //$("#CustDetail_ID option:selected").text();
        $.ajax({
            url: "/Sales/FetchPlanDetails",
            type: "GET",
            data: { 'planID': planID },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                result = $.parseJSON(response.data);
                //$("#CopayBase_Riders").val(result.CopayBase_Riders);
                $("#Coverage_Amount").val(result.Coverage);
                $("#Product").val(result.Product);
                $("#ContractNumber").val(result.ContractNumber);
                $("#PBPNumber").val(result.PBPNumber);
                $("#Carrier").val(result.Carrier);
                $("#Effective_Date").val(result.Effective_Date);
                $("#Quoted_PlanType").val(result.PlanType);
                $("#Quoted_PolicyType").val(result.PolicyType);
                $("#Quoted_Rate").val(result.Rate);
            },
            error: function () {
                //alert("An error occurred !");
            }
        });

        $("#btnNext").show();
    }
}

function submitButtonClick(mode) {
    if ($("#formSales_Prerequisites").valid()) {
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
            url: '/Sales/SubmitAdhocSale',
            data: JSON.stringify(model),
            //dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                var result = $.parseJSON(response.data);
                if (result.rowCount <= 0) {
                    isDone = false;
                    message = response.status + ". " + response.description;
                }
                else if (result.RowCount > 0) {
                    isDone = true;
                    message = result.Status;
                    saleId = result.Description;
                    //if (response.description.includes('|')) {
                    //    var parts = response.description.split('|');
                    //    callInteractionId = parts[0].split(':')[1];
                    //    custLeadId = parts[1].split(':')[1];
                    //}
                    //else {
                    //    custLeadId = model.CustLead_ID;
                    //    callInteractionId = response.description.split(':')[1];
                    //}

                    //controller = "ScheduledCallbacks";
                    //actionMethod = "Add";
                    //params = 'custLeadId=' + custLeadId + '&callInteractionId=' + callInteractionId;
                    //var addOnMsg = 'create a Callback';
                    //message = response.status + '. You will be redirected to ' + addOnMsg;
                    message = "Added successfully. Enrollment-Id is " + saleId + ". You will now be redirected to landing page."
                    controller = "Login";
                    actionMethod = "Index";
                    //alert(message);
                    window.location.href = '/' + controller + '/' + actionMethod;
                }
            },
            failure: function (jqXHR, textStatus, errorThrown) {
                isDone = false;
                message = response.status + ". " + response.description;
            },
            error: function (jqXHR, textStatus, errorThrown) {

            }//,
            //complete: function () {
            //    message = "Added successfully. You will now be redirected to landing page."
            //    controller = "Login";
            //    actionMethod = "Index";
            //    alert(message);
            //    window.location.href = '/' + controller + '/' + actionMethod;
            //}
        })
        //    message = "Added successfully. You will now be redirected to landing page."
        //    controller = "Login";
        //    actionMethod = "Index";
        //    alert(message);
        //    window.location.href = '/' + controller + '/' + actionMethod;
    }
}

function fillCityStateCountryFromZip(evt, params) {
    var zipCode = $("#Zip").val();
    if (zipCode !== "") {
        var stateVal, cityVal, countryVal;
        $.ajax({
            type: 'Get',
            url: '/Sales/GetZipInfo',
            data: { 'zipCode': zipCode },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                stateVal = response.state;
                cityVal = response.city;
                countryVal = response.country;
            },
            failure: function (jqXHR, textStatus, errorThrown) {
            },
            error: function (jqXHR, textStatus, errorThrown) {
            },
            complete: function () {
                $("#State").val(stateVal);
                $("#City").val(cityVal);
                $("#Country").val(countryVal);
            }
        })
    }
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

function getData() {
    var custDetailID = null;
    var custFirstName = null, custMiddleName = null, custLastName = null, custPhone = null, custEmail = null, custZip = null,
        custCity = null, custState = null, custCountry = null, custDOB = null, custPartAEffective = null, custMedicareNumber = null;
    var custLeadID = null;
    var campaignID = null;
    var isNewCustomer = $("#hdnIsNewCustomer").val();
    if (isNewCustomer === "false") {
        custDetailID = $("#CustDetail_ID").val();
    }
    else {
        custFirstName = $("#FirstName").val();
        custMiddleName = $("#MiddleName").val();
        custLastName = $("#LastName").val();
        custPhone = $("#Phone").val();
        custCity = $("#City").val();
        custState = $("#State").val();
        custCountry = $("#Country").val();
        custEmail = $("#Zip").val();
        custDOB = $("#DOB").val();
        custPartAEffective = $("#PartA_EffectiveDate").val();
        custMedicareNumber = $("#Medicare_Number").val();
    }
    var isNewLead = $("#hdnIsNewLead").val();
    if (isNewLead === "false") {
        custLeadID = $("#Campaign_ID").val();
    }
    else {
        campaignID = $("#Campaign_ID").val();
    }
    var planID = $("#PlanID").val();
    var product = null, contractNumber = null, pbpNumber = null, carrier = null, copaybase_Riders = null, coverage_amt = null, effective_Date = null,
        quoted_PlanType = null, quoted_PolicyType = null, quoted_Rate = null, snp = null;
    product = $("#Product").val();
    contractNumber = $("#ContractNumber").val();
    pbpNumber = $("#PBPNumber").val();
    carrier = $("#Carrier").val();
    copaybase_Riders = $("#CopayBase_Riders").val();
    coverage_amt = $("#Coverage_Amount").val();
    effective_Date = $("#Effective_Date").val();

    var model = {
        IsNewCustomer: isNewCustomer,
        CustDetail_ID: custDetailID,
        FirstName: custFirstName,
        MiddleName: custMiddleName,
        LastName: custLastName,
        Zip: custZip,
        City: custCity,
        State: custState,
        Country: custCountry,
        Phone: custPhone,
        Email: custEmail,
        DOB: custDOB,
        PartA_EffectiveDate: custPartAEffective,
        Medicare_Number: custMedicareNumber,
        IsNewLead: isNewLead,
        CustLead_ID: custLeadID,
        Campaign_ID: campaignID,
        PlanID: planID,
        Product: product,
        ContractNumber: contractNumber,
        PBPNumber: pbpNumber,
        Carrier: carrier,
        CopayBase_Riders: copaybase_Riders,
        Coverage_Amount: coverage_amt,
        Effective_Date: effective_Date,
        Quoted_PlanType: quoted_PlanType,
        Quoted_PolicyType: quoted_PolicyType,
        Quoted_Rate: quoted_Rate,
        SNP: snp
    }

    return model;
}
