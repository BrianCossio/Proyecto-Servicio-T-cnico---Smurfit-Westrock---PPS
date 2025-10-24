document.addEventListener("DOMContentLoaded", function () {
    const tabla = document.querySelector("#tablaMaquinas tbody");
    if (!tabla) return;

    const filas = Array.from(tabla.querySelectorAll("tr"));

    filas.forEach(fila => {
        const estado = fila.querySelector("td:nth-child(4)");
        if (!estado) return;

        const textoEstado = estado.textContent.trim().toLowerCase();

        if (textoEstado !== "habilitado") {
            fila.classList.add("fila-deshabilitada");
        }
    });

    // Ordenar: habilitados arriba
    filas.sort((a, b) => {
        const estadoA = a.querySelector("td:nth-child(4)").textContent.trim().toLowerCase();
        const estadoB = b.querySelector("td:nth-child(4)").textContent.trim().toLowerCase();

        if (estadoA === "habilitado" && estadoB !== "habilitado") return -1;
        if (estadoA !== "habilitado" && estadoB === "habilitado") return 1;
        return 0;
    });

    filas.forEach(fila => tabla.appendChild(fila)); // Aplica el nuevo orden
});
