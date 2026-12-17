# Индекс систем и исходников

| Система | Основные файлы | Главные типы | Ответственность |
|---|---|---|---|
| Bootstrap / Harmony | `Source/Patches/Hooks.cs` | `PowerStonesMod`, `Hooks` | Инициализация мода, регистрация хуков, статус и тик |
| Модели и конфигурация | `Source/Generation/StoneTypes.cs`, `StoneConfig.cs` | `StoneSize`, `BuffDef`, `StoneRoll`, `StoneConfig` | Типы данных и константы генерации |
| Пулы бафов | `Source/Generation/StoneBuffPools.cs` | `StoneBuffPools` | Каталог эффектов по размеру, поиск по ID |
| Генерация | `Source/Generation/StoneRoller.cs` | `StoneRng`, `StoneRoller` | Вероятности размера/звёзд, состав ролла, диапазоны, цвет |
| Metadata и предметы | `Source/Generation/StoneMetadata.cs`, `StoneItemFactory.cs`, `StoneText.cs` | `StoneMetadata`, `StoneItemFactory`, `StoneText` | Сохранение ролла, создание ItemValue, tint и текст; категории и цвета бафов для карточки |
| Экипировка | `Source/Runtime/Armor.cs` | `EquippedStone`, `Armor` | Сканирование брони, извлечение и возврат камней |
| Runtime / CVar | `Source/Runtime/Runtime.cs`, `Totals.cs` | `Runtime`, `StudyFeedback`, `NewLife`, `PlaceholderSweep`, `StoneTotals`, `StatChannels` | Тик, агрегирование и передача статов в XML-баффы |
| Игровые отражения и лог | `Source/Runtime/Core.cs` | `PsLog`, `Refl`, `G` | Логирование, reflection, доступ к игровым объектам |
| Лут | `Source/Patches/LootPatches.cs` | `StoneState`, `LootPatch`, `BagDropPatch` | Лут-контейнеры, предметы-заготовки, шансы мешочков |
| Бой | `Source/Patches/CombatPatches.cs` | `DamagePatch`, `KillPatch`, `AmmoPatch` | Патчи боевых механик |
| UI | `Source/Patches/VisualPatches.cs`, `Source/Patches/ActionPatches.cs` | `VisualPatch` (`BindingPostfix`, `LogCard`), `ActionPatch` (`ListPostfix`) | Tint, названия, описание камня текстом (название, ★, бафы), подписи кнопок «Изучить»/«Открыть» |
| Консоль | `Source/Commands/PsCommand.cs`, `Commands.cs` | `PsCommand`, `ConsoleCmd*` | Отладочные/пользовательские команды |
| Конфигурация игры | `Mod/Config/` | XML-объявления | Предметы, модификаторы, баффы, лут, локализация |
| Иконки | `Mod/UIAtlases/ItemIconAtlas/` | PNG | Базовые иконки камней |
| Тесты | `Tools/Tests/`, `Tests/Fixtures/` | `Harness`, `GameStubs` | Проверки чистой логики через заглушки и фикстура |

## Точные методы

Список типов и методов извлекается непосредственно из файлов `Source/`. Для полного контракта, типов аргументов и тел метода используйте исходник: краткие имена методов в этом индексе не являются заменой C# API reference.
