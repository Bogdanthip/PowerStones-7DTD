# PowerStones («Камни силы») — руководство по моду

Мод для **7 Days to Die V3.5** (одиночная игра / хост), версия кода **0.4.1**.
Документ состоит из двух частей:

- **Часть 1 — идея и баланс.** Что мод должен давать игроку и почему. Читается без знания программирования.
- **Часть 2 — техническое описание.** Структура проекта, классы и методы, форматы данных, хуки, команды, логи, сборка, как вносить изменения. Это то, что нужно дать другому ИИ или программисту, чтобы он мог безопасно менять мод.

> **Если вы ИИ, которому передали этот файл:** прочитайте сначала раздел 2.0 («Как пользоваться документом»), затем разделы
> «Как внести типовые изменения» (2.12) и «Ловушки» (2.13). Не меняйте код, пока не поймёте, к какому из трёх слоёв
> (генерация / эффекты / интерфейс) относится правка.

---

## 0.4.1: разборка обычной кнопкой Scrap, иконка мешочка

- Отдельной кнопки «Разобрать» и таймера больше нет (описание в 0.4.0 про это устарело). `NoScrapping` с камней снят: работает ванильный Scrap.
- Префикс `XUiC_CraftingQueue.AddRecipeToCraft` (`Disassembler.Rewrite`) меняет у разборки камня результат на осколки 1/2/3 и время на 5 с. Отмена в очереди возвращает тот же камень.
- Иконка мешочка: `UIAtlases/ItemIconAtlas/powerStonePouch.png`.

---

## 0.4.0: мешочек, разборка, «Изучить»

- **Причина поломки разборки:** камни наследуют металлический материал `modGeneralMaster` и не имели `NoScrapping`, поэтому получали ванильную разборку на железо. Своей разборки в 0.3.0 не было. Теперь `NoScrapping=true` на трёх камнях.
- **Разборка** (`Source/Patches/ActionPatches.cs`): кнопка «Разобрать» (D) у готового камня в рюкзаке и на поясе, ванильный `XUiC_Timer` на 5 с, удар по игроку прерывает. По окончании камень ищется по `ps_uid` и заменяется осколками (1/2/3) в том же слоте.
- **«Изучить»** (A): постфикс `XUiC_ItemActionList.SetCraftingActionList` меняет подпись ванильной кнопки «Открыть». При полном рюкзаке изучение из стопки не начинается.
- **Мешочек** `powerStonePouch`: `OpenBundle` даёт служебный `powerStonePouchOpened`, `PlaceholderSweep` заменяет его на 2–5 неизвестных камней в том же слоте. Рецепты в `Config/recipes.xml`: 5 осколков + 100 камня + 3 серебра или золота.
- Хук `actions`. Команда `stonegive N pouch`.
- Сигнатуры UI взяты из `7dtd_kit`: `BaseItemActionEntry`, `ItemActionEntryUse`, `XUiC_ItemActionList`, `XUiC_ItemStack`, `XUiC_Timer`, `TimerEventData`, `Localization`, `GameManager.ShowTooltip`. Это прямые ссылки на типы игры (кнопка обязана наследоваться от игрового класса).

---

## 0.3.0: неизвестный камень, отклик изучения, осколок

- `Config/items.xml` (новый): `powerStoneUnknown` (стак 100, действие `OpenBundle` → заготовка `powerStoneSmall`) и `powerStoneShard` (стак 500, без рецептов).
- Изучение: «Открыть» → заготовка без metadata → `PlaceholderSweep` роллит камень в момент изучения (размер, звёзды, бафы, цвет). «Коллекционер» учитывается по камням, надетым в этот момент, а не при обыске мешочка.
- Отклик: `StudyFeedback` добавляет бафф `buffPowerStoneStudied` (звук `nerd_outfit_perk` только себе и подсказка). Правится в `Tools/gen_buffs.py`.
- Команды: `ps_test_study_feedback`, `stonegive N unknown`. `stonetype` выводит и конструкторы.
- `loot.xml` кладёт в мешочки `powerStoneUnknown`.

---

# ЧАСТЬ 1. ИДЕЯ И БАЛАНС

## 1.1. Что это и зачем

В игре появляется новый редкий предмет — **камень силы**. Он выпадает из мешочков, которые оставляют убитые зомби. Игрок
находит камень, **вставляет его в броню** (как модификацию) и получает бонусы: больше здоровья, урона, скорости, меньше
расход еды и т.д. У каждого камня свой набор бонусов, свои значения и свой цвет.

Цели создателя:

1. **Добавить охоту за лутом.** Вместо «детерминированных» улучшений — случайные камни, среди которых нужно искать
   «хороший ролл», как в играх про лут. Камень может быть скромным, а может быть редким и мощным.
2. **Дать выбор, а не просто «+урон».** Бонусы разные по смыслу (выживание, бой, добыча, экономика), игрок подбирает камни
   под свой стиль. Камень можно снять и переставить.
3. **Сохранить редкость значимой.** Большой камень с пятью звёздами должен быть событием: в среднем примерно один на тысячу
   найденных камней.
4. **Не засорять игру предметами.** Камень существует в трёх базовых видах (малый, средний, большой). Цвет, звёзды и бонусы —
   свойства конкретного экземпляра, а не отдельные предметы в таблицах игры.
5. **Дать инструменты для настройки баланса.** Консольные команды позволяют выдать камни, проверить частоты на сотнях
   тысяч «сухих» бросков и посмотреть, что реально применено к персонажу.

## 1.2. Как это выглядит для игрока

1. Игрок убивает зомби. Иногда остаётся мешочек. В нём изредка лежит камень (по умолчанию примерно 5 % мешочков).
2. В окне мешочка камень показан как **«Неизвестный камень»** с иконкой «?» и подсказкой «Положите в рюкзак, чтобы изучить
   его свойства».
3. Как только камень оказывается в рюкзаке или на поясе, он «изучается»: получает цвет, звёзды в названии
   (например «Большой камень силы ★★★★★») и список бонусов в подсказке.
4. Игрок открывает окно брони и ставит камень в слот модификации. **В одну часть брони — один камень.** Камни на разных
   частях брони (шлем, куртка, перчатки, ботинки) суммируются.
5. Бонусы действуют, пока камень в **надетой** броне. Снял броню или камень — бонусы исчезли (в пределах полусекунды).
6. Если броня доведена до поломки, камень не пропадает: возвращается в рюкзак (или падает на землю, если рюкзак полон).

## 1.3. Три размера

