
$(document).ready(function () {
    // Mostrar mensaje de éxito si está guardado en sessionStorage
    //const successMessage = sessionStorage.getItem('successMessage');
    //if (successMessage) {
    //    if (!$('#mensajeExito').length) {
    //        const alerta = `
    //    <div id="mensajeExito" class="alert alert-success" role="alert" style="display: none;">
    //        ${successMessage}
    //    </div>`;
    //        $('#btnAbrirModalCrear').after(alerta);
    //    }
    //    $('#mensajeExito').fadeIn();
    //    sessionStorage.removeItem('successMessage');
    //    setTimeout(() => $('#mensajeExito').fadeOut(), 2000);
    //}

    // Inicializar DataTable
    var tablaUsuarios = $('#tablaUsuarios').DataTable({
        language: {
           url: '//cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json'

        },
        searching: true,
        lengthChange: false,
        info: false,
        paging: false,
        ordering: true,
        order: [],
        dom: 't'
    });

    const inputBuscador = $('.search-navbar-form input[name="query"]');
    if (inputBuscador.length) {
        inputBuscador.on('input', function () {
            tablaUsuarios.search(this.value).draw();
        });
        inputBuscador.on('keypress', function (e) {
            if (e.which === 13) e.preventDefault();
        });
    }

    // Abrir modal Crear Usuario
    $(document).on('click', '#btnAbrirModalCrear', function () {
        $.get('/Usuarios/Crear', function (html) {
            if (!$('#modalCrearUsuario').length) {
                $('body').append(`
                    <div id="modalCrearUsuario" class="modal-custom">
                        <div class="modal-content-custom">
                            <span class="modal-close" id="cerrarModalCrear">&times;</span>
                            <div id="contenidoModalCrear"></div>
                        </div>
                    </div>
                `);
            }
            $('#contenidoModalCrear').html(html);
            $('#modalCrearUsuario').fadeIn();
            $('#cerrarModalCrear').on('click', function () {
                $('#modalCrearUsuario').fadeOut();
            });
            $(window).on('click', function (e) {
                if (e.target.id === 'modalCrearUsuario') {
                    $('#modalCrearUsuario').fadeOut();
                }
            });
            $('#btnCancelarCrear').on('click', function () {
                $('#modalCrearUsuario').fadeOut();
            });
        }).fail(function (xhr, status, error) {
            console.error("Error al cargar formulario crear usuario:", status, error);
            alert("No se pudo cargar el formulario.");
        });
    });

    // Submit formulario crear usuario
    $(document).on('submit', '#formCrearUsuario', function (e) {
        e.preventDefault();
        var form = $(this);
        var url = form.attr('action');
        var data = form.serialize();
        $.ajax({
            type: 'POST',
            url: url,
            data: data,
            success: function (response) {
                if (response.success) { // Cambiado de response.redirect a response.success
                    $('#modalCrearUsuario').fadeOut();
                    location.reload(); // Confiar en TempData["Success"] para el mensaje
                } else {
                    $('#contenidoModalCrear').html(response);
                }
            },
            error: function (xhr) {
                console.error("Error al enviar el formulario:", xhr.responseText);
                alert('Error inesperado al procesar el formulario.');
            }
        });
    });

    // Abrir modal Crear Usuario usando delegación de eventos
    //$(document).on('click', '#btnAbrirModalCrear', function () {
    //    $.get('/Usuarios/Crear', function (html) {
    //        if (!$('#modalCrearUsuario').length) {
    //            $('body').append(`
    //                <div id="modalCrearUsuario" class="modal-custom">
    //                    <div class="modal-content-custom">
    //                        <span class="modal-close" id="cerrarModalCrear">&times;</span>
    //                        <div id="contenidoModalCrear"></div>
    //                    </div>
    //                </div>
    //            `);
    //        }
    //        $('#contenidoModalCrear').html(html);
    //        $('#modalCrearUsuario').fadeIn();
    //        $('#cerrarModalCrear').on('click', function () {
    //            $('#modalCrearUsuario').fadeOut();
    //        });
    //        $(window).on('click', function (e) {
    //            if (e.target.id === 'modalCrearUsuario') {
    //                $('#modalCrearUsuario').fadeOut();
    //            }
    //        });
    //        $('#btnCancelarCrear').on('click', function () {
    //            $('#modalCrearUsuario').fadeOut();
    //        });
    //    }).fail(function (xhr, status, error) {
    //        console.error("Error al cargar formulario crear usuario:", status, error);
    //        alert("No se pudo cargar el formulario.");
    //    });
    //});

    // Submit formulario crear usuario
    //$(document).on('submit', '#formCrearUsuario', function (e) {
    //    e.preventDefault();
    //    var form = $(this);
    //    var url = form.attr('action');
    //    var data = form.serialize();
    //    $.ajax({
    //        type: 'POST',
    //        url: url,
    //        data: data,
    //        success: function (response) {
    //            if (response.redirect && response.successMessage) {
    //                $('#modalCrearUsuario').hide();
    //                if (!$('#mensajeExito').length) {
    //                    const alerta = `
    //                        <div id="mensajeExito" class="alert alert-success" role="alert" style="display: none;">
    //                            ${successMessage}
    //                        </div>`;
    //                    $('.contenedor-botones-superior').append(alerta);
    //                }
    //                $('#mensajeExito').fadeIn();
    //                setTimeout(() => $('#mensajeExito').fadeOut(), 4000);
    //                sessionStorage.setItem('successMessage', response.successMessage);
    //                location.reload();
    //            } else {
    //                $('#contenidoModalCrear').html(response);
    //            }
    //        },
    //        error: function (xhr) {
    //            console.error("Error al enviar el formulario:", xhr.responseText);
    //            alert('Error inesperado al procesar el formulario.');
    //        }
    //    });
    //});

    // Inicialización DataTable y búsqueda con input navbar (del Index)
    if (!$.fn.DataTable.isDataTable('#tablaUsuarios')) {
        var tabla = $('#tablaUsuarios').DataTable({
            paging: false,
            searching: true,
            info: false,
            lengthChange: false,
            ordering: true,
            order: [],
            language: {
                url: "//cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json"
            },
            dom: 't'
        });
        const inputNavbar = $('input[name="query"]');
        if (inputNavbar.length) {
            inputNavbar.on('keyup input', function () {
                tabla.search(this.value).draw();
            });
            inputNavbar.on('keypress', function (e) {
                if (e.which === 13) e.preventDefault();
            });
        }
    }

    // Abrir modal modificar
    $('.btn-modificar').click(function () {
        var legajo = $(this).data('legajo');
        $('#contenidoModalModificar').load('/Usuarios/Modificar?legajo=' + legajo, function () {
            $('#modalModificarUsuario').show();
        });
    });

    // Abrir modal eliminar
    $('.btn-eliminar').click(function () {
        var legajo = $(this).data('legajo');
        $('#contenidoModalEliminar').load('/Usuarios/Eliminar?legajo=' + legajo, function () {
            $('#modalEliminarUsuario').show();
        });
    });

    // Cerrar modal modificar: botón cancelar y "X"
    $('#modalModificarUsuario').on('click', '#btnCancelarModificar', function () {
        $('#modalModificarUsuario').hide();
        $('#contenidoModalModificar').html('');
    });
    $('#btnCerrarModalModificar').click(function () {
        $('#modalModificarUsuario').hide();
        $('#contenidoModalModificar').html('');
    });
    $('#modalModificarUsuario').click(function (e) {
        if (e.target.id === 'modalModificarUsuario') {
            $('#modalModificarUsuario').hide();
            $('#contenidoModalModificar').html('');
        }
    });

    // Cerrar modal eliminar: "X"
    $('#btnCerrarModalEliminar').click(function () {
        $('#modalEliminarUsuario').hide();
        $('#contenidoModalEliminar').html('');
    });
    $('#modalEliminarUsuario').click(function (e) {
        if (e.target.id === 'modalEliminarUsuario') {
            $('#modalEliminarUsuario').hide();
            $('#contenidoModalEliminar').html('');
        }
    });

    // Cerrar modal crear: "X"
    $('#btnCerrarModalCrear').click(function () {
        $('#modalCrearUsuario').hide();
        $('#contenidoModalCrear').html('');
    });
    $('#modalCrearUsuario').click(function (e) {
        if (e.target.id === 'modalCrearUsuario') {
            $('#modalCrearUsuario').hide();
            $('#contenidoModalCrear').html('');
        }
    });
});

// Mover evento DOMContentLoaded fuera de $(document).ready
window.addEventListener('DOMContentLoaded', () => {
    const alertEliminar = document.getElementById('alert-success-eliminar');
    const btnCrear = document.getElementById('btnAbrirModalCrear');
    if (alertEliminar && btnCrear) {
        btnCrear.parentElement.insertAdjacentElement('afterend', alertEliminar);
    }
});