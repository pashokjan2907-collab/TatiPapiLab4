# TatiPapiLab4

Лабораторная работа №4 — Система обработки заказов магазина **Tati-Papi** с Telegram-уведомлениями.

## Стек
- C# / .NET 8
- xUnit + Moq
- GitHub Actions (CI)

## Структура
- `TatiPapi.Core` — бизнес-логика (заказы, склад, уведомления)
- `TatiPapi.Tests` — модульные тесты

## Запуск тестов
```bash
dotnet test --collect:"XPlat Code Coverage"
```
