/// <summary>
/// Обработчик формы входа на дашборд.
/// </summary>
document.getElementById('loginForm').addEventListener('submit', async (e) => {
    e.preventDefault();

    const login = document.getElementById('login').value;
    const password = document.getElementById('password').value;
    const errorEl = document.getElementById('error');

    try {
        // Стучимся в наш же Dashboard API (проксирует запрос в Sensors)
        const response = await fetch('/api/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ login, password })
        });

        if (!response.ok) throw new Error('Неверный логин (номер карты)');

        const data = await response.json();

        // Сохраняем токен в localStorage
        localStorage.setItem('token', data.token);
        localStorage.setItem('user', JSON.stringify(data));

        // Перенаправляем на главную
        window.location.href = 'index.html';
    } catch (err) {
        errorEl.textContent = err.message;
    }
});