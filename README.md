# AutoSalesApi

REST API для системы продаж автомобилей **AutoSalesApp** (репозиторий
[IgorKulduaev/AvtoProject](https://github.com/IgorKulduaev/AvtoProject)), реализованный на
ASP.NET Core Web API (net10.0) с базой **PostgreSQL** и контекстом, сгенерированным
через `Scaffold-DbContext` (`Npgsql.EntityFrameworkCore.PostgreSQL`).

Проект повторяет структуру и набор эндпоинтов
[IgorKulduaev/AutoApi](https://github.com/IgorKulduaev/AutoApi), но переведён с SQLite на
PostgreSQL и приведён к актуальной модели данных `AvtoProject`.

## Структура

```
AutoSales.slnx
docker-compose.yml            # сервис db_test (PostgreSQL)
db/init/01_schema.sql         # схема БД (выполняется при первом старте контейнера)
db/init/02_seed.sql           # демонстрационные данные
AutoSalesApi/
├── Controllers/              # Producer, Model, Client, PriceList, Order, Report
├── Models/
│   ├── Data/                 # AutoSalesDbContext (сгенерирован Scaffold-DbContext)
│   ├── Abstractions/         # ICommonService<T,K>, AbstractionService
│   ├── Dto/                  # PriceListItem, ModelWithPrice, OrderItem, ReportResult
│   ├── Services/             # ProducerService, ModelService, ClientService,
│   │                         # PriceListService, OrderService, ReportService
│   ├── Producer.cs           # сущности (сгенерированы Scaffold-DbContext)
│   ├── Model.cs
│   ├── Offer.cs
│   ├── PriceList.cs
│   ├── Client.cs
│   └── Order.cs
├── Program.cs                # DI, Swagger, CORS, кэш
└── appsettings.json          # строка подключения PostgreSQL
```

## Сущности

| Сущность | Описание | Связи |
|---|---|---|
| `Producer` | Поставщик (фирма) | M:N с `Model` через `Offer` |
| `Model` | Модель автомобиля | 1:1 с `PriceList`, M:N с `Producer` |
| `Offer` | Связь поставщик–модель | → `Producer`, → `Model` |
| `PriceList` | Прейскурант | 1:1 с `Model` |
| `Client` | Клиент | 1:N с `Order` |
| `Order` | Продажа (заказ) | → `Client`, → `Model` |

Таблицы и колонки в БД названы так же, как сущности в базовом проекте
(`"Producer"`, `"Model"`, `"Client"`, `"PriceList"`, `"Order"`, `"Offer"`).

## Эндпоинты

| Метод | Путь | Описание |
|---|---|---|
| GET | `/api/producer?page=1` | Поставщики постранично (кэш 5 сек) |
| GET | `/api/producer/all` | Все поставщики |
| GET | `/api/producer/{id}` | Поставщик по id |
| POST | `/api/producer` | Создать поставщика |
| PUT | `/api/producer/{id}` | Обновить поставщика |
| DELETE | `/api/producer/{id}` | Удалить поставщика |
| GET | `/api/model?page=1` | Модели постранично |
| GET | `/api/model/all` | Все модели с прейскурантом |
| GET | `/api/model/{id}` | Модель по id (с прейскурантом и поставщиками) |
| POST | `/api/model` | Создать модель |
| POST | `/api/model/with-details` | Создать модель + прейскурант + связи с поставщиками |
| PUT | `/api/model/{id}` | Обновить модель |
| PUT | `/api/model/{id}/offers` | Обновить связи модели с поставщиками |
| DELETE | `/api/model/{id}` | Удалить модель (каскадно прейскурант и связи) |
| GET | `/api/client?page=1` | Клиенты постранично |
| GET | `/api/client/all` | Все клиенты |
| GET | `/api/client/{id}` | Клиент по id |
| POST | `/api/client` | Создать клиента |
| PUT | `/api/client/{id}` | Обновить клиента |
| DELETE | `/api/client/{id}` | Удалить клиента (запрещено при наличии заказов) |
| GET | `/api/pricelist` | Прейскурант (строки с названием модели и полной стоимостью) |
| GET | `/api/pricelist/{id}` | Запись прейскуранта по id |
| POST | `/api/pricelist` | Добавить прейскурант (1:1 с моделью) |
| PUT | `/api/pricelist/{id}` | Обновить прейскурант |
| DELETE | `/api/pricelist/{id}` | Удалить запись прейскуранта |
| GET | `/api/order` | Продажи (строки с ФИО клиента и названием модели) |
| GET | `/api/order/{id}` | Продажа по id |
| GET | `/api/order/models-with-price` | Модели с ценой (для формы продажи) |
| GET | `/api/order/next-number` | Следующий номер договора |
| POST | `/api/order` | Оформить продажу (стоимость считается по прейскуранту) |
| PUT | `/api/order/{id}` | Обновить продажу |
| DELETE | `/api/order/{id}` | Удалить продажу |
| GET | `/api/report` | Список отчётов |
| GET | `/api/report/{index}` | Отчёт по индексу (0..4) |
| GET | `/api/report/by-name?name=...` | Отчёт по имени |

### Отчёты

0. Сводка по поставщикам
1. Сводка по моделям
2. Сводка по клиентам
3. Непроданные модели
4. Доходность по моделям

## База данных и Docker

`docker-compose.yml` поднимает PostgreSQL в сервисе `db_test`:

| Параметр | Значение |
|---|---|
| Образ | `postgres:latest` |
| Контейнер | `db` |
| Пользователь / пароль / БД | `user` / `secret` / `first_db` |
| Порт на хосте | `6432` (внутри контейнера — `5432`) |
| Данные | `./pg_data` |
| Схема и демо-данные | `./db/init` (монтируется в `/docker-entrypoint-initdb.d`) |

Строка подключения в `appsettings.json`:

```
Host=localhost;Port=6432;Database=first_db;Username=user;Password=secret
```

```bash
docker compose up -d      # поднять БД (схема и данные создаются при первом старте)
docker compose ps         # дождаться статуса healthy
```

> В образе `postgres:latest` (PostgreSQL 18+) данные лежат в `/var/lib/postgresql/<major>/docker`,
> поэтому каталог `pg_data` монтируется в `/var/lib/postgresql`, а не в `/var/lib/postgresql/data`
> (старый путь образ отвергает с ошибкой).

Если база уже существует, но пустая, API создаст схему сам при старте (`EnsureCreated`).
Демонстрационные данные при этом не добавляются — они есть только в `db/init/02_seed.sql`.

## Генерация контекста (Scaffold-DbContext)

Контекст и сущности получены из работающей базы:

```bash
dotnet ef dbcontext scaffold "Host=localhost;Port=6432;Database=first_db;Username=user;Password=secret" \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  --project AutoSalesApi --startup-project AutoSalesApi \
  --context AutoSalesDbContext \
  --context-namespace AutoSalesApi.Models.Data \
  --namespace AutoSalesApi.Models \
  --output-dir Models --context-dir Models/Data \
  --no-onconfiguring
```

Эквивалент для консоли диспетчера пакетов Visual Studio (строка подключения из задания —
локальный PostgreSQL на порту 5432):

```powershell
Scaffold-DbContext "Host=localhost;Port=5432;Database=usersdb;Username=postgres;Password=123456789" `
  Npgsql.EntityFrameworkCore.PostgreSQL `
  -Project AutoSalesApi -StartupProject AutoSalesApi `
  -Context AutoSalesDbContext -ContextNamespace AutoSalesApi.Models.Data `
  -Namespace AutoSalesApi.Models -OutputDir Models -ContextDir Models/Data `
  -NoOnConfiguring
```

После генерации в сущностях вручную:

* `Client.Fio` переименовано в `Client.FIO` (как в базовом проекте `AvtoProject`);
* строковым свойствам возвращены значения по умолчанию `string.Empty` (как в базовом проекте);
* добавлены атрибуты валидации `[Required]` и `[Range]` (как в `AutoApi`).

## Запуск

```bash
dotnet restore
dotnet run --project AutoSalesApi      # http://localhost:5103
```

Swagger UI: http://localhost:5103/swagger

Примеры всех запросов — в файле `AutoSalesApi/AutoSalesApi.http`.

## Технологии

- ASP.NET Core Web API (net10.0)
- Entity Framework Core 10 + Npgsql (`Npgsql.EntityFrameworkCore.PostgreSQL`)
- `Scaffold-DbContext` (EF Core Tools)
- Swashbuckle (Swagger UI)
- `IMemoryCache`, `ResponseCaching`, CORS

## Отличия от AutoApi

- БД: PostgreSQL вместо SQLite.
- Модель данных приведена к актуальному `AvtoProject`: у `PriceList` нет вычисляемого
  `TotalCost` (полная стоимость считается в сервисах и DTO).
- Сущности и контекст сгенерированы из БД, а не написаны вручную.