| Размер | Сколько бонусов (по звёздам 1→5) | Сила бонусов | Доля выпадающих камней |
|---|---|---|---|
| Малый | 1, 1, 2, 2, 3 | небольшие (5–10 %) | ~62,5 % |
| Средний | 2, 2, 3, 3, 4 | средние (5–30 %) | ~25 % |
| Большой | 2, 2, 3, 4, 5 | сильные (10–60 %), плюс особые эффекты | ~12,5 % |

Принцип: **больше размер — больше бонусов и выше потолок значений**. Средний камень с 5 звёздами не должен быть сильнее
большого с 1 звездой по одинаковому бонусу (это проверяется автотестом).

## 1.4. Звёзды (качество)

Звёзды — от 1 до 5, **чем больше звёзд, тем реже**:

| Звёзды | Шанс |
|---|---|
| 1★ | 67,8 % |
| 2★ | 28,8 % |
| 3★ | 1,5 % |
| 4★ | 1,0 % |
| 5★ | 0,9 % |

Звёзды делают две вещи:
- Увеличивают **число бонусов** (по таблице выше).
- Сдвигают **окно значений** вверх. Диапазон каждого бонуса делится на 1000 долей; допустимое окно:
  1★ — доли 0–600, 2★ — 200–800, 3★ — 400–1000, 4★ — 600–1000, 5★ — 800–1000.
  Значит, **максимум диапазона недоступен при 1–2 звёздах**, а на 5 звёздах значение почти всегда близко к максимуму.

**Целевые частоты на 1000 камней** (проверено прогоном на 100 000): ~123 больших (цель 100–150), ~250 средних (200–300),
остальное малые; среди больших 3★+ ≈ 4,3 (цель 3–5), 5★ ≈ 1,0 (цель 1–2).

## 1.5. Пулы бонусов

**Малый камень (10 бонусов, все в процентах):** ресурсы при добыче, урон по блокам, урон в голову, расход еды, расход воды,
расход выносливости, расход прочности инструментов, скорость перезарядки, урон ближнего боя, урон дальнего боя.

**Средний камень (11):** урон, скорость передвижения, максимальное здоровье, получаемый урон (снижение), расход
выносливости, урон по блокам, ресурсы при добыче, урон в голову, опыт, эффективность обмена, регенерация здоровья
(0,2–1,0 HP/с с шагом 0,1).

**Большой камень (13)** — три группы:
- *Основные (7):* максимальное здоровье, скорость бега, расход еды и воды, урон в голову, эффективность обмена, Loot Stage, опыт.
- *Вероятностные (3):* шанс не потратить патрон (5–20 %), шанс полностью уклониться от урона (5–15 %), шанс крита с двойным уроном (10–20 %).
- *Единичные (3, без числового значения):*
  - **+1 очко навыка при получении уровня.**
  - **Новая жизнь:** при смертельном ударе игрок остаётся жив с 35 % максимального здоровья; перезарядка 200 секунд реального времени, на это время появляется видимый дебаф.
  - **Коллекционер камней:** шанс получить мешочек с зомби ×1,25 (если зомби убил сам игрок); при генерации камня шансы
    среднего, большого и качества 4–5★ ×1,3 (умножение шансов, не прибавление процентов).

Единичные бонусы **входят в общий лимит бонусов** камня (а не добавляются сверху).

## 1.6. Редкость самих бонусов

Внутри пула бонусы тоже делятся по редкости: обычные 70 %, редкие 25 %, очень редкие 5 % (вес категории делится поровну между
её бонусами). Повторный выпадение уже имеющегося обычного бонуса на том же камне менее вероятно (вес ×0,35). Единичные бонусы
не повторяются.

## 1.7. Решения, принятые без согласования с автором ТЗ

Эти значения в техническом задании не были утверждены, их приняли по указанию задачи. Их стоит пересмотреть при балансировке:

| Параметр | Принятое значение |
|---|---|
| Шанс мешочка с камнем | ~5 % на мешочек (шаблон `veryLow`) |
| Формула окна значений | ширина 600‰, сдвиг 200‰ на звезду |
| Распределение бонусов по категориям редкости | см. `StoneBuffPools.cs` (комментарии `[ASSUMED]`) |
| Шаг процентов | 1 п.п. |
| Повтор обычного бонуса | ×0,35 |
| Несколько камней на разных частях брони | суммируются, с потолками |
| Потолки суммы | расход еды/воды/выносливости/прочности ≤ 90 %, снижение урона ≤ 75 %, уклонение ≤ 75 %, патрон ≤ 90 %, крит ≤ 100 % |
| Смерть при нескольких смертельных ударах подряд | удары в течение 1 с после срабатывания «Новой жизни» тоже гасятся |
| Эффективность обмена | покупка дешевле на X %, продажа дороже на X % |
| Цвет камня | случайный яркий (насыщенность 0,70–1,00, яркость 0,85–1,00) |
| Название и подсветка | название белое, звёзды жёлто-оранжевые, строки бонусов слегка оранжевые |

## 1.8. Известные баланс-вопросы

- **Суммирование.** Четыре большие 5★-камня одновременно дают очень высокие значения (например скорость бега +139 %).
  Если это слишком много — ввести жёсткий общий потолок или правило «не больше N камней».
- **Loot Stage** заметен слабо: это небольшое число, +10–20 % от него — доли единицы на ранних днях.
- **Вероятность камня в мешочке (5 %)** выбрана «на глаз»; её удобно менять в `Config/loot.xml`.

---

# ЧАСТЬ 2. ТЕХНИЧЕСКОЕ ОПИСАНИЕ

## 2.0. Как пользоваться документом

- Код разделён на три слоя. Меняйте только нужный:
  1. **Генерация** (`Source/Generation`) — чистая логика, не зависит от игры, тестируется вне игры.
  2. **Эффекты** (`Source/Runtime`, `Source/Patches/CombatPatches.cs`, `Config/buffs.xml`) — применение бонусов к игроку.
  3. **Интерфейс и лут** (`Source/Patches/VisualPatches.cs`, `LootPatches.cs`, `Config/*.xml`, иконки) — как камень выглядит и как попадает к игроку.
- **Всё обращение к игре идёт по именам через рефлексию** (`Refl`, `G`). Прямые ссылки на типы игры — только на
  `IModApi`, `Mod`, `ConsoleCmdAbstract`, `CommandSenderInfo`, `ItemValue`, `ItemStack`, `ItemClass` и Harmony. Если игра обновится и
  метод переименуется, обычно ломается один эффект, а не весь мод; причину ищите по строкам `ВНИМАНИЕ`/`ОШИБКА` в логе.
