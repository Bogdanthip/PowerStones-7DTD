# Домен BUFFS: Баффы/дебаффы, EntityBuffs

Типов (с вложенными): 9; верхнего уровня: 6; файлов: 6; строк кода ≈ 1332.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **EntityBuffs** (`EntityBuffs.cs:7`, 751 LOC) — Баффы и CVar-ы сущности: AddBuff/RemoveBuff/GetCustomVar/SetCustomVar/AddCustomVar, обновление, синхронизация по сети (префиксы CVar: _ и . не синхронизируются, % синхронизируется принудительно)
- **BuffValue** (`BuffValue.cs:4`, 326 LOC) — Экземпляр бафа на сущности (BuffClass, время, стаки, статус)
- **BuffClass** (`BuffClass.cs:5`, 158 LOC) — Описание бафа из buffs.xml (duration, stack_type, effects, tags, display_*)
- **BuffManager** (`BuffManager.cs:1`, 24 LOC) — Реестр BuffClass по имени (Buffs dict), GetBuff/AddBuff, Cleanup

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BuffClass | class |  | BuffClass.cs:5 | 158 | Описание бафа из buffs.xml (duration, stack_type, effects, tags, display_*) |
| BuffClass.CVarDisplayFormat | enum |  | BuffClass.cs:7 | 11 | enum (8): None, Float, FlooredToInt, RoundedToInt, CeiledToInt, Time… |
| BuffEffectStackTypes | enum |  | BuffEffectStackTypes.cs:1 | 7 | enum (4): Ignore, Duration, Effect, Replace |
| BuffEntityUINotification | class | EntityUINotification | BuffEntityUINotification.cs:3 | 66 | методы: GetColor |
| BuffManager | class |  | BuffManager.cs:1 | 24 | Реестр BuffClass по имени (Buffs dict), GetBuff/AddBuff, Cleanup |
| BuffValue | class |  | BuffValue.cs:4 | 326 | Экземпляр бафа на сущности (BuffClass, время, стаки, статус) |
| BuffValue.BuffFlags | enum | byte | BuffValue.cs:6 | 11 | enum (7): None, Started, Finished, Remove, Update, Invalid… |
| EntityBuffs | class |  | EntityBuffs.cs:7 | 751 | Баффы и CVar-ы сущности: AddBuff/RemoveBuff/GetCustomVar/SetCustomVar/AddCustomVar, обновление, синхронизация по сети (префиксы CVar: _ и . не синхронизируются, % синхрон |
| EntityBuffs.BuffStatus | enum |  | EntityBuffs.cs:9 | 9 | enum (6): Added, FailedInvalidName, FailedImmune, FailedFriendlyFire, FailedEditor, FailedGameStat |
