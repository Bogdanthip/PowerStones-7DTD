# АТЛАС архива `7dtd_kit` — 7 Days to Die 3.50 (build 16)

> Это **входная точка** для ИИ. Читать целиком один раз (≈10 тыс. токенов), дальше — точечный поиск по файлам атласа и по `src/`/`Config/`. Все выводы получены чтением кода и XML, в запущенной игре не проверялись. Ссылки `Файл.cs:123` — путь внутри `src/` и номер строки.

## 1. Протокол работы (алгоритм для ИИ)
1. **Найди задачу в роутере §3** → он даёт файл атласа и точные места в коде.
2. Нужен класс/метод: `grep -P '^ИмяКласса\t' INDEX_types.tsv` (файл, строка, база, домен) и `grep -P '^ИмяКласса\t' INDEX_members.tsv` (все члены с номерами строк и **оригинальным доступом** pub/priv). Полные сигнатуры ключевых классов — `06_KEY_API.md` (`grep -n '^### Имя'`).
3. Нужен XML-ключ/тег/атрибут: `grep -P '^(@|<)?ИмяКлюча\t' INDEX_xml_names.tsv` → в каких XML используется и какой C# его упоминает; описание файла — `01_XML_CONFIG.md`.
4. Нужно допустимое имя для XML (`action=`, `requirement name=`, `Class`, `trigger`, пассивка): `02_REGISTRIES.md`.
5. Открывай код точечно: `sed -n 'НАЧАЛО,КОНЕЦp' src/Файл.cs | tr -d '\r'` (файлы в CRLF; `grep -a` для `Config/XML.txt` — не UTF-8).
6. **Кто вызывает метод**: `grep -rn "\.Метод(" src --include=*.cs | tr -d '\r'`. Кто читает пассивку: `grep -rn "PassiveEffects.Имя" src`.
7. Отделяй «видно в коде» от догадок; пиши в ответе `файл:строка` как доказательство.
8. Старые справочники по моддингу (md) не считать источником истины: в 3.50 нет 19 имён пассивок (`*Protection`, `HealthMaxModifierOT`, `StaminaMaxModifierOT`, …) и триггера `onOtherDamaged` (`FINDINGS.md`).

## 2. Карта архива
| Путь | Что | Объём |
|---|---|---|
| `src/*.cs` | декомпил `Assembly-CSharp.dll` (ilspy, `-p`), **плоский каталог**: один файл на верхнеуровневый тип (`ИмяТипа.cs`); вложенные типы — внутри файла родителя | 3301 файл |
| `src/<Namespace>/*.cs` | типы с неймспейсом; имя каталога = неймспейс (`GameEvent.SequenceActions`, `Platform.Steam`, `Twitch`, `UAI`, `Challenges`, `Webserver*`, `DynamicMusic`, `XMLData.Item` …) | 1199 файлов, ~100 каталогов |
| `src/Assembly-CSharp.csproj`, `src/Properties/` | служебное | — |
| `Config/*.xml` | игровые XML (копия `Data/Config`), 55 файлов, ~33 МБ | см. `01_XML_CONFIG.md` |
| `Config/Localization.csv` | все тексты игры | 25 957 строк (CSV: Key, File, Type, UsedInMainMenu, NoTranslate, KeepLoaded, english, Context / Alternate Text, german … tchinese) |
| `Config/XML.txt` | **встроенная документация TFP по XML** (3145 строк, кодировка не UTF-8) | оглавление в `01_XML_CONFIG.md` |
| `Config/XUi_Common|XUi_InGame|XUi_Menu/` | XUi: `styles/templates/windows/xui.xml` | 10 файлов |
| `README.md`, `FINDINGS.md`, `console_commands.csv` | readme, проверенные выводы, 191 консольная команда | см. `07_CONSOLE_COMMANDS.md` |
Нет в архиве: Unity-ассетов, префабов, `Assembly-CSharp-firstpass`, UnityEngine, LogLibrary. В `src/` много сторонних библиотек (SharpEXR, UniLinq, mumblelib, NGSS, MicroSplat, KinematicCharacterController, …) — домен `THIRD_PARTY`, к моддингу не относятся. Всего 4500 файлов, 6243 типа (с вложенными), ~830 тыс. строк.

