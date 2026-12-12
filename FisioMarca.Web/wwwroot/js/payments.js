$(document).ready(function () {

    const methodSelect = $("#paymentMethod");
    const proofSection = $("#proofSection");
    const proofInput = $("#paymentProof");

    let requiresProof = true;
    let proofUploaded = false;

    function escapeHtml(value) {
        return $("<div>").text(value ?? "").html();
    }

    function loadMethods() {

        $.ajax({
            url: "/Payments/GetMethods",
            type: "GET",
            dataType: "json",

            success: function (methods) {

                let html = "";

                methods.forEach(method => {

                    html += `
                        <option value="${method.paymentMethodId}"
                                data-requires-proof="${method.requiresProof}">
                            ${escapeHtml(method.methodName)}
                        </option>
                    `;
                });

                methodSelect.html(html);
                updateProofVisibility();
            },

            error: function () {

                methodSelect.html(`
                    <option value="">
                        No se pudieron cargar los métodos
                    </option>
                `);
            }
        });
    }

    function updateProofVisibility() {

        const selected = methodSelect.find(":selected");

        requiresProof =
            String(selected.data("requires-proof")) === "true";

        if (requiresProof) {

            proofSection.show();
            proofInput.prop("required", true);

        } else {

            proofSection.hide();
            proofInput.prop("required", false);

            $("#proofFilePath").val("");

            proofUploaded = false;
        }
    }

    methodSelect.on("change", updateProofVisibility);

    proofInput.on("change", function () {

        proofUploaded = false;
        $("#proofFilePath").val("");

        const file = this.files[0];

        if (!file)
            return;

        const allowed = [".jpg", ".jpeg", ".png", ".pdf"];

        const extension = file.name
            .substring(file.name.lastIndexOf("."))
            .toLowerCase();

        if (file.size > 5 * 1024 * 1024 ||
            !allowed.includes(extension)) {

            alert("Selecciona JPG, PNG o PDF de máximo 5 MB.");

            this.value = "";
            return;
        }

        uploadProof(file);
    });

    function uploadProof(file) {

        const formData = new FormData();

        formData.append("file", file);

        formData.append(
            "__RequestVerificationToken",
            $("#paymentForm input[name='__RequestVerificationToken']").val()
        );

        $("#proofUploadMessage").html(`
            <div class="text-primary">
                Subiendo comprobante...
            </div>
        `);

        $.ajax({
            url: "/Payments/UploadProof",
            type: "POST",
            data: formData,
            processData: false,
            contentType: false,
            dataType: "json",

            success: function (response) {

                $("#proofFilePath").val(response.proofFilePath);

                proofUploaded = true;

                $("#proofUploadMessage").html(`
                    <div class="alert alert-success">
                        Comprobante cargado correctamente.
                    </div>
                `);
            },

            error: function (xhr) {

                proofUploaded = false;

                $("#proofUploadMessage").html(`
                    <div class="alert alert-danger">
                        ${escapeHtml(
                    xhr.responseJSON?.message ||
                    "No se pudo subir el comprobante."
                )}
                    </div>
                `);
            }
        });
    }

    $("#paymentForm").on("submit", function (event) {

        event.preventDefault();

        if (requiresProof && !proofUploaded) {

            $("#paymentMessage").html(`
                <div class="alert alert-warning">
                    Primero debes cargar el comprobante.
                </div>
            `);

            return;
        }

        const button = $("#btnRegisterPayment");

        button.prop("disabled", true)
            .text("Registrando pago...");

        $.ajax({
            url: $(this).attr("action"),
            type: "POST",
            data: $(this).serialize(),
            dataType: "json",

            success: function (response) {

                $("#paymentMessage").html(`
                    <div class="alert alert-success">
                        ${escapeHtml(response.message)}
                    </div>
                `);

                $("#paymentForm")
                    .find("input,select,button")
                    .prop("disabled", true);
            },

            error: function (xhr) {

                $("#paymentMessage").html(`
                    <div class="alert alert-danger">
                        ${escapeHtml(
                    xhr.responseJSON?.message ||
                    "No se pudo registrar el pago."
                )}
                    </div>
                `);
            },

            complete: function () {

                button.prop("disabled", false)
                    .text("Registrar pago");
            }
        });
    });

    loadMethods();
});