# Проверенные выводы (версия 3.50, build 16)

Получено чтением кода и XML. В запущенной игре не проверялось.

## Лут
- Мешки (`EntityLootContainer`, например `EntityLootContainerRegular`, модель `zpackPrefab`) заполняет `LootManager.LootBagOpened` (вызов из `Entity.OnLockRequestServer`).
- Контейнеры-блоки: `LootManager.LootContainerOpened` (вызовы в `TEFeatureStorage.cs` и `GameManager.cs`).
- Оба метода выходят раньше, если контейнер уже тронут (`Touched`) или не пуст. Harmony `Postfix` всё равно выполнится: нужна своя проверка.
- При разрушении контейнера `GameManager.DropContentOfLootContainerServer` передаёт id игрока `-1`.

## Разбор XML эффектов
| Неизвестное имя | Результат | Файл |
|---|---|---|
| `requirement name` | условие молча отбрасывается | `RequirementBase.cs`, `ParseRequirement` |
| `triggered_effect action` | пропуск, в логе `Unable to find class` | `MinEventActionBase.cs`, `ParseAction` |
| `passive_effect name` | исключение | `PassiveEffect.cs`, `ParsePassiveEffect` |
| `trigger` | исключение | `MinEventActionBase.cs`, `ParseXmlAttribute` |

- `!` перед именем требования инвертирует его.
- Как исключение обрабатывается выше и что станет с остальным файлом, не прослежено.
- В `loot.xml` своя система требований (`class="Progression"` и т. п.), это не `RequirementBase`.

## Сверка XML игры с кодом
Имена `passive_effect`, `trigger`, `action` и `requirement` во всех XML (около 22 тысяч упоминаний) найдены в коде.
Исключение: 12 требований `perkTreasureHunter` в `loot.xml`, это лутовые требования, они корректны.

## Старые md-справочники
19 имён пассивных эффектов (в основном `*Protection`, а также `HealthMaxModifierOT`, `StaminaMaxModifierOT`) и триггер `onOtherDamaged` в этой версии отсутствуют. Не использовать.
