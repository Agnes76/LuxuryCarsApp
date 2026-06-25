document.addEventListener('DOMContentLoaded', function () {
    var toggle = document.getElementById('menuToggle');
    var nav = document.getElementById('mobileNav');

    function closeMenu() {
        nav.classList.remove('open');
        toggle.classList.remove('open');
        toggle.setAttribute('aria-expanded', 'false');
    }

    function openMenu() {
        nav.classList.add('open');
        toggle.classList.add('open');
        toggle.setAttribute('aria-expanded', 'true');
    }

    if (toggle && nav) {
        toggle.addEventListener('click', function (e) {
            e.stopPropagation();
            nav.classList.contains('open') ? closeMenu() : openMenu();
        });

        // Close when a nav link is clicked
        nav.querySelectorAll('a').forEach(function (link) {
            link.addEventListener('click', closeMenu);
        });

        // Close on outside click
        document.addEventListener('click', function (e) {
            if (nav.classList.contains('open') && !nav.contains(e.target) && !toggle.contains(e.target)) {
                closeMenu();
            }
        });

        // Close on Escape
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape') closeMenu();
        });
    }

    // Favorite/heart toggle on vehicle cards
    document.querySelectorAll('.la-heart').forEach(function (btn) {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            btn.innerHTML = btn.innerHTML.trim() === '♥' ? '♡' : '♥';
            btn.style.color = btn.innerHTML.trim() === '♥' ? '#ff6a1a' : '#555';
        });
    });
});
