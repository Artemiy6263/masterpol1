# MasterPol — WPF приложение

Учётная программа для производственной компании «Мастер пол» (выпуск напольных покрытий, работа с партнёрами).

## Что реализовано

- Подключение к Microsoft SQL Server (`Microsoft.Data.SqlClient`).
- Главная форма с логотипом и заголовком (Приложение 2 «Руководство по стилю»).
- Шрифт Segoe UI, фон `#FFFFFF`/`#F4E8D3`, акцент `#67BA80`, иконка `Мастер пол.ico`.
- Вкладка **Партнёры** — список из таблицы `dbo.partners`, добавление, изменение, удаление.
- Вкладка **Продукция** — список из `dbo.products` с типом продукции.
- Вкладка **История продаж** — данные из `dbo.partner_products` с суммой по позиции.
- При выборе партнёра показывается его суммарный объём продаж и расчётная скидка
  (стандартные пороги: <10 000 — 0 %, 10 000–50 000 — 5 %, 50 000–300 000 — 10 %, ≥300 000 — 15 %).

## Сборка

```powershell
dotnet restore
dotnet build
```

Целевой фреймворк — `net8.0-windows`. Запуск возможен только под Windows.

## Запуск

```powershell
dotnet run --project MasterPol
```

Или открыть `MasterPol.sln` в Visual Studio 2022 и нажать F5.

## Подключение к SQL Server

Строка подключения хранится в `MasterPol/App.config`. По умолчанию:

```xml
<add name="Komis"
     connectionString="Server=.;Database=komis;Trusted_Connection=True;TrustServerCertificate=True;"
     providerName="Microsoft.Data.SqlClient" />
```

Поправьте `Server=` под свой инстанс (например, `localhost\SQLEXPRESS`).

## Импорт базы

В корне репозитория есть `db/komis.bacpac` — bacpac, поставляемый в задании. В SSMS:
**Databases → Import Data-tier Application…** → указать путь к `komis.bacpac`.

Если bacpac не подходит, можно создать схему и наполнить её скриптом
`db/init.sql` (создаёт пустую схему и добавляет несколько демонстрационных строк).
