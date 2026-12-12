$(document).ready(function () {

    const cartItems = $("#cartItems");

    function escapeHtml(value) {
        return $("<div>").text(value ?? "").html();
    }

    function loadCart() {

        $.ajax({
            url: "/Cart/GetMine",
            type: "GET",
            dataType: "json",

            success: function (cart) {
                renderCart(cart);
            },

            error: function () {
                cartItems.html(`
                    <div class="alert alert-danger">
                        No se pudo cargar el carrito.
                    </div>
                `);
            }
        });
    }

    function renderCart(cart) {

        const items = cart.items || [];

        $("#cartTotalItems").text(cart.totalItems || 0);

        $("#cartDuration").text(
            `${cart.totalDurationMinutes || 0} min`
        );

        $("#cartAmount").text(
            `S/ ${Number(cart.totalAmount || 0).toFixed(2)}`
        );

        if (items.length === 0) {

            cartItems.html(`
                <div class="fm-empty-state">
                    <h3>Tu carrito está vacío</h3>
                    <p>Agrega servicios desde el catálogo.</p>
                    <a href="/Catalog/Index"
                       class="btn fm-btn-primary">
                        Explorar servicios
                    </a>
                </div>
            `);

            return;
        }

        let html = "";

        items.forEach(item => {

            html += `
                <div class="fm-cart-item">

                    <div>
                        <h4>${escapeHtml(item.serviceName)}</h4>

                        <p>
                            Duración: ${item.durationMinutes} minutos
                        </p>

                        <strong>
                            S/ ${Number(item.unitPrice).toFixed(2)}
                        </strong>
                    </div>

                    <button type="button"
                            class="btn btn-outline-danger btn-sm btn-remove-item"
                            data-id="${item.cartItemId}">
                        Eliminar
                    </button>

                </div>
            `;
        });

        cartItems.html(html);
    }

    cartItems.on("click", ".btn-remove-item", function () {

        const id = Number($(this).data("id"));

        if (!confirm("¿Deseas eliminar este servicio?"))
            return;

        $.ajax({
            url: "/Cart/RemoveItem",
            type: "POST",

            data: {
                cartItemId: id,
                __RequestVerificationToken:
                    $("#cartTokenForm input[name='__RequestVerificationToken']").val()
            },

            success: function () {

                $("#cartMessage").html(`
                    <div class="alert alert-success">
                        Servicio eliminado correctamente.
                    </div>
                `);

                loadCart();
            },

            error: function (xhr) {

                $("#cartMessage").html(`
                    <div class="alert alert-danger">
                        ${escapeHtml(
                    xhr.responseJSON?.message ||
                    "No se pudo eliminar el servicio."
                )}
                    </div>
                `);
            }
        });
    });

    loadCart();
});