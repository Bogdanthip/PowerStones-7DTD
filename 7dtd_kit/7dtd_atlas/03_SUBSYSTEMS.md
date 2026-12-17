# 03. ПОДСИСТЕМЫ: как устроено и куда лезть

Все факты — из кода 3.50 build 16 (не проверялось в запущенной игре). Ссылки вида `Файл.cs:123` — файл в `src/` и строка. Номера строк могут сместиться при обновлении игры — ищите по имени (`grep -n "имя" src/Файл.cs`).

## 0. Жизненный цикл запуска (кратко)
1. `GameManager` (Awake/Start, `GameManager.cs:1049`) → `ModManager.LoadMods()` (`ModManager.cs:62`): ищет папки модов, читает `ModInfo.xml`, грузит `*.dll`, создаёт все `IModApi` и вызывает `InitMod` (`Mod.cs:244`).
2. `ModManager.LoadPatchStuff` (`ModManager.cs:234`): локализация модов (`Localization.csv`), UI-атласы модов.
3. `SdtdConsole.RegisterCommands` (`SdtdConsole.cs:153`) — рефлексия по `IConsoleCommand` во всех сборках (мод-команды тоже).
4. `loadStaticData` → `WorldStaticData.Init` (`WorldStaticData.cs:169`): для каждого XML из `xmlsToLoad` (50 шт.): `XmlPatcher.LoadAndPatchConfig` (патчи модов) → условные блоки → загрузчик (`*FromXml`). На сервере результат сжимается и рассылается клиентам (`send_to_clients`), клиент принимает в `WorldStaticData.cs:861`.
5. `StartGame` → `startGameCo` (вызывает `ModEvents.GameStarting`, затем `ModManager.LoadPatchStuff(true)`), создание/загрузка мира, `ModEvents.GameStartDone`.
6. Сеть: `NetPackageManager.StartServer` (`NetPackageManager.cs:234`) нумерует пакеты (все `NetPackage*`, включая моды); клиент получает таблицу `имя↔id` (`NetPackagePackageIds`) — поэтому мод с пакетами должен стоять и на сервере, и на клиенте.

