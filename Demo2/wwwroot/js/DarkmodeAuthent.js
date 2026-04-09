function toggleDarkMode() {
    document.body.classList.toggle('light-mode');
    const btn = document.querySelector('.dark-mode-toggle button');
    if (document.body.classList.contains('light-mode')) {
        btn.innerHTML = '<i class="fas fa-sun"></i> ';
    } else {
        btn.innerHTML = '<i class="fas fa-moon"></i> ';
    }
}
