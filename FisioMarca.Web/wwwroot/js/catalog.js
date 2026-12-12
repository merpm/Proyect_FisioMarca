$(document).ready(function () {

    const container = $("#servicesContainer");
    let services = [];

    function escapeHtml(value) {
        return $("<div>").text(value ?? "").html();
    }

    function loadServices() {

        $.ajax({
            url: "/Catalog/GetServices",
            type: "GET",
            dataType: "json",

            success: function (response) {

                services = Array.isArray(response)
                    ? response
                    : response.items ||
                    response.services ||
                    response.data ||
                    [];

                renderServices(services);
            },

            error: function (xhr) {

                container.html(`
                    <div class="col-12">
                        <div class="alert alert-danger">
                            ${escapeHtml(
                    xhr.responseJSON?.message ||
                    "No se pudo cargar el catálogo."
                )}
                        </div>
                    </div>
                `);
            }
        });
    }

    function renderServices(data) {

        if (!data || data.length === 0) {

            container.html(`
                <div class="col-12">
                    <div class="fm-empty-state">
                        <h3>No hay servicios disponibles</h3>
                        <p>Vuelve a consultar más tarde.</p>
                    </div>
                </div>
            `);

            return;
        }

        let html = "";

        data.forEach(service => {

            const id = service.serviceId ?? service.ServiceId;

            const name = service.serviceName ??
                service.ServiceName ??
                "Servicio";

            const description = service.description ??
                service.Description ??
                "Atención fisioterapéutica.";

            const duration = service.durationMinutes ??
                service.DurationMinutes ??
                0;

            const price = service.price ??
                service.Price ??
                0;

            const category = service.categoryName ??
                service.CategoryName ??
                "Fisioterapia";

            html += `
                <div class="col-lg-4 col-md-6">

                    <div class="fm-service-card">

                        <div class="fm-service-icon">FM</div>

                        <span class="fm-service-category">
                            ${escapeHtml(category)}
                        </span>

                        <h3>${escapeHtml(name)}</h3>

                        <p>${escapeHtml(description)}</p>

                        <div class="fm-service-info">
                            <span>${duration} minutos</span>
                            <strong>
                                S/ ${Number(price).toFixed(2)}
                            </strong>
                        </div>

                        <button type="button"
                                class="btn fm-btn-primary btn-add-cart"
                                data-service-id="${Number(id)}">
                            Agregar al carrito
                        </button>

                    </div>
                </div>
            `;
        });

        container.html(html);
    }

    $("#btnSearchServices").on("click", function () {

        const search = $("#serviceSearch").val()
            .toLowerCase()
            .trim();

        const filtered = services.filter(service => {

            const name = (
                service.serviceName ??
                service.ServiceName ??
                ""
            ).toLowerCase();

            return name.includes(search);
        });

        renderServices(filtered);
    });

    $("#serviceSearch").on("keyup", function (event) {
        if (event.key === "Enter") {
            $("#btnSearchServices").click();
        }
    });

    container.on("click", ".btn-add-cart", function () {

        const button = $(this);
        const serviceId = Number(button.data("service-id"));

        button.prop("disabled", true);

        $.ajax({
            url: "/Cart/AddItem",
            type: "POST",

            data: {
                serviceId: serviceId,
                treatmentPlanSessionId: "",
                __RequestVerificationToken:
                    $("#catalogTokenForm input[name='__RequestVerificationToken']").val()
            },

            success: function (response) {

                $("#catalogMessage").html(`
                    <div class="alert alert-success">
                        Servicio agregado correctamente al carrito.
                    </div>
                `);
            },

            error: function (xhr) {

                $("#catalogMessage").html(`
                    <div class="alert alert-danger">
                        ${escapeHtml(
                    xhr.responseJSON?.message ||
                    "No se pudo agregar el servicio."
                )}
                    </div>
                `);
            },

            complete: function () {
                button.prop("disabled", false);
            }
        });
    });

    loadServices();
});