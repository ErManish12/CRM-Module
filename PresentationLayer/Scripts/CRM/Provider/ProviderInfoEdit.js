function getQueryStringValue(param) {
    const urlParams = new URLSearchParams(window.location.search);
    return urlParams.get(param);
}
const followUpDays = 5;

$(document).ready(function () {

    loadProviderNPIData();

    $('input[type="text"]').datepicker({
        format: "mm-dd-yyyy",
        orientation: 'auto',
        autoclose: true,
        todayHighlight: true
    });

    $("#cancelProvider").on('click', function () {
        const providerId = getQueryStringValue("NPI");
        window.location.href = `/Provider/ProviderInformation?NPI=${providerId}`;
    });

    $("#backBtn").on('click', function () {
        if (window.SessionData?.userRole == window.SessionData?.userRoles) {
            window.location.href = "/Provider/AgentDashboard";
        } else {
            window.location.href = "/Provider/Dashboard";
        }
    });

    $("#editProvider").on('click', function () {
        $('#cancelProvider').prop('disabled', false);
        if ($('#editProvider').text() == 'Edit') {
            editAction();
        } else {
            saveAction();
            $('#editProvider').text('Edit');
            $("#cancelProvider").prop('disabled', true);
            //const applicationStatus = $('.applicationStatus').text();
            //changeActionEditBtn(applicationStatus);
        }
    });
});

function loadProviderNPIData() {

    const providerId = getQueryStringValue("NPI");

    $.ajax({
        url: '/Provider/GetProviderDetails',
        type: 'GET',
        data: { providerId: providerId },
        success: function (data) {
            // Provider Information
            $('.providerName').text(data.ProviderName);
            $('.providerType').text(data.ProviderType);
            $('#lblNPI').text(data.ProviderNPI);
            $('.contact').text(data.ProviderContact);
            $('.email').text(data.ProviderEmail);
            $('.submitDate').text(data.ApplicationSubmitDate);
            $('.allocationDate').text(data.AllocationDate);
            $('.requestType').text(data.RequestType);
            $('.applicationStatus').text(data.ApplicationStatus);


            $('.stateApplication').text(data.StateApplication);
            $('.submittedDocument').text(data.SubmittedDocument);
            $('.alreadyCredIn24Month').text(data.AlreadyCredIn24Month);
            $('.nPDBCheck').text(data.NPDBCheck);
            $('.federalStateOIG').text(data.FederalStateOIG);
            $('.sAM').text(data.SAM);
            $('.stateLicenseVerification').text(data.StateLicenseVerification);
            $('.dEARegistration').text(data.DEARegistration);
            $('.boardCertificationVerification').text(data.BoardCertificationVerification);
            $('.educationVerification').text(data.EducationVerification);
            $('.medicareOptOutQuery').text(data.MedicareOptOutQuery);

            $('#InitialRequestDate').text(data.InitialRequestDate);
            $('.followUp1').text(data.FollowUp1);
            $('.followUp2').text(data.FollowUp2);
            $('.followUp3').text(data.FollowUp3);
            $('#committeeSubmitDate').text(data.CommitteeSubmitDate);
            $('.committeeDecisionDate').text(data.CommitteeDecisionDate);

            $('.comments').text(data.Comments);


            //changeActionEditBtn(data.ApplicationStatus);

        },
        error: function (err) {
            console.log('Error:', err);
        }
    });
}

function checkValid() {

    if ($('#StateApplication option:selected').text() != 'Valid' && $('#SubmittedDocument option:selected').text() != 'Valid' && $('#AlreadyCredIn24Month option:selected').text() != 'Valid' && $('#NPDBCheck option:selected').text() != 'Valid' && $('#FederalStateOIG option:selected').text() != 'Valid' && $('#SAM option:selected').text() != 'Valid' && $('#StateLicenseVerification option:selected').text() != 'Valid' && $('#DEARegistration option:selected').text() != 'Valid' && $('#BoardCertificationVerification option:selected').text() != 'Valid' && $('#EducationVerification option:selected').text() != 'Valid' && $('#MedicareOptOutQuery option:selected').text() != 'Valid') {
        return false;
    }
    return true
}

function enableFollowUpFields(initialDate) {
    if (initialDate) {
        const followup1Date = getNextWorkingDate(initialDate, followUpDays);
        const today = new Date();

        if (today >= followup1Date) {
            $('#FollowUp1').toggleClass('d-none');
        }

        $('#FollowUp1').on('input', function () {
            if ($(this).val()) {
                const followup2Date = getNextWorkingDate(new Date(), followUpDays);
                if (today >= followup2Date) {
                    $('#FollowUp2').toggleClass('d-none');
                }
            }
        });

        $('#FollowUp2').on('input', function () {
            if ($(this).val()) {
                const followup3Date = getNextWorkingDate(new Date(), followUpDays);
                if (today >= followup3Date) {
                    $('#FollowUp3').toggleClass('d-none');
                }
            }
        });
    }
}

function getNextWorkingDate(startDate, days) {
    let date = new Date(startDate);
    while (days > 0) {
        date.setDate(date.getDate() + 1);
        if (date.getDay() !== 0 && date.getDay() !== 6) {
            days--;
        }
    }
    return date;
}