## 1. Моды (MODDING)
- Файлы: `ModManager.cs`, `Mod.cs`, `ModEvents.cs`, `IModApi.cs`, `XmlPatcher.cs`, `XmlPatchMethods.cs`, `XmlPatchConditionEvaluator.cs`, `ReflectionHelpers.cs`.
- Структура мода: `Mods/<Папка>/ModInfo.xml` (+ `*.dll` в корне, `Config/*.xml` патчи, `Config/Localization.csv`, `Config/XUi_Menu|XUi_InGame|XUi_Common/*.xml`, `UIAtlases/<Атлас>/…`). `Mod.Name` — только `[0-9a-zA-Z_-]`, дубликаты не грузятся. Мод `TFP_Harmony` ставится первым.
- **Типы из DLL мода в XML.** `GetTypeWithPrefix` (`ReflectionHelpers.cs:99`) вызывает `Type.GetType(prefix+name)` — без указания сборки это находит только типы Assembly-CSharp. Но код учитывает маркеры `,` и `` ` `` в имени (поле `classnameEndMarkers`): имя вида `МойКласс, МояСборка` (assembly-qualified) получает префикс перед именем и резолвится в сборку мода. Для `requirement name=` и `Class` предмета/сущности префикса нет, нужно полное assembly-qualified имя. Это не проверялось в игре — тестируйте. Классы без атрибута `[Preserve]` дают предупреждение (актуально для консолей).
- Что в моде считается «config mod»: любые файлы в `Config/`, кроме `XUi_Menu/`, `loadingscreen.xml`, `Localization.csv` (`Mod.cs:298`).
- Рецепт «правка XML»: `Mods/X/Config/items.xml` = файл патчей, напр. `<configs><set xpath="/items/item[@name='gunHandgunT1Pistol']/property[@name='Weight']/@value">2</set></configs>` (корневой тег любой; обрабатываются его дети). Операции и условия — `00_ATLAS.md` §4.
- События для кода: `ModEvents.*` (`ModEvents.cs:337` и др.), подписка `ModEvents.X.RegisterHandler(...)`.
- Harmony: в коде игры нет собственного Harmony-кода (только особая обработка мода `TFP_Harmony`); патчи делает сам мод. Целевые методы — см. §13 «Точки перехвата».

## 2. Загрузка XML (XML_LOADING)
- Точка входа: `WorldStaticData.xmlsToLoad` (таблица в `WorldStaticData.cs` ~строка 85, подробности — `01_XML_CONFIG.md`).
- Порядок важен: `materials` → `shapes` → `blocks` → `progression` → `buffs` → `misc` → `items` → `item_modifiers` → `entityclasses` → … `recipes` → `loot` → … Зависимости: items читает блоки (двойники), item_modifiers — после items (LateInitItems), recipes/loot ссылаются на предметы по имени.
- Парсеры `*FromXml`: ключевые строки — `ItemClassesFromXml.cs:60` (предметы), `BlocksFromXml.cs:134`, `BuffsFromXml.cs:8`, `EntityClassesFromXml.cs:14`, `ProgressionFromXml.cs:7`, `LootFromXml.LoadLootContainer` (`LootFromXml.cs:380`).
- Свойства (`<property name=… value=…/>`) хранятся в `DynamicProperties` (`DynamicProperties.cs:297`); ключи читаются как `Properties.Values["Ключ"]`/`Properties.GetString/GetInt/GetFloat/GetBool/Contains`. Константы ключей — поля `Prop*`; соответствие «XML-ключ → читающий класс» — в `01_XML_CONFIG.md` (колонка «→») и в `INDEX_xml_names.tsv`.
- Ошибки в XML: исключение в парсере обычно прерывает загрузку файла (см. FINDINGS: неизвестный `passive_effect`/`trigger` → исключение; неизвестный `requirement` — молча отбрасывается; неизвестный `action` — пропуск с логом).

## 3. Эффекты, пассивки, триггеры (EFFECTS) — ядро баланса
Структура XML (в items/item_modifiers/buffs/progression(перки)/entityclasses/blocks/recipes): 
```
<effect_group name="..." tiered="true|false">
  <requirement name="Класс" ... />                 <!-- условие на ВСЮ группу -->
  <passive_effect name="ИмяИзPassiveEffects" operation="base_add|base_set|base_subtract|perc_add|perc_set|perc_subtract" value="1.5" level="1,5" tier="2" tags="a,b" match_all_tags="true" cvar="..">
     <requirement .../>                             <!-- условие на один эффект -->
  </passive_effect>
  <triggered_effect trigger="onSelfAttackedOther" action="AddBuff" target="self" buff="x">
     <requirement .../>
  </triggered_effect>