- Каждый хук ставится отдельно (`Hooks.Install`); итог выводится строкой `Хуки: tick=True, loot=True, …`.
  `False` = эффект отключён, остальное работает.

## 2.1. Структура папки мода

```
PowerStones/                          (кладётся в <игра>\Mods\)
  ModInfo.xml                         имя, версия
  PowerStones.dll                     результат сборки (создаётся dotnet build)
  README.md                           краткая инструкция
  Config/
    item_modifiers.xml                3 предмета: powerStoneSmall/Medium/Large (attachment для брони)
    buffs.xml                         СГЕНЕРИРОВАН Tools/gen_buffs.py: бафф статов + дебаф «Новой жизни»
    loot.xml                          заготовка камня в мешочках зомби (xpath append)
    Localization.csv                  названия/описания предметов и баффов
  UIAtlases/ItemIconAtlas/
    powerStoneSmall.png  powerStoneMedium.png  powerStoneLarge.png   белые спрайты 256×256 (цвет даёт тинт)
    powerStoneUnknown.png             «?» для неизученной заготовки
  Source/
    PowerStones.csproj
    Generation/   StoneConfig, StoneTypes, StoneBuffPools, StoneRoller, StoneMetadata, StoneText, StoneItemFactory
    Runtime/      Core (PsLog, Refl, G), Totals (StatChannels, StoneTotals), Armor, Runtime (+NewLife, PlaceholderSweep)
    Patches/      Hooks (PowerStonesMod, Hooks), LootPatches, CombatPatches, VisualPatches
    Commands/     PsCommand, Commands
  Tools/
    gen_buffs.py                      генератор Config/buffs.xml
    Tests/GameStubs.cs, Harness.cs    заглушки API игры и прогон логики вне игры
  Logs/powerstones.log                создаётся при запуске игры
```

## 2.2. Сборка DLL

Требуется .NET SDK 6+ (проект `net48`, `LangVersion 7.3`) и интернет при первой сборке (пакет
`Microsoft.NETFramework.ReferenceAssemblies`).

```
cd "D:\Steam\steamapps\common\7 Days To Die\Mods\PowerStones"
dotnet build Source -c Release -p:GameDir="D:\Steam\steamapps\common\7 Days To Die"
```

