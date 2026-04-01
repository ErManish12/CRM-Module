$(document).ready(function () {

    GetAllUsers();

    $('#addAgent').click(function () {
        var tableModal = new bootstrap.Modal(document.getElementById('addUserModal'), {
            keyboard: false
        });
        tableModal.show();

        $('#username').val('');
        $('#password').val('');
        $('#firstName').val('');
        $('#lastName').val('');
        $('#userEmail').val('');
        $('#inputUserId').val('');
        $('#inputPassword').val('');
        $("input[name='roles']").prop('checked', false);
    })

    $(".form-control").on('input', function () {
        $(this).removeClass("is-invalid");
    });

    $("input[name='roles']").change(function () {
        if ($("input[name='roles']:checked").length > 0) {
            $("#roleError").hide();
        }
    });

    $("#saveUser").click(function (e) {
        ;
        e.preventDefault();
        let isValid = true;

        // Reset
        $(".form-control").removeClass("is-invalid");

        $("#roleError").hide();

        // Use helper
        if (!validateRequired('#firstName')) isValid = false;
        if (!validateRequired('#lastName')) isValid = false;
        if (!validateRequired('#inputUserId')) isValid = false;
        if (!validateRequired('#userEmail')) isValid = false;
        if (!validateRequired('#inputPassword')) isValid = false;

        const selectedRoles = [];
        $("input[name='roles']:checked").each(function () {
            selectedRoles.push($(this).val());
        });

        // role selection validation
        if (selectedRoles.length === 0) {
            $("#roleError").show();
            return;
        } else {
            $("#roleError").hide();
        }

        // Roles validation
        const values = [];
        $("input[name='roles']:checked").each(function () {
            values.push($(this).val());
        });

        if (values.includes("Supervisor") && values.includes("Agent")) {
            alert('You can not check Supervisor and UserAgent together!');
            isValid = false;
        }

        if (!isValid) return;

        let UserTypeVal, role;
        if (values.includes("Admin")) {
            UserTypeVal = 'URS003';
        }
        if (values.includes("Agent")) {
            UserTypeVal = 'URS004';
        }
        if (values.includes("QA")) {
            UserTypeVal = 'URS005';
        }

        const User = {
            FirstName: $('#firstName').val().trim(),
            MiddleName: $('#middleName').val().trim(),
            LastName: $('#lastName').val().trim(),
            EmailId: $('#userEmail').val().trim(),
            UserName: $('#inputUserId').val().trim(),
            Password: $('#inputPassword').val().trim(),
            Roles: values,
            UserTypeVal: UserTypeVal
        };

        // Submit with AJAX
        $.ajax({
            type: "POST",
            url: '/Provider/Create',
            data: { User: User },
            success: function (response) {
                if (response.result == 1) {
                    $('#userModal').modal('hide');
                    resetForm();
                    showToast(response.message, 'success');
                    GetAllUsers();
                } else {
                    showToast(response.message, 'warning');
                    resetForm();
                    $('#userModal').modal('hide');
                }
            },
            error: function () {
                showToast('Something went wrong!', 'danger');
                resetForm();
                $('#userModal').modal('hide');
            }
        });
    });

    $('table').on('click', '.edit', function (e) {
        e.preventDefault();

        var $row = $(this).closest('tr');
        var $roleCell = $row.find('.role');
        var $isActiveCell = $row.find('.isactive');

        if ($(this).hasClass('save')) {
            // collect selected roles
            var selectedRoles = $roleCell.find('select').val() || [];
            var isActive = $isActiveCell.find('input').is(':checked');

            // update display
            $roleCell.text(selectedRoles.join(", "));
            $isActiveCell.html('<input type="checkbox" ' + (isActive ? 'checked' : '') + ' disabled>');

            console.log("Saved:", {
                userId: $row.find('td:eq(1)').text().trim(),
                roles: selectedRoles,
                isActive: isActive
            });

            $(this).html('<i class="fa-regular fa-pen-to-square" style="color:var(--primary-orange)"></i>').removeClass('save');


        } else {
            // switch to edit mode
            var currentRoles = $roleCell.text().split(",").map(function (item) { return item.trim(); });
            var currentIsActive = $isActiveCell.find('input').is(':checked');

            // create multi-select
            var multiSelect = '<select multiple class="form-control" style="height: 80px;">';
            ["Admin", "QA", "Agent"].forEach(function (role) {
                var selected = currentRoles.includes(role) ? 'selected' : '';
                multiSelect += '<option value="' + role + '" ' + selected + '>' + role + '</option>';
            });
            multiSelect += '</select>';

            $roleCell.html(multiSelect);
            $isActiveCell.html('<input type="checkbox" ' + (currentIsActive ? 'checked' : '') + '>');

            $(this).html('<i class="fa-regular fa-floppy-disk" style="color:var(--primary-orange)"></i>').addClass('save');
        }
    });
});

