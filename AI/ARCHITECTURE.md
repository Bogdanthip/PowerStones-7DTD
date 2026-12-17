# Архитектура PowerStones (по фактическому дереву исходников)

## 1. Вход и установка Harmony

`Source/Patches/Hooks.cs` содержит `PowerStonesMod : IModApi`. `InitMod()` настраивает путь логирования из папки мода и вызывает `Hooks.Install()`. `Hooks.Install()` выполняет `StoneConfig.SelfCheck()`, создаёт Harmony instance и независимо регистрирует группы `tick`, `loot`, `bagdrop`, `damage`, `kill`, `ammo`, `tint`, `name`, `desc`, `ui`. Неудача одного патча записывается в статус и не должна останавливать установку остальных.

## 2. Игровой тик и эффекты экипировки

`Hooks.PatchTick()` находит `GameManager.Update()` и добавляет `TickPostfix()`. Постфикс вызывает `Runtime.Tick()` с обработкой исключений. `Runtime.Tick()` ограничен интервалом 0,5 секунды реального времени. Он:

1. получает локального игрока и сбрасывает сессионное состояние при смене игрока;
2. сканирует броню через `Armor.Scan()`;
3. извлекает камни из сломанных элементов брони через `Armor.Eject()`;
4. собирает `StoneRoll` и рассчитывает `StoneTotals`;
5. синхронизирует CVar и XML-бафф через `SyncStats()`;
6. вызывает `PlaceholderSweep.Run()` и `StudyFeedback.Tick()`;
7. отслеживает уровень для бонуса очка навыка (`TrackLevel()`);
8. обслуживает таймер `NewLife`.

Текущая реализация `PlaceholderSweep` — старое автоматическое преобразование: ищет предметы-основы без metadata в `bag`/`inventory`, создаёт случайный камень и заменяет `ItemStack.itemValue`. Это важно: не путать этот существующий путь с целевой ручной системой изучения из `PROJECT_CONTEXT.md`.

## 3. Генерация и сохранение свойств камня

Пакет `Source/Generation/` разделяет ответственность:

- `StoneTypes.cs` — модели размеров, категорий, определений/значений бафов, цвета и результата ролла.
- `StoneConfig.cs` — веса размеров/звёзд, количество бафов, редкость, окна значений, яркость цвета и проверки согласованности.
- `StoneBuffPools.cs` — пулы допустимых эффектов по размеру, определения эффектов и индексация по ID.
- `StoneRoller.cs` — выбор размера/звёзд, количества/набора бафов, значений и цвета.
- `StoneMetadata.cs` — сериализация/десериализация результата в `ItemValue.Metadata`.
- `StoneItemFactory.cs` — создание игровых предметов/стеков с rolled metadata, tint и display name.
- `StoneText.cs` — названия, локализуемые подписи и представление бонусов.

Ключи metadata и идентификаторы бафов являются частью совместимости сохранений. Не переименовывайте их в рамках обычного рефакторинга.

## 4. Экипировка и сводные эффекты

`Runtime/Armor.cs` находит модификации на слотах брони, читает готовые камни, рассчитывает итоги и извлекает камень при поломке брони (с возвратом в инвентарь/падением при необходимости — конкретное игровое поведение требует in-game проверки).

`Runtime/Totals.cs` содержит список каналов CVar и агрегирует бонусы из камней, включая применение ограничений. `Runtime/Runtime.cs` обновляет CVar только при изменении значения и поддерживает особые механики `StudyFeedback` и `NewLife`.

`Tools/gen_buffs.py` генерирует `Mod/Config/buffs.xml`: каждый канал переводится в биты CVar, а XML `passive_effect` + `CVarCompare` применяет соответствующие значения. Соответствие `StatChannels.All` ↔ таблица генератора ↔ `buffs.xml` должно сохраняться.

## 5. Harmony-патчи

