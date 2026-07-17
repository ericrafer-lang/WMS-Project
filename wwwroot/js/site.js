// Theme (dark/light) — persisted in localStorage so it survives page loads.
// NOTE: this script tag sits at the end of <body>, so the DOM is already
// parsed by the time this file runs — no need to wait for DOMContentLoaded
// (waiting for it here would mean the event already fired and the
// listener below would never run).
(function () {
    const root = document.documentElement;

    const themeBtn = document.getElementById('themeToggle');
    if (themeBtn) {
        updateThemeIcon();

        themeBtn.addEventListener('click', function () {
            const isDark = root.getAttribute('data-theme') === 'dark';
            if (isDark) {
                root.removeAttribute('data-theme');
                localStorage.setItem('wms-theme', 'light');
            } else {
                root.setAttribute('data-theme', 'dark');
                localStorage.setItem('wms-theme', 'dark');
            }
            updateThemeIcon();
        });
    }

    function updateThemeIcon() {
        const isDark = root.getAttribute('data-theme') === 'dark';
        themeBtn.innerHTML = isDark ? '<i class="bi bi-sun"></i>' : '<i class="bi bi-moon-stars"></i>';
    }

    // Sidebar collapse — persisted in localStorage.
    const sidebar = document.getElementById('appSidebar');
    const collapseBtn = document.getElementById('sidebarCollapseBtn');
    if (sidebar && collapseBtn) {
        if (localStorage.getItem('wms-sidebar-collapsed') === 'true') {
            sidebar.classList.add('collapsed');
        }

        collapseBtn.addEventListener('click', function () {
            sidebar.classList.toggle('collapsed');
            localStorage.setItem('wms-sidebar-collapsed', sidebar.classList.contains('collapsed'));
        });
    }
})();