**Дубли имён типов** (осторожно при поиске по имени): `BaseRequirement` (GameEvent.SequenceRequirements и Quests.Requirements), `ItemActionData` (корень = рантайм-данные действия; `XMLData.Item/` = парсер), `EntityClass`/`GamePrefs`/`GameStats` (корневой — игровой; одноимённые в `Webserver.WebAPI.APIs.*` — DTO веб-API), `RequirementGroup`, `ExplosionData`, `SandboxOptionInt/Float`, `Constants`, `Api/Factory/User/Node/BlobRef` (платформенные реализации). В индексах такие типы различаются по колонке `file`.

## 3. РОУТЕР: задача → где смотреть
| Задача / вопрос | Читать | Ключевые места |
|---|---|---|
| Как мод грузится, порядок, `ModInfo.xml`, `IModApi` | `03` §0–1 | `ModManager.cs`, `Mod.cs` |
| Как работает XML-патч мода (append/set/…) | §4 ниже | `XmlPatcher.cs`, `XmlPatchMethods.cs` |
| Какой C#-класс грузит XML-файл X | `01_XML_CONFIG.md` (сводная таблица) | `WorldStaticData.cs` `xmlsToLoad` |
| Какие свойства/атрибуты понимает items/blocks/entityclasses… | `01` раздел файла; `INDEX_xml_names.tsv` | `ItemClassesFromXml.cs`, `BlocksFromXml.cs`, `EntityClass.cs` (`Prop*`) |
| Что писать в `Class=`, `action=`, `requirement name=` | §5 ниже, `02_REGISTRIES.md` | `ReflectionHelpers.GetTypeWithPrefix` |
| Список триггеров `trigger=` и где они стреляют | `02` §A | `MinEventTypes.cs` |
| Список пассивок и кто их читает | `02` §B | `PassiveEffects.cs`, `EffectManager.cs` |
| Порядок расчёта итоговой величины (OOO) | `03` §3, `XML.txt` 2434+ | `EffectManager.GetValue` |
| Добавить предмет / мод предмета / рецепт | `03` §5, §14; `01` items/item_modifiers/recipes | `ItemClass.cs`, `ItemClassesFromXml.cs` |
| Метаданные предмета, сохранение | `03` §5 | `ItemValue.SetMetadata/Write/Read` |
| Цвет иконки / тинт | `03` §5 | `ItemClass.GetIconTint` + XUiC_* вызовы |
| Тултип/статы предмета | `03` §5, §10 | `ui_display.xml`, `UIDisplayInfoManager`, `XUiM_ItemStack` |
| Лут контейнеров/мешков/зомби | `03` §6 | `LootManager.cs`, `LootContainer.cs`, `TEFeatureStorage.cs`, `EntityAlive.dropItemOnDeath` |
| Баффы, CVar, состояние | `03` §3–4 | `EntityBuffs.cs`, `BuffClass.cs`, `MinEventActionModifyCVar.cs` |
| Урон, смерть, броня | `03` §7 | `EntityAlive.DamageEntity`, `ItemActionAttack.cs` |
| Перки/навыки/уровни | `03` §8, `01` progression | `Progression.cs`, `ProgressionClass.cs` |
| Блок: поведение, выпадение, форма | `03` §9; `01` blocks/shapes/materials | `Block.cs`, `Block*.cs`, `BlockShape*.cs` |
| Верстак/контейнер/тайл-энтити | `03` §9; домен `TILE_ENTITIES` | `TileEntity*.cs`, `TEFeature*.cs` |
| Спавн зомби/орды/gamestage | `03` §7; `01` spawning/gamestages/entitygroups | `SpawnManagerBiomes`, `AIDirector*`, `GameStageDefinition` |
| ИИ-задачи зомби | `02` §J | `EAI*.cs`, `EAIManager.cs` |
| Окна/HUD/биндинги UI, добавить свой контроллер | `03` §10; домен `UI_XUI` | `XUi*.cs`, `Config/XUi_*` |
| Тексты/локализация | `03` §10 | `Localization.cs`, `Config/Localization.csv` |
| Сетевой пакет, синхронизация | `03` §11; домен `NETWORK` | `NetPackage*.cs`, `NetPackageManager.cs` |
| Консольная команда (своя/существующая) | `07`, `03` §11 | `ConsoleCmd*.cs`, `SdtdConsole.cs` |
| Квест / цель / награда | `02` §P–S; `03` §12 | `Quest*.cs`, `Objective*.cs`, `Reward*.cs` |
| Диалоги/торговцы/NPC | `02` §T–U; `01` | `Dialog*.cs`, `TraderInfo.cs` |
| Game events / Twitch | `02` §X–Z; `03` §12 | `GameEvent*.cs`, `Twitch/` |
| Транспорт/дрон/электросеть | домен `POWER_VEHICLES` | `Vehicle.cs`, `VP*.cs`, `PowerManager.cs` |
| Генерация мира/POI/префабы | домен `WORLD_GEN`, `WORLD_CHUNKS` | `WorldGenerationEngineFinal/`, `Prefab*.cs` |
| Настройки игры/сервера | `05_ENUMS.md` (`EnumGamePrefs`, `EnumGameStats`) | `GamePrefs.cs`, `GameStats.cs` |
| Веб-сервер/REST/карта | домен `WEBSERVER` | `Webserver*/` |
| Где-то в игре читается ключ `"Foo"` | `INDEX_xml_names.tsv` или `grep -rn '"Foo"' src` | `Prop*` константы |
| Enum и его значения | `05_ENUMS.md` | — |
| Платформы/античит/сессии | домен `PLATFORM_SERVICES` | `Platform*/` |

