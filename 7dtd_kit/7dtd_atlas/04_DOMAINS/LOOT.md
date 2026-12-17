# Домен LOOT: Лут-контейнеры, LootManager, требования лута

Типов (с вложенными): 18; верхнего уровня: 10; файлов: 10; строк кода ≈ 1196.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **LootContainer** (`LootContainer.cs:6`, 825 LOC) — Определение контейнера лута (loot.xml): size, count, groups, probabilities; Spawn/GetRewardItem/SpawnLootItemsFromList
- **LootManager** (`LootManager.cs:3`, 85 LOC) — Выдача лута: LootContainerOpened (блоки, вызовы из TEFeatureStorage/GameManager), LootBagOpened (мешки EntityLootContainer), StackUp; выходят раньше при Touched/не пустом

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BaseLootEntryRequirement | class |  | BaseLootEntryRequirement.cs:4 | 12 | методы: Init, CheckRequirement |
| BaseOperationLootEntryRequirement | class | BaseLootEntryRequirement | BaseOperationLootEntryRequirement.cs:5 | 90 | методы: Init, CheckRequirement |
| BaseOperationLootEntryRequirement.OperationTypes | enum |  | BaseOperationLootEntryRequirement.cs:8 | 23 | enum (19): None, Equals, EQ, E, NotEquals, NEQ… |
| LootContainer | class |  | LootContainer.cs:6 | 825 | Определение контейнера лута (loot.xml): size, count, groups, probabilities; Spawn/GetRewardItem/SpawnLootItemsFromList |
| LootContainer.DestroyOnClose | enum |  | LootContainer.cs:8 | 6 | enum (3): False, True, Empty |
| LootContainer.LootEntry | class |  | LootContainer.cs:63 | 55 | методы: HasRequirements |
| LootContainer.LootGroup | class |  | LootContainer.cs:20 | 42 |  |
| LootContainer.LootGroup.AbundanceLootModTypes | enum |  | LootContainer.cs:22 | 15 | enum (12): None, Food, Drinks, Ammo, Meds, Resources… |
| LootContainer.LootItem | class |  | LootContainer.cs:15 | 4 |  |
| LootContainer.LootProbabilityTemplate | class |  | LootContainer.cs:119 | 6 |  |
| LootContainer.LootQualityTemplate | class |  | LootContainer.cs:126 | 6 |  |
| LootEntryRequirementBiome | class | BaseLootEntryRequirement | LootEntryRequirementBiome.cs:4 | 25 | требование лута `Biome` |
| LootEntryRequirementCVar | class | BaseOperationLootEntryRequirement | LootEntryRequirementCVar.cs:4 | 32 | требование лута `CVar` |
| LootEntryRequirementProgression | class | BaseOperationLootEntryRequirement | LootEntryRequirementProgression.cs:4 | 36 | требование лута `Progression` |
| LootEntryRequirementQuestTags | class | BaseLootEntryRequirement | LootEntryRequirementQuestTags.cs:4 | 25 | требование лута `QuestTags` |
| LootEntryRequirementRandomRoll | class | BaseOperationLootEntryRequirement | LootEntryRequirementRandomRoll.cs:5 | 32 | требование лута `RandomRoll` |
| LootEntryRequirementSandboxOption | class | BaseOperationLootEntryRequirement | LootEntryRequirementSandboxOption.cs:6 | 34 | требование лута `SandboxOption` |
| LootManager | class |  | LootManager.cs:3 | 85 | Выдача лута: LootContainerOpened (блоки, вызовы из TEFeatureStorage/GameManager), LootBagOpened (мешки EntityLootContainer), StackUp; выходят раньше при Touched/не пустом |
