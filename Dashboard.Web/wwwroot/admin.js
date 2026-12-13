/// <summary>
/// Константы ролей и базовые настройки.
/// </summary>
const Role = { Student: 0, Teacher: 1, Admin: 2, Blocked: 3 };
const DeviceTypeText = { 0: 'Обычная', 1: 'Серверная', 2: 'Админская' };
const API_BASE_URL = '/api';
const session = JSON.parse(localStorage.getItem('user'));
const token = localStorage.getItem('token');

/// <summary>
/// Проверка: если не админ — перенаправляем на главную.
/// </summary>
if (!session || session.role !== Role.Admin) {
    window.location.href = 'index.html';
}

/// <summary>
/// Показать всплывающее уведомление.
/// </summary>
function showToast(message, type = 'success') {
    const t = document.createElement('div');
    t.className = `toast ${type}`;
    t.textContent = message;
    document.body.appendChild(t);
    setTimeout(() => t.remove(), 3000);
}

/// <summary>
/// Загрузить список пользователей в таблицу.
/// </summary>
async function loadUsers() {
    if (!token) return;
    try {
        const response = await fetch(`${API_BASE_URL}/users`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (!response.ok) throw new Error();

        const users = await response.json();
        const tbody = document.getElementById('users-table');
        if (!tbody) return;
        tbody.innerHTML = '';

        if (users.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" class="empty-state">Пользователей нет</td></tr>';
            return;
        }

        users.forEach(u => {
            const tr = document.createElement('tr');
            let roleName = 'Студент';
            if (u.role === Role.Admin) roleName = 'Админ';
            if (u.role === Role.Teacher) roleName = 'Преподаватель';
            if (u.role === Role.Blocked) roleName = 'Заблокирован';

            // ИСПРАВЛЕНО: убрано дублирование объявления roleBadge
            const badgeClass = u.role === Role.Admin ? 'badge-info'
                : u.role === Role.Teacher ? 'badge-warning'
                    : 'badge-secondary';

            const statusBadge = u.isActive
                ? '<span class="badge badge-success">Активен</span>'
                : '<span class="badge badge-danger">Заблокирован</span>';

            tr.innerHTML = `
                <td>${u.fullName}</td>
                <td style="font-family:monospace;color:var(--text-secondary);">${u.cardNumber}</td>
                <td><span class="badge ${badgeClass}">${roleName}</span></td>
                <td>${statusBadge}</td>
            `;
            tbody.appendChild(tr);
        });
    } catch (e) {
        const tbody = document.getElementById('users-table');
        if (tbody) tbody.innerHTML = '<tr><td colspan="4" class="empty-state">Ошибка связи</td></tr>';
    }
}

/// <summary>
/// Создать пользователя с выбором роли.
/// </summary>
async function createUser() {
    if (!token) return;
    const fullName = prompt('Введите ФИО:');
    if (!fullName) return;
    const cardNumber = prompt('Введите номер карты:');
    if (!cardNumber) return;

    const roleStr = prompt('Роль (0 - Студент, 1 - Преподаватель, 2 - Админ, 3 - Заблокирован):', '0');
    const role = parseInt(roleStr);
    if (isNaN(role) || role < 0 || role > 3) {
        showToast('Неверная роль', 'error');
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/users`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ fullName, cardNumber, role, isActive: true })
        });

        if (response.ok) {
            showToast('Пользователь создан');
            loadUsers();
        } else {
            showToast('Ошибка: нет прав или неверные данные', 'error');
        }
    } catch (e) {
        showToast('Ошибка связи', 'error');
    }
}

/// <summary>
/// Загрузить список дверей в таблицу.
/// </summary>
async function loadDevices() {
    if (!token) return;
    try {
        const response = await fetch(`${API_BASE_URL}/devices/list`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (!response.ok) throw new Error();

        const devices = await response.json();
        const tbody = document.getElementById('devices-table');
        if (!tbody) return;
        tbody.innerHTML = '';

        if (devices.length === 0) {
            tbody.innerHTML = '<tr><td colspan="3" class="empty-state">Дверей нет</td></tr>';
            return;
        }

        devices.forEach(d => {
            const tr = document.createElement('tr');
            const typeBadge = d.type === 1
                ? '<span class="badge badge-warning">Серверная</span>'
                : d.type === 2
                    ? '<span class="badge badge-danger">Админская</span>'
                    : '<span class="badge badge-secondary">Обычная</span>';

            tr.innerHTML = `
                <td>${d.name}</td>
                <td>${typeBadge}</td>
                <td style="font-family:monospace;font-size:0.75rem;color:var(--text-secondary);">${d.id}</td>
            `;
            tbody.appendChild(tr);
        });
    } catch (e) {
        const tbody = document.getElementById('devices-table');
        if (tbody) tbody.innerHTML = '<tr><td colspan="3" class="empty-state">Ошибка связи</td></tr>';
    }
}

/// <summary>
/// Создать новую дверь.
/// </summary>
async function createDevice() {
    if (!token) return;
    const name = prompt('Название двери:');
    if (!name) return;
    const typeStr = prompt('Тип (0 - Обычная, 1 - Серверная, 2 - Админская):', '0');
    const type = parseInt(typeStr);
    if (isNaN(type) || type < 0 || type > 2) {
        showToast('Неверный тип', 'error');
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/devices/create`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ name, type })
        });

        if (response.ok) {
            showToast('Дверь создана');
            loadDevices();
        } else {
            showToast('Ошибка создания', 'error');
        }
    } catch (e) {
        showToast('Ошибка связи', 'error');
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
    loadUsers();
    loadDevices();
});