# CyberClubMenu.Api — меню бара и витрина товаров компьютерного клуба NetLounge

RESTful API на **C# (последняя стабильная версия .NET, LTS)** + **ASP.NET Core** + **Entity Framework Core** + **SQLite**
для управления меню бара и витриной товаров компьютерного клуба **NetLounge** (г. Озёры, Московская область).

Тема оформления и данные заведения взяты с карты: [NetLounge на 2ГИС](https://2gis.ru/ozyory/firm/70000001101416207).

## Требования к окружению

| Компонент | Версия |
|---|---|
| .NET SDK | **10.0** (LTS, проект собран и проверен на `10.0.404`) |
| Рантайм ASP.NET Core | `10.0.x` (ставится вместе с SDK) |
| EF Core | `10.0.16` (`Microsoft.EntityFrameworkCore.Sqlite`, `Design`) |
| Swashbuckle.AspNetCore | `11.0.1` (Swagger UI) |
| dotnet-ef | `10.0.16` (локальный tool, нужен только для миграций) |
| ОС | любая с .NET 10 (Windows, Linux, macOS) |

Проверить установку SDK:

```bash
dotnet --version   # ожидается 10.0.x
```

## Запуск

```bash
cd CyberClubMenu.Api

dotnet restore          # восстановление NuGet-пакетов
dotnet run             # сборка + запуск
```

Приложение стартует на адресе из `Properties/launchSettings.json`:

- **Витрина меню (веб-интерфейс):** `http://localhost:5131/`
- API: `http://localhost:5131/api/...`
- Swagger UI (Development): `http://localhost:5131/swagger`
- OpenAPI-документ: `http://localhost:5131/swagger/v1/swagger.json`

При первом запуске **автоматически**:

1. создаётся файл БД `cyberclubmenu.db` в каталоге проекта;
2. применяется миграция `InitialCreate` (схема БД);
3. через `HasData` загружаются **Seed Data**: 4 категории и 19 товаров.

Сборка без запуска:

```bash
dotnet build
dotnet run --no-build
```

### Миграции (необязательно)

Миграция уже в репозитории и применяется при старте. Создать новую:

```bash
dotnet tool restore                         # восстановить локальный dotnet-ef
dotnet dotnet-ef migrations add <Name>
dotnet dotnet-ef database update            # применить вручную
```

### Сброс базы данных

Удалить файл `cyberclubmenu.db` — при следующем запуске БД и Seed Data пересоздадутся автоматически.

## Архитектура и слои (SOLID)

```
CyberClubMenu.Api/
├── Entities/         Product, ProductCategory — доменные сущности
├── DTOs/             отдельные модели Create / Update / Response (+ ClubInfoDto)
├── Data/             AppDbContext: конфигурация EF Core + Seed Data (HasData)
├── Services/         IProductCategoryService / ProductCategoryService и
│                     IProductService / ProductService — бизнес-логика
├── Controllers/      ProductCategoriesController, ProductsController, ClubInfoController
├── Pages/            Index.cshtml (витрина, только просмотр) + Admin.cshtml (CRUD) + _Layout
├── Exceptions/       NotFoundException, BusinessRuleException
├── Infrastructure/   GlobalExceptionHandler (ProblemDetails)
├── Options/          ClubInfoOptions (секция "Club" из appsettings.json)
├── Migrations/       миграция InitialCreate
└── wwwroot/swagger/  неоновая тема Swagger UI (theme.css)
```

Принципы:

- **Разделение ответственности**: контроллеры только принимают/отвечают HTTP, вся логика — в сервисах, доступ к данным — в `AppDbContext`.
- **Dependency Inversion**: контроллеры зависят от интерфейсов сервисов (`IProductService`, `IProductCategoryService`).
- **Без паттерна Repository**: сервисный слой работает с `AppDbContext` напрямую — код остаётся чистым и лаконичным.
- **Глобальная обработка ошибок**: исключения сервисов (`NotFoundException` → 404, `BusinessRuleException` → 400) превращаются в `ProblemDetails` в `GlobalExceptionHandler`; ошибки валидации DataAnnotations — в `ValidationProblemDetails` (400) автоматически.

## Персистентность

- БД: **SQLite**, строка подключения в `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=cyberclubmenu.db"
}
```

- Связь `ProductCategory 1 — N Product` через `Product.CategoryId`; удаление категории с товарами ограничено (`DeleteBehavior.Restrict`) и дополнительно проверяется в сервисе.
- Цена товара хранится как `decimal` с точностью `(18, 2)`.

## Seed Data

| # | Категория | Товары |
|---|---|---|
| 1 | **Энергетики** | Gorilla Energy 0.45 л — 199 ₽, Flash Up 0.45 л — 149 ₽, Tornado Energy 0.5 л — 159 ₽, Monster Energy 0.5 л — 199 ₽, Red Bull 0.25 л — 179 ₽ |
| 2 | **Снеки** | Чипсы Lay's 90 г — 99 ₽, Сухарики Кириешки 40 г — 45 ₽, Арахис солёный 50 г — 79 ₽, Snickers 50 г — 69 ₽, Начос с сырным соусом — 129 ₽ |
| 3 | **Горячие закуски** | Хот-дог — 149 ₽, Пицца-ролл — 199 ₽, Наггетсы (6 шт) — 179 ₽, Картофель фри — 129 ₽ |
| 4 | **Игровые пакеты** | Standard зал 1 час — **110 ₽**, Standard 3 часа — 300 ₽, Standard 5 часов — 500 ₽, VIP зал 1 час — **220 ₽**, VIP ночной час 17:00–10:00 — **275 ₽** |

Цены игровых пакетов — реальные цены клуба NetLounge ([профиль клуба](https://yandex.com/profile/40631289104)).
Ассортимент бара (энергетики, снеки, горячие закуски) — типовые позиции и цены компьютерных клубов.

## Эндпоинты

Базовый адрес: `http://localhost:5131`. Все ответы — JSON; ошибки — `application/problem+json` (`ProblemDetails`).

### Категории — `/api/product-categories`

| Метод | URL | Назначение | Ответы |
|---|---|---|---|
| GET | `/api/product-categories` | список всех категорий | `200` (массив, пустой → `[]`) |
| GET | `/api/product-categories/{id}` | категория по id | `200`, `404` |
| POST | `/api/product-categories` | создать категорию | `201` + `Location`, `400` |
| PUT | `/api/product-categories/{id}` | обновить категорию | `200`, `400`, `404` |
| DELETE | `/api/product-categories/{id}` | удалить категорию | `204`, `400` (есть товары), `404` |

Модель ответа:

```json
{
  "id": 1,
  "name": "Энергетики",
  "description": "Холодные энергетические напитки",
  "productsCount": 5
}
```

Тело запроса (POST/PUT):

```json
{
  "name": "Десерты",
  "description": "Сладкое к чему угодно"   // опционально
}
```

Правила: `name` — обязательно, 2–100 символов; `description` — до 500 символов; `name` должен быть уникальным (без учёта регистра).
Удалить категорию, к которой привязаны товары, нельзя — `400`.

### Товары — `/api/products`

| Метод | URL | Назначение | Ответы |
|---|---|---|---|
| GET | `/api/products` | список всех товаров | `200` |
| GET | `/api/products/{id}` | товар по id | `200`, `404` |
| POST | `/api/products` | создать товар | `201` + `Location`, `400` |
| PUT | `/api/products/{id}` | обновить товар | `200`, `400`, `404` |
| DELETE | `/api/products/{id}` | удалить товар | `204`, `404` |

Модель ответа:

```json
{
  "id": 15,
  "name": "Standard зал 1 час",
  "description": "Игровое место в Standard зале на 1 час",
  "price": 110.0,
  "categoryId": 4,
  "categoryName": "Игровые пакеты"
}
```

Тело запроса (POST/PUT):

```json
{
  "name": "Чизкейк",
  "description": "Кусок чизкейка",
  "price": 149.90,
  "categoryId": 5
}
```

Правила: `name` — 2–100 символов; `description` — обязательно, до 500 символов; `price` — от `0.01` до `1 000 000`;
`categoryId` — положительное число, **категория должна существовать** (иначе `400`).

### Данные клуба — `/api/club-info`

| Метод | URL | Ответы |
|---|---|---|
| GET | `/api/club-info` | `200` |

```json
{
  "name": "NetLounge",
  "description": "Компьютерный клуб в Озёрах: мощное железо, быстрый интернет и атмосфера настоящего киберспорта.",
  "tagline": "Игра начинается здесь",
  "address": "Советский переулок, 9, 1 этаж",
  "city": "Озёры, Московская область, 140560",
  "schedule": "Круглосуточно",
  "phone": "+7 (985) 444-82-20",
  "socialLink": "https://vk.com/netlounge",
  "paymentMethods": [ "Оплата картой", "Наличный расчёт", "Оплата по QR-коду" ],
  "mapUrl": "https://2gis.ru/ozyory/firm/70000001101416207",
  "hardwareStandard": "RTX 4060, Ryzen 5 7500F, мониторы 165 Гц, механическая клавиатура",
  "hardwareVip": "RTX 4070 Super, Ryzen 7 7800X3D, мониторы 240 Гц, топ-периферия для CS2"
}
```

Данные берутся из секции `"Club"` файла `appsettings.json`.

## Валидация и коды ответов

| Ситуация | Код | Тело |
|---|---|---|
| Успешное чтение / обновление | `200` | JSON-ресурс |
| Ресурс создан | `201` + `Location` | JSON-ресурс |
| Ресурс удалён | `204` | без тела |
| Ошибка валидации (DataAnnotations, неверные типы, битый JSON) | `400` | `ValidationProblemDetails` с `errors` |
| Нарушено бизнес-правило (нет категории, категория с товарами) | `400` | `ProblemDetails` с `detail` |
| Ресурс не найден | `404` | `ProblemDetails` |
| Необработанное исключение | `500` | `ProblemDetails` (подробности не раскрываются) |

Все коды `400`/`404` возвращаются с `Content-Type: application/problem+json`.
Несуществующий `id ≤ 0` также даёт `404`.

## Примеры запросов (curl)

```bash
# Категории
curl http://localhost:5131/api/product-categories
curl http://localhost:5131/api/product-categories/1
curl -X POST http://localhost:5131/api/product-categories \
  -H "Content-Type: application/json" \
  -d '{"name":"Десерты","description":"Сладкое к кофе"}'
curl -X PUT http://localhost:5131/api/product-categories/5 \
  -H "Content-Type: application/json" \
  -d '{"name":"Десерты и выпечка","description":"Обновлённое описание"}'
curl -X DELETE http://localhost:5131/api/product-categories/5

# Товары
curl http://localhost:5131/api/products
curl http://localhost:5131/api/products/15
curl -X POST http://localhost:5131/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Чизкейк","description":"Кусок чизкейка","price":149.90,"categoryId":5}'
curl -X PUT http://localhost:5131/api/products/20 \
  -H "Content-Type: application/json" \
  -d '{"name":"Чизкейк Нью-Йорк","description":"Кусок чизкейка, 120 г","price":179.50,"categoryId":5}'
curl -X DELETE http://localhost:5131/api/products/20

# Данные клуба
curl http://localhost:5131/api/club-info
```

Примеры ошибок (ответ `application/problem+json`):

```json
// 404 — категория не найдена
{
  "status": 404,
  "title": "Ресурс не найден",
  "detail": "Категория с id=999 не найдена.",
  "instance": "/api/product-categories/999"
}

// 400 — категория с привязанными товарами
{
  "status": 400,
  "title": "Недопустимый запрос",
  "detail": "Нельзя удалить категорию 'Энергетики': к ней привязаны товары.",
  "instance": "/api/product-categories/1"
}
```

## Веб-интерфейс (витрина + админка)

### Публичная витрина — `http://localhost:5131/`

Минималистичный одностраничный лендинг (Razor Page `Pages/Index.cshtml`, **только просмотр**, без JavaScript и админ-элементов):

1. **Hero** — название `NetLounge`, слоган, адрес/часы/телефон, CTA «Смотреть меню» и «Мы ВКонтакте».
2. **Highlights** — часы работы и цены Standard / VIP / ночной час (из каталога).
3. **Меню и витрина** — чипы категорий (фильтр `?categoryId=`), карточки товара (кликабельны → якорь «Контакты» для заказа/брони).
4. **О клубе / Контакты** — описание, характеристики железа Standard/VIP, оплата, адрес, часы, телефон, соцсеть, карта.

Шапка закреплена (sticky) с якорями `Меню · О клубе · Контакты`.

### Админка — `http://localhost:5131/admin`

Отдельная страница (`Pages/Admin.cshtml`, `Pages/Admin.cshtml.cs`) с CRUD, скрыта от гостей витрины:

- формы добавления категории и товара;
- таблицы категорий и товаров с кнопкой удаления;
- ссылка на Swagger (`API / Swagger`);
- сообщения об успехе/ошибках (например, удаление категории с товарами покажет ошибку).

Формы используют те же сервисы, что и REST API (`IProductService`, `IProductCategoryService`).

Оформление — тёмный минимализм: фон `#0A0D12`, поверхности `#111722`, hairline-границы `rgba(255,255,255,.06)`,
один основной акцент cyan `#00E5FF` (violet `#7C4DFF` — для тэгов). Стили — `wwwroot/css/site.css`.
Идея структуры лендинга — у [colizeumarena.com](https://colizeumarena.com/).

Веб-интерфейс — дополнение к REST API; все данные доступны и через эндпоинты.

## Оформление (Swagger UI)

Swagger UI оформлен в теме клуба NetLounge: тёмный фон `#0B0F14`, панели `#111820`, неон-акценты `#00E5FF` и `#7C4DFF`.
Стили лежат в `wwwroot/swagger/theme.css` и подключаются через `InjectStylesheet`.
Swagger доступен только в окружении `Development` (`ASPNETCORE_ENVIRONMENT=Development`, так запускается `dotnet run`).

## Принятые решения и допущения

- `.NET 10 (LTS)` — последняя стабильная версия .NET на момент разработки.
- Ответ `PUT` — `200` с обновлённым ресурсом; `DELETE` — `204` без тела.
- Именование маршрутов: `/api/product-categories`, `/api/products`, `/api/club-info`.
- Точных цветов логотипа клуба в открытых данных нет — неоновая тёмная палитра выбрана как допущение.
- Реальные цены клуба известны только для игровых пакетов; остальные цены бара — типовые.
- Тесты (`xUnit`) не входят в ТЗ; приёмка выполнена через `curl` и Swagger.

## Точки расширения

- Аутентификация и роли (администратор/гость) для операций изменения.
- Пагинация и поиск по товарам (`?categoryId=`, `?search=`, `?page=`).
- Поле `ImageUrl` у товаров для витрины.
- Хранение заказов/чеков и привязка к игровым сессиям.
