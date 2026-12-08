// Адрес нашего API (при необходимости поменяй порт)
const API_BASE_URL = 'https://localhost:7000/api';

const token = localStorage.getItem('token');
if (!token && window.location.pathname !== '/login.html') {
    window.location.href = 'login.html';
}

// Функция для загрузки истории
async function loadHistory() {
    try {
        const response = await fetch(`${API_BASE_URL}/history`);
        if (!response.ok) throw new Error('Ошибка сервера');

        const events = await response.json();
        const tbody = document.getElementById('history-table');
        tbody.innerHTML = '';

        if (events.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" class="text-center text-muted">История пуста</td></tr>';
            return;
        }

        events.forEach(ev => {
            const tr = document.createElement('tr');
            const time = new Date(ev.timestamp).toLocaleTimeString();
            const badge = ev.isGranted
                ? '<span class="badge bg-success">Пропущен</span>'
                : '<span class="badge bg-danger">Отказано</span>';

            tr.innerHTML = `
                <td>${time}</td>
                <td>${ev.userFullName}</td>
                <td>${badge}</td>
                <td>${ev.reason || '-'}</td>
            `;
            tbody.appendChild(tr);
        });
    } catch (error) {
        console.error(error);
        document.getElementById('history-table').innerHTML = '<tr><td colspan="4" class="text-danger">Ошибка связи с сервером</td></tr>';
    }
}

// Функция для открытия двери
async function openDoor() {
    try {
        const response = await fetch(`${API_BASE_URL}/open`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}` // Передаем токен!
            },
            body: JSON.stringify({
                userId: "3fa85f64-5717-4562-b3fc-2c963f66afa6",
                deviceId: "11111111-1111-1111-1111-111111111111"
            })
        });

        if (response.ok) {
            document.getElementById('door-status').innerHTML = 'Статус: <span class="status-open">Открыта</span>';
            setTimeout(() => loadHistory(), 500);
        } else {
            alert('Ошибка открытия. Проверь Actuator.');
        }
    } catch (error) {
        console.error(error);
        alert('Нет связи с сервером.');
    }
}

/// <summary>
/// Запрос на открытие двери по ID текущего пользователя.
/// </summary>
async function requestAccess() {
    const sessionJson = localStorage.getItem('user');
    if (!sessionJson) {
        alert('Сессия истекла. Войдите заново.');
        window.location.href = 'login.html';
        return;
    }

    const session = JSON.parse(sessionJson);

    try {
        const response = await fetch(`${API_BASE_URL}/access/request`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${session.token}`
            },
            body: JSON.stringify({ userId: session.userId })
        });

        if (response.ok) {
            alert('Дверь открыта.');
            loadHistory();
        } else {
            alert('Доступ запрещен.');
        }
    } catch (e) {
        alert('Ошибка связи.');
    }
}

// Загружаем историю при старте страницы
document.addEventListener('DOMContentLoaded', () => {
    loadHistory();
});