## 4. Мод-патчи XML (проверено по `XmlPatcher.cs`, `XmlPatchMethods.cs`)
- Файл `Mods/<Мод>/Config/<имя>.xml` — **файл патчей** (не замена). Корень — любой тег, его **дочерние элементы = операции**. Неизвестное имя элемента → warning «Patch type … unknown». Базовый XML + патчи всех модов (в порядке `ModManager.GetLoadedMods`, мод `TFP_Harmony` первым) → `ApplyConditionalXmlBlocks(Host)` → рассылка клиентам → `Client`-условные блоки.
- Операции (`xpath` обязателен): `append`, `prepend`, `insertAfter`, `insertBefore`, `remove`, `set` (значение узла/атрибута), `setattribute` (`attribute="имя"`), `removeattribute` (`attribute`), `csv` (`op="add|remove"`, `delim`, правка списка через запятую), `conditional` (дети `<if cond="…">…</if>`/`<else>`), `include` (`filename`).
- Условия `cond=`: `mod_loaded('X')`, `mod_version('X')`, `game_version()`, `version(...)`, `serverinfo('…')`, `gamepref('…')`, `event('…')`, `time_minutes()`, `game_loaded()`, `xpath('…')`, `has_entitlement('…')`.
- Путь `@modfolder:` внутри значений XML → `@modfolder(ИмяМода):` (ссылки на ассеты мода).
- Патч, не нашедший узлов, пишет в лог warning «XML patch … did not apply» — ищите его первым при отладке.
- XUi: патч лежит по тому же относительному пути (`Config/XUi_InGame/windows.xml`, `Config/XUi_Menu/…`).
- Локализация мода: `Mods/<Мод>/Config/Localization.csv` (не XML-патч), колонки сопоставляются по именам, ключ — первая колонка.

