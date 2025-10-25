document.addEventListener('keydown', function (e) {
    // Не срабатывает, если в фокусе инпут или textarea
    if (['INPUT', 'TEXTAREA'].includes(e.target.tagName)) return;

    // Alt + Shift + H — Главная
    if (e.altKey && e.shiftKey && e.key.toLowerCase() === 'h') {
        e.preventDefault();
        window.location.href = '/Home/Index';
    }

    // Alt + Shift + L — Каталог
    if (e.altKey && e.shiftKey && e.key.toLowerCase() === 'l') {
        e.preventDefault();
        window.location.href = '/Home/Catalog';
    }

    // Alt + Shift + R — Корзина
    if (e.altKey && e.shiftKey && e.key.toLowerCase() === 'r') {
        e.preventDefault();
        window.location.href = '/Cart/Index';
    }

    // Alt + Shift + F — Заказы
    if (e.altKey && e.shiftKey && e.key.toLowerCase() === 'f') {
        e.preventDefault();
        window.location.href = '/Order/Index';
    }

    // Alt + Shift + P — Профиль
    if (e.altKey && e.shiftKey && e.key.toLowerCase() === 'p') {
        e.preventDefault();
        window.location.href = '/Profile/Index';
    }

    // Alt + Shift + B — Назад (Back)
    if (e.altKey && e.shiftKey && e.key.toLowerCase() === 'b') {
        e.preventDefault();
        window.history.back();
    }


    // Alt + Shift + ↑ — Прокрутить вверх
    if (e.altKey && e.shiftKey && e.key === 'ArrowUp') {
        e.preventDefault();
        window.scrollTo({ top: 0, behavior: 'smooth' });
    }

    // Alt + Shift + ↓ — Прокрутить вниз
    if (e.altKey && e.shiftKey && e.key === 'ArrowDown') {
        e.preventDefault();
        window.scrollTo({ top: document.body.scrollHeight, behavior: 'smooth' });
    }
});
