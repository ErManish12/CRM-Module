let currentPage = 1;
const pageSize = 10;
let qaAssignments = {};

$(document).ready(function () {

    $.fn.dataTable.ext.search.push(
        function (settings, data, dataIndex) {

            if (settings.nTable.id !== 'providerData') return true;

            var min = $('#searchDate').data('daterangepicker')?.startDate;
            var max = $('#searchDate').data('daterangepicker')?.endDate;
            var date = moment(data[1], 'YYYY-MM-DD'); // Assuming date is in 2nd column (index 1)

            if (!min || !max) return true;
            return date.isBetween(min, max, null, '[]'); // Inclusive
        }
    );

    // Initialize Date Range Picker
    $('#searchDate').daterangepicker({
        autoUpdateInput: false,
        minDate: moment().subtract(1, 'years'),
        maxDate: moment(),
        opens: 'center',   // or 'left' / 'right' based on layout
        locale: {
            cancelLabel: 'Clear'
        }
    });

    $('#searchDate').on('apply.daterangepicker', function (ev, picker) {
        $(this).val(picker.startDate.format('MM-DD-YYYY') + ' to ' + picker.endDate.format('MM-DD-YYYY'));
        loadData(1);
    });

    $('#searchDate').on('cancel.daterangepicker', function (ev, picker) {
        $(this).val('');
        loadData(1);
    });

    $(document).on('change', '.row-check', function () {
        const $row = $(this).closest('tr');
        const $dropdown = $row.find('.qa-dropdown');

        if (this.checked) {
            $dropdown.prop('disabled', false);
        } else {
            $dropdown.prop('disabled', true).val(''); // clear value on uncheck
        }
    });

    $(document).on('change', '.row-check, .qa-dropdown', function () {
        const $row = $(this).closest('tr');
        const $dropdown = $row.find('.qa-dropdown');
        const providerNPI = $row.find('.provider-npi').text(); // or a hidden input
        const isChecked = $row.find('.row-check').is(':checked');
        const selectedUser = $row.find('.qa-dropdown').val();

        if (isChecked) {
            $dropdown.prop('disabled', false);
            qaAssignments[providerNPI] = {
                selected: true,
                qaUser: selectedUser
            };
        } else {
            $dropdown.prop('disabled', true).val('');
            delete qaAssignments[providerNPI];
        }
    });

    loadData();

    $("#uploadBtn").click(function () {
        var file = $("#formFileSm")[0].files[0];
        if (!file) {
            alert("Please select a file.");
            return;
        }

        var formData = new FormData();
        formData.append("file", file);

        $.ajax({
            url: "/Provider/SaveQA_Allocation",
            type: "POST",
            data: formData,
            contentType: false,
            processData: false,
            success: function (response) {
                if (response.result == 'Success') {
                    showToast(response.message, "success");
                    window.location.href = "/Provider/QaAssignee";
                } else if (response.result == 'Error') {
                    showToast(response.message, "danger");
                }
            },
            error: function () {
                $("#message").html("Error uploading file.");
            }
        });
    });

    $('#profile-tab').click(function (e) {
        e.preventDefault();
        $.ajax({
            url: "/Provider/GetPendingCompleteStatus",
            type: 'Get',
            contentType: false,
            processData: false,
            success: function (data) {
                $('#providerCompleteData').DataTable().destroy();
                const $tbody = $('#providerCompleteData tbody');
                $tbody.empty();
                let headers = Object.keys(data.response[0]);
                if (data.response.length > 0) {
                    if (data.response[0].ProviderName != 0) {
                        let tbody = '';
                        $.each(data.response, function (i, val) {
                            tbody += '<tr>';
                            tbody += '<td>' + val.ProviderName + '</td><td>' + val.ProviderNPI + '</td><td>' + val.ProviderType + '</td><td>' + val.ApplicationStatus + '</td><td>' + val.ApplicationSubmitDate + '</td><td>' + val.User + '</td><td>' + val.Auditor + '</td><td>' + val.Status + '</td><td>' + val.AssignedDate + '</td><td>' + val.CompletedDate + '</td>';
                            tbody += '</tr>';
                        });

                        $('#providerCompleteData tbody').html(tbody);
                    } else {
                        $('#providerCompleteData tbody').html('');
                    }
                } else {
                    $('#providerCompleteData tbody').html('<tr><td colspan="100%">No data found</td></tr>');
                }

                $('#providerCompleteData').DataTable({
                    "scrollX": true,
                    "bLengthChange": false,
                    "ordering": false,
                    autoWidth: false,
                    responsive: false,
                    "buttons": ['excel'],
                    "layout": {
                        topStart: {
                            buttons: [{
                                extend: 'excel',
                                text: 'Export Excel',
                                title: 'Completed QA Data',
                                filename: function () {
                                    const now = new Date();
                                    return `${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}-${now.getFullYear()}`;
                                },
                                exportOptions: {
                                    columns: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9] // Export all columns, even hidden ones
                                }
                            }]
                        }
                    }
                }).columns.adjust().draw();
            },
            error: function () {
                $("#message").html("Error uploading file.");
            }
        });
    });
});
function loadData(page = 1) {
    
    const [FromDate, ToDate] = $('#searchDate').val().split("to").map(str => str.trim());
    const search = $('#searchInput').val();
    const type = $('#filterType option:selected').text();
    const status = $('#filterStatus option:selected').text();
    const qaUser = $('#filterUser option:selected').text();

    $.ajax({
        url: '/Provider/QAFilterData',
        type: 'POST',
        data: {
            providerType: type,
            applicationStatus: status,
            agentid: qaUser,
            pageNumber: page,
            searchText: search,
            fromDate: FromDate,
            toDate: ToDate
        },
        success: function (data) {
            const tbody = $('#providerData tbody');
            tbody.empty();

            if (!data || !data.Items || data.Items.length === 0) {
                tbody.append('<tr><td colspan="7" class="text-center">No records found.</td></tr>');
                $('#pagination').empty();
                $('#entryRange').text('');
                return;
            }

            data.Items.forEach(row => {
                tbody.append(`<tr>
                    <td style="text-align:center;"><input type="checkbox" class="row-check" data-npi="${row.ProviderNPI}"></td>
                    <td class='provider-name'>${row.ProviderName}</td>
                    <td class='provider-npi'>${row.ProviderNPI}</td>
                    <td class='provider-type'>${row.ProviderType}</td>
                    <td class='application-status'>${row.ApplicationStatus}</td>
                    <td class='application-date'>${row.ApplicationSubmitDate}</td>
                    <td class='user-id'>${row.User}</td>
                    <td><select class="form-select qa-dropdown" data-npi="${row.ProviderNPI}" disabled></select></td>
                </tr>`);
            });

            populateQADropdowns();

            renderPagination(data.PageNumber, data.TotalPages);
            const start = (data.PageNumber - 1) * data.PageSize + 1;
            const end = Math.min(data.PageNumber * data.PageSize, data.TotalCount);
            $('#entryRange').text(`Showing ${start} to ${end} of ${data.TotalCount} entries`);
        }
    });
}