function GetAllUsers() {
    $.ajax({
        type: "GET",
        url: '/Provider/GetAllUsersDetail',
        data: '',
        contentType: "application/json",
        success: function (response) {
            ;
            if (response.result.length > 1) {
                var users = response.result;
                const $tbody = $('#userTable tbody');
                $tbody.empty();
                let tbody = '';
                $.each(users, function (index, user) {
                    tbody += '<tr>';
                    tbody += '<td>' + user.UserName + '</td>';
                    tbody += '<td>' + user.UserId + '</td>';
                    tbody += '<td>' + user.Email + '</td>';
                    tbody += '<td class="role" style="padding: 8px 8px;">' + user.Roles + '</td>';
                    if (user.IsActive == 1 || user.IsActive == '1') {
                        tbody += '<td class="isactive" style="text-align:center;"><input type="checkbox" id="isCheck" checked disabled></td>';
                    } else {
                        tbody += '<td class="isactive" style="text-align:center;"><input type="checkbox" id="isCheck"></td>';
                    }
                    tbody += '<td style="text-align:center; font-size:16px;"><a href="" class="edit"><i class="fa-regular fa-pen-to-square" style="color:var(--primary-orange)"></i></a> | <a href="" class="delete"><i class="fa-regular fa-trash-can" style="color:var(--bloodred-mix)"></i></a></td>';
                    tbody += '</tr>';
                });
                $('#userTable tbody').html(tbody);
            }
        }
    });
}

function UpdateUserInfo() {
    $.ajax({
        type: 'POST',
        url: '/Provider/GetAllUsersDetail',
        data: JSON.stringify({
            UserId: $row.find('td:eq(1)').text().trim(),
            Roles: selectedRoles,
            IsActive: isActive
        }),
        contentType: "application/json",
        success: function (response) {
            ;
            if (response.result.length > 1) {
                var users = response.result;
                const $tbody = $('#userTable tbody');
                $tbody.empty();
                let tbody = '';
                $.each(users, function (index, user) {
                    tbody += '<tr>';
                    tbody += '<td>' + user.UserName + '</td>';
                    tbody += '<td>' + user.UserId + '</td>';
                    tbody += '<td>' + user.Email + '</td>';
                    tbody += '<td class="role" style="padding: 8px 8px;">' + user.Roles + '</td>';
                    if (user.IsActive == 1 || user.IsActive == '1') {
                        tbody += '<td class="isactive" style="text-align:center;"><input type="checkbox" id="isCheck" checked disabled></td>';
                    } else {
                        tbody += '<td class="isactive" style="text-align:center;"><input type="checkbox" id="isCheck"></td>';
                    }
                    tbody += '<td style="text-align:center; font-size:16px;"><a href="" class="edit"><i class="fa-regular fa-pen-to-square" style="color:var(--primary-orange)"></i></a> | <a href="" class="delete"><i class="fa-regular fa-trash-can" style="color:var(--bloodred-mix)"></i></a></td>';
                    tbody += '</tr>';
                });
                $('#userTable tbody').html(tbody);
            }
        }
    });
}

function togglePassword() {
    const passwordField = document.getElementById('password');
    const icon = document.getElementById('toggleIcon');
    if (passwordField.type === "password") {
        passwordField.type = "text";
        icon.classList.remove('bi-eye');
        icon.classList.add('bi-eye-slash');
    } else {
        passwordField.type = "password";
        icon.classList.remove('bi-eye-slash');
        icon.classList.add('bi-eye');
    }
}

function validateEmail() {
    ;
    const emailInput = document.getElementById('email');
    const emailValue = emailInput.value;
    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailPattern.test(emailValue)) {
        emailInput.classList.add('is-invalid');
        return false;
    }
    emailInput.classList.remove('is-invalid');
    return true;
}

function validateRequired(selector) {
    const $input = $(selector);
    if ($input.val().trim() === '') {
        $input.addClass('is-invalid');
        return false;
    }
    return true;
}

function validateCheckboxGroup(selector, message) {
    const checked = $(selector + ":checked");
    if (checked.length === 0) {
        $(selector).addClass("is-invalid");
        alert(message);
        return false;
    } else {
        $(selector).removeClass("is-invalid");
        return true;
    }
}

function resetForm() {
    $('#firstName').val('');
    $('#middleName').val('');
    $('#lastName').val('');
    $('#inputUserId').val('');
    $('#userEmail').val('');
    $('#inputPassword').val('');
    $("input[name='roles']").prop('checked', false);
}