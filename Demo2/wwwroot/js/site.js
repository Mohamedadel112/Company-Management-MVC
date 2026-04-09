const darkModeToggle = document.getElementById('darkModeToggle');
const body = document.body;

// التحقق إذا كان وضع الـ Dark Mode مفعل مسبقاً
if (localStorage.getItem('darkMode') === 'enabled') {
    body.classList.add('dark-mode');
}

darkModeToggle.addEventListener('click', () => {
    body.classList.toggle('dark-mode');

    if (body.classList.contains('dark-mode')) {
        localStorage.setItem('darkMode', 'enabled');
    } else {
        localStorage.setItem('darkMode', 'disabled');
    }
});