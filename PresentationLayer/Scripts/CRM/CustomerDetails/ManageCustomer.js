$(document).ready(function () {
    $("#formCustDetail_Manage").validate({
        rules: {
            FirstName: {
                required: true
            },
            LastName: {
                required: true
            },
            Phone: {
                required: true,
                minlength: 10,
                maxlength: 10
            },
            Zip: {
                required: true,
                minlength: 5
            },
            Email: {
                email: true
            },
            DOB: {
                required: true
            },
            PartA_EffectiveDate: {
                required: true
            }
        },
        messages: {
            FirstName: "Please enter a valid First Name.",
            LastName: "Please enter a valid Last Name.",
            Phone: "Please enter a valid Phone.",
            Zip: "Please enter a valid Zip.",
            Email: "Please enter a valid Email.",
            DOB: "Please enter a valid DOB.",
            PartA_EffectiveDate: "Please enter a valid Effective Date for Medicare Part A."
        }
    });

    $("#formCustDetail_Manage").submit(function (event) {
        event.preventDefault();
    });

    $("#Gender").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "50%"
    });

    $("#ContactPreference").chosen({
        placeholder_text_single: "Choose",
        inherit_select_classes: true
    });

    $("#Smoker").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "30%"
    });

    $("#Optout").chosen({
        inherit_select_classes: true,
        placeholder_text_single: "Choose",
        width: "30%"
    });

    if ($("#DOB").val() === "") {
        var dob = new Date(Date.now());
        var dob_temp = new Date(dob.getFullYear() - 65, dob.getMonth(), dob.getDate());
        var dobVal = getDateValue(dob_temp);
        $("#DOB").val(dobVal);
        var dobDate = new Date(dobVal);
        var medicareAdate = new Date(dobDate.getFullYear() + 65, dobDate.getMonth(), dobDate.getDate());
        var medicareAdateStr = getDateValue(medicareAdate);
        $("#PartA_EffectiveDate").val(medicareAdateStr);
        $("#PartB_EffectiveDate").val(medicareAdateStr);
    }

    $("#DOB").blur(function () {
        if ($("#DOB").val() !== "") {
            var dob = getDateValue($("#DOB").val());
            var dobDate = new Date(dob);
            var medicareAdate = new Date(dobDate.getFullYear() + 65, dobDate.getMonth(), dobDate.getDate());
            var medicareAdateStr = getDateValue(medicareAdate);
            $("#PartA_EffectiveDate").val(medicareAdateStr);
            $("#PartB_EffectiveDate").val(medicareAdateStr);
        }
    });

    $("#Zip").blur(function () {
        if ($("#Zip").val() !== "") {
            var zipCode = $("#Zip").val();
            var stateVal, cityVal, countryVal;
            $.ajax({
                type: 'POST',
                url: '/CustomerDetails/GetZipInfo',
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
    })

    $("#slideOpen").click(function () {
        $("#divOptionalFields").slideDown();
    })

    $("#slideClose").click(function () {
        $("#divOptionalFields").slideUp();
    })

    var nextButton = $("#btnNext");
    var submitButton = $("#btnSubmit");

    if (nextButton.length > 0) {
        $("#btnNext").click(function () {
            submitButtonClick("new");
        });
    }
    else if (submitButton.length > 0) {
        $("#btnSubmit").click(function () {
            submitButtonClick("edit");
        });
    }

    $("#divOptionalFields").slideUp();
    var custDetailId = getUrlParameter('custDetailId');
    if (custDetailId !== false) {
        var model = [];
        $.ajax({
            type: 'POST',
            url: '/CustomerDetails/Find',
            data: { 'custDetailId': custDetailId },
            dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                model = $.parseJSON(response.data);
            },
            failure: function (jqXHR, textStatus, errorThrown) {
            },
            error: function (jqXHR, textStatus, errorThrown) {
            },
            complete: function () {
                var strDob = getDateValue(model.DOB);
                if (strDob !== "") {
                    $("#DOB").val(strDob);
                }
                var strPartAEffectiveDate = getDateValue(model.PartA_EffectiveDate);
                if (strPartAEffectiveDate !== "") {
                    $("#PartA_EffectiveDate").val(strPartAEffectiveDate);
                }
                var strPartBEffectiveDate = getDateValue(model.PartB_EffectiveDate);
                if (strPartBEffectiveDate !== "") {
                    $("#PartB_EffectiveDate").val(strPartBEffectiveDate);
                }

                $("#Gender").val(model.Gender);
                $("#Gender").trigger("chosen:updated");

                $("#ContactPreference").val(model.ContactPreference);
                $("#ContactPreference").trigger("chosen:updated");

                $("#Smoker").val(model.Smoker);
                $("#Smoker").trigger("chosen:updated");

                //$("#liSearchCust").attr("class", 'list-group-item list-group-item-success');
                //$("#liCreateCust").attr('style', 'text-decoration: line-through');
            }
        })
    }
    else {
        //var maxDate = getMaxDate();
        ////$("#DOB").attr('max', maxDate);
        //$("#DOB").val(maxDate);
        //$("#DOB").trigger("blur");
        $("#Zip").attr('title', 'enter a valid zip-code to fill in city/state/country');

        //$("#liSearchCust").attr("class", 'list-group-item list-group-item-success');
        //$("#liCreateCust").attr('class', 'list-group-item active');
    }

    $("#btnReset").click(function () {
        //$("#formCustDetail_Manage").trigger("reset");
        $("#formCustDetail_Manage")[0].reset();
    })

    var mode = getUrlParameter('mode');
    if (mode === false || (mode !== false && mode !== "Edit")) {
        //var startFromSearch = getUrlParameter('module');
        //if (startFromSearch) {
        //    $("#liCustomer").attr('class', 'list-group-item list-group-item-warning');
        //    $("#liCustomer").nextAll().attr('class', 'list-group-item list-group-item-secondary');
        //}
        $("#liCustomer").attr('class', 'list-group-item list-group-item-warning');
        $("#liCustomer").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
    else {
        $("#liCustomerSearch").attr('class', 'list-group-item list-group-item-warning');
        $("#liCustomerSearch").prevAll().attr('class', 'list-group-item list-group-item-secondary');
        $("#liCustomerSearch").nextAll().attr('class', 'list-group-item list-group-item-secondary');
    }
});

function submitButtonClick(mode) {
    if ($("#formCustDetail_Manage").valid()) {
        var model = getData();
        var isDone = false;
        var message = '';
        var newRecord = false;
        var custDetailId = '';
        var route = "";
        $.ajax({
            contentType: 'application/json; charset=utf-8',
            type: 'POST',
            url: '/CustomerDetails/Save',
            data: JSON.stringify(model),
            //dataType: 'json',
            success: function (response, textStatus, jqXHR) {
                isDone = true;
                if (response.rowCount >= 0) {
                    newRecord = response.newRecord === '1';
                    custDetailId = response.custDetailId;
                    message = response.status + (newRecord ? ". You will now be redirected to create a Lead." : ". You will now be redirected to customer search");
                    if (newRecord) {
                        route = "/CustomerLeads/Add?custDetailId=" + custDetailId;
                    }
                    else {
                        route = "/CustomerDetails/Search"; //?custDetailId=" + custDetailId;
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
                if (route !== "") {
                    window.location.href = route;
                }
            }
        })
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

function slideOpen() {
    $("#divOptionalFields").slideDown();
}

function slideClose() {
    $("#divOptionalFields").slideUp();
}

function getData() {
    //var custDetailID = $("#CustDetail_ID").val();
    //var brandID = $("#BrandID").val();
    //var recordTypeID = $("#RecordTypeID").val();
    //var parentID = $("#ParentID").val();
    //var externalID = $("#ExternalID").val();
    var firstName = $("#FirstName").val();
    var middleName = $("#MiddleName").val();
    var lastName = $("#LastName").val();
    var salutation = $("#Salutation").val();
    var suffix = $("#Suffix").val();
    var phone = $("#Phone").val();
    var email = $("#Email").val();
    //var shared = $("#Shared").val();
    var address1 = $("#Address1").val();
    var address2 = $("#Address2").val();
    var phone2 = $("#Phone2").val();
    var city = $("#City").val();
    var state = $("#State").val();
    var zip = $("#Zip").val();
    var gender = $("#Gender").val();
    var dob = $("#DOB").val();
    var contactPreference = $("#ContactPreference").val();
    var country = $("#Country").val();
    var RAPPORT_Family = $("#RAPPORT_Family").val();
    var RAPPORT_Travel = $("#RAPPORT_Travel").val();
    var RAPPORT_Hobbies = $("#RAPPORT_Hobbies").val();
    var RAPPORT_Military = $("#RAPPORT_Military").val();
    var RAPPORT_Pets = $("#RAPPORT_Pets").val();
    var RAPPORT_Weather = $("#RAPPORT_Weather").val();
    var RAPPORT_Political = $("#RAPPORT_Political").val();
    var RAPPORT_Important_Date = $("#RAPPORT_Important_Date").val();
    var RAPPORT_Health_Info = $("#RAPPORT_Health_Info").val();
    var smoker = $("#Smoker").val();
    var fips = $("#Fips").val();
    var partA_EffectiveDate = $("#PartA_EffectiveDate").val();
    var partB_EffectiveDate = $("#PartB_EffectiveDate").val();
    var medicare_Number = $("#Medicare_Number").val();
    var campaign_ID = $("#Campaign_ID").val();
    var optout = $("#Optout").val();
    var referralID = $("#ReferralID").val();
    //var lastAgent_ID = $("#LastAgent_ID").val();
    var medicaid_Number = $("#Medicaid_Number").val();
    var repName = $("#RepName").val();
    var rep_Phone = $("#Rep_Phone").val();
    var rep_Relationship = $("#Rep_Relationship").val();

    var model = {
        //CustDetailID: custDetailID,
        //BrandID: brandID,
        //RecordTypeID: recordTypeID,
        //ParentID: parentID,
        //ExternalID: externalID,
        FirstName: firstName,
        MiddleName: middleName,
        LastName: lastName,
        Salutation: salutation,
        Suffix: suffix,
        Phone: phone,
        Email: email,
        //Shared: shared,
        Address1: address1,
        Address2: address2,
        Phone2: phone2,
        City: city,
        State: state,
        Zip: zip,
        Gender: gender,
        DOB: dob,
        ContactPreference: contactPreference,
        Country: country,
        RAPPORT_Family: RAPPORT_Family,
        RAPPORT_Travel: RAPPORT_Travel,
        RAPPORT_Hobbies: RAPPORT_Hobbies,
        RAPPORT_Military: RAPPORT_Military,
        RAPPORT_Pets: RAPPORT_Pets,
        RAPPORT_Weather: RAPPORT_Weather,
        RAPPORT_Political: RAPPORT_Political,
        RAPPORT_Important_Date: RAPPORT_Important_Date,
        RAPPORT_Health_Info: RAPPORT_Health_Info,
        Smoker: smoker,
        Fips: fips,
        PartA_EffectiveDate: partA_EffectiveDate,
        PartB_EffectiveDate: partB_EffectiveDate,
        Medicare_Number: medicare_Number,
        Campaign_ID: campaign_ID,
        Optout: optout,
        ReferralID: referralID,
        //LastAgent_ID: lastAgent_ID,
        Medicaid_Number: medicaid_Number,
        RepName: repName,
        Rep_Phone: rep_Phone,
        Rep_Relationship: rep_Relationship,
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

function getMaxDate() {
    var currentFullDate = new Date();
    var minFullDate = currentFullDate - 65;
    var currentMonth = currentFullDate.getMonth();
    var currentDate = currentFullDate.getDate();
    return ((currentFullDate.getFullYear() - 65) + '-' + (currentMonth < 10 ? '0' + currentMonth : currentMonth) + '-' + (currentDate < 10 ? '0' + currentDate : currentDate));
}

function navigateBackToSearch() {
    //$.ajax({
    //    type: 'POST',
    //    url: '/CustomerDetails/ClearSidebarAndNavigateBack',
    //    success: function (response, textStatus, jqXHR) {
    //        isDone = true;
    //        var mode = getUrlParameter('mode');
    //        var isEditMode = mode !== false && mode === "Edit";
    //        var start = getUrlParameter('start');
    //        var isStartPresent = start !== false;
    //        route = "/CustomerDetails/Search" + (isEditMode ? "?mode=Edit" : "") + (isStartPresent ? ((isEditMode ? "&" : "?") + "start=CustomerSearch") : "");
    //    },
    //    failure: function (jqXHR, textStatus, errorThrown) {
    //        isDone = false;
    //        //message = response.status + ". " + response.description;
    //    },
    //    error: function (jqXHR, textStatus, errorThrown) {

    //    },
    //    complete: function () {
    //        //alert(message);
    //        if (route !== "") {
    //            window.location.href = route;
    //        }
    //    }
    //})
    window.history.back();
}
