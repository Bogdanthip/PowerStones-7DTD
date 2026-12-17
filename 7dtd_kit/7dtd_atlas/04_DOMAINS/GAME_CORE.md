# Домен GAME_CORE: Ядро игры: GameManager, GameStats/GamePrefs, GameRandom, шины, настройки

Типов (с вложенными): 216; верхнего уровня: 124; файлов: 121; строк кода ≈ 29362.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **GameManager** (`GameManager.cs:25`, 5964 LOC) — Центральный менеджер игры (6000 строк): запуск (ModManager.LoadMods → RegisterCommands → loadStaticData → StartGame), RPC серверу/клиенту (SetBlocksRPC, ItemDropServer, ExplosionServer), респавн, чат, мир
- **GameUtils** (`GameUtils.cs:15`, 2334 LOC) — Разные игровые утилиты (время мира, поиск трансформов, bounds)
- **SandboxOptionManager** (`SandboxOptions/SandboxOptionManager.cs:13`, 1950 LOC) — Песочничные опции (3.5)
- **LoadManager** (`LoadManager.cs:11`, 1258 LOC) — Асинхронная загрузка ассетов (Addressables/AssetBundle)
- **GamePrefs** (`GamePrefs.cs:8`, 1028 LOC) — Настройки игры (EnumGamePrefs; 317 ключей), Load/Save, Get*/Set
- **GameServerInfo** (`GameServerInfo.cs:9`, 960 LOC) — Информация о сервере (поиск/анонс/мод-флаги ModdedConfig)
- **GameIO** (`GameIO.cs:10`, 903 LOC) — Пути/файловые утилиты игры
- **Localization** (`Localization.cs:10`, 775 LOC) — Локализация: Get(key), LoadPatchDictionaries (CSV модов), языки, форматирование
- **Constants** (`Constants.cs:4`, 514 LOC) — Глобальные константы игры
- **GameStats** (`GameStats.cs:5`, 400 LOC) — Серверные настройки мира (EnumGameStats, синхронизируются клиентам)
- **GameRandom** (`GameRandom.cs:5`, 274 LOC) — Детерминированный ГСЧ игры (RandomRange/RandomFloat/…)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| _0024BurstDirectCallInitializer | class |  | _BurstDirectCallInitializer.cs:4 | 23 | методы: Initialize |
| __JobReflectionRegistrationOutput__3399775827 | class |  | __JobReflectionRegistrationOutput__3399775827.cs:5 | 25 | методы: CreateJobReflectionData, EarlyInit |
| AddressableFolders | class |  | AddressableFolders.cs:1 | 12 |  |
| AssetBundleManager | class |  | AssetBundleManager.cs:5 | 310 | методы: LoadAssetBundle, Get, Get, GetAsync, Contains |
| AssetBundleManager.AssetBundleMassRequestTFP | class | CustomYieldInstruction | AssetBundleManager.cs:71 | 63 |  |
| AssetBundleManager.AssetBundleRef | class |  | AssetBundleManager.cs:135 | 15 |  |
| AssetBundleManager.AssetBundleRequestTFP | class | CustomYieldInstruction | AssetBundleManager.cs:7 | 63 |  |
| AssetBundles | class |  | AssetBundles.cs:1 | 16 | методы: Cleanup |
| AssetHandle | class |  | AssetManagement/AssetHandle.cs:6 | 73 | методы: IsValid, IsComplete, WaitForComplete, CreateInstance, Release |
| AssetManager | class | IAssetManager | AssetManagement/AssetManager.cs:5 | 40 | методы: AcquireAsset, AcquireAssetAsync, Cleanup |
| AssetManagerLifetimed | class | AssetManager | AssetManagement/AssetManagerLifetimed.cs:7 | 135 | методы: Update, Cleanup |
| AssetManagerLifetimed.Entry | struct |  | AssetManagement/AssetManagerLifetimed.cs:9 | 11 |  |
| AutomationRunner | class |  | AutomationRunner.cs:11 | 476 | методы: LoadScript, StartRuns, Abort, RestartAllowed, GetAutomationDataPath |
| AutomationScript | class |  | AutomationScript.cs:11 | 160 | методы: ResolveSessionDir, CountStepsOfType, Validate, Describe, GetScriptsDirectory |
| AutomationScript.Vector3Converter | class | JsonConverter<Vector3> | AutomationScript.cs:14 | 21 | методы: WriteJson, ReadJson |
| AutomationStep | class |  | AutomationStep.cs:6 | 269 | методы: LoadGame, PreparePlayer, Teleport, Wait, MoveLine |
| AutomationStep.StepType | enum |  | AutomationStep.cs:9 | 21 | enum (18): LoadGame, PreparePlayer, Teleport, Wait, MoveLine, Orbit… |
| BaseSandboxOption | class |  | SandboxOptions/BaseSandboxOption.cs:5 | 214 | методы: GetBoolValue, GetFloatValue, GetIntValue, GetValue, GetValueSet |
| BaseSandboxOption.OptionTypes | enum |  | SandboxOptions/BaseSandboxOption.cs:7 | 8 | enum (5): Invalid, Int, Float, String, Bool |
| BundleTags | class |  | BundleTags.cs:1 | 16 |  |
| CharacterControllerUnity | class | CharacterControllerAbstract | CharacterControllerUnity.cs:3 | 98 | методы: Enable, SetStepOffset, GetStepOffset, SetSize, SetCenter |
| Constants | class |  | Constants.cs:4 | 514 | Глобальные константы игры |
| Constants.EBiomePoiMap | enum | byte | Constants.cs:6 | 8 | enum (5): CityAsphalt, CountryRoadAsphalt, RoadGravel, Sand, Free |
| DataLoader | class |  | DataLoader.cs:5 | 120 | методы: IsInResources, ParseDataPathIdentifier, LoadAsset, LoadAsset, LoadAsset |
| DataLoader.DataPathIdentifier | struct |  | DataLoader.cs:7 | 35 |  |
| DataLoader.DataPathIdentifier.AssetLocation | enum |  | DataLoader.cs:9 | 6 | enum (3): Resources, Bundle, Addressable |
| DebugGameStats | class |  | DebugGameStats.cs:9 | 273 | методы: StartStatisticsUpdate, TryInitializeStatisticsDictionary, StopStatisticsUpdate, GetHeader, GetCurrentStatsString |
| DebugGameStats.Statistics | class |  | DebugGameStats.cs:11 | 57 |  |
| DebugGameStats.StatisticsUpdatedCallback | delegate |  | DebugGameStats.cs:69 | 1 | delegate: public delegate void StatisticsUpdatedCallback(Dictionary<string, string> statisticsDictio |
| DoNotTouchSerializableFlagsAttribute | class | Attribute | DoNotTouchSerializableFlagsAttribute.cs:4 | 5 |  |
| EnumAppState | enum |  | EnumAppState.cs:1 | 9 | enum (6): EmptyState, BootingState, MainMenuState, LoadingState, InGameState, UnloadingState |
| EnumGameMessages | enum |  | EnumGameMessages.cs:1 | 10 | enum (7): PlainTextLocal, EntityWasKilled, JoinedGame, LeftGame, ChangedTeam, Chat… |
| EnumGameMode | enum |  | EnumGameMode.cs:1 | 11 | enum (8): Survival, Creative, Deathmatch, Horde, SurvivalPVP, SurvivalSP… |
| EnumGamePrefs | enum |  | EnumGamePrefs.cs:1 | 320 | enum (317): CreateLevelName, CreateLevelDim, OptionsAmbientVolumeLevel, OptionsMusicVolumeLevel, OptionsMenuMusicVolumeLevel, OptionsOverallAudioVolumeLevel… |
| EnumGameState | enum |  | EnumGameState.cs:1 | 7 | enum (4): Off, Loading, Running, Over |
| EnumGameStats | enum |  | EnumGameStats.cs:1 | 85 | enum (82): GameState, GameModeId, TimeLimitActive, TimeLimitThisRound, DayLimitActive, DayLimitThisRound… |
| Func | delegate |  | Func.cs:1 | 1 | delegate: public delegate TRes Func<T1, T2, T3, T4, T5, TRes>(T1 _v1, T2 _v2, T3 _v3, T4 _v4, T5 _v5 |
| Func | delegate |  | Func.cs:2 | 1 | delegate: public delegate TRes Func<T1, T2, T3, T4, T5, T6, TRes>(T1 _v1, T2 _v2, T3 _v3, T4 _v4, T5 |
| Func | delegate |  | Func.cs:3 | 1 | delegate: public delegate TRes Func<T1, T2, T3, T4, T5, T6, T7, TRes>(T1 _v1, T2 _v2, T3 _v3, T4 _v4 |
| GameEntrypoint | class | MonoBehaviour | GameEntrypoint.cs:19 | 259 | методы: FirstFrameInit, EntrypointCoroutine, ProfileSection, ProfileSectionEnd, ProfileEnd |
| GameGraphManager | class |  | GameGraphManager.cs:4 | 279 | методы: Create, Destroy, Add, AddCVar, AddPassiveEffect |
| GameGraphManager.Graph | class |  | GameGraphManager.cs:6 | 136 | методы: AddValue, Draw, UpdateValues |
| GameGraphManager.Graph.Callback | delegate |  | GameGraphManager.cs:8 | 1 | delegate: public delegate bool Callback(ref float value) |
| GameInfoBool | enum |  | GameInfoBool.cs:1 | 20 | enum (17): IsDedicated, IsPasswordProtected, ShowFriendPlayerOnMap, BuildCreate, EACEnabled, SanctionsIgnored… |
| GameInfoInt | enum |  | GameInfoInt.cs:1 | 57 | enum (54): Port, CurrentPlayers, MaxPlayers, FreePlayerSlots, GameDifficulty, DayNightLength… |
| GameInfoString | enum |  | GameInfoString.cs:1 | 24 | enum (21): GameType, GameName, GameHost, ServerDescription, ServerWebsiteURL, LevelName… |
| GameIO | class |  | GameIO.cs:10 | 903 | Пути/файловые утилиты игры |
| GameIO.FoundSave | delegate |  | GameIO.cs:12 | 1 | delegate: public delegate void FoundSave(UserDataStorageType storage, string saveName, string worldN |
| GameLightManager | class |  | GameLightManager.cs:4 | 319 | методы: Create, Destroy, FrameUpdate, AddLight, RemoveLight |
| GameManager | class | MonoBehaviour, IGameManager | GameManager.cs:25 | 5964 | Центральный менеджер игры (6000 строк): запуск (ModManager.LoadMods → RegisterCommands → loadStaticData → StartGame), RPC серверу/клиенту (SetBlocksRPC, ItemDropServer, E |
| GameManager.BlockParticleCreationData | struct |  | GameManager.cs:27 | 7 |  |
| GameManager.EMultiShutReason | enum |  | GameManager.cs:39 | 8 | enum (4): AppNoNetwork, AppSuspended, PermMissingMultiplayer, PermMissingCrossplay |
| GameManager.EntityItemLifetimeComparer | class | IComparer<EntityItem> | GameManager.cs:67 | 7 | сущность (база IComparer<EntityItem>) |
| GameManager.ExplodeGroup | class |  | GameManager.cs:48 | 18 |  |
| GameManager.ExplodeGroup.Falling | struct |  | GameManager.cs:51 | 6 |  |
| GameManager.OnLocalPlayerChangedEvent | delegate |  | GameManager.cs:37 | 1 | delegate: public delegate void OnLocalPlayerChangedEvent(EntityPlayerLocal _localPlayer) |
| GameManager.OnWorldChangedEvent | delegate |  | GameManager.cs:35 | 1 | delegate: public delegate void OnWorldChangedEvent(World _world) |
| GameManager.RemoteResourcesCompleteHandler | delegate |  | GameManager.cs:75 | 1 | delegate: public delegate void RemoteResourcesCompleteHandler() |
| GameMode | class |  | GameMode.cs:6 | 149 | методы: GetSupportedGamePrefsInfo, GetGamePrefs, ResetGamePrefs, GetDescription, GetID |
| GameMode.ModeGamePref | struct |  | GameMode.cs:8 | 22 |  |
| GameModeAbstract | class | GameMode | GameModeAbstract.cs:1 | 86 | методы: Init, ResetGamePrefs |
| GameModeCreative | class | GameModeAbstract | GameModeCreative.cs:3 | 78 | методы: GetName, GetDescription, GetID, GetSupportedGamePrefsInfo, Init |
| GameModeDeathmatch | class | GameModeAbstract | GameModeDeathmatch.cs:1 | 99 | методы: GetName, GetDescription, GetID, GetSupportedGamePrefsInfo, GetRoundCount |
| GameModeEditWorld | class | GameModeAbstract | GameModeEditWorld.cs:3 | 75 | методы: GetName, GetDescription, GetID, GetSupportedGamePrefsInfo, Init |
| GameModeSurvival | class | GameModeAbstract | GameModeSurvival.cs:5 | 134 | методы: GetName, GetDescription, GetID, GetSupportedGamePrefsInfo, Init |
| GameModeSurvivalMP | class | GameModeAbstract | GameModeSurvivalMP.cs:1 | 93 | методы: GetName, GetDescription, GetID, GetSupportedGamePrefsInfo, Init |
| GameModeSurvivalPvP | class | GameModeAbstract | GameModeSurvivalPvP.cs:1 | 82 | методы: GetName, GetDescription, GetID, GetSupportedGamePrefsInfo, Init |
| GameModeSurvivalSP | class | GameModeAbstract | GameModeSurvivalSP.cs:3 | 76 | методы: GetName, GetDescription, GetID, GetSupportedGamePrefsInfo, Init |
| GameModeZombieHorde | class | GameModeAbstract | GameModeZombieHorde.cs:4 | 133 | методы: GetName, GetDescription, GetID, GetSupportedGamePrefsInfo, GetRoundCount |
| GameObjectPool | class |  | GameObjectPool.cs:7 | 622 | методы: Init, Cleanup, FrameUpdate, AddPooledObject, GetObjectForType |
| GameObjectPool.AsyncItem | class |  | GameObjectPool.cs:53 | 10 |  |
| GameObjectPool.CreateAsyncCallback | delegate |  | GameObjectPool.cs:13 | 1 | delegate: public delegate void CreateAsyncCallback(object _userData, UnityEngine.Object[] _objs, int |
| GameObjectPool.CreateCallback | delegate |  | GameObjectPool.cs:11 | 1 | delegate: public delegate void CreateCallback(GameObject obj) |
| GameObjectPool.LoadCallback | delegate |  | GameObjectPool.cs:9 | 1 | delegate: public delegate Transform LoadCallback() |
| GameObjectPool.PoolItem | class |  | GameObjectPool.cs:15 | 37 | методы: Instantiate |
| GameObjectPool.ShrinkThreshold | struct |  | GameObjectPool.cs:64 | 13 | методы: ToString |
| GameOptionsControls | class |  | GameOptionsControls.cs:6 | 102 | методы: Save, Load, Export, Import |
| GameOptionsManager | class |  | GameOptionsManager.cs:7 | 553 | методы: ValidateGamePrefs, ApplyAllOptions, GetLODBias, CheckResolution, SetResolution |
| GameOptionsPlatforms | class |  | GameOptionsPlatforms.cs:5 | 154 | методы: GetStreamingMipmapBudget, GetItemIconFilterString, CalcTextureQualityMin, CalcDefaultGfxPreset, ApplyTextureFilterLimit |
| GameOptionsPlatforms.GfxPreset | enum |  | GameOptionsPlatforms.cs:7 | 14 | enum (11): Lowest, Low, Medium, High, Ultra, Custom… |
| GameOptionsPlatforms.UpscalerMode | class |  | GameOptionsPlatforms.cs:22 | 28 | методы: ToString |
| GameOptionsReset | class |  | GameOptionsReset.cs:4 | 294 | методы: Init, GetGroupId, GetGroupId, TryGetPrefType, NeedsResetGame |
| GameOptionsReset.AudioGroup | class | EnumGamePrefGroup | GameOptionsReset.cs:64 | 15 | методы: Reset |
| GameOptionsReset.BindingsGroup | class | IGroup | GameOptionsReset.cs:148 | 52 | методы: HasPref, NeedsReset, Reset |
| GameOptionsReset.ControllerGroup | class | EnumGamePrefGroup | GameOptionsReset.cs:132 | 15 | методы: Reset |
| GameOptionsReset.ControlsGroup | class | EnumGamePrefGroup | GameOptionsReset.cs:110 | 21 | методы: NeedsReset, Reset |
| GameOptionsReset.EnumGamePrefGroup | class | IGroup | GameOptionsReset.cs:17 | 46 | методы: HasPref, NeedsReset, Reset |
| GameOptionsReset.GraphicsGroup | class | EnumGamePrefGroup | GameOptionsReset.cs:80 | 29 | методы: NeedsReset, Reset |
| GameOptionsReset.IGroup | interface |  | GameOptionsReset.cs:6 | 10 | интерфейс: HasPref, NeedsReset, Reset |
| GamePrefs | class |  | GamePrefs.cs:8 | 1028 | Настройки игры (EnumGamePrefs; 317 ключей), Load/Save, Get*/Set |
| GamePrefs.EnumType | enum |  | GamePrefs.cs:10 | 8 | enum (5): Int, Float, String, Bool, Binary |
| GamePrefs.PropertyDecl | struct |  | GamePrefs.cs:19 | 33 |  |
| GameRandom | class | IMemoryPoolableObject | GameRandom.cs:5 | 274 | Детерминированный ГСЧ игры (RandomRange/RandomFloat/…) |
| GameRandomManager | class |  | GameRandomManager.cs:4 | 94 | методы: SetBaseSeed, CreateGameRandom, CreateGameRandom, FreeGameRandom, GetTempGameRandom |
| GameRenderManager | class |  | GameRenderManager.cs:10 | 683 | методы: Create, Destroy, FrameUpdate, ApplyCameraOptions, SetAntialiasing |
| GameSenseManager | class | IEntityBuffsChanged | GameSenseManager.cs:8 | 566 | методы: Init, Cleanup, SessionStarted, SessionEnded, Update |
| GameSenseManager.EDirection45 | enum |  | GameSenseManager.cs:10 | 13 | enum (9): N, NE, E, SE, S, SW… |
| GameServerInfo | class |  | GameServerInfo.cs:9 | 960 | Информация о сервере (поиск/анонс/мод-флаги ModdedConfig) |
| GameServerInfo.IpPortEqualityComparer | class | IEqualityComparer<GameServerInfo> | GameServerInfo.cs:39 | 39 | методы: Equals, GetHashCode |
| GameServerInfo.UniqueIdEqualityComparer | class | IEqualityComparer<GameServerInfo> | GameServerInfo.cs:11 | 27 | методы: Equals, GetHashCode |
| GameSparksCollector | class |  | GameSparksCollector.cs:4 | 229 | методы: SetValue, SetValue, IncrementCounter, IncrementCounter, SetMax |
| GameSparksCollector.GSDataCollection | enum |  | GameSparksCollector.cs:35 | 5 | enum (2): SessionTotal, SessionUpdates |
| GameSparksCollector.GSDataKey | enum |  | GameSparksCollector.cs:6 | 28 | enum (25): HoursPlayedAtLevel15, HoursPlayedAtLevel30, HoursPlayedAtLevel50, SkillsPurchasedAtLevel15, SkillsPurchasedAtLevel30, SkillsPurchasedAtLevel50… |
| GameSparksManager | class | MonoBehaviour | GameSparksManager.cs:8 | 385 | методы: Instance, ProgramStarted, PrepareNewSession, SessionStarted, SessionEnded |
| GameSparksManager.OnError | delegate |  | GameSparksManager.cs:10 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate void OnError(string _error) |
| GameSparksManager.OnPlayerAuthenticated | delegate |  | GameSparksManager.cs:13 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate void OnPlayerAuthenticated(Playe |
| GameStartupHelper | class |  | GameStartupHelper.cs:10 | 408 | методы: GetCommandLineArgs, InitCommandLine, InitGamePrefs, RemoveTemporaryArguments |
| GameStateManager | class |  | GameStateManager.cs:5 | 190 | методы: InitGame, StartGame, IsGameStarted, EndGame, SetBloodMoonDay |
| GameStats | class |  | GameStats.cs:5 | 400 | Серверные настройки мира (EnumGameStats, синхронизируются клиентам) |
| GameStats.EnumType | enum |  | GameStats.cs:9 | 8 | enum (5): Int, Float, String, Bool, Binary |
| GameStats.OnChangedDelegate | delegate |  | GameStats.cs:7 | 1 | delegate: public delegate void OnChangedDelegate(EnumGameStats _gameState, object _newValue) |
| GameStats.PropertyDecl | struct |  | GameStats.cs:18 | 11 |  |
| GameStatsBridge | class |  | GameStatsBridge.cs:3 | 72 | методы: Init |
| GameSunShafts | class | PostEffectsBase | GameSunShafts.cs:5 | 134 | методы: CheckResources |
| GameSunShafts.ShaftsScreenBlendMode | enum |  | GameSunShafts.cs:17 | 5 | enum (2): Screen, Add |
| GameSunShafts.SunShaftsResolution | enum |  | GameSunShafts.cs:10 | 6 | enum (3): Low, Normal, High |
| GameUtils | class |  | GameUtils.cs:15 | 2334 | Разные игровые утилиты (время мира, поиск трансформов, bounds) |
| GameUtils.DirEightWay | enum | sbyte | GameUtils.cs:432 | 13 | enum (10): None, N, NE, E, SE, S… |
| GameUtils.EKickReason | enum |  | GameUtils.cs:187 | 38 | enum (35): EmptyNameOrPlayerID, InvalidUserId, DuplicatePlayerID, InvalidAuthTicket, VersionMismatch, PlayerLimitExceeded… |
| GameUtils.EPlayerHomeType | enum |  | GameUtils.cs:425 | 6 | enum (3): None, Landclaim, Bedroll |
| GameUtils.EScreenshotMode | enum |  | GameUtils.cs:418 | 6 | enum (3): File, Clipboard, Both |
| GameUtils.KickPlayerData | struct |  | GameUtils.cs:226 | 191 | методы: LocalizedMessage, ToString |
| GameUtils.OutputDelegate | delegate |  | GameUtils.cs:185 | 1 | delegate: public delegate void OutputDelegate(string _text) |
| GameUtils.WorldInfo | class |  | GameUtils.cs:17 | 167 | методы: Save, LoadWorldInfo |
| GlobalAssets | class |  | GlobalAssets.cs:6 | 26 | методы: FindShader |
| GlobalCultureInfo | class |  | GlobalCultureInfo.cs:4 | 9 | методы: SetDefaultCulture |
| GlobalSignId | struct | IEquatable<GlobalSignId> | GlobalSignId.cs:3 | 78 | методы: Equals, Equals, GetHashCode, ToString, FromStream |
| GSRequestData | class |  | GSRequestData.cs:3 | 45 | методы: GetGSData, GetInt, GetFloat, Add, AddNumber |
| IAssetManager | interface |  | AssetManagement/IAssetManager.cs:5 | 10 | интерфейс: AcquireAsset, AcquireAssetAsync, Cleanup |
| IFeatureSavedInPrefab | interface |  | IFeatureSavedInPrefab.cs:1 | 3 | интерфейс |
| IGameManager | interface |  | IGameManager.cs:4 | 72 | интерфейс: SetBlocksRPC, SetPropsRPC, SimpleRPC, SpawnBlockParticleEffect |
| IGamePrefsChangedListener | interface |  | IGamePrefsChangedListener.cs:1 | 4 | интерфейс: OnGamePrefChanged |
| IGameStatsChangedListener | interface |  | IGameStatsChangedListener.cs:1 | 4 | интерфейс: OnGameStatChanged |
| ILaunchPref | interface |  | ILaunchPref.cs:1 | 6 | интерфейс: TrySet |
| ILaunchPref | interface | ILaunchPref | ILaunchPref.cs:7 | 4 | интерфейс |
| InspectorReadOnlyAttribute | class | PropertyAttribute | InspectorReadOnlyAttribute.cs:3 | 3 |  |
| InstanceHandle | struct |  | AssetManagement/InstanceHandle.cs:5 | 47 | методы: Clone, Destroy, Release |
| LaunchPrefs | class |  | LaunchPrefs.cs:7 | 210 | методы: InitStart, InitEnd |
| LaunchPrefs.EnumParsers | class |  | LaunchPrefs.cs:30 | 7 |  |
| LaunchPrefs.LaunchPref | class | ILaunchPref | LaunchPrefs.cs:38 | 26 | методы: TrySet |
| LaunchPrefs.LaunchPref | class | LaunchPref, ILaunchPref<T> | LaunchPrefs.cs:65 | 46 | методы: TrySet |
| LaunchPrefs.LaunchPrefParser | delegate |  | LaunchPrefs.cs:9 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate bool LaunchPrefParser<T>(string  |
| LaunchPrefs.Parsers | class |  | LaunchPrefs.cs:12 | 17 |  |
| LaunchSceneScript | class | MonoBehaviour | LaunchSceneScript.cs:6 | 58 |  |
| LoadManager | class |  | LoadManager.cs:11 | 1258 | Асинхронная загрузка ассетов (Addressables/AssetBundle) |
| LoadManager.AddressableAssetHandle | class | IAssetHandle | LoadManager.cs:941 | 25 | методы: Copy, Release, ToString |
| LoadManager.AddressableAssetsRequestTask | class | AssetsRequestTask<T> | LoadManager.cs:623 | 156 | методы: Update, Load, LoadSync, Complete, CollectResults |
| LoadManager.AddressableRequestTask | class | AssetRequestTask<T> | LoadManager.cs:424 | 163 | методы: Load, LoadSync, Complete, GetHandle, Release |
| LoadManager.AssetBundleLoadTask | class | LoadTask | LoadManager.cs:105 | 36 | методы: Load, LoadSync, Complete |
| LoadManager.AssetBundleRequestTask | class | AssetRequestTask<T> | LoadManager.cs:301 | 122 | методы: Load, LoadSync, Complete |
| LoadManager.AssetRequestTask | class | LoadTask | LoadManager.cs:142 | 43 | методы: GetHandle, Release |
| LoadManager.AssetsRequestTask | class | LoadTask | LoadManager.cs:186 | 27 | методы: CollectResults |
| LoadManager.CompletionCallback | delegate |  | LoadManager.cs:13 | 1 | delegate: public delegate void CompletionCallback() |
| LoadManager.CoroutineTask | class | LoadTask | LoadManager.cs:780 | 51 | методы: Load, LoadSync, Update, Complete |
| LoadManager.DummyHandle | class | IAssetHandle | LoadManager.cs:967 | 13 | методы: Copy, Release |
| LoadManager.EmptyAddressableRequestTask | class | AddressableRequestTask<T> | LoadManager.cs:588 | 34 | методы: Load, LoadSync, Complete, Release, GetHandle |
| LoadManager.FileLoadCallback | delegate |  | LoadManager.cs:15 | 1 | delegate: public delegate void FileLoadCallback(byte[] _content) |
| LoadManager.FileLoadTask | class | LoadTask | LoadManager.cs:832 | 101 | методы: Load, LoadSync, Complete |
| LoadManager.IAssetHandle | interface |  | LoadManager.cs:934 | 6 | интерфейс: Copy, Release |
| LoadManager.LoadGroup | class |  | LoadManager.cs:17 | 41 |  |
| LoadManager.LoadTask | class | CustomYieldInstruction | LoadManager.cs:59 | 45 | методы: Load, LoadSync, Update, Complete, WaitForComplete |
| LoadManager.ResourceRequestTask | class | AssetRequestTask<T> | LoadManager.cs:214 | 86 | методы: Load, LoadSync, Complete |
| Localization | class |  | Localization.cs:10 | 775 | Локализация: Get(key), LoadPatchDictionaries (CSV модов), языки, форматирование |
| MainMenuMono | class | MonoBehaviour | MainMenuMono.cs:8 | 266 |  |
| OptionalParameterExtensions | class |  | OptionalParameterExtensions.cs:1 | 11 | методы: OrIfNullThen |
| OptionsVideoWindowMode | enum |  | OptionsVideoWindowMode.cs:1 | 5 | enum (2): Simplified, Detailed |
| ParsingConverters | class |  | ParsingConverters.cs:5 | 93 | методы: parseColor, parseColor32, parseStringList, parseInputAction, parseColorToColor32 |
| PreferenceTracker | class |  | PreferenceTracker.cs:3 | 182 | методы: Clone, CopyFrom, SetToolbelt, SetBag, SetEquipment |
| PrefType | enum |  | PrefType.cs:1 | 6 | enum (3): Float, Int, String |
| PublicizedFromAttribute | class | Attribute | PublicizedFromAttribute.cs:4 | 11 |  |
| ReflectionManager | class |  | ReflectionManager.cs:6 | 642 | методы: Create, ApplyOptions, Destroy, LightChanged, FrameUpdate |
| ReflectionManager.Options | struct |  | ReflectionManager.cs:41 | 21 |  |
| ReflectionManager.Probe | class |  | ReflectionManager.cs:8 | 16 |  |
| ReflectionManager.Sorter | class | IComparer<Probe> | ReflectionManager.cs:25 | 15 | методы: Compare |
| RoamingPrefs | class |  | RoamingPrefs.cs:4 | 105 | методы: Init, Destroy |
| SandboxOptionBoolean | class | BaseSandboxOption | SandboxOptions/SandboxOptionBoolean.cs:3 | 122 | методы: GetBoolValue, GetValue, SetValue, SetBool, IsChanged |
| SandboxOptionBoolean.DisabledOptionsOnValue | class |  | SandboxOptions/SandboxOptionBoolean.cs:5 | 18 |  |
| SandboxOptionCategory | class |  | SandboxOptions/SandboxOptionCategory.cs:3 | 6 |  |
| SandboxOptionFloat | class | BaseSandboxOption | SandboxOptions/SandboxOptionFloat.cs:3 | 134 | методы: GetFloatValue, GetIntValue, GetValue, SetValue, SetFloat |
| SandboxOptionFloat.DisabledOptionsOnValue | class |  | SandboxOptions/SandboxOptionFloat.cs:5 | 18 |  |
| SandboxOptionInt | class | BaseSandboxOption | SandboxOptions/SandboxOptionInt.cs:3 | 127 | методы: GetIntValue, GetFloatValue, GetValue, SetValue, SetInt |
| SandboxOptionInt.DisabledOptionsOnValue | class |  | SandboxOptions/SandboxOptionInt.cs:5 | 18 |  |
| SandboxOptionManager | class |  | SandboxOptions/SandboxOptionManager.cs:13 | 1950 | Песочничные опции (3.5) |
| SandboxOptionPreset | class |  | SandboxOptions/SandboxOptionPreset.cs:6 | 75 | методы: ForceShowOption |
| SandboxOptions | enum |  | SandboxOptions/SandboxOptions.cs:3 | 169 | enum (166): RangedDamage, MeleeDamage, BlockDamage, TerrainDamage, HeadshotMultiplier, CrouchSpeed… |
| SandboxOptionValueSet | class |  | SandboxOptions/SandboxOptionValueSet.cs:3 | 78 | методы: Init, GetValue, GetBoolValue, GetIntValue, GetFloatValue |
| SandboxOptionValueSet.DisplayOverride | class |  | SandboxOptions/SandboxOptionValueSet.cs:5 | 6 |  |
| SandboxOptionValueSetBool | class | SandboxOptionValueSet | SandboxOptions/SandboxOptionValueSetBool.cs:3 | 67 | методы: GetValue, GetBoolValue, GetBoolValue, GetBoolIndex, IsValidIndex |
| SandboxOptionValueSetFloat | class | SandboxOptionValueSet | SandboxOptions/SandboxOptionValueSetFloat.cs:3 | 87 | методы: GetValue, GetFloatValue, GetIntValue, GetFloatIndex, IsValidIndex |
| SandboxOptionValueSetInt | class | SandboxOptionValueSet | SandboxOptions/SandboxOptionValueSetInt.cs:3 | 76 | методы: GetValue, GetIntValue, GetIntIndex, IsValidIndex, GetValueCount |
| SdPlayerPrefs | class |  | SdPlayerPrefs.cs:3 | 165 | методы: GetFloat, GetFloat, SetFloat, GetInt, GetInt |
| ShowIfAttribute | class | PropertyAttribute | ShowIfAttribute.cs:4 | 13 |  |
| SingletonMonoBehaviour | class | MonoBehaviour | SingletonMonoBehaviour.cs:3 | 54 |  |
| SplashScreenScript | class | MonoBehaviour | SplashScreenScript.cs:7 | 83 |  |
| StockFileHashes | class |  | StockFileHashes.cs:4 | 292 | методы: HasStockXMLs |
| StockFileHashes.HashDef | struct |  | StockFileHashes.cs:6 | 7 |  |
| TimerEventData | class |  | TimerEventData.cs:1 | 33 | методы: HandleFullTimeFinished, HandleAlternateEvent, HandleClosed |
| TimerEventHandler | delegate |  | TimerEventHandler.cs:1 | 1 | delegate: public delegate void TimerEventHandler(TimerEventData _data) |
| TimeRotateObject | class | MonoBehaviour | TimeRotateObject.cs:3 | 29 |  |
| VersionAuthorizer | class | AuthorizerAbs | VersionAuthorizer.cs:4 | 19 | методы: Authorize |
| VersionInformation | class | IComparable<VersionInformation> | VersionInformation.cs:5 | 208 | методы: CompareTo, EqualsMinor, EqualsMajor, CompareToRunningBuild, TryParseSerializedString |
| VersionInformation.EGameReleaseType | enum |  | VersionInformation.cs:7 | 5 | enum (2): Alpha, V |
| VersionInformation.EVersionComparisonResult | enum |  | VersionInformation.cs:13 | 8 | enum (5): SameBuild, SameMinor, NewerMinor, OlderMinor, DifferentMajor |
| XuiBindComponentAttribute | class | Attribute | XuiBindComponentAttribute.cs:4 | 19 |  |
| XuiBindEventAttribute | class | Attribute | XuiBindEventAttribute.cs:4 | 14 |  |
| XuiBindingBoxWriterDelegate | delegate |  | XuiBindingBoxWriterDelegate.cs:1 | 1 | delegate: public delegate void XuiBindingBoxWriterDelegate(XUiController _controllerInstance, object |
| XuiBindingDelegate | delegate |  | XuiBindingDelegate.cs:1 | 1 | delegate: public delegate object XuiBindingDelegate(XUiController _controllerInstance) |
| XuiBindingNcalcFunctionAttribute | class | Attribute | XuiBindingNcalcFunctionAttribute.cs:4 | 21 |  |
| XuiBindParentAttribute | class | Attribute | XuiBindParentAttribute.cs:4 | 11 |  |
| XuiParsingConverterFromStringDelegate | delegate |  | XuiParsingConverterFromStringDelegate.cs:1 | 1 | delegate: public delegate bool XuiParsingConverterFromStringDelegate(string _inputValue, out object  |
| XuiParsingConverterTypeToTypeDelegate | delegate |  | XuiParsingConverterTypeToTypeDelegate.cs:1 | 1 | delegate: public delegate bool XuiParsingConverterTypeToTypeDelegate(object _inputValue, out object  |
| XuiParsingDelegate | delegate |  | XuiParsingDelegate.cs:1 | 1 | delegate: public delegate void XuiParsingDelegate(IXUiElement _targetInstance, object _value) |
| XuiXmlAttributeAttribute | class | Attribute | XuiXmlAttributeAttribute.cs:4 | 14 |  |
| XuiXmlAttributeConverterAttribute | class | Attribute | XuiXmlAttributeConverterAttribute.cs:4 | 5 |  |
| XuiXmlAttributeConvertersClassAttribute | class | Attribute | XuiXmlAttributeConvertersClassAttribute.cs:4 | 5 |  |
| XuiXmlBindingAttribute | class | Attribute | XuiXmlBindingAttribute.cs:4 | 11 |  |
