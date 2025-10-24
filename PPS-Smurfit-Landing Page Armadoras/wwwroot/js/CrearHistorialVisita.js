function initHistorialVisitaForm(context = document) {
    const $ctx = $(context);

    $ctx.find("#empaque").off("change").on("change", function () {
        var empaque = $(this).val();
        if (empaque) {
            $.ajax({
                url: '/HistorialVisitas/ObtenerSeriesPorEmpaque',
                type: 'GET',
                data: { empaque: empaque },
                success: function (data) {
                    var serieSelect = $ctx.find("#serie");
                    serieSelect.empty();
                    serieSelect.append('<option value="">Seleccione una serie</option>');
                    if (data && data.length > 0) {
                        $.each(data, function (index, serie) {
                            serieSelect.append('<option value="' + serie + '">' + serie + '</option>');
                        });
                    }
                    $ctx.find("#marca").val('');
                    $ctx.find("#modelo").val('');
                    $ctx.find("#produccion").val('');
                },
                error: function (xhr, status, error) {
                    console.error('Error al cargar las series:', xhr.status, error, xhr.responseText);
                    alert('Error al cargar las series: ' + xhr.status + ' - ' + (xhr.responseJSON?.details || error));
                }
            });
        } else {
            $ctx.find("#serie").empty().append('<option value="">Seleccione una serie</option>');
            $ctx.find("#marca").val('');
            $ctx.find("#modelo").val('');
            $ctx.find("#produccion").val('');
        }
    });

    $ctx.find("#serie").off("change").on("change", autocompletarDesdeSerie);

    $ctx.find("#finalizacion").off("change").on("change", calcularProxPMDesdeFinalizacion);

    // Inicializar validación
    $.validator.unobtrusive.parse($ctx.find("form"));

    // Calcular PM al cargar
    calcularProxPMDesdeFinalizacion();
}

function autocompletarDesdeSerie() {
    var serie = $("#serie").val();
    if (serie) {
        fetch(`/HistorialVisitas/ObtenerDatosPorSerie?serie=${encodeURIComponent(serie)}`)
            .then(response => response.json())
            .then(data => {
                if (data) {
                    $("#marca").val(data.marca || '');
                    $("#modelo").val(data.modelo || '');
                    $("#produccion").val(data.produccion || '');
                }
            })
            .catch(error => console.error('Error al autocompletar desde serie:', error));
    }
}

function calcularProxPMDesdeFinalizacion() {
    const finalizacionInput = document.getElementById("finalizacion");
    const proxPmInput = document.getElementById("prox_pm");
    const finalizacion = new Date(finalizacionInput.value);
    if (!isNaN(finalizacion)) {
        finalizacion.setMonth(finalizacion.getMonth() + 6);
        const year = finalizacion.getFullYear();
        const month = String(finalizacion.getMonth() + 1).padStart(2, '0');
        const day = String(finalizacion.getDate()).padStart(2, '0');
        const hours = String(finalizacion.getHours()).padStart(2, '0');
        const minutes = String(finalizacion.getMinutes()).padStart(2, '0');
        proxPmInput.value = `${year}-${month}-${day}T${hours}:${minutes}`;
    }
}

