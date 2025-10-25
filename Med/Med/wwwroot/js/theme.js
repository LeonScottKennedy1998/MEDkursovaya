// wwwroot/js/theme.js
document.addEventListener('DOMContentLoaded', function () {
    // Применяем тему из localStorage или устанавливаем светлую по умолчанию
    const savedTheme = localStorage.getItem('userTheme') || 'light';
    applyTheme(savedTheme);

    // Обработчик для формы профиля
    const themeSelect = document.querySelector('select[name="Theme"]');
    if (themeSelect) {
        // Устанавливаем текущее значение
        themeSelect.value = savedTheme;

        themeSelect.addEventListener('change', function () {
            const newTheme = this.value;
            setUserTheme(newTheme);
        });
    }
});

function setUserTheme(themeName) {
    // Мгновенно применяем тему
    applyTheme(themeName);

    // Сохраняем в localStorage
    localStorage.setItem('userTheme', themeName);

    // Отправляем на сервер через AJAX
    saveThemeToServer(themeName);
}

function applyTheme(themeName) {
    document.body.setAttribute('data-theme', themeName);
    document.documentElement.setAttribute('data-theme', themeName);
}

function saveThemeToServer(themeName) {
    fetch('/api/profile/theme', {  // Изменили URL на API endpoint
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
        },
        body: JSON.stringify({ theme: themeName })
    }).catch(error => console.error('Error saving theme:', error));
}