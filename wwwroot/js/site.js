// Site-wide JavaScript: AJAX helpers for live search, registration and attendance.
(function () {
    "use strict";

    // Highlight the active sidebar link based on the current URL.
    document.querySelectorAll(".app-sidebar .nav-link").forEach(function (link) {
        if (link.pathname && window.location.pathname.toLowerCase().startsWith(link.pathname.toLowerCase())) {
            link.classList.add("active");
        }
    });

    // Helper: read the anti-forgery token rendered on the page.
    window.getAntiForgeryToken = function () {
        var el = document.querySelector('input[name="__RequestVerificationToken"]');
        return el ? el.value : "";
    };

    // Small toast helper using Bootstrap alert injected at top of main.
    window.showToast = function (message, type) {
        type = type || "success";
        var main = document.querySelector(".app-main") || document.body;
        var div = document.createElement("div");
        div.className = "alert alert-" + type + " alert-dismissible fade show";
        div.setAttribute("role", "alert");
        div.innerHTML = message +
            '<button type="button" class="btn-close" data-bs-dismiss="alert"></button>';
        main.prepend(div);
        setTimeout(function () { div.classList.remove("show"); }, 3500);
    };
})();

// ---- Live event search (AJAX) ----
$(function () {
    var $form = $("#eventSearchForm");
    if ($form.length === 0) return;

    var timer = null;
    function doSearch() {
        var url = $form.attr("data-search-url");
        $.get(url, $form.serialize(), function (html) {
            $("#eventResults").html(html);
        });
    }

    $form.on("input change", "input, select", function () {
        clearTimeout(timer);
        timer = setTimeout(doSearch, 300); // debounce live search
    });

    $form.on("submit", function (e) { e.preventDefault(); doSearch(); });
});

// ---- Register / Cancel registration (AJAX) ----
$(function () {
    $(document).on("click", ".js-register-btn", function () {
        var $btn = $(this);
        var eventId = $btn.data("event-id");
        $btn.prop("disabled", true);

        $.ajax({
            url: "/Registrations/Register",
            type: "POST",
            data: { eventId: eventId, __RequestVerificationToken: getAntiForgeryToken() },
            success: function (res) {
                showToast(res.message, res.success ? "success" : "warning");
                if (res.success) {
                    $btn.replaceWith('<button class="btn btn-outline-danger js-cancel-btn" data-event-id="' +
                        eventId + '"><i class="bi bi-x-circle me-1"></i>Cancel Registration</button>');
                    if (typeof res.seatsLeft !== "undefined") {
                        $("#seatsLeft").text(res.seatsLeft);
                    }
                } else {
                    $btn.prop("disabled", false);
                }
            },
            error: function () {
                showToast("Something went wrong. Please try again.", "danger");
                $btn.prop("disabled", false);
            }
        });
    });

    $(document).on("click", ".js-cancel-btn", function () {
        var $btn = $(this);
        var eventId = $btn.data("event-id");
        if (!confirm("Cancel your registration for this event?")) return;
        $btn.prop("disabled", true);

        $.ajax({
            url: "/Registrations/Cancel",
            type: "POST",
            data: { eventId: eventId, __RequestVerificationToken: getAntiForgeryToken() },
            success: function (res) {
                showToast(res.message, res.success ? "success" : "warning");
                if (res.success) {
                    $btn.replaceWith('<button class="btn btn-primary js-register-btn" data-event-id="' +
                        eventId + '"><i class="bi bi-check-circle me-1"></i>Register</button>');
                } else {
                    $btn.prop("disabled", false);
                }
            },
            error: function () {
                showToast("Something went wrong. Please try again.", "danger");
                $btn.prop("disabled", false);
            }
        });
    });
});

// ---- Attendance update without page refresh (AJAX) ----
$(function () {
    $(document).on("change", ".js-attendance-toggle", function () {
        var $chk = $(this);
        var eventId = $chk.data("event-id");
        var studentId = $chk.data("student-id");
        var isPresent = $chk.is(":checked");

        $.ajax({
            url: "/Attendance/Save",
            type: "POST",
            data: {
                eventId: eventId,
                studentId: studentId,
                isPresent: isPresent,
                __RequestVerificationToken: getAntiForgeryToken()
            },
            success: function (res) {
                var $status = $("#status-" + studentId);
                if (res.success) {
                    $status.html(isPresent
                        ? '<span class="badge bg-success">Present</span>'
                        : '<span class="badge bg-secondary">Absent</span>');
                } else {
                    showToast(res.message, "danger");
                }
            },
            error: function () {
                showToast("Failed to save attendance.", "danger");
            }
        });
    });
});
