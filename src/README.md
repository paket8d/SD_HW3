# HW3 – Антиплагиатная платформа

Система принимает текстовые работы студентов, хранит оригиналы, запускает простую проверку плагиата и формирует облако слов.
Реализована в виде трёх микросервисов на ASP.NET Core с использованием PostgreSQL для хранения метаданных.
Контейнеризирована с помощью Docker.

## Быстрый старт

### Режим разработки (.NET CLI)
```powershell
cd C:\Users\paket8d\RiderProjects\SD_HW3
dotnet build
# в отдельных окнах
dotnet run --project src\FileStoringService\FileStoringService.csproj
dotnet run --project src\FileAnalysisService\FileAnalysisService.csproj
dotnet run --project src\ApiGateway\ApiGateway.csproj
```
PostgreSQL можно поднять отдельной командой:
```powershell
docker run --name sd_hw3_pg -e POSTGRES_DB=sd_hw3 -e POSTGRES_USER=app -e POSTGRES_PASSWORD=app -p 5432:5432 -v sd_hw3_pg_data:/var/lib/postgresql/data -d postgres:16
```

### Режим Docker
```powershell
cd C:\Users\paket8d\RiderProjects\SD_HW3
docker compose build
docker compose up -d
```
После запуска: Gateway — http://localhost:5080/swagger, File Storing — :5088/swagger, File Analysis — :5099/swagger. Файлы лежат в volume `submissions-data`, база — в контейнере `sd_hw3_pg` (порт 5432, имя sd_hw3).

## Архитектура
| Сервис | Роль | Транспорт |
| --- | --- | --- |
| API Gateway | Единственная точка входа для студентов и преподавателей. Выполняет простые проверки и оркестрирует вызовы остальных сервисов. | HTTP → File Storing / File Analysis |
| File Storing Service | Принимает multipart-файл, сохраняет его на диск и отдаёт по идентификатору. | HTTP |
| File Analysis Service | Забирает файл, нормализует текст, ищет совпадения, создаёт отчёт и ссылку на word cloud, хранит данные в PostgreSQL. | HTTP + PostgreSQL |
| PostgreSQL | Таблицы `students`, `assignments`, `submissions`, `reports`. | TCP |

### Поток данных
1. Студент отправляет форму `POST /api/submissions` через Gateway.
2. Gateway пересылает файл в File Storing (`POST /internal/files`).
3. После успешного сохранения Gateway синхронно вызывает File Analysis (`POST /internal/analyze`).
4. File Analysis скачивает файл, рассчитывает хэш, определяет плагиат, сохраняет отчёт и ссылку на word cloud.
5. Преподаватель запрашивает `GET /api/assignments/{assignmentId}/reports` или `GET /api/submissions/{submissionId}/wordcloud`.

## Алгоритм проверки плагиата
1. Текст приводится к нижнему регистру, остаются только буквы и цифры.
2. Считаем SHA-256, кодируем в Base64.
3. Сравниваем хэш с более ранними сдачами по тому же заданию: совпадение = плагиат (score = 1).
4. Сырый текст (до 1200 символов без `\0`) используется для генерации ссылки на word cloud (quickchart.io).

## Пользовательские сценарии
- **Студент**: загрузка файла, получение `submissionId`, ожидание отчёта.
- **Преподаватель**: просмотр сводного отчёта по заданию, получение word cloud, при необходимости скачивание исходника.
- **Администратор**: мониторинг сервисов через Swagger, перезапуск контейнеров `docker compose up -d`.