## 5. Как имя из XML становится классом C#
Правило: `ReflectionHelpers.GetTypeWithPrefix(prefix, name)` = `Type.GetType(prefix+name)`, затем `Type.GetType(name)`. Имя с `, Сборка` (assembly-qualified) получает префикс перед именем типа — так можно ссылаться на классы из DLL мода.
| Где в XML | Префикс → класс | Файл |
|---|---|---|
| `triggered_effect action="X"` | `MinEventAction`+X | `MinEventActionBase.cs` |
| `requirement name="X"` / `"!X"` | **X без префикса** (точное имя класса); `!` инверсия; неизвестное → молча null | `RequirementBase.cs` |
| `passive_effect name` | enum `PassiveEffects` (неизвестное → исключение) | `PassiveEffect.cs` |
| `trigger=` | enum `MinEventTypes` (неизвестное → исключение) | `MinEventActionBase.cs` |
| block `Class` / `Shape` / `Place` | `Block`+X / `BlockShape`+X / `BlockPlacement`+X | `BlocksFromXml.cs` |
| item `Class` | `Type.GetType` (полное имя, без префикса) | `ItemClassesFromXml.cs` |
| item `ActionN` → `Class` | `ItemAction`+X | `ItemClassesFromXml.cs`, `ItemModificationsFromXml.cs` |
| entity `Class` | `Type.GetType` (полное имя); `ModelType` → `EModel`+X | `EntityClass.cs` |
| `AITask-N` | `EAI`+X | `EAIManager.cs` |
| XUi `controller="X"` | `XUiC_`+X | `XUiFromXml.cs` |
| vehicle part | `VP`+X | `Vehicle.cs` |
| quest objective/reward/action/requirement/criteria/modifier | `Objective`/`Reward`/`QuestAction`/`Requirement`/`QuestCriteria`/`ObjectiveModifier`+X | `QuestsFromXml.cs` |
| dialog action/requirement | `DialogAction`/`DialogRequirement`+X | `DialogFromXml.cs` |
| gameevent action/loop/wait/requirement/decision | `GameEvent.SequenceActions.Action`/`…Loops.Loop`/`…Actions.Wait`/`…Requirements.Requirement`/`…Decisions.Decision`+X | `GameEventsFromXml.cs` |
| challenge objective | `Challenges.ChallengeObjective`+X | `ChallengesFromXml.cs` |
| loot entry requirement | `LootEntryRequirement`+X (своя система) | `LootFromXml.cs` |
| UAI task/consideration | `UAI.UAITask`/`UAI.UAIConsideration`+X | `UAIFromXml.cs` |
| twitch requirement | `Type.GetType(X)` | `TwitchActionsFromXml.cs` |
| консольные команды, `NetPackage`, `IModApi` | не по XML: рефлексия по всем сборкам (включая моды) | `SdtdConsole.cs`, `NetPackageManager.cs`, `Mod.cs` |

## 6. Эффекты в двух строках
`<effect_group>` внутри предмета/мода/бафа/перка/сущности/блока содержит `passive_effect` (числовая модификация величины по имени из enum `PassiveEffects`; операции base_set/add/subtract, perc_set/add/subtract) и `triggered_effect` (реакция на `MinEventTypes` с действием `MinEventAction*` и условиями `requirement`). Итог пассивки: `EffectManager.GetValue` → `base*perc`, источники в порядке: сущность → предмет(+моды) → предмет в руках → экипировка → прогрессия → челленджи → рецепт → верстак → баффы. Подробно — `03` §3.

