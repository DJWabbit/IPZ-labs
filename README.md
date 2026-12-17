# IPZ labs

Лабораторні роботи з дисципліни «Інженерія програмного забезпечення», варіант 4.
Тема: система продажу ліків в аптеках.

| Лаба | Вміст |
|---|---|
| [lab1](lab1) | Звіт |
| [lab2](lab2) | WPF-клієнт (.NET 8) з імітацією сервера (`MockServer`), звіт |
| [lab3](lab3) | TCP-сервер (.NET 8 Worker, EF Core + SQLite), опис протоколу [API.md](lab3/API.md), звіт |
| [lab4](lab4) | WPF-клієнт, підключений до TCP-сервера, тестові процедури [TESTS.md](lab4/TESTS.md), звіт |

## Вимоги

- .NET 8 SDK
- Windows (для WPF-клієнтів)

## Запуск

Lab 2 (клієнт з імітацією сервера):

```
dotnet run --project lab2/lab2_4/lab2_4
```

Lab 3 (сервер, порт 5055):

```
dotnet run --project lab3/lab3_4/lab3_4
```

Lab 4 (спочатку сервер, потім клієнт в окремому терміналі):

```
dotnet run --project lab4/lab4_4/server
dotnet run --project lab4/lab4_4/lab4_4
```

Порт сервера задається в `appsettings.json` (`Server:Port`), файл бази даних — `Database:Path`.
