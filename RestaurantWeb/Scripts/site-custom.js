document.addEventListener("DOMContentLoaded", function () {
    // Rezervasyon tarihinde gecmis gun secilmesini engelle
    var dateInput = document.getElementById("ReservationDate");
    if (dateInput) {
        var today = new Date().toISOString().split("T")[0];
        dateInput.setAttribute("min", today);
    }

    // Silme islemlerinde onay penceresi
    var deleteButtons = document.querySelectorAll(".confirm-action");
    deleteButtons.forEach(function (btn) {
        btn.addEventListener("click", function (e) {
            if (!confirm("Are you sure you want to perform this action?")) {
                e.preventDefault();
            }
        });
    });

    // Sifre eslesme kontrolu (Sign Up ekrani)
    var signUpForm = document.getElementById("signUpForm");
    if (signUpForm) {
        signUpForm.addEventListener("submit", function (e) {
            var pass = document.getElementById("password").value;
            var confirmPass = document.getElementById("confirmPassword").value;
            if (pass !== confirmPass) {
                e.preventDefault();
                alert("Passwords do not match!");
            }
        });
    }
});