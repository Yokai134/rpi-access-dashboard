// Константы ролей (совпадают с C# Enum Role)
const Role = {
    Student: 0,
    Teacher: 1,
    Admin: 2,
    Blocked: 3
};

const API_BASE_URL = 'https://localhost:7000/api';

// Получаем данные сессии из localStorage
const session = JSON.parse(localStorage.getItem('user'));
const token = localStorage.getItem('token');

// Проверка авторизации
if (!token && window.location.pathname !== '/login.html') {
    window.location.href = 'login.html';
}

/// <summary>
/// Загрузить текущий статус двери.
/// </summary>
async function loadStatus() {
    try {
        const response = await fetch(`${API_BASE_URL}/devices`);
        const devices = await response.json();
        const statusEl = document.getElementById('door-status');

        // Берем первую дверь из списка (у нас она одна)
        if (devices && devices.length > 0) {
            const device = devices[0];

            if (device.isBroken) {
                statusEl.innerHTML = 'Статус: <span class="text-warning">Заблокирована</span>';
            } else if (device.isOpen) {
                statusEl.innerHTML = 'Статус: <span class="text-success">Открыта</span>';
            } else {
                statusEl.innerHTML = 'Статус: <span class="text-danger">Закрыта</span>';
            }
        }
    } catch (e) {
        document.getElementById('door-status').textContent = 'Статус: Ошибка связи';
    }
}

/// <summary>
/// Загрузить историю проходов (с фильтром по роли).
/// </summary>
async function loadHistory() {
    try {
        // Формируем URL
        let url = `${API_BASE_URL}/history`;

        // Если НЕ Админ и НЕ Учитель — показываем только свои логи
        if (session && session.role !== Role.Admin && session.role !== Role.Teacher) {
            url += `?userId=${session.userId}`;
        }

        const response = await fetch(url);
        const events = await response.json();
        const tbody = document.getElementById('history-table');
        tbody.innerHTML = '';

        if (!events || events.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" class="text-center text-muted">История пуста</td></tr>';
            return;
        }

        events.forEach(ev => {
            const tr = document.createElement('tr');
            const badge = ev.isGranted
                ? '<span class="badge bg-success">Пропущен</span>'
                : '<span class="badge bg-danger">Отказано</span>';

            tr.innerHTML = `
                <td>${new Date(ev.timestamp).toLocaleTimeString()}</td>
                <td>${ev.userFullName}</td>
                <td>${badge}</td>
                <td>${ev.reason || '-'}</td>
            `;
            tbody.appendChild(tr);
        });
    } catch (e) {
        document.getElementById('history-table').innerHTML = '<tr><td colspan="4" class="text-danger">Ошибка связи</td></tr>';
    }
}

/// <summary>
/// Создать нового пользователя (только для Админа).
/// </summary>
async function createUser() {
    if (!session || session.role !== Role.Admin) {
        alert('Нет прав');
        return;
    }

    const fullName = prompt('Введите ФИО:');
    const cardNumber = prompt('Введите номер карты:');
    if (!fullName || !cardNumber) return;

    try {
        const response = await fetch(`${API_BASE_URL}/users`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ fullName, cardNumber, role: Role.Student, isActive: true })
        });

        if (response.ok) {
            alert('Пользователь создан');
            loadHistory(); // Обновляем историю
        }
    } catch (e) {
        alert('Ошибка создания пользователя');
    }
}

// Инициализация при загрузке страницы
document.addEventListener('DOMContentLoaded', () => {
    // Загружаем данные сразу
    loadStatus();
    loadHistory();

    // Обновляем каждые 3 секунды
    setInterval(() => {
        loadStatus();
        loadHistory();
    }, 3000);

    // Скрываем кнопку создания для не-админов
    if (session && session.role === Role.Admin) {
        const adminLink = document.getElementById('admin-link');
        if (adminLink) {
            adminLink.style.display = 'inline-block'; // Показываем кнопку
        }
    }
});