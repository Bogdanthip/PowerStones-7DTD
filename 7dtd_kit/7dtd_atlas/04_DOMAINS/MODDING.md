# Домен MODDING: Загрузка модов, API модов, XML-патчер, ModEvents

Типов (с вложенными): 51; верхнего уровня: 14; файлов: 14; строк кода ≈ 3165.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **XmlPatchMethods** (`XmlPatchMethods.cs:10`, 491 LOC) — Реализация операций патча: append/prepend/insertAfter/insertBefore/remove/set/setattribute/removeattribute/csv/conditional/include
- **ReflectionHelpers** (`ReflectionHelpers.cs:7`, 477 LOC) — Поиск типов по имени с префиксом (GetTypeWithPrefix), перебор типов во всех сборках включая моды (FindTypesImplementingBase), Instantiate
- **Mod** (`Mod.cs:16`, 426 LOC) — Один мод: Name/Version/Path, LoadAssemblies, InitModCode (создаёт все IModApi), DetectContents (GameConfigMod), состояние EModLoadState
- **ModEvents** (`ModEvents.cs:7`, 344 LOC) — События для кода модов: GameAwake, GameStartDone, PlayerSpawnedInWorld, EntityKilled, ChatMessage, SavePlayerData… (ModEvents.X.RegisterHandler)
- **ModManager** (`ModManager.cs:8`, 337 LOC) — Загрузка модов: LoadMods (папки Mods, ModInfo.xml, DLL, IModApi.InitMod), LoadPatchStuff (локализация, атласы), PatchModPathString (@modfolder), GetLoadedMods/ModLoaded/GetMod
- **XmlPatchConditionEvaluator** (`XmlPatchConditionEvaluator.cs:6`, 314 LOC) — Условия в <conditional><if cond="..."> (mod_loaded, mod_version, game_version, serverinfo, gamepref, event, xpath, …)
- **XmlPatcher** (`XmlPatcher.cs:11`, 228 LOC) — Накладывает патчи модов на базовый XML (LoadAndPatchConfig, ApplyConditionalXmlBlocks, DumpPatchedXml)
- **IModApi** (`IModApi.cs:1`, 4 LOC) — Интерфейс точки входа мода: void InitMod(Mod _modInstance)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| IModApi | interface |  | IModApi.cs:1 | 4 | Интерфейс точки входа мода: void InitMod(Mod _modInstance) |
| Mod | class |  | Mod.cs:16 | 426 | Один мод: Name/Version/Path, LoadAssemblies, InitModCode (создаёт все IModApi), DetectContents (GameConfigMod), состояние EModLoadState |
| Mod.EModLoadState | enum |  | Mod.cs:19 | 10 | enum (7): LoadNotRequested, Success, NotAntiCheatCompatible, SkippedDueToAntiCheat, DuplicateModName, FailedLoadingAssembly… |
| ModEvents | class |  | ModEvents.cs:7 | 344 | События для кода модов: GameAwake, GameStartDone, PlayerSpawnedInWorld, EntityKilled, ChatMessage, SavePlayerData… (ModEvents.X.RegisterHandler) |
| ModEvents.EModEventResult | enum |  | ModEvents.cs:157 | 6 | enum (3): Continue, StopHandlersRunVanilla, StopHandlersAndVanilla |
| ModEvents.ModEvent | class | ModEventAbs<ModEventHandlerDelegate<TData>> | ModEvents.cs:256 | 22 | методы: Invoke |
| ModEvents.ModEventAbs | class |  | ModEvents.cs:168 | 87 | методы: RegisterHandler, UnregisterHandler |
| ModEvents.ModEventAbs.Receiver | class |  | ModEvents.cs:170 | 33 |  |
| ModEvents.ModEventHandlerDelegate | delegate |  | ModEvents.cs:164 | 1 | delegate: public delegate void ModEventHandlerDelegate<TData>(ref TData _data) where TData : struct |
| ModEvents.ModEventInterruptible | class | ModEventAbs<ModEventInterruptibleHandlerDelegate<TData>> | ModEvents.cs:279 | 27 | методы: Invoke |
| ModEvents.ModEventInterruptibleHandlerDelegate | delegate |  | ModEvents.cs:166 | 1 | delegate: public delegate EModEventResult ModEventInterruptibleHandlerDelegate<TData>(ref TData _dat |
| ModEvents.SCalcChunkColorsDoneData | struct |  | ModEvents.cs:145 | 4 |  |
| ModEvents.SChatMessageData | struct |  | ModEvents.cs:130 | 14 |  |
| ModEvents.SCreateWorldDoneData | struct |  | ModEvents.cs:39 | 4 |  |
| ModEvents.SEntityKilledData | struct |  | ModEvents.cs:150 | 6 |  |
| ModEvents.SGameAwakeData | struct |  | ModEvents.cs:14 | 4 |  |
| ModEvents.SGameFocusData | struct |  | ModEvents.cs:9 | 4 |  |
| ModEvents.SGameMessageData | struct |  | ModEvents.cs:119 | 10 |  |
| ModEvents.SGameShutdownData | struct |  | ModEvents.cs:54 | 4 |  |
| ModEvents.SGameStartDoneData | struct |  | ModEvents.cs:34 | 4 |  |
| ModEvents.SGameStartingData | struct |  | ModEvents.cs:19 | 4 |  |
| ModEvents.SGameUpdateData | struct |  | ModEvents.cs:44 | 4 |  |
| ModEvents.SMainMenuOpenedData | struct |  | ModEvents.cs:29 | 4 |  |
| ModEvents.SMainMenuOpeningData | struct |  | ModEvents.cs:24 | 4 |  |
| ModEvents.SPlayerDisconnectedData | struct |  | ModEvents.cs:105 | 6 |  |
| ModEvents.SPlayerJoinedGameData | struct |  | ModEvents.cs:78 | 4 |  |
| ModEvents.SPlayerLoginData | struct |  | ModEvents.cs:69 | 8 |  |
| ModEvents.SPlayerSpawnedInWorldData | struct |  | ModEvents.cs:92 | 12 |  |
| ModEvents.SPlayerSpawningData | struct |  | ModEvents.cs:83 | 8 |  |
| ModEvents.SSavePlayerDataData | struct |  | ModEvents.cs:112 | 6 |  |
| ModEvents.SServerRegisteredData | struct |  | ModEvents.cs:59 | 4 |  |
| ModEvents.SUnityUpdateData | struct |  | ModEvents.cs:64 | 4 |  |
| ModEvents.SWorldShuttingDownData | struct |  | ModEvents.cs:49 | 4 |  |
| ModInfo | class | IXMLData | ModInfo/ModInfo.cs:12 | 291 |  |
| ModInfo.Parser | class |  | ModInfo/ModInfo.cs:14 | 213 | методы: Parse |
| ModInfoLoader | class |  | ModInfo/ModInfoLoader.cs:9 | 31 | методы: ParseXml |
| ModManager | class |  | ModManager.cs:8 | 337 | Загрузка модов: LoadMods (папки Mods, ModInfo.xml, DLL, IModApi.InitMod), LoadPatchStuff (локализация, атласы), PatchModPathString (@modfolder), GetLoadedMods/ModLoaded/G |
| ModManager.AtlasManagerEntry | class |  | ModManager.cs:10 | 19 |  |
| ReflectionHelpers | class |  | ReflectionHelpers.cs:7 | 477 | Поиск типов по имени с префиксом (GetTypeWithPrefix), перебор типов во всех сборках включая моды (FindTypesImplementingBase), Instantiate |
| UIAtlasFromFolder | class |  | UIAtlasFromFolder.cs:8 | 170 | методы: CreateUiAtlasFromFolder, createUiAtlasFromTextures |
| XmlPatchConditionEvaluator | class |  | XmlPatchConditionEvaluator.cs:6 | 314 | Условия в <conditional><if cond="..."> (mod_loaded, mod_version, game_version, serverinfo, gamepref, event, xpath, …) |
| XmlPatcher | class |  | XmlPatcher.cs:11 | 228 | Накладывает патчи модов на базовый XML (LoadAndPatchConfig, ApplyConditionalXmlBlocks, DumpPatchedXml) |
| XmlPatcher.EEvaluator | enum |  | XmlPatcher.cs:13 | 5 | enum (2): Host, Client |
| XmlPatcher.PatchMethodDefinition | struct |  | XmlPatcher.cs:19 | 6 |  |
| XmlPatcher.XpathDelegate | delegate |  | XmlPatcher.cs:26 | 1 | delegate: public delegate int XpathDelegate(XmlFile _targetFile, string _xpath, XElement _patchSourc |
| XmlPatchException | class | Exception | XmlPatchException.cs:5 | 29 |  |
| XmlPatchMethodAttribute | class | Attribute | XmlPatchMethodAttribute.cs:4 | 19 |  |
| XmlPatchMethods | class |  | XmlPatchMethods.cs:10 | 491 | Реализация операций патча: append/prepend/insertAfter/insertBefore/remove/set/setattribute/removeattribute/csv/conditional/include |
| XmlPatchMethods.ECsvOperation | enum |  | XmlPatchMethods.cs:14 | 6 | enum (2): Add, Remove |
| XmlPatchMethods.EWildcardPositions | enum |  | XmlPatchMethods.cs:21 | 8 | enum (4): None, Start, End, Both |
| XmlPatchMethodsClassAttribute | class | Attribute | XmlPatchMethodsClassAttribute.cs:3 | 4 |  |
