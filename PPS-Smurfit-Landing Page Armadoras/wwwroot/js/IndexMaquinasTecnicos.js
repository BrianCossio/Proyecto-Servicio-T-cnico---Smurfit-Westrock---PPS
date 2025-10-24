$(document).ready(function () {
    var table = $('#tablaMaquinas').DataTable({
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
        dom: 't' // solo tabla, sin controles nativos
    });

    $('#tablaMaquinas_filter').hide(); // ocultar buscador nativo

    // Filtrar tabla según input del navbar en tiempo real
    $('.search-navbar-form input[name="query"]').on('input', function () {
        var value = $(this).val();
        table.search(value).draw();
    });

    // Evitar recarga al enviar formulario
    $('.search-navbar-form').on('submit', function (e) {
        e.preventDefault();
    });
});