$(document).ready(function () {
    var table = $('#tablaUbicacion').DataTable({
        searching: true,
        paging: false,
        ordering: true,
        order: [], // Esto desactiva el orden inicial predeterminado
        language: {
            emptyTable: "No hay datos disponibles",
            info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
            infoEmpty: "Mostrando 0 a 0 de 0 registros",
            infoFiltered: "(filtrado de _MAX_ registros totales)",
            zeroRecords: "No se encontraron registros coincidentes"
        },
        dom: 't' // mostrar solo tabla, sin controles nativos
    });

    $('#tablaUbicacion_filter').hide(); // ocultar buscador nativo

    // Filtrar tabla con input del navbar en tiempo real
    $('.search-navbar-form input[name="query"]').on('input', function () {
        var value = $(this).val();
        table.search(value).draw();
    });

    // Evitar recarga al enviar formulario
    //$('.search-navbar-form').on('submit', function (e) {
    //    e.preventDefault();
    //});

    // Ocultar alertas después de 4 segundos
    //setTimeout(() => {
    //    const alertSuccess = document.getElementById('alert-success');
    //    const alertError = document.getElementById('alert-error');
    //    if (alertSuccess) {
    //        alertSuccess.style.transition = "opacity 0.5s ease";
    //        alertSuccess.style.opacity = 0;
    //        setTimeout(() => alertSuccess.remove(), 500);
    //    }
    //    if (alertError) {
    //        alertError.style.transition = "opacity 0.5s ease";
    //        alertError.style.opacity = 0;
    //        setTimeout(() => alertError.remove(), 500);
    //    }
    //}, 4000);
});
