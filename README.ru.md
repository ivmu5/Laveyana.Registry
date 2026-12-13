# Laveyana.Registry

[English](README.md) | Русский

Типизированные логические идентификаторы и неизменяемый локальный каталог компонентов Laveyana. Без MAUI, сети и зависимостей от других библиотек Laveyana.

## Использование

```csharp
using Laveyana.Registry;

var app = Registry.Applications.LavPulse;
Console.WriteLine(app.Id);
Console.WriteLine(app.ReleasesUrl);
var apps = Registry.Filter(kind: ComponentKind.Application, platform: ComponentPlatform.Android);
```

ComponentId сериализуется в строку JSON. TryParse безопасно проверяет входные значения. ComponentCatalog создаёт отдельный неизменяемый снимок с расширениями, не позволяя замещать официальные ID.

## Ограничения

Кандидат к выпуску, не опубликованный пакет. Каталог описывает исходные проекты и объявленные цели сборки, а не установленные версии или доступность процессов. Planned не означает готовность. Неизвестные данные остаются null. Никаких автоматических загрузок. Метаданные не предоставляют доверия или прав доступа.

[API](docs/API/Registry.md) · [Интеграционный отчёт](docs/integration/HANDOFF.md)

## Проверки

.NET 10 SDK. Windows/Linux CI выполняет сборку, консольные проверки и локальную упаковку.

```sh
dotnet restore Laveyana.Registry.slnx
dotnet build Laveyana.Registry.slnx -c Release --no-restore
dotnet run --project tests/Laveyana.Registry.Checks -c Release --no-build
dotnet pack src/Laveyana.Registry -c Release --no-build -o artifacts/packages
```

Лицензия библиотеки — [MIT](LICENSE). Лицензии приложений самостоятельны.

Проверка упакованной библиотеки (PowerShell 7): `pwsh -File tests/PackageSmoke/Verify-Package.ps1 -PackageDirectory artifacts/packages`. Используется локальный пакет в изолированном проекте без ProjectReference.
