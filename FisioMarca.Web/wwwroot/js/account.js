$(document).ready(function () {

    const loginForm = $("#loginForm");
    const loginButton = $("#btnLogin");
    const loginMessage = $("#loginMessage");

    $("#togglePassword").on("click", function () {

        const input = $("#Password");

        const isPassword =
            input.attr("type") === "password";

        input.attr(
            "type",
            isPassword ? "text" : "password"
        );

        $(this).text(
            isPassword ? "Ocultar" : "Mostrar"
        );
    });

    loginForm.on("submit", function (event) {

        event.preventDefault();

        loginMessage.addClass("d-none");

        if (!this.checkValidity()) {
            this.classList.add("was-validated");
            return;
        }

        loginButton.prop("disabled", true);

        $("#loginButtonText").text("Validando...");
        $("#loginSpinner").removeClass("d-none");

        $.ajax({

            url: loginForm.attr("action"),
            type: "POST",
            data: loginForm.serialize(),
            dataType: "json",

            success: function (response) {

                loginMessage
                    .removeClass("d-none alert-danger")
                    .addClass("alert-success")
                    .text(response.message);

                window.location.href = response.redirectUrl;
            },

            error: function (xhr) {

                const message =
                    xhr.responseJSON?.message ||
                    "No fue posible iniciar sesión.";

                loginMessage
                    .removeClass("d-none alert-success")
                    .addClass("alert-danger")
                    .text(message);
            },

            complete: function () {

                loginButton.prop("disabled", false);

                $("#loginButtonText").text("Iniciar sesión");

                $("#loginSpinner").addClass("d-none");
            }

        });
    });
});