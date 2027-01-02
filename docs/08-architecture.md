# 08. Архитектура и технические решения

## Стек

| Компонент                | Решение                                                                                                      |
|--------------------------|--------------------------------------------------------------------------------------------------------------|
| Язык                     | C# (версия, доступная в .NET 10 SDK)                                                                         |
| Платформа                | .NET 10 LTS, `net10.0`, кроссплатформенно: Windows, Linux, macOS                                             |
| Внешние пакеты (продукт) | Не используются: консольные API, `System.Text.Json`, условный P/Invoke для включения VT на Windows           |
| TUI                      | Собственная реализация полноэкранного TUI на ANSI (Spectre.Console, Terminal.Gui и др. не используются)      |
| Хранилище                | JSON-файлы в каталоге данных пользователя                                                                    |
| Тесты                    | `tests/Heroes.Core.Tests` и `tests/Heroes.Cli.Tests` на xUnit — согласованная dev-зависимость (NuGet-пакеты только у тестовых проектов) |

## Структура решения

```
Heroes.slnx
├─ src\
│  ├─ Heroes.Core\                 (библиотека классов, домен)
│  │  ├─ Models\                   StatBlock, HeroClassDefinition, SkillDefinition, Hero, Enemy, CombatState, ...
│  │  ├─ Combat\                   CombatEngine: инициатива, действия, урон, исход боя, лог
│  │  ├─ Progression\              ProgressionService: опыт, уровни, прирост
│  │  ├─ Arena\                    ArenaService: выбор и масштабирование врага, номер волны
│  │  ├─ Saving\                   SaveData, RecordsData, SaveFormat, SavePaths, SaveValidator, SaveRepository, RecordRepository, SaveService, RecordService
│  │  ├─ Balance\                  BalanceConfig — все числовые параметры
│  │  └─ Randomness\               IRandom, SeededRandom
│  └─ Heroes.Cli\                  (консольное приложение)
│     ├─ Program.cs                точка входа, загрузка balance.json, верхнеуровневая обработка ошибок
│     ├─ App\                      CliApplication, GameLoop, GameController, AppScreen — цикл и переходы между экранами
│     ├─ Tui\                      ITerminal, AnsiTerminal, Canvas, AnsiRenderer, AnsiStyle, AnsiColor, AnsiSequences
│     └─ Screens\                  MainMenuScreen, ClassSelectScreen, BattleScreen, RewardScreen, DefeatScreen,
│                                  PauseScreen, SlotsScreen, RecordsScreen, ConfirmDialogScreen, MessageScreen,
│                                  TooSmallScreen, ScreenLayout
└─ tests\
   ├─ Heroes.Core.Tests\           unit-тесты домена
   └─ Heroes.Cli.Tests\            тесты TUI, навигации и цикла приложения (FakeTerminal, TestKeys)
```