function filterTable() {
    loadData(1);
}

function filterTableByDate() {
    loadData(1);
}

function SaveSelectedAssignQA() {
    const payload = [];

    $('#providerData tbody tr').each(function () {
        const isChecked = $(this).find('.row-check').is(':checked');
        const qaUser = $(this).find('.qa-dropdown option:selected').text();
        // Ensure that the QA user is selected and the row is checked
        if (isChecked && qaUser) {
            payload.push({
                ProviderName: $(this).find('.provider-name').text().trim(),
                ProviderNPI: $(this).find('.provider-npi').text().trim(),
                ProviderType: $(this).find('.provider-type').text().trim(),
                ApplicationStatus: $(this).find('.application-status').text().trim(),
                ApplicationSubmitDate: $(this).find('.application-date').text().trim(),
                UserID: $(this).find('.user-id').text().trim(),
                AuditorID: qaUser
            });
        }
    });

    if (payload.length === 0) {
        showToast("No QA assignments to save.", "warning");
        return;
    }

    $.ajax({
        url: '/Provider/WorkAllocateToQA',
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(payload),
        success: function (res) {
            if (res.result === "Success") {
                showToast(res.message, "success");
                loadData();
                qaAssignments.empty();
            } else {
                showToast(res.message, "danger");
            }
        },
        error: function () {
            showToast("An error occurred while saving QA assignments.", "danger");
        }
    });
}

function exportExcel() {
    window.location.href = "/Provider/ExportQaAllocation";
}

function renderPagination(current, totalPages) {
    const pagination = $('#paginationNav');
    pagination.empty();

    // Previous Button
    const prev = $('<li class="page-item"></li>');
    const prevLink = $('<a class="page-link" aria-label="Previous"><span aria-hidden="true">&laquo;</span></a>');
    if (current === 1) {
        prev.addClass('disabled');
    } else {
        prevLink.click(function () {
            loadData(current - 1);
        });
    }
    prev.append(prevLink);
    pagination.append(prev);

    // Page Numbers
    for (let i = 1; i <= totalPages; i++) {
        const pageItem = $('<li class="page-item"></li>');
        const pageLink = $(`<a class="page-link">${i}</a>`);
        if (i === current) {
            pageItem.addClass('active');
        }
        pageLink.click(function () {
            loadData(i);
        });
        pageItem.append(pageLink);
        pagination.append(pageItem);
    }

    // Next Button
    const next = $('<li class="page-item"></li>');
    const nextLink = $('<a class="page-link" aria-label="Next"><span aria-hidden="true">&raquo;</span></a>');
    if (current === totalPages) {
        next.addClass('disabled');
    } else {
        nextLink.click(function () {
            loadData(current + 1);
        });
    }
    next.append(nextLink);
    pagination.append(next);
}

$('#filterType, #filterStatus, #filterUser').change(() => loadData(1));

function populateQADropdowns() {
    $.ajax({
        url: '/Provider/GetQAUsers',
        type: 'GET',
        success: function (users) {
            $('.qa-dropdown').each(function () {
                const $dropdown = $(this);
                const currentNPI = $dropdown.data('npi');

                $dropdown.empty().append('<option value="">Select QA</option>');
                users.forEach(function (user) {
                    $dropdown.append(`<option value="${user.Value}">${user.Text}</option>`);
                });

                if (qaAssignments[currentNPI]) {
                    $dropdown.val(qaAssignments[currentNPI].qaUser);
                    $dropdown.prop('disabled', false);
                    $dropdown.closest('tr').find('.row-check').prop('checked', true);
                }
            });
        },
        error: function () {
            console.error("Failed to fetch QA users.");
        }
    });
}