## 7. Карта доменов (подсистем кода)
Каждый домен = файл `04_DOMAINS/<ИМЯ>.md` со ВСЕМИ его типами (вид, база, `файл:строка`, LOC, роль). Принадлежность любого типа к домену — колонка `domain` в `INDEX_types.tsv`.
| Домен | Файл | Что внутри | Типов | LOC | Входные классы |
|---|---|---|---|---|---|
| MODDING | `04_DOMAINS/MODDING.md` | Загрузка модов, API модов, XML-патчер, ModEvents | 51 | 3165 | XmlPatchMethods, ReflectionHelpers, Mod, ModEvents, ModManager, XmlPatchConditionEvaluator, XmlPatcher |
| XML_LOADING | `04_DOMAINS/XML_LOADING.md` | Парсеры XML (*FromXml), WorldStaticData, XmlFile, DynamicProperties | 122 | 21048 | XUiFromXml, DynamicProperties, WorldStaticData, BlocksFromXml, LootFromXml, ProgressionFromXml, ItemClassesFromXml |
| EFFECTS | `04_DOMAINS/EFFECTS.md` | Система эффектов: пассивки, MinEvent*, требования, EffectManager | 196 | 10483 | PassiveEffect, FastTags, EffectManager, MinEventActionTargetedBase, RequirementBase, PassiveEffects, MinEffectController |
| BUFFS | `04_DOMAINS/BUFFS.md` | Баффы/дебаффы, EntityBuffs | 9 | 1332 | EntityBuffs, BuffValue, BuffClass, BuffManager |
| ITEMS | `04_DOMAINS/ITEMS.md` | Предметы: ItemClass, ItemValue, ItemStack, ItemAction, инвентарь, экипировка, рецепты, крафт | 201 | 28390 | ItemClass, ItemValue, ItemActionRanged, ItemActionAttack, Equipment, Inventory, ItemAction |
| LOOT | `04_DOMAINS/LOOT.md` | Лут-контейнеры, LootManager, требования лута | 18 | 1196 | LootContainer, LootManager |
| ENTITIES | `04_DOMAINS/ENTITIES.md` | Сущности: Entity, EntityAlive, игроки, зомби, животные, транспорт, модели, анимации | 305 | 66640 | EntityAlive, EntityPlayerLocal, EntityDrone, EntityVehicle, Entity, EModelBase, EntityPlayer |
| AI | `04_DOMAINS/AI.md` | ИИ: EAI*, AI-директор, UAI, поиск пути, чувства | 191 | 20192 | SleeperVolume, EAIManager, AIDirector, EAIBase |
| PROGRESSION | `04_DOMAINS/PROGRESSION.md` | Прогрессия, навыки, перки, игровая стадия | 17 | 1936 | Progression, ProgressionClass, GameStageDefinition, ProgressionValue |
| BLOCKS | `04_DOMAINS/BLOCKS.md` | Блоки, формы, материалы, плейсмент | 177 | 26853 | Block, BlockShapeNew, BlockValue, BlockPlacement, BlockShape, MaterialBlock |
| TILE_ENTITIES | `04_DOMAINS/TILE_ENTITIES.md` | TileEntity*, TEFeature*, составные тайл-энтити | 48 | 11760 | TileEntityCollector, TileEntityWorkstation, TileEntityComposite, TEFeatureStorage, TileEntity, TEFeatureAbs |
| WORLD_CHUNKS | `04_DOMAINS/WORLD_CHUNKS.md` | Мир, чанки, регионы, сохранения, освещение, декорации | 310 | 53526 | World, Chunk, WeatherManager, ChunkManager, ChunkCluster, SaveDataManager, SkyManager |
| WORLD_GEN | `04_DOMAINS/WORLD_GEN.md` | Генерация мира, POI, префабы | 141 | 25503 | Prefab, PrefabInstance |
| GAME_CORE | `04_DOMAINS/GAME_CORE.md` | Ядро игры: GameManager, GameStats/GamePrefs, GameRandom, шины, настройки | 216 | 29362 | GameManager, GameUtils, LoadManager, GamePrefs, GameServerInfo, GameIO, Localization |
| UI_XUI | `04_DOMAINS/UI_XUI.md` | Пользовательский интерфейс XUi (контроллеры, виды, модели, байндинги) | 906 | 140210 | XUiC_ItemStack, XUiView, XUi, LocalPlayerUI, XUiController, XUiC_ItemInfoWindow, XUiM_ItemStack |
| PLAYER_LOCAL | `04_DOMAINS/PLAYER_LOCAL.md` | Локальный игрок, камера, управление, vp_ (UFPS) | 290 | 42428 | PlayerMoveController, PlayerDataFile, PlayerStealth, PersistentPlayerList |
| NETWORK | `04_DOMAINS/NETWORK.md` | Сетевые пакеты и соединения | 252 | 19741 | ConnectionManager, NetPackageManager, ClientInfo, NetPackage |
| CONSOLE | `04_DOMAINS/CONSOLE.md` | Консольные команды | 211 | 18545 | SdtdConsole, ConsoleCmdAbstract, IConsoleCommand |
| QUESTS_TRADERS | `04_DOMAINS/QUESTS_TRADERS.md` | Квесты, цели, награды, диалоги, торговцы | 205 | 19498 | Quest, QuestEventManager, QuestJournal, TraderInfo, QuestClass, BaseObjective, BaseReward |
| CHALLENGES | `04_DOMAINS/CHALLENGES.md` | Челленджи | 55 | 6381 | — |
| GAME_EVENTS | `04_DOMAINS/GAME_EVENTS.md` | Game events (последовательности действий для Twitch/квестов) | 237 | 17059 | GameEventManager, GameEventActionSequence |
| TWITCH | `04_DOMAINS/TWITCH.md` | Интеграция Twitch | 173 | 15914 | — |
| POWER_VEHICLES | `04_DOMAINS/POWER_VEHICLES.md` | Электросеть, транспорт, дроны | 73 | 10325 | Vehicle, DroneWeapons, WireNode, PowerManager, VehiclePart |
| AUDIO | `04_DOMAINS/AUDIO.md` | Звук и динамическая музыка | 150 | 10852 | — |
| MESH_RENDER | `04_DOMAINS/MESH_RENDER.md` | Меши, динамические меши, шейдеры, постэффекты, графика | 263 | 41083 | — |
| PLATFORM_SERVICES | `04_DOMAINS/PLATFORM_SERVICES.md` | Платформы (Steam/EOS/Xbox/…), сервисы, облако, античит, Webserver | 573 | 47927 | — |
| WEBSERVER | `04_DOMAINS/WEBSERVER.md` | Встроенный веб-сервер/REST API/карта | 91 | 8555 | — |
| UTILS | `04_DOMAINS/UTILS.md` | Утилиты: строки, коллекции, математика, IO, потоки, пулы, логирование | 286 | 31490 | — |
| MISC_UNITY_HELPERS | `04_DOMAINS/MISC_UNITY_HELPERS.md` | Мелкие Unity-хелперы, отладка, тестовые скрипты | 95 | 9352 | — |
| MISC | `04_DOMAINS/MISC.md` | Прочее | 218 | 18803 | — |
| THIRD_PARTY | `04_DOMAINS/THIRD_PARTY.md` | Сторонние библиотеки внутри сборки (не мод-цель) | 163 | 15612 | — |

