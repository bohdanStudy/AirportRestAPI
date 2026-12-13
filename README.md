# Airport REST API

Фінальний проєкт з курсу REST API. REST API для керування рейсами аеропорту: ASP.NET Core (.NET 10), Clean Architecture, PostgreSQL через EF Core, інтеграційні тести з Testcontainers.

## Тема та мапінг ролей

| Роль у вимогах | Сутність у проєкті | Примітка |
|---|---|---|
| Main | `Flight` (рейс) | унікальний `FlightNumber` |
| Group | `Pilot` (пілот) | унікальний `LicenseNumber` |
| Link | `FlightPilot` | складений ключ `FlightId` + `PilotId` |
| Attachment | `FlightAttachment` (документ рейсу) | належить одному рейсу |
| Attributes | `FlightAttributes` | `Gate`, `Terminal`, `BaggageBelt`, `DelayMinutes`, `BoardingTime`; одна колонка `jsonb` |

Додаткова сутність: `Plane` (літак) з унікальним `RegistrationNumber`. Кожен рейс посилається на літак.

## Запуск API

Потрібні .NET 10 SDK і Docker.

1. Запустіть PostgreSQL:

   ```
   docker run --name airport-postgres -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:latest
   ```

   Наступного разу достатньо `docker start airport-postgres`.

2. Запустіть застосунок з папки `Airport`:

   ```
   cd Airport
   dotnet run --project src/Api
   ```

3. Відкрийте Swagger UI: http://localhost:5290/swagger

Міграції застосовуються автоматично під час старту. Рядок підключення для розробки лежить у `src/Api/appsettings.Development.json`.

Щоб створити рейс, спочатку створіть літак (`POST /planes`) і хоча б одного пілота (`POST /pilots`).

## Запуск тестів

Потрібні лише .NET 10 SDK і запущений Docker. Локальна база не потрібна: тести самі піднімають PostgreSQL у контейнерах.

```
cd Airport
dotnet test
```

Замість сервісу сповіщень тести використовують дублер у пам'яті.
Сервіси сповіщень і зберігання файлів є заглушками: вони лише пишуть у лог.