- Результат `PowerStones.dll` пишется в **корень мода** (`OutputPath=..\`), рядом с `ModInfo.xml`.
- Ссылки (`Source/PowerStones.csproj`): `Assembly-CSharp.dll`, `UnityEngine.dll`, `UnityEngine.CoreModule.dll` из
  `<игра>\7DaysToDie_Data\Managed\` и `0Harmony.dll` из `<игра>\Mods\0_TFP_Harmony\`. Второй Harmony не подключать.
- Выделенный сервер: добавить `-p:Managed="<сервер>\7DaysToDieServer_Data\Managed"`.
- Закрывайте игру перед сборкой (DLL может быть занята).
- Ограничения языка: **C# 7.3** (без `is not`, switch-выражений, `default` literal, `?? throw`, кортежей `(a, b)`).
- Предупреждения `CS0162` (недостижимый код) безвредны: константа `MirrorStarsToQuality = false`.
- Запуск игры только **без EAC** (в логе лаунчера должно быть `-noeac`).

### Проверка вне игры (без Assembly-CSharp)

В контейнере/на машине без игры можно скомпилировать и прогнать логику на заглушках:

```
mcs -nowarn:0162,0168,0219,0414,0649 -langversion:7 -out:ps_test.exe $(find Source -name '*.cs') Tools/Tests/*.cs
mono ps_test.exe          # должно закончиться строкой ALL PASS
```

`Tools/Tests/Harness.cs` проверяет: суммы весов, размеры пулов (10/11/13), частоты размеров и звёзд на 1 000 000 роллов,
число бафов по таблице, диапазоны значений, недоступность максимума при <3★, цвет, round-trip metadata, режим Коллекционера,
правило «medium 5★ не сильнее large 1★», суммирование и потолки `StoneTotals`. **Заглушки `GameStubs.cs` отражают
сигнатуры, подтверждённые в игре** (например методы `ConsoleCmdAbstract` — `public`). Если правите заглушки, сверяйтесь с реальной игрой.

## 2.3. Установка и запуск

1. Папка `PowerStones` → `<игра>\Mods\`. Нужен ванильный `0_TFP_Harmony`.
2. Запуск без EAC. В консоли (F1) ищем строку: `PowerStones 0.4.1 загружен. Хуки: tick=True, loot=True, bagdrop=True, damage=True, kill=True, ammo=True, tint=True, name=True, desc=False, ui=True, actions=True`.
   `desc=False` нормально (описание подставляется через UI-привязки).
3. Любая красная ошибка XML при старте — смотреть раздел 2.10 (имена `passive_effect`).

## 2.4. Генерация камня (слой 1)

### 2.4.1. Файлы и ответственность

| Файл | Класс | Что делает |
|---|---|---|
| `StoneConfig.cs` | `StoneConfig` | **Все числовые константы баланса** (веса размеров/звёзд, таблица числа бафов, окно значений, цвет, множители Коллекционера, имена предметов). Метод `SelfCheck(out string)` проверяет согласованность; `LoPermille/HiPermille(stars)` — границы окна; `ItemNameFor(StoneSize)`. |
| `StoneTypes.cs` | `StoneSize`, `BuffCategory`, `BuffKind`, `BuffDef`, `StoneBuff`, `StoneRgb`, `StoneRoll` | Структуры данных (см. 2.4.2). |
| `StoneBuffPools.cs` | `StoneBuffPools` | Описание всех бафов: списки `ForSize(size)`, `TryGet(id, out def)`, `All`. Хелперы `S/M/L/F` регистрируют бафы малого/среднего/большого/единичного. |
| `StoneRoller.cs` | `StoneRoller`, `StoneRng` | Алгоритм ролла. Принимает `Random` (null = потоко-безопасный `StoneRng.Shared`). |
| `StoneMetadata.cs` | `ItemMeta`, `StoneMetadata` | Запись/чтение ролла в metadata предмета (`ItemValue`). Кэш `ConditionalWeakTable<ItemValue, StoneRoll>` для горячего пути UI. |
| `StoneText.cs` | `StoneText` | Русские подписи бафов, форматирование значений, названия, **цветные варианты** для UI. |
| `StoneItemFactory.cs` | `StoneItemFactory` | Создание готового `ItemStack`: `CreateRandom(bool collector)`, `Create(size)`, `Create(size, stars)`, `CreateStack(StoneRoll)`, `TryGetTint`, `GetDisplayName`. |

### 2.4.2. Структуры

- `BuffDef` (неизменяемое описание бафа): `Id` (ASCII-идентификатор, пишется в metadata, **не менять у существующих бафов**),
  `EffectKey` (общий ключ эффекта для слоя эффектов; у `small_head_damage` и `large_head_damage` он одинаковый `head_damage`),
  `Pool` (в каком размере доступен), `Category` (Ordinary/Rare/VeryRare), `Kind` (Percent / HpPerSecond / Fixed),
  `Sign` (+1 бонус, −1 снижение), `MinMag/MaxMag` (границы модуля в единицах Raw), `Step`, `Scale`
  (`Value = Raw / Scale`), `IsSingle` (Fixed), `ValueCount`, `ToValue(raw)`.
- `StoneBuff` (бафф на конкретном камне): `Id`, `Raw` (целое со знаком, для процентов = п.п., для регена = десятые HP/с),
  свойства `Def`, `Value`.
- `StoneRoll`: `Size`, `Stars` (1..5), `Color` (`StoneRgb`), `Buffs` (`List<StoneBuff>`).
- `StoneRgb`: `R,G,B`, `ToHex()` («RRGGBB»), `TryParseHex`.

### 2.4.3. Алгоритм `StoneRoller.Roll(rng, size, stars, collector)`

1. `RollSize(rng, collector)` — веса 625/250/125 из 1000. При `collector`: medium и large × 1.3, small получает остаток.
2. `RollStars(rng, collector)` — веса `{678, 288, 15, 10, 9}`. При `collector`: веса звёзд ≥ `CollectorMinStars` (4) × 1.3, остальные сжимаются, сумма 1000.
3. `BuffCount(size, stars)` — по `StoneConfig.BuffCountTable[size][stars-1]`.
4. `RollBuffs(rng, size, stars)` — выбор без возврата по весам: базовый вес = вес категории / число бафов категории в пуле;
   если неединичный баф уже выпал — вес × `RepeatWeightFactor` (0.35); единичный после выпадения — вес 0. Для каждого выбранного
   `RollValue`.
5. `ValueWindow(def, stars, out lo, out hi)` / `RollValue(rng, def, stars)` — значение равномерно среди дискретных шагов,
   попадающих в окно звёзд; знак задаёт `def.Sign`. Единичные бафы: `Raw = 1`.
6. `RollColor(rng)` — HSV: H ∈ [0,360), S ∈ [0.70, 1.00], V ∈ [0.85, 1.00] → `HsvToRgb`.

### 2.4.4. Таблица бафов (реальные значения из кода)

Диапазоны — модуль в п.п. (если не указано иное).

| Id | EffectKey | Категория | Диапазон |
|---|---|---|---|
| small_resource_yield | resource_yield | V | +5…10 |
| small_block_damage | block_damage | O | +5…10 |
| small_head_damage | head_damage | R | +5…10 |
| small_food_drain | food_drain | O | −5…10 |
| small_water_drain | water_drain | O | −5…10 |
| small_stamina_drain | stamina_drain | O | −5…10 |
| small_tool_durability_drain | tool_durability_drain | R | −5…10 |
| small_reload_speed | reload_speed | V | +5…10 |
| small_melee_damage | melee_damage | O | +5…10 |
| small_ranged_damage | ranged_damage | R | +5…10 |
| medium_damage | damage | O | +10…20 |
| medium_move_speed | move_speed | O | +10…15 |
| medium_max_health | max_health | R | +10…20 |
| medium_damage_taken | damage_taken | R | −5…15 |
| medium_stamina_drain | stamina_drain | O | −10…15 |
| medium_block_damage | block_damage | O | +10…20 |
| medium_resource_yield | resource_yield | O | +10…25 |
| medium_head_damage | head_damage | R | +15…30 |
| medium_experience | experience | V | +5…10 |
| medium_trade_efficiency | trade_efficiency | R | +5…10 |
| medium_health_regen | health_regen | V | 0,2…1,0 HP/с, шаг 0,1 (Raw = десятые) |
| large_max_health | max_health | O | +20…40 |
| large_run_speed | run_speed | O | +15…30 |
| large_food_water_drain | food_water_drain | O | −10…30 |
| large_head_damage | head_damage | O | +30…60 |
| large_trade_efficiency | trade_efficiency | O | +10…30 |
| large_loot_stage | loot_stage | O | +10…20 |
| large_experience | experience | O | +10…30 |
| large_ammo_save_chance | ammo_save_chance | R | 5…20 % |
| large_dodge_chance | dodge_chance | R | 5…15 % |
| large_crit_chance | crit_chance | R | 10…20 % |
| large_extra_skill_point | extra_skill_point | V | единичный |
| large_new_life | new_life | V | единичный |
| large_stone_collector | stone_collector | V | единичный |

(O = Ordinary, R = Rare, V = VeryRare.)

## 2.5. Хранение камня: metadata

Ролл записывается **в `ItemValue.Metadata`** экземпляра сразу при создании (`StoneMetadata.Write`), поэтому
переживает сейв, перезаход, перенос в слот брони и сеть. Доступ — через рефлексию (`ItemMeta.SetInt/SetString/Get/GetInt/GetString`),
т.к. сигнатуры `SetMetadata/GetMetadata/HasMetadata` не публиковались.

| Ключ | Тип | Значение |
|---|---|---|
| `ps_ver` | Integer | версия формата (`StoneConfig.MetadataVersion` = 1); **наличие ключа = «это изученный камень»** |
| `ps_size` | Integer | 0 small, 1 medium, 2 large |
| `ps_stars` | Integer | 1..5 |
| `ps_color` | String | `RRGGBB` |
| `ps_count` | Integer | число бафов (проверка целостности) |
| `ps_buffs` | String | `id=value;id=value`, значение: для процентов — целое со знаком, для регена — `0.6` (HP/с), для единичных `1` |
| `ps_uid` | String | уникальный id экземпляра (нужен `stonetest verify`) |

Чтение: `StoneMetadata.TryRead(ItemValue, out StoneRoll)` — с кэшем; неизвестные `buffId` пропускаются с предупреждением
(поэтому **переименование Id ломает уже выданные камни**).
Служебные: `IsStone(iv)`, `Snapshot(iv)` (строка всех ключей), `SerializeBuffs/DeserializeBuffs`.

**Заготовка** (placeholder) — предмет `powerStoneSmall/Medium/Large` **без** `ps_ver`. Определяется `StoneState.IsStoneBase(iv)`
(по `ItemValue.type` базовых предметов) в сочетании с `!StoneMetadata.IsStone(iv)`.

Запасной носитель: если базовые предметы не загрузились, metadata пишется на `modArmorPlatingBasic` (`StoneConfig.TestCarrier`).

## 2.6. Эффекты (слой 2)

### 2.6.1. Общая схема

```
надетая броня ──Armor.Scan──► камни (StoneRoll) ──StoneTotals.From──► суммы
        │                                                │
        │                                  ┌─────────────┴──────────────┐
        │                         каналы XML-статов              чисто кодовые эффекты
        │                       (CVar по битам + бафф)     (флаги/проценты в StoneTotals)
        ▼                                  │                             │
  поломка брони → Armor.Eject     buffPowerStoneStats          Harmony-патчи читают Runtime.Local
```

### 2.6.2. Тик (`Runtime.Tick`)

Вызывается постфиксом `GameManager.Update` (`Hooks.TickPostfix`), реально выполняется раз в **0,5 с** реального времени
(`Runtime.TickInterval`, `Stopwatch`). Порядок:

1. `G.PrimaryPlayer()`; смена объекта игрока → `ResetSession()` (кэши, уровень; **таймер КД «Новой жизни» не сбрасывается**).
2. Игрок мёртв → пропуск.
3. `Armor.Scan(player)` → список `EquippedStone`; для камней в сломанной броне `Armor.Eject`.
4. `StoneTotals.From(rolls)` → `Runtime.Local` (читают патчи).
5. `SyncStats` — запись CVar и добавление/снятие баффа `buffPowerStoneStats`.
6. `PlaceholderSweep.Run` — «изучение» заготовок в рюкзаке/на поясе.
7. `TrackLevel` — +1 очко навыка за уровень.
8. `NewLife.Housekeeping` — снятие дебафа ровно через 200 с реального времени.

### 2.6.3. Каналы XML-статов: CVar по битам

`StatChannels.All` (19 каналов, порядок значим): `resource_yield, block_damage, head_damage, food_drain, water_drain,
stamina_drain, tool_wear, reload_speed, melee_damage, ranged_damage, damage, move_speed, run_speed, max_health, damage_taken,
experience, trade, health_regen, loot_stage`.

Суммарное значение канала (целое 0…255) раскладывается на 8 бит; каждый бит — CVar `$ps_<канал>_<1|2|4|8|16|32|64|128>` = 0 или 1
(`StatChannels.CVar(channel, bit)`). В `Config/buffs.xml` на каждый бит стоит `passive_effect` с
`<requirement name="CVarCompare" cvar="…" operation="GT" value="0"/>`; значение эффекта = `unit × 2^bit` со знаком канала.
Так можно получить любую величину, не используя `value="@$…"` в `passive_effect`.

Запись CVar — только при изменении (`WriteCVar`, кэш `cvarCache`; первый раз за сессию значение сверяется с сейвом игрока).
Бафф `buffPowerStoneStats` добавляется, когда есть хоть один камень, и снимается, когда камней нет (`Buffs.AddBuff/RemoveBuff/HasBuff`).

Соответствие `EffectKey` → канал (`StoneTotals.Add`): `tool_durability_drain → tool_wear`, `trade_efficiency → trade`,
`food_water_drain → food_drain + water_drain`, остальные совпадают по имени. Модули суммируются по всем камням, затем
`Clamp`: каналы ≤ 255 (food/water/stamina/tool_wear ≤ 90, damage_taken ≤ 75), `AmmoSave ≤ 90`, `Dodge ≤ 75`, `Crit ≤ 100`.

### 2.6.4. Соответствие каналов и `passive_effect` (`Tools/gen_buffs.py`, таблица `CH`)

| Канал | passive_effect | Операция | Знак | Теги / единица |
|---|---|---|---|---|
| resource_yield | HarvestCount | perc_add | + | `allHarvest`, 0,01 |
| block_damage | BlockDamage | perc_add | + | 0,01 |
| head_damage | HeadshotDamageModifier | perc_add | + | 0,01 |
| food_drain | FoodChangeOT | perc_add | − | 0,01 |
| water_drain | WaterChangeOT | perc_add | − | 0,01 |
| stamina_drain | StaminaChangeOT | perc_add | − | 0,01 |
| tool_wear | DegradationPerUse | perc_add | − | 0,01 |
| reload_speed | ReloadSpeedMultiplier | perc_add | + | 0,01 |
| melee_damage | EntityDamage | perc_add | + | `melee` |
| ranged_damage | EntityDamage | perc_add | + | `ranged` |
| damage | EntityDamage | perc_add | + | 0,01 |
| move_speed | WalkSpeed, RunSpeed, CrouchSpeed | perc_add | + | 0,01 |
| run_speed | RunSpeed | perc_add | + | 0,01 |
| max_health | HealthMax | perc_add | + | 0,01 |
| damage_taken | GeneralDamageResist | base_add | + | 1,0 (очки сопротивления = %) |
| experience | PlayerExpGain | perc_add | + | 0,01 |
| trade | BarteringBuying (−), BarteringSelling (+) | perc_add | ± | 0,01 |
| health_regen | HealthChangeOT | base_add | + | 0,1 (HP/с) |
| loot_stage | LootStage | perc_add | + | 0,01 |

Все эти имена **подтверждены поиском по `Data\Config\*.xml` игры**. Загрузчик XML падает на **первом** неизвестном имени
(`Requested value 'X' was not found`), поэтому новые имена проверяйте командой:

```powershell
$cfg = "D:\Steam\steamapps\common\7 Days To Die\Data\Config"
Select-String -Path "$cfg\*.xml" -Pattern 'name="ИмяЭффекта"' | Measure-Object
```

### 2.6.5. Эффекты только кодом

Хранятся в `StoneTotals` (`AmmoSave`, `Dodge`, `Crit` в %, флаги `ExtraSkillPoint`, `NewLife`, `Collector`), реализуются Harmony-патчами (раздел 2.7).

- **Шанс не потратить патрон** — `AmmoPatch.Prefix`: на расходе боезапаса, не привязан к типам патронов; бросок, при успехе метод пропускается.
- **Уклонение** — `DamagePatch.Handle`: жертва — локальный игрок, бросок `Dodge`; успех = урон отменён (`__result = 0; return false`; для void-варианта `strength = 0`).
- **Крит** — там же: атакующий — игрок (локальный или удалённый, итоги брони считаются по его экипировке), бросок `Crit`, `strength × 2`.
- **+1 очко навыка** — `Runtime.TrackLevel`: сравнивает `Progression.Level` между тиками; начисляет только за уровни, взятые, пока камень был надет на предыдущем тике; пишет `Progression.SkillPoints`.
- **Новая жизнь** — `NewLife.TryActivate(player)` из `KillPatch.Prefix` (запасной путь — `DamagePatch`, если `Kill` не запатчен). Устанавливает здоровье `35 % × max`, добавляет дебаф `buffPowerStoneNewLifeCD` (200 с), проигрывает звук (первый реально существующий из `NewLife.SoundCandidates`), включает «окно милости» 1 с (`GraceSeconds`) для одновременных ударов. Кулдаун — `Stopwatch` (`readyAt`) плюс сам дебаф (он сохраняется в сейве и блокирует эффект после перезапуска игры).
- **Коллекционер** — два места: `BagDropPatch` (`lootDropProb × 1.25`, если «убийца» — игрок со флагом) и `StoneRoller.Roll(collector: true)` (множители ×1.3). Флаг определяется через `Hooks.TotalsFor(player)`.
  «Убийца»: поле `entityThatKilledMe`/`lastAttacker` или запасной трекер `Hooks.RecordAttacker` (последний игрок, ударивший жертву).

### 2.6.6. Поломка брони

`Armor.IsBroken(armor)`: `MaxUseTimes > 0 && (UseTimes|useTimes) >= MaxUseTimes`. Сломанная броня не даёт эффектов; камень из неё
возвращается через `Armor.Eject` → `SetMod` (метод `ItemValue.SetModification`) → `Equipment.NotifyChanged` → `GiveToPlayer`
(`bag.AddItem`, затем `inventory.AddItem`, иначе `DropAtFeet` через `GameManager.ItemDropServer`). **Этот путь в игре ещё не проверен.**

## 2.7. Harmony-патчи (`Source/Patches`)

Установка: `Hooks.Install()` (вызывается из `PowerStonesMod.InitMod`). Общие помощники: `Hooks.Patch(method, holder, prefix, postfix)`,
`Hooks.Declared(typeName, names…)` (методы, объявленные именно в этом типе), `Hooks.Chance(percent)`, `Hooks.TotalsFor(player)`.

| Ключ | Цель | Тип патча | Назначение |
|---|---|---|---|
| tick | `GameManager.Update()` | postfix | `Runtime.Tick` |
| loot | `LootManager.LootContainerOpened` (все перегрузки; в этой версии `(TEFeatureStorage, int, FastTags)`) | prefix + postfix | замена заготовки в открываемом контейнере; **для мешочков зомби не срабатывает** (запасной путь — `PlaceholderSweep`) |
| bagdrop | `EntityAlive.dropItemOnDeath` | prefix + postfix | временно подменяет поле `lootDropProb` (stonebag → 1; Коллекционер → ×1.25), затем восстанавливает |
| damage | `DamageEntity` в `EntityAlive/EntityPlayer/EntityPlayerLocal` | prefix | уклонение, крит, запись «кто бил». Защита от двойной обработки вложенных override'ов: ключ «жертва + объект DamageSource + номер кадра». Индексы аргументов ищутся по имени/типу при установке |
| kill | `Kill(DamageResponse)` во тех же типах | prefix | «Новая жизнь» |
| ammo | `ConsumeAmmo` в `ItemActionRanged` и наследниках | prefix | шанс не потратить патрон (тоже с защитой от двойного броска за кадр) |
| tint | `ItemClass.GetIconTint(ItemValue)` | postfix | цвет иконки из `ps_color` |
| name | строковые методы с «ItemName» и параметром `ItemValue/ItemStack` (найдено: `XUiC_ItemStackSlot.itemName`) | postfix | название со звёздами (обычный текст) |
| desc | то же для «ItemDescription» | postfix | в текущей версии игры не найдено (`False`) |
| ui | `GetBindingValueInternal(ref string, string)` в `XUiC_ItemActionEntry`, `XUiC_ItemInfoWindow`, `XUiC_ItemStack`, `XUiC_LootWindow`, `XUiC_Recipe*`, `XUiC_ToolTip` | postfix | **главная точка UI**: подмена привязок `itemname`, `itemdescription`/`description`/`itemdesc`, `tooltip`, `itemicon` |

### 2.7.1. Привязки UI (`VisualPatch.BindingPostfix`)

Параметры постфикса **позиционные** (`ref string __0, string __1`): имена параметров игры не важны. Логика:
1. Булевы привязки не трогать (имена с `has/is/show/can`, окончания `visible/enabled`, значения `true/false`) — **иначе UI выдаёт тысячи
   красных ошибок «Can not parse input» и скрывает панель описания** (был реальный баг).
2. Тип нужной привязки определяется по точному имени. Предмет берётся из полей контроллера **по типу поля** (`ItemStack`/`ItemValue`),
   кэш `itemFields`.
3. Изученный камень: `itemname` → цветное название; `itemdescription` → исходный текст + строки бонусов; `tooltip` → название + бонусы; иконка не меняется.
4. Заготовка (без metadata): `itemicon` → `powerStoneUnknown`; название «Неизвестный камень»; описание «Положите в рюкзак, чтобы изучить его свойства.».

**Производительность:** этот метод вызывается для каждой привязки каждой ячейки каждый кадр. Ранний выход по имени, кэши методов и
полей в `Refl`, кэш ролла — обязательны (без них при открытии мешочка были сильные лаги).

### 2.7.2. Цвета текста

Разметка `[RRGGBB]текст[-]`. Константы в `StoneText`: `ColorName="FFFFFF"` (название), `ColorStars="FFB000"` (звёзды), `ColorBuff="E8A04C"`
(строки бонусов). `DisplayNameColored(roll)`: белое название, жёлто-оранжевые звёзды, белые скобки (закрывающие `[-]` парные).
В консоль и лог идёт текст **без** кодов цвета (`DisplayName`).

## 2.8. Лут и изучение камня

- `Config/loot.xml`: один `append` в группы `groupZpackReg, Nurse, Lab, Utility, Soldier, Thug, Strong, Boss, Plague`
  (условие `or` — несуществующие имена просто не совпадают, без ошибок) добавляет `<item name="powerStoneSmall" count="1" loot_prob_template="veryLow"/>` — шанс камня на мешочек.
- Заготовка попадает в мешочек. Если хук `LootContainerOpened` срабатывает, `LootPatch.Fill` заменяет её готовым камнем (`StoneItemFactory.CreateRandom(collector)`).
  В этой версии он для мешочков не срабатывает, поэтому основной путь — **`PlaceholderSweep.Run`**: раз в тик проходит `PerformActionOnSlots` по `bag` и `inventory`, и каждой заготовке записывает
  `ItemStack.itemValue` = свежий камень, затем вызывает `onBackpackChanged` / `CallOnToolbeltChangedInternal`.
- Игровой режим отладки `stonebag`: `StoneState.BagForced` (привязан к текущему объекту мира, не сохраняется) принудительно ставит `lootDropProb = 1` у зомби и добавляет камень при первом открытии.

## 2.9. Консольные команды (F1) и лог

Команды — подклассы `PsCommand : ConsoleCmdAbstract` (`getCommands/getDescription/getHelp` — **public override**; `Execute` ловит исключения и пишет в консоль).
`PsCommand.Out(msg)` пишет строку и в консоль игры (`SdtdConsole.Output`), и в лог мода. Рассчитаны на одиночную игру и хост.

| Команда | Класс | Назначение |
|---|---|---|
| `stonebag [on\|off\|spawn]` | `ConsoleCmdStoneBag` | 100 % мешочек с камнем у убитых зомби; `spawn` создаёт мешочек рядом (`EntityLootContainerRegular`) |
| `stonegive N [small\|medium\|large] [1-5]` | `ConsoleCmdStoneGive` | выдать N камней (1–100); при полном инвентаре или удалённом клиенте — под ноги |
| `stonestats [N] [collector]` | `ConsoleCmdStoneStats` | N сухих роллов (по умолчанию 1000, до 100 000): таблица размер×звёзды, нормировка на 1000, проверка таблицы числа бафов; `collector` — режим Коллекционера |
| `stoneinfo` | `ConsoleCmdStoneInfo` | камень в руках, иначе все камни на поясе/в рюкзаке/в броне со списками бонусов; пишет «НЕ роллованных заготовок» |
| `stonefx` | `ConsoleCmdStoneFx` | хуки, текущие суммы эффектов, каждый надетый камень, дамп экипировки (слоты, моды), собранные из битов CVar, наличие баффа и дебафа КД, остаток КД, счётчики срабатываний |
| `stonedebug on\|off` | `ConsoleCmdStoneDebug` | подробный лог (`PsLog.Debug`) |
| `stonetest` / `stonetest verify` | `ConsoleCmdStoneTest` | выдать камень, сверить metadata; после перезахода `verify` по `ps_uid` (файл `Logs\stonetest_expected.txt`) |
| `stonescan <текст> [часть типа]` | `ConsoleCmdStoneScan` | найти методы в `Assembly-CSharp` по подстроке имени (до 80), ConsoleCmd-классы пропускаются |
| `stonetype <Тип>` | `ConsoleCmdStoneType` | поля/свойства/методы типа игры (для сверки API: `Bag`, `Equipment`, `ItemValue`, …) |

### Лог

- Файл: `<мод>\Logs\powerstones.log` (дописывается). Те же строки с префиксом `[PowerStones]` идут в консоль и лог игры
  (`C:\Users\<имя>\AppData\Roaming\7DaysToDie\logs\output_log_client__*.txt`).
- `PsLog.Info/Warn/Error/Trace`; `Trace` пишет только при `stonedebug on`; `WarnOnce(key, msg)` — одно сообщение на ключ за сессию.
- Ключевые строки: `Хуки: …`, `лут-патч: …`, `UI-патч (…): Тип.Метод`, `заготовка в bag превращена в камень: …`, `«Новая жизнь»: смерть предотвращена, HP a/b, КД 200 с`,
  `DEBUG уклонение (N%): урон X отменён`, `DEBUG крит (N%): X -> 2X`, `уровень A → B: +N очко навыка (камень)`, `броня сломана: камень … возвращён игроку`.
- При включённом `stonedebug` дополнительно пишется по одной строке на каждое уникальное имя привязки UI (`привязка: Контроллер 'имя'`) — это способ узнавать имена привязок игры.

## 2.10. Вспомогательный слой (`Source/Runtime/Core.cs`)

- `PsLog` — логгер (см. выше).
- `Refl` — безопасная рефлексия с кэшами: `TypeByName`, `TryGet/Get/GetFirst`, `TrySet`, `TryCall/Call/CallBool` (поддерживает необязательные параметры и числовые преобразования),
  `ToInt/ToFloat`, `IsA(obj, typeName)`, `Coerce`. Кэшируются списки методов по `Тип.имя` и поля/свойства по `Тип#имя`.
- `G` — доступ к игре: `GameManager()`, `World()`, `PrimaryPlayer()`, `Entity(id)`, `EntityId`, `Position`, `IsPlayer/IsLocalPlayer/IsZombie/IsDead`.
- `Armor` — `EquipmentSlots` (стратегия `GetSlotItem x13`), `ModsOf/SetMod` (через `ModificationCount`/`GetModification(i)`/`SetModification`),
  `IsBroken`, `Scan`, `TotalsOf`, `Eject`, `GiveToPlayer`, `DropAtFeet`, `Dump` (для `stonefx`).

## 2.11. Факты об API игры, подтверждённые в этой версии

(Подтверждено выводом `stonetype`/`stonescan` и работой в игре.)

- `ConsoleCmdAbstract.getCommands/getDescription/getHelp` — **public**, а не protected.
- `ItemValue`: моды в **поле `modifications`** (`ItemValue[]`), свойств `Modifications` нет; есть `ModificationCount`, `GetModification(int)`, `SetModification(int, ItemValue)`, `cosmeticMods`, `Metadata` (Dictionary), `useTimes` (поле), `MaxUseTimes`, `Quality`, статический `None`.
- `Equipment`: `GetSlotCount()`, `GetSlotItem(int)`, `NotifyChanged()`; 13 слотов.
- `Bag` и `Inventory`: `PerformActionOnSlots(Action<ItemStack>)`, `AddItem(ItemStack)`, `SlotCount`, `onBackpackChanged()` (Bag), `CallOnToolbeltChangedInternal()` (Inventory); у них **нет** `GetSlots`/полей `ItemStack[]`.
- `LootManager.LootContainerOpened(TEFeatureStorage, int, FastTags)` — единственная перегрузка; для мешочков зомби не вызывается.
- UI: `XUiC_ItemStack` привязки `itemicon, tooltip, isfavorite, itemcount, …`; окно предмета содержит логическую привязку описания, которую **нельзя** перезаписывать текстом.
- `ItemValue.Write` принимает `PooledBinaryWriter`, поэтому «SKIP сериализация» в `stonetest` ожидаемо.
- Разметка цвета `[RRGGBB]…[-]` в UI поддерживается.

## 2.12. Как внести типовые изменения

**Поменять шанс выпадения камня из мешочка.** `Config/loot.xml`: `loot_prob_template` (`veryLow` и т.д.) или `prob="…"`. Перезапуск игры.

**Поменять баланс (веса размеров/звёзд, число бафов, окно значений, цвет).** `Source/Generation/StoneConfig.cs`. Соблюдайте
`SelfCheck` (суммы весов = 1000, 5 весов звёзд, максимум диапазона достижим с `MaxReachedAtStars`). После правки — сборка DLL, `stonestats 100000`
и тест `Harness`.

**Изменить диапазон существующего бафа.** `StoneBuffPools.cs`, строка бафа (аргументы `min, max`). Id не трогать. Старые камни сохранят прежние значения.

**Добавить новый неединичный баф на существующий канал.** (1) строка `S/M/L(...)` в `StoneBuffPools.cs` с новым **уникальным Id** и существующим `EffectKey`;
(2) подпись в `StoneText.labels` (если `EffectKey` новый); (3) проверить размер пула в `Harness.cs` (ожидается 10/11/13). Перезапуск не требует XML.

**Добавить новый канал статов через XML.**
1. `StatChannels.All` (`Totals.cs`) — добавить имя в **конец** списка.
2. `StoneTotals.Add` — маппинг `EffectKey → канал` (если не совпадает по имени) и при необходимости `Cap`.
3. `Tools/gen_buffs.py` — строка в `CH` (имя `passive_effect` **проверить по Data\Config**), затем `python3 Tools/gen_buffs.py` (перезапишет `Config/buffs.xml`).
4. Подпись в `StoneText.labels`, сам баф в `StoneBuffPools`.

**Добавить эффект, реализуемый только кодом.** Флаг/процент в `StoneTotals` (+ `Add`, `SameAs`, `ToString`, `Clamp`), баф в пуле, патч в `CombatPatches.cs` (прочитать `Runtime.Local`),
запись в `Hooks.Install` (`Register`) и, если нужно, счётчик в `stonefx`.

**Изменить внешний вид текста.** Цвета — константы в `StoneText` (`ColorName/ColorStars/ColorBuff`); формат названия — `StoneText.DisplayName/DisplayNameColored`;
подписи бафов — `StoneText.labels`; названия/описания предметов — `Config/Localization.csv`.

**Заменить иконки.** PNG с теми же именами в `UIAtlases/ItemIconAtlas/` (белые или светло-серые, с прозрачностью; цвет даёт тинт). Имя иконки заготовки — `StoneText.UnknownIcon`.

**Поменять «Новую жизнь».** Константы `NewLife.HealthFraction`, `CooldownSeconds`, `GraceSeconds`, список звуков `SoundCandidates` (`Runtime.cs`); длительность дебафа продублирована в `buffs.xml` (генерируется из `gen_buffs.py`, строка `<duration value="200"/>`).

**Поменять множители Коллекционера.** `StoneConfig.CollectorBagDropMult`, `CollectorRollMult`, `CollectorMinStars`.

**Отладка после правки.** Сборка → запуск → строка `Хуки:` → `stonegive 6 large` → `stoneinfo` → надеть → `stonefx` → `stonedebug on` для подробностей.

## 2.13. Ловушки (то, на чём уже спотыкались)

1. **Неверное имя `passive_effect` в `buffs.xml`** останавливает загрузку всего файла (все статы камней не работают). Сначала проверяйте имя по `Data\Config`. Не писать `LootGamestage` — правильно `LootStage`.
2. **`Modifications` не существует.** Использовать `Armor.ModsOf/SetMod`. Прежний код молча не видел камней в броне.
3. **Булевы привязки UI** нельзя заменять текстом (массовые красные ошибки и пропавшая панель описания).
4. **Горячий путь UI:** не добавлять в `BindingPostfix`/getter-патчи тяжёлую логику, рефлексию без кэша, запись в лог.
5. **Переименование/удаление `BuffDef.Id`** делает старые камни «непонятными»: неизвестные Id пропускаются с предупреждением.
6. **Порядок и имена `StatChannels.All`** должны совпадать с `gen_buffs.py`; после изменения — перегенерировать `buffs.xml`.
7. **Вложенные override'ы** `DamageEntity`/`ConsumeAmmo`: без защиты от повторной обработки будут двойные броски шансов.
8. **Права доступа** переопределяемых методов консольных команд — `public`.
9. **C# 7.3.** Современный синтаксис не соберётся.
10. **`LootContainerOpened` для мешочков не срабатывает** — не рассчитывайте на замену заготовки в хуке; рабочий путь — `PlaceholderSweep`.
11. **Пересборка DLL требует закрытой игры.**
12. **`stonebag`** живёт только в текущем мире и не сохраняется.

## 2.14. Что не проверено в игре

- Возврат камня при поломке брони (`Armor.Eject`).
- Фактический рост дропа мешочков и редкости камней при Коллекционере в реальной игре (флаг и `stonestats collector` проверены).
- Заметность Loot Stage, мультиплеер и выделенный сервер.
- `Equipment.NotifyChanged`/`SetSlotItem` как способ обновить UI после извлечения камня.

## 2.15. Подсказка для ИИ-ассистента

Если вам дали этот документ и просят изменить мод:

1. Определите слой правки (генерация / эффекты / UI-лут). Правки генерации безопаснее всего: они проверяются `Harness`.
2. Не придумывайте сигнатуры игры. Если нужна новая точка — добавьте диагностику через `stonescan`/`stonetype` и попросите пользователя прислать вывод.
3. Любое новое имя `passive_effect` — только после проверки по `Data\Config`.
4. После правки: компиляция на заглушках (`mcs … && mono ps_test.exe` → `ALL PASS`), затем **в конце ответа дайте пользователю команду сборки и план теста**
   (какие команды ввести и что должно быть в выводе).
5. Меняя что-либо, обновляйте версию в `Hooks.Version` и `ModInfo.xml`, а по необходимости — этот документ и `README.md`.