## 8. Проверенные факты и ловушки (ссылки в коде)
1. **Мод-XML — патчи, а не замена файла** (`XmlPatcher.cs`, `XmlPatchMethods.cs`). Целый `<items>…` в `Mods/X/Config/items.xml` не заменит базовый файл.
2. **`requirement name`** резолвится как точное имя класса (`RequirementBase.cs:~147`), неизвестное — молча отбрасывается; **`triggered_effect action`** — префикс `MinEventAction` (неизвестное — пропуск + лог `Unable to find class`); **`passive_effect name`** и **`trigger`** — неизвестное → исключение (`FINDINGS.md`).
3. **`Extends`** (items/blocks/item_modifiers): в коде свойства потомка парсятся целиком и накладываются поверх копии родителя, `CreativeMode` не наследуется, `param1` задаёт исключения. `XML.txt` рекомендует ставить `Extends` первым — соблюдайте.
4. **Атрибут `modifier` у `passive_effect` приоритетнее `operation`** (`PassiveEffect.cs:~151`). Операции: base_set, base_add, base_subtract, perc_set, perc_add, perc_subtract.
5. **Нет триггера `onOtherDamaged`** (есть `onOtherDamagedSelf` и др.), 19 старых имён пассивок отсутствуют; в `buffs.xml` такие имена встречаются только внутри XML-комментариев.
6. **Лут-мешки vs контейнеры**: мешки (зомби) — `LootManager.LootBagOpened` (вызов `Entity.cs:~3211`); блоки-контейнеры — `LootManager.LootContainerOpened` (`TEFeatureStorage.cs:~579`, `GameManager.cs:~5308`, при разрушении id игрока `-1`). Оба выходят раньше при `Touched`/непустом контейнере — Harmony Postfix всё равно вызовется.
7. **Шанс мешка зомби** = `LootDropProb`(entityclass) × пассивка `LootDropProb` (предмет в руках убийцы) × `LootContainer.LootBagChance`, плюс проверка `!LootContainer.NoLoot` (`EntityAlive.dropItemOnDeath`).
8. **CVar**: префиксы `_` и `.` не синхронизируются по сети, `%` синхронизируется принудительно (`EntityBuffs.SetCustomVar`); операции ModifyCVar: set, setvalue, add, subtract, multiply, divide, percentadd, percentsubtract.
9. **Порядок источников пассивок** в `EffectManager.GetValue`: entity class → предмет(+моды)/транспорт → предмет в руках → экипировка → прогрессия → челленджи → рецепт → слоты инструментов верстака → баффы; итог `base*perc`.
10. **Числовых id предметов в `items.xml` нет** — присваиваются при загрузке (`ItemClass.assignId*`; блоки занимают id < `Block.ItemsStartHere`). id↔name хранятся в сейвах: переименование/удаление блоков ломает старые миры.
11. **Мод «config mod»**: любые файлы в `Config/` кроме `XUi_Menu/`, `loadingscreen.xml`, `Localization.csv` (`Mod.DetectContents`) → флаг `ModdedConfig` сервера; мод с DLL блокируется клиентским античитом (`NotAntiCheatCompatible`).
12. **Localization.csv мода** сопоставляется с базовым по именам колонок (первая колонка → `KEY`); можно давать не все языки (`Localization.LoadPatchDictionaries`).
13. **Сеть**: id пакетов назначает сервер при `NetPackageManager.StartServer`, клиент получает таблицу по имени → моды с `NetPackage` нужны на обеих сторонах.
14. **Не все XML уходят клиентам**: `gamestages`, `spawning`, `rwgmixer`, `loadingscreen`, `subtitles`, `videos`, `signs` — `send_to_clients=false` (`WorldStaticData.xmlsToLoad`). Горячая перезагрузка в игре разрешена только для части файлов (колонка hot-reload в `01`).
15. **UI-атласы модов** (`Mods/X/UIAtlases/`) регистрируются при старте клиента (`ModManager.LoadUiAtlases`; на dedicated не грузятся).
16. **Типы из DLL мода в XML**: `Type.GetType` без сборки их не видит; рабочий путь — имя вида `Класс, Сборка` (в коде есть обработка маркеров `,` и `` ` `` в `GetTypeWithPrefix`). Требует проверки в игре.
17. **Harmony в коде игры отсутствует** (единственное упоминание — загрузка мода `TFP_Harmony` первым в `ModManager.cs:72`). В декомпиле все члены `public`, настоящий доступ — в `[PublicizedFrom(...)]` (колонка `orig_access` в `INDEX_members.tsv`).
18. **`GetIconTint`** виртуальный; в ряде мест UI вызывается без экземпляра (`XUiC_HUDStatBar`, `XUiC_RecipeStack`, `XUiC_RecipeEntry`, `ItemIconHandler`, `RecipeUnlockData`) — там тинт экземпляра недоступен.
19. **3.5: статы экземпляра предмета** (`<stats>` в items.xml, `ItemClass.GSStatsParseXml`, `ItemValue.Stats`) и `GearVariants/`.

## 9. Состав атласа
- `00_ATLAS.md` (28 КБ) — ЭТОТ файл: протокол, карта, роутер, правила XML, домены, факты
- `01_XML_CONFIG.md` (162 КБ) — каждый XML: назначение, загрузчик, флаги, словарь свойств/атрибутов с частотами и читающим классом, оглавление XML.txt
- `02_REGISTRIES.md` (169 КБ) — допустимые имена в XML: триггеры, пассивки (кто читает), actions, requirements, ItemAction, Block, EAI, TE-фичи, квесты, GameEvent и т.д.
- `03_SUBSYSTEMS.md` (22 КБ) — как устроены подсистемы + точки Harmony + чек-листы задач
- `04_DOMAINS/` — 31 файл: ВСЕ типы по доменам (вид, база, файл:строка, LOC, роль)
- `05_ENUMS.md` (110 КБ) — все enum со значениями
- `06_KEY_API.md` (484 КБ) — сигнатуры ~110 ключевых классов с номерами строк и оригинальным доступом
- `07_CONSOLE_COMMANDS.md` (21 КБ) — консольные команды ↔ классы
- `INDEX_types.tsv` (554 КБ) — все 6243 типа: имя, вид, ns, база, домен, файл, строки, LOC (grep -P)
- `INDEX_members.tsv` (7719 КБ) — 62 тыс. членов: тип, вид, имя, оригинальный доступ, строка, файл, сигнатура
- `INDEX_xml_names.tsv` (275 КБ) — XML-имя (property/@attr/<tag>) → где используется в Config и какой C# его упоминает

## 10. Как обновлять
Атлас построен скриптами (tree-sitter C# по `src/`, парсинг `Config/*.xml`, сводка `WorldStaticData.xmlsToLoad`). После обновления игры номера строк устаревают — искать по имени (`grep -n`). Структурные факты (§4, §5, порядок загрузки) перепроверять по `XmlPatcher.cs`, `ReflectionHelpers.cs`, `WorldStaticData.cs`.
