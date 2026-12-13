# Laveyana.Registry

[English](README.md) | Русский

Типизированные идентификаторы компонентов и статический каталог экосистемы Laveyana.

## Состояние

Начальная заготовка. Не готова к промышленному использованию. Не требует MAUI, сетевых сервисов или других пакетов Laveyana. Межбиблиотечные зависимости будут добавлены после согласования API. Сборка и выполнение проверок пока не подтверждены.

Неизменяемые идентификаторы, типы компонентов, метаданные репозиториев и каталог только для чтения. Идентификаторы описывают логические компоненты, а не аутентифицированные процессы или системные Package ID.

## Сборка и проверки

Требуется SDK .NET 10. Проверки — консольный проект без сторонних пакетов; ненулевой код завершения означает ошибку. GitHub Actions собирает проект на Windows и Linux, запускает проверки и сохраняет NuGet-пакеты как артефакты. Публикация на NuGet.org не включена.

```sh
dotnet restore Laveyana.Registry.slnx
dotnet build Laveyana.Registry.slnx -c Release --no-restore
dotnet run --project tests/Laveyana.Registry.Checks -c Release --no-build
dotnet pack src/Laveyana.Registry -c Release --no-build -o artifacts/packages
```

## Пример API

```csharp
using Laveyana.Registry;

var app = Registry.Applications.LavPulse;
Console.WriteLine(app.Id);
Console.WriteLine(app.ReleasesUrl);
```

## Структура

```text
src/Laveyana.Registry/
tests/Laveyana.Registry.Checks/
.github/workflows/verify.yml
Directory.Build.props
Laveyana.Registry.slnx
```

## Дальнейшее развитие

Проверить платформенные метаданные, добавить расширяемые источники сторонних записей и локализацию. Установленные версии, присутствие процессов, доверенные ключи и действующие разрешения хранить вне статического каталога.

## Лицензия

[MIT](LICENSE). Лицензия относится к этой библиотеке, а не к конечным приложениям.