</effect_group>
```
- Парсинг: `MinEffectGroup.cs:138` (группа), `PassiveEffect.cs:144` (пассивка; имя ↔ enum `PassiveEffects`; атрибут `modifier` приоритетнее `operation` (если оба заданы, берётся `modifier`)), `MinEventActionBase.cs:51` (действие), `RequirementBase.cs:135` (требование).
- **Вычисление**: `EffectManager.cs:77` — аккумулирует `base` и `perc` и возвращает `base*perc`. Порядок источников: EntityClass.Effects → предмет (+установленные моды; ветка `ItemValue.ModifyValue` `ItemValue.cs:780`) или транспорт → предмет в руках (если отличается) → экипировка (`Equipment.cs:224`) → прогрессия (`Progression.cs:158`) → челленджи → рецепт → слоты инструментов верстака → баффы (`EntityBuffs.cs:165` хранит активные). Значение `level`/`tier` фильтрует по уровню перка/качеству предмета.
- **Триггеры**: `MinEffectController.cs:76` → для каждой группы проверяются требования → `action.Execute`. Вызываются из `EntityAlive.FireEvent` (`EntityAlive.cs:7154`), `ItemValue.FireEvent` (`ItemValue.cs:923`), баффов (`EntityBuffs`: onSelfBuffStart/Update/Finish/Remove/Stack), `ItemActionAttack` (onSelfAttackedOther…) и др. Список триггеров с местами вызова — `02_REGISTRIES.md` §A. НЕТ триггера `onOtherDamaged` (есть `onOtherDamagedSelf`).
- Новые пассивки добавить нельзя без правки enum (`PassiveEffects` — закрытый enum Assembly-CSharp); обходной путь — CVar-ы: `triggered_effect action="ModifyCVar"` + `passive_effect … cvar=`/требования `CVarCompare`, либо Harmony-патч места, где читается нужная величина (`02_REGISTRIES.md` §B показывает, какие файлы читают каждую пассивку).
- Свои `MinEventAction*`/`Requirement`: наследуйте `MinEventActionBase`/`RequirementBase`, реализуйте `ParseXmlAttribute`/`Execute`/`CanExecute` (для требований `ParseXAttribute` и `IsValid(MinEventParams)`; для действий `ParseXmlAttribute`, `CanExecute`, `Execute(MinEventParams)`), используйте assembly-qualified имя в XML (см. §1).
- CVar (`EntityBuffs.SetCustomVar`): префикс `_` и `.` — не синхронизируются клиентам, `%` — синхронизация принудительно; операции `set/setvalue/add/subtract/multiply/divide/percentadd/percentsubtract` (`MinEventActionModifyCVar`).

## 4. Баффы (BUFFS)
`buffs.xml` → `BuffClass` (`BuffClass.cs:5`) → `BuffManager.Buffs` (`BuffManager.cs:19`). Экземпляры `BuffValue` лежат в `EntityBuffs` (`EntityBuffs.cs:165`); тик — `EntityBuffs.Tick` (EntityBuffs.cs:52), события — `EntityBuffs.FireEvent`, смерть — `OnDeath`. Эффекты бафа — обычные `effect_group`. Горячая перезагрузка: `BuffsFromXml.Reload`.

## 5. Предметы (ITEMS)
- Определение: `ItemClass` (`ItemClass.cs:12`), реестр `ItemClass.list/nameToItem`, поиск `ItemClass.GetItem(name)` (`ItemClass.cs:1029`), `GetForId`. Экземпляр: `ItemValue` (`ItemValue.cs:8`) в `ItemStack`; id — числовой, присваивается кодом при загрузке (в XML нет).
- **Метаданные экземпляра**: `ItemValue.SetMetadata/TryGetMetadata/RemoveMetaData` (`ItemValue.cs:532`, `ItemValue.cs:447`); сериализация в `ItemValue.Write/Read` (`ItemValue.cs:1372`, `ItemValue.cs:1231`) — переживает сейв; `Clone` копирует. Для нового мода-хранилища смотрите `TypedMetadataValue`.
- **Цвет иконки**: `ItemClass.GetIconTint(ItemValue _instance = null)` (`ItemClass.cs:1337`) — virtual. Вызывается из: XUiC_ItemStack (`ItemIconColor` ~548), XUiC_ItemStackSlot, XUiC_EquipmentStack, XUiC_ItemInfoWindow, XUiC_CollectedItem(List), XUiC_Radial, XUiC_TraderItemEntry, XUiC_CraftingInfoWindow, XUiC_AssembleWindow, XUiC_BasePartStack, XUiC_IngredientEntry, XUiC_RecipeStack и др. (`grep -rn GetIconTint src`). Часть мест вызывает без аргумента (`GetIconTint()`): там тинт экземпляра недоступен.
- Действия: `ItemAction*` (`ItemAction.cs:7`; атака — `ItemActionAttack`, `ItemActionRanged`, `ItemActionMelee`). Данные состояния — `ItemActionData`-наследники (`ItemActionRanged.ItemActionDataRanged` и т.п.).
- Статы экземпляра (3.5): блок `<stats><stat name value="…"/></stats>` в items.xml → `ItemClass.GSStatsParseXml` (`ItemClass.cs:2312`), `ItemValue.Stats[]`.
- Моды предметов: `item_modifiers.xml` → `ItemClassModifier`; применяются в `ItemValue.ModifyValue` (смотрит `Modifications[]`). Слоты/теги: `installable_tags`/`blocked_tags`/`modifier_tags`.
- Инвентарь/экипировка: `Inventory` (`Inventory.cs:11`), `Equipment` (`Equipment.cs:10`), `Bag`, `ItemStackGrid`; рецепты — `CraftingManager` (`CraftingManager.cs:207`), `Recipe`.
- Описание/статы в тултипе: `ui_display.xml` → `UIDisplayInfoManager` (`UIDisplayInfoManager.cs:3`); отрисовка — `XUiM_ItemStack`, `XUiC_ItemInfoWindow`, `XUiC_ItemStack`.

## 6. Лут (LOOT)
- Данные: `loot.xml` → `LootContainer` (`LootContainer.cs:6`; парсер `LootFromXml.LoadLootContainer` `LootFromXml.cs:380`). Требования лута — отдельные классы `LootEntryRequirement*` (§V реестров).
- Блоки-контейнеры: свойство блока `LootList` (читает `TEFeatureStorage.PropLootList`, `TEFeatureStorage.cs:8`); выдача: `LootManager.LootContainerOpened` (`LootManager.cs:20`), вызывается из `TEFeatureStorage` (~579) и `GameManager` (~5308, при разрушении контейнера: id игрока `-1`, через `DropContentOfLootContainerServer` `GameManager.cs:5288`).
- Мешки (зомби/игроки): `entityclasses.xml` (`LootListOnDeath`, `LootDropProb`) → смерть: `EntityAlive.dropItemOnDeath` (`EntityAlive.cs:5630`): шанс = `LootDropProb` × пассивка `PassiveEffects.LootDropProb` (оружие убийцы) × `LootContainer.LootBagChance`; затем `Entity.DropBagServer` (Entity.cs ~3273); заполнение при открытии: `LootManager.LootBagOpened` (`LootManager.cs:56`) ← `Entity.OnLockRequestServer` (Entity.cs ~3211).
- Оба метода `LootManager.*Opened` выходят раньше при `Touched`/непустом контейнере; Harmony `Postfix` всё равно вызовется — проверяйте состояние сами.

## 7. Сущности и ИИ (ENTITIES, AI)
- Иерархия: `Entity` (`Entity.cs:9`) → `EntityAlive` (`EntityAlive.cs:13`) → `EntityPlayer` → `EntityPlayerLocal`; NPC/зомби/животные — `EntityNPC`/`EntityHuman`/`EntityZombie`/`EntityAnimal…`; предметы в мире — `EntityItem`; мешки — `EntityLootContainer`/`EntityBackpack`; транспорт `EntityVehicle`; дрон `EntityDrone`.
- Определение: `entityclasses.xml` → `EntityClass` (`EntityClass.cs:6`); `Class` резолвится `Type.GetType` (полное имя); `ModelType` → `EModel*`; создание — `EntityFactory.CreateEntity` (`EntityFactory.cs:441`).
- Урон/смерть: `EntityAlive.DamageEntity` (`EntityAlive.cs:4665`), `Kill` (`Entity.cs:1570`), подсчёт — `DamageSource`/`DamageResponse`, защита — пассивки `PhysicalDamageResist`/`ElementalDamageResist`/`GeneralDamageResist`/`TargetArmor` и др. (список — `02_REGISTRIES.md` §B)
- Статы: `EntityStats` (`EntityStats.cs:5`); баффы/CVar: `EntityBuffs`.
- ИИ: задачи `EAI*` по `AITask-N`/`AITarget-N` (`EAIManager.cs:7`); директор `AIDirector*`; спящие `SleeperVolume`; спавн — `spawning.xml`/`gamestages.xml`/`entitygroups.xml` (`SpawnManagerBiomes`, `GameStageDefinition`). Utility AI — `utilityai.xml` + `UAI/`.

## 8. Прогрессия (PROGRESSION)
`progression.xml` → `ProgressionClass` (атрибуты/навыки/перки/книги, `level_requirements`, `effect_group` по уровням) → `Progression` игрока (`Progression.cs:10`; `ProgressionValue` = уровень навыка). Эффекты перков идут в `EffectManager.GetValue` как источник «прогрессия». Опыт: `Progression.AddLevelExp`, события `onSelfProgressionUpdate`.

## 9. Блоки, мир, тайл-энтити (BLOCKS, TILE_ENTITIES, WORLD_*)
- `blocks.xml` → `Block` (`Block.cs:8`) (подкласс по `Class`), `BlockValue` — struct значения в чанке; id блоков — `Block.list`; `ItemClassBlock` — предмет блока. Колбэки `Block.On*`: `OnBlockLoaded/Unloaded`, `OnBlockAdded`, `OnBlockPlaced` (`Block.cs:2812`), `OnBlockRemoved`, `OnBlockValueChanged`, `OnBlockDamaged`, `OnBlockDestroyedBy`, `OnBlockDestroyedByExplosion`, `OnBlockPickedUp`, `OnBlockActivated` (`Block.cs:2928`), `OnNeighborBlockChange`, `OnEntityCollidedWithBlock`.
- Тайл-энтити: простые `TileEntity*` и составные `TileEntityComposite` + `TEFeature*` (Class=`Composite`).
- Мир: `World` (`World.cs:14`), `Chunk`, `ChunkCluster` (доступ к блокам), `ChunkManager`; сохранения — региональные файлы (`RegionFileManager`), `SaveDataManager`; генерация мира — `WorldGenerationEngineFinal` (`rwgmixer.xml`).

## 10. UI (XUI) — самый большой домен (906 типов)
- XML: `XUi_InGame/windows.xml` (окна), `templates.xml`, `styles.xml`, `xui.xml` (регистрация групп), то же для `XUi_Menu` и `XUi_Common`. Парсер — `XUiFromXml` (`XUiFromXml.cs:981`); `controller="Имя"` → класс `XUiC_Имя` (префикс).
- Контроллеры `XUiC_*` (450+) наследуют `XUiController` (`XUiController.cs:8`): жизненный цикл `Init/OnOpen/OnClose/Update`; **биндинги** `{имя}` в атрибутах XML вычисляются в `GetBindingValueInternal(ref string value, string bindingName)` (`XUiController.cs:755`) — override в нужном контроллере (`return true` если обработал); атрибуты — `ParseAttribute` (`XUiController.cs:732`).
- Модели данных `XUiM_*` (инвентарь, статы игрока, тултипы), виды `XUiV_*` (sprite/label/rect/texture…).
- Иконки предметов: `ItemClass.GetIconName`/`CustomIcon`; атласы `ItemIconAtlas*`; моды добавляют атласы из `UIAtlases/` (только при старте клиента).
- Локализация: `Localization.Get(key)` (`Localization.cs:479`); CSV модов — `Localization.LoadPatchDictionaries` (`Localization.cs:224`); колонки CSV мода сопоставляются по ИМЕНИ, первая колонка (ключ) нормализуется в `KEY`.

## 11. Сеть и консоль (NETWORK, CONSOLE)
- `NetPackage` (`NetPackage.cs:4`): `read/write/ProcessPackage`, свойства `Channel`, `Compress`, `ReliableDelivery`, `AllowedBeforeAuth`, `PackageDirection`; отправка — `ConnectionManager.SendToServer`/`ClientInfo.SendPackage` (`ClientInfo.cs:95`). Регистрация — автоматически по рефлексии, id ставит сервер.
- Консоль: `SdtdConsole` (`SdtdConsole.cs:7`) — класс `ConsoleCmdXxx : ConsoleCmdAbstract` (getCommands/getDescription/Execute) подхватывается автоматически. Список всех команд — `07_CONSOLE_COMMANDS.md`.

## 12. Квесты, челленджи, game events, Twitch (QUESTS_TRADERS, CHALLENGES, GAME_EVENTS, TWITCH)
- Квесты: `quests.xml` → `QuestClass` → `Quest` (экземпляр); цели `Objective*`, награды `Reward*`, события игры → цели через `QuestEventManager` (`QuestEventManager.cs:9`).
- Челленджи: `challenges.xml` → `Challenge*`, `ChallengeObjective*`.
- Game events: `gameevents.xml` → `GameEventActionSequence` → `GameEventManager.HandleAction` (`GameEventManager.cs:8`); действия — `GameEvent.SequenceActions.Action*` (132 класса).
- Twitch: `twitch.xml`/`twitch_events.xml` → `TwitchManager` (5000 строк), действия/голосования.
- Торговцы/диалоги: `traders.xml`, `npc.xml`, `dialogs.xml` → `TraderInfo`, `Dialog*`.

## 13. Точки перехвата для Harmony (проверено: методы существуют)
| Задача | Метод | Где |
|---|---|---|
| Лут контейнера-блока | `LootManager.LootContainerOpened` | `LootManager.cs:20` |
| Лут мешка | `LootManager.LootBagOpened` | `LootManager.cs:56` |
| Шанс выпадения мешка/смерть | `EntityAlive.dropItemOnDeath` | `EntityAlive.cs:5630` |
| Любой расчёт пассивки | `EffectManager.GetValue` | `EffectManager.cs:77` |
| Эффекты предмета/модов | `ItemValue.ModifyValue` | `ItemValue.cs:780` |
| Цвет иконки | `ItemClass.GetIconTint` | `ItemClass.cs:1337` |
| Урон по сущности | `EntityAlive.DamageEntity` | `EntityAlive.cs:4665` |
| Добавление бафа | `EntityBuffs.AddBuff` | `EntityBuffs.cs:165` |
| Запись/чтение предмета | `ItemValue.Write/Read` | `ItemValue.cs:1372` |
| Активация блока | `Block.OnBlockActivated` | `Block.cs:2928` |
| Дроп предмета на сервере | `GameManager.ItemDropServer` | `GameManager.cs:4642` |
| Биндинги UI | `XUiController.GetBindingValueInternal` (override в конкретном XUiC_*) | `XUiController.cs:755` |
| Строки локализации | `Localization.Get` | `Localization.cs:479` |
| Загрузка XML-таблицы | `WorldStaticData.Init` | `WorldStaticData.cs:169` |
| Сохранение игрока | `PlayerDataFile.Save` | `PlayerDataFile.cs:761` |
| Обработка пакета | `NetPackage.ProcessPackage` (конкретный пакет) | `04_DOMAINS/NETWORK.md` |

## 14. Рецепты задач (чек-листы)
**Новый предмет**: (1) патч `items.xml` (`append` под `/items`) с `<item name="…">`, `Extends` от похожего; (2) иконка: `CustomIcon` + атлас/файл иконки; (3) строки в `Localization.csv` (`<name>`, `<name>Desc`); (4) рецепт (`recipes.xml`), при необходимости лут (`loot.xml`), торговец (`TraderStageTemplate`); (5) `ui_display.xml` только если новая стата. Проверить лог на `XML patch … did not apply`.
**Новая пассивка-эффект на предмет**: `effect_group` в предмете с `passive_effect name="<из PassiveEffects>"`; проверить в `02_REGISTRIES.md` §B, что код её читает (колонка «Читает код»).
**Новый бафф**: `buffs.xml` + триггеры (`onSelfBuffStart/Update/Finish`) + `Localization`; применение — `AddBuff` в `triggered_effect`/ItemAction/перке.
**Кастомное поведение на C#**: DLL в `Mods/X/`, класс `: IModApi` → `InitMod` → Harmony `PatchAll`; события — `ModEvents`.
**Изменение лута**: `loot.xml` (`lootgroup`/`lootcontainer`), либо C#-хук на `LootManager.*Opened`.
**Новый UI-элемент**: патч `XUi_InGame/windows.xml` + новый `XUiC_Имя : XUiController` (в DLL мода, `controller="Имя, МояСборка"` — проверить резолв), биндинги через `GetBindingValueInternal`.
**Поиск, где читается XML-ключ**: `grep -rn '"Ключ"' src` или `INDEX_xml_names.tsv` (если есть), затем смотреть `Prop*` константу.
