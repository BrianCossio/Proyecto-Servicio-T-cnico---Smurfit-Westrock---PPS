function aplicarSemaforo(selector = ".estado-celda") {
    const estados = document.querySelectorAll(selector);

    estados.forEach(td => {
        const texto = td.textContent?.trim();
        const valor = parseInt(texto);

        console.log("Celda encontrada:", texto);

        let clase = "", titulo = "";

        switch (valor) {
            case 1: clase = "verde"; titulo = "Bueno"; break;
            case 2: clase = "amarillo"; titulo = "Regular"; break;
            case 3: clase = "rojo"; titulo = "Malo"; break;
            default:
                clase = "gris";
                titulo = "Sin estado";
                break;
        }


        td.innerHTML = `<span class="semaforo ${clase}" title="${titulo}"></span>`;
    });
}

document.addEventListener("DOMContentLoaded", () => {
    console.log("DOM cargado: ejecutando aplicarSemaforo");
    aplicarSemaforo();
});
