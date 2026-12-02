# Модульне тестування
`dotnet test ShoppingSystem.sln` запускає п’ять тестів. Moq ізолює дію GreetingController від сервісу привітання. Тести ProductsController виконують CRUD і перевіряють відхилення невалідного запису в окремій SQLite-базі в пам’яті.

Вебпроєкт адаптовано з [шаблону викладача](https://github.com/ChNU-Classes/UnitTesting) для .NET 8 та SQLite. Для ручного запуску використайте `dotnet run --project ShoppingSystemWeb`.
