setTimeout(function () {
    var successAlert = document.getElementById("alert-success");
    var errorAlert = document.getElementById("alert-error");

    if (successAlert) {
        successAlert.style.transition = "opacity 0.5s ease-out";
        successAlert.style.opacity = "0";
        setTimeout(function () {
            successAlert.remove();
        }, 500);
    }

    if (errorAlert) {
        errorAlert.style.transition = "opacity 0.5s ease-out";
        errorAlert.style.opacity = "0";
        setTimeout(function () {
            errorAlert.remove();
        }, 500);
    }
}, 2000);
