
$(document).ready(function () {
    //hideLoader();
    $('#appStatus').click(function () {
        var tableModal = new bootstrap.Modal(document.getElementById('appStatusTableModal'), {
            keyboard: false
        });
        tableModal.show();
    });

});

function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    sidebar.classList.toggle('collapsed');
}

function showToast(message, type = 'success') {
    const toastEl = document.getElementById('globalToast');
    const toastMessage = document.getElementById('toastMessage');
    const toastIcon = document.getElementById('toastIcon');

    // Icon HTML based on type
    const icons = {
        success: '<i class="fa-solid fa-circle-check"></i>',
        error: '<i class="fa-solid fa-circle-xmark"></i>',
        warning: '<i class="fa-solid fa-triangle-exclamation"></i>',
        info: '<i class="fa-solid fa-circle-info"></i>'
    };

    toastIcon.innerHTML = icons[type] || '';
    toastMessage.textContent = message;

    // Change background class
    toastEl.classList.remove('bg-success', 'bg-danger', 'bg-warning', 'bg-info');
    toastEl.classList.add(`bg-${type}`);

    const toast = new bootstrap.Toast(toastEl, { delay: 3000 });
    toast.show();
}

//function showLoader(message = "Loading...") {
//    const loader = document.getElementById("globalLoader");
//    loader.style.display = "flex"; // show loader
//    const text = loader.querySelector(".loader-text");
//    if (text) text.textContent = message;
//}

//function hideLoader() {
//    const loader = document.getElementById("globalLoader");
//    loader.style.display = "none"; // hide loader
//}

function getOneMonthRange() {
    const today = new Date();
    const oneMonthAgo = new Date(today);

    // Subtract one month
    oneMonthAgo.setMonth(oneMonthAgo.getMonth() - 1);

    // Handle edge case where previous month doesn't have the same date (e.g., Feb 30 → Mar 2)
    if (oneMonthAgo.getDate() !== today.getDate()) {
        oneMonthAgo.setDate(0); // last valid day of the previous month
    }

    return {
        from: formatDate(oneMonthAgo),
        to: formatDate(today)
    };
}

function formatDate(date) {
    const mm = String(date.getMonth() + 1).padStart(2, '0'); // getMonth is zero-based
    const dd = String(date.getDate()).padStart(2, '0');
    const yyyy = date.getFullYear();
    return `${mm}-${dd}-${yyyy}`;
}

