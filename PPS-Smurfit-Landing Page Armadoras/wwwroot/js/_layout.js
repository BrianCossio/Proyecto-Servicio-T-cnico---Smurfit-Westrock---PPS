document.addEventListener("DOMContentLoaded", function () {

    // ============================================
    // CÓDIGO ORIGINAL - Modal de Logout
    // ============================================
    const logoutForm = document.getElementById("logoutForm");
    const modal = document.getElementById("logoutConfirmModal");
    const confirmBtn = document.getElementById("confirmLogoutBtn");
    const cancelBtn = document.getElementById("cancelLogoutBtn");
    let modalActive = false;

    if (logoutForm && modal && confirmBtn && cancelBtn) {
        logoutForm.addEventListener("submit", function (e) {
            e.preventDefault();
            modal.style.display = "flex";
            modalActive = true;
            document.body.classList.add("modal-open");
        });

        confirmBtn.addEventListener("click", function () {
            modal.style.display = "none";
            modalActive = false;
            document.body.classList.remove("modal-open");
            logoutForm.submit();
        });

        cancelBtn.addEventListener("click", function () {
            modal.style.display = "none";
            modalActive = false;
            document.body.classList.remove("modal-open");
        });

        document.addEventListener("click", function (e) {
            if (modalActive && !e.target.closest(".logout-modal-content")) {
                e.stopPropagation();
                e.preventDefault();
            }
        }, true);

        document.addEventListener("keydown", function (e) {
            if (modalActive && !["Enter", "Escape"].includes(e.key)) {
                e.preventDefault();
            }
        }, true);
    }

    // ============================================
    // CÓDIGO NUEVO - Integración Buscador Navbar
    // ============================================

    const navbarSearchInput = document.querySelector('.search-navbar-form input[name="query"]');
    const navbarSearchForm = document.querySelector('.search-navbar-form');

    if (navbarSearchInput && navbarSearchForm) {

        const currentPath = window.location.pathname.toLowerCase();

        function isMapaView() {
            return currentPath.includes('/monitor/mapa') ||
                currentPath.includes('/mapa') ||
                (typeof window.filterMapaData === 'function');
        }

        // Búsqueda en tiempo real
        navbarSearchInput.addEventListener('input', function (e) {
            const searchTerm = e.target.value.trim();

            if (isMapaView() && typeof window.filterMapaData === 'function') {
                e.preventDefault();
                window.filterMapaData(searchTerm);
                return;
            }
        });

        // Interceptar envío del formulario
        navbarSearchForm.addEventListener('submit', function (e) {
            if (isMapaView() && typeof window.filterMapaData === 'function') {
                e.preventDefault();
                const searchTerm = navbarSearchInput.value.trim();
                window.filterMapaData(searchTerm);
                return false;
            }
        });

        // Limpiar con Escape o borrar todo
        navbarSearchInput.addEventListener('keyup', function (e) {
            if (e.key === 'Escape' || (e.key === 'Backspace' && this.value === '')) {
                if (isMapaView() && typeof window.filterMapaData === 'function') {
                    window.filterMapaData('');
                }
            }
        });

        // Limpiar al cambiar de página
        window.addEventListener('beforeunload', function () {
            if (navbarSearchInput) {
                navbarSearchInput.value = '';
            }
        });
    }

});