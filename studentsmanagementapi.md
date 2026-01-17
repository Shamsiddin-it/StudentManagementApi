## ТЗ (Technical Assignment) — Student Management API

**Технологии:** ASP.NET Core Web API, Dapper, PostgreSQL
**Формат:** командный проект (2–4 студента) или индивидуально
**Запрещено:** EF Core, ORM кроме Dapper
**Разрешено:** FluentValidation (опционально), Swagger.

---

## 1) Цель проекта

Сделать REST API для управления учебным процессом в небольшом учебном центре/кафедре:

* студенты
* группы
* преподаватели
* предметы
* записи на предмет (enrollment)
* оценки (grades)

API должен поддерживать CRUD + реальные правила (валидация, связи, запрет некорректных операций), и выдавать удобные отчёты (средние баллы, списки).

---

## 2) Что должно быть в итоге (Definition of Done)

Проект считается выполненным, если:

1. Есть PostgreSQL база со всеми таблицами и связями (FK, уникальности).
2. Есть Web API со Swagger.
3. Реализованы все обязательные endpoints из раздела 6.
4. Все правила из раздела 5 соблюдаются.
5. Ошибки возвращаются корректно (400/404/409/500) и понятно.
6. В репозитории есть README с инструкцией запуска + примером запросов (Postman коллекция или curl).

---

## 3) Обязательные требования к проекту

### 3.1 Архитектура и структура

Минимальная структура папок (пример):

* `Controllers/`
* `DTOs/`
* `Entities/`
* `Services/` (бизнес-логика)
* `Infrastructure/` (подключение к БД, фабрика соединений)
* `Responses/` (если используете общий Response<T>)

**Важно:**
Контроллеры не должны содержать SQL. SQL должен быть в сервисах/репозиториях.

### 3.2 База данных

PostgreSQL обязательно. Все таблицы должны иметь:

* `id` (PK)
* `created_at` (timestamp)
* корректные внешние ключи (FK)
* индексы/уникальности там, где нужно

### 3.3 Стиль API

* JSON везде
* URL вида `/api/...`
* Использовать правильные HTTP методы: GET/POST/PUT/PATCH/DELETE
* Swagger должен показывать DTO модели и примеры (хотя бы типы и обязательность)

---

## 4) Сущности и поля (минимум)

### 4.1 Students

* `id`
* `full_name` (обязательное)
* `birth_date` (nullable)
* `phone` (nullable)
* `email` (nullable)
* `is_active` (по умолчанию true)
* `group_id` (FK на groups, может быть nullable — зависит от вашей логики, но правило ниже)
* `created_at`

### 4.2 Groups

* `id`
* `name` (обязательное, уникальное)
* `start_date` (nullable)
* `end_date` (nullable)
* `is_active` (по умолчанию true)
* `curator_teacher_id` (nullable FK на teachers)
* `created_at`

### 4.3 Teachers

* `id`
* `full_name` (обязательное)
* `email` (nullable)
* `phone` (nullable)
* `is_active` (по умолчанию true)
* `hired_at` (nullable)
* `created_at`

### 4.4 Subjects

* `id`
* `name` (обязательное, уникальное)
* `description` (nullable)
* `hours` (nullable, >0 если задано)
* `created_at`

### 4.5 Enrollments (many-to-many Students ↔ Subjects)

* `id`
* `student_id` (FK)
* `subject_id` (FK)
* `enrolled_at` (timestamp)
* `is_active` (по умолчанию true)
* `created_at`
  **Уникальность:** `unique(student_id, subject_id)`

### 4.6 Grades

* `id`
* `student_id` (FK)
* `subject_id` (FK)
* `teacher_id` (FK)
* `grade_value` (0..100)
* `grade_type` (например: Quiz/Exam/Homework)
* `graded_at` (timestamp)
* `comment` (nullable)
* `created_at`

---

## 5) Бизнес-правила (обязательные)

