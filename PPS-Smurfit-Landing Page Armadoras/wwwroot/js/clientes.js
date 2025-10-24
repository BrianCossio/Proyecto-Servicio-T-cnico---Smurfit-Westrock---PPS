function abrirModal(url) {
    $.get(url, function (data) {
        $('#modalContainer').html(
            '<div class="modal-content">' +
            '<button class="modal-close" onclick="cerrarModal()">×</button>' +
            data +
            '</div>'
        );
        $('#modalContainer').show();
        inicializarFormularioModal();
    });
}

function cerrarModal() {
    $('#modalContainer').hide();
    $('#modalContainer').empty();
}

function inicializarFormularioModal() {
    $.validator.unobtrusive.parse('form');
    $('form').on('submit', function (e) {
        e.preventDefault();
        var $form = $(this);
        if ($form.valid()) {
            $.ajax({
                type: 'POST',
                url: $form.attr('action'),
                data: $form.serialize(),
                success: function (data) {
                    if (data.success) {
                        cerrarModal();
                        location.reload();
                    } else {
                        $('#modalContainer').html(
                            '<div class="modal-content">' +
                            '<button class="modal-close" onclick="cerrarModal()">×</button>' +
                            data +
                            '</div>'
                        );
                        $.validator.unobtrusive.parse('#modalContainer form');
                    }
                },
                error: function () {
                    alert('Ocurrió un error al procesar la solicitud.');
                }
            });
        }
    });
}

function inicializarDataTables(tablaId, esClientes) {
    var config = {
        searching: true,
        paging: false,
        ordering: true,
        order: [], // Esto desactiva el orden inicial predeterminado
        language: {
            search: "Buscar:",
            emptyTable: "No hay datos disponibles",
            info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
            infoEmpty: "Mostrando 0 a 0 de 0 registros",
            infoFiltered: "(filtrado de _MAX_ registros totales)",
            zeroRecords: "No se encontraron registros coincidentes"
        }
    };

    if (esClientes) {
        config.language.url = "//cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json";
        config.dom = 't';
    }

    var tabla = $(tablaId).DataTable(config);

    $('.search-navbar-form input[type="search"]').on('keyup input', function () {
        tabla.search(this.value).draw();
    });

    $('.search-navbar-form input[type="search"]').on('keypress', function (e) {
        if (e.which === 13) {
            e.preventDefault();
        }
    });
}

//Para los botones de desactivar/baja cliente o sucursal
function confirmarDesactivacion(tipo, nuevoEstado) {
    var mensaje = '';
    if (tipo === 'cliente') {
        mensaje = nuevoEstado === 'inactivo'
            ? "¿Está seguro de que desea desactivar este cliente? Esto también desactivará todas sus sucursales y desasociará todas sus máquinas."
            : "¿Está seguro de que desea activar este cliente?";
    } else {
        mensaje = nuevoEstado === 'baja'
            ? "¿Está seguro de que desea desactivar esta sucursal? Esto desasociará todas las máquinas asociadas y las cambiará a 'back-up'."
            : "¿Está seguro de que desea activar esta sucursal?";
    }
    return confirm(mensaje);
}