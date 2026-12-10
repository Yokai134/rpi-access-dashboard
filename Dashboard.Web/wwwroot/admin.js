// Константы ролей
const Role = { Student: 0, Teacher: 1, Admin: 2, Blocked: 3 };
const API_BASE_URL = 'https://localhost:7000/api';

const session = JSON.parse(localStorage.getItem('user'));
const token = localStorage.getItem('token');

// Проверка: если не админ — выкидываем на главную
if (!session || session.role !== Role.Admin) {
    window.location.href = 'index.html';
}

/// <summary>
/// Загрузить список пользователей.
/// </summary>
async function loadUsers() {
    try {
        const response = await fetch(`${API_BASE_URL}/users`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });

        const users = await response.json();
        const tbody = document.getElementById('users-table');
        tbody.innerHTML = '';

        if (users.length === 0) {
            tbody.innerHTML = '<tr><td colspan="4" class="text-center">Пользователей нет</td></tr>';
            return;
        }

        users.forEach(u => {
            const tr = document.createElement('tr');

            // Расшифровка роли
            let roleName = 'Студент';
            if (u.role === Role.Admin) roleName = 'Админ';
            if (u.role === Role.Teacher) roleName = 'Преподаватель';
            if (u.role === Role.Blocked) roleName = 'Заблокирован';

            tr.innerHTML = `
                <td>${u.fullName}</td>
                <td>${u.cardNumber}</td>
                <td>${roleName}</td>
                <td>${u.isActive ? '<span class="badge bg-success">Активен</span>' : '<span class="badge bg-danger">Заблокирован</span>'}</td>
            `;
            tbody.appendChild(tr);
        });
    } catch (e) {
        document.getElementById('users-table').innerHTML = '<tr><td colspan="4" class="text-danger">Ошибка связи</td></tr>';
    }
}

/// <summary>
/// Создать пользователя (запрос в Сенсор).
/// </summary>
async function createUser() {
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
            loadUsers();
        }
    } catch (e) {
        alert('Ошибка создания');
    }
}

/// <summary>
/// Выйти из системы.
/// </summary>
function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    window.location.href = 'login.html';
}

// Загружаем пользователей при открытии страницы
document.addEventListener('DOMContentLoaded', loadUsers);