Реализованы `Models\`, `Balance\`, `Combat\`, `Progression\`, `Arena\`, `Saving\` и `Randomness\` в `Heroes.Core`;
в `Heroes.Cli` — `Program.cs`, TUI-каркас (`Tui\`), все экраны MVP (`Screens\`) и игровой цикл (`App\`).

## Слои и зависимости

- **`Heroes.Core`** не знает о UI и вводе-выводе консоли. Зависимости направлены внутрь: домен не ссылается на
  `Heroes.Cli`.
- **`Heroes.Cli`** делится на:
    - Presentation: `Tui` (терминал, рендер, ввод) и `Screens` (состав экранов);
    - Application: `CliApplication`, `GameLoop`, `GameController` — владеет терминалом, опрашивает ввод и рисует кадры,
      хранит текущее состояние приложения (какой экран активен, активный забег, бой, награду), вызывает сервисы Core и
      сервисы сохранения, принимает решения о переходах. Снимки «до боя» и «после боя» формирует и восстанавливает
      `SaveService`; копия состояния на начало боя (`BattleSnapshot`) нужна для повтора после поражения.
- **Сервисы Core**: `CombatEngine`, `ProgressionService`, `ArenaService`, `SaveService`, `RecordService` — простые
  классы с явными зависимостями (через конструктор: `BalanceConfig`, `IRandom`, путь к каталогу данных, часы/время).
  DI-контейнер не используется (YAGNI).
- **Сохранение**: `SaveRepository` читает/пишет JSON-файлы (System.Text.Json), обеспечивает атомарную запись и
  валидацию; `RecordRepository` — `records.json`. `SaveService` формирует снимки «до боя»/«после боя» из состояния
  забега и восстанавливает состояние из снимка.

## Модель домена (ключевые типы)

- `StatBlock` — HP max, MP max, Атака, Защита, Скорость; приросты по уровням (`StatGrowth`).
- `HeroClassDefinition` — id (`Warrior`, `Mage`, `Priest`), имя, описание, роль, базовый `StatBlock`, приросты,
  `SkillDefinition`.
- `SkillDefinition` — имя, стоимость MP, тип эффекта (`Damage`, `Heal`), параметры (множитель / доля игнорирования
  Защиты / доля лечения).
- `Hero` — класс, уровень, XP, порог XP, `StatBlock`, текущие HP/MP, запас зелий маны.
- `EnemyTypeDefinition` / `EnemyTypeId` / `EnemyStatGrowth` / `Enemy` — тип (Скелет, Волк, Голем), масштабированный
  `StatBlock`, текущее HP.
- `CombatState` — герой, враг, `BalanceConfig`, чей ход (`CurrentActor`), лог боя, состояние завершения
  (идёт/победа/поражение); номер волны и seed хранятся в `BattleEncounter`.
- `CombatAction` (enum: `Attack`, `Skill`, `ManaPotion`) и `ActionResult` (записи лога, флаг окончания боя и статус);
  изменения HP/MP/запаса фиксируются в `CombatLogEntry`.
- `BattleEncounter` — номер волны, тип врага, `rngSeed`, награда опытом и созданный враг.
- `RunState` — состояние забега между боями: `Hero`, номер волны, число побеждённых волн.
- `BalanceConfig` — все параметры (таблица ниже).
- `IRandom` / `SeededRandom` — воспроизводимая случайность; seed сохраняется в снимке «до боя».
- `SaveData`, `RecordsData` — структуры сериализации ([07-save.md](07-save.md)).

## Параметры баланса (`BalanceConfig`)

Все числовые значения собраны в одном месте и не разбросаны по логике. Значения по умолчанию в `BalanceConfig`
совпадают с поставляемым `balance.json`; числа подобраны на этапе 8 симуляцией забегов всех классов
([09-mvp-plan.md](09-mvp-plan.md)). Правка `balance.json` по-прежнему не требует пересборки.

Группы параметров:

| Группа | Параметры                                                                                                                                                                  |
|--------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Классы | базовые статы и приросты за уровень Воина, Мага, Жреца; стоимость MP навыков; множитель «Тяжёлого удара»; доля игнорирования Защиты «Огненного шара»; параметр «Исцеления» |
| Бой    | `k_атаки`, `k_защиты`, `min_урон`                                                                                                                                          |
| Зелья  | восстановление MP за зелье, стартовый запас, лимит запаса                                                                                                                  |
| Опыт   | `baseXp`, `stepXp` в `XP_next(level) = baseXp + stepXp × (level − 1)`; XP за врага и рост с волной                                                                                                   |
| Враги  | базовые статы, приросты за волну и опыт трёх типов (линейно), K первых волн, веса типов                                                                                 |
| UI     | число строк лога боя N (`ui.battleLogLines`)                                                                                                                               |

Фиксированные правила MVP (не параметры): после победы HP и MP восстанавливаются полностью, запас зелий пополняется на 1
до лимита; урон детерминирован (без разброса и критов); дополнительного хода нет; минимальный размер терминала — 80×24;
ручных слотов — 3.

Хранение: файл `balance.json` рядом с приложением (копируется в каталог сборки и читается через `System.Text.Json` при
старте). Значения по умолчанию зашиты в коде; при отсутствии файла используются они. Правка чисел не требует пересборки.

## TUI-слой

- **`ITerminal` / `AnsiTerminal`** — абстракция реального терминала (размер, доступность клавиши, чтение клавиши,
  вывод кадра) и собственная реализация: вход/выход из альтернативного экрана, скрытие/показ курсора, UTF-8, включение
  VT на Windows (`SetConsoleMode` через P/Invoke под `OperatingSystem.IsWindows()`), `TreatControlCAsInput = true`,
  восстановление в `Dispose` (а `CliApplication` владеет терминалом через `using`).
- **`Canvas` / `AnsiRenderer`** — буфер кадра (символ и `AnsiStyle` на ячейку): `Write`, `DrawBox`, `FillRect`,
  `ToPlainText` (для тестов); рендер собирает один кадр с абсолютным позиционированием строк и сбросом стиля в одну
  запись в консоль. Полосы HP/MP рисуются на экране боя (`BattleScreen`).
- **Ввод** — `ITerminal.ReadKey()` (`Console.ReadKey(intercept: true)`), разбор стрелок, Enter/Space, Esc, цифр и
  Ctrl+C в `GameController` (`IsCtrlC`).
- **Цикл** (`GameLoop`): опросить размер и ввод → отрисовать кадр целиком при необходимости → повторить; при окне
  меньше 80×24 показывается `TooSmallScreen`, клавиши (кроме Ctrl+C) игнорируются; при изменении размера кадр
  перерисовывается.
- **Экраны** (`Screens\*`) — статические рендереры, возвращающие `Canvas`; `GameController` хранит текущий экран
  (`AppScreen`), выбранные индексы и решает переходы.

## Обработка ошибок

- На верхнем уровне `Program`/`CliApplication`: перехват необработанных исключений, восстановление терминала, сообщение
  об ошибке в обычном режиме, ненулевой код возврата.
- Ошибки файлов сохранения (нет прав, повреждённый JSON, несовместимая версия) не завершают игру: сообщение на экране и
  возврат к предыдущему экрану.
- Ctrl+C и закрытие окна терминала обрабатываются штатно (восстановление терминала).

## Запуск, сборка, тестирование

- Запуск: `dotnet run --project src/Heroes.Cli`
- Сборка: `dotnet build Heroes.slnx`
- Тесты: `dotnet test` (xUnit)
- Публикация: `dotnet publish src/Heroes.Cli -c Release` (framework-dependent; self-contained — при необходимости).
- Документация API: `dotnet tool restore`, затем `dotnet tool run docfx metadata docs/docfx.json` и
  `dotnet tool run docfx build docs/docfx.json`; сайт — `docs/_site/index.html`.

Тестирование:

- Unit-тесты `Heroes.Core`: инициатива (кто ходит первым, равенство Скорости), формула урона и минимум, навыки и трата
  MP, зелья и максимум MP, победа/поражение, восстановление HP/MP и пополнение зелий после победы, опыт/уровни/прирост,
  масштабирование и выбор врага, соответствие значений по умолчанию `BalanceConfig` файлу `balance.json`,
  сериализация/десериализация `SaveData`, атомарная запись, валидация повреждённых файлов, рекорды, откат к снимку
  «до боя».
- Детерминизм: через `SeededRandom` и seed в снимке «до боя».
- TUI и приложение (`Heroes.Cli.Tests`): последовательности ANSI и стили, рамки и перенос текста, рендер экранов,
  навигация `GameController` (меню, выбор класса, бой, пауза, подтверждение, награда, поражение, слоты сохранения и
  загрузки, рекорды, Ctrl+C), лимит записей лога, цикл `GameLoop` и заглушка 80×24 на `FakeTerminal`.
- Ручные сценарии по чек-листу приёмки ([09-mvp-plan.md](09-mvp-plan.md)): запуск в Windows Terminal, бой, навык и
  зелье, награда, сохранение, «Продолжить», рекорды, пауза и восстановление терминала при выходе и Ctrl+C. Проверка на
  Unix-терминале не выполнялась в текущей Windows-среде.

## Кроссплатформенность

- Только BCL .NET; платформенный код — условный P/Invoke для VT на Windows.
- Пути к данным — через `Environment.GetFolderPath(SpecialFolder.LocalApplicationData)`.
- Терминалы: Windows Terminal (включая сессии PowerShell 7 и cmd) и современные терминалы Linux и macOS. Классический
  Windows `conhost` не поддерживается.
- Кодировка UTF-8 устанавливается при старте.

## Вне рамок архитектуры MVP

Сеть, база данных, сюжет и диалоги, звук, загрузка контента из модов, плагины, DI-контейнер, сохранение состояния
посреди боя.

## Связанные документы

- [03-combat.md](03-combat.md) — правила боя.
- [06-ui-tui.md](06-ui-tui.md) — требования к TUI.
- [07-save.md](07-save.md) — формат и поведение сохранений.
- [09-mvp-plan.md](09-mvp-plan.md) — этапы и критерии приёмки.
