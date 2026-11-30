# Dragon-Knight-Online

Ru version 2.2046

Ссылка на файлы: https://drive.google.com/drive/folders/1VHeD33ypxxY8N1vaS2iDCWH-gK5VvTUB?usp=sharing

ЭТО НЕ ЧИСТЫЙ КЛИЕНТ

ФАЙЛ СОДЕРЖИТ ЛОГИ

БАЗА ДАННЫХ+СЕРВЕР ВЗЯТЫ И ПРЕНАДЛЕЖАТ:https://forum.ragezone.com/threads/dragon-knight-online-%E9%BE%99%E9%AA%91%E5%A3%ABonline-%E9%BE%99%E9%AA%91%E5%A3%ABol.1258600/ 


Данная версия является русским релизом.

Не смотря на LFS гитхаб отказался принимать файлы, поэтому файлы на облаке

# DKO-Emu

Исходный код серверной части Dragon Knight Online на C# и .NET 8.

Проект содержит сетевой сервер, работу с аккаунтами и персонажами, игровые пакеты, NPC, квесты, монстров, инвентарь, экипировку и систему драконов. В состав репозитория также входит отдельная Windows Forms админ-панель.

## Проекты

```text
DragonKnightServer/
├── DragonKnightServer/    основной сервер
└── AdminPanel/             админ-панель

createtables.sql             начальная SQL-схема
```

### Основной сервер

Каталог `DragonKnightServer/DragonKnightServer` содержит серверное приложение и игровые данные в формате TSV.

Основные компоненты:

- `Program.cs` — запуск TCP-сервера и служебные команды.
- `ClientSession.cs` — обработка клиентских подключений и пакетов.
- `LoginHandler.cs` — авторизация и получение списка персонажей.
- `WorldSession.cs` — логика игрового мира.
- `CharacterRepository*.cs` — работа с персонажами, предметами, прогрессией, заданиями и драконами.
- `Database.cs` — подключение к MySQL.
- `World*.tsv`, `*Npcs.tsv`, `Monster*.tsv` — игровые данные.

### Админ-панель

Каталог `DragonKnightServer/AdminPanel` содержит Windows Forms приложение для административных операций над персонажами.

## Требования для разработки

- Windows.
- .NET SDK 8.0 или новее.
- MySQL Server 8.x или совместимый сервер.
- Клиент игры для проверки сетевого взаимодействия.

## Настройка базы данных

1. Запустите MySQL Server.
2. Выполните скрипт `createtables.sql`.
3. Откройте `DragonKnightServer/DragonKnightServer/Database.cs`.
4. Укажите параметры подключения к MySQL.

Параметры, используемые в исходном шаблоне:

```text
Server=localhost
Database=dragonknightonline
User=root
Port=3306
```

Пароль базы данных задаётся в строке подключения в `Database.cs`. Не добавляйте реальные пароли в Git.

Сервер автоматически проверяет наличие дополнительных полей и таблиц, необходимых для инвентаря, квестов и драконов.

## Сборка

Выполните команды из корневого каталога репозитория:

```powershell
dotnet restore DragonKnightServer/DragonKnightServer.slnx
dotnet build DragonKnightServer/DragonKnightServer.slnx
```

Сборка админ-панели выполняется отдельно:

```powershell
dotnet build DragonKnightServer/AdminPanel/AdminPanel.csproj
```

## Запуск во время разработки

Запуск основного сервера:

```powershell
dotnet run --project DragonKnightServer/DragonKnightServer/DragonKnightServer.csproj
```

Запуск админ-панели:

```powershell
dotnet run --project DragonKnightServer/AdminPanel/AdminPanel.csproj
```

Сервер принимает локальные подключения на `127.0.0.1:3800`. Если порт занят другим процессом, остановите предыдущий экземпляр сервера.

## Служебные команды

Сброс пароля локального аккаунта:

```powershell
dotnet run --project DragonKnightServer/DragonKnightServer/DragonKnightServer.csproj -- --reset-local-password <логин>
```

Удаление персонажа с подтверждением имени:

```powershell
dotnet run --project DragonKnightServer/DragonKnightServer/DragonKnightServer.csproj -- --delete-local-character <логин> <имя_персонажа>
```

## Работа с игровыми данными

Данные NPC, существ, добычи и поведения монстров хранятся в TSV-файлах основного проекта. При изменении этих файлов проверьте формат строк и идентификаторы, используемые клиентом и обработчиками пакетов.

Изменения схемы базы данных должны быть совместимы с существующими персонажами и предметами. Перед изменением структуры рекомендуется сделать резервную копию базы `dragonknightonline`.

## Диагностика

Сервер выводит в консоль сведения о подключениях, авторизации, пакетах, загрузке мира и ошибках базы данных. Для разбора проблемы сохраните полный вывод консоли и укажите последовательность действий, которая привела к ошибке.


