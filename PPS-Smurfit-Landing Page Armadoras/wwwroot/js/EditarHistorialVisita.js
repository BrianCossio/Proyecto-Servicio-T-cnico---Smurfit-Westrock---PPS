// Manejar cambio de empaque
$("#empaque").change(function () {
    const empaque = $(this).val();
    if (empaque) {
        $.ajax({
            url: '/HistorialVisitas/ObtenerSeriesPorEmpaque',
            type: 'GET',
            data: { empaque: empaque },
            success: function (data) {
                const serieSelect = $("#serie");
                serieSelect.empty();
                serieSelect.append('<option value="">Seleccione una serie</option>');
                if (data && data.length > 0) {
                    $.each(data, function (index, serie) {
                        serieSelect.append(`<option value="${serie}">${serie}</option>`);
                    });
                }
                $("#marca").val('');
                $("#modelo").val('');
                $("#produccion").val('');
            },
            error: function (xhr, status, error) {
                console.error("Error al cargar series:", status, error, xhr.responseText);
                alert("Error al cargar las series: " + (xhr.responseJSON?.details || error));
            }
        });
    } else {
        $("#serie").empty().append('<option value="">Seleccione una serie</option>');
        $("#marca").val('');
        $("#modelo").val('');
        $("#produccion").val('');
    }
});

// Manejar cambio de serie
$("#serie").change(function () {
    const serie = document.getElementById("serie").value;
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
    } else {
        $("#marca").val('');
        $("#modelo").val('');
        $("#produccion").val('');
    }
});

// Manejar cambio de finalización
$("#finalizacion").change(function () {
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
});