1. **Нельзя добавлять оценку студенту по предмету, если студент не записан на этот предмет (enrollment активный).**
2. **Нельзя записывать (enroll) неактивного студента.**
3. **Нельзя записывать студента на один и тот же предмет два раза** (должно возвращать 409 Conflict или 400).
4. **Оценка должна быть в диапазоне 0–100** (иначе 400).
5. **Group.name и Subject.name уникальны** (при нарушении 409).
6. **Если группа неактивна, нельзя назначать в неё студента** (или нельзя переводить — на ваш выбор, но правило должно быть явно описано в README).
7. **Удаление студентов/групп/предметов желательно “мягкое”** (через `is_active=false`), чтобы не ломать историю.

---

## 6) Endpoints (обязательный минимум)

### 6.1 Students

1. `POST /api/students`
   Создать студента

2. `GET /api/students`
   Фильтры (все опциональны):

* `search` (по имени/телефону/email)
* `groupId`
* `isActive`
* `page`, `pageSize`

3. `GET /api/students/{id}`
   Получить студента по id (в ответе **должно быть имя группы**, если есть)

4. `PUT /api/students/{id}`
   Обновить данные студента

5. `PATCH /api/students/{id}/deactivate`
   Деактивировать (soft delete)

6. `PATCH /api/students/{id}/change-group`
   Тело: `{ "groupId": 5 }`
   Перевод студента в группу (с правилами)

---

### 6.2 Groups

1. `POST /api/groups`
2. `GET /api/groups`
   В ответе у каждой группы добавить `studentsCount`
3. `GET /api/groups/{id}`
4. `PUT /api/groups/{id}`
5. `PATCH /api/groups/{id}/deactivate`
6. `GET /api/groups/{id}/students`
   Список студентов в группе

---

### 6.3 Teachers

1. `POST /api/teachers`
2. `GET /api/teachers` (фильтр `isActive` опционально)
3. `PUT /api/teachers/{id}`
4. `PATCH /api/teachers/{id}/deactivate`

---

### 6.4 Subjects

1. `POST /api/subjects`
2. `GET /api/subjects`
3. `GET /api/subjects/{id}`
4. `PUT /api/subjects/{id}`
5. `GET /api/subjects/{id}/students`
   Список студентов, записанных на предмет

---

### 6.5 Enrollments

1. `POST /api/enrollments`
   Тело: `{ "studentId": 1, "subjectId": 2 }`
   Создать запись (с проверками правил)

2. `PATCH /api/enrollments/{id}/drop`
   Сделать enrollment неактивным

3. `GET /api/students/{id}/subjects`
   Список предметов студента (только активные enrollments)

---

### 6.6 Grades

1. `POST /api/grades`
   Тело: `{ "studentId":1, "subjectId":2, "teacherId":3, "gradeValue":90, "gradeType":"Exam", "comment":"..." }`
   Проверка enrollment обязательна.

2. `GET /api/students/{id}/grades`
   Фильтр `subjectId` опционально

3. `GET /api/subjects/{id}/grades`
   Показать оценки по предмету (включая студента)

4. `GET /api/students/{id}/average`
   Вернуть средний балл студента:

* общий average
* average по каждому предмету

---

## 7) Формат ответов и ошибки

### Успешные ответы

Можно возвращать просто DTO, либо единый формат:

```json
{
  "statusCode": 200,
  "message": "OK",
  "data": { ... }
}
```

Главное: **одинаково во всех endpoints**.

### Ошибки (минимум)

* `400 Bad Request` — валидация, неправильные данные
* `404 Not Found` — объект не найден
* `409 Conflict` — нарушение уникальности / бизнес-конфликт
* `500 Internal Server Error` — непредвиденное

Пример 404:

```json
{ "message": "Student not found" }
```

---

## 8) SQL и Dapper (обязательные требования)

* Все запросы параметризованные (никаких string concatenation).
* Для операций, где нужно обновить баланс/статус/вставить несколько записей — использовать транзакцию.
* Сложные эндпоинты должны использовать JOIN (а не 10 отдельных запросов).

---

## 9) Дополнительные задания

1. Пагинация с `totalCount` в ответе.
2. Логирование (ILogger): создание/ошибка/важные события.
3. Enum в Postgres для `grade_type` или хотя бы enum в C# + проверка.
4. Endpoint отчёта:
   `GET /api/reports/groups` — список групп с avg grade по группе.
