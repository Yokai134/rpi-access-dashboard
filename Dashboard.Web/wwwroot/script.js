/// <summary>
/// Константы ролей и маппинги enum-значений бэкенда в читаемый текст.
/// </summary>
const Role = { Student: 0, Teacher: 1, Admin: 2, Blocked: 3 };
const DeviceTypeText = { 0: 'Обычная', 1: 'Серверная', 2: 'Админская' };
const DenialReasonText = {
    None: 'Доступ разрешён',
    NoCard: 'Карта не найдена',
    OutOfHours: 'Вне рабочего времени',
    Blocked: 'Пользователь заблокирован',
    NoPermission: 'Недостаточно прав',
    UnknownError: 'Системная ошибка'
};
const API_BASE_URL = '/api';

/// <summary>
/// Данные сессии и токен из localStorage.
/// </summary>
const session = JSON.parse(localStorage.getItem('user'));
const token = localStorage.getItem('token');
let allDoors = [];

/// <summary>
/// Редирект на логин при отсутствии токена.
/// </summary>
if (!token && !window.location.pathname.includes('login.html')) {
    window.location.href = 'login.html';
}

/// <summary>
/// Показать всплывающее уведомление вместо alert.
/// </summary>
function showToast(message, type = 'success') {
    const t = document.createElement('div');
    t.className = `toast ${type}`;
    t.textContent = message;
    document.body.appendChild(t);
    setTimeout(() => t.remove(), 3000);
}

/// <summary>
/// Загрузить список доступных дверей.
/// </summary>
async function loadDoors() {
    if (!token) return;
    try {
        const response = await fetch(`${API_BASE_URL}/devices/list`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (!response.ok) throw new Error();
        allDoors = await response.json();
        renderDoors();
    } catch (e) {
        const c = document.getElementById('doors-container');
        if (c) c.innerHTML = '<p class="empty-state">Ошибка связи с сервером</p>';
    }
}

/// <summary>
/// Отрисовать двери с учётом строки поиска.
/// </summary>
function renderDoors() {
    const container = document.getElementById('doors-container');
    if (!container) return;

    const query = (document.getElementById('door-search')?.value || '').toLowerCase();
    const filtered = allDoors.filter(d => (d.name || '').toLowerCase().includes(query));

    if (filtered.length === 0) {
        container.innerHTML = '<p class="empty-state">Нет доступных дверей</p>';
        return;
    }

    container.innerHTML = filtered.map(device => {
        const typeName = DeviceTypeText[device.type] ?? 'Неизвестный тип';
        return `
            <div class="door-card">
                <div>
                    <h6>${device.name}</h6>
                    <span class="door-type type-${device.type ?? 0}">${typeName}</span>
                </div>
                <button class="btn btn-success btn-sm" onclick="openDoor('${device.id}')">🔓 Открыть</button>
            </div>`;
    }).join('');
}

/// <summary>
/// Открыть дверь. Историю обновляем ВСЕГДА.
/// </summary>
async function openDoor(deviceId) {
    if (!token) return;
    try {
        const response = await fetch(`${API_BASE_URL}/open`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ userId: session?.userId, deviceId: deviceId })
        });

        if (response.ok) {
            showToast('Дверь открыта', 'success');
        } else {
            const err = await response.json().catch(() => ({}));
            showToast(`Отказ: ${err.error || 'Недостаточно прав'}`, 'error');
        }
    } catch (e) {
        showToast('Ошибка связи', 'error');
    } finally {
        loadDoors();
        loadHistory();
    }
}

/// <summary>
/// Загрузить историю с фильтрами по дате и статусу.
/// </summary>
async function loadHistory() {
    if (!token) return;
    const dateFrom = document.getElementById('filter-date')?.value;
    const granted = document.getElementById('filter-status')?.value;

    let url = `${API_BASE_URL}/history?`;
    if (dateFrom) url += `dateFrom=${dateFrom}T00:00:00&`;
    if (granted) url += `granted=${granted}&`;

    try {
        const response = await fetch(url, {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        const events = await response.json();
        const tbody = document.getElementById('history-table');
        if (!tbody) return;

        if (!events || events.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" class="empty-state">История пуста</td></tr>';
            return;
        }

        tbody.innerHTML = events.map(ev => {
            const badge = ev.isGranted
                ? '<span class="badge badge-success">Пропущен</span>'
                : '<span class="badge badge-danger">Отказано</span>';
            const reason = DenialReasonText[ev.reason] || ev.reason || '-';
            return `
                <tr>
                    <td>${new Date(ev.timestamp).toLocaleString('ru-RU')}</td>
                    <td>${ev.userFullName}</td>
                    <td>${badge}</td>
                    <td>${reason}</td>
                </tr>`;
        }).join('');
    } catch (e) {
        const tbody = document.getElementById('history-table');
        if (tbody) tbody.innerHTML = '<tr><td colspan="4" class="empty-state">Ошибка связи</td></tr>';
    }
}

/// <summary>
/// Логаут.
/// </summary>
async function logout() {
    if (token) {
        try {
            await fetch(`${API_BASE_URL}/logout`, {
                method: 'POST',
                headers: { 'Authorization': `Bearer ${token}` }
            });
        } catch (e) { }
    }
    localStorage.clear();
    window.location.href = 'login.html';
}

/// <summary>
/// Инициализация.
/// </summary>
document.addEventListener('DOMContentLoaded', () => {
    if (session?.fullName) {
        const g = document.getElementById('user-greeting');
        if (g) g.textContent = `👤 ${session.fullName}`;
    }
    const adminLink = document.getElementById('admin-link');
    if (adminLink) {
        adminLink.style.display = (session && session.role === Role.Admin) ? 'inline-flex' : 'none';
    }
    loadDoors();
    loadHistory();
});