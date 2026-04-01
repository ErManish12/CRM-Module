function GetRoles() {
    const username = $("#UserId").val();
    if (!username) return;

    $.ajax({
        type: 'GET',
        url: "/Login/GetAllRoles",
        data: {
            username: username,
        },
        success: function (data) {
            ;
            const roleGroup = $("#roleGroup");
            const roleDropdown = $("#roleDropdown");
            const hiddenRole = $("#hiddenRole");

            roleDropdown.empty();

            if (data.length === 1) {
                hiddenRole.val(data[0].RoleID);
                roleGroup.hide();
            } else if (data.length > 1) {
                roleGroup.show();
                hiddenRole.val(""); // Clear previous
                $.each(data, function (i, role) {
                    roleDropdown.append(`<option value="${role.RoleID}">${role.RoleName}</option>`);
                });

                roleDropdown.on("change", function () {
                    hiddenRole.val(this.value);
                });

                roleDropdown.trigger("change");
            } else {
                roleGroup.hide();
                hiddenRole.val("");
            }
        },
        error: function (xhr, status, error) {
            ;
            console.error("AJAX error:", xhr.responseText || error);
            $("#roleGroup").hide();
            $("#hiddenRole").val("");
        }
    });
}