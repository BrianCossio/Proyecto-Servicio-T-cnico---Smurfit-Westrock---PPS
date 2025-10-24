$(document).ready(function () {
    var table = $('#tablaMaquinas').DataTable({
        searching: true,
        paging: false,
        ordering: true,
        order: [], // Esto desactiva el orden inicial predeterminado
        scrollX: true,       // ✅ Habilita scroll horizontal si lo necesita
        autoWidth: false,
        fixedHeader: true,   // <--- ¡Esta es la clave para la cabecera estática!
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

    // Función para abrir modales
    window.openModal = function (modalId, id = null) {
        const modal = document.getElementById(modalId);
        if (!modal) {
            return;
        }

        const modalBody = document.getElementById(modalId + 'Body');
        if (!modalBody) {
            return;
        }

        // Forzar visibilidad del modal
        modal.style.display = 'block';
        modal.style.zIndex = '1000';
        modal.style.position = 'fixed';
        modal.style.top = '0';
        modal.style.left = '0';
        modal.style.width = '100%';
        modal.style.height = '100%';
        modal.style.background = 'rgba(0, 0, 0, 0.5)';
        modal.style.overflow = 'auto';

        let url;
        switch (modalId) {
            case 'crearMaquinaModal':
                url = '/MaquinasOnly/CrearMaquina';
                break;
            case 'editarMaquinaModal':
                url = '/MaquinasOnly/EditarMaquina?id=' + id;
                break;
            case 'asociarClienteModal':
                url = '/MaquinasOnly/AsociarCliente?id=' + id;
                break;
            default:
                return;
        }

        $.ajax({
            url: url,
            type: 'GET',
            headers: { 'X-Requested-With': 'XMLHttpRequest' },
            success: function (data) {
                modalBody.innerHTML = data;

                // Verificar si el contenido se cargó correctamente
                if (!modalBody.querySelector('.formulario-personalizado')) {
                    modalBody.innerHTML = '<p>Error: No se pudo cargar el formulario.</p>';
                    return;
                }

                // Reinitializar validación para formularios cargados vía AJAX
                const form = $('form', modalBody);
                if (form.length) {
                    form.removeData('validator').removeData('unobtrusiveValidation');
                    $.validator.unobtrusive.parse(form);
                }

                // Inicializar cargarSucursales para AsociarCliente si es necesario
                if (modalId === 'asociarClienteModal' && $('#cuit').val()) {
                    cargarSucursales();
                }

                // Re-inicializar el evento change para el dropdown de marcas después de cargar el modal
                $('#marca').off('change').on('change', function () {
                    var nombreMarca = $(this).val();
                    var modeloSelect = $('#modelo');
                    modeloSelect.empty();
                    modeloSelect.append('<option value="">Seleccione un modelo</option>');

                    if (nombreMarca) {
                        $.ajax({
                            url: '/MaquinasOnly/ObtenerModelosPorMarca',
                            type: 'GET',
                            data: { nombreMarca: nombreMarca },
                            success: function (data) {
                                $.each(data, function (index, modelo) {
                                    modeloSelect.append('<option value="' + modelo.nombre_modelo + '">' + modelo.nombre_modelo + '</option>');
                                });
                            },
                            error: function (error) {
                                console.error('Error al cargar modelos:', error);
                            }
                        });
                    }
                });
            },
            error: function (xhr, status, error) {
                modalBody.innerHTML = '<p>Error al cargar el formulario. Por favor, intenta de nuevo.</p>';
            }
        });
    };

    // Función para cerrar modales
    window.closeModal = function (modalId) {
        const modal = document.getElementById(modalId);
        if (modal) {
            modal.style.display = 'none';
            const modalBody = modal.querySelector('.custom-modal-body');
            if (modalBody) {
                modalBody.innerHTML = ''; // Limpiar contenido del modal al cerrar
            }
        }
    };

    // Manejar envíos de formularios vía AJAX
    $(document).on('submit', 'form', function (e) {
        e.preventDefault();
        const form = $(this);
        if (!form.valid()) {
            return;
        }

        $.ajax({
            url: form.attr('action'),
            type: form.attr('method'),
            data: form.serialize(),
            headers: { 'X-Requested-With': 'XMLHttpRequest' },
            success: function (response) {
                if (response.success) {
                    //$('.custom-modal').css('display', 'none');
                    //$('#alert-success').text(response.message).show();
                    //setTimeout(function () {
                    //    $('#alert-success').fadeOut();
                    //    location.reload();
                    //}, 2000);
                    $('.custom-modal').css('display', 'none');
                    location.reload(); // Confiar en TempData["Success"] para mostrar el mensaje
                } else {
                    const modalBody = form.closest('.custom-modal-body');
                    modalBody.html(response);
                    if (!modalBody.find('.formulario-personalizado').length) {
                        modalBody.html('<p>Error: No se pudo cargar el formulario.</p>');
                        return;
                    }

                    // Reinitializar validación para el formulario actualizado
                    const newForm = $('form', modalBody);
                    if (newForm.length) {
                        newForm.removeData('validator').removeData('unobtrusiveValidation');
                        $.validator.unobtrusive.parse(newForm);
                    }

                    // Reinitializar cargarSucursales si es necesario
                    if (form.attr('action').includes('AsociarCliente') && $('#cuit').val()) {
                        cargarSucursales();
                    }

                    // Re-inicializar el evento change para el dropdown de marcas después de recargar el formulario
                    $('#marca').off('change').on('change', function () {
                        var nombreMarca = $(this).val();
                        var modeloSelect = $('#modelo');
                        modeloSelect.empty();
                        modeloSelect.append('<option value="">Seleccione un modelo</option>');

                        if (nombreMarca) {
                            $.ajax({
                                url: '/MaquinasOnly/ObtenerModelosPorMarca',
                                type: 'GET',
                                data: { nombreMarca: nombreMarca },
                                success: function (data) {
                                    $.each(data, function (index, modelo) {
                                        modeloSelect.append('<option value="' + modelo.nombre_modelo + '">' + modelo.nombre_modelo + '</option>');
                                    });
                                },
                                error: function (error) {
                                    console.error('Error al cargar modelos:', error);
                                }
                            });
                        }
                    });
                }
            },
            error: function (xhr, status, error) {
                alert('Error al procesar el formulario.');
            }
        });
    });

    // Función para cargar sucursales (necesaria para AsociarCliente)
    window.cargarSucursales = function () {
        var cuit = $('#cuit').val();
        var sucursalSelect = $('#cliente_asociado');
        sucursalSelect.empty();
        sucursalSelect.append('<option value="">Seleccione una sucursal</option>');

        if (cuit) {
            $.ajax({
                url: '/MaquinasOnly/ObtenerSucursalesPorCliente',
                type: 'GET',
                data: { cuit: cuit },
                success: function (data) {
                    if (data.length === 0) {
                        sucursalSelect.append('<option value="">No hay sucursales disponibles</option>');
                    } else {
                        $.each(data, function (index, sucursal) {
                            sucursalSelect.append('<option value="' + sucursal.id_sucursal + '">' + sucursal.nombre + '</option>');
                        });
                    }
                },
                error: function (error) {
                    sucursalSelect.append('<option value="">Error al cargar sucursales</option>');
                }
            });
        }
    };

    // Manejar el clic en los botones "Dar Baja"
    $('.btn-baja').on('click', function (e) {
        e.preventDefault();
        const form = $(this).closest('.form-baja');
        const serie = $(this).data('serie');

        const confirmacion = confirm(`¿Está seguro de dar de baja la máquina con serie ${serie}? Esta acción desasociará su cliente/sucursal (si lo posee) y es permanente.`);

        if (confirmacion) {
            $.ajax({
                url: form.attr('action'),
                type: form.attr('method'),
                data: form.serialize(),
                headers: { 'X-Requested-With': 'XMLHttpRequest' },
                success: function (response) {
                    if (response.success) {
                        location.reload(); // Opcional: recargar la página
                    } else {
                        alert('Error al dar de baja la máquina.');
                    }
                },
                error: function (xhr, status, error) {
                    alert('Error al procesar la solicitud.');
                }
            });
        }
    });

    // Manejar el clic en el botón "Enviar a Taller"
    $('.btn-taller').on('click', function (e) {
        e.preventDefault();
        const form = $(this).closest('.form-taller');
        const serie = $(this).data('serie');

        const confirmacion = confirm(`¿Está seguro de enviar la máquina con serie ${serie} a taller? Esto desasociará su cliente actual (si lo tiene) y la asociará al Taller.`);

        if (confirmacion) {
            $.ajax({
                url: form.attr('action'),
                type: form.attr('method'),
                data: form.serialize(),
                headers: { 'X-Requested-With': 'XMLHttpRequest' },
                success: function (response) {
                    if (response.success) {
                        location.reload();
                    } else {
                        alert('Error al enviar la máquina a taller.');
                    }
                },
                error: function (xhr, status, error) {
                    alert('Error al procesar la solicitud.');
                }
            });
        }
    });

    // Manejar el clic en el botón "Desasociar Cliente"
    $('.btn-desasociar').on('click', function (e) {
        e.preventDefault();
        const form = $(this).closest('.form-desasociar');
        const serie = $(this).data('serie');

        const confirmacion = confirm(`¿Estás seguro de que deseas desasociar la máquina con serie ${serie}? Esto cambiará su estado a "back-up".`);

        if (confirmacion) {
            $.ajax({
                url: form.attr('action'),
                type: form.attr('method'),
                data: form.serialize(),
                headers: { 'X-Requested-With': 'XMLHttpRequest' },
                success: function (response) {
                    if (response.success) {
                        location.reload();
                    } else {
                        alert('Error al desasociar el cliente.');
                    }
                },
                error: function (xhr, status, error) {
                    alert('Error al procesar la solicitud.');
                }
            });
        }
    });

    // Función para confirmar desasociación de cliente
    //window.confirmarDesasociacion = function (serie) {
    //    return confirm(`¿Estás seguro de que deseas desasociar la máquina con serie ${serie}? Esto cambiará su estado a "back-up".`);
    //};

    // Función para confirmar la baja
    //window.confirmarBaja = function (serie) {
    //    return confirm(`¿Está seguro de dar de baja la máquina con serie ${serie}? Esta acción desasociará su cliente/sucursal (si lo posee) y es permanente.`);
    //};

    // Función para confirmar envío a taller
    //window.confirmarTaller = function (serie) {
    //    return confirm(`¿Está seguro de enviar la máquina con serie ${serie} a taller? Esto desasociará su cliente actual (si lo tiene) y la asociará al Taller.`);
    //};
});
