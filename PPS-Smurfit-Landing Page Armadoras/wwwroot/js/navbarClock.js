(function () {
    function updateNavbarClock() {
        const clockElement = document.getElementById('navbarClock');
        if (!clockElement) return;

        const now = new Date();

        // Formato: hh:mm:ss - dd/mm/yyyy
        const timeString = now.toLocaleTimeString([], { hour12: false });
        const dateString = now.toLocaleDateString();

        clockElement.textContent = `${timeString} - ${dateString}`;
    }

    setInterval(updateNavbarClock, 1000);
    updateNavbarClock();
})();
