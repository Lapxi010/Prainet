# Запуск учебного Web API

Проект рассчитан на .NET 10 и PostgreSQL. Строка подключения находится в
`appsettings.json` в корне решения; перед запуском укажите свои параметры
PostgreSQL. База `prainet_vuz` должна существовать. Структура решения
повторяет эталон: хост-проект лежит в корне рядом с решением, остальные
проекты — в папках внутри него.

- `PRAINET_vuz.csproj` — хост API (Program.cs, appsettings.json) в корне решения;
- `PRAINET_vuz.Data` — AppDbContext, сущности (`Entities`), миграции (`Migrations`);
- `PRAINET_vuz.Common` — перечисления (`Enums`);
- `PRAINET_vuz.Resources` — ресурсы (ER-диаграмма для Readme).

Из папки `PRAINET_vuz`:

```bash
dotnet restore
dotnet run --project PRAINET_vuz.csproj
```

Проверочный адрес:

- `GET /ping` — доступность API (ответ `pong`);
- Swagger UI — `https://localhost:7067/swagger` в Development.

Миграции применяются вручную. Из папки `PRAINET_vuz`:

```bash
dotnet ef database update --project PRAINET_vuz.Data --startup-project PRAINET_vuz.csproj
```

Для создания следующей миграции установите `dotnet-ef` версии 10 и выполните
из этой папки:

```bash
dotnet ef migrations add ИмяМиграции --project PRAINET_vuz.Data --startup-project PRAINET_vuz.csproj
```

Внимание: миграция `InitialCreate` несовместима со старой схемой
(snake_case таблицы из прежней версии проекта). Базу `prainet_vuz` нужно
пересоздать с нуля.
