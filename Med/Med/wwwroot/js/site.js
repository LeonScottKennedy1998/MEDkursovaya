// wwwroot/js/theme.js
document.addEventListener('DOMContentLoaded', function () {
    // Применяем тему при загрузке страницы
    applyTheme(document.body.getAttribute('data-theme') || 'light');

    // Обработчик для формы профиля
    const themeSelect = document.querySelector('select[name="Theme"]');
    if (themeSelect) {
        themeSelect.addEventListener('change', function () {
            setTheme(this.value);
        });
    }
});

function setTheme(themeName) {
    // Мгновенно применяем тему
    applyTheme(themeName);

    // Сохраняем в localStorage для мгновенного применения на других страницах
    localStorage.setItem('theme', themeName);

    // Можно также отправить на сервер через AJAX, если нужно сохранить сразу
    // saveThemeToServer(themeName);
}

function applyTheme(themeName) {
    document.body.setAttribute('data-theme', themeName);
    document.documentElement.setAttribute('data-theme', themeName);
}

// Функция для сохранения темы на сервер через AJAX (опционально)
function saveThemeToServer(themeName) {
    fetch('/api/theme', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ theme: themeName })
    }).catch(error => console.error('Error saving theme:', error));
}

// При загрузке проверяем localStorage
const savedTheme = localStorage.getItem('theme');
if (savedTheme) {
    applyTheme(savedTheme);
}