- `Patches/LootPatches.cs`: `StoneState`, `LootPatch`, `BagDropPatch`. Обрабатывает заготовки в loot container и шанс мешочка при смерти зомби; включает режим `stonebag`.
- `Patches/CombatPatches.cs`: патчи урона/смерти/боеприпасов для специальных бонусов камней.
- `Patches/VisualPatches.cs`: tint и UI-отображение (имя, описание, bindings). У каждого хука отдельный статус. Для изученного камня привязка описания (`itemdescription`/`description`/`itemdesc`) отдаёт `StoneText.DescriptionText` (название, звёзды с пустыми ☆, тёмная линия, строки бафов), а подсказка (`tooltip`) — `StoneText.TooltipText` (звёзды только в названии, без линии). При `stonedebug on` `LogCard` пишет в лог итоговый текст (один раз на уникальный текст).
- `Patches/ActionPatches.cs`: подписи кнопок ванильного действия в списке действий предмета (`ListPostfix`): «Изучить» у `powerStoneUnknown`, «Открыть» у `powerStonePouch` (ключ `powerStoneActionOpenPouch`; ванильный `lblContextActionOpen` по-русски «Открыто» не меняется), а также Scrap-разборка (`Disassembler`).
- `Generation/StoneText.cs`: помимо названий для консоли — категории бафов (`BuffGroup`, `TryGroupOf`), цвета категорий (яркая палитра), короткие подписи (`UiLabel`), значение (`UiValue`), строки `RowName`/`RowValue`, звёзды `StarsRow` (только ★) и `StarsRowFull` (★ и ☆ до пяти, для описания), линия `DividerLine` (длина `DividerLength`), `TooltipText` и `DescriptionText`. Формат `FormatBuff`/`DisplayName` для `stoneinfo` и логов не менялся.
- `Patches/Hooks.cs`: регистрация и общие функции поиска/патчинга, определение последнего игрока-атакующего, получение totals.

## 6. Команды и диагностика

`Commands/PsCommand.cs` — общая база консольных команд: проверка удалённого вызова, поиск локального игрока, выдача камней/вывод информации. `Commands/Commands.cs` — конкретные команды (`stonebag`, `stonegive`, `stonestats`, `stoneinfo`, `stonefx`, `ps_test_study_feedback`, `stonedebug`, `stonetest`, `stonescan`, `stonetype`, `stonecard [line N]` — тест текста описания/подсказки камней, подписей кнопок и длины линии).

## 7. XML и assets

`Mod/Config/` — конфигурационные патчи игры: `items.xml`, `item_modifiers.xml`, `buffs.xml`, `loot.xml`, `recipes.xml`, `Localization.csv`. `Mod/Config/XUi_InGame/windows.xml` — пустая заглушка: прежний XUi-блок карточки описания (`psStoneCard`, привязки `ps_*`) не отрисовывался и оставлял описание пустым, поэтому текст описания теперь выводит `VisualPatch.BindingPostfix`. `Mod/UIAtlases/ItemIconAtlas/` содержит базовые PNG-иконки предметов. `Mod/ModInfo.xml` задаёт идентификатор и версию мода. `Mod/PowerStones.dll` — поставляемая собранная DLL из пользовательского архива; она не пересобиралась в ходе импорта.

## 8. Карта потока

```text
ModManager -> PowerStonesMod.InitMod -> Hooks.Install
                                      |
GameManager.Update -> TickPostfix -> Runtime.Tick
                                      |-> Armor.Scan -> StoneMetadata.TryRead
                                      |-> StoneTotals.From -> SyncStats -> CVar -> buffs.xml
                                      |-> PlaceholderSweep (текущая старая логика)
                                      |-> StudyFeedback / NewLife / TrackLevel

LootManager.LootContainerOpened -> LootPatch -> StoneItemFactory
EntityAlive.dropItemOnDeath -> BagDropPatch
Combat events -> CombatPatches
XUi getters/bindings -> VisualPatch
Console -> PsCommand / Commands
```

Диаграмма показывает высокоуровневые связи; точные сигнатуры и условия патчей следует читать непосредственно в соответствующем исходнике.
