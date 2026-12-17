# Лабораторна робота №3 — API серверної частини (TCP)
Консольний сервер (`dotnet run --project lab3/lab3_4/lab3_4`), порт 5055 (`Server:Port` у `appsettings.json`), SQLite (`app.db`). Протокол: одне з'єднання = один JSON-запит (завершений `\n`) і одна JSON-відповідь `{"success":bool,"code":"…","message":"…","data":{…}}`, `message` – українською. Поля запиту – camelCase, `command` не залежить від регістру.

| Команда (`command`) | Поля запиту | Що робить у БД | `data` у відповіді | Сценарій (діаграма) |
|---|---|---|---|---|
| `register` | `login`, `email`, `password` | додає користувача в `Users` (пароль – PBKDF2, 0 балів) | `userId` | Реєстрація та авторизація |
| `login` | `login`, `password` | перевіряє користувача, створює запис у `Sessions` | `userId`, `login`, `token`, `expiresAt`, `points` | Реєстрація та авторизація |
| `logout` | `token` | закриває сесію (`ClosedAt`) | – | Вихід із системи |
| `categories` | `token` | читає `Categories` | `categories[]` (`id`, `name`) | Перегляд каталогу ліків |
| `medicines` | `token`, `query` (частина назви, може бути порожня), `categoryId` (0 = усі) | читає `Medicines` + категорію, середню оцінку з `Ratings`, позначку кошика з `CartItems` | `total`, `medicines[]` (`id`, `name`, `category`, `manufacturer`, `price`, `rating`, `votes`, `inCart`) | Пошук ліків за назвою та категорією |
| `addtocart` | `token`, `medicineId` | додає запис у `CartItems` (дублікат → `CONFLICT`) | – | Додавання ліків у кошик |
| `removefromcart` | `token`, `medicineId` | видаляє запис із `CartItems` (немає → `NOT_FOUND`) | – | Видалення ліків з кошика |
| `cart` | `token` | читає кошик користувача | `items[]` (`medicineId`, `name`, `category`, `price`), `total` | Перегляд кошика |
| `getreceipt` | `token` | в одній транзакції: створює `Receipts` + `Purchases`, очищує кошик, додає 2 бали за кожні ліки в `Users.Points` (порожній кошик → `VALIDATION`) | `receiptId`, `createdAt`, `total`, `pointsEarned`, `points`, `items[]` (`medicineId`, `name`, `price`) | Отримання чека |
| `ratemedicine` | `token`, `medicineId`, `score` (1–5) | додає/замінює запис у `Ratings` (одна оцінка на пару користувач+ліки) | `medicineId`, `rating` (середня), `votes` | Оцінювання ліків |
| `addcategory` | `token`, `name` | додає категорію в `Categories` | `categoryId` | службова (фармацевт), без вікна в клієнті |
| `addmedicine` | `token`, `name`, `category` (назва існуючої), `manufacturer`, `price` | додає ліки в `Medicines` | `medicineId` | службова (фармацевт), без вікна в клієнті |
| `ping` | – | – | `time` | службова |

Усі команди, крім `register`, `login`, `ping`, потребують дійсного `token` (інакше `UNAUTHORIZED`).
Коди помилок: `BAD_JSON`, `TOO_LARGE`, `TIMEOUT`, `BUSY`, `UNKNOWN_COMMAND`, `MISSING_FIELD`, `INVALID_FIELD`, `VALIDATION`, `CONFLICT`, `NOT_FOUND`, `USER_NOT_FOUND`, `WRONG_PASSWORD`, `UNAUTHORIZED`, `DB_ERROR`, `INTERNAL`.
Таблиці БД: `Users`, `Sessions`, `Categories`, `Medicines`, `CartItems`, `Receipts`, `Purchases`, `Ratings` (по ≥ 15 рядків; наповнення – `scripts/seed_pharmacy.py`, схему створює сервер при першому запуску).
Приклад запиту: `{"command":"medicines","token":"…","query":"парац","categoryId":0}`.
Перевірка: `python3 scripts/run_e2e.py lab3/lab3_4/lab3_4` (сервер на копії БД, порт 5104).
