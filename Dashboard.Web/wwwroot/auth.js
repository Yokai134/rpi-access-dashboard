/// <summary>
/// Обработчик формы входа.
/// </summary>
const loginForm = document.getElementById('loginForm');
if (loginForm) {
    loginForm.addEventListener('submit', async (e) => {
        e.preventDefault();
        const loginInput = document.getElementById('login');
        const passwordInput = document.getElementById('password');
        const errorEl = document.getElementById('error');

        if (!loginInput || !passwordInput || !errorEl) return;

        const login = loginInput.value.trim();
        const password = passwordInput.value;
        errorEl.textContent = '';

        try {
            const response = await fetch('/api/login', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ login, password })
            });

            if (!response.ok) {
                throw new Error('Неверный номер карты или пользователь заблокирован');
            }

            const data = await response.json();
            localStorage.setItem('token', data.token);
            localStorage.setItem('user', JSON.stringify(data));
            window.location.href = 'index.html';
        } catch (err) {
            errorEl.textContent = err.message;
        }
    });
}