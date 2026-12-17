# Домен PROGRESSION: Прогрессия, навыки, перки, игровая стадия

Типов (с вложенными): 17; верхнего уровня: 8; файлов: 8; строк кода ≈ 1936.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **Progression** (`Progression.cs:10`, 754 LOC) — Прогрессия игрока: уровень/опыт/очки навыков, ProgressionValues, AddLevelExp, SpendSkillPoints, источник пассивок (ModifyValue)
- **ProgressionClass** (`ProgressionClass.cs:4`, 709 LOC) — Определение атрибута/навыка/перка/книги из progression.xml (Effects, уровни, требования)
- **GameStageDefinition** (`GameStageDefinition.cs:5`, 186 LOC) — Определение стадии игры (gamestages.xml) и расчёт стадии вокруг игроков
- **ProgressionValue** (`ProgressionValue.cs:4`, 182 LOC) — Уровень конкретного навыка у игрока

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| GameStageDefinition | class |  | GameStageDefinition.cs:5 | 186 | Определение стадии игры (gamestages.xml) и расчёт стадии вокруг игроков |
| GameStageDefinition.SpawnGroup | class |  | GameStageDefinition.cs:36 | 21 |  |
| GameStageDefinition.Stage | class |  | GameStageDefinition.cs:7 | 28 | методы: AddSpawnGroup, GetSpawnGroup |
| GameStageGroup | class |  | GameStageGroup.cs:4 | 82 | методы: AddGameStageGroup, TryGet, Clear, CleanName, MakeDisplayName |
| LevelRequirement | struct |  | LevelRequirement.cs:1 | 6 |  |
| Progression | class |  | Progression.cs:10 | 754 | Прогрессия игрока: уровень/опыт/очки навыков, ProgressionValues, AddLevelExp, SpendSkillPoints, источник пассивок (ModifyValue) |
| Progression.ShowXPTypes | enum |  | Progression.cs:35 | 7 | enum (4): All, BarOnly, NotificationsOnly, None |
| Progression.SkillTransactionType | enum |  | Progression.cs:28 | 6 | enum (3): Earn, Spend, Refund |
| Progression.XPTypes | enum |  | Progression.cs:12 | 15 | enum (12): Kill, Harvesting, Upgrading, Crafting, Selling, Quest… |
| ProgressionClass | class |  | ProgressionClass.cs:4 | 709 | Определение атрибута/навыка/перка/книги из progression.xml (Effects, уровни, требования) |
| ProgressionClass.DisplayData | class |  | ProgressionClass.cs:28 | 349 | методы: GetName, GetIcon, GetIconTint, GetQualityLevel, GetNextPoints |
| ProgressionClass.DisplayData.UnlockData | class |  | ProgressionClass.cs:30 | 25 |  |
| ProgressionClass.DisplayTypes | enum |  | ProgressionClass.cs:6 | 6 | enum (3): Standard, Book, Crafting |
| ProgressionClass.ListSortOrderComparer | class | IComparer<ProgressionValue> | ProgressionClass.cs:13 | 14 | методы: Compare |
| ProgressionCurrencyType | enum | byte | ProgressionCurrencyType.cs:1 | 7 | enum (4): None, XP, SP, CP |
| ProgressionType | enum | byte | ProgressionType.cs:1 | 10 | enum (7): None, Attribute, Skill, Perk, BookGroup, Book… |
| ProgressionValue | class |  | ProgressionValue.cs:4 | 182 | Уровень конкретного навыка у игрока |