function validateAdminEdit() {
    var currentStatus = $('.applicationStatus').text().trim();
    var allowedStatuses = [];
    if (currentStatus === "Submitted for Credentialing") {
        if ($('#committeeSubmitDate').text() == '') {
            $('#committeeSubmitDate').addClass('d-none');
            $('.CommitteeSubmitDate').removeClass('d-none');
        } else if ($('#committeeSubmitDate').text() != '') {
            $('#CommitteeDecisionDate').removeClass('d-none');
        }
    }

    if (currentStatus === "Provider Not Responding") {
        // Allowed subset
        allowedStatuses = [
            currentStatus,
            "Submitted for Credentialing",
        ];
    } else if (currentStatus === "Submitted for Credentialing") {
        allowedStatuses = [
            currentStatus,
            "Credentialing Approved",
            "Credentialing Rejected"
        ];
    }

    if (allowedStatuses.length > 0) {
        $('#ApplicationStatus option').each(function () {
            if (allowedStatuses.includes($(this).text())) {
                $(this).show();
            } else {
                $(this).hide();
            }
        });

        $('#ApplicationStatus option:selected').text(currentStatus);

        $('.applicationStatus').addClass('d-none');
        $('#ApplicationStatus').removeClass('d-none');
    }
}

function validateAgentEdit() {

    var currentStatus = $('.applicationStatus').text().trim();

    var allowedStatuses = [
        "In Waiting Queue",
        "Work In Progress",
        "PSV Red Flag",
        "Provider already credentialled",
        "Provider Not Responding",
        "Missing Information / Documents"
    ];

    // Filter the dropdown
    $('#ApplicationStatus option').each(function () {
        if (allowedStatuses.includes($(this).text())) {
            $(this).show();
        } else {
            $(this).hide();
        }
    });

    $('#ApplicationStatus option:selected').text(currentStatus);

    $('.applicationStatus').addClass('d-none');
    $('#ApplicationStatus').removeClass('d-none');
}

function editAction() {
    debugger;
    const initialDate = $("#InitialRequestDate").text() ? new Date($("#InitialRequestDate").text()) : null;
    enableFollowUpFields(initialDate);

    if (window.SessionData?.userRole === window.SessionData?.userRoles) {
        validateAgentEdit();
    } else {
        validateAdminEdit();
    }

    const psvFields = [
        'StateApplication',
        'SubmittedDocument',
        'AlreadyCredIn24Month',
        'NPDBCheck',
        'FederalStateOIG',
        'SAM',
        'StateLicenseVerification',
        'DEARegistration',
        'BoardCertificationVerification',
        'EducationVerification',
        'MedicareOptOutQuery'
    ];

    psvFields.forEach(field => {
        const labelClass = '.' + field.charAt(0).toLowerCase() + field.slice(1);
        const $label = $(labelClass);
        const value = $label.text().trim();

        const $select = $('#' + field);
        $select.find('option').filter(function () {
            return $(this).text().trim() === value;
        }).prop('selected', true);

        $label.addClass('d-none');               // hide label
        $select.removeClass('d-none');           // show select

    });
    const comment = $('.comments').text();
    $('textarea').val(comment);

    $('.comments').addClass('d-none');
    $('textarea').removeClass('d-none');
    $('#editProvider').text('Save');
}

function saveAction() {

    var NPI = $("#lblNPI").text();
    if (window.SessionData?.userRole == window.SessionData?.userRoles) {

        if (!checkValid() && $('#ApplicationStatus option:selected').text() == 'Submitted for Credentialing') {
            alert("You cannot select Application Status as Submitted for Credentialing")
            return;
        }
    }

    var providerData = {
        ProviderNPI: NPI,
        ApplicationStatus: $('#ApplicationStatus option:selected').text(),
        StateApplication: $('#StateApplication option:selected').text(),
        SubmittedDocument: $('#SubmittedDocument option:selected').text(),
        AlreadyCredIn24Month: $('#AlreadyCredIn24Month option:selected').text(),
        NPDBCheck: $('#NPDBCheck option:selected').text(),
        FederalStateOIG: $('#FederalStateOIG option:selected').text(),
        SAM: $('#SAM option:selected').text(),
        StateLicenseVerification: $('#StateLicenseVerification option:selected').text(),
        DEARegistration: $('#DEARegistration option:selected').text(),
        BoardCertificationVerification: $('#BoardCertificationVerification option:selected').text(),
        EducationVerification: $('#EducationVerification option:selected').text(),
        MedicareOptOutQuery: $('#MedicareOptOutQuery option:selected').text(),
        FollowUp1: $('#FollowUp1').val(),
        FollowUp2: $('#FollowUp2').val(),
        FollowUp3: $('#FollowUp3').val(),
        Comments: $('#Comments').val()
    }

    if (window.SessionData?.userRole === 'Admin') {
        providerData.CommitteeSubmitDate = $('#CommitteeSubmitDate').val();
    }

    $.ajax({
        url: "/Provider/UpdateProviderData",
        type: 'POST',
        data: { provider: providerData },
        success: function (response) {
            if (response.Status === 'success') {
                showToast(response.message, "success");
                loadProviderNPIData();

                $('.applicationStatus').removeClass('d-none');
                $('label').removeClass('d-none');
                $('select').addClass('d-none');
                $('input[type="text"]').addClass('d-none');
                $('textarea').addClass('d-none');
            } else {
                showToast(response.message, response.Status);
            }
        },
        error: function (xhr, status, error) {
            showToast('Error: ' + error, "danger");
        }
    });
}

function changeActionEditBtn(applicationStatus) {
    debugger;
    const restrictedStatuses = [
        'Submitted for Credentialing',
        'Credentialing Approved',
        'Credentialing Rejected',
        'Provider is not Responding'
    ];

    if (!restrictedStatuses.includes(applicationStatus)) {
        $('#editProvider').prop('disabled', false);
    }
}
