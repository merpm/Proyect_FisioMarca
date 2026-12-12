$(document).ready(function () {

    const appShell = $(".fm-app-shell");
    const sidebarButton = $("#btnSidebar");

    // Abrir y cerrar menú en pantallas pequeñas.
    sidebarButton.on("click", function () {
        appShell.toggleClass("fm-sidebar-open");
    });

    // Cerrar el menú al seleccionar una opción.
    $(".fm-menu-link").on("click", function () {
        appShell.removeClass("fm-sidebar-open");
    });

    // Identificar la ruta activa.
    const currentPath = window.location.pathname.toLowerCase();

    $(".fm-menu-link").each(function () {

        const linkPath = new URL(
            this.href,
            window.location.origin
        ).pathname.toLowerCase();

        if (linkPath === currentPath) {
            $(this).addClass("active");
        }
    });

    console.log("FisioMarca Web iniciado correctamente.");
});