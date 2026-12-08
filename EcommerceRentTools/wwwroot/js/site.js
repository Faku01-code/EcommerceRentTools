// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

const menuToggle = document.getElementById('menuToggle');
const mainMenu = document.getElementById('mainMenu');

if (menuToggle && mainMenu) {
    menuToggle.addEventListener('click', () => {
        const isOpen = mainMenu.classList.toggle('menu-open');
        menuToggle.setAttribute('aria-expanded', isOpen.toString());
        menuToggle.setAttribute('aria-label', isOpen ? 'Cerrar menú' : 'Abrir menú');
        menuToggle.querySelector('span').textContent = isOpen ? '×' : '☰';
    });

    mainMenu.querySelectorAll('a').forEach(link => {
        link.addEventListener('click', () => {
            mainMenu.classList.remove('menu-open');
            menuToggle.setAttribute('aria-expanded', 'false');
            menuToggle.setAttribute('aria-label', 'Abrir menú');
            menuToggle.querySelector('span').textContent = '☰';
        });
    });
}
