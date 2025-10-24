
$(document).ready(function () {
    // Configuración de DataTables
    var table = $('#tablaHistorial').DataTable({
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
        dom: 't', // solo tabla, sin controles nativos de búsqueda o paginación
        /*fixedHeader: true*/ // Opción añadida para mantener el encabezado fijo
    });

    $('#tablaHistorial_filter').hide(); // Ocultar el buscador nativo

    // Filtrar tabla según input del navbar en tiempo real
    $('.search-navbar-form input[name="query"]').on('input', function () {
        var value = $(this).val();
        table.search(value).draw();
    });

    // Evitar envío del formulario para que no recargue la página
    $('.search-navbar-form').on('submit', function (e) {
        e.preventDefault();
    });

    // Ocultar alertas después de 4 segundos
    setTimeout(() => {
        const alertSuccess = document.getElementById('alert-success');
        const alertError = document.getElementById('alert-error');
        if (alertSuccess) {
            alertSuccess.style.transition = "opacity 0.5s ease";
            alertSuccess.style.opacity = 0;
            setTimeout(() => alertSuccess.remove(), 500);
        }
        if (alertError) {
            alertError.style.transition = "opacity 0.5s ease";
            alertError.style.opacity = 0;
            setTimeout(() => alertError.remove(), 500);
        }
    }, 4000);

    // Modal para crear historial
    $('#btnAbrirModalCrear').on('click', function () {
        $.get('/HistorialVisitas/CrearHistorialVisita', function (html) {
            // Crear el modal dinámicamente si no existe
            if (!$('#modalCrearHistorial').length) {
                $('body').append(`
                    <div id="modalCrearHistorial" class="modal-custom">
                        <div class="modal-content-custom">
                            <span class="modal-close" id="cerrarModal">&times;</span>
                            <div id="contenidoFormularioCrear"></div>
                        </div>
                    </div>
                `);
            }

            $('#contenidoFormularioCrear').html(html);
            $('#modalCrearHistorial').fadeIn();
            $('#cerrarModal').on('click', function () {
                $('#modalCrearHistorial').fadeOut();
            });

            // Inicializar lógica del formulario de creación
            initHistorialVisitaForm("#modalCrearHistorial");
        }).fail(function (xhr, status, error) {
            console.error("Error al cargar el formulario de creación:", status, error, xhr.responseText);
            alert("Error al cargar el formulario de creación: " + (xhr.responseJSON?.details || error));
        });
    });

    // Modal para editar historial
    $(document).on('click', '.btn-modificar', function () {
        const id = $(this).data('id');
        $.get(`/HistorialVisitas/EditarHistorialVisita/${id}`, function (html) {
            // Crear el modal dinámicamente si no existe
            if (!$('#modalEditarHistorial').length) {
                $('body').append(`
                    <div id="modalEditarHistorial" class="modal-custom">
                        <div class="modal-content-custom">
                            <span class="modal-close" id="cerrarModalEditar">&times;</span>
                            <div id="contenidoFormularioEditar"></div>
                        </div>
                    </div>
                `);
            }

            $('#contenidoFormularioEditar').html(html);
            $('#modalEditarHistorial').fadeIn(function () {
                // Inicializar el formulario después de que el modal esté visible
                inicializarFormularioEditar();
            });

            // Cerrar modal
            $('#cerrarModalEditar').on('click', function () {
                $('#modalEditarHistorial').fadeOut();
            });
        }).fail(function (xhr, status, error) {
            console.error("Error al cargar el formulario de edición:", status, error, xhr.responseText);
            alert("Error al cargar el formulario de edición: " + (xhr.responseJSON?.details || error));
        });
    });

    // Función para inicializar el formulario de creación
    function initHistorialVisitaForm(modalId) {
        const $modal = $(modalId);
        const form = $modal.find('#formCrearHistorial');
        if (form.length) {
            // Cargar series iniciales (puede que no haya datos prellenados en creación)
            const empaque = $modal.find('#empaque').val();
            cargarSeriesPorEmpaque(empaque, null);

            // Configurar cambio de empaque
            $modal.find('#empaque').on('change', function () {
                const empaque = $(this).val();
                cargarSeriesPorEmpaque(empaque, null);
            });

            // Configurar cambio de serie
            $modal.find('#serie').on('change', function () {
                const serie = $(this).val();
                autocompletarDesdeSerie(serie);
            });

            // Enviar formulario con AJAX
            form.on('submit', function (e) {
                e.preventDefault();
                const url = form.attr('action');
                const data = form.serialize();

                $.ajax({
                    type: 'POST',
                    url: url,
                    data: data,
                    success: function (response) {
                        if (response.success) {
                            $('#modalCrearHistorial').fadeOut();
                            location.reload(); // Recargar para actualizar la tabla
                        } else {
                            $('#contenidoFormularioCrear').html(response); // Mostrar errores de validación
                        }
                    },
                    error: function (xhr) {
                        console.error("Error al enviar el formulario:", xhr.responseText);
                        alert('Error al procesar el formulario.');
                    }
                });
            });

            // Calcular próxima PM
            const finalizacionInput = $modal.find('#finalizacion')[0];
            if (finalizacionInput) {
                calcularProxPMDesdeFinalizacion();
                finalizacionInput.addEventListener('change', calcularProxPMDesdeFinalizacion);
            }
        } else {
            console.error("El formulario #formCrearHistorial no está presente en el DOM");
        }
    }

    // Función para inicializar el formulario de edición
    function inicializarFormularioEditar() {
        if ($("#formEditarHistorial").length) {
            // Cargar series iniciales
            const empaque = $("#empaque").val();
            const serieInicial = $("#serieInicial").val();
            console.log("Empaque inicial:", empaque);
            console.log("Serie inicial:", serieInicial);

            cargarSeriesPorEmpaque(empaque, serieInicial);

            // Configurar cambio de empaque
            $("#empaque").change(function () {
                const empaque = $(this).val();
                cargarSeriesPorEmpaque(empaque, null);
            });

            // Configurar cambio de serie
            $("#serie").change(function () {
                const serie = $(this).val();
                autocompletarDesdeSerie(serie);
            });

            // Configurar validación
            if (typeof $.validator !== 'undefined' && typeof $.validator.unobtrusive !== 'undefined') {
                $("#formEditarHistorial").validate({
                    errorClass: "error-validacion"
                });
            } else {
                console.warn("jquery.validate o unobtrusive no están cargados");
            }

            // Ejecutar cálculo de prox_pm si el campo existe
            const finalizacionInput = document.getElementById("finalizacion");
            if (finalizacionInput) {
                calcularProxPMDesdeFinalizacion();
                finalizacionInput.addEventListener("change", calcularProxPMDesdeFinalizacion);
            } else {
                console.warn("El campo #finalizacion no está presente al inicializar");
            }
        } else {
            console.error("El formulario #formEditarHistorial no está presente en el DOM");
        }
    }

    // Función para calcular la próxima PM
    function calcularProxPMDesdeFinalizacion() {
        const finalizacionInput = document.getElementById("finalizacion");
        const proxPmInput = document.getElementById("prox_pm");
        if (finalizacionInput && proxPmInput) {
            const finalizacion = new Date(finalizacionInput.value);
            if (!isNaN(finalizacion)) {
                finalizacion.setMonth(finalizacion.getMonth() + 6);
                const year = finalizacion.getFullYear();
                const month = String(finalizacion.getMonth() + 1).padStart(2, '0');
                const day = String(finalizacion.getDate()).padStart(2, '0');
                const hours = String(finalizacion.getHours()).padStart(2, '0');
                const minutes = String(finalizacion.getMinutes()).padStart(2, '0');
                const formatted = `${year}-${month}-${day}T${hours}:${minutes}`;
                proxPmInput.value = formatted;
            }
        } else {
            console.warn("Campos #finalizacion o #prox_pm no encontrados");
        }
    }

    // Función para autocompletar marca, modelo y producción desde la serie
    function autocompletarDesdeSerie(serie) {
        if (serie) {
            fetch(`/HistorialVisitas/ObtenerDatosPorSerie?serie=${encodeURIComponent(serie)}`)
                .then(response => response.json())
                .then(data => {
                    if (data) {
                        $("#marca").val(data.marca || '');
                        $("#modelo").val(data.modelo || '');
                        $("#produccion").val(data.produccion || '');
                    } else {
                        $("#marca").val('');
                        $("#modelo").val('');
                        $("#produccion").val('');
                    }
                })
                .catch(error => console.error('Error al autocompletar desde serie:', error));
        } else {
            $("#marca").val('');
            $("#modelo").val('');
            $("#produccion").val('');
        }
    }

    // Función para cargar series según el empaque
    function cargarSeriesPorEmpaque(empaque, serieInicial) {
        const serieSelect = $("#serie");
        serieSelect.empty();
        serieSelect.append('<option value="">Seleccione una serie</option>');

        if (empaque) {
            $.ajax({
                url: '/HistorialVisitas/ObtenerSeriesPorEmpaque',
                type: 'GET',
                data: { empaque: empaque },
                success: function (data) {
                    console.log("Series devueltas:", data);

                    if (data && data.length > 0) {
                        $.each(data, function (index, serie) {
                            serieSelect.append(`<option value="${serie}">${serie}</option>`);
                        });

                        if (serieInicial && data.includes(serieInicial)) {
                            serieSelect.val(serieInicial);
                            autocompletarDesdeSerie(serieInicial);
                            console.log("Serie seleccionada:", serieSelect.val());
                        } else {
                            // Si la serie inicial no está en la lista, añadirla manualmente
                            if (serieInicial) {
                                serieSelect.append(`<option value="${serieInicial}">${serieInicial}</option>`);
                                serieSelect.val(serieInicial);
                                autocompletarDesdeSerie(serieInicial);
                                console.log("Serie inicial añadida manualmente:", serieInicial);
                            } else {
                                $("#marca").val('');
                                $("#modelo").val('');
                                $("#produccion").val('');
                            }
                        }
                    } else {
                        console.warn("No se recibieron series para el empaque:", empaque);
                        // Añadir la serie inicial aunque no haya otras series
                        if (serieInicial) {
                            serieSelect.append(`<option value="${serieInicial}">${serieInicial}</option>`);
                            serieSelect.val(serieInicial);
                            autocompletarDesdeSerie(serieInicial);
                            console.log("Serie inicial añadida manualmente (sin otras series):", serieInicial);
                        } else {
                            $("#marca").val('');
                            $("#modelo").val('');
                            $("#produccion").val('');
                        }
                    }
                },
                error: function (xhr, status, error) {
                    console.error("Error al cargar series:", status, error, xhr.responseText);
                    alert("Error al cargar las series: " + (xhr.responseJSON?.details || error));
                    // Añadir la serie inicial en caso de error
                    if (serieInicial) {
                        serieSelect.append(`<option value="${serieInicial}">${serieInicial}</option>`);
                        serieSelect.val(serieInicial);
                        autocompletarDesdeSerie(serieInicial);
                        console.log("Serie inicial añadida manualmente (error AJAX):", serieInicial);
                    }
                }
            });
        } else {
            console.warn("No hay empaque seleccionado");
            // Añadir la serie inicial si existe
            if (serieInicial) {
                serieSelect.append(`<option value="${serieInicial}">${serieInicial}</option>`);
                serieSelect.val(serieInicial);
                autocompletarDesdeSerie(serieInicial);
                console.log("Serie inicial añadida manualmente (sin empaque):", serieInicial);
            } else {
                $("#marca").val('');
                $("#modelo").val('');
                $("#produccion").val('');
            }
        }
    }
});