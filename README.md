# Task9 — Лаба 3 (EF Core) на базе схемы клиники из 7-го задания

## Что в папке
```
task_9/
  Task9.sln                    — решение Visual Studio
  Task9/Task9.csproj           — проект (.NET 8, WinForms, EF Core + Pomelo MySQL)
  Task9/Program.cs             — точка входа
  Task9/Form1.cs               — главная форма с DataGrid и 3 кнопками
  Task9/ClinicContext.cs       — DbContext + строка подключения
  Task9/Models/*.cs            — модели таблиц клиники
```

## Модели (таблицы)
- `positions` — id, name
- `users` — id, position_id (FK), full_name, login, password_hash
- `patients` — id, full_name, phone, oms_policy, birth_date, email
- `doctors` — id, full_name
- `visit_types` — id, name
- `visits` — id, patient_id (FK), doctor_id (FK), visit_type_id (FK), record_date, visit_date, visit_time

## Кнопки на форме
1. **Позиции (одна таблица)** — простая выборка из `positions`.
2. **Пользователи + позиция (Include)** — `Include(u => u.Position)` (связь 1-ко-Многим).
3. **Визиты + все связи (Include ×3)** — `Include` для пациента, доктора и типа визита.

## Как запустить
1. Откройте `Task9.sln` в Visual Studio 2022.
2. Убедитесь, что установлена нагрузка **«Разработка классических приложений .NET»**.
3. В `ClinicContext.cs` проверьте строку подключения — по умолчанию:
   - база: `isp-44_anufriev_va_zadanie_8`
   - пользователь: `root`
   - пароль: `isp-44_anufriev_va_zadanie_8`
4. Нажмите **F6** (сборка), затем **F5** (запуск).

## Важно
Таблицы клиники в вашей базе **ещё не созданы** (в архиве задания 8 был только `my.sql` для услуг). Создайте таблицы вручную по схеме из первого сообщения или выполните свой SQL-скрипт создания таблиц перед запуском приложения.
