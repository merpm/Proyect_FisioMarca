$(document).ready(function () {

    const form = $("#appointmentForm");
    const button = $("#btnAppointment");
    const message = $("#appointmentMessage");

    form.on("submit", function (event) {

        event.preventDefault();

        message.empty();

        if (!this.checkValidity()) {
            this.classList.add("was-validated");
            return;
        }

        button.prop("disabled", true)
            .text("Procesando reserva...");

        $.ajax({

            url: form.attr("action"),
            type: "POST",
            data: form.serialize(),
            dataType: "json",

            success: function (response) {

                const appointmentId =
                    response.appointmentId ??
                    response.AppointmentId;

                if (!appointmentId) {
                    message.html(`
                        <div class="alert alert-warning">
                            La respuesta no contiene el ID de la cita.
                        </div>
                    `);
                    return;
                }

                message.html(`
                    <div class="alert alert-success">
                        Reserva creada correctamente.
                    </div>
                `);

                window.location.href =
                    "/Payments/Index?appointmentId=" +
                    encodeURIComponent(appointmentId);
            },

            error: function (xhr) {

                message.html(`
                    <div class="alert alert-danger">
                        ${$("<div>").text(
                    xhr.responseJSON?.message ||
                    "No se pudo crear la reserva."
                ).html()}
                    </div>
                `);
            },

            complete: function () {
                button.prop("disabled", false)
                    .text("Confirmar reserva");
            }
        });
    });
});