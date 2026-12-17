# 06. KEY API: сигнатуры ключевых классов (с номерами строк)

Формат строки: `строка · [access] сигнатура`. **access** — ОРИГИНАЛЬНЫЙ модификатор доступа из атрибута `[PublicizedFrom(...)]` (в декомпиле все члены выглядят `public`, т.к. сборка publicized): `pub`/`prot`/`int`/`priv`. Harmony находит методы по имени независимо от доступа. Файл: `src/<файл>`; быстрый просмотр: `sed -n "СТРОКА,+30p" src/Файл.cs | tr -d "\r"`.

Поля показаны только `const`/`static`/не-private. Полный перечень членов — `INDEX_members.tsv`.

Содержание: [ModManager](#modmanager), [Mod](#mod), [ModEvents](#modevents), [XmlPatcher](#xmlpatcher), [XmlPatchMethods](#xmlpatchmethods), [ReflectionHelpers](#reflectionhelpers), [WorldStaticData](#worldstaticdata), [DynamicProperties](#dynamicproperties), [EffectManager](#effectmanager), [MinEffectController](#mineffectcontroller), [MinEffectGroup](#mineffectgroup), [PassiveEffect](#passiveeffect), [MinEventParams](#mineventparams), [MinEventActionBase](#mineventactionbase), [MinEventActionTargetedBase](#mineventactiontargetedbase), [RequirementBase](#requirementbase), [TargetedCompareRequirementBase](#targetedcomparerequirementbase), [FastTags](#fasttags), [EntityBuffs](#entitybuffs), [BuffClass](#buffclass), [BuffValue](#buffvalue), [BuffManager](#buffmanager), [ItemClass](#itemclass), [ItemValue](#itemvalue), [ItemStack](#itemstack), [ItemAction](#itemaction), [ItemActionAttack](#itemactionattack), [ItemActionRanged](#itemactionranged), [ItemActionMelee](#itemactionmelee), [Inventory](#inventory), [Equipment](#equipment), [Recipe](#recipe), [CraftingManager](#craftingmanager), [ItemClassesFromXml](#itemclassesfromxml), [ItemClassBlock](#itemclassblock), [ItemClassArmor](#itemclassarmor), [ItemClassModifier](#itemclassmodifier), [TypedMetadataValue](#typedmetadatavalue), [LootManager](#lootmanager), [LootContainer](#lootcontainer), [TEFeatureStorage](#tefeaturestorage), [EntityLootContainer](#entitylootcontainer), [Entity](#entity), [EntityAlive](#entityalive), [EntityPlayer](#entityplayer), [EntityClass](#entityclass), [EntityFactory](#entityfactory), [EntityStats](#entitystats), [EntityPlayerLocal](#entityplayerlocal), [PlayerDataFile](#playerdatafile), [PersistentPlayerList](#persistentplayerlist), [Progression](#progression), [ProgressionClass](#progressionclass), [ProgressionValue](#progressionvalue), [Block](#block), [BlockValue](#blockvalue), [BlocksFromXml](#blocksfromxml), [TileEntity](#tileentity), [TileEntityComposite](#tileentitycomposite), [TEFeatureAbs](#tefeatureabs), [World](#world), [GameManager](#gamemanager), [GamePrefs](#gameprefs), [GameStats](#gamestats), [Localization](#localization), [GameRandom](#gamerandom), [Explosion](#explosion), [XUi](#xui), [XUiController](#xuicontroller), [XUiFromXml](#xuifromxml), [XUiC_ItemStack](#xuic_itemstack), [XUiC_ItemInfoWindow](#xuic_iteminfowindow), [XUiM_ItemStack](#xuim_itemstack), [XUiM_PlayerInventory](#xuim_playerinventory), [LocalPlayerUI](#localplayerui), [UIDisplayInfoManager](#uidisplayinfomanager), [NetPackage](#netpackage), [NetPackageManager](#netpackagemanager), [ConnectionManager](#connectionmanager), [SdtdConsole](#sdtdconsole), [ConsoleCmdAbstract](#consolecmdabstract), [ClientInfo](#clientinfo), [QuestClass](#questclass), [Quest](#quest), [QuestEventManager](#questeventmanager), [GameEventManager](#gameeventmanager), [GameEventActionSequence](#gameeventactionsequence), [EAIManager](#eaimanager), [EAIBase](#eaibase), [AIDirector](#aidirector)

### ModManager

`src/ModManager.cs:8-344` · 337 LOC · class · база: — · домен MODDING

Загрузка модов: LoadMods (папки Mods, ModInfo.xml, DLL, IModApi.InitMod), LoadPatchStuff (локализация, атласы), PatchModPathString (@modfolder), GetLoadedMods/ModLoaded/GetMod

**Поля**

- 30 · [priv] `public static readonly string ModsBasePathLegacy = ((Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXServer) ? (Appli`
- 33 · [priv] `public static readonly DictionaryList<string, Mod> loadedMods = new DictionaryList<string, Mod>()`
- 36 · [priv] `public static readonly List<Mod> failedMods = new List<Mod>()`
- 39 · [priv] `public static readonly Dictionary<string, AtlasManagerEntry> atlasManagers = new CaseInsensitiveStringDictionary<AtlasManagerEntry>()`
- 42 · [priv] `public static GameObject atlasesParentGo`
- 45 · [priv] `public static Shader defaultShader`
**Свойства**

- 48 · [pub] `public static string ModsBasePath {}`
**Методы**

- 57 · [priv] `public static void initModManager()`
- 62 · [pub] `public static void LoadMods()`
- 87 · [priv] `public static bool loadModsFromFolder(string _folder)`
- 124 · [pub] `public static bool ModLoaded(string _modName)`
- 129 · [pub] `public static Mod GetMod(string _modName, bool _onlyLoaded = false)`
- 138 · [pub] `public static List<Mod> GetLoadedMods()`
- 143 · [pub] `public static List<Mod> GetFailedMods(Mod.EModLoadState? _failureReason = null)`
- 160 · [pub] `public static List<Assembly> GetLoadedAssemblies()`
- 171 · [pub] `public static Mod GetModForAssembly(Assembly _asm)`
- 184 · [pub] `public static bool AnyConfigModActive()`
- 196 · [pub] `public static bool TryPatchModPathString(string _pathString, out string _modPath)`
- 228 · [pub] `public static string PatchModPathString(string _pathString)`
- 234 · [pub] `public static IEnumerator LoadPatchStuff(bool _isLoadingInGame)`
- 240 · [priv] `public static IEnumerator LoadUiAtlases(bool _isLoadingInGame)`
- 288 · [priv] `public static IEnumerator LoadLocalizations(bool _isLoadingInGame)`
- 314 · [pub] `public static void ModAtlasesDefaults(GameObject _parentGo, Shader _defaultShader)`
- 320 · [pub] `public static void RegisterAtlasManager(MultiSourceAtlasManager _atlasManager, bool _createdByMod, Shader _shader, Action<INGUIAtlas, bool> _onNewAtlasLoaded = null)`
- 325 · [pub] `public static MultiSourceAtlasManager GetAtlasManager(string _name)`
- 334 · [pub] `public static void GameEnded()`

### Mod

`src/Mod.cs:16-441` · 426 LOC · class · база: — · домен MODDING

Один мод: Name/Version/Path, LoadAssemblies, InitModCode (создаёт все IModApi), DetectContents (GameConfigMod), состояние EModLoadState

**Конструкторы**

- 156 · [priv] `public Mod()`
**Поля**

- 33 · [pub] `public readonly ReadOnlyCollection<Assembly> AllAssemblies`
- 35 · [priv] `public static readonly Regex nameValidationRegex = new Regex("^[0-9a-zA-Z_\\-]+$", RegexOptions.Compiled)`
**Свойства**

- 38 · [priv] `public EModLoadState LoadState {get}`
- 46 · [priv] `public string Path {get}`
- 54 · [priv] `public string FolderName {}`
- 63 · [priv] `[JsonProperty] [JsonConverter(typeof(TruncateStringSerializerConverter))] public string Name {get}`
- 73 · [priv] `[JsonProperty] [JsonConverter(typeof(TruncateStringSerializerConverter))] public string DisplayName {}`
- 84 · [priv] `[DefaultValue("")] [JsonProperty(NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.Ignore)] [JsonConverter(typeof(TruncateStr`
- 96 · [priv] `public string Author {}`
- 105 · [priv] `public Version Version {get}`
- 113 · [priv] `public string VersionString {get}`
- 121 · [priv] `[JsonProperty(NullValueHandling = NullValueHandling.Ignore)] [JsonConverter(typeof(TruncateStringSerializerConverter))] public string Website {}`
- 132 · [priv] `public bool SkipLoadingWithAntiCheat {get}`
- 140 · [priv] `public bool AntiCheatCompatible {get}`
- 148 · [priv] `public bool GameConfigMod {get}`
**Методы**

- 162 · [pub] `public bool LoadMod()`
- 183 · [priv] `public EModLoadState LoadAssemblies()`
- 230 · [priv] `public static Assembly loadAssembly(string _path)`
- 244 · [pub] `public bool InitModCode()`
- 293 · [pub] `public bool ContainsAssembly(Assembly _assembly)`
- 298 · [priv] `public void DetectContents()`
- 318 · [pub] `public static Mod LoadDefinitionFromFolder(string _path)`
- 343 · [priv] `public static Mod parseModInfoV2(string _modPath, string _folderName, XElement _xmlRoot)`
- 409 · [priv] `public static string getElementAttributeValue(string _folderName, XElement _xmlParent, string _elementName, bool _logNonExisting = true)`
- 430 · [priv] `public static Mod parseModInfoV1(string _modPath, string _folderName, string _modInfoFilename, XmlFile _xml)`
- 437 · [pub] `public override string ToString()`

### ModEvents

`src/ModEvents.cs:7-350` · 344 LOC · class · база: — · домен MODDING

События для кода модов: GameAwake, GameStartDone, PlayerSpawnedInWorld, EntityKilled, ChatMessage, SavePlayerData… (ModEvents.X.RegisterHandler)

**Поля**

- 307 · [pub] `public static readonly ModEvent<SGameFocusData> GameFocus = new ModEvent<SGameFocusData>("GameFocus")`
- 309 · [pub] `public static readonly ModEvent<SGameAwakeData> GameAwake = new ModEvent<SGameAwakeData>("GameAwake")`
- 311 · [pub] `public static readonly ModEvent<SGameStartingData> GameStarting = new ModEvent<SGameStartingData>("GameStarting")`
- 313 · [pub] `public static readonly ModEventInterruptible<SMainMenuOpeningData> MainMenuOpening = new ModEventInterruptible<SMainMenuOpeningData>("MainMenuOpening")`
- 315 · [pub] `public static readonly ModEvent<SMainMenuOpenedData> MainMenuOpened = new ModEvent<SMainMenuOpenedData>("MainMenuOpened")`
- 317 · [pub] `public static readonly ModEvent<SGameStartDoneData> GameStartDone = new ModEvent<SGameStartDoneData>("GameStartDone")`
- 319 · [pub] `public static readonly ModEvent<SCreateWorldDoneData> CreateWorldDone = new ModEvent<SCreateWorldDoneData>("CreateWorldDone")`
- 321 · [pub] `public static readonly ModEvent<SGameUpdateData> GameUpdate = new ModEvent<SGameUpdateData>("GameUpdate")`
- 323 · [pub] `public static readonly ModEvent<SWorldShuttingDownData> WorldShuttingDown = new ModEvent<SWorldShuttingDownData>("WorldShuttingDown")`
- 325 · [pub] `public static readonly ModEvent<SGameShutdownData> GameShutdown = new ModEvent<SGameShutdownData>("GameShutdown")`
- 327 · [pub] `public static readonly ModEvent<SServerRegisteredData> ServerRegistered = new ModEvent<SServerRegisteredData>("ServerRegistered")`
- 329 · [pub] `public static readonly ModEvent<SUnityUpdateData> UnityUpdate = new ModEvent<SUnityUpdateData>("UnityUpdate")`
- 331 · [pub] `public static readonly ModEventInterruptible<SPlayerLoginData> PlayerLogin = new ModEventInterruptible<SPlayerLoginData>("PlayerLogin")`
- 333 · [pub] `public static readonly ModEvent<SPlayerJoinedGameData> PlayerJoinedGame = new ModEvent<SPlayerJoinedGameData>("PlayerJoinedGame")`
- 335 · [pub] `public static readonly ModEvent<SPlayerSpawningData> PlayerSpawning = new ModEvent<SPlayerSpawningData>("PlayerSpawning")`
- 337 · [pub] `public static readonly ModEvent<SPlayerSpawnedInWorldData> PlayerSpawnedInWorld = new ModEvent<SPlayerSpawnedInWorldData>("PlayerSpawnedInWorld")`
- 339 · [pub] `public static readonly ModEvent<SPlayerDisconnectedData> PlayerDisconnected = new ModEvent<SPlayerDisconnectedData>("PlayerDisconnected")`
- 341 · [pub] `public static readonly ModEvent<SSavePlayerDataData> SavePlayerData = new ModEvent<SSavePlayerDataData>("SavePlayerData")`
- 343 · [pub] `public static readonly ModEventInterruptible<SGameMessageData> GameMessage = new ModEventInterruptible<SGameMessageData>("GameMessage")`
- 345 · [pub] `public static readonly ModEventInterruptible<SChatMessageData> ChatMessage = new ModEventInterruptible<SChatMessageData>("ChatMessage")`
- 347 · [pub] `public static readonly ModEvent<SCalcChunkColorsDoneData> CalcChunkColorsDone = new ModEvent<SCalcChunkColorsDoneData>("CalcChunkColorsDone")`
- 349 · [pub] `public static readonly ModEvent<SEntityKilledData> EntityKilled = new ModEvent<SEntityKilledData>("EntityKilled")`

### XmlPatcher

`src/XmlPatcher.cs:11-238` · 228 LOC · class · база: — · домен MODDING

Накладывает патчи модов на базовый XML (LoadAndPatchConfig, ApplyConditionalXmlBlocks, DumpPatchedXml)

**Конструкторы**

- 182 · [priv] `static XmlPatcher()`
**Поля**

- 28 · [pub] `public static readonly Dictionary<string, PatchMethodDefinition> XpathPatchMethods`
**Методы**

- 30 · [pub] `public static IEnumerator LoadAndPatchConfig(string _configName, Action<XmlFile> _callback)`
- 87 · [pub] `public static XmlFile ReadPatchXmlWithFixedModFolders(Mod _parentMod, string _file)`
- 103 · [pub] `public static bool PatchXml(XmlFile _xmlFile, XElement _containerElement, XmlFile _patchFile, Mod _patchingMod)`
- 123 · [pub] `public static IEnumerator ApplyConditionalXmlBlocks(string _xmlName, XmlFile _xmlFile, MicroStopwatch _timer, EEvaluator _evaluator, Action _errorCallback)`
- 153 · [priv] `public static bool singlePatch(XmlFile _targetFile, XElement _patchElement, XmlFile _patchFile, Mod _patchingMod)`
- 211 · [priv] `public static void addXmlFilePatchMethod(string _patchName, string _methodName, bool _requiresXpath = true)`
- 222 · [priv] `public static void addXmlFilePatchMethod(string _patchName, MethodInfo _method, bool _requiresXpath = true)`
- 232 · [priv] `public static void redeclarationLog(string _patchName, MethodInfo _newMethod)`

### XmlPatchMethods

`src/XmlPatchMethods.cs:10-500` · 491 LOC · class · база: — · домен MODDING

Реализация операций патча: append/prepend/insertAfter/insertBefore/remove/set/setattribute/removeattribute/csv/conditional/include

**Методы**

- 30 · [pub] `[XmlPatchMethod("append")] public static int AppendByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _patchingMod = n`
- 75 · [pub] `[XmlPatchMethod("prepend")] public static int PrependByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _patchingMod =`
- 120 · [pub] `[XmlPatchMethod("insertAfter")] public static int InsertAfterByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _patch`
- 147 · [pub] `[XmlPatchMethod("insertBefore")] public static int InsertBeforeByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _pat`
- 174 · [pub] `[XmlPatchMethod("remove")] public static int RemoveByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _patchingMod = n`
- 204 · [pub] `[XmlPatchMethod("set")] public static int SetByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _patchingMod = null)`
- 253 · [pub] `[XmlPatchMethod("setattribute")] public static int SetAttributeByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _pat`
- 284 · [pub] `[XmlPatchMethod("removeattribute")] public static int RemoveAttributeByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mo`
- 308 · [pub] `[XmlPatchMethod("csv")] public static int CsvOperationsByXPath(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _patchingMod`
- 456 · [pub] `[XmlPatchMethod("conditional", false)] public static int Conditional(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _patch`
- 475 · [pub] `[XmlPatchMethod("include", false)] public static int Include(XmlFile _targetFile, string _xpath, XElement _patchSourceElement, XmlFile _patchFile, Mod _patchingMod =`

### ReflectionHelpers

`src/ReflectionHelpers.cs:7-483` · 477 LOC · class · база: — · домен MODDING

Поиск типов по имени с префиксом (GetTypeWithPrefix), перебор типов во всех сборках включая моды (FindTypesImplementingBase), Instantiate

**Поля**

- 9 · [priv] `public static readonly char[] classnameEndMarkers = new char[2] { '`', ',' }`
**Методы**

- 12 · [pub] `public static void FindTypesImplementingBase(Type _searchType, Action<Type> _typeFoundCallback, bool _allowAbstract = false)`
- 77 · [pub] `public static T Instantiate<T>(Type _type) where T : class`
- 99 · [pub] `public static Type GetTypeWithPrefix(string _prefix, string _name)`
- 130 · [pub] `public static void FindTypesWithAttribute<T>(Action<Type, bool, T> _typeFoundCallback, bool _allowAbstract = false) where T : Attribute`
- 196 · [pub] `public static void GetMethodsWithAttribute<T>(Action<MethodInfo, bool, T> _methodFoundCallback) where T : Attribute`
- 265 · [pub] `public static void GetMethodsWithAttribute<T>(Type _containingType, Action<MethodInfo, bool, T> _methodFoundCallback, bool _declaredOnly = true, bool _allowInstance `
- 309 · [pub] `public static void GetPropertiesWithAttribute<T>(Type _containingType, Action<PropertyInfo, bool, T> _propertyFoundCallback, bool _declaredOnly = true, bool _allowIn`
- 353 · [pub] `public static void GetFieldsWithAttribute<T>(Type _containingType, Action<FieldInfo, bool, T> _fieldFoundCallback, bool _declaredOnly = true, bool _allowInstance = t`
- 397 · [pub] `public static bool MemberHasAttribute<T>(MemberInfo _memberInfo, Type _attributeType, out T _attribute, out bool _hasMultiple) where T : Attribute`
- 418 · [pub] `public static bool MethodCompatibleWithDelegate<TDelegateType>(MethodInfo _method, bool _openDelegate = false) where TDelegateType : Delegate`
- 423 · [pub] `public static bool MethodCompatibleWithDelegate(Type _delegateType, MethodInfo _method, bool _openDelegate = false)`
- 459 · [pub] `public static string GetAssemblyNameWithLocation(Assembly _assembly, string _manualLocation = null)`
- 474 · [pub] `public static MethodInfo GetMethodInfo(Expression<Action> _expression)`
- 479 · [pub] `public static MethodInfo GetMethodInfo(LambdaExpression _expression)`

### WorldStaticData

`src/WorldStaticData.cs:14-1020` · 1007 LOC · class · база: — · домен XML_LOADING

ГЛАВНЫЙ загрузчик статических данных: таблица xmlsToLoad (50 XML → загрузчик), Init, LoadAllXmlsCo, рассылка/приём XML клиентам, горячая перезагрузка

**Поля**

- 79 · [priv] `public const int cExplosionPrefabMax = 100`
- 82 · [pub] `public static bool LoadAllXmlsCoComplete`
- 84 · [priv] `public static readonly XmlLoadInfo[] xmlsToLoad = new XmlLoadInfo[50] { new XmlLoadInfo("events", _loadAtStartup: true, _sendToClients: true, EventsFromXml.Load, Eve`
- 142 · [pub] `public static Transform[] prefabExplosions`
- 144 · [priv] `public static bool bInitDone`
- 147 · [priv] `public static MeshDescriptionCollection meshDescCol`
- 150 · [priv] `public static bool isDediServer`
- 153 · [priv] `public static Coroutine receivedConfigsHandlerCoroutine`
- 156 · [priv] `public static int highestReceivedIndex = -1`
**Методы**

- 159 · [pub] `public static void InitSync(bool _bForce, bool _bDediServer, bool _cleanup = true, string[] _onlyXmls = null)`
- 169 · [pub] `public static IEnumerator Init(bool _bForce, bool _bDediServer, ProgressDelegate _progressDelegate, string[] _onlyXmls = null)`
- 251 · [priv] `public static IEnumerator LoadTextureAtlases()`
- 275 · [priv] `public static IEnumerator LoadMaterials(XmlFile _xmlFile)`
- 282 · [priv] `public static IEnumerator LoadBlocks(XmlFile _xmlFile)`
- 290 · [priv] `public static IEnumerator LoadMisc(XmlFile _xmlFile)`
- 298 · [priv] `public static void ReloadMisc(XmlFile _xmlFile)`
- 306 · [priv] `public static void ReloadItems(XmlFile _xmlFile)`
- 313 · [priv] `public static void ReloadItemsAppend(XmlFile _xmlFile)`
- 319 · [priv] `public static void ReloadItemModifiers(XmlFile _xmlFile)`
- 326 · [priv] `public static IEnumerator LoadItems(XmlFile _xmlFile)`
- 338 · [priv] `public static IEnumerator LoadItemsAppend(XmlFile _xmlFile)`
- 345 · [priv] `public static IEnumerator LateInitItems()`
- 354 · [priv] `public static IEnumerator LoadItemModifiers(XmlFile _xmlFile)`
- 360 · [priv] `public static IEnumerator LoadRecipes(XmlFile _xmlFile)`
- 401 · [priv] `public static void ReloadRecipes(XmlFile _xmlFile)`
- 408 · [priv] `public static IEnumerator LoadLoot(XmlFile _xmlFile)`
- 415 · [priv] `public static void ReloadLoot(XmlFile _xmlFile)`
- 422 · [priv] `public static IEnumerator LoadWeather(XmlFile _xmlFile)`
- 430 · [priv] `public static IEnumerator LoadSDCSArchetypes(XmlFile _xmlFile)`
- 437 · [priv] `public static IEnumerator LoadTraders(XmlFile _xmlFile)`
- 444 · [priv] `public static IEnumerator LoadNpc(XmlFile _xmlFile)`
- 451 · [priv] `public static IEnumerator LoadMusic(XmlFile _xmlFile)`
- 458 · [priv] `public static IEnumerator LoadUIDisplayInfo(XmlFile _xmlFile)`
- 465 · [priv] `public static IEnumerator LoadBiomes(XmlFile _xmlFile)`
- 472 · [priv] `public static IEnumerator LoadSpawning(XmlFile _xmlFile)`
- 479 · [priv] `public static void CleanupBlocks()`
- 487 · [priv] `public static void CleanupGamestages()`
- 494 · [priv] `public static void CleanupChallenges()`
- 500 · [priv] `public static void CleanupGameEvents()`
- 509 · [priv] `public static void CleanupTwitch()`
- 518 · [priv] `public static void CleanupTwitchEvents()`
- 527 · [priv] `public static void CleanupSpawning()`
- 534 · [pub] `public static void LoadPhysicsBodies()`
- 539 · [pub] `public static void SavePhysicsBodies()`
- 544 · [priv] `public static void LinkBuffs()`
- 549 · [pub] `public static void Cleanup(string _xmlNameContaining)`
- 561 · [pub] `public static void Cleanup()`
- 574 · [pub] `public static void QuitCleanup()`
- 578 · [pub] `public static void Reset(string _xmlNameContaining)`
- 604 · [priv] `public static IEnumerator cacheSingleXml(XmlLoadInfo _loadInfo, XmlFile _origXml, MemoryStream _memStream, DeflateOutputStream _zipStream)`
- 620 · [priv] `public static IEnumerator loadSingleXml(XmlLoadInfo _loadInfo, MemoryStream _memStream, DeflateOutputStream _zipStream)`
- 700 · [priv] `public static IEnumerator DumpPatchedXml(XmlLoadInfo _loadInfo, XmlFile _xmlFile, MicroStopwatch _timer)`
- 724 · [priv] `public static IEnumerator CachePatchedXml(XmlLoadInfo _loadInfo, XmlFile _xmlFile, MicroStopwatch _timer, MemoryStream _memStream, DeflateOutputStream _zipStream, Ac`
- 747 · [priv] `[Conditional("UNITY_GAMECORE")] [Conditional("UNITY_XBOXONE")] [Conditional("UNITY_PS4")] [Conditional("UNITY_PS5")] public static void CollectGarbage()`
- 757 · [pub] `public static IEnumerator LoadAllXmlsCo(bool _isStartup, ProgressDelegate _progressDelegate, string[] _onlyXmls = null)`
- 788 · [pub] `public static void ReloadAllXmlsSync()`
- 794 · [pub] `public static void SendXmlsToClient(ClientInfo _cInfo)`
- 806 · [pub] `public static void SaveXmlsToFolder(string _exportPath)`
- 836 · [priv] `public static XmlLoadInfo getLoadInfoForName(string _xmlName, out int _arrayIndex)`
- 852 · [pub] `public static void WaitForConfigsFromServer()`
- 861 · [priv] `public static IEnumerator handleReceivedConfigs()`
- 953 · [pub] `public static bool AllConfigsReceivedAndLoaded()`
- 958 · [pub] `public static void ReceivedConfigFile(string _name, byte[] _data)`
- 979 · [pub] `public static void UnloadMeshDescriptionTextureArrays(int _meshIndex)`
- 984 · [pub] `public static void ReloadTextureArrays()`
- 989 · [pub] `public static void ReloadInGameXML()`

### DynamicProperties

`src/DynamicProperties.cs:13-1137` · 1125 LOC · class · база: IMemoryPackable<DynamicProperties>, IMemoryPackFormatterRegister · домен XML_LOADING

Словарь <property name value [param1]> + <property class=…> (вложенные); GetString/GetInt/GetFloat/GetBool/Contains/GetParam1, CopyFrom — основа ItemClass/Block/EntityClass.Properties

**Конструкторы**

- 971 · [priv] `static DynamicProperties()`
**Поля**

- 33 · [pub] `[MemoryPackInclude] public Dictionary<string, string> Values = new Dictionary<string, string>()`
- 36 · [pub] `[MemoryPackInclude] public Dictionary<string, string> Params1 = new Dictionary<string, string>()`
- 39 · [pub] `[MemoryPackInclude] public Dictionary<string, string> Params2 = new Dictionary<string, string>()`
- 42 · [pub] `[MemoryPackInclude] public Dictionary<string, string> Data = new Dictionary<string, string>()`
- 45 · [pub] `[MemoryPackInclude] public Dictionary<string, DynamicProperties> Classes = new Dictionary<string, DynamicProperties>()`
- 48 · [pub] `[MemoryPackInclude] public Dictionary<string, List<Dictionary<string, string>>> Array = new Dictionary<string, List<Dictionary<string, string>>>()`
- 51 · [priv] `public const char PathAccessSeparator = '.'`
- 54 · [priv] `public static readonly char[] semicolonSeparator`
- 57 · [priv] `public static readonly char[] equalSeparator`
**Методы**

- 60 · [pub] `public Dictionary<string, string> ParseKeyData(string key)`
- 76 · [pub] `public static Dictionary<string, string> ParseData(string data)`
- 110 · [priv] `public static void ValidateKey(string _key)`
- 119 · [priv] `public DynamicProperties GetOrCreateClass(string _className)`
- 131 · [pub] `public DynamicProperties GetClass(string _className)`
- 140 · [pub] `public void SetValue(string _propName, string _value)`
- 146 · [pub] `public void SetValue(string _className, string _propName, string _value)`
- 151 · [pub] `public string GetValue(string _propName)`
- 160 · [pub] `public bool TryGetValue(string _propName, out string _value)`
- 166 · [pub] `public bool TryGetValue(string _className, string _propName, out string _value)`
- 177 · [pub] `public bool Contains(string _propName)`
- 183 · [pub] `public bool Contains(string _className, string _propName)`
- 189 · [pub] `public void SetParam1(string _propName, string _param1)`
- 206 · [pub] `public void SetParam1(string _className, string _propName, string _param1)`
- 211 · [pub] `public bool TryGetParam1(string _propName, out string _param1)`
- 217 · [pub] `public bool TryGetParam1(string _className, string _propName, out string _param1)`
- 228 · [pub] `public string GetParam1(string _propName)`
- 237 · [pub] `public bool GetBool(string _propName)`
- 247 · [pub] `public bool GetBool(string _className, string _propName)`
- 257 · [pub] `public float GetFloat(string _propName)`
- 267 · [pub] `public float GetFloat(string _className, string _propName)`
- 277 · [pub] `public int GetInt(string _propName)`
- 287 · [pub] `public int GetInt(string _className, string _propName)`
- 297 · [pub] `public string GetString(string _propName)`
- 306 · [pub] `public string GetString(string _className, string _propName)`
- 315 · [pub] `public bool Load(string _directory, string _name)`
- 332 · [pub] `public bool Save(string _rootNodeName, Stream stream)`
- 351 · [pub] `public bool Save(string _rootNodeName, string _path, string _name)`
- 365 · [priv] `public void toXml(XmlDocument _doc, XmlNode _parent)`
- 406 · [pub] `public void Add(XElement _propertyNode, bool _doValueReplace = false)`
- 411 · [pub] `public void AddArray(XElement _arrayNode)`
- 435 · [pub] `public void Parse(XElement elementProperty, bool _doValueReplace = false)`
- 494 · [pub] `public void Clear()`
- 503 · [pub] `public void ParseString(string _propName, ref string optionalValue)`
- 511 · [pub] `public void ParseString(string _className, string _propName, ref string optionalValue)`
- 519 · [pub] `public void ParseStringFloatDictWithSubStringKey(string _propName, char _propSeparator, Dictionary<string, string> _dict, ref Dictionary<string, float> optionalValue`
- 534 · [pub] `public IntRange TryParseRange(string _propName, IntRange defaultValue = default(IntRange))`
- 554 · [pub] `public FloatRange TryParseRange(string _propName, FloatRange defaultValue = default(FloatRange))`
- 574 · [pub] `public string GetLocalizedString(string _propName)`
- 583 · [pub] `public void ParseLocalizedString(string _propName, ref string optionalValue)`
- 591 · [pub] `public void ParseBool(string _propName, ref bool optionalValue)`
- 604 · [pub] `public void ParseByte(string _propName, ref byte optionalValue)`
- 617 · [pub] `public void ParseColor(string _propName, ref Color optionalValue)`
- 625 · [pub] `public void ParseColorHex(string _propName, ref Color optionalValue)`
- 633 · [pub] `public void ParseEnum<T>(string _propName, ref T optionalValue) where T : struct, IConvertible`
- 641 · [pub] `public void ParseFloat(string _propName, ref float optionalValue)`
- 654 · [pub] `public void ParseFloat(string _className, string _propName, ref float optionalValue)`
- 667 · [pub] `public static void ParseFloat(XElement _e, string _propName, ref float optionalValue)`
- 682 · [pub] `public void ParseInt(string _propName, ref int optionalValue)`
- 695 · [pub] `public void ParseInt(string _className, string _propName, ref int optionalValue)`
- 708 · [pub] `public void ParseVec(string _propName, ref Vector2 optionalValue)`
- 716 · [pub] `public void ParseVec(string _className, string _propName, ref Vector2 optionalValue)`
- 724 · [pub] `public void ParseVec(string _propName, ref Vector2 optionalValue, float _defaultValue)`
- 732 · [pub] `public void ParseVec(string _className, string _propName, ref Vector2 optionalValue, float _defaultValue)`
- 740 · [pub] `public void ParseVec(string _propName, ref Vector3 optionalValue)`
- 748 · [pub] `public void ParseVec(string _className, string _propName, ref Vector3 optionalValue)`
- 756 · [pub] `public void ParseVec(string _propName, ref Vector3 optionalValue, float _defaultValue)`
- 764 · [pub] `public void ParseVec(string _className, string _propName, ref Vector3 optionalValue, float _defaultValue)`
- 772 · [pub] `public void ParseVec(string _propName, ref Vector3i optionalValue)`
- 780 · [pub] `public void ParseVec(string _className, string _propName, ref Vector3i optionalValue)`
- 788 · [pub] `public void ParseVec(string _propName, ref float optionalValue1, ref float optionalValue2)`
- 798 · [pub] `public void ParseVec(string _className, string _propName, ref float optionalValue1, ref float optionalValue2)`
- 808 · [pub] `public void ParseVec(string _propName, ref float optionalValue1, ref float optionalValue2, ref float optionalValue3)`
- 819 · [pub] `public void ParseVec(string _className, string _propName, ref float optionalValue1, ref float optionalValue2, ref float optionalValue3)`
- 830 · [pub] `public void ParseVec(string _propName, ref float optionalValue1, ref float optionalValue2, ref float optionalValue3, ref float optionalValue4)`
- 842 · [pub] `public void ParseVec(string _className, string _propName, ref float optionalValue1, ref float optionalValue2, ref float optionalValue3, ref float optionalValue4)`
- 854 · [pub] `public void CopyFrom(DynamicProperties _other, HashSet<string> _exclude = null)`
- 872 · [priv] `public static HashSet<string> GetNestedExclusions(string _className, HashSet<string> _exclude)`
- 895 · [priv] `public static void copyDict(Dictionary<string, string> _source, Dictionary<string, string> _dest, HashSet<string> _exclude)`
- 907 · [priv] `public static bool copyKey(string _key, HashSet<string> _exclude)`
- 931 · [pub] `public string PrettyPrint()`
- 938 · [priv] `public void PrettyPrint(StringBuilder sb, string indent)`
- 979 · [pub] `[Preserve] public static void RegisterFormatter()`
- 1008 · [pub] `[Preserve] public static void Serialize(ref MemoryPackWriter writer, ref DynamicProperties? value)`
- 1025 · [pub] `[Preserve] public static void Deserialize(ref MemoryPackReader reader, ref DynamicProperties? value)`

### EffectManager

`src/EffectManager.cs:4-335` · 332 LOC · class · база: — · домен EFFECTS

Подсчёт пассивок: GetValue/ModifyValue(PassiveEffects, base, tags) собирает эффекты из EntityClass→предмет(+моды)→в руках→экипировка→прогрессия→челленджи→рецепт→верстак→баффы; итог = base*perc

**Поля**

- 60 · [pub] `public static FastEnumIntEqualityComparer<PassiveEffects> PassiveEffectsComparer = new FastEnumIntEqualityComparer<PassiveEffects>()`
- 62 · [priv] `public static int slotsQueriedFrame`
- 65 · [priv] `public static int slotsQueriedForEntity`
- 68 · [priv] `public static ItemStack[] slotsCached`
- 71 · [priv] `public static float cInfoStringBaseValue`
- 74 · [priv] `public static float cInfoStringPercValue`
**Методы**

- 77 · [pub] `public static float GetValue(PassiveEffects _passiveEffect, ItemValue _originalItemValue = null, float _originalValue = 0f, EntityAlive _entity = null, Recipe _recip`
- 194 · [pub] `public static float GetItemValue(PassiveEffects _passiveEffect, ItemValue _originalItemValue, float _originalValue = 0f)`
- 205 · [pub] `public static float GetDisplayValues(PassiveEffects _passiveEffect, out float baseValueChange, out float percValueMultiplier, ItemValue _originalItemValue = null, fl`
- 267 · [pub] `public static string GetInfoString(PassiveEffects _gAttribute, ItemValue _itemValue, EntityAlive _ea = null, float modAmount = 0f)`
- 272 · [pub] `public static string GetColoredInfoString(PassiveEffects _passiveEffect, ItemValue _itemValue, EntityAlive _ea = null)`
- 278 · [pub] `public static List<ModifierValuesAndSources> GetValuesAndSources(PassiveEffects _passiveEffect, ItemValue _originalItemValue = null, float _originalValue = 0f, Entit`

### MinEffectController

`src/MinEffectController.cs:5-197` · 193 LOC · class · база: — · домен EFFECTS

Контейнер эффектов (список MinEffectGroup) одного владельца (предмет/бафф/перк/блок/сущность); ParseXml, ModifyValue, FireEvent

**Поля**

- 19 · [pub] `public List<MinEffectGroup> EffectGroups`
- 21 · [pub] `public HashSet<PassiveEffects> PassivesIndex`
- 23 · [pub] `public SourceParentType ParentType`
- 25 · [pub] `public object ParentPointer = -1`
**Методы**

- 27 · [pub] `public bool IsOwnerTiered()`
- 39 · [pub] `public void ModifyValue(EntityAlive _self, PassiveEffects _effect, ref float _base_value, ref float _perc_value, float _level = 0f, FastTags<TagGroup.Global> _tags =`
- 65 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, E`
- 76 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _eventParms)`
- 85 · [pub] `public bool HasEvents()`
- 97 · [pub] `public bool HasTrigger(MinEventTypes _eventType)`
- 109 · [pub] `public void AddEffectGroup(MinEffectGroup item, int _order = 0, bool _extends = false)`
- 150 · [pub] `public static MinEffectController ParseXml(XElement _element, XElement _elementToExtend = null, SourceParentType _type = SourceParentType.None, object _parentPointer`

### MinEffectGroup

`src/MinEffectGroup.cs:5-189` · 185 LOC · class · база: — · домен EFFECTS

Одна <effect_group>: passive_effect + triggered_effect + requirement(s); атрибут tiered/name

**Конструкторы**

- 22 · [pub] `public MinEffectGroup()`
**Поля**

- 7 · [pub] `public RequirementGroup Requirements`
- 9 · [pub] `public List<PassiveEffect> PassiveEffects`
- 14 · [pub] `public List<EffectGroupDescription> EffectDescriptions`
- 16 · [pub] `public CaseInsensitiveStringDictionary<EffectDisplayValue> EffectDisplayValues`
- 18 · [pub] `public bool OwnerTiered`
- 20 · [pub] `public List<PassiveEffects> PassivesIndices`
**Методы**

- 33 · [pub] `public void ModifyValue(MinEventParams _params, EntityAlive _self, PassiveEffects _effect, ref float _base_value, ref float _perc_value, float level, FastTags<TagGro`
- 50 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSource, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, Mi`
- 77 · [pub] `public IReadOnlyList<MinEventActionBase> GetTriggeredEffects(MinEventTypes _eventType)`
- 86 · [pub] `public void AddTriggeredEffect(MinEventActionBase triggeredEffect)`
- 97 · [pub] `public bool HasEvents()`
- 102 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _eventParms)`
- 123 · [priv] `public bool canRun(MinEventParams _params)`
- 133 · [pub] `public bool HasTrigger(MinEventTypes _eventType)`
- 138 · [pub] `public static MinEffectGroup ParseXml(XElement _element)`
- 184 · [pub] `public static void AddPassiveEffectToGroup(MinEffectGroup _effectGroup, PassiveEffect _pe)`

### PassiveEffect

`src/PassiveEffect.cs:5-698` · 694 LOC · class · база: — · домен EFFECTS

<passive_effect name operation value level tier tags …>; операции base_set/base_add/base_subtract/perc_set/perc_add/perc_subtract; ParsePassiveEffect, ModifyValue

**Поля**

- 18 · [pub] `public PassiveEffects Type`
- 20 · [pub] `public ValueModifierTypes Modifier`
- 22 · [pub] `public string[] CVarValues`
- 24 · [pub] `public float[] Values`
- 26 · [pub] `public float[] Levels`
- 28 · [pub] `public RequirementGroup Requirements`
- 30 · [pub] `public FastTags<TagGroup.Global> Tags`
- 32 · [pub] `public bool MatchAnyTags = true`
- 34 · [pub] `public bool InvertTagCheck`
**Методы**

- 36 · [pub] `public void ModifyValue(EntityAlive _ea, float _level, ref float _base_value, ref float _perc_value, FastTags<TagGroup.Global> _tags = default(FastTags<TagGroup.Glob`
- 58 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSource, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, Mi`
- 101 · [pub] `public bool RequirementsMet(MinEventParams _params)`
- 114 · [priv] `public bool hasMatchingTag(FastTags<TagGroup.Global> _tags)`
- 144 · [pub] `public static PassiveEffect ParsePassiveEffect(XElement _element)`
- 291 · [pub] `public static PassiveEffect CreateEmptyPassiveEffect(PassiveEffects type)`
- 300 · [pub] `public void AddColoredInfoStrings(ref List<string> _infoList, float _level = -1f)`
- 322 · [priv] `public static void ModValue(ValueModifierTypes _modifier, float _level, ref float _base_value, ref float _perc_value, float[] _levels, float[] _values, float _multip`
- 551 · [prot] `public static bool InLevelRange(float _level, float _min, float _max)`
- 561 · [priv] `public string GetDisplayValue(float _level, float _base_value = 0f, float _perc_value = 1f, float _multiplier = 1f)`

### MinEventParams

`src/MinEventParams.cs:4-83` · 80 LOC · class · база: — · домен EFFECTS

Контекст события (Self, Other, ItemValue, Buff, tags, DamageResponse…) для требований и действий

**Поля**

- 6 · [pub] `public static MinEventParams CachedEventParam = new MinEventParams()`
- 8 · [pub] `public MinEffectController.SourceParentType ParentType`
- 10 · [pub] `public ITileEntity TileEntity`
- 12 · [pub] `public EntityAlive Self`
- 14 · [pub] `public EntityAlive Instigator`
- 16 · [pub] `public EntityAlive Other`
- 18 · [pub] `public EntityAlive[] Others`
- 20 · [pub] `public ItemValue ItemValue`
- 22 · [pub] `public ItemActionData ItemActionData`
- 24 · [pub] `public ItemInventoryData ItemInventoryData`
- 26 · [pub] `public Vector3 StartPosition`
- 28 · [pub] `public Vector3 Position`
- 30 · [pub] `public Transform Transform`
- 32 · [pub] `public BuffValue Buff`
- 34 · [pub] `public BlockValue BlockValue`
- 36 · [pub] `public PropRef PropRef`
- 38 · [pub] `public PropValue PropValue`
- 40 · [pub] `public PrefabInstance POI`
- 42 · [pub] `public Bounds Area`
- 44 · [pub] `public BiomeDefinition Biome`
- 46 · [pub] `public FastTags<TagGroup.Global> Tags`
- 48 · [pub] `public DamageResponse DamageResponse`
- 50 · [pub] `public ProgressionValue ProgressionValue`
- 52 · [pub] `public Challenge Challenge`
- 54 · [pub] `public int Seed`
- 56 · [pub] `public bool IsLocal`
**Методы**

- 58 · [pub] `public static void CopyTo(MinEventParams _source, MinEventParams _destination)`

### MinEventActionBase

`src/MinEventActionBase.cs:6-76` · 71 LOC · class · база: IMinEventAction · домен EFFECTS

База действий <triggered_effect action=…>; ParseAction резолвит класс MinEventAction+Имя; Execute/CanExecute

**Поля**

- 9 · [pub] `public MinEventTypes EventType`
- 11 · [pub] `public float Delay`
- 13 · [prot] `public RequirementGroup Requirements`
**Методы**

- 16 · [pub] `public virtual void GetInfoStrings(ref List<string> list)`
- 22 · [pub] `public virtual void Execute(MinEventParams _params)`
- 26 · [pub] `public virtual bool CanExecute(MinEventTypes _eventType, MinEventParams _params)`
- 35 · [pub] `public virtual bool ParseXmlAttribute(XAttribute _attribute)`
- 51 · [pub] `public static MinEventActionBase ParseAction(XElement _element)`
- 73 · [pub] `public virtual void ParseXMLPostProcess()`

### MinEventActionTargetedBase

`src/MinEventActionTargetedBase.cs:5-328` · 324 LOC · class · база: MinEventActionBase · домен EFFECTS

База действий с target= (self/other/selfAOE/otherAOE/…) и tags

**Поля**

- 17 · [prot] `public static FastTags<TagGroup.Global> ally = FastTags<TagGroup.Global>.Parse("ally")`
- 20 · [prot] `public static FastTags<TagGroup.Global> party = FastTags<TagGroup.Global>.Parse("party")`
- 23 · [prot] `public static FastTags<TagGroup.Global> enemy = FastTags<TagGroup.Global>.Parse("enemy")`
- 26 · [pub] `public TargetTypes targetType`
- 28 · [prot] `public FastTags<TagGroup.Global> targetTags = FastTags<TagGroup.Global>.none`
- 31 · [prot] `public List<EntityAlive> targets = new List<EntityAlive>()`
- 34 · [prot] `public float maxRange`
**Методы**

- 40 · [pub] `public override bool CanExecute(MinEventTypes _eventType, MinEventParams _params)`
- 159 · [pub] `public override bool ParseXmlAttribute(XAttribute _attribute)`
- 180 · [priv] `public bool singleTargetCheck(MinEventParams _tempParams)`
- 190 · [priv] `public bool isValidTarget(EntityAlive _self, EntityAlive _other)`

### RequirementBase

`src/RequirementBase.cs:5-243` · 239 LOC · class · база: IRequirement · домен EFFECTS

База <requirement name=…>; ParseRequirement резолвит класс по ТОЧНОМУ имени (Type.GetType); "!Имя" = инверсия; IsValid(MinEventParams)

**Поля**

- 31 · [prot] `public static readonly char[] commaSeparator = new char[1] { ',' }`
- 34 · [prot] `public OperationTypes operation`
- 37 · [prot] `public string cvarName`
- 40 · [pub] `public bool invert`
- 42 · [prot] `public float value`
- 45 · [pub] `public string Description`
**Методы**

- 47 · [pub] `public virtual bool IsValid(MinEventParams _params)`
- 56 · [pub] `public string GetDescription()`
- 61 · [pub] `public void SetDescription(string desc)`
- 66 · [pub] `public virtual void GetInfoStrings(ref List<string> list)`
- 70 · [pub] `public virtual bool ParseXAttribute(XAttribute _attribute)`
- 101 · [prot] `public static bool compareValues(float _valueA, OperationTypes _operation, float _valueB)`
- 135 · [pub] `public static IRequirement ParseRequirement(XElement _element)`
- 166 · [pub] `public static RequirementGroup ParseRequirementGroup(XElement _element)`
- 229 · [pub] `public string GetInfoString()`

### TargetedCompareRequirementBase

`src/TargetedCompareRequirementBase.cs:3-57` · 55 LOC · class · база: RequirementBase · домен EFFECTS

База требований с target/operation/value (GTE, LT, E…)

**Поля**

- 13 · [prot] `public TargetTypes targetType`
- 16 · [prot] `public EntityAlive target`
**Методы**

- 19 · [pub] `public override bool IsValid(MinEventParams _params)`
- 47 · [pub] `public override bool ParseXAttribute(XAttribute _attribute)`

### FastTags

`src/FastTags.cs:5-658` · 654 LOC · struct · база: — · домен EFFECTS

Битовые теги (struct FastTags<TagGroup.Global>): Parse("a,b"), Test_AnySet/Test_AllSet — вся логика tags= в предметах/пассивках

**Конструкторы**

- 65 · [priv] `public FastTags(ulong[] _bits)`
- 72 · [priv] `public FastTags(int _singleBit)`
- 79 · [pub] `public FastTags(FastTags<TTagGroup> _ft)`
**Поля**

- 7 · [pub] `public static readonly FastTags<TTagGroup> none = new FastTags<TTagGroup>(null)`
- 9 · [priv] `public static FastTags<TTagGroup> allInternal = new FastTags<TTagGroup>(new ulong[6] { 18446744073709551615uL, 18446744073709551615uL, 18446744073709551615uL, 184467`
- 12 · [priv] `public const int cNumBitsPerField = 64`
- 15 · [priv] `public const int cFieldShift = 6`
- 18 · [priv] `public static readonly CaseInsensitiveStringDictionary<int> tags = new CaseInsensitiveStringDictionary<int>()`
- 21 · [priv] `public static readonly Dictionary<int, string> bitTags = new Dictionary<int, string>()`
- 24 · [priv] `public static int next`
- 33 · [priv] `public static readonly List<ulong> maskList = new List<ulong>()`
- 36 · [priv] `public static readonly char[] tagSeparator = new char[1] { ',' }`
**Свойства**

- 39 · [pub] `public static FastTags<TTagGroup> all => ...`
- 41 · [pub] `public bool IsEmpty {get}`
**Методы**

- 93 · [pub] `public static FastTags<TTagGroup> Parse(string _str)`
- 119 · [pub] `public static int GetBit(string _tag)`
- 142 · [priv] `public static void SetBit(int _bit, ulong[] _extended)`
- 149 · [pub] `public static FastTags<TTagGroup> GetTag(string _tag)`
- 154 · [pub] `public static FastTags<TTagGroup> CombineTags(FastTags<TTagGroup> _tags1, FastTags<TTagGroup> _tags2)`
- 159 · [pub] `public static FastTags<TTagGroup> CombineTags(FastTags<TTagGroup> _tags1, FastTags<TTagGroup> _tags2, FastTags<TTagGroup> _tags3)`
- 200 · [pub] `public static FastTags<TTagGroup> CombineTags(FastTags<TTagGroup> _tags1, FastTags<TTagGroup> _tags2, FastTags<TTagGroup> _tags3, FastTags<TTagGroup> _tags4)`
- 252 · [pub] `public static void CombineTags(FastTags<TTagGroup> _tags1, FastTags<TTagGroup> _tags2, FastTags<TTagGroup> _tags3, FastTags<TTagGroup> _tags4, ref FastTags<TTagGroup`
- 316 · [pub] `public List<string> GetTagNames()`
- 347 · [pub] `public bool Test_AnySet(FastTags<TTagGroup> _other)`
- 372 · [pub] `public bool Test_AllSet(FastTags<TTagGroup> _other)`
- 410 · [pub] `public bool Test_Bit(int _bitNum)`
- 432 · [priv] `public bool Test_IsOnlyBit(int _bitNum)`
- 467 · [pub] `public bool Equals(FastTags<TTagGroup> _other)`
- 514 · [pub] `public FastTags<TTagGroup> Remove(FastTags<TTagGroup> _tagsToRemove)`
- 644 · [pub] `public override string ToString()`
**Операторы**

- 555 · [pub] `public static FastTags<TTagGroup> operator |(FastTags<TTagGroup> _a, FastTags<TTagGroup> _b)`
- 611 · [pub] `public static FastTags<TTagGroup> operator &(FastTags<TTagGroup> _a, FastTags<TTagGroup> _b)`

### EntityBuffs

`src/EntityBuffs.cs:7-757` · 751 LOC · class · база: — · домен BUFFS

Баффы и CVar-ы сущности: AddBuff/RemoveBuff/GetCustomVar/SetCustomVar/AddCustomVar, обновление, синхронизация по сети (префиксы CVar: _ и . не синхронизируются, % синхронизируется принудительно)

**Конструкторы**

- 43 · [pub] `public EntityBuffs(EntityAlive _parent)`
**Поля**

- 19 · [pub] `public static byte Version = 3`
- 21 · [pub] `public EntityAlive parent`
- 23 · [pub] `public List<BuffValue> ActiveBuffs`
- 34 · [priv] `public static FastTags<TagGroup.Global> physicalDamageTypes = FastTags<TagGroup.Global>.Parse("piercing,bashing,slashing,crushing,none,corrosive,barbedwire")`
- 37 · [priv] `public static FastTags<TagGroup.Global> infection = FastTags<TagGroup.Global>.Parse("infection")`
**Методы**

- 52 · [pub] `public void Tick()`
- 121 · [pub] `public void ModifyValue(PassiveEffects _effect, ref float _value, ref float _perc_val, FastTags<TagGroup.Global> _tags)`
- 134 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, P`
- 147 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _params)`
- 160 · [pub] `public void FireEvent(MinEventTypes _eventType, BuffClass _buffClass, MinEventParams _params)`
- 165 · [pub] `public BuffStatus AddBuff(string _name, int _instigatorId = -1, bool _netSync = true, bool _fromElectrical = false, float _buffDuration = -1f, string _instigatorItem`
- 170 · [pub] `public BuffStatus AddBuff(string _name, Vector3i _instigatorPos, int _instigatorId = -1, bool _netSync = true, bool _fromElectrical = false, float _buffDuration = -1`
- 280 · [priv] `public void AddBuffNetwork(string _name, float _duration, Vector3i _instigatorPos, int _instigatorId = -1, string _instigatorItemName = null)`
- 294 · [pub] `public void RemoveBuff(string _name, int _instigatorId = -1, bool _netSync = true)`
- 317 · [priv] `public void RemoveBuffNetwork(string _name, int _instigatorId)`
- 331 · [pub] `public void SetBuff(string _name, bool _isAdd)`
- 343 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool HasBuff(string _name)`
- 349 · [pub] `public bool HasBuffByTag(FastTags<TagGroup.Global> _tags)`
- 362 · [pub] `public BuffValue GetBuff(string _buffName)`
- 385 · [pub] `public void OnDeath(EntityAlive _entityThatKilledMe, ItemValue _itemThatKilledMe, bool _blockKilledMe, FastTags<TagGroup.Global> _damageTypeTags)`
- 466 · [pub] `public void RemoveBuffsByTag(FastTags<TagGroup.Global> tags)`
- 479 · [pub] `public void RemoveDeathBuffs(FastTags<TagGroup.Global> excludeTags)`
- 492 · [pub] `public void AddCustomVar(string _name, float _initialValue)`
- 497 · [pub] `public void RemoveCustomVar(string _name)`
- 509 · [pub] `public void SetCustomVar(string _name, float _value, bool _netSync = true, CVarOperation _operation = CVarOperation.set, bool _forceSendToClients = false)`
- 558 · [pub] `public void SetCustomVarNetwork(string _name, float _value, CVarOperation _operation = CVarOperation.set)`
- 570 · [pub] `public bool HasCustomVar(string _name)`
- 575 · [pub] `public float GetCustomVar(string _name)`
- 584 · [pub] `public static int GetCustomVarId(string _name)`
- 589 · [pub] `public void IncrementCustomVar(string _name, float _amount)`
- 594 · [pub] `public int CountCustomVars()`
- 599 · [pub] `public IEnumerable<KeyValuePair<string, float>> EnumerateCustomVars(string searchString = null, bool startsWith = false)`
- 621 · [pub] `public void TrackCustomVar(string _name, bool _isTracked)`
- 642 · [pub] `public bool HasImmunity(BuffClass _buffClass)`
- 660 · [priv] `public void removeBuff(BuffValue _buffValue)`
- 666 · [pub] `public void Write(PooledBinaryWriter _bw, bool _netSync = false)`
- 698 · [pub] `public void Read(PooledBinaryReader _br)`
- 742 · [pub] `public void UnPauseAll()`
- 750 · [pub] `public void ClearBuffClassLinks()`

### BuffClass

`src/BuffClass.cs:5-162` · 158 LOC · class · база: — · домен BUFFS

Описание бафа из buffs.xml (duration, stack_type, effects, tags, display_*)

**Конструкторы**

- 96 · [pub] `public BuffClass(string _name = "")`
**Поля**

- 19 · [pub] `public string Name`
- 21 · [pub] `public string LocalizedName`
- 23 · [pub] `public string Description`
- 25 · [pub] `public string DescriptionKey`
- 27 · [pub] `public string Tooltip`
- 29 · [pub] `public string TooltipKey`
- 31 · [pub] `public string Icon`
- 33 · [pub] `public string DisplayValueCVar`
- 35 · [pub] `public string DisplayValueKey`
- 37 · [pub] `public CVarDisplayFormat DisplayValueFormat`
- 39 · [pub] `public Color IconColor`
- 41 · [pub] `public bool IconBlink`
- 43 · [pub] `public EnumEntityUINotificationDisplayMode DisplayType`
- 45 · [pub] `public RequirementGroup Requirements`
- 47 · [pub] `public MinEffectController Effects`
- 49 · [pub] `public bool Hidden`
- 51 · [pub] `public bool ShowOnHUD = true`
- 53 · [pub] `public bool AllowInEditor`
- 55 · [pub] `public EnumGameStats RequiredGameStat = EnumGameStats.Last`
- 63 · [pub] `public int UpdateRateTicks = 20`
- 65 · [pub] `public EnumDamageTypes DamageType`
- 67 · [pub] `public EnumDamageSource DamageSource`
- 69 · [pub] `public BuffEffectStackTypes StackType`
- 71 · [pub] `public bool RemoveOnDeath = true`
- 73 · [pub] `public FastTags<TagGroup.Global> NameTag`
- 75 · [pub] `public FastTags<TagGroup.Global> Tags = FastTags<TagGroup.Global>.none`
**Свойства**

- 77 · [pub] `public float DurationMax {set}`
- 94 · [pub] `public float InitialDurationMax => ...`
**Методы**

- 112 · [pub] `public void Tick(BuffValue _ev)`
- 121 · [pub] `public void ModifyValue(EntityAlive _self, PassiveEffects _effect, BuffValue _bv, ref float _base_value, ref float _perc_value, FastTags<TagGroup.Global> _tags)`
- 133 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, E`
- 145 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _params)`
- 153 · [priv] `public bool canRun(MinEventParams _params)`

### BuffValue

`src/BuffValue.cs:4-329` · 326 LOC · class · база: — · домен BUFFS

Экземпляр бафа на сущности (BuffClass, время, стаки, статус)

**Конструкторы**

- 232 · [pub] `public BuffValue()`
- 236 · [pub] `public BuffValue(string _buffEffectGroupId, Vector3i _instigatorPos, int _instigatorId = -1, BuffClass _buffClass = null)`
**Поля**

- 21 · [pub] `public string InstigatorItemName`
**Свойства**

- 44 · [pub] `public BuffClass BuffClass {get}`
- 56 · [pub] `public bool Remove {set}`
- 76 · [pub] `public bool Finished {set}`
- 96 · [pub] `public bool Started {set}`
- 116 · [pub] `public bool Invalid {set}`
- 136 · [pub] `public bool Update {set}`
- 156 · [pub] `public bool Paused {set}`
- 176 · [pub] `public int StackEffectMultiplier {get; set}`
- 188 · [pub] `public float DurationInSeconds {}`
- 197 · [pub] `public uint DurationInTicks {set}`
- 211 · [pub] `public string BuffName => ...`
- 213 · [pub] `public int InstigatorId => ...`
- 215 · [pub] `public Vector3i InstigatorPos => ...`
**Методы**

- 217 · [pub] `public void DurationTick()`
- 227 · [pub] `public void DurationTriggerUpdate()`
- 255 · [pub] `public void ClearBuffClassLink()`
- 260 · [priv] `public void cacheBuffClassPointer()`
- 269 · [pub] `public void Tick()`
- 282 · [pub] `public void Write(PooledBinaryWriter _bw)`
- 293 · [pub] `public void Read(PooledBinaryReader _br, int _version)`

### BuffManager

`src/BuffManager.cs:1-24` · 24 LOC · class · база: — · домен BUFFS

Реестр BuffClass по имени (Buffs dict), GetBuff/AddBuff, Cleanup

**Поля**

- 3 · [pub] `public static CaseInsensitiveStringDictionary<BuffClass> Buffs`
**Методы**

- 5 · [pub] `public static void Cleanup()`
- 14 · [pub] `public static void AddBuff(BuffClass _buffClass)`
- 19 · [pub] `public static BuffClass GetBuff(string _name)`

### ItemClass

`src/ItemClass.cs:12-2506` · 2495 LOC · class · база: ItemData · домен ITEMS

Определение предмета (items.xml): Properties(DynamicProperties), Actions[], Effects, Stacknumber, Tags, GetIconTint(ItemValue) [virtual], GetItemName/Description, статические list/nameToItem (GetItem(name), GetForId), GSStatsParseXml

**Конструкторы**

- 596 · [pub] `public ItemClass()`
**Поля**

- 55 · [pub] `public static readonly FastTags<TagGroup.Global> EatDistractionTag = FastTags<TagGroup.Global>.GetTag("eat")`
- 57 · [pub] `public static readonly FastTags<TagGroup.Global> RequiresContactDistractionTag = FastTags<TagGroup.Global>.GetTag("requires_contact")`
- 59 · [pub] `public static string PropSoundIdle = "SoundIdle"`
- 61 · [pub] `public static string PropSoundDestroy = "SoundDestroy"`
- 63 · [pub] `public static string PropSoundJammed = "SoundJammed"`
- 65 · [pub] `public static string PropSoundHolster = "SoundHolster"`
- 67 · [pub] `public static string PropSoundUnholster = "SoundUnholster"`
- 69 · [pub] `public static string PropSoundStick = "SoundStick"`
- 71 · [pub] `public static string PropSoundTick = "SoundTick"`
- 73 · [pub] `public static string PropSoundPickup = "SoundPickup"`
- 75 · [pub] `public static string PropSoundPlace = "SoundPlace"`
- 77 · [pub] `public static string PropSoundImpactHit = "SoundImpactHit"`
- 79 · [pub] `public static string PropSoundImpactGraze = "SoundImpactGraze"`
- 81 · [pub] `public static string PropHasReloadAnim = "HasReloadAnim"`
- 83 · [pub] `public static string PropFuelValue = "FuelValue"`
- 85 · [pub] `public static string PropWeight = "Weight"`
- 87 · [pub] `public static string PropMoldTarget = "MoldTarget"`
- 89 · [pub] `public static string PropSmell = "Smell"`
- 91 · [pub] `public static string PropLightSource = "LightSource"`
- 93 · [pub] `public static string PropLightValue = "LightValue"`
- 95 · [pub] `public static string PropMatEmission = "MatEmission"`
- 97 · [pub] `public static string PropActivateObject = "ActivateObject"`
- 99 · [pub] `public static string PropThrowableDecoy = "ThrowableDecoy"`
- 101 · [pub] `public static string PropGroupName = "Group"`
- 103 · [pub] `public static string PropCritChance = "CritChance"`
- 105 · [pub] `public static string PropCustomIcon = "CustomIcon"`
- 107 · [pub] `public static string PropCustomIconTint = "CustomIconTint"`
- 109 · [pub] `public static string PropPartType = "PartType"`
- 111 · [pub] `public static string PropImageEffectOnActive = "ImageEffectOnActive"`
- 113 · [pub] `public static string PropPlaySoundOnActive = "PlaySoundOnActive"`
- 115 · [pub] `public static string PropActive = "Active"`
- 117 · [pub] `public static string PropAlwaysActive = "AlwaysActive"`
- 119 · [pub] `public static string PropHoldingItemHidden = "HoldingItemHidden"`
- 121 · [pub] `public static string PropVehicleSlotType = "VehicleSlotType"`
- 123 · [pub] `public static string PropGetQualityFromWeapon = "GetQualityFromWeapon"`
- 125 · [pub] `public static string PropAttributes = "Attributes"`
- 127 · [pub] `public static string PropCraftExpValue = "CraftingIngredientExp"`
- 129 · [pub] `public static string PropCraftTimeValue = "CraftingIngredientTime"`
- 131 · [pub] `public static string PropLootExpValue = "LootExpValue"`
- 133 · [pub] `public static string PropEconomicValue = "EconomicValue"`
- 135 · [pub] `public static string PropEconomicSellScale = "EconomicSellScale"`
- 137 · [pub] `public static string PropEconomicBundleSize = "EconomicBundleSize"`
- 139 · [pub] `public static string PropSellableToTrader = "SellableToTrader"`
- 141 · [pub] `public static string PropCraftingSkillExp = "CraftingSkillExp"`
- 143 · [pub] `public static string PropActionSkillExp = "ActionSkillExp"`
- 145 · [pub] `public static string PropInsulation = "Insulation"`
- 147 · [pub] `public static string PropWaterproof = "Waterproof"`
- 149 · [pub] `public static string PropEncumbrance = "Encumbrance"`
- 151 · [pub] `public static string PropDescriptionKey = "DescriptionKey"`
- 153 · [pub] `public static string PropResourceUnit = "ResourceUnit"`
- 155 · [pub] `public static string PropReplaceResourceUnit = "ReplaceResourceUnit"`
- 157 · [pub] `public static string PropMeltTimePerUnit = "MeltTimePerUnit"`
- 159 · [pub] `public static string PropActionSkillGroup = "ActionSkillGroup"`
- 161 · [pub] `public static string PropCraftingSkillGroup = "CraftingSkillGroup"`
- 163 · [pub] `public static string PropCrosshairOnAim = "CrosshairOnAim"`
- 165 · [pub] `public static string PropCrosshairUpAfterShot = "CrosshairUpAfterShot"`
- 167 · [pub] `public static string PropUsableUnderwater = "UsableUnderwater"`
- 169 · [pub] `public static string PropRepairExpMultiplier = "RepairExpMultiplier"`
- 171 · [pub] `public static string PropTags = "Tags"`
- 173 · [pub] `public static string PropShowQuality = "ShowQuality"`
- 175 · [pub] `public static string PropQualityMin = "QualityMin"`
- 177 · [pub] `public static string PropSoundSightIn = "Sound_Sight_In"`
- 179 · [pub] `public static string PropSoundSightOut = "Sound_Sight_Out"`
- 181 · [pub] `public static string PropIgnoreKeystoneSound = "IgnoreKeystoneSound"`
- 183 · [pub] `public static string PropCreativeMode = "CreativeMode"`
- 185 · [pub] `public static string PropCreativeSort1 = "SortOrder1"`
- 187 · [pub] `public static string PropCreativeSort2 = "SortOrder2"`
- 189 · [pub] `public static string PropDistractionTags = "DistractionTags"`
- 191 · [pub] `public static string PropIsSticky = "IsSticky"`
- 193 · [pub] `public static string PropDisplayType = "DisplayType"`
- 195 · [pub] `public static string PropItemTypeIcon = "ItemTypeIcon"`
- 197 · [pub] `public static string PropAltItemTypeIcon = "AltItemTypeIcon"`
- 199 · [pub] `public static string PropAltItemTypeIconColor = "AltItemTypeIconColor"`
- 201 · [pub] `public static string PropUnlockedBy = "UnlockedBy"`
- 203 · [pub] `public static string PropUnlocks = "Unlocks"`
- 205 · [pub] `public static string PropNoScrapping = "NoScrapping"`
- 207 · [pub] `public static string PropScrapTimeOverride = "ScrapTimeOverride"`
- 209 · [pub] `public static string PropNavObject = "NavObject"`
- 211 · [pub] `public static string PropQuestItem = "IsQuestItem"`
- 213 · [pub] `public static string PropTrackerIndexName = "TrackerIndexName"`
- 215 · [pub] `public static string PropTrackerNavObject = "TrackerNavObject"`
- 217 · [pub] `public static string PropTraderStageTemplate = "TraderStageTemplate"`
- 219 · [pub] `public static string PropMaxModsAllowed = "MaxModsAllowed"`
- 221 · [pub] `public static string PropRestrictedMove = "RestrictedMove"`
- 223 · [pub] `public static string PropPreviousItemType = "PreviousTechItem"`
- 225 · [pub] `public static int MAX_ITEMS = Block.MAX_BLOCKS + 16384`
- 227 · [pub] `public static NameIdMapping nameIdMapping`
- 229 · [pub] `public static byte[] fullMappingDataForClients`
- 231 · [pub] `public static ItemClass[] list`
- 233 · [pub] `public static string[] itemActionNames`
- 235 · [pub] `public const int cMaxActionNames = 5`
- 237 · [prot] `public static Dictionary<string, ItemClass> nameToItem = new Dictionary<string, ItemClass>()`
- 240 · [prot] `public static Dictionary<string, ItemClass> nameToItemCaseInsensitive = new CaseInsensitiveStringDictionary<ItemClass>()`
- 243 · [prot] `public static List<string> itemNames = new List<string>()`
- 246 · [pub] `public static readonly ReadOnlyCollection<string> ItemNames = new ReadOnlyCollection<string>(itemNames)`
- 248 · [pub] `public DynamicProperties Properties`
- 253 · [pub] `public float Smell`
- 255 · [pub] `public string MeshFile`
- 257 · [pub] `public string DropMeshFile`
- 259 · [pub] `public string HandMeshFile`
- 261 · [pub] `public string StickyMaterial`
- 263 · [pub] `public float StickyOffset = 0.15f`
- 265 · [pub] `public int StickyColliderUp = -1`
- 267 · [pub] `public float StickyColliderRadius = 0.2f`
- 269 · [pub] `public float StickyColliderLength = -1f`
- 271 · [pub] `public bool IsSticky`
- 273 · [pub] `public const int cActionUpdateCount = 3`
- 275 · [pub] `public ItemAction[] Actions`
- 277 · [pub] `public MaterialBlock MadeOfMaterial`
- 279 · [pub] `public DataItem<int> HoldType = new DataItem<int>(0)`
- 281 · [pub] `public DataItem<int> Stacknumber = new DataItem<int>(500)`
- 283 · [pub] `public DataItem<int> MaxUseTimes = new DataItem<int>(0)`
- 285 · [pub] `public DataItem<bool> MaxUseTimesBreaksAfter = new DataItem<bool>(_startValue: false)`
- 287 · [pub] `public ItemClass MoldTarget`
- 289 · [pub] `public DataItem<string> LightSource`
- 291 · [pub] `public DataItem<string> ActivateObject`
- 293 · [pub] `public DataItem<bool> ThrowableDecoy`
- 295 · [pub] `public DataItemArrayRepairTools RepairTools`
- 297 · [pub] `public DataItem<int> RepairAmount`
- 299 · [pub] `public DataItem<float> RepairTime`
- 301 · [pub] `public DataItem<float> CritChance`
- 303 · [pub] `public string[] Groups = new string[1] { "Decor/Miscellaneous" }`
- 305 · [pub] `public DataItem<string> CustomIcon`
- 307 · [pub] `public Color CustomIconTint`
- 309 · [pub] `public DataItem<bool> UserHidden = new DataItem<bool>(_startValue: false)`
- 311 · [pub] `public string VehicleSlotType`
- 313 · [pub] `public bool GetQualityFromWeapon`
- 315 · [pub] `public string DescriptionKey`
- 317 · [pub] `public bool IsResourceUnit`
- 319 · [pub] `public string ReplaceResourceUnit = ""`
- 321 · [pub] `public float MeltTimePerUnit`
- 323 · [pub] `public string ActionSkillGroup = ""`
- 325 · [pub] `public string CraftingSkillGroup = ""`
- 327 · [pub] `public bool UsableUnderwater = true`
- 329 · [pub] `public float lightValue`
- 331 · [pub] `public string soundSightIn = ""`
- 333 · [pub] `public string soundSightOut = ""`
- 335 · [pub] `public bool ignoreKeystoneSound`
- 337 · [pub] `public bool HoldingItemHidden`
- 339 · [pub] `public List<int> PartParentId`
- 341 · [pub] `public PreviewData Preview`
- 343 · [prot] `public bool bCanHold`
- 346 · [prot] `public bool bCanDrop`
- 349 · [pub] `public bool HasSubItems`
- 354 · [pub] `public static float MaxStackSizeModifier = 1f`
- 356 · [pub] `public bool bCraftingTool`
- 358 · [pub] `public float CraftComponentExp = 3f`
- 360 · [pub] `public float CraftComponentTime = 1f`
- 362 · [pub] `public float LootExp = 1f`
- 364 · [pub] `public float EconomicValue`
- 366 · [pub] `public float EconomicSellScale = 1f`
- 368 · [pub] `public int EconomicBundleSize = 1`
- 370 · [pub] `public bool SellableToTrader = true`
- 372 · [pub] `public string TraderStageTemplate`
- 374 · [pub] `public int MaxModsAllowed = 1`
- 376 · [pub] `public int CraftingSkillExp = 10`
- 378 · [pub] `public int ActionSkillExp = 10`
- 380 · [pub] `public float RepairExpMultiplier = 10f`
- 382 · [pub] `public float Insulation`
- 384 · [pub] `public float WaterProof`
- 386 · [pub] `public float Encumbrance`
- 388 · [pub] `public string SoundUnholster = "generic_unholster"`
- 390 · [pub] `public string SoundHolster = "generic_holster"`
- 392 · [pub] `public string SoundStick`
- 394 · [pub] `public string SoundTick`
- 396 · [pub] `public float SoundTickDelay = 1f`
- 398 · [pub] `public string SoundPickup = "craft_take_item"`
- 400 · [pub] `public string SoundPlace = "craft_place_item"`
- 402 · [pub] `public string SoundImpactHit`
- 404 · [pub] `public string SoundImpactGraze`
- 406 · [pub] `public bool HasReloadAnim = true`
- 408 · [pub] `public bool bShowCrosshairOnAiming`
- 410 · [pub] `public bool bCrosshairUpAfterShot`
- 412 · [prot] `public bool bRestrictedMove`
- 415 · [prot] `public List<XUiC_ItemStack.StackLocationTypes> restrictedTo = new List<XUiC_ItemStack.StackLocationTypes>()`
- 418 · [pub] `public ItemTechTypes ItemTechType`
- 426 · [pub] `public static ItemTechTypes MaxTechType = ItemTechTypes.T3`
- 428 · [pub] `public bool IsLimited`
- 430 · [pub] `public EnumCreativeMode CreativeMode`
- 432 · [pub] `public string SortOrder`
- 434 · [pub] `public FastTags<TagGroup.Global> ItemTags`
- 436 · [pub] `public MinEffectController Effects`
- 438 · [pub] `public FastTags<TagGroup.Global> DistractionTags`
- 440 · [pub] `public SDCSUtils.SlotData SDCSData`
- 442 · [pub] `public string DisplayType`
- 444 · [pub] `public string ItemTypeIcon = ""`
- 446 · [pub] `public string AltItemTypeIcon`
- 448 · [pub] `public Color AltItemTypeIconColor`
- 450 · [pub] `public bool ShowQualityBar`
- 452 · [pub] `public byte QualityMin`
- 454 · [pub] `public bool NoScrapping`
- 456 · [pub] `public float ScrapTimeOverride`
- 458 · [pub] `public string Unlocks = ""`
- 460 · [pub] `public string NavObject = ""`
- 462 · [pub] `public bool IsQuestItem`
- 479 · [pub] `public string TrackerIndexName`
- 481 · [pub] `public string TrackerNavObject`
- 486 · [pub] `public float TraderQualityMaxMod`
- 488 · [pub] `public float TraderQualityMinMod`
- 490 · [priv] `public const string cFilterQualityPrefix = "#"`
- 493 · [priv] `public static string[] ActionProfilerNames = new string[3] { "action0", "action1", "action2" }`
- 496 · [priv] `public static readonly Dictionary<string, int> fixedItemIds = new Dictionary<string, int>()`
- 499 · [pub] `public const float cGSStatScale = 0.005f`
- 501 · [pub] `public const float cGSStatMax = 163.83499f`
- 503 · [pub] `public Dictionary<PassiveEffects, List<GSStat>> Stats`
- 505 · [pub] `public static int MaxQualityTier`
**Свойства**

- 507 · [pub] `public string[] Attachments => ...`
- 509 · [pub] `public int MaxCount {get}`
- 521 · [pub] `public bool HasQuality {get}`
- 533 · [pub] `public virtual bool IsLimitedItem => ...`
- 535 · [pub] `public RecipeUnlockData[] UnlockedBy {get}`
- 562 · [pub] `public bool IsEatDistraction => ...`
- 564 · [pub] `public bool IsRequireContactDistraction => ...`
- 566 · [pub] `public static ItemClass MissingItem => ...`
**Методы**

- 568 · [pub] `public virtual bool CanMoveToLocation(XUiC_ItemStack.StackLocationTypes locationType, int slotNumber)`
- 591 · [pub] `public virtual bool CanMoveToSlot(XUiC_ItemStack.StackLocationTypes locationType, int slot)`
- 610 · [pub] `public void SetId(int _id)`
- 619 · [pub] `public virtual void Init()`
- 973 · [pub] `public void LateInit()`
- 981 · [pub] `public static void InitStatic()`
- 991 · [pub] `public static void LateInitAll()`
- 1002 · [pub] `public static void Cleanup()`
- 1011 · [pub] `public virtual int GetInitialMetadata(ItemValue _itemValue)`
- 1020 · [pub] `public static ItemClass GetForId(int _id)`
- 1029 · [pub] `public static ItemValue GetItem(string _itemName, bool _caseInsensitive = false)`
- 1039 · [pub] `public static ItemValue CreateItemValue(string _itemName, int _quality, bool _caseInsensitive = false)`
- 1049 · [pub] `public static ItemClass GetItemClass(string _itemName, bool _caseInsensitive = false)`
- 1063 · [pub] `public static void GetItemsAndBlocks(List<ItemClass> _targetList, int _idStart = -1, int _idEndExcl = -1, FilterItem[] _filterExprs = null, string _nameFilter = null`
- 1148 · [pub] `public static void CreateItemStacks(IEnumerable<ItemClass> _itemClassList, List<ItemStack> _targetList, string _nameFilter = null)`
- 1175 · [pub] `public virtual bool IsHUDDisabled(ItemInventoryData _data)`
- 1188 · [pub] `public virtual bool IsLightSource()`
- 1193 · [pub] `public virtual InstanceHandle<GameObject> CloneModel(ItemValue _itemValue, Transform _parent, BlockShape.MeshPurpose _purpose = BlockShape.MeshPurpose.World)`
- 1210 · [priv] `public AssetHandle<GameObject> GetModelHandle(BlockShape.MeshPurpose _purpose, ItemValue _itemValue)`
- 1226 · [pub] `public GameObject CreateModelInstance(ItemValue _itemValue, Transform _parent, BlockShape.MeshPurpose _purpose = BlockShape.MeshPurpose.World)`
- 1236 · [priv] `public string GetMeshfilePath(BlockShape.MeshPurpose _purpose, ItemValue _itemValue)`
- 1259 · [priv] `public bool InitializeModel(GameObject _instance, ItemValue _itemValue, Transform _parent, BlockShape.MeshPurpose _purpose = BlockShape.MeshPurpose.World)`
- 1303 · [pub] `public void setLocalizedItemName(string _localizedName)`
- 1308 · [pub] `public virtual string GetLocalizedItemName()`
- 1313 · [pub] `public void SetName(string _name)`
- 1318 · [pub] `public virtual string GetItemName()`
- 1323 · [pub] `public virtual string GetItemDescriptionKey()`
- 1328 · [pub] `public virtual string GetIconName()`
- 1337 · [pub] `public virtual Color GetIconTint(ItemValue _instance = null)`
- 1351 · [pub] `public virtual bool IsGun()`
- 1356 · [pub] `public virtual bool IsDynamicMelee()`
- 1361 · [pub] `public virtual bool CanStack()`
- 1366 · [pub] `public void SetCanHold(bool _b)`
- 1371 · [pub] `public virtual bool CanHold()`
- 1376 · [pub] `public void SetCanDrop(bool _b)`
- 1381 · [pub] `public virtual bool CanDrop(ItemValue _iv = null)`
- 1386 · [pub] `public virtual bool RestrictedMove(ItemValue _iv = null)`
- 1391 · [pub] `public virtual void Deactivate(ItemValue _iv)`
- 1395 · [pub] `public virtual bool KeepOnDeath()`
- 1400 · [pub] `public virtual bool CanPlaceInContainer()`
- 1405 · [pub] `public virtual string CanInteract(ItemInventoryData _data)`
- 1410 · [pub] `public void Interact(ItemInventoryData _data)`
- 1416 · [pub] `public bool CanExecuteAction(int actionIdx, EntityAlive holdingEntity, ItemValue itemValue)`
- 1426 · [pub] `public virtual void ExecuteAction(int _actionIdx, ItemInventoryData _data, bool _bReleased, PlayerActionsLocal _playerActions)`
- 1554 · [pub] `public virtual bool IsActionRunning(ItemInventoryData _data)`
- 1567 · [pub] `public virtual void OnHoldingItemActivated(ItemInventoryData _data)`
- 1571 · [pub] `public virtual void OnPlacedAsCatalyst(ItemInventoryData _data)`
- 1575 · [pub] `public virtual void StartHolding(ItemInventoryData _data, Transform _modelTransform)`
- 1587 · [pub] `public virtual void CleanupHoldingActions(ItemInventoryData _data)`
- 1598 · [pub] `public virtual void OnHoldingUpdate(ItemInventoryData _data)`
- 1626 · [pub] `public virtual void OnHoldingReset(ItemInventoryData _data)`
- 1630 · [pub] `public void StopHoldingAudio(ItemInventoryData _data)`
- 1639 · [pub] `public virtual void StopHolding(ItemInventoryData _data, Transform _modelTransform)`
- 1652 · [pub] `public virtual void OnMeshCreated(ItemWorldData _data)`
- 1656 · [pub] `public virtual void OnDroppedUpdate(ItemWorldData _data)`
- 1660 · [pub] `public virtual BlockValue OnConvertToBlockValue(ItemValue _itemValue, BlockValue _blueprintBlockValue)`
- 1665 · [pub] `public virtual ItemWorldData CreateWorldData(IGameManager _gm, EntityItem _entityItem, ItemValue _itemValue, int _belongsEntityId)`
- 1670 · [pub] `public virtual void OnHUD(ItemInventoryData _data, int _x, int _y)`
- 1682 · [pub] `public virtual void OnScreenOverlay(ItemInventoryData _data)`
- 1694 · [pub] `public virtual RenderCubeType GetFocusType(ItemInventoryData _data)`
- 1717 · [pub] `public virtual float GetFocusRange()`
- 1726 · [pub] `public virtual bool IsFocusBlockInside()`
- 1741 · [pub] `public virtual bool ConsumeScrollWheel(ItemInventoryData _data, float _scrollWheelInput, PlayerActionsLocal _playerInput)`
- 1755 · [pub] `public virtual bool ConsumeCameraFunction(ItemInventoryData _data)`
- 1769 · [pub] `public virtual void CheckKeys(ItemInventoryData _data, WorldRayHitInfo _hitInfo)`
- 1773 · [pub] `public virtual float GetLifetimeOnDrop()`
- 1778 · [pub] `public virtual Block GetBlock()`
- 1783 · [pub] `public virtual bool IsBlock()`
- 1788 · [pub] `public virtual bool IsProp()`
- 1793 · [pub] `public virtual EnumCrosshairType GetCrosshairType(ItemInventoryData _holdingData)`
- 1818 · [pub] `public virtual void GetIronSights(ItemInventoryData _invData, out float _fov)`
- 1839 · [pub] `public virtual EnumCameraShake GetCameraShakeType(ItemInventoryData _invData)`
- 1858 · [pub] `public virtual TriggerEffectManager.ControllerTriggerEffect GetControllerTriggerEffectPull()`
- 1871 · [pub] `public virtual TriggerEffectManager.ControllerTriggerEffect GetControllerTriggerEffectShoot()`
- 1884 · [pub] `public virtual bool IsActivated(ItemValue _value)`
- 1889 · [pub] `public virtual void SetActivated(ref ItemValue _value, bool _activated)`
- 1894 · [pub] `public virtual Vector3 GetDroppedCorrectionRotation()`
- 1899 · [pub] `public virtual Vector3 GetCorrectionRotation()`
- 1904 · [pub] `public virtual Vector3 GetCorrectionPosition()`
- 1909 · [pub] `public virtual Vector3 GetCorrectionScale()`
- 1914 · [pub] `public virtual void OnDamagedByExplosion(ItemWorldData _data)`
- 1918 · [pub] `public static int GetFuelValue(ItemValue _itemValue)`
- 1936 · [pub] `public int GetWeight()`
- 1949 · [pub] `public string GetImageEffect()`
- 1958 · [pub] `public bool GetActive()`
- 1967 · [pub] `public string GetSoundOnActive()`
- 1976 · [pub] `public void SetWeight(int _w)`
- 1988 · [pub] `public void SetImageEffect(string _str)`
- 1993 · [pub] `public void SetActive(bool _bOn)`
- 1998 · [pub] `public void SetSoundOnActive(string _str)`
- 2003 · [pub] `public int AutoCalcWeight(Dictionary<string, List<Recipe>> _recipesByName)`
- 2076 · [pub] `public virtual bool HasAnyTags(FastTags<TagGroup.Global> _tags)`
- 2081 · [pub] `public virtual bool HasAllTags(FastTags<TagGroup.Global> _tags)`
- 2086 · [pub] `public static ItemClass GetItemWithTag(FastTags<TagGroup.Global> _tags)`
- 2101 · [pub] `public static List<ItemClass> GetItemsWithTag(FastTags<TagGroup.Global> _tags)`
- 2117 · [pub] `public virtual bool CanCollect(ItemValue _iv)`
- 2122 · [pub] `public float AutoCalcEcoVal(Dictionary<string, List<Recipe>> _recipesByName, List<string> _recipeCalcStack)`
- 2182 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _eventParms)`
- 2190 · [pub] `public bool HasTrigger(MinEventTypes _eventType)`
- 2199 · [priv] `public static void assignIdsFromXml()`
- 2212 · [priv] `public static void assignIdsLinear()`
- 2222 · [priv] `public static void assignId(ItemClass _b, int _id, bool[] _usedIds)`
- 2233 · [priv] `public static void assignLeftOverItems(bool[] _usedIds, List<ItemClass> _unassignedItems)`
- 2262 · [priv] `public static void assignIdsFromMapping()`
- 2286 · [priv] `public static void createFullMappingForClients()`
- 2297 · [pub] `public static void AssignIds()`
- 2312 · [pub] `public void GSStatsParseXml(XElement _element)`
- 2364 · [pub] `public void AddGSStats(ItemValue _iv, int _stage, GameRandom _rand)`
- 2395 · [priv] `public GSStat FindGSStat(List<GSStat> _list, int _quality, int _gameStage, GameRandom _rand)`
- 2439 · [priv] `public void CalculateTechType()`
- 2465 · [priv] `public ItemClass GetPreviousTechItem()`
- 2488 · [pub] `public static ItemClass HandleSandboxTechType(ItemClass itemClass)`
- 2502 · [pub] `public virtual bool CanEquip()`

### ItemValue

`src/ItemValue.cs:8-1713` · 1706 LOC · class · база: IEquatable<ItemValue> · домен ITEMS

Экземпляр предмета: type, Quality, UseTimes (износ), Modifications[], CosmeticMods[], Metadata (SetMetadata/TryGetMetadata/RemoveMetaData — сохраняется в Write/Read), Stats[] (3.5), ModifyValue/FireEvent

**Конструкторы**

- 608 · [pub] `public ItemValue()`
- 612 · [pub] `public ItemValue(int _type, bool _bCreateDefaultParts = false)`
- 617 · [pub] `public ItemValue(int _type, int minQuality, int maxQuality, bool _bCreateDefaultModItems = false, string[] modsToInstall = null, float modInstallDescendingChance = 1`
**Поля**

- 20 · [priv] `public const int EmptySaveVersion = 0`
- 23 · [priv] `public const int CurrentSaveVersion = 9`
- 26 · [priv] `public const byte MaxModifications = byte.MaxValue`
- 29 · [priv] `public static FastTags<TagGroup.Global> noPreinstallCosmeticItemTags = FastTags<TagGroup.Global>.Parse("weapon,tool,armor")`
- 32 · [priv] `public const byte cFlagsActivated = 1`
- 35 · [priv] `public const byte cFlagsWasCombined = 2`
- 74 · [priv] `public const string cDurabilityMetaName = "DurabilityModifier"`
- 77 · [priv] `public static DateTime baseDate = new DateTime(2013, 10, 1)`
- 80 · [priv] `public const byte cStreamFlagItem = 1`
- 83 · [priv] `public const byte cStreamFlagStats = 2`
**Свойства**

- 86 · [pub] `public static ItemValue None => ...`
- 88 · [pub] `public int type {get; set}`
- 104 · [pub] `public byte Flags {get; set}`
- 120 · [pub] `public byte SelectedAmmoTypeIndex {get; set}`
- 136 · [pub] `public float UseTimes {get; set}`
- 152 · [pub] `public int Meta {get; set}`
- 168 · [pub] `public ushort Quality {get; set}`
- 184 · [priv] `public Stat[] Stats {get}`
- 192 · [pub] `public int ModificationCount {get}`
- 204 · [pub] `public int CosmeticModCount {get}`
- 216 · [pub] `public ushort Seed {get; set}`
- 232 · [pub] `public TextureFullArray TextureFullArray {get; set}`
- 248 · [pub] `public bool Activated {get; set}`
- 260 · [pub] `public bool WasCombined => ...`
- 262 · [pub] `public int MaxUseTimes => ...`
- 264 · [pub] `public int MaxUseTimesUI => ...`
- 266 · [pub] `public int MaxUseTimesBase {}`
- 275 · [pub] `public float MaxDurabilityModifier {get; set}`
- 298 · [pub] `public float PercentUsesLeft {get}`
- 311 · [pub] `public bool HasQuality {get}`
- 328 · [pub] `public bool HasModSlots => ...`
- 330 · [pub] `public bool IsMod {get}`
- 343 · [pub] `public bool IsShapeHelperBlock {get}`
- 355 · [pub] `public ItemClass ItemClass {get}`
- 372 · [pub] `public ItemClass ItemClassOrMissing {get}`
**Методы**

- 385 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public ItemValue GetModification(int _index)`
- 391 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public ItemValue GetCosmeticMod(int _index)`
- 397 · [pub] `public void SetModification(int _index, ItemValue _mod)`
- 403 · [pub] `public void SetCosmeticMod(int _index, ItemValue _mod)`
- 409 · [pub] `public void SetTextureFull(int _index, long _value)`
- 418 · [pub] `public void ResizeCosmeticMods(int _length)`
- 432 · [pub] `public static int ModMaxUseTimes(int _value, ItemValue _iv)`
- 447 · [pub] `public bool TryGetMetadata(string key, out int value)`
- 458 · [pub] `public bool TryGetMetadata(string key, out float value)`
- 469 · [pub] `public bool TryGetMetadata(string key, out string value)`
- 480 · [priv] `public bool TryGetMetadata(string key, out object value, TypedMetadataValue.TypeTag typeTag = TypedMetadataValue.TypeTag.None)`
- 502 · [pub] `public bool HasMetadata(string key, TypedMetadataValue.TypeTag typeTag = TypedMetadataValue.TypeTag.None)`
- 519 · [pub] `public object GetMetadata(string key)`
- 532 · [pub] `public void SetMetadata(string key, int value)`
- 537 · [pub] `public void SetMetadata(string key, float value)`
- 542 · [pub] `public void SetMetadata(string key, string value)`
- 547 · [pub] `public void SetMetadata(string key, object value, string typeTag)`
- 552 · [priv] `public void SetMetadata(string key, object value, TypedMetadataValue.TypeTag typeTag)`
- 577 · [priv] `public void SetMetadata(string key, TypedMetadataValue tmv)`
- 598 · [pub] `public bool RemoveMetaData(string name)`
- 672 · [pub] `public void BindItemStack(ItemStack _owner)`
- 677 · [priv] `public void NotifyChanged()`
- 683 · [pub] `public void Clear()`
- 689 · [priv] `public void ResetFields()`
- 706 · [priv] `public int CalcModSlotCount()`
- 713 · [priv] `public void createDefaultModItems(ItemClass ic, GameRandom random, string[] modsToInstall, float modInstallDescendingChance)`
- 780 · [pub] `public void ModifyValue(EntityAlive _entity, ItemValue _originalItemValue, PassiveEffects _passiveEffect, ref float _originalValue, ref float _perc_value, FastTags<T`
- 883 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, E`
- 923 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _eventParms)`
- 956 · [pub] `public ItemValue Clone()`
- 988 · [pub] `public bool IsEmpty()`
- 993 · [pub] `public BlockValue ToBlockValue(bool _allowAlternates = false)`
- 1010 · [pub] `public void MergeBest(ItemValue _iv)`
- 1068 · [pub] `public void InitStats(int _count)`
- 1073 · [pub] `public void ClearStats()`
- 1078 · [pub] `public void RemoveUnusedStats()`
- 1115 · [pub] `public bool HasStats()`
- 1120 · [pub] `public bool HasAnyBoostedStats()`
- 1135 · [pub] `public float GetStatPercent(PassiveEffects _type, bool _onlyBoosted)`
- 1145 · [pub] `public void SetStat(int _index, PassiveEffects _type, int _base, int _added)`
- 1150 · [pub] `public void MergeBestStats(ItemValue _iv)`
- 1191 · [pub] `public static bool IsStatLowerBetter(PassiveEffects _type)`
- 1200 · [pub] `public void StatModifyValue(PassiveEffects _passiveEffect, ref float _originalValue, bool onlyBoosted = false)`
- 1215 · [pub] `public void ReadOld(PooledBinaryReader _br)`
- 1219 · [pub] `public static ItemValue ReadOrNull(PooledBinaryReader _br)`
- 1231 · [pub] `public void Read(PooledBinaryReader _br)`
- 1242 · [priv] `public void ReadData(PooledBinaryReader _br, int version)`
- 1364 · [pub] `public void AdjustForSandboxOptions()`
- 1372 · [pub] `public static void Write(ItemValue _iv, PooledBinaryWriter _bw)`
- 1384 · [pub] `public void Write(PooledBinaryWriter _bw)`
- 1490 · [pub] `public bool Equals(ItemValue _other)`
- 1503 · [pub] `public override bool Equals(object _other)`
- 1512 · [pub] `public bool EqualsExceptUseTimesAndMeta(ItemValue _other)`
- 1525 · [pub] `public bool EqualsForMerging(ItemValue _other)`
- 1539 · [pub] `public static bool Equals(ItemValue[] _a, ItemValue[] _b)`
- 1574 · [pub] `public static bool Equals(Stat[] _a, Stat[] _b)`
- 1595 · [pub] `public static bool Equals(object[] _a, object[] _b)`
- 1604 · [pub] `public static bool Equals(Dictionary<string, TypedMetadataValue> _a, Dictionary<string, TypedMetadataValue> _b)`
- 1636 · [pub] `public override int GetHashCode()`
- 1641 · [pub] `public int GetItemId()`
- 1646 · [pub] `public int GetItemOrBlockId()`
- 1655 · [pub] `public override string ToString()`
- 1660 · [pub] `public string GetPropertyOverride(string _propertyName, string _originalValue)`
- 1688 · [pub] `public bool HasCosmetics()`
- 1701 · [pub] `public bool HasMods()`

### ItemStack

`src/ItemStack.cs:4-414` · 411 LOC · class · база: — · домен ITEMS

Стек: ItemValue + count; Clone/Read/Write, CanStack, IsEmpty

**Конструкторы**

- 79 · [pub] `public ItemStack()`
- 85 · [pub] `public ItemStack(ItemValue _itemValue, int _count)`
**Свойства**

- 26 · [pub] `public static ItemStack Empty => ...`
- 28 · [pub] `public ItemValue itemValue {get; set}`
- 46 · [pub] `public int count {get; set}`
**Методы**

- 62 · [pub] `public void BindGridSlot(ItemStackGrid _owner, int _slot = -1)`
- 68 · [pub] `public void OnValueChanged()`
- 73 · [priv] `public void NotifyChanged()`
- 91 · [pub] `public ItemStack Clone()`
- 100 · [pub] `public static ItemStack[] CreateArray(int _size)`
- 110 · [pub] `public bool IsEmpty()`
- 119 · [pub] `public void Clear()`
- 125 · [pub] `public void Set(ItemValue _itemValue, int _count)`
- 132 · [pub] `public void SwapWith(ItemStack _other)`
- 146 · [pub] `public static int AddToItemStackArray(ItemStack[] _itemStackArr, ItemStack _itemStack, int maxItemCount = -1)`
- 173 · [pub] `public ItemStack ReadOld(PooledBinaryReader _br)`
- 180 · [pub] `public ItemStack Read(PooledBinaryReader _br)`
- 194 · [pub] `public ItemStack ReadDelta(PooledBinaryReader _br, ItemStack _last)`
- 202 · [pub] `public void Write(PooledBinaryWriter _bw)`
- 216 · [pub] `public void WriteDelta(PooledBinaryWriter _bw, ItemStack _last)`
- 223 · [pub] `public static ItemStack[] ReadArray(PooledBinaryReader _br)`
- 238 · [pub] `public static void WriteArray(PooledBinaryWriter _bw, ItemStack[] _items)`
- 252 · [pub] `public override bool Equals(object _other)`
- 265 · [pub] `public override int GetHashCode()`
- 270 · [pub] `public int StackTransferCount(ItemStack _other)`
- 279 · [pub] `public bool CanStackWith(ItemStack _other, bool allowPartialStack = false)`
- 293 · [pub] `public bool CanStack(int _count)`
- 302 · [pub] `public bool CanStackPartlyWith(ItemStack _other, out int _count)`
- 312 · [pub] `public bool CanStackPartly(ref int _count)`
- 322 · [pub] `public void Deactivate()`
- 327 · [pub] `public static ItemStack[] Clone(IList<ItemStack> _itemStackArr)`
- 342 · [pub] `public static ItemStack[] Clone(ItemStack[] _itemStackArr, int _startIdx, int _length)`
- 357 · [pub] `public static ItemStack FromString(string _s)`
- 378 · [pub] `public override string ToString()`
- 383 · [pub] `public static bool IsEmpty(ItemStack[] _slots)`
- 399 · [pub] `public bool CanMoveTo(XUiC_ItemStack.StackLocationTypes locationType, int slotNumber = -1)`
- 410 · [pub] `public void AdjustForSandboxOptions()`

### ItemAction

`src/ItemAction.cs:7-552` · 546 LOC · class · база: XMLData.Item.ItemActionData · домен ITEMS

База действий предмета (Action0/1/2): ExecuteAction, OnHoldingUpdate, CreateModifierData, ReadFrom(DynamicProperties)

**Конструкторы**

- 548 · [prot] `public ItemAction()`
**Поля**

- 24 · [pub] `public static FastTags<TagGroup.Global> headTag = FastTags<TagGroup.Global>.Parse("head")`
- 26 · [priv] `public static FastTags<TagGroup.Global> armTag = FastTags<TagGroup.Global>.Parse("arm")`
- 29 · [priv] `public static FastTags<TagGroup.Global> legTag = FastTags<TagGroup.Global>.Parse("leg")`
- 32 · [pub] `public static bool ShowDebugDisplayHit`
- 34 · [pub] `public static float DebugDisplayHitSize = 0.005f`
- 36 · [pub] `public static float DebugDisplayHitTime = 10f`
- 38 · [pub] `public static bool ShowDistanceDebugInfo = false`
- 40 · [pub] `public ItemClass item`
- 42 · [pub] `public List<string> BuffActions`
- 44 · [pub] `public new float Delay`
- 46 · [pub] `public new float Range`
- 48 · [pub] `public float SphereRadius`
- 50 · [pub] `public DynamicProperties Properties = new DynamicProperties()`
- 52 · [pub] `public RequirementGroup ExecutionRequirements`
- 54 · [pub] `public bool UseAnimation = true`
- 56 · [pub] `public int ActionIndex`
- 58 · [pub] `public static float ItemDegradationModifier = 1f`
- 60 · [pub] `public static float ItemMaxDegrationAmount = 0f`
- 62 · [pub] `public static RepairTypes RepairType = RepairTypes.Both`
- 64 · [prot] `public string soundStart`
- 67 · [prot] `public bool Sound_in_head`
- 70 · [prot] `public bool bUseParticleHarvesting`
- 73 · [prot] `public string particleHarvestingCategory`
- 76 · [pub] `public int ActionExp`
- 78 · [pub] `public float ActionExpBonusMultiplier`
**Методы**

- 80 · [pub] `public string GetSoundStart()`
- 85 · [pub] `public virtual ItemClass.EnumCrosshairType GetCrosshairType(ItemActionData _actionData)`
- 99 · [pub] `public virtual bool IsEndDelayed()`
- 104 · [pub] `public virtual void OnHUD(ItemActionData _actionData, int _x, int _y)`
- 108 · [pub] `public virtual void OnScreenOverlay(ItemActionData _data)`
- 112 · [pub] `public virtual bool ConsumeScrollWheel(ItemActionData _actionData, float _scrollWheelInput, PlayerActionsLocal _playerInput)`
- 117 · [pub] `public virtual bool ConsumeCameraFunction(ItemActionData _actionData)`
- 122 · [pub] `public virtual ItemActionData CreateModifierData(ItemInventoryData _invData, int _indexInEntityOfAction)`
- 127 · [pub] `public virtual RenderCubeType GetFocusType(ItemActionData _actionData)`
- 132 · [pub] `public virtual bool IsFocusBlockInside()`
- 137 · [pub] `public virtual bool IsHUDDisabled(ItemActionData _data)`
- 142 · [pub] `public virtual void StartHolding(ItemActionData _data)`
- 147 · [pub] `public virtual void StopHolding(ItemActionData _data)`
- 152 · [pub] `public virtual void OnHoldingUpdate(ItemActionData _actionData)`
- 156 · [pub] `public virtual void ShowItem(ItemActionData _actionData, bool _show)`
- 160 · [pub] `public virtual void OnModificationsChanged(ItemActionData _data)`
- 164 · [pub] `public virtual bool CanCancel(ItemActionData _data)`
- 169 · [pub] `public virtual void CancelReload(ItemActionData _actionData, bool holsterWeapon)`
- 178 · [pub] `public virtual bool AllowConcurrentActions()`
- 183 · [pub] `public virtual void Cleanup(ItemActionData _data)`
- 187 · [pub] `public virtual void ReadFrom(DynamicProperties _props)`
- 223 · [pub] `public string GetDescription()`
- 228 · [pub] `public virtual string CanInteract(ItemActionData _actionData)`
- 233 · [pub] `public static void ExecuteBuffActions(List<string> actions, int instigatorId, EntityAlive target, bool isCritical, EnumBodyPartHit hitLocation, string context)`
- 259 · [pub] `public virtual bool IsActionRunning(ItemActionData _actionData)`
- 264 · [pub] `public virtual bool CanExecute(ItemActionData _actionData)`
- 278 · [pub] `public abstract void ExecuteAction(ItemActionData _actionData, bool _bReleased)`
- 280 · [pub] `public virtual bool ExecuteInstantAction(EntityAlive ent, ItemStack stack, bool isHeldItem, XUiC_ItemStack stackController)`
- 285 · [pub] `public virtual void CancelAction(ItemActionData _actionData)`
- 289 · [pub] `public virtual WorldRayHitInfo GetExecuteActionTarget(ItemActionData _actionData)`
- 294 · [pub] `public virtual void GetIronSights(ItemActionData _actionData, out float _fov)`
- 299 · [pub] `public virtual EnumCameraShake GetCameraShakeType(ItemActionData _actionData)`
- 304 · [pub] `public virtual TriggerEffectManager.ControllerTriggerEffect GetControllerTriggerEffectPull()`
- 309 · [pub] `public virtual TriggerEffectManager.ControllerTriggerEffect GetControllerTriggerEffectShoot()`
- 314 · [pub] `public virtual bool AllowItemLoopingSound(ItemActionData _actionData)`
- 319 · [pub] `public virtual bool IsAimingGunPossible(ItemActionData _actionData)`
- 324 · [pub] `public virtual void AimingSet(ItemActionData _actionData, bool _isAiming, bool _wasAiming)`
- 328 · [pub] `public virtual void ItemActionEffects(GameManager _gameManager, ItemActionData _actionData, int _firingState, Vector3 _startPos, Vector3 _direction, int _userData = `
- 332 · [pub] `public virtual void UpdateNozzleParticlesPosAndRot(ItemActionData _actionData)`
- 336 · [pub] `public virtual int GetInitialMeta(ItemValue _itemValue)`
- 341 · [pub] `public virtual void SwapAmmoType(EntityAlive _entity, int _ammoItemId = -1)`
- 345 · [prot] `public virtual bool canShowOverlay(ItemActionData actionData)`
- 351 · [prot] `public virtual bool isShowOverlay(ItemActionData actionData)`
- 357 · [prot] `public virtual void getOverlayData(ItemActionData actionData, out float _perc, out string _text)`
- 364 · [pub] `public static float GetDismemberChance(ItemActionData _actionData, WorldRayHitInfo hitInfo)`
- 382 · [prot] `public virtual List<string> getBuffActions(ItemActionData _actionData)`
- 392 · [pub] `public virtual void GetItemValueActionInfo(ref List<string> _infoList, ItemValue _itemValue, XUi _xui, int _actionIndex = 0)`
- 396 · [pub] `public virtual bool IsEditingTool()`
- 401 · [pub] `public virtual string GetStat(ItemActionData _data)`
- 406 · [pub] `public virtual bool IsStatChanged()`
- 411 · [pub] `public virtual bool HasRadial()`
- 416 · [pub] `public virtual void SetupRadial(XUiC_Radial _xuiRadialWindow, EntityPlayerLocal _epl)`
- 420 · [prot] `public static string StringFormatHandler(string title, object value)`
- 426 · [prot] `public static string BuffActionStrings(ItemAction itemAction, List<string> stringList)`
- 445 · [prot] `public static string getColoredItemStat(string _title, float _value)`
- 459 · [prot] `public static string getColoredItemStatPercentage(string _title, float _value)`
- 473 · [prot] `public void HandleItemBreak(ItemActionData _actionData)`
- 482 · [pub] `public static void HandleDegradation(ItemValue _outItem, EntityPlayerLocal player = null)`
- 505 · [pub] `public void HandleJamSound(ItemValue itemValue, ItemClass itemClass, EntityPlayerLocal localPlayer)`
- 526 · [pub] `public static CanRepairValues CanRepair(ItemValue _itemToBeRepaired)`

### ItemActionAttack

`src/ItemActionAttack.cs:6-1135` · 1130 LOC · class · база: ItemAction · домен ITEMS

База атакующих действий (урон, DamageType, попадание, onSelfAttackedOther/onSelfDamagedOther)

**Конструкторы**

- 205 · [pub] `public ItemActionAttack()`
**Поля**

- 80 · [pub] `public const string PropSurfaceCategory = "SurfaceCategory"`
- 82 · [pub] `public static float attackRangeMultiplier = 1f`
- 84 · [pub] `public static float IncomingDamageModifier = 1f`
- 86 · [pub] `public static float EntityIncomingDamageModifier = 1f`
- 88 · [pub] `public static float RangedDamagePercent = 1f`
- 90 · [pub] `public static float MeleeDamagePercent = 1f`
- 92 · [pub] `public static float BlockDamagePercent = 1f`
- 94 · [pub] `public static float TerrainDamagePercent = 1f`
- 96 · [pub] `public static float HeadshotMultiplier = 2f`
- 98 · [pub] `public static float StaminaUsageMultiplier = 1f`
- 100 · [pub] `public static float EntityPlayerDamagePercent = 1f`
- 102 · [pub] `public static float EntityBlockDamagePercent = 1f`
- 104 · [pub] `public static float BMBlockDamagePercent = 1f`
- 106 · [prot] `public string soundRepeat`
- 109 · [prot] `public string soundEnd`
- 112 · [prot] `public string soundEmpty`
- 115 · [prot] `public string soundReload`
- 118 · [pub] `public Dictionary<string, float> soundImpactVolumeScale = new Dictionary<string, float>()`
- 120 · [prot] `public string particlesMuzzleFire`
- 123 · [prot] `public string particlesMuzzleSmoke`
- 126 · [prot] `public string particlesMuzzleFireFpv`
- 129 · [prot] `public string particlesMuzzleSmokeFpv`
- 132 · [pub] `public bool UsesMagazines`
- 134 · [pub] `public string[] MagazineItemNames`
- 136 · [pub] `public int[] MagazineItemRayCount`
- 138 · [pub] `public float[] MagazineItemSpread`
- 140 · [pub] `public int BulletsPerMagazine`
- 142 · [pub] `public bool AmmoIsPerMagazine`
- 144 · [prot] `public float BulletUsePerShot`
- 147 · [prot] `public EnumDamageTypes DamageType`
- 150 · [prot] `public float reloadingTime`
- 153 · [prot] `public float damageEntity`
- 156 · [prot] `public float damageBlock`
- 159 · [pub] `public new float BlockRange`
- 161 · [pub] `public new int RaysPerShot = 1`
- 163 · [pub] `public new float RaysSpread`
- 165 · [pub] `public EnumAttackType Type`
- 167 · [pub] `public new bool InfiniteAmmo`
- 169 · [pub] `public bool ForceShowAmmo`
- 171 · [prot] `public DamageMultiplier damageMultiplier`
- 174 · [prot] `public int hitmaskOverride`
- 177 · [prot] `public Dictionary<string, Bonuses> ToolBonuses = new Dictionary<string, Bonuses>()`
- 180 · [pub] `public static FastTags<TagGroup.Global> ThrownTag = FastTags<TagGroup.Global>.Parse("thrown")`
- 182 · [pub] `public static FastTags<TagGroup.Global> RangedTag = FastTags<TagGroup.Global>.Parse("ranged")`
- 184 · [pub] `public static FastTags<TagGroup.Global> MeleeTag = FastTags<TagGroup.Global>.Parse("melee")`
- 186 · [pub] `public static FastTags<TagGroup.Global> PrimaryTag = FastTags<TagGroup.Global>.Parse("primary")`
- 188 · [pub] `public static FastTags<TagGroup.Global> SecondaryTag = FastTags<TagGroup.Global>.Parse("secondary")`
- 193 · [pub] `public const int cHitDefault = 1`
- 195 · [pub] `public const int cHitToolBeltNotify = 1`
- 197 · [pub] `public const int cHitElectricTrap = 2`
- 199 · [pub] `public const int cHitHarvestParticles = 4`
- 201 · [pub] `public const int cHitEffectOff = 8`
**Свойства**

- 203 · [pub] `public int Hitmask => ...`
**Методы**

- 209 · [pub] `public float GetDamageEntity(ItemValue _itemValue, EntityAlive _holdingEntity = null, int actionIndex = 0)`
- 220 · [pub] `public float GetDamageBlock(ItemValue _itemValue, BlockValue _blockValue, EntityAlive _holdingEntity = null, int actionIndex = 0)`
- 233 · [pub] `public DamageMultiplier GetDamageMultiplier()`
- 238 · [pub] `public Vector3 GetKickbackForce(Vector3 _shotDirection)`
- 243 · [pub] `public virtual void ReloadGun(ItemActionData _actionData)`
- 247 · [pub] `public virtual bool CanReload(ItemActionData _actionData)`
- 252 · [prot] `public virtual void showGunFire()`
- 257 · [prot] `public override bool canShowOverlay(ItemActionData actionData)`
- 263 · [prot] `public override bool isShowOverlay(ItemActionData actionData)`
- 290 · [prot] `public override void getOverlayData(ItemActionData actionData, out float _perc, out string _text)`
- 305 · [pub] `public override void OnHUD(ItemActionData _actionData, int _x, int _y)`
- 334 · [pub] `public override void StopHolding(ItemActionData _data)`
- 345 · [pub] `public override RenderCubeType GetFocusType(ItemActionData _actionData)`
- 350 · [pub] `public override void ReadFrom(DynamicProperties _props)`
- 494 · [pub] `public virtual float GetIdealAIRange(ItemActionData _actionData)`
- 499 · [pub] `public static Entity GetEntityFromHit(WorldRayHitInfo hitInfo)`
- 504 · [pub] `public static void Hit(WorldRayHitInfo hitInfo, int _attackerEntityId, EnumDamageTypes _damageType, float _blockDamage, float _entityDamage, float _staminaDamageMult`
- 930 · [pub] `public static BlockValue GetBlockHit(World _world, WorldRayHitInfo hitInfo)`
- 968 · [pub] `public static Entity FindHitEntity(WorldRayHitInfo hitInfo)`
- 978 · [pub] `public static Entity FindHitEntityNoTagCheck(WorldRayHitInfo hitInfo, out string bodyPartName)`
- 999 · [priv] `public static float calculateHarvestToolDamageBonus(Dictionary<string, Bonuses> _toolBonuses, Dictionary<EnumDropEvent, List<Block.SItemDropProb>> _harvestItems)`
- 1017 · [pub] `public static float DegradationModifier(float _strength, float _condition)`
- 1022 · [pub] `public static float StaminaModifier(float _stamina)`
- 1027 · [priv] `public static int difficultyModifier(int _strength, Entity _attacker, Entity _target)`
- 1046 · [pub] `public virtual bool ShowAmmoInUI()`
- 1051 · [pub] `public override void GetItemValueActionInfo(ref List<string> _infoList, ItemValue _itemValue, XUi _xui, int _actionIndex = 0)`
- 1075 · [pub] `public override bool HasRadial()`
- 1084 · [pub] `public override void SetupRadial(XUiC_Radial _xuiRadialWindow, EntityPlayerLocal _epl)`
- 1106 · [priv] `public bool radialValidTest(XUiC_Radial _sender, XUiC_Radial.RadialContextAbs _context)`
- 1122 · [priv] `public void handleRadialCommand(XUiC_Radial _sender, int _commandIndex, XUiC_Radial.RadialContextAbs _context)`

### ItemActionRanged

`src/ItemActionRanged.cs:8-1677` · 1670 LOC · class · база: ItemActionAttack · домен ITEMS

Стрельба: магазин, перезарядка, разброс, патроны (Magazine_items), прицеливание

**Поля**

- 185 · [pub] `public static string scGunIsJammed = "GunIsJammed"`
- 187 · [pub] `public const float cUnderwaterDamageReductionMultipler = 0.25f`
- 189 · [pub] `public const float cUnderwaterDamagePenalty = 0.75f`
- 194 · [pub] `public bool bSupportHarvesting`
- 196 · [pub] `public bool bUseMeleeCrosshair`
- 216 · [prot] `public bool AutoReload = true`
- 219 · [pub] `public int EntityPenetrationCount`
- 221 · [pub] `public int BlockPenetrationFactor = 251`
- 229 · [pub] `public static float AccuracyUpdateDecayConstant = 9.1f`
- 231 · [pub] `public static bool LogOldAccuracy`
- 233 · [priv] `public static float _oldAccuracy`
**Свойства**

- 236 · [priv] `public IntRange aiBurstShot {get}`
- 244 · [priv] `public FloatRange aiBurstDelay {get}`
**Методы**

- 252 · [pub] `public override ItemActionData CreateModifierData(ItemInventoryData _invData, int _indexInEntityOfAction)`
- 257 · [pub] `public override void ReadFrom(DynamicProperties _props)`
- 306 · [prot] `public override bool canShowOverlay(ItemActionData actionData)`
- 312 · [pub] `public bool IsSingleMagazineUsage()`
- 317 · [pub] `public override ItemClass.EnumCrosshairType GetCrosshairType(ItemActionData _actionData)`
- 339 · [pub] `public override RenderCubeType GetFocusType(ItemActionData _actionData)`
- 344 · [pub] `public override void OnModificationsChanged(ItemActionData _data)`
- 441 · [pub] `public override void StartHolding(ItemActionData _data)`
- 451 · [pub] `public override void StopHolding(ItemActionData _data)`
- 475 · [priv] `public void stopParticles(Transform t)`
- 488 · [pub] `public override bool IsActionRunning(ItemActionData _actionData)`
- 507 · [priv] `public void removeCurrentlyLoadedAmmunition(ItemValue _gun, ItemValue _ammo, EntityAlive _entity)`
- 542 · [priv] `public void loadNewAmmunition(ItemValue _gun, ItemValue _ammo, EntityAlive _entity)`
- 553 · [priv] `public void setSelectedAmmoById(int _ammoItemId, ItemValue _gun)`
- 566 · [pub] `public virtual void SetAmmoType(EntityAlive _entity, ref ItemValue _gun, int _lastSelectedIndex, int _newSelectedIndex)`
- 581 · [pub] `public void CompleteReload(ItemActionDataRanged _adr)`
- 625 · [priv] `public void requestReload(ItemActionDataRanged _adr)`
- 635 · [pub] `public void SwapSelectedAmmo(EntityAlive _entity, int _ammoIndex)`
- 652 · [pub] `public override void SwapAmmoType(EntityAlive _entity, int _ammoItemId = -1)`
- 698 · [priv] `public void CycleAmmoType(ItemActionData _actionData, bool excludeNonUnderwaterAmmoTypes)`
- 729 · [pub] `public virtual bool IsAmmoUsableUnderwater(EntityAlive holdingEntity)`
- 739 · [pub] `public override void OnHoldingUpdate(ItemActionData _actionData)`
- 770 · [pub] `public static bool ReloadCancelled(ItemActionDataRanged actionData)`
- 779 · [pub] `public static bool NotReloadCancelled(ItemActionDataRanged actionData)`
- 788 · [pub] `public static bool Reloading(ItemActionDataRanged actionData)`
- 797 · [pub] `public static bool NotReloading(ItemActionDataRanged actionData)`
- 806 · [pub] `public override void CancelReload(ItemActionData _data, bool holsterWeapon)`
- 829 · [priv] `public bool isJammed(ItemValue iv)`
- 836 · [pub] `public ReloadFlags GetReloadFlags(ItemActionData _actionData)`
- 845 · [pub] `public ReloadFlags GetReloadFlags(ItemValue _itemValue, EntityAlive _entity)`
- 850 · [priv] `public ReloadFlags GetReloadFlags(ItemValue _itemValue, EntityAlive _entity, ItemActionDataRanged _actionData)`
- 903 · [pub] `public override bool CanReload(ItemActionData _actionData)`
- 926 · [pub] `public override void ReloadGun(ItemActionData _actionData)`
- 941 · [pub] `public override bool IsAimingGunPossible(ItemActionData _actionData)`
- 946 · [pub] `public override EnumCameraShake GetCameraShakeType(ItemActionData _actionData)`
- 955 · [pub] `public override TriggerEffectManager.ControllerTriggerEffect GetControllerTriggerEffectPull()`
- 960 · [pub] `public override TriggerEffectManager.ControllerTriggerEffect GetControllerTriggerEffectShoot()`
- 965 · [pub] `public override bool AllowItemLoopingSound(ItemActionData _actionData)`
- 976 · [pub] `public override void ItemActionEffects(GameManager _gameManager, ItemActionData _actionData, int _firingState, Vector3 _startPos, Vector3 _direction, int _userData =`
- 1097 · [prot] `public virtual void onHoldingEntityFired(ItemActionData _actionData)`
- 1113 · [prot] `public void triggerReleased(ItemActionDataRanged myActionData, int _idx)`
- 1129 · [prot] `public void ResetBurstShot(ItemActionDataRanged _actionDataRanged)`
- 1137 · [prot] `public virtual int getUserData(ItemActionData _actionData)`
- 1143 · [prot] `public virtual void ConsumeAmmo(ItemActionData _actionData)`
- 1149 · [pub] `public override void ExecuteAction(ItemActionData _actionData, bool _bReleased)`
- 1173 · [prot] `public virtual void TryExecuteAction(ItemActionData _actionData)`
- 1357 · [prot] `public virtual bool checkAmmo(ItemActionData _actionData)`
- 1367 · [pub] `public bool HasInfiniteAmmo(ItemActionData _actionData)`
- 1372 · [pub] `public bool HasInfiniteAmmo(ItemValue _itemValue, EntityAlive _entity)`
- 1377 · [prot] `public virtual float updateAccuracy(ItemActionData _actionData, bool _isAimingGun, float deltaTickTime)`
- 1412 · [pub] `[Conditional("DEVELOPMENT_BUILD")] [Conditional("UNITY_EDITOR")] public static void ResetOldAccuracy()`
- 1419 · [pub] `public virtual float GetRange(ItemActionData _actionData)`
- 1424 · [pub] `public virtual int GetMaxAmmoCount(ItemActionData _actionData)`
- 1429 · [pub] `public virtual int GetBurstCount(ItemActionData _actionData)`
- 1434 · [pub] `public virtual float GetIdealRangeForAI(ItemActionData _actionData)`
- 1439 · [prot] `public virtual Vector3 getDirectionOffset(ItemActionDataRanged _actionData, Vector3 _forward, int _shotOffset = 0)`
- 1451 · [prot] `public virtual Vector3 getDirectionRandomOffset(ItemActionDataRanged _actionData, Vector3 _forward)`
- 1463 · [prot] `public virtual Vector3 fireShot(int _shotIdx, ItemActionDataRanged _actionData, ref bool hitEntityFound)`
- 1589 · [prot] `public float getDamageBlock(ItemActionDataRanged _actionData)`
- 1595 · [prot] `public float getDamageEntity(ItemActionDataRanged _actionData)`
- 1601 · [prot] `public virtual int GetActionEffectsValues(ItemActionData _actionData, out Vector3 _startPos, out Vector3 _direction)`
- 1609 · [pub] `public override int GetInitialMeta(ItemValue _itemValue)`
- 1614 · [pub] `public override WorldRayHitInfo GetExecuteActionTarget(ItemActionData _actionData)`
- 1670 · [pub] `public override void GetItemValueActionInfo(ref List<string> _infoList, ItemValue _itemValue, XUi _xui, int _actionIndex = 0)`

### ItemActionMelee

`src/ItemActionMelee.cs:5-279` · 275 LOC · class · база: ItemActionAttack · домен ITEMS

Ближний бой: ExecuteAction, hitTheTarget, выносливость

**Методы**

- 28 · [pub] `public override ItemActionData CreateModifierData(ItemInventoryData _invData, int _indexInEntityOfAction)`
- 33 · [pub] `public override ItemClass.EnumCrosshairType GetCrosshairType(ItemActionData _actionData)`
- 42 · [pub] `public override WorldRayHitInfo GetExecuteActionTarget(ItemActionData _actionData)`
- 85 · [pub] `public override void ExecuteAction(ItemActionData _actionData, bool _bReleased)`
- 128 · [prot] `public override bool isShowOverlay(ItemActionData actionData)`
- 155 · [priv] `public bool checkHarvesting(ItemActionData _actionData, out AttackHitInfo myAttackHitInfo)`
- 195 · [pub] `public override bool IsActionRunning(ItemActionData _actionData)`
- 205 · [pub] `public override void OnHoldingUpdate(ItemActionData _actionData)`
- 247 · [prot] `public virtual void hitTheTarget(InventoryDataMelee _actionData, WorldRayHitInfo hitInfo, float damageScale)`

### Inventory

`src/Inventory.cs:11-869` · 859 LOC · class · база: InventoryBase · домен ITEMS

Панель быстрого доступа игрока/сущности: holdingItem*, SetSelectedSlot, GetItem*, ModifyValue

**Конструкторы**

- 86 · [pub] `public Inventory(EntityAlive _entity, int _slotCount)`
- 96 · [pub] `public Inventory(ItemStackGrid _grid, int _selectedSlot)`
**Поля**

- 13 · [pub] `public const byte Version = 1`
- 15 · [pub] `public EntityAlive entity`
- 23 · [pub] `public ToolBeltUsageEventData.ChangeTypes? ToolBeltChangeType`
- 25 · [pub] `public bool SuppressToolBeltUsageLog`
- 27 · [pub] `public ItemValue ToolBeltPreviousItem`
**Свойства**

- 32 · [pub] `public int Length => ...`
- 34 · [priv] `public int SlotCount {get}`
- 37 · [priv] `public ItemStackGrid ItemGrid {get}`
- 40 · [pub] `public Hand Hand => ...`
- 42 · [priv] `public int SelectedSlot {get}`
- 50 · [priv] `public int FocusedSlot {get}`
- 58 · [pub] `public ItemValue holdingItemItemValue => ...`
- 60 · [pub] `public ItemStack holdingItemStack => ...`
- 62 · [pub] `public ItemClass holdingItem => ...`
- 64 · [pub] `public int holdingCount => ...`
- 66 · [pub] `public ItemInventoryData holdingItemData => ...`
- 68 · [pub] `public int holdingItemIdx => ...`
- 70 · [pub] `public int holdingItemDataSlotNoBarehandFallback => ...`
**Индексаторы**

- 72 · [pub] `public ItemStack this[int _idx]`
**Методы**

- 105 · [pub] `public void SetSelectedSlot(int _slot)`
- 111 · [pub] `public ItemStack GetStackAt(int _idx)`
- 116 · [pub] `public int ChangeSlotCount(int _idx, int _delta)`
- 121 · [pub] `public int RemoveItemFromSlotAndLog(ItemStackGrid _grid, int _idx, int _count)`
- 158 · [pub] `public void SetStackAt(int _idx, ItemStack _stack)`
- 181 · [priv] `public static bool IsVariantHelperShapeChange(ItemValue _new, ItemValue _previous)`
- 191 · [priv] `public void LogToolBeltUsageEvent(ItemValue itemValue, ItemValue previousItemValue, int index, int stack_count)`
- 297 · [pub] `public List<ItemStack> ReadInto(PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 317 · [pub] `public void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 324 · [priv] `public void OnSlotChanged(int _idx)`
- 333 · [priv] `public int FindPreferredSlot(int _itemType, int _startSlotIdx)`
- 346 · [pub] `public void CallOnToolbeltChangedInternal()`
- 354 · [pub] `public void SetSlots(ItemStack[] _slots)`
- 362 · [pub] `public ItemClass GetItemInSlot(int _idx)`
- 367 · [pub] `public ItemInventoryData GetItemDataInSlot(int _idx)`
- 372 · [pub] `public ItemStack GetItemStack(int _idx)`
- 377 · [pub] `public void ModifyValue(ItemValue _originalItemValue, PassiveEffects _passiveEffect, ref float _base_val, ref float _perc_val, FastTags<TagGroup.Global> tags)`
- 385 · [pub] `public bool IsHandBusy()`
- 390 · [pub] `public bool IsHandSwitching()`
- 395 · [pub] `public int GetFocusedItemIdx()`
- 400 · [pub] `public int SetFocusedItemIdx(int _idx)`
- 406 · [pub] `public bool IsHoldingItemActionRunning()`
- 411 · [pub] `public void SetHoldingItemIdxNoHolsterTime(int _inventoryIdx)`
- 416 · [pub] `public void SetHoldingItemIdx(int _inventoryIdx)`
- 421 · [pub] `public void ReconcileHeldItem()`
- 426 · [pub] `public Transform GetHoldingItemTransform()`
- 431 · [pub] `public int GetBestQuickSwapSlot()`
- 436 · [pub] `public void Execute(int _actionIdx, bool _bReleased, PlayerActionsLocal _playerActions = null)`
- 441 · [pub] `public void ReleaseAll(PlayerActionsLocal _playerActions = null)`
- 446 · [pub] `public bool IsHUDDisabled()`
- 451 · [pub] `public string CanInteract()`
- 456 · [pub] `public void Interact()`
- 461 · [pub] `public bool IsHoldingGun()`
- 470 · [pub] `public bool IsHoldingDynamicMelee()`
- 479 · [pub] `public bool IsHoldingBlock()`
- 488 · [pub] `public ItemAction GetHoldingPrimary()`
- 493 · [pub] `public ItemAction GetHoldingSecondary()`
- 498 · [pub] `public ItemActionAttack GetHoldingGun()`
- 503 · [pub] `public ItemActionDynamic GetHoldingDynamicMelee()`
- 508 · [pub] `public ItemClassBlock GetHoldingBlock()`
- 513 · [pub] `public int GetItemCount(ItemValue _itemValue, bool _bConsiderTexture = false, int _seed = -1, int _meta = -1, bool _ignoreModdedItems = true)`
- 527 · [pub] `public int GetItemCount(FastTags<TagGroup.Global> itemTags, int _seed = -1, int _meta = -1, bool _ignoreModdedItems = true)`
- 541 · [pub] `public override bool AddItem(ItemStack _itemStack)`
- 547 · [pub] `public bool AddItem(ItemStack _itemStack, out int _slot)`
- 552 · [pub] `public bool AddItem(ItemStack _itemStack, int _startSlot, int _slotCount, out int _slot)`
- 588 · [pub] `public bool ReturnItem(ItemStack _itemStack)`
- 606 · [pub] `public bool AddItemAtSlot(ItemStack _itemStack, int _slot)`
- 629 · [pub] `public int DecItem(ItemValue _itemValue, int _count, bool _ignoreModdedItems = false, IList<ItemStack> _removedItems = null)`
- 656 · [priv] `public void clearSlotByIndex(int _idx)`
- 670 · [pub] `public void SetItem(int _idx, ItemStack _itemStack)`
- 675 · [pub] `public void SetItem(int _idx, ItemValue _itemValue, int _count)`
- 692 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _eventParms)`
- 702 · [pub] `public ItemStack GetItem(int _idx)`
- 707 · [pub] `public bool DecHoldingItem(int _count)`
- 740 · [pub] `public float GetLightLevel()`
- 770 · [pub] `public IEnumerator SimulateActionExecution(int _actionIdx, ItemStackGrid _sourceGrid, int _sourceIdx)`
- 775 · [pub] `public bool CanStack(ItemStack _itemStack)`
- 787 · [pub] `public bool CanStackNoEmpty(ItemStack _itemStack)`
- 799 · [pub] `public override (bool anyMoved, bool allMoved) TryStackItem(int startIndex, ItemStack _itemStack)`
- 826 · [pub] `public bool CanTakeItem(ItemStack _itemStack)`
- 842 · [pub] `public void Cleanup()`
- 848 · [pub] `public override void PerformActionOnSlots(Action<ItemStack> _action)`
- 856 · [pub] `public override bool HasItem(ItemValue _item)`
- 861 · [pub] `public bool CanMoveToSlot(ItemStack _itemStack, int _slotIdx)`

### Equipment

`src/Equipment.cs:10-1101` · 1092 LOC · class · база: — · домен ITEMS

Экипировка (слоты брони, косметика); ModifyValue/FireEvent — источник для EffectManager

**Конструкторы**

- 89 · [pub] `public Equipment()`
- 94 · [pub] `public Equipment(EntityAlive _entity)`
**Поля**

- 20 · [priv] `public const int CurrentSaveVersion = 6`
- 38 · [pub] `public List<int> m_unlockedCosmetics = new List<int>()`
- 40 · [pub] `public int tempCosmeticSlotIndex = -1`
- 42 · [pub] `public ItemClass tempCosmeticSlot`
- 53 · [pub] `public float CurrentLowestDurability = 1f`
- 61 · [priv] `public static FastTags<TagGroup.Global> physicalDamageTypes = FastTags<TagGroup.Global>.Parse("piercing,bashing,slashing,crushing,none,corrosive")`
- 64 · [priv] `public static FastTags<TagGroup.Global> coreDamageResist = FastTags<TagGroup.Global>.Parse("coredamageresist")`
- 67 · [pub] `public static Dictionary<int, string> CosmeticMappingIDString = new Dictionary<int, string>()`
- 69 · [pub] `public static Dictionary<string, int> CosmeticMappingStringID = new Dictionary<string, int>()`
**Свойства**

- 71 · [pub] `public ItemStackGrid ItemGrid => ...`
- 73 · [pub] `public ItemClass[] CosmeticSlots {get; set}`
**Методы**

- 103 · [pub] `public ItemClass GetCosmeticSlot(int index, bool useTemporary)`
- 116 · [pub] `public void SetCosmeticSlot(ItemClassArmor itemClass)`
- 133 · [pub] `public void SetCosmeticSlot(int slotID, int id)`
- 172 · [pub] `public int[] GetCosmeticIDs()`
- 190 · [pub] `public void ClearCosmeticSlots()`
- 202 · [pub] `public void UnlockCosmeticItem(ItemClass itemClass)`
- 224 · [pub] `public void ModifyValue(ItemValue _originalItemValue, PassiveEffects _passiveEffect, ref float _base_val, ref float _perc_val, FastTags<TagGroup.Global> tags, bool _`
- 236 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, I`
- 248 · [pub] `public (bool isUnlocked, EntitlementSetEnum set) HasCosmeticUnlocked(ItemClass itemClass)`
- 271 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _params)`
- 283 · [pub] `public void DropItems()`
- 297 · [priv] `public void updateInsulation()`
- 311 · [prot] `public void DropItemOnGround(ItemValue _itemValue)`
- 317 · [pub] `public float GetTotalInsulation()`
- 322 · [pub] `public float GetTotalWaterproof()`
- 327 · [pub] `public int GetSlotCount()`
- 332 · [pub] `public ItemValue GetSlotItem(int index)`
- 341 · [pub] `public bool HasAnyItems()`
- 353 · [pub] `public void PerformActionOnSlots(Action<ItemValue> _action)`
- 365 · [pub] `public void SetTempCosmeticSlot(int index, ItemClass itemClass)`
- 371 · [pub] `public void ClearTempCosmeticSlot()`
- 377 · [pub] `public void ApplyTempCosmeticSlot()`
- 389 · [pub] `public void CalcDamage(ref int entityDamageTaken, ref int armorDamageTaken, FastTags<TagGroup.Global> damageTypeTag, EntityAlive attacker, ItemValue attackingItem)`
- 408 · [pub] `public float GetTotalPhysicalArmorRating(EntityAlive attacker, ItemValue attackingItem)`
- 419 · [pub] `public List<ItemValue> GetArmor()`
- 439 · [pub] `public bool CheckBreakUseItems()`
- 469 · [pub] `public void SetSlotItem(int index, ItemValue value)`
- 502 · [priv] `public void TeardownSlot(int _index)`
- 534 · [priv] `public void BuildSlot(int _index)`
- 542 · [priv] `public void OnEquipmentChanged()`
- 553 · [priv] `public void LogEquipmentUsageEvent(ItemValue previousItem, ItemValue currentItem)`
- 606 · [pub] `public void FireEventsForSlots(MinEventTypes _event, int _flags = -1)`
- 623 · [pub] `public void FireEventsForSetSlots()`
- 629 · [pub] `public void FireEventsForChangedSlots()`
- 687 · [pub] `public void Update()`
- 705 · [pub] `public void SetPreferredItemSlot(int _slot, ItemValue _itemValue)`
- 713 · [pub] `public int PreferredItemSlot(ItemValue _itemValue)`
- 725 · [pub] `public int PreferredItemSlot(ItemStack _itemStack)`
- 737 · [pub] `public void Write(PooledBinaryWriter writer, StreamModeWrite _eStreamMode)`
- 759 · [pub] `public static Equipment Read(PooledBinaryReader reader, StreamModeRead _eStreamMode)`
- 766 · [pub] `public void ReadInto(PooledBinaryReader reader, StreamModeRead _eStreamMode)`
- 855 · [pub] `public virtual bool ReturnItem(ItemStack _itemStack)`
- 870 · [pub] `public void InitializeEquipmentTransforms()`
- 879 · [priv] `public void AddArmorGroup(string armorGroup, int quality)`
- 901 · [priv] `public void ResetArmorGroups()`
- 918 · [pub] `public int GetArmorGroupCount(string armorGroup)`
- 927 · [pub] `public int GetArmorGroupLowestQuality(string armorGroup)`
- 936 · [pub] `public static void AddCosmeticMapping(int ID, string name)`
- 942 · [pub] `public static void SetupCosmeticMapping()`

### Recipe

`src/Recipe.cs:3-316` · 314 LOC · class · база: — · домен ITEMS

Рецепт (ingredients, craftingArea, craftingTime, tags, Effects)

**Поля**

- 8 · [pub] `public static FastTags<TagGroup.Global> MaterialBased = FastTags<TagGroup.Global>.Parse("materialbased")`
- 10 · [pub] `public static FastTags<TagGroup.Global> LearnableRecipe = FastTags<TagGroup.Global>.Parse("learnable")`
- 12 · [pub] `public int itemValueType`
- 14 · [pub] `public int count`
- 16 · [pub] `public List<ItemStack> ingredients = new List<ItemStack>()`
- 18 · [pub] `public bool wildcardForgeCategory`
- 20 · [pub] `public bool wildcardCampfireCategory`
- 22 · [pub] `public bool materialBasedRecipe`
- 24 · [pub] `public int craftingToolType`
- 26 · [pub] `public float craftingTime`
- 28 · [pub] `public string craftingArea`
- 30 · [pub] `public string tooltip`
- 32 · [pub] `public int unlockExpGain`
- 34 · [pub] `public int craftExpGain`
- 36 · [pub] `public bool UseIngredientModifier = true`
- 38 · [pub] `public FastTags<TagGroup.Global> tags`
- 40 · [pub] `public bool IsTrackable = true`
- 42 · [pub] `public bool isQuest`
- 44 · [pub] `public bool isChallenge`
- 46 · [pub] `public bool IsTracked`
- 48 · [pub] `public bool IsScrap`
- 50 · [pub] `public int craftingTier = -1`
- 52 · [pub] `public MinEffectController Effects`
**Свойства**

- 54 · [priv] `public bool IsLearnable {get}`
**Методы**

- 62 · [pub] `public List<ItemStack> GetIngredientsSummedUp()`
- 67 · [pub] `public void Init()`
- 95 · [pub] `public void AddIngredient(ItemValue _itemValue, int _count)`
- 108 · [pub] `public void AddIngredients(List<ItemStack> _items)`
- 113 · [pub] `public string GetName()`
- 123 · [pub] `public string GetIcon()`
- 133 · [pub] `public bool CanCraft(IList<ItemStack> _itemStack, EntityAlive _ea = null, int _craftingTier = -1)`
- 174 · [pub] `public bool CanCraftAny(IList<ItemStack> _itemStack, EntityAlive _ea = null)`
- 222 · [pub] `public bool IsUnlocked(EntityPlayer _ep)`
- 235 · [pub] `public int GetCraftingTier(EntityPlayer _ep)`
- 244 · [pub] `public ItemClass GetOutputItemClass()`
- 249 · [pub] `public bool ContainsIngredients(ItemValue[] _items)`
- 264 · [pub] `public bool CanBeCraftedWith(Dictionary<ItemValue, int> _items)`
- 269 · [pub] `public void Write(PooledBinaryWriter _bw)`
- 285 · [pub] `public static Recipe Read(PooledBinaryReader _br)`
- 304 · [pub] `public override string ToString()`
- 309 · [pub] `public void ModifyValue(PassiveEffects _passiveEffect, ref float _base_val, ref float _perc_val, FastTags<TagGroup.Global> tags, int _craftingTier = 1)`

### CraftingManager

`src/CraftingManager.cs:5-337` · 333 LOC · class · база: — · домен ITEMS

Реестр рецептов, разблокировка/избранное, ClearAllRecipes, GetRecipes(name)

**Конструкторы**

- 46 · [priv] `static CraftingManager()`
**Поля**

- 18 · [priv] `public static List<Recipe> recipes`
- 21 · [priv] `public static bool bSorted`
- 24 · [priv] `public static DictionaryKeyList<string, int> lockedRecipeNames`
- 27 · [priv] `public static List<RecipeLockTypes> lockedRecipeTypes`
- 30 · [priv] `public static Dictionary<string, WorkstationData> craftingAreaData`
- 33 · [pub] `public static HashSet<string> UnlockedRecipeList`
- 35 · [pub] `public static HashSet<string> FavoriteRecipeList`
- 37 · [pub] `public static HashSet<string> AlreadyCraftedList`
- 39 · [priv] `public static readonly List<Recipe> nonScrapableRecipes`
- 42 · [pub] `public static readonly ReadOnlyCollection<Recipe> NonScrapableRecipes`
**Методы**

- 60 · [pub] `public static void InitForNewGame()`
- 69 · [pub] `public static void PostInit()`
- 78 · [priv] `public static void cacheNonScrapableRecipes()`
- 91 · [pub] `public static void ClearAllRecipes()`
- 96 · [pub] `public static void ClearLockedData()`
- 102 · [pub] `public static void ClearAllGeneralRecipes()`
- 115 · [pub] `public static void ClearRecipe(Recipe _r)`
- 120 · [pub] `public static void ClearCraftAreaRecipes(string _craftArea, ItemValue _craftTool)`
- 133 · [pub] `public static void AddRecipe(Recipe _recipe)`
- 139 · [pub] `public static bool RecipeIsFavorite(Recipe _recipe)`
- 144 · [pub] `public static void LockRecipe(string _recipeName, RecipeLockTypes locktype = RecipeLockTypes.Item)`
- 158 · [pub] `public static void UnlockRecipe(Recipe _recipe, EntityPlayer _entity)`
- 171 · [pub] `public static void UnlockRecipe(string _recipeName, EntityPlayer _entity)`
- 184 · [pub] `public static void ToggleFavoriteRecipe(Recipe _recipe)`
- 197 · [pub] `public static int GetLockedRecipeCount()`
- 202 · [pub] `public static int GetUnlockedRecipeCount()`
- 207 · [pub] `public static List<Recipe> GetRecipes()`
- 212 · [pub] `public static Recipe GetRecipe(string _itemName)`
- 224 · [pub] `public static List<Recipe> GetRecipes(string _itemName)`
- 237 · [pub] `public static List<Recipe> GetAllRecipes()`
- 242 · [pub] `public static List<Recipe> GetNonScrapableRecipes(string _itemName)`
- 256 · [pub] `public static List<Recipe> GetAllRecipes(string _itemName)`
- 270 · [pub] `public static void GetFavoriteRecipesFromList(ref List<Recipe> recipeList)`
- 284 · [pub] `public static Recipe GetScrapableRecipe(ItemValue _itemValue, int _count = 1)`
- 317 · [pub] `public static void AddWorkstationData(WorkstationData workstationData)`
- 329 · [pub] `public static WorkstationData GetWorkstationData(string workstationName)`

### ItemClassesFromXml

`src/ItemClassesFromXml.cs:8-392` · 385 LOC · class · база: — · домен XML_LOADING

Парсер items.xml (parseItem: Extends, Class, property, ActionN, effect_group, stats) + CreateItemsFromBlocks

**Методы**

- 10 · [pub] `public static void CreateItemsFromBlocks()`
- 26 · [pub] `public static IEnumerator CreateItems(XmlFile _xmlFile)`
- 60 · [priv] `public static void parseItem(XElement _node)`
- 304 · [priv] `public static void parseAnimation(XElement _node)`
- 353 · [priv] `public static void parseNoise(XElement _node)`

### ItemClassBlock

`src/ItemClassBlock.cs:6-241` · 236 LOC · class · база: ItemClass · домен ITEMS

ItemClass-обёртка для блока (создаётся для каждого блока автоматически)

**Конструкторы**

- 14 · [pub] `public ItemClassBlock()`
**Поля**

- 9 · [priv] `public static readonly Vector3 renderOffsetV = new Vector3(-0.5f, -0.5f, -0.5f)`
**Свойства**

- 12 · [pub] `public override bool IsLimitedItem => ...`
**Методы**

- 21 · [pub] `public override void Init()`
- 41 · [pub] `public override bool IsActionRunning(ItemInventoryData _data)`
- 46 · [pub] `public override bool IsBlock()`
- 51 · [pub] `public override bool IsProp()`
- 56 · [pub] `public override Block GetBlock()`
- 61 · [pub] `public override string GetItemName()`
- 66 · [pub] `public override string GetLocalizedItemName()`
- 71 · [pub] `public override bool HasAnyTags(FastTags<TagGroup.Global> _tags)`
- 76 · [pub] `public override bool HasAllTags(FastTags<TagGroup.Global> _tags)`
- 81 · [priv] `public BlockValue GetBlockValueFromItemValue(ItemValue _itemValue)`
- 92 · [pub] `public override InstanceHandle<GameObject> CloneModel(ItemValue _itemValue, Transform _parent, BlockShape.MeshPurpose _purpose)`
- 97 · [pub] `public static Transform CreateMesh(GameObject _go, World _world, BlockValue _blockValue, Vector3[] _vertices, Vector3 _worldPos, Transform _parent, BlockShape.MeshPu`
- 139 · [pub] `public static Transform CreateMeshOfType(GameObject _go, World _world, BlockValue _blockValue, Vector3[] _vertices, Vector3 _worldPos, Transform _parent, BlockShape.`
- 181 · [pub] `public override EnumCrosshairType GetCrosshairType(ItemInventoryData _holdingData)`
- 186 · [pub] `public override RenderCubeType GetFocusType(ItemInventoryData _data)`
- 191 · [pub] `public override float GetFocusRange()`
- 196 · [pub] `public override void ExecuteAction(int _actionIdx, ItemInventoryData _data, bool _bReleased, PlayerActionsLocal _playerActions)`
- 212 · [pub] `public override bool IsFocusBlockInside()`
- 217 · [pub] `public override Vector3 GetDroppedCorrectionRotation()`
- 222 · [pub] `public override Vector3 GetCorrectionRotation()`
- 227 · [pub] `public override Vector3 GetCorrectionPosition()`
- 232 · [pub] `public override Vector3 GetCorrectionScale()`
- 237 · [pub] `public override bool CanHold()`

### ItemClassArmor

`src/ItemClassArmor.cs:3-77` · 75 LOC · class · база: ItemClass · домен ITEMS

Предмет-броня (слоты экипировки, KeepOnDeath, CanEquip)

**Поля**

- 6 · [pub] `public const string PropEquipSlot = "EquipSlot"`
- 8 · [priv] `public const string PropArmorGroup = "ArmorGroup"`
- 11 · [priv] `public const string PropIsCosmetic = "IsCosmetic"`
- 14 · [priv] `public const string PropKeepOnDeath = "KeepOnDeath"`
- 17 · [priv] `public const string PropAllowUnEquip = "AllowUnEquip"`
- 20 · [priv] `public const string PropAutoEquip = "AutoEquip"`
- 23 · [priv] `public const string PropReplaceByTag = "ReplaceByTag"`
- 26 · [pub] `public EquipmentSlots EquipSlot = EquipmentSlots.Count`
- 28 · [pub] `public string[] ArmorGroup`
- 30 · [pub] `public bool IsCosmetic = true`
- 32 · [pub] `public int CosmeticID = -1`
- 37 · [pub] `public bool AllowUnEquip = true`
- 39 · [pub] `public bool AutoEquip`
- 41 · [pub] `public string ReplaceByTag`
**Методы**

- 43 · [pub] `public override bool KeepOnDeath()`
- 48 · [pub] `public override void Init()`
- 65 · [pub] `public override bool CanEquip()`

### ItemClassModifier

`src/ItemClassModifier.cs:4-115` · 112 LOC · class · база: ItemClass · домен ITEMS

Мод предмета (item_modifiers.xml): installable/blocked/modifier tags, type

**Поля**

- 13 · [pub] `public static ItemClassModifier[] modList = new ItemClassModifier[1000]`
- 15 · [pub] `public FastTags<TagGroup.Global> InstallableTags`
- 17 · [pub] `public FastTags<TagGroup.Global> DisallowedTags`
- 19 · [pub] `public FastTags<TagGroup.Global> ModifierTags`
- 21 · [pub] `public ModifierTypes Type`
- 23 · [pub] `public Dictionary<string, DynamicProperties> PropertyOverrides`
- 25 · [pub] `public float CosmeticInstallChance`
- 27 · [pub] `public static FastTags<TagGroup.Global> CosmeticModTypes = FastTags<TagGroup.Global>.Parse("dye,nametag,charm")`
- 29 · [pub] `public static FastTags<TagGroup.Global> CosmeticItemTags = FastTags<TagGroup.Global>.Parse("canHaveCosmetic")`
- 31 · [priv] `public static List<int> modIds = new List<int>()`
**Методы**

- 34 · [pub] `public static ItemClassModifier GetItemModWithAnyTags(FastTags<TagGroup.Global> tags, FastTags<TagGroup.Global> installedModTypes, GameRandom random)`
- 52 · [pub] `public override bool HasAnyTags(FastTags<TagGroup.Global> _tags)`
- 57 · [pub] `public override bool HasAllTags(FastTags<TagGroup.Global> _tags)`
- 62 · [pub] `public static ItemClassModifier GetCosmeticItemMod(FastTags<TagGroup.Global> itemTags, FastTags<TagGroup.Global> installedModTypes, GameRandom random)`
- 81 · [pub] `public static ItemClassModifier GetDesiredItemModWithAnyTags(FastTags<TagGroup.Global> tags, FastTags<TagGroup.Global> installedModTypes, FastTags<TagGroup.Global> d`
- 101 · [pub] `public bool GetPropertyOverride(string _propertyName, string _itemName, ref string _value)`

### TypedMetadataValue

`src/TypedMetadataValue.cs:1-140` · 140 LOC · class · база: — · домен ITEMS

Значение метаданных ItemValue (тип + значение, сериализуется)

**Конструкторы**

- 33 · [priv] `public TypedMetadataValue(object val, TypeTag tag)`
**Методы**

- 17 · [pub] `public static TypeTag StringToTag(string str)`
- 28 · [pub] `public TypeTag GetTypeTag()`
- 40 · [pub] `public static bool TryCreate(object val, TypeTag tag, out TypedMetadataValue result)`
- 51 · [pub] `public object GetValue()`
- 56 · [pub] `public bool SetValue(object val)`
- 66 · [priv] `public static bool ValueMatchesTag(object val, TypeTag tag)`
- 82 · [pub] `public static void Write(TypedMetadataValue tmv, PooledBinaryWriter writer)`
- 102 · [pub] `public static TypedMetadataValue Read(PooledBinaryReader reader)`
- 121 · [pub] `public override bool Equals(object other)`
- 130 · [pub] `public override int GetHashCode()`
- 135 · [pub] `public TypedMetadataValue Clone()`

### LootManager

`src/LootManager.cs:3-87` · 85 LOC · class · база: — · домен LOOT

Выдача лута: LootContainerOpened (блоки, вызовы из TEFeatureStorage/GameManager), LootBagOpened (мешки EntityLootContainer), StackUp; выходят раньше при Touched/не пустом

**Конструкторы**

- 14 · [pub] `public LootManager(WorldBase _world)`
**Поля**

- 5 · [pub] `public GameRandom Random`
- 10 · [pub] `public static float[] POITierMod`
- 12 · [pub] `public static float[] POITierBonus`
**Методы**

- 20 · [pub] `public void LootContainerOpened(TEFeatureStorage _tileEntity, int _entityIdThatOpenedIt, FastTags<TagGroup.Global> _containerTags)`
- 56 · [pub] `public void LootBagOpened(Bag _bag, Entity _bagOwner, int _entityIdThatOpenedIt)`

### LootContainer

`src/LootContainer.cs:6-830` · 825 LOC · class · база: — · домен LOOT

Определение контейнера лута (loot.xml): size, count, groups, probabilities; Spawn/GetRewardItem/SpawnLootItemsFromList

**Поля**

- 133 · [priv] `public static readonly Dictionary<string, LootContainer> lootContainers = new CaseInsensitiveStringDictionary<LootContainer>()`
- 136 · [pub] `public static readonly Dictionary<string, LootGroup> lootGroups = new Dictionary<string, LootGroup>()`
- 138 · [pub] `public static readonly Dictionary<string, LootQualityTemplate> lootQualityTemplates = new Dictionary<string, LootQualityTemplate>()`
- 140 · [pub] `public static readonly Dictionary<string, LootProbabilityTemplate> lootProbTemplates = new Dictionary<string, LootProbabilityTemplate>()`
- 142 · [pub] `public string Name`
- 144 · [pub] `public string soundOpen`
- 146 · [pub] `public string soundClose`
- 148 · [pub] `public Vector2i size`
- 150 · [pub] `public float openTime`
- 152 · [pub] `public int minCount`
- 154 · [pub] `public int maxCount`
- 156 · [pub] `public DestroyOnClose destroyOnClose`
- 158 · [pub] `public string lootQualityTemplate`
- 160 · [pub] `public List<string> BuffActions`
- 162 · [pub] `public string OnOpenEvent = ""`
- 164 · [pub] `public bool ignoreLootAbundance`
- 166 · [pub] `public bool useUnmodifiedLootstage`
- 168 · [pub] `public bool UniqueItems`
- 170 · [pub] `public bool IgnoreLootProb`
- 172 · [pub] `public readonly List<LootEntry> itemsToSpawn = new List<LootEntry>()`
- 174 · [pub] `public static Dictionary<EntityPlayer, string[]> OverrideItems = new Dictionary<EntityPlayer, string[]>()`
- 176 · [pub] `public static float GlobalCountModifier = 1f`
- 178 · [pub] `public static float FoodCountModifier = 1f`
- 180 · [pub] `public static float DrinkCountModifier = 1f`
- 182 · [pub] `public static float AmmoCountModifier = 1f`
- 184 · [pub] `public static float MedicalCountModifier = 1f`
- 186 · [pub] `public static float ResourceCountModifier = 1f`
- 188 · [pub] `public static float ArmorCountModifier = 1f`
- 190 · [pub] `public static float MeleeCountModifier = 1f`
- 192 · [pub] `public static float RangedCountModifier = 1f`
- 194 · [pub] `public static float DukesCountModifier = 1f`
- 196 · [pub] `public static float MagazinesCountModifier = 1f`
- 198 · [pub] `public static float BookCountModifier = 1f`
- 200 · [pub] `public static float TreasureMapChance = 1f`
- 202 · [pub] `public static int LootMaxTier = 6`
- 204 · [pub] `public static float LootTimerModifier = 1f`
- 206 · [pub] `public static float LootBagChance = 1f`
- 208 · [pub] `public static bool NoLoot = false`
- 210 · [pub] `public static FastTags<TagGroup.Global> foodTags = FastTags<TagGroup.Global>.Parse("food")`
- 212 · [pub] `public static FastTags<TagGroup.Global> drinksTags = FastTags<TagGroup.Global>.Parse("drinks")`
- 214 · [pub] `public static FastTags<TagGroup.Global> ammoTags = FastTags<TagGroup.Global>.Parse("ammo")`
- 216 · [pub] `public static FastTags<TagGroup.Global> medicalTags = FastTags<TagGroup.Global>.Parse("medical")`
- 218 · [pub] `public static FastTags<TagGroup.Global> junkTags = FastTags<TagGroup.Global>.Parse("junk")`
- 220 · [pub] `public static FastTags<TagGroup.Global> armorTags = FastTags<TagGroup.Global>.Parse("armor,armorParts")`
- 222 · [pub] `public static FastTags<TagGroup.Global> meleeTags = FastTags<TagGroup.Global>.Parse("melee,meleeParts")`
- 224 · [pub] `public static FastTags<TagGroup.Global> rangedTags = FastTags<TagGroup.Global>.Parse("ranged,rangedParts")`
- 226 · [pub] `public static FastTags<TagGroup.Global> dukesTags = FastTags<TagGroup.Global>.Parse("dukes")`
- 228 · [pub] `public static FastTags<TagGroup.Global> magazineTags = FastTags<TagGroup.Global>.Parse("csm")`
- 230 · [pub] `public static FastTags<TagGroup.Global> booksTags = FastTags<TagGroup.Global>.Parse("books")`
- 232 · [pub] `public static FastTags<TagGroup.Global> treasureTags = FastTags<TagGroup.Global>.Parse("treasureMap")`
**Методы**

- 234 · [pub] `public static void InitStatic()`
- 239 · [pub] `public void Init()`
- 244 · [pub] `public static void Cleanup()`
- 252 · [pub] `public static bool IsLoaded()`
- 257 · [pub] `public static LootContainer GetLootContainer(string _name, bool _errorOnMiss = true)`
- 274 · [pub] `public static ItemStack GetRewardItem(string lootGroup, float questDifficulty)`
- 290 · [priv] `public static bool SpawnItem(GameRandom random, LootEntry template, ItemValue lootItemValue, int countToSpawn, List<ItemStack> spawnedItems, ref int slotsLeft, float`
- 449 · [pub] `public static int RandomSpawnCount(GameRandom random, int min, int max, float abundance)`
- 474 · [priv] `public static bool SpawnAllItemsFromList(GameRandom random, List<LootEntry> itemSet, float abundance, List<ItemStack> spawnedItems, ref int slotsLeft, float playerLe`
- 515 · [priv] `public static bool SpawnItemsFromGroup(GameRandom random, LootGroup group, int numToSpawn, float abundance, List<ItemStack> spawnedItems, ref int slotsLeft, float ga`
- 538 · [pub] `public static bool SpawnLootItemsFromList(GameRandom random, List<LootEntry> itemSet, int numToSpawn, float abundance, List<ItemStack> spawnedItems, ref int slotsLef`
- 633 · [priv] `public static int RandomCountFromSandboxTags(GameRandom rand, ItemValue itemValue, int itemSpawnCount)`
- 693 · [priv] `public static (int, bool) RandomCountFromSandbox(GameRandom _random, LootGroup _group, int _minCount, int _maxCount, float _abundance)`
- 704 · [priv] `public static float GetCountMultiplierFromSandbox(LootGroup.AbundanceLootModTypes abundanceType)`
- 724 · [priv] `public static float GetSandboxProb(ItemClass _item)`
- 734 · [priv] `public static float getProbability(EntityPlayer _player, LootEntry _item, float _lootstage, bool _ignoreLootProb)`
- 783 · [pub] `public void ExecuteBuffActions(int instigatorId, EntityAlive target)`
- 794 · [pub] `public List<ItemStack> Spawn(GameRandom random, int _maxItems, float playerLevelPercentage, float rareLootChance, EntityPlayer player, FastTags<TagGroup.Global> cont`
- 823 · [priv] `[Conditional("DEBUG_LOOTLOG")] public static void LootLog(string _name, string _format = "", params object[] _args)`

### TEFeatureStorage

`src/TEFeatureStorage.cs:8-628` · 621 LOC · class · база: TEFeatureAbs, IInventory, IItemStackGridHolder, IHasWorldAddress · домен TILE_ENTITIES

Фича хранилища контейнера-блока (LootList, размер, открытие)

**Поля**

- 18 · [priv] `public const int Version = 20`
- 21 · [pub] `public static string PropLootList = "LootList"`
- 23 · [pub] `public static string PropAlternateLootList = "AlternateLootList"`
- 25 · [pub] `public static string PropLootStageMod = "LootStageMod"`
- 27 · [pub] `public static string PropLootStageBonus = "LootStageBonus"`
- 29 · [pub] `public static string PropIsJammed = "IsJammed"`
- 31 · [pub] `public static string PropIsQuestLoot = "IsQuestLoot"`
- 48 · [pub] `public List<AlternateLootEntry> AlternateLootList`
**Свойства**

- 56 · [priv] `public float LootStageMod {get}`
- 64 · [priv] `public float LootStageBonus {get}`
- 72 · [priv] `public string lootListName {get; set}`
- 75 · [pub] `public ItemStackGrid ItemGrid => ...`
**Методы**

- 77 · [pub] `public override void Init(TileEntityComposite _parent, TileEntityFeatureData _featureData)`
- 130 · [priv] `public void OnSlotChanged(int _index)`
- 139 · [prot] `public override void CopyFromInternal(TileEntityComposite _other)`
- 149 · [pub] `public override void OnDestroy()`
- 158 · [pub] `public override void OnAdded(Vector3i _blockPos, BlockValue _blockValue)`
- 169 · [pub] `public override void UpgradeDowngradeFrom(TileEntityComposite _other)`
- 196 · [pub] `public override void ReplacedBy(BlockValue _bvOld, BlockValue _bvNew, TileEntity _teNew)`
- 205 · [pub] `public override void Reset(FastTags<TagGroup.Global> _questTags)`
- 226 · [pub] `public override void UpdateTick(World _world)`
- 258 · [pub] `public override string GetActivationText(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing, string _activateHotkeyMarkup, str`
- 288 · [pub] `public override void InitBlockActivationCommands(Action<BlockActivationCommand, TileEntityComposite.EBlockCommandOrder, TileEntityFeatureData> _addCallback)`
- 294 · [pub] `public override bool OnBlockActivated(ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)`
- 311 · [pub] `public byte GetItemStackGridKey(ItemStackGrid _grid)`
- 316 · [pub] `public ItemStackGrid GetItemStackGrid(byte _key)`
- 321 · [pub] `public void UpdateSlot(int _idx, ItemStack _item)`
- 327 · [pub] `public void RemoveItem(ItemValue _itemValue)`
- 338 · [pub] `public int RemoveItems(ItemValue _itemValue, int _count)`
- 369 · [pub] `public bool IsEmpty()`
- 381 · [pub] `public void SetEmpty()`
- 389 · [pub] `public bool ShouldDestroyOnClose()`
- 399 · [pub] `public bool AddItem(ItemStack _itemStack)`
- 413 · [pub] `public (bool anyMoved, bool allMoved) TryStackItem(int _startIndex, ItemStack _itemStack)`
- 439 · [pub] `public bool HasItem(ItemValue _item)`
- 451 · [pub] `public int CountItem(ItemClass _itemClass)`
- 464 · [pub] `public override void Read(PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 477 · [priv] `public void readInternal(PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 558 · [pub] `public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 574 · [pub] `public override bool OnLockRequestServer(int _lockingPlayerID, PooledBinaryReader _brLocalContext, ushort _channel)`
- 584 · [pub] `public override void OnLockResponseServer(int _lockingPlayerID, PooledBinaryWriter _bwServerContext, ushort _channel)`
- 596 · [pub] `public override bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)`
- 624 · [pub] `public override void OnUnlockedServer(int _unlockingPlayerId, ushort _channel)`

### EntityLootContainer

`src/EntityLootContainer.cs:5-153` · 149 LOC · class · база: EntityContainerAbs · домен ENTITIES

Сущность-мешок с лутом (zpack): Read/Write, GetLootList, SetContent

**Поля**

- 8 · [pub] `public string OverrideLootList = ""`
- 10 · [pub] `public string OverrideName = ""`
**Свойства**

- 12 · [pub] `public override string LocalizedEntityName {get}`
**Методы**

- 24 · [prot] `public override void Awake()`
- 31 · [pub] `public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 39 · [pub] `public override void Read(byte _version, PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 91 · [pub] `public override string GetLootList()`
- 100 · [prot] `public override void HandleNavObject()`
- 109 · [pub] `public void SetContent(ItemStack[] _inventory, int _slotCountOverride = 0)`
- 140 · [pub] `public override int DamageEntity(DamageSource _damageSource, int _strength, bool _criticalHit, float impulseScale = 1f)`
- 149 · [pub] `public override string ToString()`

### Entity

`src/Entity.cs:9-3811` · 3803 LOC · class · база: MonoBehaviour, ILockTarget, IHasWorldAddress, IItemStackGridHolder · домен ENTITIES

База всех сущностей (MonoBehaviour): позиция/вращение, DamageEntity, Kill, Read/Write, блокировки (OnLockRequest*), активация

**Поля**

- 36 · [pub] `public const int EntityIdInvalid = -1`
- 38 · [pub] `public const int cIdCreatorIsServer = -2`
- 40 · [pub] `public const int cClientIdStart = -2`
- 42 · [pub] `public const int cClientIdCreate = -1`
- 44 · [pub] `public const int cClientIdNone = 0`
- 46 · [pub] `public const int cKillAnythingDamage = 99999`
- 48 · [pub] `public const int cIgnoreDamage = -1`
- 54 · [pub] `public bool RootMotion`
- 56 · [pub] `public bool HasDeathAnim`
- 58 · [pub] `public World world`
- 60 · [pub] `public EntityInstanceAssets assets`
- 62 · [pub] `public Transform PhysicsTransform`
- 64 · [pub] `public Transform RootTransform`
- 66 · [pub] `public Transform ModelTransform`
- 68 · [prot] `[NonSerialized] public Vector3 scaledExtent`
- 72 · [pub] `public Bounds boundingBox`
- 74 · [prot] `[NonSerialized] public Collider nativeCollider`
- 78 · [prot] `[NonSerialized] public int interpolateTargetRot`
- 82 · [prot] `[NonSerialized] public int interpolateTargetQRot`
- 90 · [pub] `public int entityId`
- 92 · [pub] `public int clientEntityId`
- 94 · [prot] `[NonSerialized] public float yOffset`
- 98 · [prot] `[NonSerialized] public bool wasOnGround = true`
- 102 · [pub] `public bool onGround`
- 104 · [pub] `public bool isCollided`
- 106 · [pub] `public bool isCollidedHorizontally`
- 108 · [pub] `public bool isCollidedVertically`
- 110 · [prot] `[NonSerialized] public bool isMotionSlowedDown`
- 114 · [prot] `[NonSerialized] public float motionMultiplier`
- 122 · [pub] `public Vector3 prevRotation`
- 124 · [pub] `public Vector3 rotation`
- 126 · [pub] `public Quaternion qrotation = Quaternion.identity`
- 128 · [pub] `public Vector3 position`
- 130 · [pub] `public Vector3 prevPos`
- 132 · [pub] `public Vector3 targetPos`
- 134 · [prot] `[NonSerialized] public Vector3 targetRot`
- 138 · [prot] `[NonSerialized] public Quaternion targetQRot = Quaternion.identity`
- 142 · [pub] `public Vector3i chunkPosAddedEntityTo`
- 144 · [pub] `public Vector3i serverPos`
- 146 · [pub] `public Vector3i serverRot`
- 148 · [pub] `public Vector3[] lastTickPos = new Vector3[5]`
- 150 · [pub] `public Vector3 motion`
- 152 · [pub] `public bool IsMovementReplicated = true`
- 154 · [pub] `public bool IsStuck`
- 156 · [pub] `public bool addedToChunk`
- 162 · [pub] `public bool isSwimming`
- 164 · [pub] `public float inWaterLevel`
- 166 · [pub] `public float inWaterPercent`
- 168 · [pub] `public bool isHeadUnderwater`
- 170 · [prot] `[NonSerialized] public bool bInElevator`
- 174 · [prot] `[NonSerialized] public bool bAirBorne`
- 178 · [pub] `public float stepHeight`
- 180 · [pub] `public float ySize`
- 182 · [pub] `public float distanceWalked`
- 184 · [pub] `public float distanceSwam`
- 186 · [pub] `public float distanceClimbed`
- 188 · [pub] `public float fallDistance`
- 202 · [pub] `public float entityCollisionReduction = 0.9f`
- 204 · [pub] `public bool isEntityRemote`
- 206 · [pub] `public GameRandom rand`
- 208 · [prot] `[NonSerialized] public int ticksExisted`
- 212 · [pub] `public static float updatePositionLerpTimeScale = 8f`
- 214 · [pub] `public static float updateRotationLerpTimeScale = 8f`
- 216 · [pub] `public static float tickPositionMoveTowardsMaxDistance = 3f`
- 218 · [pub] `public static float tickPositionLerpMultiplier = 0.5f`
- 220 · [pub] `public int entityClass`
- 222 · [pub] `public float lifetime`
- 224 · [pub] `public int count`
- 226 · [pub] `public int belongsPlayerId`
- 228 · [pub] `public bool bWillRespawn`
- 230 · [pub] `public ulong WorldTimeBorn`
- 232 · [pub] `public DataItem<bool> IsFlyMode = new DataItem<bool>()`
- 234 · [pub] `public DataItem<bool> IsGodMode = new DataItem<bool>()`
- 236 · [pub] `public DataItem<bool> IsNoCollisionMode = new DataItem<bool>()`
- 238 · [pub] `public EntityFlags entityFlags`
- 240 · [pub] `public EntityType entityType`
- 242 · [pub] `public float lootDropProb`
- 244 · [pub] `public string lootList`
- 246 · [pub] `public Bag bag`
- 248 · [pub] `public int MaxBagSize = 45`
- 250 · [pub] `public float speedForward`
- 252 · [pub] `public float speedStrafe`
- 254 · [pub] `public float speedVertical`
- 268 · [pub] `public int MovementState`
- 290 · [prot] `[NonSerialized] public string mapIcon`
- 294 · [prot] `[NonSerialized] public string compassIcon`
- 298 · [prot] `[NonSerialized] public string compassUpIcon`
- 302 · [prot] `[NonSerialized] public string compassDownIcon`
- 306 · [prot] `[NonSerialized] public string trackerIcon`
- 310 · [pub] `public bool bDead`
- 316 · [pub] `[Preserve] public EModelBase emodel`
- 319 · [pub] `public CharacterControllerAbstract m_characterController`
- 341 · [pub] `public float projectedMove`
- 343 · [pub] `public bool IsRotateToGroundFlat`
- 369 · [pub] `public static int InstanceCount`
- 371 · [pub] `public bool IsDespawned`
- 373 · [prot] `[NonSerialized] public bool markedForUnload`
- 377 · [prot] `[NonSerialized] public MovableSharedChunkObserver movableChunkObserver`
- 381 · [pub] `public bool bIsChunkObserver`
- 383 · [pub] `public NavObject NavObject`
- 385 · [prot] `[NonSerialized] public bool isIgnoredByAI`
- 389 · [pub] `public Entity AttachedToEntity`
- 391 · [prot] `[NonSerialized] public Entity[] attachedEntities`
- 395 · [pub] `public const int cPhysicsMasterTickRate = 2`
- 397 · [pub] `public bool usePhysicsMaster`
- 399 · [pub] `public bool isPhysicsMaster`
- 437 · [prot] `[NonSerialized] public Transform physicsRBT`
- 441 · [prot] `[NonSerialized] public CapsuleCollider physicsCapsuleCollider`
- 445 · [prot] `[NonSerialized] public float physicsColliderRadius`
- 449 · [prot] `[NonSerialized] public float physicsColliderLowerY`
- 453 · [pub] `public float physicsBaseHeight`
- 455 · [pub] `public float physicsHeight`
- 493 · [pub] `public bool spawnByAllowShare`
- 495 · [pub] `public int spawnById = -1`
- 497 · [pub] `public string spawnByName`
- 519 · [priv] `[NonSerialized] public const float cWaterHeightScale = 1.1f`
- 523 · [priv] `[NonSerialized] public static float[] waterLevelDirOffsets = new float[6] { Mathf.Cos(0f), Mathf.Sin(0f), Mathf.Cos(MathF.PI * 2f / 3f), Mathf.Sin(MathF.PI * 2f / 3f`
- 535 · [prot] `[NonSerialized] public List<Bounds> collAABB = new List<Bounds>()`
- 539 · [prot] `[NonSerialized] public float kAddFixedUpdateTimeScale = 1f`
- 543 · [pub] `public EnumRemoveEntityReason unloadReason`
- 549 · [prot] `[NonSerialized] public const int cAttachSlotNone = -1`
**Свойства**

- 567 · [pub] `public FastTags<TagGroup.Global> EntityTags => ...`
- 569 · [pub] `public EntityClass EntityClass {get}`
- 578 · [pub] `public virtual string LocalizedEntityName => ...`
- 580 · [pub] `public virtual EnumPositionUpdateMovementType positionUpdateMovementType {}`
- 589 · [pub] `public float width {}`
- 598 · [pub] `public float depth {}`
- 607 · [pub] `public float height {}`
- 616 · [pub] `public float radius {}`
- 625 · [pub] `public Entity AttachedMainEntity {get}`
**Методы**

- 637 · [pub] `public static bool CheckDistance(int entityID_A, int entityID_B)`
- 660 · [pub] `public static bool CheckDistance(Entity entityB, int entityID_A)`
- 665 · [pub] `public static bool CheckDistance(int entityID_A, Entity entityB)`
- 687 · [pub] `public static bool CheckDistance(Entity A, Vector3 B)`
- 696 · [pub] `public static bool CheckDistance(Vector3 A, Entity B)`
- 705 · [pub] `public static bool CheckDistance(Vector3 A, int entityID_B)`
- 723 · [pub] `public static bool CheckDistance(Vector3 A, Vector3 B)`
- 728 · [pub] `public static bool CheckDistance(Entity listenerEntity, Entity sourceEntity)`
- 733 · [prot] `public virtual void Awake()`
- 744 · [prot] `public virtual void Start()`
- 755 · [pub] `public virtual void OnXMLChanged()`
- 759 · [prot] `public void SetupBounds()`
- 789 · [prot] `public virtual void Update()`
- 834 · [prot] `public virtual void updateTransform()`
- 888 · [priv] `public void FixedUpdate()`
- 914 · [priv] `public void ApplyFixedUpdate()`
- 944 · [pub] `public virtual void OriginChanged(Vector3 _deltaPos)`
- 954 · [prot] `public virtual void AddCharacterController()`
- 1055 · [priv] `public void SetCCScale(float scale)`
- 1074 · [pub] `public virtual void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)`
- 1083 · [prot] `public virtual void InitCommon()`
- 1097 · [priv] `public void InitializeBagFromLootList()`
- 1120 · [priv] `public void InitEModel(EModelInstanceAssets _assets)`
- 1128 · [pub] `public virtual void PostInit()`
- 1138 · [priv] `public void PhysicsInit()`
- 1228 · [pub] `public void PhysicsSetRB(Rigidbody rb)`
- 1233 · [pub] `public void PhysicsPause()`
- 1241 · [pub] `public virtual void PhysicsResume(Vector3 pos, float rotY)`
- 1254 · [pub] `public virtual void PhysicsPush(Vector3 forceVec, Vector3 forceWorldPos, bool affectLocalPlayerController = false)`
- 1278 · [pub] `public void PhysicsSetHeight(float _height)`
- 1300 · [pub] `public virtual void PhysicsMasterBecome()`
- 1315 · [pub] `public NetPackageEntityPhysics PhysicsMasterSetupBroadcast()`
- 1326 · [pub] `public void PhysicsMasterSendToServer(Transform t)`
- 1341 · [pub] `public Vector3 PhysicsMasterGetFinalPosition()`
- 1350 · [pub] `public void PhysicsMasterSetTargetOrientation(Vector3 pos, Quaternion rot)`
- 1360 · [pub] `public void PhysicsMasterTargetFrameUpdate()`
- 1375 · [pub] `public void SetHeight(float _height)`
- 1381 · [pub] `public void SetMaxHeight(float _maxHeight)`
- 1398 · [pub] `public void SetScale(float scale)`
- 1441 · [prot] `public void ReplicateSpeeds()`
- 1466 · [prot] `public virtual void SetMovementState()`
- 1471 · [priv] `public void animateYaw()`
- 1493 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool IsSeekYaw()`
- 1499 · [pub] `public void SeekYawToPos(Vector3 _pos, float _yawSlowAt)`
- 1510 · [pub] `public float SeekYaw(float yaw, float _, float yawSlowAt)`
- 1565 · [pub] `public virtual void KillLootContainer()`
- 1570 · [pub] `public virtual void Kill(DamageResponse _dmResponse)`
- 1588 · [priv] `public void TickInWater()`
- 1608 · [pub] `public float CalcWaterLevel()`
- 1662 · [prot] `public virtual bool CalcIfSwimming()`
- 1668 · [pub] `public virtual void SwimChanged()`
- 1672 · [pub] `public virtual bool IsHeadUnderwater()`
- 1677 · [prot] `public virtual void OnHeadUnderwaterStateChanged(bool _bUnderwater)`
- 1686 · [pub] `public virtual void OnCollisionForward(Transform t, Collision collision, bool isStay)`
- 1690 · [pub] `public void OnControllerColliderHit(ControllerColliderHit hit)`
- 1706 · [priv] `public void ccEntityCollision(Vector3 _vel)`
- 1717 · [priv] `public void ccEntityCollisionStart(Vector3 _vel)`
- 1746 · [priv] `public void ccEntityCollisionResults()`
- 1798 · [priv] `public void aabbEntityCollision(Vector3 _vel)`
- 1878 · [prot] `public void CalcFixedUpdateTimeScaleConstants()`
- 1884 · [pub] `public float ScalePhysicsMulConstant(float tickMulDelta)`
- 1889 · [pub] `public float ScalePhysicsAddConstant(float tickAddDelta)`
- 1894 · [pub] `public float ConditionalScalePhysicsMulConstant(float tickMulDelta)`
- 1899 · [pub] `public float ConditionalScalePhysicsAddConstant(float tickAddDelta)`
- 1904 · [prot] `public virtual void entityCollision(Vector3 _motion)`
- 1947 · [pub] `public virtual void SetMotionMultiplier(float _motionMultiplier)`
- 1957 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public float GetDistance(Entity _other)`
- 1963 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public float GetDistanceSq(Entity _other)`
- 1969 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public float GetDistanceSq(Vector3 _pos)`
- 1975 · [pub] `public float GetSoundTravelTime(Vector3 _otherPos)`
- 1980 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool IsInWater()`
- 1986 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool IsSwimming()`
- 1992 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool IsInElevator()`
- 1998 · [pub] `public void SetInElevator(bool _b)`
- 2003 · [pub] `public virtual bool IsAirBorne()`
- 2012 · [pub] `public void SetAirBorne(bool _b)`
- 2017 · [pub] `public virtual float GetEyeHeight()`
- 2022 · [pub] `public virtual float GetHeight()`
- 2031 · [pub] `public virtual void Move(Vector3 _direction, bool _isDirAbsolute, float _velocity, float _maxVelocity)`
- 2055 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool IsAlive()`
- 2061 · [pub] `public bool WasAlive()`
- 2066 · [pub] `public virtual bool IsDead()`
- 2071 · [pub] `public bool WasDead()`
- 2076 · [pub] `public virtual void SetDead()`
- 2106 · [pub] `public virtual void SetAlive()`
- 2126 · [priv] `public void UpdateFall(float mY)`
- 2146 · [prot] `public virtual void fallHitGround(float _v, Vector3 _fallMotion)`
- 2151 · [pub] `public virtual void OnRagdoll(bool isActive)`
- 2160 · [pub] `public virtual bool CanDamageEntity(int _sourceEntityId)`
- 2165 · [pub] `public virtual int DamageEntity(DamageSource _damageSource, int _strength, bool _criticalHit, float impulseScale = 1f)`
- 2171 · [prot] `public void setBeenAttacked()`
- 2176 · [pub] `public virtual void FireAttackedEvents(DamageResponse dmResponse)`
- 2180 · [pub] `public virtual void ProcessDamageResponse(DamageResponse _dmResponse)`
- 2184 · [pub] `public Bounds getBoundingBox()`
- 2189 · [pub] `public virtual void OnDamagedByExplosion()`
- 2193 · [prot] `public virtual void OnPushEntity(Entity _entity)`
- 2221 · [pub] `public virtual void AddVelocity(Vector3 _vel)`
- 2227 · [pub] `public virtual Vector3 GetVelocityPerSecond()`
- 2240 · [pub] `public virtual Vector3 GetAngularVelocityPerSecond()`
- 2253 · [pub] `public virtual void SetVelocityPerSecond(Vector3 vel, Vector3 angularVel)`
- 2270 · [pub] `public virtual bool CanBePushed()`
- 2275 · [prot] `public virtual float GetPushBoundsVertical()`
- 2281 · [pub] `public virtual bool CanCollideWith(Entity _other)`
- 2286 · [pub] `public virtual void OnUpdatePosition(float _partialTicks)`
- 2346 · [pub] `public virtual void CheckPosition()`
- 2374 · [pub] `public virtual void OnUpdateEntity()`
- 2408 · [pub] `public virtual void OnAddedToWorld()`
- 2412 · [pub] `public virtual void OnEntityUnload()`
- 2455 · [priv] `public void OnDestroy()`
- 2461 · [prot] `public virtual void CleanupAssets()`
- 2467 · [pub] `public virtual float GetLightBrightness()`
- 2475 · [pub] `public Vector3i GetBlockPosition()`
- 2480 · [pub] `public virtual void InitLocation(Vector3 _pos, Vector3 _rot)`
- 2489 · [pub] `public Vector3 GetPosition()`
- 2494 · [pub] `public virtual void SetPosition(Vector3 _pos, bool _bUpdatePhysics = true)`
- 2524 · [pub] `public void SetRotationAndStopTurning(Vector3 _rot)`
- 2532 · [pub] `public virtual void SetRotation(Vector3 _rot)`
- 2538 · [pub] `public void SetPosAndRotFromNetwork(Vector3 _pos, Vector3 _rot, int _steps)`
- 2546 · [pub] `public void SetPosAndQRotFromNetwork(Vector3 _pos, Quaternion _rot, int _steps)`
- 2554 · [pub] `public void SetRotFromNetwork(Vector3 _rot, int _steps)`
- 2560 · [pub] `public void SetQRotFromNetwork(Quaternion _qrot, int _steps)`
- 2566 · [pub] `public float GetBrightness(float _t)`
- 2579 · [pub] `public virtual void VisiblityCheck(float _distanceSqr, bool _masterIsZooming)`
- 2583 · [pub] `public void SetIgnoredByAI(bool ignore)`
- 2588 · [pub] `public virtual bool IsIgnoredByAI()`
- 2593 · [pub] `public virtual Vector3 getHeadPosition()`
- 2602 · [pub] `public virtual Vector3 getNavObjectPosition()`
- 2611 · [pub] `public virtual Vector3 getBellyPosition()`
- 2620 · [pub] `public virtual Vector3 getHipPosition()`
- 2629 · [pub] `public virtual Vector3 getChestPosition()`
- 2638 · [pub] `public void SetVelocity(Vector3 _vel)`
- 2643 · [pub] `public virtual float GetWeight()`
- 2648 · [pub] `public virtual float GetPushFactor()`
- 2653 · [pub] `public virtual float GetSightDetectionScale()`
- 2658 · [pub] `public virtual bool IsSavedToNetwork()`
- 2663 · [pub] `public virtual bool IsSavedToFile()`
- 2672 · [pub] `public virtual void SetEntityName(string _name)`
- 2676 · [pub] `public virtual void CopyPropertiesFromEntityClass()`
- 2740 · [pub] `public virtual string GetLootList()`
- 2745 · [pub] `public virtual void MarkToUnload()`
- 2750 · [pub] `public virtual bool IsMarkedForUnload()`
- 2759 · [pub] `public virtual bool IsSpawned()`
- 2764 · [pub] `public void ResetLastTickPos(Vector3 _pos)`
- 2772 · [pub] `public void SetLastTickPos(Vector3 _pos)`
- 2781 · [prot] `public virtual bool isDetailedHeadBodyColliders()`
- 2787 · [pub] `public virtual Transform GetModelTransform()`
- 2792 · [pub] `public virtual Vector3 GetMapIconScale()`
- 2797 · [pub] `public virtual string GetMapIcon()`
- 2802 · [pub] `public virtual string GetCompassIcon()`
- 2811 · [pub] `public virtual string GetCompassUpIcon()`
- 2816 · [pub] `public virtual string GetCompassDownIcon()`
- 2821 · [pub] `public virtual string GetTrackerIcon()`
- 2826 · [pub] `public virtual bool HasUIIcon()`
- 2835 · [pub] `public virtual EnumMapObjectType GetMapObjectType()`
- 2840 · [pub] `public virtual bool IsMapIconBlinking()`
- 2845 · [pub] `public virtual bool IsDrawMapIcon()`
- 2850 · [pub] `public virtual Color GetMapIconColor()`
- 2855 · [pub] `public virtual bool CanMapIconBeSelected()`
- 2860 · [pub] `public virtual int GetLayerForMapIcon()`
- 2865 · [pub] `public virtual bool IsClientControlled()`
- 2874 · [pub] `public virtual bool IsDeadIfOutOfWorld()`
- 2879 · [pub] `public virtual bool CanCollideWithBlocks()`
- 2884 · [pub] `public void SetSpawnerSource(EnumSpawnerSource _spawnerSource)`
- 2889 · [pub] `public void SetSpawnerSource(EnumSpawnerSource _spawnerSource, long _chunkKey, int _biomeIdHash)`
- 2896 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public EnumSpawnerSource GetSpawnerSource()`
- 2902 · [pub] `public long GetSpawnerSourceChunkKey()`
- 2907 · [pub] `public int GetSpawnerSourceBiomeIdHash()`
- 2912 · [pub] `public float CalculateAudioOcclusion()`
- 2917 · [pub] `public virtual void PlayOneShot(string clipName, bool sound_in_head = false, bool serverSignalOnly = false, bool isUnique = false, AnimationEvent _animEvent = null, `
- 2944 · [priv] `public void addAnimatorAudioToMonitor(StopAnimatorAudioType _sat, Handle _handle)`
- 2954 · [pub] `public void StopAnimatorAudio(StopAnimatorAudioType _sat)`
- 2963 · [pub] `public void StopOneShot(string clipName)`
- 2968 · [pub] `public bool HasEnabledActivationCommands(EntityPlayerLocal _playerFocusing)`
- 2973 · [pub] `public EntityActivationCommand[] GetActivationCommands()`
- 2996 · [pub] `public bool UpdateActivationCommands(EntityPlayerLocal _playerFocusing)`
- 3039 · [prot] `public virtual void InitLocalActivationCommands(Action<EntityActivationCommand> _addCallback)`
- 3044 · [prot] `public virtual void ReorderActivationCommands(List<EntityActivationCommand> _commands)`
- 3049 · [prot] `public static void MoveActivationCommandAfter(List<EntityActivationCommand> _commands, string _commandToMove, string _afterCommand)`
- 3074 · [prot] `public static void MoveActivationCommandBefore(List<EntityActivationCommand> _commands, string _commandToMove, string _beforeCommand)`
- 3099 · [pub] `public virtual string GetActivationText()`
- 3104 · [pub] `public virtual bool AllowActivationCommand(ReadOnlySpan<char> _commandName, EntityPlayerLocal _playerFocusing)`
- 3109 · [pub] `public void ActivateEntityCommand(EntityActivationCommand _command, EntityPlayerLocal _playerFocusing)`
- 3134 · [prot] `public virtual void OnEntityActivated(EntityActivationCommand _command, EntityPlayerLocal _playerFocusing)`
- 3139 · [prot] `public bool CommandIs(ReadOnlySpan<char> _givenCommand, string _compareCommand)`
- 3145 · [pub] `public void Collect(int _playerId)`
- 3156 · [pub] `public virtual void OnCollectServer(int _playerId)`
- 3160 · [pub] `public virtual void OnCollectLocal(int _playerId)`
- 3164 · [pub] `public virtual WorldAddress GetAddress()`
- 3169 · [pub] `public virtual byte GetItemStackGridKey(ItemStackGrid _grid)`
- 3174 · [pub] `public virtual ItemStackGrid GetItemStackGrid(byte _key)`
- 3179 · [pub] `public virtual bool IsSharedLock(ushort _channel)`
- 3184 · [pub] `public virtual void OnLockRequestLocal(PooledBinaryWriter _bwLocalContext, ushort _channel)`
- 3188 · [pub] `public virtual bool OnLockRequestServer(int _lockingPlayerID, PooledBinaryReader _brLocalContext, ushort _channel)`
- 3216 · [pub] `public virtual void OnLockResponseServer(int _lockingPlayerID, PooledBinaryWriter _bwServerContext, ushort _channel)`
- 3224 · [pub] `public virtual bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)`
- 3250 · [pub] `public virtual void OnUnlockedServer(int _unlockingPlayerId, ushort _channel)`
- 3273 · [pub] `public void DropBagServer()`
- 3307 · [priv] `public void OnBagModified()`
- 3317 · [pub] `public void SetAttachMaxCount(int maxCount)`
- 3351 · [pub] `public int GetAttachMaxCount()`
- 3360 · [pub] `public int GetAttachFreeCount()`
- 3376 · [pub] `public Entity GetAttached(int slot)`
- 3385 · [pub] `public Entity GetFirstAttached()`
- 3401 · [pub] `public EntityPlayerLocal GetAttachedPlayerLocal()`
- 3417 · [pub] `public bool CanAttach(Entity _entity)`
- 3426 · [pub] `public int FindAttachSlot(Entity _entity)`
- 3441 · [pub] `public bool IsAttached(Entity _entity)`
- 3446 · [pub] `public bool IsDriven()`
- 3455 · [pub] `public virtual int AttachEntityToSelf(Entity _other, int slot)`
- 3487 · [prot] `public virtual void DetachEntity(Entity _other)`
- 3501 · [pub] `public virtual void StartAttachToEntity(Entity _other, int slot = -1)`
- 3515 · [pub] `public virtual int AttachToEntity(Entity _other, int slot = -1)`
- 3541 · [pub] `public void SendDetach()`
- 3554 · [pub] `public virtual void Detach()`
- 3587 · [pub] `public virtual void MoveByAttachedEntity(EntityPlayerLocal _player)`
- 3591 · [pub] `public virtual AttachedToEntitySlotExit FindValidExitPosition(List<AttachedToEntitySlotExit> candidatePositions)`
- 3654 · [priv] `public void SetPhysicsCollidersLayer(int layer)`
- 3664 · [prot] `public void DebugCapsuleCast()`
- 3669 · [pub] `public virtual AttachedToEntitySlotInfo GetAttachedToInfo(int _slotIdx)`
- 3674 · [pub] `public virtual bool CanUpdateEntity()`
- 3698 · [pub] `public virtual Transform GetThirdPersonCameraTransform()`
- 3703 · [pub] `public virtual void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 3714 · [pub] `public virtual void Read(byte _version, PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 3739 · [prot] `public virtual bool isEntityStatic()`
- 3745 · [pub] `public virtual void AddUIHarvestingItem(ItemStack _is, bool _bAddOnlyIfNotExisting = false)`
- 3749 · [pub] `public virtual bool IsQRotationUsed()`
- 3754 · [pub] `public bool HasAnyTags(FastTags<TagGroup.Global> tags)`
- 3759 · [pub] `public bool HasAllTags(FastTags<TagGroup.Global> tags)`
- 3764 · [pub] `public void SetTransformActive(string partName, bool active)`
- 3773 · [prot] `public virtual void HandleNavObject()`
- 3782 · [pub] `public void AddNavObject(string navObjectName, string overrideSprite, string overrideText)`
- 3794 · [pub] `public void RemoveNavObject(string navObjectName)`
- 3803 · [pub] `public string GetDebugName()`

### EntityAlive

`src/EntityAlive.cs:13-7707` · 7695 LOC · class · база: Entity · домен ENTITIES

Живая сущность: здоровье/статы, баффы, инвентарь, ИИ-цели, урон/смерть (DamageEntity, Kill, dropItemOnDeath → мешок с лутом), Progression, EffectManager-вызовы

**Конструкторы**

- 7703 · [prot] `public EntityAlive()`
**Поля**

- 375 · [priv] `[NonSerialized] public const float cTraderTeleportCheckTime = 0.1f`
- 379 · [priv] `[NonSerialized] public const float cDamageImmunityOnRespawnSeconds = 1f`
- 383 · [pub] `public static readonly FastTags<TagGroup.Global> DistractionResistanceWithTargetTags = FastTags<TagGroup.Global>.GetTag("with_target")`
- 385 · [pub] `public static readonly FastTags<TagGroup.Global> CoverWorthTags = FastTags<TagGroup.Global>.GetTag("coverWorthy")`
- 387 · [pub] `public static readonly int FeralTagBit = FastTags<TagGroup.Global>.GetBit("feral")`
- 389 · [pub] `public static readonly int FallingBuffTagBit = FastTags<TagGroup.Global>.GetBit("buffPlayerFallingDamage")`
- 391 · [pub] `public static readonly FastTags<TagGroup.Global> StanceTagCrouching = FastTags<TagGroup.Global>.GetTag("crouching")`
- 393 · [pub] `public static readonly FastTags<TagGroup.Global> StanceTagStanding = FastTags<TagGroup.Global>.GetTag("standing")`
- 395 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagIdle = FastTags<TagGroup.Global>.GetTag("idle")`
- 397 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagWalking = FastTags<TagGroup.Global>.GetTag("walking")`
- 399 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagRunning = FastTags<TagGroup.Global>.GetTag("running")`
- 401 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagFloating = FastTags<TagGroup.Global>.GetTag("floating")`
- 403 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagSwimming = FastTags<TagGroup.Global>.GetTag("swimming")`
- 405 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagSwimmingRun = FastTags<TagGroup.Global>.GetTag("swimmingRun")`
- 407 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagJumping = FastTags<TagGroup.Global>.GetTag("jumping")`
- 409 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagFalling = FastTags<TagGroup.Global>.GetTag("falling")`
- 411 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagClimbing = FastTags<TagGroup.Global>.GetTag("climbing")`
- 413 · [pub] `public static readonly FastTags<TagGroup.Global> MovementTagDriving = FastTags<TagGroup.Global>.GetTag("driving")`
- 415 · [priv] `[NonSerialized] public static readonly float[] moveSpeedRandomness = new float[6] { 0.2f, 1f, 1.1f, 1.2f, 1.35f, 1.5f }`
- 419 · [pub] `public const float CLIMB_LADDER_SPEED = 1234f`
- 421 · [pub] `public static ulong HitDelay = 11000uL`
- 423 · [pub] `public static float HitSoundDistance = 10f`
- 425 · [pub] `public MinEventParams MinEventContext = new MinEventParams()`
- 431 · [pub] `public bool IsSleeper`
- 433 · [pub] `public bool IsSleeping`
- 435 · [pub] `public bool IsSleeperPassive`
- 437 · [pub] `public bool SleeperSupressLivingSounds`
- 439 · [pub] `public Vector3 SleeperSpawnPosition`
- 441 · [pub] `public Vector3 SleeperSpawnLookDir`
- 443 · [prot] `[NonSerialized] public float accumulatedDamageResisted`
- 451 · [pub] `public int lastSleeperPose`
- 457 · [prot] `[NonSerialized] public float sleeperSightRange`
- 477 · [pub] `public float sleeperNoiseToSense`
- 479 · [pub] `public float sleeperNoiseToWake`
- 501 · [priv] `[NonSerialized] public const int kSnoreGroanMinCD = 20`
- 505 · [pub] `public EntityPlayer noisePlayer`
- 507 · [pub] `public float noisePlayerDistance`
- 509 · [pub] `public float noisePlayerVolume`
- 511 · [pub] `public EntityPlayer attractPlayer`
- 513 · [pub] `public float attractPlayerDistance`
- 515 · [pub] `public int attractPlayerTimeoutTicks`
- 517 · [pub] `public EntityPlayer smellPlayer`
- 519 · [pub] `public float smellPlayerDistance`
- 521 · [pub] `public int smellPlayerTimeoutTicks`
- 523 · [pub] `public EntityItem pendingDistraction`
- 525 · [pub] `public float pendingDistractionDistanceSq`
- 527 · [pub] `public EntityItem distraction`
- 529 · [pub] `public float distractionResistance`
- 531 · [pub] `public float distractionResistanceWithTarget`
- 533 · [priv] `[NonSerialized] public const float cSwimGravityPer = 0.025f`
- 537 · [priv] `[NonSerialized] public const float cSwimDragY = 0.91f`
- 541 · [priv] `[NonSerialized] public const float cSwimDrag = 0.91f`
- 545 · [priv] `[NonSerialized] public const float cSwimAnimDelay = 6f`
- 549 · [prot] `[NonSerialized] public int jumpTicks`
- 553 · [prot] `[NonSerialized] public JumpState jumpState`
- 557 · [prot] `[NonSerialized] public int jumpStateTicks`
- 561 · [prot] `[NonSerialized] public float jumpDistance`
- 565 · [prot] `[NonSerialized] public float jumpHeightDiff`
- 569 · [prot] `[NonSerialized] public float jumpSwimDurationTicks`
- 573 · [prot] `[NonSerialized] public Vector3 jumpSwimMotion`
- 577 · [pub] `public float jumpDelay`
- 579 · [pub] `public float jumpMaxDistance`
- 593 · [pub] `public int hasBeenAttackedTime`
- 595 · [pub] `public float painHitsFelt`
- 597 · [pub] `public float painResistPercent`
- 599 · [prot] `[NonSerialized] public int attackingTime`
- 619 · [prot] `[NonSerialized] public bool alertEnabled = true`
- 627 · [priv] `[NonSerialized] public static string notAlertedId = "_notAlerted"`
- 651 · [prot] `[NonSerialized] public bool hasAI`
- 655 · [pub] `public EAIManager aiManager`
- 657 · [pub] `public List<string> AIPackages`
- 663 · [pub] `public EntityPlayer aiClosestPlayer`
- 665 · [pub] `public float aiClosestPlayerDistSq`
- 667 · [pub] `public float aiActiveScale`
- 673 · [pub] `public bool IsBloodMoon`
- 675 · [pub] `public bool IsFeral`
- 677 · [pub] `public bool IsBreakingDoors`
- 687 · [pub] `public Vector3 ChaseReturnLocation`
- 689 · [pub] `public bool IsScoutZombie`
- 695 · [pub] `public EntityMoveHelper moveHelper`
- 697 · [pub] `public PathNavigate navigator`
- 699 · [pub] `public bool bCanClimbLadders`
- 701 · [pub] `public bool bCanClimbVertical`
- 707 · [prot] `[NonSerialized] public EntityAlive attackTarget`
- 715 · [pub] `public EntityAlive attackTargetClient`
- 737 · [prot] `[NonSerialized] public float landMovementFactor = 0.1f`
- 741 · [prot] `[NonSerialized] public float jumpMotionYValue = 0.419f`
- 757 · [pub] `public Inventory inventory`
- 759 · [pub] `public Equipment equipment`
- 761 · [pub] `public ChallengeJournal challengeJournal`
- 763 · [pub] `public int ExperienceValue`
- 765 · [pub] `public int deathUpdateTime`
- 767 · [prot] `[NonSerialized] public EntityAlive entityThatKilledMe`
- 771 · [pub] `public bool bPlayerStatsChanged`
- 773 · [pub] `public bool bEntityAliveFlagsChanged`
- 775 · [pub] `public bool bPlayerTwitchChanged`
- 777 · [pub] `public bool bPlayerEquipmentChanged`
- 779 · [prot] `[NonSerialized] public Dictionary<EnumDamageSource, ulong> damageSourceTimeouts = new EnumDictionary<EnumDamageSource, ulong>()`
- 783 · [prot] `[NonSerialized] public int traderTeleportStreak = 1`
- 787 · [prot] `[NonSerialized] public bool bJetpackWearing`
- 791 · [prot] `[NonSerialized] public bool bJetpackActive`
- 803 · [prot] `[NonSerialized] public bool bMovementRunning`
- 807 · [prot] `[NonSerialized] public bool bCrouching`
- 811 · [prot] `[NonSerialized] public bool bJumping`
- 819 · [prot] `[NonSerialized] public int died`
- 823 · [prot] `[NonSerialized] public int score`
- 827 · [prot] `[NonSerialized] public int killedZombies`
- 831 · [prot] `[NonSerialized] public int killedPlayers`
- 835 · [prot] `[NonSerialized] public int teamNumber`
- 839 · [prot] `[NonSerialized] public string entityName = string.Empty`
- 843 · [pub] `public string DebugNameInfo = string.Empty`
- 845 · [prot] `[NonSerialized] public int damageLocationBits`
- 849 · [prot] `[NonSerialized] public bool bSpawned`
- 853 · [pub] `public bool bReplicatedAlertFlag`
- 855 · [pub] `public int vehiclePoseMode = -1`
- 857 · [pub] `public byte factionId`
- 859 · [pub] `public byte factionRank`
- 869 · [pub] `public DamageResponse RecordedDamage`
- 871 · [pub] `public float moveSpeed`
- 873 · [pub] `public float moveSpeedNight`
- 875 · [pub] `public float moveSpeedAggro`
- 877 · [pub] `public float moveSpeedAggroMax`
- 879 · [pub] `public float moveSpeedPanic`
- 881 · [pub] `public float moveSpeedPanicMax`
- 883 · [pub] `public float swimSpeed`
- 885 · [pub] `public Vector2 swimStrokeRate`
- 967 · [prot] `[NonSerialized] public string soundDrownDeath`
- 971 · [prot] `[NonSerialized] public string soundWaterSurface`
- 983 · [priv] `[NonSerialized] public const float cSoundRandomMaxDist = 20f`
- 995 · [pub] `public int classMaxHealth`
- 997 · [pub] `public int classMaxStamina`
- 999 · [pub] `public int classMaxFood`
- 1001 · [pub] `public int classMaxWater`
- 1015 · [pub] `public float sightRangeBase`
- 1017 · [prot] `[NonSerialized] public float sightRange`
- 1021 · [pub] `public float senseScale`
- 1023 · [pub] `public int timeStayAfterDeath`
- 1049 · [prot] `[NonSerialized] public EntityBedrollPositionList spawnPoints`
- 1053 · [prot] `[NonSerialized] public List<Vector3i> droppedBackpackPositions`
- 1057 · [prot] `[NonSerialized] public float speedModifier = 1f`
- 1061 · [prot] `[NonSerialized] public Vector3 accumulatedRootMotion`
- 1065 · [pub] `public Vector3 moveDirection`
- 1071 · [pub] `public Vector3 lookAtPosition`
- 1077 · [pub] `public BlockValue blockValueStandingOn`
- 1083 · [pub] `public BiomeDefinition biomeStandingOn`
- 1085 · [pub] `public bool IsMale`
- 1087 · [pub] `public int crouchType`
- 1089 · [pub] `public float crouchBendPer`
- 1091 · [pub] `public float crouchBendPerTarget`
- 1093 · [pub] `public const int cWalkTypeSwim = -1`
- 1095 · [pub] `public const int cWalkTypeFat = 1`
- 1097 · [pub] `public const int cWalkTypeCripple = 5`
- 1099 · [pub] `public const int cWalkTypeCrouch = 8`
- 1101 · [pub] `public const int cWalkTypeBandit = 15`
- 1103 · [pub] `public const int cWalkTypeCrawlFirst = 20`
- 1105 · [pub] `public const int cWalkTypeCrawler = 21`
- 1107 · [pub] `public const int cWalkTypeSpider = 22`
- 1109 · [prot] `[NonSerialized] public int walkType`
- 1113 · [prot] `[NonSerialized] public int walkTypeBeforeCrouch`
- 1121 · [pub] `public int pingToServer`
- 1123 · [prot] `[NonSerialized] public List<ItemStack> itemsOnEnterGame = new List<ItemStack>()`
- 1127 · [pub] `public Utils.EnumHitDirection lastHitDirection = Utils.EnumHitDirection.None`
- 1129 · [pub] `public Vector3 lastHitImpactDir = Vector3.zero`
- 1131 · [pub] `public Vector3 lastHitEntityFwd = Vector3.zero`
- 1133 · [pub] `public bool lastHitRanged`
- 1135 · [pub] `public float lastHitForce`
- 1137 · [pub] `public DamageResponse lastDamageResponse`
- 1139 · [pub] `public bool canDisintegrate`
- 1141 · [pub] `public bool isDisintegrated`
- 1143 · [pub] `public float CreationTimeSinceLevelLoad`
- 1145 · [prot] `[NonSerialized] public EntityStats entityStats`
- 1149 · [prot] `[NonSerialized] public EntityStats startOfFrameStats`
- 1173 · [pub] `public BodyDamage bodyDamage`
- 1179 · [pub] `public float OverrideSize = 1f`
- 1181 · [pub] `public float OverrideHeadSize = 1f`
- 1183 · [pub] `public float OverrideHeadDismemberScaleTime = 1.5f`
- 1185 · [pub] `public float OverridePitch`
- 1187 · [pub] `public static HeadShotOnlyModes HeadshotMode = HeadShotOnlyModes.None`
- 1189 · [pub] `public static CelebrateModes CelebrateMode = CelebrateModes.Disabled`
- 1211 · [pub] `public EntityBuffs Buffs`
- 1213 · [pub] `public Progression Progression`
- 1215 · [pub] `public FastTags<TagGroup.Global> CurrentStanceTag = StanceTagStanding`
- 1217 · [pub] `public FastTags<TagGroup.Global> CurrentMovementTag = FastTags<TagGroup.Global>.none`
- 1219 · [pub] `public float renderFadeMax = 1f`
- 1229 · [pub] `public float StressAmount`
- 1267 · [pub] `public bool CrouchingLocked`
- 1273 · [priv] `[NonSerialized] public static readonly List<WeightBehavior> weightBehaviorTemp = new List<WeightBehavior>()`
- 1277 · [pub] `public static bool ShowDebugDisplayHit = false`
- 1279 · [pub] `public static float DebugDisplayHitSize = 0.005f`
- 1281 · [pub] `public static float DebugDisplayHitTime = 10f`
- 1283 · [priv] `[NonSerialized] public static FastTags<TagGroup.Global> noheadTag = FastTags<TagGroup.Global>.Parse("noHead")`
- 1291 · [prot] `[NonSerialized] public bool bBeenWounded`
- 1295 · [prot] `[NonSerialized] public int woundedStrength`
- 1299 · [prot] `[NonSerialized] public DamageSource woundedDamageSource`
- 1323 · [pub] `public const string cParticlePrefix = "Ptl_"`
- 1333 · [pub] `public List<OwnedEntityData> ownedEntities = new List<OwnedEntityData>()`
**Свойства**

- 1339 · [pub] `public bool IsEquipping {get; set}`
- 1358 · [pub] `public bool HasAI => ...`
- 1360 · [priv] `[field: NonSerialized] public Hand Hand {get}`
- 1369 · [priv] `[field: NonSerialized] public Transform InactiveItemTransform {get}`
- 1378 · [pub] `public static bool IsHeadshotOnly => ...`
- 1380 · [pub] `public static bool IsHeadshotFinisher => ...`
- 1382 · [pub] `public static bool IsCelebrate => ...`
- 1384 · [pub] `public static bool IsCelebrateHeadshot => ...`
- 1386 · [pub] `public bool IsDancing {get; set}`
- 1409 · [pub] `public bool sleepingOrWakingUp => ...`
- 1411 · [pub] `public EntityStats Stats {}`
- 1420 · [pub] `public EntityStats StartOfFrameStats {}`
- 1429 · [pub] `public virtual bool JetpackActive {get; set}`
- 1445 · [pub] `public virtual bool JetpackWearing {get; set}`
- 1461 · [pub] `public virtual bool ParachuteWearing {get; set}`
- 1477 · [pub] `public virtual bool AimingGun {get; set}`
- 1510 · [pub] `public virtual bool MovementRunning {get; set}`
- 1525 · [pub] `public virtual bool Crouching {get; set}`
- 1547 · [pub] `public bool IsCrouching {get}`
- 1559 · [pub] `public virtual bool Jumping {get; set}`
- 1591 · [pub] `public bool Climbing {get; set}`
- 1616 · [pub] `public virtual bool RightArmAnimationAttack {get; set}`
- 1635 · [pub] `public virtual bool RightArmAnimationUse {get; set}`
- 1654 · [pub] `public virtual bool SpecialAttack {get; set}`
- 1674 · [pub] `public virtual bool SpecialAttack2 {get; set}`
- 1694 · [pub] `public virtual bool Raging {get; set}`
- 1713 · [pub] `public virtual bool Electrocuted {get; set}`
- 1737 · [pub] `public virtual bool HarvestingAnimation {get; set}`
- 1753 · [pub] `public bool IsEating {get; set}`
- 1781 · [pub] `public virtual int Died {get; set}`
- 1797 · [pub] `public virtual int Score {get; set}`
- 1813 · [pub] `public virtual int KilledZombies {get; set}`
- 1829 · [pub] `public virtual int KilledPlayers {get; set}`
- 1845 · [pub] `public virtual int TeamNumber {get; set}`
- 1865 · [pub] `public virtual string EntityName => ...`
- 1867 · [pub] `public virtual int DeathHealth {get; set}`
- 1883 · [pub] `public virtual bool Spawned {get; set}`
- 1900 · [pub] `public bool IsBreakingBlocks {get; set}`
- 1916 · [pub] `public virtual EntityBedrollPositionList SpawnPoints => ...`
- 1918 · [pub] `public virtual int Health {get; set}`
- 1930 · [pub] `public virtual float Stamina {get; set}`
- 1942 · [pub] `public virtual float Water {get; set}`
- 1954 · [pub] `public virtual bool IsValidAimAssistSlowdownTarget => ...`
- 1956 · [pub] `public virtual bool IsValidAimAssistSnapTarget => ...`
- 1958 · [pub] `public virtual EModelBase.HeadStates CurrentHeadState {get; set}`
- 1975 · [pub] `public virtual float MaxVelocity => ...`
- 1977 · [pub] `public virtual bool IsImmuneToLegDamage {get}`
- 1994 · [pub] `public bool HasInvestigatePosition => ...`
- 1996 · [pub] `public Vector3 InvestigatePosition => ...`
- 1998 · [pub] `public virtual bool IsAlert {get}`
- 2010 · [pub] `public virtual bool IsRunning {get}`
**Методы**

- 2022 · [pub] `public void BeginDynamicRagdoll(DynamicRagdollFlags flags, FloatRange stunTime)`
- 2029 · [pub] `public void ActivateDynamicRagdoll()`
- 2052 · [prot] `public override void Awake()`
- 2084 · [pub] `public override void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)`
- 2092 · [priv] `public void InitPostCommon()`
- 2132 · [pub] `public override void PostInit()`
- 2147 · [priv] `public void ApplySpawnState()`
- 2157 · [pub] `public virtual void InitInventory()`
- 2165 · [prot] `public virtual void switchModelView(EnumEntityModelView modelView)`
- 2172 · [pub] `public virtual void ReassignEquipmentTransforms()`
- 2187 · [pub] `public override void CopyPropertiesFromEntityClass()`
- 2500 · [pub] `public void SetInventorySlots(string _handItemName)`
- 2533 · [pub] `public static int GetSpawnWalkType(EntityClass _entityClass)`
- 2540 · [pub] `public override void VisiblityCheck(float _distanceSqr, bool _isZoom)`
- 2559 · [pub] `public virtual void SetSleeper()`
- 2565 · [pub] `public void SetSleeperSight(float angle, float range)`
- 2579 · [pub] `public void SetSleeperHearing(float percent)`
- 2590 · [pub] `public int GetSleeperDisturbedLevel(float dist, float lightLevel)`
- 2609 · [pub] `public void GetSleeperDebugScale(float dist, out float wake, out float groan)`
- 2616 · [pub] `public void TriggerSleeperPose(int _pose, bool _returningToSleep = false)`
- 2641 · [pub] `public void ResumeSleeperPose()`
- 2646 · [pub] `public void ConditionalTriggerSleeperWakeUp()`
- 2665 · [pub] `public void SetSleeperActive()`
- 2677 · [prot] `public virtual void InitStats()`
- 2684 · [pub] `public void SetStats(EntityStats _stats)`
- 2689 · [prot] `public virtual ItemValue GetHandItem()`
- 2695 · [pub] `public List<ItemValue> GetActivatableItemPool()`
- 2702 · [pub] `public void CollectActivatableItems(List<ItemValue> _pool)`
- 2718 · [priv] `public static void GetActivatableItems(ItemValue _item, List<ItemValue> _itemPool)`
- 2748 · [pub] `public override void OnUpdatePosition(float _partialTicks)`
- 2770 · [pub] `public void Snore()`
- 2784 · [pub] `public void Groan()`
- 2807 · [pub] `public override void OnUpdateEntity()`
- 2971 · [pub] `public override void KillLootContainer()`
- 2980 · [pub] `public override void Kill(DamageResponse _dmResponse)`
- 3004 · [pub] `public override void SetDead()`
- 3010 · [pub] `public void NotifySleeperDeath()`
- 3018 · [pub] `public void ClearEntityThatKilledMe()`
- 3023 · [prot] `public virtual void ClientKill(DamageResponse _dmResponse)`
- 3074 · [prot] `public virtual void HandleClientDeath(Vector3i attackPos)`
- 3079 · [priv] `public void AwardKillXPServer(DamageSource _source, EntityAlive _killingEntity)`
- 3101 · [priv] `public void PartyShareKillServer(DamageSource _source, EntityAlive _killingEntity)`
- 3126 · [prot] `public virtual void OnEntityTargeted(EntityAlive target)`
- 3131 · [pub] `public void ForceHoldingWeaponUpdate()`
- 3146 · [pub] `public virtual void SetHoldingItemTransform(Transform _transform)`
- 3152 · [pub] `public virtual void OnHoldingItemChanged()`
- 3156 · [pub] `public virtual void OnAvatarRebuilt()`
- 3172 · [pub] `public override void OnXMLChanged()`
- 3178 · [prot] `public virtual void UpdateCameraFOV(bool _bLerpPosition)`
- 3183 · [pub] `public virtual int GetCameraFOV()`
- 3188 · [pub] `public virtual float GetWetnessRate()`
- 3193 · [pub] `public float GetAmountEnclosed()`
- 3212 · [prot] `public override void OnHeadUnderwaterStateChanged(bool _bUnderwater)`
- 3226 · [pub] `public virtual Vector3 GetChestTransformPosition()`
- 3235 · [pub] `public virtual bool CanNavigatePath()`
- 3244 · [pub] `public AvatarController.ActionState GetAnimActionState()`
- 3253 · [pub] `public virtual void StartAnimAction(int _animType)`
- 3275 · [pub] `public virtual void ContinueAnimAction(int _animType)`
- 3284 · [pub] `public virtual void StartHarvestingAnim(float _length, bool _weaponFireTrigger)`
- 3292 · [pub] `public virtual void SetVehicleAnimation(int _animHash, int _pose)`
- 3305 · [pub] `public virtual int GetVehicleAnimation()`
- 3314 · [pub] `public override void SetEntityName(string _name)`
- 3324 · [pub] `public override bool IsSpawned()`
- 3329 · [pub] `public virtual void RemoveIKTargets()`
- 3334 · [pub] `public virtual void SetIKTargets(List<IKController.Target> targets)`
- 3343 · [pub] `public virtual List<Vector3i> GetDroppedBackpackPositions()`
- 3348 · [pub] `public virtual Vector3i GetLastDroppedBackpackPosition()`
- 3362 · [pub] `public virtual bool EqualsDroppedBackpackPositions(Vector3i position)`
- 3377 · [pub] `public virtual void SetDroppedBackpackPositions(List<Vector3i> positions)`
- 3386 · [pub] `public virtual void ClearDroppedBackpackPositions()`
- 3391 · [pub] `public virtual int GetMaxHealth()`
- 3396 · [pub] `public virtual int GetMaxStamina()`
- 3401 · [pub] `public virtual int GetMaxWater()`
- 3406 · [pub] `public virtual float GetStaminaMultiplier()`
- 3411 · [prot] `public override void SetMovementState()`
- 3433 · [pub] `public virtual void OnUpdateLive()`
- 3577 · [prot] `public void checkForTeleportOutOfTraderArea()`
- 3647 · [prot] `public virtual void StartJump()`
- 3669 · [pub] `public virtual void SetJumpDistance(float _distance, float _heightDiff)`
- 3675 · [pub] `public virtual void SetSwimValues(float _durationTicks, Vector3 _motion)`
- 3681 · [prot] `public virtual void UpdateJump()`
- 3735 · [prot] `public virtual void StartJumpSwimMotion()`
- 3762 · [prot] `public void FaceJumpTo()`
- 3770 · [prot] `public virtual void StartJumpMotion()`
- 3780 · [priv] `public void JumpMove()`
- 3803 · [prot] `public virtual void EndJump()`
- 3814 · [prot] `public override bool CalcIfSwimming()`
- 3821 · [pub] `public override void SwimChanged()`
- 3829 · [prot] `public override void Update()`
- 3878 · [priv] `public void LateUpdate()`
- 3884 · [pub] `public virtual void OnDeathUpdate()`
- 3902 · [pub] `public void NotifyRootMotion(Animator animator)`
- 3907 · [prot] `public void DefaultMoveEntity(Vector3 _direction, bool _isDirAbsolute)`
- 4007 · [pub] `public virtual void MoveEntityHeaded(Vector3 _direction, bool _isDirAbsolute)`
- 4100 · [pub] `public virtual void MoveEntityHeadedFlying(Vector3 _direction, bool _isDirAbsolute)`
- 4119 · [pub] `public float GetPassiveEffectSpeedModifier()`
- 4136 · [pub] `public virtual bool CalcStrafeYawOffset(float _moveX, float _moveZ, ref float _desiredyaw, ref float _yawOffset)`
- 4141 · [pub] `public void SetMoveForward(float _moveForward)`
- 4158 · [pub] `public void SetMoveForwardWithModifiers(float _speedModifier, float _speedScale, float _strafeAngle, bool _climb)`
- 4177 · [pub] `public void AddMotion(float dir, float speed)`
- 4184 · [pub] `public void MakeMotionMoveToward(float x, float z, float minMotion, float maxMotion)`
- 4209 · [pub] `public bool IsInFrontOfMe(Vector3 _position)`
- 4223 · [pub] `public bool IsInViewCone(Vector3 _position)`
- 4248 · [pub] `public void DrawViewCone()`
- 4272 · [pub] `public bool CanSee(Vector3 _pos)`
- 4298 · [pub] `public bool CanEntityBeSeen(Entity _other, bool checkViewCone = true)`
- 4356 · [pub] `public virtual float GetSeeDistance()`
- 4374 · [pub] `public bool CanSeeStealth(float dist, float lightLevel)`
- 4385 · [pub] `public float GetSeeStealthDebugScale(float dist)`
- 4391 · [pub] `public override void SetAlive()`
- 4411 · [pub] `public float YawForTarget(Entity _otherEntity)`
- 4416 · [pub] `public float YawForTarget(Vector3 target)`
- 4422 · [pub] `public void RotateTo(Entity _otherEntity, float _dYaw, float _dPitch)`
- 4443 · [pub] `public void RotateTo(float _x, float _y, float _z, float _dYaw, float _dPitch)`
- 4457 · [pub] `public static float UpdateRotation(float _curRotation, float _intendedRotation, float _maxIncr)`
- 4478 · [pub] `public override float GetEyeHeight()`
- 4495 · [pub] `public virtual float GetSpeedModifier()`
- 4500 · [prot] `public override void fallHitGround(float _distance, Vector3 _fallMotion)`
- 4523 · [pub] `public bool NotifyDestroyedBlock(ItemActionAttack.AttackHitInfo attackHitInfo)`
- 4573 · [prot] `public virtual bool ExecuteDestroyBlockBehavior(DestroyBlockBehavior behavior, ItemActionAttack.AttackHitInfo attackHitInfo)`
- 4579 · [priv] `public bool ChooseFallBehavior(float _distance, Vector3 _fallMotion)`
- 4621 · [prot] `public virtual bool ExecuteFallBehavior(FallBehavior behavior, float _distance, Vector3 _fallMotion)`
- 4627 · [pub] `public virtual void PlayHitGroundSound(float impactSpeed = 1f)`
- 4644 · [pub] `public virtual bool FriendlyFireCheck(EntityAlive other)`
- 4649 · [pub] `public virtual bool HasImmunity(BuffClass _buffClass)`
- 4654 · [pub] `public int CalculateBlockDamage(BlockDamage block, int defaultBlockDamage, out bool bypassMaxDamage)`
- 4665 · [pub] `public override int DamageEntity(DamageSource _damageSource, int _strength, bool _criticalHit, float _impulseScale = 1f)`
- 4736 · [pub] `public virtual void SetDamagedTarget(EntityAlive _attackTarget)`
- 4741 · [pub] `public virtual void ClearDamagedTarget()`
- 4746 · [pub] `public EntityAlive GetDamagedTarget()`
- 4751 · [pub] `public override bool IsDead()`
- 4760 · [pub] `public override bool OnLockRequestServer(int _lockingPlayerID, PooledBinaryReader _brLocalContext, ushort _channel)`
- 4769 · [pub] `public override bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)`
- 4778 · [prot] `public virtual DamageResponse damageEntityLocal(DamageSource _damageSource, int _strength, bool _criticalHit, float impulseScale)`
- 4952 · [pub] `public override void FireAttackedEvents(DamageResponse _dmResponse)`
- 4975 · [pub] `public override void ProcessDamageResponse(DamageResponse _dmResponse)`
- 5001 · [pub] `public virtual void ProcessDamageResponseLocal(DamageResponse _dmResponse)`
- 5293 · [pub] `public string GetArmorImpactSound(EquipmentSlots _slot, bool _grazingHit, bool _includeCosmetic = true)`
- 5315 · [pub] `public string GetArmorMaterial(EquipmentSlots _slot, bool _includeCosmetic = true)`
- 5337 · [pub] `public EntityAlive GetRevengeTarget()`
- 5342 · [pub] `public void SetRevengeTarget(EntityAlive _other)`
- 5348 · [pub] `public void SetRevengeTimer(int ticks)`
- 5353 · [pub] `public override bool CanBePushed()`
- 5358 · [pub] `public override bool CanCollideWith(Entity _other)`
- 5367 · [pub] `public override bool CanCollideWithBlocks()`
- 5376 · [pub] `public void DoRagdoll(in DamageResponse _dmResponse)`
- 5381 · [pub] `public void DoRagdoll(in DamageResponse _dmResponse, EModelBase.RagdollMode _mode)`
- 5386 · [pub] `public void AddScore(int _diedMySelfTimes, int _zombieKills, int _playerKills, int _otherTeamnumber, int _conditions)`
- 5417 · [pub] `public virtual void AwardKill(EntityAlive killer)`
- 5447 · [pub] `public virtual void OnEntityDeath()`
- 5490 · [pub] `public void Disintegrate()`
- 5496 · [pub] `public virtual void PlayGiveUpSound()`
- 5504 · [pub] `public virtual Vector3 GetCameraLook(float _t)`
- 5509 · [pub] `public Vector3 GetForwardVector()`
- 5518 · [pub] `public Vector2 GetForwardVector2()`
- 5524 · [pub] `public virtual Vector3 GetLookVector()`
- 5533 · [pub] `public virtual Vector3 GetLookVector(Vector3 _altLookVector)`
- 5538 · [prot] `public int GetSoundRandomTicks()`
- 5544 · [prot] `public int GetSoundAlertTicks()`
- 5550 · [prot] `public string GetSoundRandom()`
- 5556 · [prot] `public virtual string GetSoundJump()`
- 5562 · [prot] `public virtual string GetSoundHurt(DamageSource _damageSource, int _damageStrength)`
- 5568 · [prot] `public string GetSoundHurtSmall()`
- 5574 · [prot] `public string GetSoundHurt()`
- 5580 · [prot] `public string GetSoundDistressed()`
- 5586 · [prot] `public string GetSoundDrownPain()`
- 5592 · [prot] `public virtual string GetSoundDeath(DamageSource _damageSource)`
- 5598 · [prot] `public virtual string GetSoundAttack()`
- 5604 · [pub] `public virtual string GetSoundAlert()`
- 5609 · [prot] `public virtual string GetSoundStamina()`
- 5615 · [pub] `public virtual string GetSoundSense()`
- 5620 · [pub] `public virtual Ray GetLookRay()`
- 5625 · [pub] `public virtual Ray GetMeleeRay()`
- 5630 · [prot] `public virtual void dropItemOnDeath()`
- 5658 · [pub] `public virtual Vector3 GetDropPosition()`
- 5667 · [pub] `public virtual void OnFired()`
- 5675 · [pub] `public virtual void OnReloadStart()`
- 5683 · [pub] `public virtual void OnReloadEnd()`
- 5687 · [pub] `public virtual bool WillForceToFollow(EntityAlive _other)`
- 5692 · [pub] `public void AddHealth(int _v)`
- 5700 · [pub] `public void AddStamina(float _v)`
- 5708 · [pub] `public void AddWater(float _v)`
- 5713 · [pub] `public int GetTicksNoPlayerAdjacent()`
- 5718 · [pub] `public bool CanSee(EntityAlive _other)`
- 5723 · [pub] `public void SetCanSee(EntityAlive _other)`
- 5728 · [prot] `public virtual void updateTasks()`
- 5782 · [pub] `public PathNavigate getNavigator()`
- 5787 · [pub] `public void FindPath(Vector3 targetPos, float moveSpeed, bool canBreak, EAIBase behavior)`
- 5804 · [pub] `public bool isWithinHomeDistanceCurrentPosition()`
- 5809 · [pub] `public bool isWithinHomeDistance(int _x, int _y, int _z)`
- 5818 · [pub] `public void setHomeArea(Vector3i _pos, int _maxDistance)`
- 5824 · [pub] `public ChunkCoordinates getHomePosition()`
- 5829 · [pub] `public int getMaximumHomeDistance()`
- 5834 · [pub] `public void detachHome()`
- 5839 · [pub] `public bool hasHome()`
- 5844 · [prot] `public virtual bool canDespawn()`
- 5854 · [pub] `public void ResetDespawnTime()`
- 5860 · [pub] `public void CheckDespawn()`
- 5960 · [priv] `public void Despawn()`
- 5967 · [pub] `public void ForceDespawn()`
- 5972 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public EntityAlive GetAttackTarget()`
- 5978 · [pub] `public virtual Vector3 GetAttackTargetHitPosition()`
- 5983 · [pub] `public EntityAlive GetAttackTargetLocal()`
- 5992 · [pub] `public void SetAttackTarget(EntityAlive _attackTarget, int _attackTargetTime)`
- 6021 · [pub] `public void SetAttackTargetClient(EntityAlive _attackTarget)`
- 6026 · [pub] `public int GetInvestigatePositionTicks()`
- 6031 · [pub] `public void ClearInvestigatePosition()`
- 6044 · [pub] `public int CalcInvestigateTicks(int _ticks, EntityAlive _investigateEntity)`
- 6050 · [pub] `public void SetInvestigatePosition(Vector3 pos, int ticks, bool isAlert = true)`
- 6057 · [pub] `public int GetAlertTicks()`
- 6062 · [pub] `public void SetAlertTicks(int ticks)`
- 6067 · [pub] `public EntitySeeCache GetEntitySenses()`
- 6072 · [pub] `public virtual float GetMoveSpeed()`
- 6081 · [pub] `public virtual float GetMoveSpeedAggro()`
- 6090 · [pub] `public float GetMoveSpeedPanic()`
- 6095 · [pub] `public override float GetWeight()`
- 6100 · [pub] `public override float GetPushFactor()`
- 6105 · [pub] `public virtual bool CanEntityJump()`
- 6110 · [pub] `public void SetMaxViewAngle(float _angle)`
- 6115 · [pub] `public virtual float GetMaxViewAngle()`
- 6120 · [pub] `public void SetSightLightThreshold(Vector2 _threshold)`
- 6125 · [pub] `public int GetModelLayer()`
- 6130 · [pub] `public virtual void SetModelLayer(int _layerId, bool force = false, string[] excludeTags = null)`
- 6135 · [pub] `public virtual void SetColliderLayer(int _layerId, bool _force = false)`
- 6140 · [prot] `public virtual int GetMaxAttackTime()`
- 6146 · [pub] `public int GetAttackTimeoutTicks()`
- 6155 · [pub] `public override void MarkToUnload()`
- 6161 · [pub] `public override bool IsMarkedForUnload()`
- 6170 · [pub] `public virtual bool IsAttackValid()`
- 6206 · [pub] `public virtual bool IsAttackImpact()`
- 6215 · [pub] `public virtual void ShowHoldingItem(bool _show)`
- 6227 · [pub] `public virtual bool IsHoldingItemInUse(int _actionIndex)`
- 6232 · [pub] `public virtual bool UseHoldingItem(int _actionIndex, bool _isReleased)`
- 6254 · [pub] `public bool Attack(bool _isReleased)`
- 6259 · [pub] `public Entity GetTargetIfAttackedNow()`
- 6307 · [pub] `public virtual float GetBlockDamageScale(bool isTerrain)`
- 6316 · [pub] `public virtual void PlayStepSound(float _volume)`
- 6321 · [prot] `public void internalPlayStepSound(float _volume)`
- 6397 · [prot] `public virtual void updateStepSound(float _distX, float _distZ, float _rotYDelta)`
- 6441 · [prot] `public void updatePlayerLandSound(float _distXZ, float _diffY)`
- 6462 · [prot] `public void updateCurrentBlockPosAndValue()`
- 6541 · [prot] `public virtual void HandleLootStageMaxCheck()`
- 6546 · [priv] `public void CalcIfInElevator()`
- 6565 · [prot] `public virtual float getNextStepSoundDistance()`
- 6571 · [prot] `public virtual void onNewBiomeEntered(BiomeDefinition _biome)`
- 6577 · [prot] `public virtual void updateSpeedForwardAndStrafe(Vector3 _dist, float _partialTicks)`
- 6601 · [prot] `public virtual void PlayStepSound(string stepSound, float _volume)`
- 6614 · [pub] `public void SetLookPosition(Vector3 _lookPos)`
- 6630 · [prot] `public virtual bool isRadiationSensitive()`
- 6636 · [pub] `public virtual bool IsAimingGunPossible()`
- 6641 · [pub] `public int GetDeathTime()`
- 6646 · [pub] `public void SetDeathTime(int _deathTime)`
- 6651 · [pub] `public int GetTimeStayAfterDeath()`
- 6656 · [pub] `public bool IsCorpse()`
- 6665 · [pub] `public override void OnAddedToWorld()`
- 6683 · [pub] `public override void OnEntityUnload()`
- 6700 · [priv] `public float GetDamageFraction(float _damage)`
- 6706 · [priv] `public float GetDismemberChance(ref DamageResponse _dmResponse, float damagePer)`
- 6745 · [pub] `public virtual void CheckDismember(ref DamageResponse _dmResponse, float damagePer)`
- 6792 · [priv] `public void ApplyLocalBodyDamage(DamageResponse _dmResponse)`
- 6862 · [prot] `public void ExecuteDismember(bool restoreState)`
- 6879 · [priv] `public void SetupCrawler()`
- 6905 · [prot] `public virtual void TurnIntoCrawler()`
- 6910 · [pub] `public void ClearStun()`
- 6917 · [pub] `public void SetStun(EnumEntityStunType stun)`
- 6923 · [prot] `public virtual void onSpawnStateChanged()`
- 6932 · [priv] `public void StartStopLivingSound()`
- 6957 · [pub] `public void CrouchHeightFixedUpdate()`
- 7035 · [pub] `public void SetWalkType(int _walkType)`
- 7057 · [pub] `public int GetWalkType()`
- 7062 · [pub] `public bool IsWalkTypeACrawl()`
- 7067 · [pub] `public string GetRightHandTransformName()`
- 7072 · [prot] `public virtual bool isGameMessageOnDeath()`
- 7078 · [pub] `public override float GetLightBrightness()`
- 7086 · [pub] `public virtual float GetLightLevel()`
- 7096 · [pub] `public override int AttachToEntity(Entity _other, int slot = -1)`
- 7119 · [pub] `public override void Detach()`
- 7129 · [pub] `public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 7136 · [pub] `public override void Read(byte _version, PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 7149 · [pub] `public override string ToString()`
- 7154 · [pub] `public virtual void FireEvent(MinEventTypes _eventType, bool useInventory = true)`
- 7173 · [pub] `public float GetCVar(string _varName)`
- 7182 · [pub] `public void SetCVar(string _varName, float _value)`
- 7190 · [pub] `public virtual void BuffAdded(BuffValue _buff)`
- 7194 · [pub] `public override void OnCollisionForward(Transform t, Collision collision, bool isStay)`
- 7258 · [pub] `public void AddParticle(string _name, Transform _t)`
- 7270 · [pub] `public bool RemoveParticle(string _name)`
- 7283 · [pub] `public bool HasParticle(string _name)`
- 7292 · [pub] `public void AddPart(string _name, Transform _t)`
- 7304 · [pub] `public void RemovePart(string _name)`
- 7317 · [pub] `public void SetPartActive(string _name, bool isActive)`
- 7347 · [pub] `public OwnedEntityData GetOwnedEntity(int _entityId)`
- 7352 · [pub] `public bool HasOwnedEntity(int _entityId)`
- 7357 · [pub] `public void AddOwnedEntity(OwnedEntityData _data)`
- 7369 · [pub] `public void AddOwnedEntity(Entity _entity)`
- 7374 · [pub] `public void RemoveOwnedEntity(OwnedEntityData _data)`
- 7386 · [pub] `public void RemoveOwnedEntity(int _entityId)`
- 7391 · [pub] `public void RemoveOwnedEntity(Entity _entity)`
- 7396 · [pub] `public List<OwnedEntityData> GetOwnedEntities(int _classId)`
- 7410 · [pub] `public void HandleSetNavName()`
- 7418 · [priv] `public void UpdateDynamicRagdoll()`
- 7440 · [prot] `public virtual void AnalyticsSendDeath(DamageResponse _dmResponse)`
- 7445 · [pub] `public virtual string MakeDebugNameInfo()`
- 7450 · [pub] `public static void SetupAllDebugNameHUDs(bool _isAdd)`
- 7463 · [pub] `public void SetupDebugNameHUD(bool _isAdd)`
- 7483 · [pub] `public EModelBase.HeadStates GetHeadState()`
- 7492 · [pub] `public void SetBigHead()`
- 7501 · [pub] `public void ForceBigHead()`
- 7509 · [pub] `public void ResetHead()`
- 7517 · [pub] `public void ForceResetHead()`
- 7525 · [pub] `public void SetDancing(bool enabled)`
- 7537 · [prot] `public IEnumerator resetHeadLater(EModelBase model)`
- 7548 · [pub] `public void SetSpawnByData(int newSpawnByID, string newSpawnByName)`
- 7555 · [int] `public void SetHeadSize(float overrideHeadSize)`
- 7562 · [pub] `public void SetVehiclePoseMode(int _pose)`
- 7572 · [prot] `public void updateNetworkStats()`
- 7602 · [pub] `public void EnqueueNetworkStats(EntityNetworkStats netStats)`
- 7609 · [pub] `public void EnqueueNetworkHoldingData(ItemStack holdingItemStack, byte holdingItemIndex)`
- 7619 · [pub] `public virtual bool GetAimTarget(out Vector3 aimTarget)`
- 7631 · [pub] `public virtual bool GetHeadLookTarget(out Vector3 lookTarget)`
- 7643 · [prot] `public override void InitLocalActivationCommands(Action<EntityActivationCommand> _addCallback)`
- 7652 · [pub] `public override bool AllowActivationCommand(ReadOnlySpan<char> _commandName, EntityPlayerLocal _playerFocusing)`
- 7665 · [prot] `public virtual bool grabDisabled()`
- 7671 · [prot] `public override void OnEntityActivated(EntityActivationCommand _command, EntityPlayerLocal _playerFocusing)`
- 7690 · [pub] `public override string GetActivationText()`
- 7699 · [pub] `public virtual void ClearDistressed()`

### EntityPlayer

`src/EntityPlayer.cs:15-1908` · 1894 LOC · class · база: EntityAlive · домен ENTITIES

Игрок: party, gameStage, persistent data, инвентарь, respawn/teleport

**Поля**

- 28 · [priv] `[NonSerialized] public static readonly FastTags<TagGroup.Global> STAMINA_LOSS_TAGS = FastTags<TagGroup.Global>.GetTag("Athletics")`
- 32 · [pub] `public float jumpStrength = 0.451f`
- 34 · [pub] `public SpawnPosition lastSpawnPosition = SpawnPosition.Undef`
- 36 · [pub] `public PlayerProfile playerProfile`
- 42 · [pub] `public static float EncumbranceModifier = 1f`
- 44 · [pub] `public static float GlobalGameStageModifier = 1f`
- 46 · [pub] `public static float BiomeGameStageModifier = 1f`
- 48 · [pub] `public static float GlobalLootStageModifier = 1f`
- 50 · [pub] `public static float BiomeLootStageModifier = 1f`
- 52 · [pub] `public static float POITierLootStageModifier = 1f`
- 54 · [pub] `public static float GlobalTraderStageModifier = 1f`
- 56 · [pub] `public static float FallDamageModifier = 1f`
- 58 · [pub] `public List<EntityAlive> aiClosest = new List<EntityAlive>()`
- 60 · [pub] `public AIDirectorBloodMoonParty bloodMoonParty`
- 62 · [pub] `public bool IsBloodMoonDead`
- 64 · [pub] `public PlayerStealth Stealth`
- 66 · [pub] `public const long cSpawnPointKeyInvalid = -1L`
- 68 · [pub] `public long selectedSpawnPointKey = -1L`
- 70 · [pub] `public ulong LastZombieAttackTime`
- 72 · [pub] `public bool IsInPartyOfLocalPlayer`
- 74 · [pub] `public uint totalItemsCrafted`
- 76 · [pub] `public float longestLife`
- 78 · [pub] `public float currentLife`
- 80 · [pub] `public float totalTimePlayed`
- 86 · [pub] `public ChunkManager.ChunkObserver ChunkObserver`
- 88 · [prot] `[NonSerialized] public RespawnType lastRespawnReason = RespawnType.Unknown`
- 92 · [pub] `public int SpawnedTicks`
- 94 · [pub] `public ulong gameStageBornAtWorldTime`
- 104 · [pub] `public bool navMarkerHidden`
- 110 · [prot] `[NonSerialized] public float lastTimePrefabChecked`
- 114 · [pub] `public PrefabInstance prefab`
- 116 · [pub] `public PrefabInstance enteredPrefab`
- 118 · [pub] `public bool prefabInfoEntered`
- 120 · [pub] `public float prefabTimeIn`
- 126 · [prot] `[NonSerialized] public bool twitchEnabled`
- 130 · [prot] `[NonSerialized] public bool twitchSafe`
- 134 · [pub] `public bool IsInTrader`
- 136 · [prot] `[NonSerialized] public TwitchVoteLockTypes twitchVoteLock`
- 140 · [prot] `[NonSerialized] public bool twitchVisionDisabled`
- 144 · [prot] `[NonSerialized] public TwitchActionsStates twitchActionsEnabled = TwitchActionsStates.Enabled`
- 148 · [prot] `[NonSerialized] public bool isSpectator`
- 152 · [pub] `public WaypointCollection Waypoints = new WaypointCollection()`
- 154 · [pub] `public List<Waypoint> WaypointInvites = new List<Waypoint>()`
- 156 · [pub] `public QuestJournal QuestJournal = new QuestJournal()`
- 158 · [pub] `public List<ushort> favoriteCreativeStacks = new List<ushort>()`
- 160 · [pub] `public List<string> favoriteShapes = new List<string>()`
- 166 · [pub] `public ulong RentalEndTime`
- 168 · [pub] `public int RentalEndDay`
- 178 · [priv] `[NonSerialized] public const int cBreadcrumbMask = 31`
- 194 · [pub] `public static float WalkSpeedModifier = 1f`
- 196 · [pub] `public static float RunSpeedModifier = 1f`
- 198 · [pub] `public static float CrouchSpeedModifier = 1f`
- 200 · [pub] `public static float CrouchRunSpeedModifier = 1f`
- 202 · [prot] `[NonSerialized] public bool isAdmin`
- 210 · [pub] `public bool HasUpdated`
- 212 · [pub] `public FastTags<TagGroup.Global> generalTags = FastTags<TagGroup.Global>.none`
- 246 · [pub] `public List<EntityPlayer> partyInvites = new List<EntityPlayer>()`
**Свойства**

- 260 · [pub] `public PersistentPlayerData PersistentPlayerData => ...`
- 262 · [pub] `public string PlayerDisplayName {get}`
- 279 · [priv] `[field: NonSerialized] public int CarryCapacity {get}`
- 288 · [pub] `public bool TwitchEnabled {get; set}`
- 308 · [pub] `public bool TwitchSafe {get; set}`
- 332 · [pub] `public TwitchVoteLockTypes TwitchVoteLock {get; set}`
- 348 · [pub] `public bool TwitchVisionDisabled {get; set}`
- 364 · [pub] `public TwitchActionsStates TwitchActionsEnabled {get; set}`
- 380 · [pub] `public bool IsSpectator {get; set}`
- 395 · [pub] `public bool IsFriendOfLocalPlayer {get}`
- 413 · [pub] `public Vector3i markerPosition {get; set}`
- 446 · [pub] `public Vector3i RentedVMPosition {get; set}`
- 478 · [pub] `public bool IsAdmin {get; set}`
- 502 · [pub] `public PlayerEntityStats PlayerStats {}`
- 511 · [pub] `public int unModifiedGameStage {get}`
- 521 · [pub] `public int gameStage {get}`
- 544 · [pub] `public int HighestPartyGameStage {get}`
- 556 · [pub] `public int PartyGameStage {get}`
- 568 · [pub] `public override float MaxVelocity {get}`
- 580 · [pub] `public override bool IsImmuneToLegDamage => ...`
- 582 · [pub] `public override bool IsAlert => ...`
- 584 · [pub] `public Party Party {get; set}`
- 604 · [pub] `public CompanionGroup Companions {get}`
**Методы**

- 636 · [pub] `public void TriggerQuestAddedEvent(Quest _q)`
- 641 · [pub] `public void TriggerQuestChangedEvent(Quest _q)`
- 646 · [pub] `public void TriggerQuestRemovedEvent(Quest _q)`
- 651 · [pub] `public void TriggerSharedQuestAddedEvent(SharedQuestEntry _entry)`
- 663 · [pub] `public void TriggerSharedQuestRemovedEvent(SharedQuestEntry _entry)`
- 668 · [prot] `public override void Awake()`
- 678 · [pub] `public override void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)`
- 694 · [pub] `public override void InitInventory()`
- 702 · [prot] `public override void InitStats()`
- 709 · [pub] `public override void CopyPropertiesFromEntityClass()`
- 714 · [prot] `public override void Start()`
- 721 · [pub] `public override void SetAlive()`
- 739 · [pub] `public override void SetDead()`
- 748 · [pub] `public int GetTraderStage(int tier)`
- 755 · [pub] `public int GetLootStage(float containerMod, float containerBonus)`
- 783 · [pub] `public int GetHighestPartyLootStage(float containerMod, float containerBonus)`
- 792 · [pub] `public override float GetSeeDistance()`
- 797 · [pub] `public float DetectUsScale(EntityAlive _entity)`
- 806 · [pub] `public override Vector3 getHeadPosition()`
- 815 · [prot] `public override void Update()`
- 880 · [pub] `public override float GetSpeedModifier()`
- 923 · [pub] `public override Vector3 GetVelocityPerSecond()`
- 932 · [pub] `public Color GetTeamColor()`
- 937 · [prot] `public override void StartJumpMotion()`
- 945 · [pub] `public override void OnUpdateLive()`
- 953 · [prot] `public void CheckSleeperTriggers()`
- 963 · [pub] `public override int DamageEntity(DamageSource _damageSource, int _strength, bool _criticalHit, float _impulseScale = 1f)`
- 972 · [pub] `public override void CheckDismember(ref DamageResponse _dmResponse, float damagePer)`
- 976 · [pub] `public override void PlayOneShot(string clipName, bool sound_in_head = false, bool serverSignalOnly = false, bool isUnique = false, AnimationEvent _animEvent = null,`
- 984 · [prot] `public override string GetSoundHurt(DamageSource _damageSource, int _damageStrength)`
- 999 · [prot] `public override string GetSoundDeath(DamageSource _damageSource)`
- 1009 · [pub] `public bool CanHeal()`
- 1018 · [pub] `public override bool IsSavedToFile()`
- 1023 · [pub] `public override bool IsSavedToNetwork()`
- 1028 · [pub] `public virtual void EnableCamera(bool _b)`
- 1032 · [pub] `public virtual void Respawn(RespawnType _reason)`
- 1039 · [pub] `public virtual void Teleport(Vector3 _pos, float _dir = float.MinValue)`
- 1057 · [pub] `public void InvokeTeleportDelegates()`
- 1062 · [pub] `public virtual void BeforePlayerRespawn(RespawnType _type)`
- 1066 · [pub] `public virtual void AfterPlayerRespawn(RespawnType _type)`
- 1071 · [prot] `public override void onSpawnStateChanged()`
- 1098 · [pub] `public override int AttachToEntity(Entity _other, int slot = -1)`
- 1110 · [pub] `public override void Detach()`
- 1116 · [prot] `public virtual void onNewPrefabEntered(PrefabInstance _prefabInstance)`
- 1143 · [prot] `public override void StartJumpSwimMotion()`
- 1149 · [prot] `public override bool isDetailedHeadBodyColliders()`
- 1155 · [pub] `public override int GetLayerForMapIcon()`
- 1160 · [pub] `public override bool CanMapIconBeSelected()`
- 1165 · [pub] `public override bool IsDrawMapIcon()`
- 1178 · [pub] `public override Color GetMapIconColor()`
- 1183 · [pub] `public override Vector3 GetMapIconScale()`
- 1188 · [pub] `public override bool IsClientControlled()`
- 1193 · [pub] `public bool IsFriendsWith(EntityPlayer _other)`
- 1204 · [pub] `public bool IsSafeZoneActive()`
- 1213 · [pub] `public override void OnEntityUnload()`
- 1223 · [pub] `public override void OnUpdateEntity()`
- 1271 · [pub] `public int CalcCurrentBackpackSize(bool _includeEquipment)`
- 1281 · [pub] `public void UpdateBagpackSize()`
- 1302 · [prot] `public void shrinkBackpackMoveItems(int newSize)`
- 1343 · [priv] `public void PrefabTick()`
- 1400 · [priv] `public void InitBreadcrumbs()`
- 1406 · [pub] `public Vector3 GetBreadcrumbPos(float distance)`
- 1414 · [prot] `public override void updateStepSound(float _distX, float _distZ, float _rotYDelta)`
- 1423 · [pub] `public override float GetBlockDamageScale(bool isTerrain)`
- 1432 · [pub] `public override void SetDamagedTarget(EntityAlive _attackTarget)`
- 1442 · [pub] `public override void VisiblityCheck(float _distanceSqr, bool _masterIsZooming)`
- 1457 · [priv] `public void SetVisible(bool _isVisible)`
- 1470 · [pub] `public override void Kill(DamageResponse _dmResponse)`
- 1568 · [pub] `public virtual void OnHUD()`
- 1572 · [pub] `public void ServerNetSendRangeCheckedDamage(Vector3 _origin, float _maxRange, DamageSourceEntity _damageSource, int _strength, bool _isCritical, List<string> _buffAc`
- 1578 · [pub] `public override AttachedToEntitySlotExit FindValidExitPosition(List<AttachedToEntitySlotExit> candidatePositions)`
- 1586 · [pub] `public override void CheckPosition()`
- 1610 · [priv] `public Vector3 GetFallingSavePosition()`
- 1651 · [pub] `public override bool FriendlyFireCheck(EntityAlive other)`
- 1692 · [pub] `public bool IsInParty()`
- 1697 · [pub] `public bool IsPartyLead()`
- 1706 · [pub] `public bool HasTwitchMember()`
- 1715 · [pub] `public TwitchVoteLockTypes HasTwitchVoteLockMember()`
- 1724 · [pub] `public void CreateParty()`
- 1732 · [pub] `public void LeaveParty()`
- 1753 · [pub] `public void RemovePartyInvite(int playerEntityID)`
- 1762 · [pub] `public void RemoveAllPartyInvites()`
- 1767 · [pub] `public void AddPartyInvite(int playerEntityID)`
- 1780 · [pub] `public bool HasPendingPartyInvite(int playerEntityID)`
- 1786 · [pub] `public void HandleOnPartyJoined()`
- 1791 · [pub] `public void HandleOnPartyChanged()`
- 1796 · [pub] `public void HandleOnPartyLeave(Party _oldParty)`
- 1801 · [pub] `public void PartyDisconnect()`
- 1809 · [pub] `public void SetPrefabsAroundNear(Dictionary<int, PrefabInstance> _prefabsAround)`
- 1818 · [pub] `public Dictionary<int, PrefabInstance> GetPrefabsAroundNear()`
- 1823 · [pub] `public void AddKillXP(EntityAlive killedEntity, ItemValue itemUsed, float xpModifier = 1f)`
- 1847 · [prot] `public override void HandleClientDeath(Vector3i attackPos)`
- 1869 · [pub] `public void HandleTwitchActionsTempEnabled(TwitchActionsStates newState)`
- 1877 · [pub] `public bool IsReloadCancelled()`
- 1892 · [pub] `public void SetLaserSightData(bool _laserSightActive, Vector3 _laserSightPosition)`

### EntityClass

`src/EntityClass.cs:6-1220` · 1215 LOC · class · база: — · домен ENTITIES

Определение сущности (entityclasses.xml): Properties, Effects, Prop* ключи; статические реестры (GetEntityClass), LootDropPick

**Поля**

- 48 · [pub] `public static string PropEntityFlags = "EntityFlags"`
- 50 · [pub] `public static string PropEntityType = "EntityType"`
- 52 · [pub] `public static string PropClass = "Class"`
- 54 · [pub] `public static string PropCensor = "Censor"`
- 56 · [pub] `public static string PropMesh = "Mesh"`
- 58 · [pub] `public static string PropMeshFP = "MeshFP"`
- 60 · [pub] `public static string PropPrefab = "Prefab"`
- 62 · [pub] `public static string PropPrefabCombined = "PrefabCombined"`
- 64 · [pub] `public static string PropParent = "Parent"`
- 66 · [pub] `public static string PropAvatarController = "AvatarController"`
- 68 · [pub] `public static string PropLocalAvatarController = "LocalAvatarController"`
- 70 · [pub] `public static string PropSkinTexture = "SkinTexture"`
- 72 · [pub] `public static string PropAltMats = "AltMats"`
- 74 · [pub] `public static string PropSwapMats = "SwapMats"`
- 76 · [pub] `public static string PropMatColor = "MatColor"`
- 78 · [pub] `public static string PropRightHandJointName = "RightHandJointName"`
- 80 · [pub] `public static string PropHandItem = "HandItem"`
- 82 · [pub] `public static string PropHandItemCrawler = "HandItemCrawler"`
- 84 · [pub] `public static string PropMaxHealth = "MaxHealth"`
- 86 · [pub] `public static string PropMaxStamina = "MaxStamina"`
- 88 · [pub] `public static string PropSickness = "Sickness"`
- 90 · [pub] `public static string PropGassiness = "Gassiness"`
- 92 · [pub] `public static string PropWellness = "Wellness"`
- 94 · [pub] `public static string PropFood = "Food"`
- 96 · [pub] `public static string PropWater = "Water"`
- 98 · [pub] `public static string PropMaxViewAngle = "MaxViewAngle"`
- 100 · [pub] `public static string PropWeight = "Weight"`
- 102 · [pub] `public static string PropPushFactor = "PushFactor"`
- 104 · [pub] `public static string PropTimeStayAfterDeath = "TimeStayAfterDeath"`
- 106 · [pub] `public static string PropImmunity = "Immunity"`
- 108 · [pub] `public static string PropIsMale = "IsMale"`
- 110 · [pub] `public static string PropIsChunkObserver = "IsChunkObserver"`
- 112 · [pub] `public static string PropAIFeralSense = "AIFeralSense"`
- 114 · [pub] `public static string PropAIGroupCircle = "AIGroupCircle"`
- 116 · [pub] `public static string PropAINoiseSeekDist = "AINoiseSeekDist"`
- 118 · [pub] `public static string PropAISeeOffset = "AISeeOffset"`
- 120 · [pub] `public static string PropAIPathCostScale = "AIPathCostScale"`
- 122 · [pub] `public static string PropAITask = "AITask-"`
- 124 · [pub] `public static string PropAITargetTask = "AITarget-"`
- 126 · [pub] `public static string PropMoveSpeed = "MoveSpeed"`
- 128 · [pub] `public static string PropMoveSpeedNight = "MoveSpeedNight"`
- 130 · [pub] `public static string PropMoveSpeedAggro = "MoveSpeedAggro"`
- 132 · [pub] `public static string PropMoveSpeedRand = "MoveSpeedRand"`
- 134 · [pub] `public static string PropMoveSpeedPanic = "MoveSpeedPanic"`
- 136 · [pub] `public static string PropMoveSpeedPattern = "MoveSpeedPattern"`
- 138 · [pub] `public static string PropSwimSpeed = "SwimSpeed"`
- 140 · [pub] `public static string PropSwimStrokeRate = "SwimStrokeRate"`
- 142 · [pub] `public static string PropCrouchType = "CrouchType"`
- 144 · [pub] `public static string PropDanceType = "DanceType"`
- 146 · [pub] `public static string PropWalkType = "WalkType"`
- 148 · [pub] `public static string PropCanClimbVertical = "CanClimbVertical"`
- 150 · [pub] `public static string PropCanClimbLadders = "CanClimbLadders"`
- 152 · [pub] `public static string PropJumpDelay = "JumpDelay"`
- 154 · [pub] `public static string PropJumpMaxDistance = "JumpMaxDistance"`
- 156 · [pub] `public static string PropIsEnemyEntity = "IsEnemyEntity"`
- 158 · [pub] `public static string PropIsAnimalEntity = "IsAnimalEntity"`
- 160 · [pub] `public static string PropSoundRandomTime = "SoundRandomTime"`
- 162 · [pub] `public static string PropSoundAlertTime = "SoundAlertTime"`
- 164 · [pub] `public static string PropSoundRandom = "SoundRandom"`
- 166 · [pub] `public static string PropSoundHurt = "SoundHurt"`
- 168 · [pub] `public static string PropSoundDistressed = "SoundDistressed"`
- 170 · [pub] `public static string PropSoundJump = "SoundJump"`
- 172 · [pub] `public static string PropSoundPlayerLandThump = "SoundPlayerLandThump"`
- 174 · [pub] `public static string PropSoundHurtSmall = "SoundHurtSmall"`
- 176 · [pub] `public static string PropSoundDrownPain = "SoundDrownPain"`
- 178 · [pub] `public static string PropSoundDrownDeath = "SoundDrownDeath"`
- 180 · [pub] `public static string PropSoundWaterSurface = "SoundWaterSurface"`
- 182 · [pub] `public static string PropSoundDeath = "SoundDeath"`
- 184 · [pub] `public static string PropSoundAttack = "SoundAttack"`
- 186 · [pub] `public static string PropSoundAlert = "SoundAlert"`
- 188 · [pub] `public static string PropSoundSense = "SoundSense"`
- 190 · [pub] `public static string PropSoundStamina = "SoundStamina"`
- 192 · [pub] `public static string PropSoundLiving = "SoundLiving"`
- 194 · [pub] `public static string PropSoundSpawn = "SoundSpawn"`
- 196 · [pub] `public static string PropSoundLand = "SoundLanding"`
- 198 · [pub] `public static string PropSoundStepType = "SoundStepType"`
- 200 · [pub] `public static string PropSoundGiveUp = "SoundGiveUp"`
- 202 · [pub] `public static string PropSoundExplodeWarn = "SoundExplodeWarn"`
- 204 · [pub] `public static string PropSoundTick = "SoundTick"`
- 206 · [pub] `public static string PropExplodeDelay = "ExplodeDelay"`
- 208 · [pub] `public static string PropExplodeHealthThreshold = "ExplodeHealthThreshold"`
- 210 · [pub] `public static string PropLootList = "LootList"`
- 212 · [pub] `public static string PropLootDropProb = "LootDropProb"`
- 214 · [pub] `public static string PropLootDropEntityClass = "LootDropEntityClass"`
- 216 · [pub] `public static string PropAttackTimeoutDay = "AttackTimeoutDay"`
- 218 · [pub] `public static string PropAttackTimeoutNight = "AttackTimeoutNight"`
- 220 · [pub] `public static string PropMapIcon = "MapIcon"`
- 222 · [pub] `public static string PropCompassIcon = "CompassIcon"`
- 224 · [pub] `public static string PropTrackerIcon = "TrackerIcon"`
- 226 · [pub] `public static string PropCompassUpIcon = "CompassUpIcon"`
- 228 · [pub] `public static string PropCompassDownIcon = "CompassDownIcon"`
- 230 · [pub] `public static string PropParticleOnSpawn = "ParticleOnSpawn"`
- 232 · [pub] `public static string PropParticleOnDeath = "ParticleOnDeath"`
- 234 · [pub] `public static string PropParticleOnDestroy = "ParticleOnDestroy"`
- 236 · [pub] `public static string PropItemsOnEnterGame = "ItemsOnEnterGame"`
- 238 · [pub] `public static string PropFallLandBehavior = "FallLandBehavior"`
- 240 · [pub] `public static string PropDestroyBlockBehavior = "DestroyBlockBehavior"`
- 242 · [pub] `public static string PropDropInventoryBlock = "DropInventoryBlock"`
- 244 · [pub] `public static string PropModelType = "ModelType"`
- 246 · [pub] `public static string PropRagdollOnDeathChance = "RagdollOnDeathChance"`
- 248 · [pub] `public static string PropHasRagdoll = "HasRagdoll"`
- 250 · [pub] `public static string PropMass = "Mass"`
- 252 · [pub] `public static string PropSizeScale = "SizeScale"`
- 254 · [pub] `public static string PropPhysicsBody = "PhysicsBody"`
- 256 · [pub] `public static string PropColliders = "Colliders"`
- 258 · [pub] `public static string PropLookAtAngle = "LookAtAngle"`
- 260 · [pub] `public static string PropCrouchYOffsetFP = "CrouchYOffsetFP"`
- 262 · [pub] `public static string PropRotateToGround = "RotateToGround"`
- 264 · [pub] `public static string PropRootMotion = "RootMotion"`
- 266 · [pub] `public static string PropExperienceGain = "ExperienceGain"`
- 268 · [pub] `public static string PropHasDeathAnim = "HasDeathAnim"`
- 270 · [pub] `public static string PropLegCrippleScale = "LegCrippleScale"`
- 272 · [pub] `public static string PropLegCrawlerThreshold = "LegCrawlerThreshold"`
- 274 · [pub] `public static string PropDismemberMultiplierHead = "DismemberMultiplierHead"`
- 276 · [pub] `public static string PropDismemberMultiplierArms = "DismemberMultiplierArms"`
- 278 · [pub] `public static string PropDismemberMultiplierLegs = "DismemberMultiplierLegs"`
- 280 · [pub] `public static string PropKnockdownKneelDamageThreshold = "KnockdownKneelDamageThreshold"`
- 282 · [pub] `public static string PropKnockdownKneelStunDuration = "KnockdownKneelStunDuration"`
- 284 · [pub] `public static string PropKnockdownProneDamageThreshold = "KnockdownProneDamageThreshold"`
- 286 · [pub] `public static string PropKnockdownProneStunDuration = "KnockdownProneStunDuration"`
- 288 · [pub] `public static string PropKnockdownProneRefillRate = "KnockdownProneRefillRate"`
- 290 · [pub] `public static string PropKnockdownKneelRefillRate = "KnockdownKneelRefillRate"`
- 292 · [pub] `public static string PropArmsExplosionDamageMultiplier = "ArmsExplosionDamageMultiplier"`
- 294 · [pub] `public static string PropLegsExplosionDamageMultiplier = "LegsExplosionDamageMultiplier"`
- 296 · [pub] `public static string PropChestExplosionDamageMultiplier = "ChestExplosionDamageMultiplier"`
- 298 · [pub] `public static string PropHeadExplosionDamageMultiplier = "HeadExplosionDamageMultiplier"`
- 300 · [pub] `public static string PropPainResistPerHit = "PainResistPerHit"`
- 302 · [pub] `public static string PropArchetype = "Archetype"`
- 304 · [pub] `public static string PropSwimOffset = "SwimOffset"`
- 306 · [pub] `public static string PropUMARace = "UMARace"`
- 308 · [pub] `public static string PropUMAGeneratedModelName = "UMAGeneratedModelName"`
- 310 · [pub] `public static string PropNPCID = "NPCID"`
- 312 · [pub] `public static string PropModelTransformAdjust = "ModelTransformAdjust"`
- 314 · [pub] `public static string PropAIPackages = "AIPackages"`
- 316 · [pub] `public static string PropBuffs = "Buffs"`
- 318 · [pub] `public static string PropStealthSoundDecayRate = "StealthSoundDecayRate"`
- 320 · [pub] `public static string PropSightRange = "SightRange"`
- 322 · [pub] `public static string PropSightLightThreshold = "SightLightThreshold"`
- 324 · [pub] `public static string PropSleeperSightToSenseMin = "SleeperSightToSenseMin"`
- 326 · [pub] `public static string PropSleeperSightToSenseMax = "SleeperSightToSenseMax"`
- 328 · [pub] `public static string PropSleeperSightToWakeMin = "SleeperSightToWakeMin"`
- 330 · [pub] `public static string PropSleeperSightToWakeMax = "SleeperSightToWakeMax"`
- 332 · [pub] `public static string PropSleeperNoiseToSense = "SleeperNoiseToSense"`
- 334 · [pub] `public static string PropSleeperNoiseToSenseSoundChance = "SleeperNoiseToSenseSoundChance"`
- 336 · [pub] `public static string PropSleeperNoiseToWake = "SleeperNoiseToWake"`
- 338 · [pub] `public static string PropSoundSleeperSense = "SoundSleeperSense"`
- 340 · [pub] `public static string PropSoundSleeperSnore = "SoundSleeperBackToSleep"`
- 342 · [pub] `public static string PropMaxTurnSpeed = "MaxTurnSpeed"`
- 344 · [pub] `public static string PropSearchRadius = "SearchRadius"`
- 346 · [pub] `public static string PropTags = "Tags"`
- 348 · [pub] `public static string PropNavObject = "NavObject"`
- 350 · [pub] `public static string PropNavObjectHeadOffset = "NavObjectHeadOffset"`
- 352 · [pub] `public static string PropStompsSpikes = "StompsSpikes"`
- 354 · [pub] `public static string PropUserSpawnType = "UserSpawnType"`
- 356 · [pub] `public static string PropHideInSpawnMenu = "HideInSpawnMenu"`
- 358 · [pub] `public static string PropCanBigHead = "CanBigHead"`
- 360 · [pub] `public static string PropOnActivateEvent = "ActivateEvent"`
- 362 · [pub] `public static string PropCustomCommandName = "CustomCommandName"`
- 364 · [pub] `public static string PropCustomCommandIcon = "CustomCommandIcon"`
- 366 · [pub] `public static string PropCustomCommandIconColor = "CustomCommandIconColor"`
- 368 · [pub] `public static string PropCustomCommandEvent = "CustomCommandEvent"`
- 370 · [pub] `public static string PropCustomCommandActivateTime = "CustomCommandActivateTime"`
- 372 · [pub] `public static string PropPreviousTierZombie = "PreviousTier"`
- 374 · [pub] `public static string PropTokenManager = "TokenManager"`
- 376 · [pub] `public static string PropPickupItem = "PickupItem"`
- 378 · [pub] `public static string PropPickupStressCvar = "PickupStressCVar"`
- 380 · [pub] `public static string PropPickupStressBuff = "PickupStressBuff"`
- 382 · [pub] `public static string PropMaxBagSize = "MaxBagSize"`
- 384 · [pub] `public static readonly int itemClass = FromString("item")`
- 386 · [pub] `public static readonly int fallingBlockClass = FromString("fallingBlock")`
- 388 · [pub] `public static readonly int fallingBlocksClass = FromString("fallingBlocks")`
- 390 · [pub] `public static readonly int fallingTreeClass = FromString("fallingTree")`
- 392 · [pub] `public static readonly int playerMaleClass = FromString("playerMale")`
- 394 · [pub] `public static readonly int playerFemaleClass = FromString("playerFemale")`
- 396 · [pub] `public static readonly int playerNewMaleClass = FromString("playerNewMale")`
- 398 · [pub] `public static readonly int junkDroneClass = FromString("entityJunkDrone")`
- 400 · [pub] `public static FastTags<TagGroup.Global> strongTag = FastTags<TagGroup.Global>.Parse("strong")`
- 402 · [pub] `public static FastTags<TagGroup.Global> specialTag = FastTags<TagGroup.Global>.Parse("special")`
- 404 · [pub] `public static FastTags<TagGroup.Global> feralTag = FastTags<TagGroup.Global>.Parse("feral,animalFeral")`
- 406 · [pub] `public static FastTags<TagGroup.Global> radiatedTag = FastTags<TagGroup.Global>.Parse("radiated")`
- 408 · [pub] `public static FastTags<TagGroup.Global> eliteTag = FastTags<TagGroup.Global>.Parse("charged,infernal")`
- 410 · [pub] `public static FastTags<TagGroup.Global> droneTag = FastTags<TagGroup.Global>.Parse("drone")`
- 412 · [pub] `public static FastTags<TagGroup.Global> turretRangedTag = FastTags<TagGroup.Global>.Parse("turretRanged")`
- 414 · [pub] `public static FastTags<TagGroup.Global> turretMeleeTag = FastTags<TagGroup.Global>.Parse("turretMelee")`
- 416 · [pub] `public static Dictionary<string, Color> sColors = new Dictionary<string, Color>()`
- 418 · [pub] `public static DictionarySave<int, EntityClass> list = new DictionarySave<int, EntityClass>()`
- 420 · [priv] `public static readonly char[] commaSeparator = new char[1] { ',' }`
- 423 · [pub] `public DynamicProperties Properties = new DynamicProperties()`
- 425 · [pub] `public Type classname`
- 427 · [pub] `public int censorMode`
- 429 · [pub] `public EntityFlags entityFlags`
- 431 · [pub] `public int censorType`
- 433 · [pub] `public string prefabPath`
- 435 · [pub] `public bool IsPrefabCombined`
- 437 · [pub] `public string meshPath`
- 439 · [pub] `public Transform meshFP`
- 441 · [pub] `public string skinTexture`
- 443 · [pub] `public string parentGameObjectName`
- 445 · [pub] `public string entityClassName`
- 447 · [pub] `public UserSpawnType userSpawnType = UserSpawnType.Menu`
- 449 · [pub] `public bool bIsEnemyEntity`
- 451 · [pub] `public bool bIsAnimalEntity`
- 453 · [pub] `public ExplosionData explosionData`
- 455 · [pub] `public Type modelType`
- 457 · [pub] `public float MassKg`
- 459 · [pub] `public float SizeScale`
- 461 · [pub] `public float RagdollOnDeathChance`
- 463 · [pub] `public bool HasRagdoll`
- 465 · [pub] `public string CollidersRagdollAsset`
- 467 · [pub] `public float LookAtAngle`
- 469 · [pub] `public float crouchYOffsetFP`
- 471 · [pub] `public float MaxTurnSpeed`
- 473 · [pub] `public bool RootMotion`
- 475 · [pub] `public bool HasDeathAnim`
- 477 · [pub] `public bool bIsMale`
- 479 · [pub] `public bool bIsChunkObserver`
- 481 · [pub] `public int ExperienceValue`
- 483 · [pub] `public PhysicsBodyLayout PhysicsBody`
- 485 · [pub] `public int DeadBodyHitPoints`
- 487 · [pub] `public List<LootDrop> lootDrops`
- 489 · [pub] `public float LegCrippleScale`
- 491 · [pub] `public float LegCrawlerThreshold`
- 493 · [pub] `public float DismemberMultiplierHead`
- 495 · [pub] `public float DismemberMultiplierArms`
- 497 · [pub] `public float DismemberMultiplierLegs`
- 499 · [pub] `public float LowerLegDismemberThreshold`
- 501 · [pub] `public float LowerLegDismemberBonusChance`
- 503 · [pub] `public float LowerLegDismemberBaseChance`
- 505 · [pub] `public float UpperLegDismemberThreshold`
- 507 · [pub] `public float UpperLegDismemberBonusChance`
- 509 · [pub] `public float UpperLegDismemberBaseChance`
- 511 · [pub] `public float LowerArmDismemberThreshold`
- 513 · [pub] `public float LowerArmDismemberBonusChance`
- 515 · [pub] `public float LowerArmDismemberBaseChance`
- 517 · [pub] `public float UpperArmDismemberThreshold`
- 519 · [pub] `public float UpperArmDismemberBonusChance`
- 521 · [pub] `public float UpperArmDismemberBaseChance`
- 523 · [pub] `public float KnockdownKneelDamageThreshold`
- 525 · [pub] `public float LegsExplosionDamageMultiplier`
- 527 · [pub] `public float ArmsExplosionDamageMultiplier`
- 529 · [pub] `public float ChestExplosionDamageMultiplier`
- 531 · [pub] `public float HeadExplosionDamageMultiplier`
- 533 · [pub] `public float PainResistPerHit`
- 535 · [pub] `public float PainResistPerHitLowHealth`
- 537 · [pub] `public float PainResistPerHitLowHealthPercent`
- 539 · [pub] `public float SearchRadius`
- 541 · [pub] `public float SwimOffset`
- 543 · [pub] `public float SightRange`
- 545 · [pub] `public Vector2 SleeperSightToSenseMin`
- 547 · [pub] `public Vector2 SleeperSightToSenseMax`
- 549 · [pub] `public Vector2 SleeperSightToWakeMin`
- 551 · [pub] `public Vector2 SleeperSightToWakeMax`
- 553 · [pub] `public Vector2 sightLightThreshold`
- 555 · [pub] `public Vector2 NoiseAlert`
- 557 · [pub] `public Vector2 SleeperNoiseToSense`
- 559 · [pub] `public float SleeperNoiseToSenseSoundChance`
- 561 · [pub] `public Vector2 SleeperNoiseToWake`
- 563 · [pub] `public string UMARace`
- 565 · [pub] `public string UMAGeneratedModelName`
- 567 · [pub] `public string[] AltMatNames`
- 569 · [pub] `public string[] MatSwap`
- 571 · [pub] `public ParticleData particleOnSpawn`
- 573 · [pub] `public Vector2 KnockdownKneelStunDuration`
- 575 · [pub] `public float KnockdownProneDamageThreshold`
- 577 · [pub] `public Vector2 KnockdownProneStunDuration`
- 579 · [pub] `public Vector2 KnockdownProneRefillRate`
- 581 · [pub] `public Vector2 KnockdownKneelRefillRate`
- 583 · [pub] `public Vector3 ModelTransformAdjust`
- 585 · [pub] `public string ArchetypeName`
- 587 · [pub] `public string[] AIPackages`
- 589 · [pub] `public bool UseAIPackages`
- 591 · [pub] `public Dictionary<EnumDropEvent, List<Block.SItemDropProb>> itemsToDrop = new EnumDictionary<EnumDropEvent, List<Block.SItemDropProb>>()`
- 593 · [pub] `public List<string> Buffs`
- 595 · [pub] `public FastTags<TagGroup.Global> Tags`
- 597 · [pub] `public string NavObject = ""`
- 599 · [pub] `public Vector3 NavObjectHeadOffset = Vector3.zero`
- 601 · [pub] `public bool CanBigHead = true`
- 603 · [pub] `public int DanceTypeID`
- 605 · [pub] `public MinEffectController Effects`
- 607 · [pub] `public string PreviousTierZombieName = ""`
- 609 · [pub] `public string PickupItem = ""`
- 611 · [pub] `public string PickupStressCvar = ""`
- 613 · [pub] `public string PickupStressBuff = ""`
- 618 · [pub] `public EntityTierTypes EntityTier`
- 620 · [pub] `public string onActivateEvent = ""`
- 622 · [pub] `public Dictionary<AITokenType, AITokenConfig> TokenManagerConfig`
**Методы**

- 624 · [pub] `public static void Add(string _entityClassname, EntityClass _entityClass)`
- 630 · [pub] `public static EntityClass GetEntityClass(int entityClass)`
- 636 · [pub] `public static string GetEntityClassName(int entityClass)`
- 645 · [pub] `public static int GetId(string _name)`
- 657 · [pub] `public static int FromString(string _s)`
- 662 · [pub] `public EntityClass Init()`
- 1052 · [pub] `public void CopyFrom(EntityClass _other, HashSet<string> _exclude = null)`
- 1093 · [pub] `public static void ParseEntityFlags(string _names, ref EntityFlags optionalValue)`
- 1117 · [pub] `public static void Cleanup()`
- 1122 · [pub] `public void AddDroppedId(EnumDropEvent _eEvent, string _name, int _minCount, int _maxCount, float _prob, float _stickChance, string _toolCategory, string _tag)`
- 1133 · [pub] `public int LootDropPick(GameRandom _rand)`
- 1153 · [priv] `public void CalculateEntityTier()`
- 1182 · [pub] `public EntityClass GetPreviousTierEntity()`
- 1204 · [pub] `public static EntityClass GetEntityClassWithinMaxTier(EntityClass ec, EntityTierTypes maxTier)`

### EntityFactory

`src/EntityFactory.cs:6-493` · 488 LOC · class · база: — · домен ENTITIES

Создание сущностей по типу/классу (CreateEntity, Type.GetType(Class))

**Поля**

- 287 · [pub] `public static int nextEntityID`
- 289 · [priv] `public const int cNumberOfCachedFallingBlocks = 150`
- 292 · [priv] `public const int cNumberOfCachedItems = 20`
- 295 · [priv] `public const int cFirstEntityID = 1`
- 298 · [pub] `public const int StartEntityID = 171`
- 300 · [priv] `public static readonly int playerNewMaleClass = EntityClass.FromString("playerNewMale")`
- 303 · [pub] `public static Dictionary<string, Transform> ParentNameToTransform = new Dictionary<string, Transform>()`
- 305 · [pub] `public static EntityClass.EntityTierTypes MaxEntityTier = EntityClass.EntityTierTypes.Elite`
- 307 · [pub] `public static bool EnemySpawnMode = true`
**Методы**

- 309 · [pub] `public static void Init(Transform _entitiesTransform)`
- 324 · [priv] `public static void FindOrCreateTransform(Transform _parent, string _name, int _originLevel)`
- 350 · [pub] `public static void Cleanup()`
- 354 · [pub] `public static void CleanupStatic()`
- 359 · [pub] `public static Type GetEntityType(string _className)`
- 389 · [pub] `public static EntityCreationData SetupEntityCreationData(int _et, int _id, ItemValue _itemValue, int _count, Vector3 _transformPos, Vector3 _transformRot, float _lif`
- 405 · [pub] `public static EntityCreationData SetupEntityCreationData(int _et, int _id, BlockValue[] _blockValues, TextureFullArray[] _textureFullArrays, int _count, Vector3 _tra`
- 426 · [pub] `public static EntityCreationData SetupEntityCreationData(int _et, Vector3 _transformPos)`
- 431 · [pub] `public static EntityCreationData SetupEntityCreationData(int _et, Vector3 _transformPos, Vector3 _rotation)`
- 436 · [pub] `public static EntityCreationData SetupEntityCreationData(int _et, int _id, Vector3 _transformPos, Vector3 _rotation)`
- 441 · [pub] `public static Entity CreateEntity(int _et, Vector3 _transformPos)`
- 446 · [pub] `public static Entity CreateEntity(int _et, Vector3 _transformPos, Vector3 _rotation)`
- 451 · [pub] `public static Entity CreateEntity(int _et, int _id, Vector3 _transformPos, Vector3 _rotation)`
- 456 · [pub] `public static Entity CreateEntity(int _et, Vector3 _transformPos, Vector3 _rotation, int _spawnById, string _spawnByName)`
- 461 · [pub] `public static Entity CreateEntity(int _et, int _id, BlockValue[] _blockValues, TextureFullArray[] _textureFullArrays, int _count, Vector3 _transformPos, Vector3 _tra`
- 466 · [pub] `public static Entity CreateEntity(EntityCreationData _ecd)`
- 473 · [pub] `public static CreateEntityOperation CreateEntityAsync(EntityCreationData _ecd)`
- 478 · [priv] `public static Entity addEntityComponent(GameObject _gameObject, string _className)`
- 484 · [priv] `public static Entity addEntityComponent(GameObject _gameObject, Type _classType)`

### EntityStats

`src/EntityStats.cs:5-219` · 215 LOC · class · база: — · домен ENTITIES

Статы сущности (health/stamina/food/water…), тики, Read/Write

**Конструкторы**

- 51 · [pub] `public EntityStats()`
- 56 · [pub] `public EntityStats(EntityAlive _ea)`
**Поля**

- 7 · [pub] `public const int cVersion = 11`
- 9 · [pub] `public static bool WeatherSurvivalEnabled`
- 11 · [pub] `public static bool NewWeatherSurvivalEnabled = true`
- 13 · [pub] `public Stat Health`
- 15 · [pub] `public Stat Stamina`
- 17 · [pub] `public Stat Water`
- 19 · [pub] `public Stat Food`
- 21 · [prot] `public EntityAlive m_entity`
- 24 · [prot] `public float m_amountEnclosed`
- 30 · [prot] `public const int cWaitTicks = 10`
- 33 · [prot] `public int waitTicks`
- 36 · [prot] `public const int cNetSyncWaitTicks = 10`
- 39 · [prot] `public int netSyncWaitTicks = 10`
**Свойства**

- 42 · [pub] `public float AmountEnclosed {}`
**Методы**

- 62 · [prot] `public virtual void Init()`
- 74 · [pub] `public virtual void CopyFrom(EntityStats _newStats)`
- 79 · [pub] `public virtual EntityStats SimpleClone()`
- 86 · [pub] `public virtual void EntityBuffAdded(BuffValue _buff)`
- 90 · [pub] `public virtual void EntityBuffRemoved(BuffValue _buff)`
- 94 · [pub] `public void Tick(ulong worldTime)`
- 106 · [pub] `public virtual void TickWait(ulong worldTime)`
- 139 · [pub] `public void UpdateNPCStatsOverTime(float dt)`
- 181 · [pub] `public void ResetStats()`
- 185 · [priv] `public void SendStatChangePacket(NetPackageEntityStatChanged.EnumStat enumStat)`
- 200 · [pub] `public virtual void Read(PooledBinaryReader stream)`
- 206 · [pub] `public virtual void Write(PooledBinaryWriter stream)`
- 212 · [pub] `public void UpdateSandboxOptions()`

### EntityPlayerLocal

`src/EntityPlayerLocal.cs:18-6240` · 6223 LOC · class · база: EntityPlayer, IGamePrefsChangedListener · домен ENTITIES

Локальный игрок (камера, ввод, HUD, интеракции); 6200 строк

**Поля**

- 275 · [priv] `[NonSerialized] public const int cHolsterLayerIndex = 1`
- 279 · [pub] `public UnityEvent<bool> MountEvent = new UnityEvent<bool>()`
- 285 · [pub] `public float weaponCrossHairAlpha = 0.8f`
- 287 · [pub] `public const float cCameraTPVBaseDistance = 0.94f`
- 289 · [pub] `public const float cCameraTPVOffsetMin = -0.2f`
- 291 · [pub] `public const float cCameraTPVOffsetMax = 3f`
- 297 · [pub] `public Transform cameraTransform`
- 299 · [pub] `public Camera playerCamera`
- 301 · [pub] `public Camera finalCamera`
- 303 · [pub] `public bool IsUnderwaterCamera`
- 305 · [pub] `public GameRenderManager renderManager`
- 327 · [pub] `public WorldRayHitInfo HitInfo = new WorldRayHitInfo()`
- 329 · [priv] `[NonSerialized] public const float SPRINT_GRACE_PERIOD = 0.2f`
- 337 · [pub] `public float RespawnTeleportDuration`
- 339 · [pub] `public const float RespawnTeleportTimeout = 5f`
- 341 · [pub] `public bool RespawnTeleportTimeoutLogged`
- 343 · [pub] `public const float RespawnStuckTimeout = 20f`
- 345 · [priv] `[NonSerialized] public const float ftwPostSpawnWatchSeconds = 3f`
- 349 · [priv] `[NonSerialized] public const float ftwFallBelowSurface = 3f`
- 373 · [priv] `[NonSerialized] public const float VIBRATION_LOW = 0.25f`
- 377 · [priv] `[NonSerialized] public const float VIBRATION_MEDIUM = 0.35f`
- 381 · [priv] `[NonSerialized] public const float VIBRATION_HIGH = 0.5f`
- 385 · [priv] `[NonSerialized] public const float VIBRATION_DURATION = 0.25f`
- 397 · [pub] `public static DropOption DropOnDeathOption`
- 399 · [pub] `public static DropOption DropOnQuitOption`
- 401 · [pub] `public static int LostItemOnDeathMin = 0`
- 403 · [pub] `public static int LostItemOnDeathMax = 0`
- 405 · [pub] `public static DegradeOnDeathTypes DegradeOnDeathType = DegradeOnDeathTypes.None`
- 407 · [pub] `public static float DegradeAmountOnDeath = 0.1f`
- 409 · [pub] `public static float InfectionChance = 1f`
- 419 · [pub] `public bool flipCameraSide`
- 421 · [prot] `[NonSerialized] public const float cMaxLineOfSightCheckRange = 1f`
- 425 · [pub] `public bool LineOfSightObstructed`
- 435 · [pub] `public static bool StormWarning = true`
- 437 · [pub] `public PersistentPlayerData persistentPlayerData`
- 439 · [prot] `[NonSerialized] public float lastTimeJetpackDecreased`
- 443 · [pub] `public bool bFirstPersonView = true`
- 445 · [pub] `public bool bPreferFirstPerson = true`
- 451 · [pub] `public MovementInput movementInput = new MovementInput()`
- 481 · [pub] `public bool bExhausted`
- 527 · [pub] `public bool bLerpCameraFlag`
- 549 · [pub] `public float OverrideFOV = -1f`
- 551 · [pub] `public Vector3 OverrideLookAt = Vector3.zero`
- 565 · [pub] `public BlendCycleTimer sneakDamageBlendTimer = new BlendCycleTimer(0.5f, 2f, 0.5f)`
- 583 · [pub] `public DynamicMusicManager DynamicMusicManager`
- 585 · [pub] `public IThreatLevel ThreatLevel`
- 587 · [pub] `public float LastTargetEventTime`
- 625 · [pub] `public bool bIntroAnimActive`
- 639 · [pub] `public string AreaMessage`
- 641 · [pub] `public float AreaMessageAlpha`
- 643 · [pub] `public ScreenEffects ScreenEffectManager`
- 645 · [pub] `public float GodModeSpeedModifier = 1f`
- 651 · [pub] `public bool isStunned`
- 653 · [pub] `public bool isDeafened`
- 659 · [pub] `public Rect ZombieCompassBounds`
- 661 · [pub] `public float DropTimeDelay`
- 663 · [pub] `public float InteractTimeDelay`
- 669 · [pub] `public List<Vector3i> recoveryPositions = new List<Vector3i>()`
- 671 · [pub] `public bool DebugDismembermentChance`
- 673 · [pub] `public bool BloodMoonParticipation`
- 683 · [priv] `[NonSerialized] public const float cAimingCameraResetTime = 2f`
- 695 · [priv] `[NonSerialized] public const float cMinOvereadObstructionTime = 0.5f`
- 707 · [priv] `[NonSerialized] public const float cMinCameraDistanceMultiplier = 1f`
- 711 · [priv] `[NonSerialized] public const float cMaxCameraDistanceMultiplier = 3f`
- 743 · [priv] `[NonSerialized] public const float cSwimDragBase = 0.01f`
- 747 · [priv] `[NonSerialized] public const float cSwimDragScale = 5.4f`
- 751 · [priv] `[NonSerialized] public const float cSwimDragPow = 2f`
- 755 · [priv] `[NonSerialized] public const float cSwimAccelExhausted = 0.00025f`
- 759 · [priv] `[NonSerialized] public const float cSwimAccel = 0.00032f`
- 763 · [priv] `[NonSerialized] public const float cSwimAccelRun = 0.0024f`
- 767 · [priv] `[NonSerialized] public const float cSwimAccelUp = 0.00052f`
- 771 · [priv] `[NonSerialized] public const float cSwimAccelUpGrounded = 0.05f`
- 775 · [priv] `[NonSerialized] public const float cSwimAccelDown = -0.00038f`
- 787 · [priv] `[NonSerialized] public const float cWaypointUpdateTime = 30f`
- 803 · [pub] `public bool LootAtMax`
- 809 · [pub] `public eTPCameraCheckResult TPCameraCheckResult`
- 811 · [pub] `public float InWorldPercent`
- 813 · [pub] `public float InWorldLookPercent`
- 823 · [pub] `public float spawnEffectPow = 4.19f`
- 825 · [pub] `public static float spawnInEffectSpeed = 3f`
- 827 · [pub] `public bool bPlayingSpawnIn`
- 829 · [pub] `public float spawnInTime`
- 847 · [priv] `[NonSerialized] public const float cDyingEffectSpeed = 600f`
- 851 · [priv] `[NonSerialized] public const float cDyingEffectStartHealth = 70f`
- 855 · [priv] `[NonSerialized] public const float cDyingEffectHealthThreshold = 3f`
- 887 · [priv] `[NonSerialized] public static List<Collider> setLayerRecursivelyList = new List<Collider>()`
- 927 · [pub] `public static List<Color> crosshairColors = new List<Color> { new Color(1f, 1f, 1f, 1f), new Color(1f, 0.1f, 0f, 1f), new Color(1f, 0.4f, 0f, 1f), new Color(1f, 0.8f`
- 940 · [priv] `[NonSerialized] public const float cCrosshairScreenHeightFactor = 0.059f`
- 944 · [pub] `public float shelterPercent`
- 946 · [pub] `public float shelterAbovePercent`
- 976 · [priv] `[NonSerialized] public const float cShelterSideStep = 0.13f`
- 980 · [priv] `[NonSerialized] public const float cShelterUpDistance = 253f`
- 984 · [priv] `[NonSerialized] public const int cShelterAngles = 8`
- 988 · [priv] `[NonSerialized] public const float cShelterAngleStep = 45f`
- 992 · [priv] `[NonSerialized] public const float cShelterRadiusStep = 1f`
- 996 · [priv] `[NonSerialized] public const float cShelterRadiusMax = 3f`
- 1000 · [priv] `[NonSerialized] public const int cShelterMask = 1073807360`
- 1004 · [pub] `public bool isPlayerInStorm`
- 1014 · [pub] `public bool isIndoorsCurrent = true`
**Свойства**

- 1032 · [pub] `public PlayerActionsLocal playerInput => ...`
- 1034 · [pub] `public static bool PermaDegrationOn {get}`
- 1046 · [pub] `public Vector3 LookPoint => ...`
- 1048 · [pub] `public vp_FPController vp_FPController {get}`
- 1057 · [pub] `public vp_FPCamera vp_FPCamera {get}`
- 1066 · [pub] `public vp_FPWeapon vp_FPWeapon {get}`
- 1075 · [pub] `public vp_PlayerEventHandler vp_PlayerEventHandler {get}`
- 1084 · [pub] `public ItemStack DragAndDropItem {get; set}`
- 1097 · [pub] `public PlayerMoveController MoveController => ...`
- 1099 · [pub] `public LocalPlayerUI PlayerUI => ...`
- 1101 · [pub] `public bool InAir {get; set}`
- 1117 · [pub] `public bool CameraRelativeMovement {get; set}`
- 1133 · [pub] `public virtual Vector2 OnValue_InputMoveVector {}`
- 1147 · [pub] `public virtual Vector2 OnValue_InputSmoothLook {}`
- 1161 · [pub] `public virtual Vector2 OnValue_InputRawLook {}`
- 1170 · [pub] `public virtual Vector3 OnValue_CameraLookDirection {}`
- 1179 · [pub] `public bool TPCameraCheckPassed => ...`
- 1181 · [pub] `public bool CancellingInventoryActions => ...`
- 1183 · [pub] `public virtual bool isAimingScoped {get}`
**Методы**

- 1207 · [priv] `public void checkedGetFPController()`
- 1236 · [pub] `public void ShowHoldingItemLayer(bool show)`
- 1251 · [pub] `public void MakeAttached(bool bAttached)`
- 1256 · [pub] `public bool IsOnLadder()`
- 1261 · [pub] `public void StartTPCameraLockTimer()`
- 1275 · [prot] `public override void Awake()`
- 1323 · [pub] `public override void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)`
- 1361 · [pub] `public void OnGamePrefChanged(EnumGamePrefs _enum)`
- 1369 · [pub] `public bool NACommand(List<string> args)`
- 1427 · [priv] `public PlayerEquippedSlots _GetNASlots()`
- 1433 · [priv] `public Transform _GetNAOutfit()`
- 1439 · [priv] `public void NAHelp()`
- 1453 · [priv] `public bool NAInit()`
- 1489 · [priv] `public bool NAListParts()`
- 1501 · [priv] `public bool NAListEquipment()`
- 1513 · [priv] `public bool NAEquip(string partName)`
- 1525 · [priv] `public bool NAUnEquip(string partName)`
- 1537 · [priv] `public bool NARotateX(string value)`
- 1549 · [priv] `public bool _IsEquipped(string partName)`
- 1560 · [pub] `public override void PostInit()`
- 1569 · [priv] `public void callInventoryChanged()`
- 1578 · [pub] `public override void OnAddedToWorld()`
- 1583 · [pub] `public override void OnEntityUnload()`
- 1617 · [pub] `public bool IsMoveStateStill()`
- 1630 · [priv] `public void SetMoveStateToDefault()`
- 1668 · [priv] `public void SetMoveState(MoveState _state, bool _isOverride = false)`
- 1863 · [priv] `public void SetMoveStateWeapon()`
- 1876 · [priv] `public void SetMoveStateWeaponDamping(float _stiffness, float _damping)`
- 1892 · [priv] `public bool IsMoveStateCrouch()`
- 1902 · [prot] `public override bool CalcIfSwimming()`
- 1921 · [priv] `public void SwimModeTick()`
- 1983 · [priv] `public bool IsSwimmingMoving()`
- 1989 · [pub] `public void SwimModeUpdateThrottle()`
- 2064 · [priv] `public void SwimModeStop()`
- 2081 · [prot] `public override void StartJumpSwimMotion()`
- 2086 · [pub] `public override void PhysicsPush(Vector3 forceVec, Vector3 forceWorldPos, bool affectLocalPlayerController = false)`
- 2101 · [prot] `public override void onSpawnStateChanged()`
- 2115 · [pub] `public override void MoveEntityHeaded(Vector3 _direction, bool _isDirAbsolute)`
- 2274 · [pub] `public void SetCameraAttachedToPlayer(bool _b, bool _lockCamera)`
- 2291 · [pub] `public bool IsCameraAttachedToPlayerOrScope()`
- 2296 · [priv] `public bool CheckNonSolidVertical(Vector3i blockPos, int maxY, int verticalSpace)`
- 2322 · [prot] `public override void updateTransform()`
- 2363 · [pub] `public override void SetRotation(Vector3 _rot)`
- 2376 · [pub] `public override void OnUpdatePosition(float _partialTicks)`
- 2432 · [prot] `public void UpdateDistanceTravelledAchievement(float distanceTravelled)`
- 2444 · [prot] `public override void updateSpeedForwardAndStrafe(Vector3 _dist, float _partialTicks)`
- 2472 · [pub] `public override void OnUpdateEntity()`
- 2536 · [pub] `public override void OnUpdateLive()`
- 2780 · [priv] `public void BlockRadiusEffectsTick()`
- 2811 · [pub] `public void BlockRadiusEffectsApply(Block _block, Vector3 _pos)`
- 2828 · [prot] `public override void HandleLootStageMaxCheck()`
- 2854 · [priv] `public bool canEntityMove()`
- 2869 · [priv] `public bool shouldPushOutOfBlock(int _x, int _y, int _z, bool pushOutOfTerrain)`
- 2888 · [priv] `public bool pushOutOfBlocks(float _x, float _y, float _z)`
- 2950 · [pub] `public override void Move(Vector3 _direction, bool _isDirAbsolute, float _velocity, float _maxVelocity)`
- 2955 · [pub] `public override void SetAlive()`
- 2972 · [prot] `public new void LateUpdate()`
- 3012 · [priv] `public void WorldBoundsUpdate()`
- 3035 · [pub] `public void UnderwaterCameraFrameUpdate()`
- 3075 · [pub] `public bool UnderwaterCameraCheck()`
- 3093 · [priv] `public bool UnderwaterCameraCheckPos(Vector3 pos)`
- 3105 · [pub] `public override bool IsHeadUnderwater()`
- 3110 · [prot] `public override void OnHeadUnderwaterStateChanged(bool _bUnderwater)`
- 3133 · [pub] `public override void SetDead()`
- 3139 · [priv] `public void CameraDOFInit()`
- 3144 · [priv] `public void CameraDOFFrameUpdate()`
- 3149 · [priv] `public HolsterState getCurrentHolsterState()`
- 3184 · [prot] `public override void Update()`
- 3374 · [pub] `public void AddSharedQuestEntry(NetPackageSharedQuest.SharedQuestData sqd)`
- 3379 · [pub] `public void HandleHordeEvent(AIDirector.HordeEvent msg)`
- 3398 · [pub] `public override void OnFired()`
- 3435 · [pub] `public int GetCrosshairOpenArea()`
- 3440 · [pub] `public Vector2 GetCrosshairPosition2D()`
- 3446 · [pub] `public Vector3 GetCrosshairPosition3D(float _z, float _attributeOffset2D, Vector3 _altStartPosition)`
- 3468 · [pub] `public override void OnHoldingItemChanged()`
- 3476 · [pub] `public override void SetModelLayer(int _layerId, bool force = false, string[] excludeTags = null)`
- 3500 · [pub] `public virtual void MoveByInput()`
- 3674 · [pub] `public void SwitchFirstPersonViewFromInput()`
- 3718 · [pub] `public void SwitchToPreferredCameraMode(bool _lerpPosition)`
- 3731 · [pub] `public void SetFirstPersonView(bool _bFirstPersonView, bool _bLerpPosition)`
- 3753 · [prot] `public override void switchModelView(EnumEntityModelView modelView)`
- 3766 · [pub] `public override void BeforePlayerRespawn(RespawnType _type)`
- 3787 · [pub] `public override void AfterPlayerRespawn(RespawnType _type)`
- 3885 · [pub] `public void SetupStartingItems()`
- 3896 · [pub] `public void AdjustItemsForSandboxOptions()`
- 3913 · [pub] `public override Vector3 GetCameraLook(float _t)`
- 3922 · [pub] `public override Ray GetLookRay()`
- 3944 · [pub] `public override Ray GetMeleeRay()`
- 3955 · [pub] `public override Vector3 GetLookVector()`
- 3964 · [pub] `public override Vector3 GetLookVector(Vector3 _altLookVector)`
- 3973 · [pub] `public static void CheckPos()`
- 3977 · [priv] `public void startDeathCamera()`
- 3993 · [priv] `public void StartSelfCamera()`
- 4000 · [priv] `public void SelfCameraFrameUpdate()`
- 4037 · [priv] `public void ClearScreenEffects()`
- 4045 · [pub] `public void ForceCancelReload()`
- 4064 · [pub] `public void CancelInventoryActionsNow(bool holsterWeapon)`
- 4083 · [pub] `public IEnumerator CancelInventoryActions(Action cancelCallback, bool holsterWeapon)`
- 4117 · [pub] `public bool IsReloading()`
- 4132 · [pub] `public override void OnEntityDeath()`
- 4149 · [pub] `public override void OnDeathUpdate()`
- 4171 · [priv] `public void FrameUpdateCamera()`
- 4271 · [pub] `public void RefreshDrivingCameraPositions()`
- 4279 · [prot] `public override void UpdateCameraFOV(bool _bLerpPosition)`
- 4311 · [pub] `public bool TryUpdateCameraDistanceMultiplier(float amount)`
- 4355 · [priv] `public void ThirdPersonLineOfSightCheck()`
- 4375 · [pub] `public bool IsCameraFacingCharacter()`
- 4384 · [pub] `public override int GetCameraFOV()`
- 4393 · [pub] `public override void PhysicsResume(Vector3 pos, float rotY)`
- 4402 · [pub] `public override void OnRagdoll(bool isActive)`
- 4426 · [pub] `public override int DamageEntity(DamageSource _damageSource, int _strength, bool _criticalHit, float impulseScale = 1f)`
- 4436 · [priv] `public IEnumerator shakeCamera(Vector3 _direction, float time, float strength, float speed = 1f)`
- 4446 · [pub] `public override void Kill(DamageResponse _dmResponse)`
- 4459 · [pub] `public override void SetPosition(Vector3 _pos, bool _bUpdatePhysics = true)`
- 4479 · [pub] `public override void Respawn(RespawnType _reason)`
- 4507 · [pub] `public void TeleportToPosition(Vector3 _pos, bool _onlyIfNotFlying = false, Vector3? _viewDirection = null)`
- 4521 · [priv] `public IEnumerator setVerticalPosition(Vector3 _pos, Vector3? _viewDirection)`
- 4543 · [pub] `public void SetControllable(bool _b)`
- 4551 · [pub] `public void NotifySneakDamage(float multiplier)`
- 4557 · [pub] `public void NotifyDamageMultiplier(float multiplier)`
- 4563 · [pub] `public override void EnableCamera(bool _b)`
- 4568 · [pub] `public override bool IsAttackValid()`
- 4573 · [pub] `public override bool IsAimingGunPossible()`
- 4586 · [pub] `public override bool IsDrawMapIcon()`
- 4591 · [pub] `public override bool IsMapIconBlinking()`
- 4596 · [pub] `public override bool CanMapIconBeSelected()`
- 4601 · [pub] `public override Color GetMapIconColor()`
- 4606 · [pub] `public override int GetLayerForMapIcon()`
- 4611 · [priv] `public bool BreakLeg(float chance)`
- 4622 · [priv] `public bool FractureLeg(float chance)`
- 4628 · [priv] `public bool SprainLeg(float chance)`
- 4638 · [priv] `public bool HasBrokenLeg()`
- 4644 · [priv] `public bool HasFracturedLeg()`
- 4650 · [priv] `public bool HasSprainedLeg()`
- 4656 · [pub] `public override float GetSpeedModifier()`
- 4661 · [prot] `public void FallImpact(float speed)`
- 4701 · [pub] `public override void BuffAdded(BuffValue _buff)`
- 4709 · [pub] `public override void CopyPropertiesFromEntityClass()`
- 4719 · [prot] `public override void dropItemOnDeath()`
- 4727 · [pub] `public void dropItemOnQuit()`
- 4732 · [pub] `public override void SetDroppedBackpackPositions(List<Vector3i> _positions)`
- 4773 · [prot] `public void removeItemsOnDeath()`
- 4859 · [prot] `public void degradeItemsOnDeath()`
- 4960 · [prot] `public void dropBackpack(bool _isDying)`
- 5076 · [priv] `public void HandleRemoveRandomItems(Bag bag)`
- 5089 · [priv] `public void HandleRemoveRandomItems(Inventory inventory)`
- 5102 · [priv] `public void HandleRemoveRandomItems(Equipment equipment)`
- 5115 · [prot] `public bool ShouldRemoveEquipmentOnDeath(DropOption dropOption)`
- 5125 · [pub] `public override int AttachToEntity(Entity _other, int slot = -1)`
- 5160 · [pub] `public override void Detach()`
- 5182 · [pub] `public override void ProcessDamageResponseLocal(DamageResponse _dmResponse)`
- 5191 · [pub] `public override bool CanUpdateEntity()`
- 5200 · [pub] `public override void OnHUD()`
- 5246 · [pub] `public void ForceBloodSplatter()`
- 5252 · [prot] `public virtual void guiDrawOverlayTextures(NGuiWdwInGameHUD _guiInGame, bool bModalWindowOpen)`
- 5324 · [priv] `public float CrosshairAlpha(NGuiWdwInGameHUD _guiInGame)`
- 5330 · [prot] `public virtual void guiDrawCrosshair(NGuiWdwInGameHUD _guiInGame, bool bModalWindowOpen)`
- 5487 · [pub] `public static void DrawDynamicCrosshair(float centerX, float centerY, float openAreaX, float openAreaY, float length, float thicknessMultiplier, float crosshairOpaci`
- 5514 · [priv] `public void ShelterFrameUpdate()`
- 5584 · [priv] `public void ShelterCheckSkyUp()`
- 5603 · [priv] `public void ShelterCheckSkyDiagonal()`
- 5623 · [priv] `public void ShelterCheckSides()`
- 5661 · [pub] `public void WeatherStatusFrameUpdate()`
- 5724 · [priv] `public void WeatherStatusTick()`
- 5756 · [priv] `public void WeatherBuffUpdate()`
- 5773 · [pub] `public void OnWeatherGodModeChanged(bool _oldValue, bool _newValue)`
- 5781 · [prot] `public override void onNewBiomeEntered(BiomeDefinition _biome)`
- 5805 · [pub] `public void ResetBiomeWeatherOnDeath()`
- 5814 · [pub] `public override float GetWetnessRate()`
- 5825 · [pub] `public SpawnPosition GetSpawnPoint()`
- 5834 · [pub] `public override void AddUIHarvestingItem(ItemStack itemStack, bool _bAddOnlyIfNotExisting = false)`
- 5839 · [pub] `public override Vector3 GetDropPosition()`
- 5850 · [pub] `public bool CheckSpawnPointStillThere()`
- 5868 · [pub] `public void RemoveSpawnPoints(bool showTooltip = true)`
- 5878 · [pub] `public void EmptyBackpackAndToolbelt()`
- 5884 · [pub] `public void EmptyBackpack()`
- 5889 · [pub] `public void EmptyToolbelt(int start = -1, int end = -1)`
- 5905 · [pub] `public void EmptyEquipment(bool keepOnDeathItems)`
- 5917 · [priv] `public void HandleMapObjects(bool usePersistantBackpackPositions)`
- 5937 · [prot] `public override void AnalyticsSendDeath(DamageResponse _dmResponse)`
- 5969 · [pub] `public AutoMove EnableAutoMove(bool _enable)`
- 5982 · [pub] `public void TryCancelChargedAction()`
- 5992 · [pub] `public bool TryAddRecoveryPosition(Vector3i _position)`
- 6019 · [pub] `public void GiveExp(CraftCompleteData data)`
- 6030 · [priv] `public void OnGUI()`
- 6036 · [pub] `public override void PlayStepSound(float _volume)`
- 6044 · [pub] `public void HolsterWeapon(bool holster)`
- 6053 · [priv] `public void refreshHolsterState()`
- 6059 · [pub] `public eTPCameraCheckResult CharacterCameraAngleValid()`
- 6076 · [pub] `public void UpdateRespawn()`
- 6097 · [pub] `public void OnTeleportRespawnCompleted()`
- 6108 · [pub] `public void UpdateRespawnOutcomeWatch()`
- 6126 · [priv] `public void ReportFellThroughOutcome(string outcome, float respawnSeconds)`
- 6175 · [pub] `public void LogFellThroughWorldDebugInfo()`
- 6197 · [pub] `public void ClearMovementInputs()`
- 6206 · [pub] `public void RequestToSpawnEntityServer(EntityCreationData ecd, Action<Entity> callback, bool blocksCollect)`
- 6219 · [pub] `public void HandleRequestedEntitySpawn(Guid guid, Entity entity)`
- 6228 · [prot] `public override bool grabDisabled()`

### PlayerDataFile

`src/PlayerDataFile.cs:7-890` · 884 LOC · class · база: — · домен PLAYER_LOCAL

Сохранение/загрузка данных игрока (ToPlayer/FromPlayer, Load/Save, сетевые Read/Write)

**Поля**

- 9 · [pub] `public static string EXT = "ttp"`
- 11 · [priv] `public const int cFileVersion = 62`
- 14 · [pub] `public bool bLoaded`
- 16 · [pub] `public bool bModifiedSinceLastSave`
- 18 · [pub] `public EntityCreationData ecd = new EntityCreationData()`
- 20 · [pub] `public MemoryStream inventoryData = new MemoryStream(0)`
- 22 · [pub] `public MemoryStream bagData = new MemoryStream(0)`
- 24 · [pub] `public MemoryStream equipmentData = new MemoryStream(0)`
- 26 · [pub] `public ItemStack dragAndDropItem = new ItemStack()`
- 28 · [pub] `public List<Vector3i> spawnPoints = new List<Vector3i>()`
- 30 · [pub] `public long selectedSpawnPointKey`
- 32 · [pub] `public HashSet<string> alreadyCraftedList = new HashSet<string>()`
- 34 · [pub] `public List<string> unlockedRecipeList = new List<string>()`
- 36 · [pub] `public List<string> favoriteRecipeList = new List<string>()`
- 38 · [pub] `public SpawnPosition lastSpawnPosition = SpawnPosition.Undef`
- 40 · [pub] `public List<OwnedEntityData> ownedEntities = new List<OwnedEntityData>()`
- 42 · [pub] `public int playerKills`
- 44 · [pub] `public int zombieKills`
- 46 · [pub] `public int deaths`
- 48 · [pub] `public int score`
- 50 · [pub] `public int id = -1`
- 52 · [pub] `public Vector3i markerPosition`
- 54 · [pub] `public bool markerHidden`
- 56 · [pub] `public bool bCrouchedLocked`
- 58 · [pub] `public CraftingData craftingData = new CraftingData()`
- 60 · [pub] `public int deathUpdateTime`
- 62 · [pub] `public bool bDead`
- 64 · [pub] `public float distanceWalked`
- 66 · [pub] `public uint totalItemsCrafted`
- 68 · [pub] `public float longestLife`
- 70 · [pub] `public float currentLife`
- 72 · [pub] `public float totalTimePlayed`
- 74 · [pub] `public ulong gameStageBornAtWorldTime = ulong.MaxValue`
- 76 · [pub] `public MemoryStream progressionData = new MemoryStream(0)`
- 84 · [pub] `public WaypointCollection waypoints = new WaypointCollection()`
- 86 · [pub] `public QuestJournal questJournal = new QuestJournal()`
- 91 · [pub] `public ChallengeJournal challengeJournal = new ChallengeJournal()`
- 93 · [pub] `public Vector3i rentedVMPosition = Vector3i.zero`
- 95 · [pub] `public ulong rentalEndTime`
- 97 · [pub] `public int rentalEndDay`
- 99 · [pub] `public List<ushort> favoriteCreativeStacks = new List<ushort>()`
- 101 · [pub] `public List<string> favoriteShapes = new List<string>()`
**Методы**

- 106 · [pub] `public void ToPlayer(EntityPlayer _player, StreamModeRead _eStreamMode)`
- 232 · [pub] `public void SetInventoryFrom(EntityPlayer _player, StreamModeWrite _eStreamMode)`
- 248 · [pub] `public void FromPlayer(EntityPlayer _player, StreamModeWrite _eStreamMode = StreamModeWrite.Persistency)`
- 313 · [pub] `public void ToggleWaypointHiddenStatus(NavObject nav)`
- 322 · [pub] `public void Load(string _dir, string _playerName)`
- 368 · [pub] `public void ReadNetwork(PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 374 · [priv] `public void Read(PooledBinaryReader _br, uint _version, StreamModeRead _eStreamMode)`
- 761 · [pub] `public void Save(string _dir, string _playerId)`
- 803 · [pub] `public void WriteNetwork(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 809 · [priv] `public void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 886 · [pub] `public static bool Exists(string _dir, string _playerName)`

### PersistentPlayerList

`src/PersistentPlayerList.cs:7-488` · 482 LOC · class · база: — · домен PLAYER_LOCAL

Постоянные данные игроков (land claim, события, имена)

**Конструкторы**

- 27 · [pub] `public PersistentPlayerList()`
**Поля**

- 10 · [pub] `public const int cCurrentXmlVersion = 1`
- 12 · [pub] `public ObservableDictionary<PlatformUserIdentifierAbs, PersistentPlayerData> Players`
- 14 · [pub] `public Dictionary<int, PersistentPlayerData> EntityToPlayerMap`
- 16 · [pub] `public Dictionary<PlatformUserIdentifierAbs, int> PlayerToEntityMap`
- 21 · [pub] `public Dictionary<Vector3i, PersistentPlayerData> m_lpBlockMap`
- 23 · [pub] `public readonly AllyStore Allies`
**Методы**

- 40 · [pub] `public void HandlePlayerDetailsUpdate(IPlatformUserData platformUserData, string name)`
- 48 · [pub] `public void PlaceLandProtectionBlock(Vector3i pos, PlatformUserIdentifierAbs owner)`
- 65 · [priv] `public void RemoveExtraLandClaims(PersistentPlayerData owner)`
- 86 · [pub] `public void RemoveLandProtectionBlock(Vector3i pos)`
- 105 · [pub] `public PersistentPlayerData GetLandProtectionBlockOwner(Vector3i pos)`
- 111 · [pub] `public void AddPlayerEventHandler(PersistentPlayerData.PlayerEventHandler handler)`
- 120 · [pub] `public void RemovePlayerEventHandler(PersistentPlayerData.PlayerEventHandler handler)`
- 125 · [pub] `public void DispatchPlayerEvent(PersistentPlayerData player, PersistentPlayerData otherPlayer, EnumPersistentPlayerDataReason reason)`
- 136 · [pub] `public PersistentPlayerData GetPlayerDataFromEntityID(int _entityId)`
- 145 · [pub] `public EntityPlayer GetEntityPlayerFromUserId(PlatformUserIdentifierAbs _userIdentifier)`
- 154 · [pub] `public PersistentPlayerData GetPlayerData(PlatformUserIdentifierAbs _userIdentifier)`
- 167 · [pub] `public PersistentPlayerData CreatePlayerData(PlatformUserIdentifierAbs _primaryId, PlatformUserIdentifierAbs _nativeId, string _playerName, EPlayGroup _playGroup)`
- 176 · [pub] `public void UnmapPlayer(PlatformUserIdentifierAbs _userIdentifier)`
- 187 · [pub] `public void MapPlayer(PersistentPlayerData ppd)`
- 196 · [pub] `public void AutoFixNameCollisions()`
- 214 · [priv] `public void NameCollisionEvent(object _sender, DictionaryChangedEventArgs<PlatformUserIdentifierAbs, PersistentPlayerData> _entry)`
- 220 · [pub] `public void FixNameCollisions(string _name)`
- 267 · [pub] `public void SetPlayerData(PersistentPlayerData ppData)`
- 285 · [pub] `public PersistentPlayerList NetworkCloneRelevantForPlayer()`
- 307 · [pub] `public bool CleanupPlayers()`
- 342 · [pub] `public void SpawnPointRemoved(Vector3i _pos)`
- 354 · [pub] `public void SavePersistentPlayerData()`
- 362 · [pub] `public void Write(PooledBinaryWriter stream)`
- 380 · [pub] `public static PersistentPlayerList Read(PooledBinaryReader stream)`
- 404 · [pub] `public static PersistentPlayerList ReadXML(string filePath)`
- 470 · [pub] `public void Write(string filePath)`
- 484 · [pub] `public void Destroy()`

### Progression

`src/Progression.cs:10-763` · 754 LOC · class · база: — · домен PROGRESSION

Прогрессия игрока: уровень/опыт/очки навыков, ProgressionValues, AddLevelExp, SpendSkillPoints, источник пассивок (ModifyValue)

**Конструкторы**

- 104 · [pub] `public Progression()`
- 109 · [pub] `public Progression(EntityAlive _parent)`
**Поля**

- 43 · [pub] `public const byte cVersion = 3`
- 45 · [pub] `public static int BaseExpToLevel`
- 47 · [pub] `public static int ClampExpCostAtLevel`
- 49 · [pub] `public static float ExpMultiplier`
- 51 · [pub] `public static int MaxLevel`
- 53 · [pub] `public static int SkillPointsPerLevelXML`
- 55 · [pub] `public static int SkillPointsGainRate`
- 57 · [pub] `public static int SkillPointsPerLevel`
- 59 · [pub] `public static float SkillPointMultiplier`
- 61 · [pub] `public static Dictionary<string, ProgressionClass> ProgressionClasses`
- 63 · [priv] `public static DictionaryNameIdMapping ProgressionNameIds = new DictionaryNameIdMapping()`
- 66 · [pub] `public bool bProgressionStatsChanged`
- 68 · [pub] `public int ExpToNextLevel`
- 70 · [pub] `public int ExpDeficit`
- 72 · [pub] `public int Level = 1`
- 74 · [pub] `public int SkillPoints`
- 76 · [pub] `public static float XPGain = 1f`
- 99 · [pub] `public static ShowXPTypes ShowXPType = ShowXPTypes.All`
**Методы**

- 116 · [pub] `public Dictionary<int, ProgressionValue> GetDict()`
- 121 · [pub] `public static int CalcId(string _name)`
- 126 · [pub] `public ProgressionValue GetProgressionValue(int _id)`
- 131 · [prot] `public float getLevelFloat()`
- 137 · [prot] `public int getExpForLevel(float _level)`
- 143 · [pub] `public int GetLevel()`
- 148 · [pub] `public int GetExpForNextLevel()`
- 153 · [pub] `public float GetLevelProgressPercentage()`
- 158 · [pub] `public void ModifyValue(PassiveEffects _effect, ref float _baseVal, ref float _percVal, FastTags<TagGroup.Global> _tags)`
- 170 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, P`
- 190 · [pub] `public void Update()`
- 204 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _params)`
- 218 · [pub] `public int AddLevelExp(int _exp, string _cvarXPName = "_xpOther", XPTypes _xpType = XPTypes.Other, bool useBonus = true, bool notifyUI = true, int _instigatorID = -1`
- 287 · [pub] `public void OnDeath()`
- 291 · [pub] `public void AddXPDeficit()`
- 301 · [pub] `public void OnRespawnFromDeath()`
- 318 · [priv] `public void AddLevelExpRecursive(int exp, string _cvarXPName, bool notifyUI = true)`
- 374 · [pub] `public void SpendSkillPoints(int _points, string _progressionName)`
- 407 · [pub] `public ProgressionValue GetProgressionValue(string _progressionName)`
- 412 · [pub] `public void GetPerkList(List<ProgressionValue> perkList, string _skillName)`
- 425 · [priv] `public void addProgressionCurrency(int _currencyAmount, ProgressionValue _pv)`
- 458 · [pub] `public byte[] ToBytes(bool _IsNetwork = false)`
- 470 · [pub] `public void Write(BinaryWriter _bw, bool _IsNetwork = false)`
- 485 · [pub] `public static Progression FromBytes(byte[] data, EntityAlive _parent)`
- 503 · [pub] `public static Progression Read(BinaryReader _br, EntityAlive _parent)`
- 542 · [priv] `public void SetupData()`
- 595 · [pub] `public void ClearProgressionClassLinks()`
- 608 · [pub] `public static void Cleanup()`
- 616 · [pub] `public void ResetProgression(bool _resetSkills = true, bool _resetBooks = false, bool _resetCrafting = false, string _source = null)`
- 715 · [pub] `public void RefreshPerks(string attribute)`
- 728 · [pub] `public void UpdateForSandbox()`
- 739 · [pub] `public int GetAllTimeSkillPointSpent()`

### ProgressionClass

`src/ProgressionClass.cs:4-712` · 709 LOC · class · база: — · домен PROGRESSION

Определение атрибута/навыка/перка/книги из progression.xml (Effects, уровни, требования)

**Конструкторы**

- 519 · [pub] `public ProgressionClass(string _name)`
**Поля**

- 378 · [pub] `public readonly string Name`
- 380 · [pub] `public readonly FastTags<TagGroup.Global> NameTag`
- 382 · [pub] `public float ParentMaxLevelRatio = 1f`
- 384 · [pub] `public string NameKey`
- 386 · [pub] `public string DescKey`
- 388 · [pub] `public string LongDescKey`
- 390 · [pub] `public string Icon`
- 392 · [pub] `public int MinLevel`
- 394 · [pub] `public int MaxLevel`
- 396 · [pub] `public int BaseCostToLevel`
- 398 · [pub] `public float CostMultiplier`
- 400 · [pub] `public bool Hidden`
- 402 · [pub] `public int[] OverrideCost`
- 404 · [pub] `public bool Enabled = true`
- 406 · [pub] `public DisplayTypes DisplayType`
- 408 · [pub] `public MinEffectController Effects`
- 413 · [pub] `public readonly List<ProgressionClass> Children = new List<ProgressionClass>()`
- 415 · [pub] `public string ParentName`
- 417 · [pub] `public ProgressionType Type`
- 422 · [pub] `public List<DisplayData> DisplayDataList`
**Свойства**

- 424 · [pub] `public bool IsBookGroup => ...`
- 426 · [pub] `public bool IsBook => ...`
- 428 · [pub] `public ProgressionCurrencyType CurrencyType => ...`
- 436 · [pub] `public ProgressionClass Parent {get}`
- 452 · [pub] `public bool IsPerk => ...`
- 454 · [pub] `public bool IsSkill => ...`
- 456 · [pub] `public bool IsAttribute => ...`
- 458 · [pub] `public bool IsCrafting => ...`
- 460 · [pub] `public float ListSortOrder {get; set}`
**Методы**

- 480 · [pub] `public bool ValidDisplay(DisplayTypes displayType)`
- 499 · [pub] `public DisplayData AddDisplayData(string _item, int[] _qualityStarts, string[] _customIcon, string[] _customIconTint, string[] _customName, bool _customHasQuality)`
- 530 · [pub] `public void ModifyValue(EntityAlive _ea, ProgressionValue _pv, PassiveEffects _effect, ref float _base_value, ref float _perc_value, FastTags<TagGroup.Global> _tags `
- 538 · [pub] `public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, E`
- 546 · [pub] `public bool HasEvents()`
- 555 · [pub] `public void FireEvent(MinEventTypes _eventType, MinEventParams _params)`
- 563 · [priv] `public static bool canRun(RequirementGroup Requirements, MinEventParams _params)`
- 569 · [pub] `public LevelRequirement GetRequirementsForLevel(int _level)`
- 582 · [pub] `public void AddLevelRequirement(LevelRequirement _lr)`
- 587 · [pub] `public void PostInit()`
- 592 · [pub] `public static int GetCalculatedMaxLevel(EntityAlive _ea, ProgressionValue _pv)`
- 634 · [pub] `public int CalculatedCostForLevel(int _level)`
- 647 · [pub] `public float GetPercentThisLevel(ProgressionValue _pv)`
- 665 · [pub] `public void HandleCheckCrafting(EntityPlayerLocal _player, int _oldLevel, int _newLevel)`
- 681 · [pub] `public void UpdateForSandbox()`
- 708 · [pub] `public override string ToString()`

### ProgressionValue

`src/ProgressionValue.cs:4-185` · 182 LOC · class · база: — · домен PROGRESSION

Уровень конкретного навыка у игрока

**Конструкторы**

- 125 · [pub] `public ProgressionValue()`
- 129 · [pub] `public ProgressionValue(string _name)`
**Поля**

- 6 · [priv] `public const byte Version = 1`
**Свойства**

- 27 · [pub] `public string Name => ...`
- 29 · [pub] `public ProgressionClass ProgressionClass {get}`
- 41 · [pub] `public int CostForNextLevel {get; set}`
- 60 · [pub] `public int Level {get; set}`
- 93 · [pub] `public float PercToNextLevel => ...`
**Методы**

- 95 · [pub] `public float GetCalculatedLevel(EntityAlive _ea)`
- 134 · [pub] `public int CalculatedLevel(EntityAlive _ea)`
- 139 · [pub] `public int CalculatedMaxLevel(EntityAlive _ea)`
- 144 · [pub] `public bool IsLocked(EntityAlive _ea)`
- 149 · [pub] `public void ClearProgressionClassLink()`
- 154 · [pub] `public bool CanPurchase(EntityAlive _ea, int _level)`
- 163 · [pub] `public void CopyFrom(ProgressionValue _pv)`
- 170 · [pub] `public void Read(BinaryReader _reader)`
- 178 · [pub] `public void Write(BinaryWriter _writer, bool _IsNetwork)`

### Block

`src/Block.cs:8-3931` · 3924 LOC · class · база: — · домен BLOCKS

База блоков (blocks.xml): Properties, Shape, Material, OnBlock* колбэки (placed/removed/damaged/activated), GetBlockName, drops, HasTag; статика Block.list/nameToBlock

**Конструкторы**

- 1119 · [pub] `public Block()`
**Поля**

- 256 · [pub] `public const int cAirId = 0`
- 258 · [pub] `public const int cTerrainStartId = 1`
- 260 · [pub] `public const int cTerrainEndId = 239`
- 262 · [pub] `public const int cTerrainIdCount = 239`
- 264 · [pub] `public const int cWaterId = 240`
- 266 · [pub] `public const int cWaterPOIId = 241`
- 268 · [pub] `public const int cWaterDataId = 242`
- 270 · [pub] `public const int cGeneralStartId = 256`
- 272 · [pub] `public static int MAX_BLOCKS = 65536`
- 274 · [pub] `public static int ItemsStartHere = MAX_BLOCKS`
- 276 · [pub] `public static bool FallInstantly = false`
- 278 · [pub] `public const int BlockFaceDrawn_Top = 1`
- 280 · [pub] `public const int BlockFaceDrawn_Bottom = 2`
- 282 · [pub] `public const int BlockFaceDrawn_North = 4`
- 284 · [pub] `public const int BlockFaceDrawn_West = 8`
- 286 · [pub] `public const int BlockFaceDrawn_South = 16`
- 288 · [pub] `public const int BlockFaceDrawn_East = 32`
- 290 · [pub] `public const int BlockFaceDrawn_AllORD = 63`
- 292 · [pub] `public const int BlockFaceDrawn_All = 255`
- 294 · [pub] `public static float cWaterLevel = 62.88f`
- 296 · [pub] `public static string PropCanPickup = "CanPickup"`
- 298 · [prot] `public static string PropPickupTarget = "PickupTarget"`
- 301 · [prot] `public static string PropPickupSource = "PickupSource"`
- 304 · [pub] `public static string PropPlaceAltBlockValue = "PlaceAltBlockValue"`
- 306 · [prot] `public static string PropPlaceShapeCategories = "ShapeCategories"`
- 309 · [pub] `public static string PropSiblingBlock = "SiblingBlock"`
- 311 · [prot] `public static string PropFuelValue = "FuelValue"`
- 314 · [prot] `public static string PropWeight = "Weight"`
- 317 · [prot] `public static string PropCanMobsSpawnOn = "CanMobsSpawnOn"`
- 320 · [prot] `public static string PropCanPlayersSpawnOn = "CanPlayersSpawnOn"`
- 323 · [prot] `public static string PropIndexName = "IndexName"`
- 326 · [prot] `public static string PropCanBlocksReplace = "CanBlocksReplace"`
- 329 · [prot] `public static string PropCanDecorateOnSlopes = "CanDecorateOnSlopes"`
- 332 · [prot] `public static string PropSlopeMax = "SlopeMax"`
- 335 · [prot] `public static string PropIsProp = "IsProp"`
- 338 · [prot] `public static string PropIsTerrainDecoration = "IsTerrainDecoration"`
- 341 · [prot] `public static string PropIsDecoration = "IsDecoration"`
- 344 · [prot] `public static string PropDistantDecoration = "IsDistantDecoration"`
- 347 · [prot] `public static string PropBigDecorationRadius = "BigDecorationRadius"`
- 350 · [prot] `public static string PropSmallDecorationRadius = "SmallDecorationRadius"`
- 353 · [prot] `public static string PropGndAlign = "GndAlign"`
- 356 · [prot] `public static string PropIgnoreKeystoneOverlay = "IgnoreKeystoneOverlay"`
- 359 · [pub] `public static string PropUpgradeBlockClass = "UpgradeBlock"`
- 361 · [pub] `public static string PropUpgradeBlockToBlock = "ToBlock"`
- 363 · [pub] `public static string PropUpgradeBlockItemCount = "ItemCount"`
- 365 · [pub] `public static string PropDowngradeBlock = "DowngradeBlock"`
- 367 · [prot] `public static string PropLPScale = "LPHardnessScale"`
- 370 · [prot] `public static string PropMapColor = "MapColor"`
- 373 · [prot] `public static string PropMapColor2 = "MapColor2"`
- 376 · [prot] `public static string PropGroupName = "Group"`
- 379 · [pub] `public static string PropCustomIcon = "CustomIcon"`
- 381 · [prot] `public static string PropCustomIconTint = "CustomIconTint"`
- 384 · [prot] `public static string PropPlacementWireframe = "PlacementWireframe"`
- 387 · [pub] `public static string PropMultiBlockDim = "MultiBlockDim"`
- 389 · [pub] `public static string PropOversizedBounds = "OversizedBounds"`
- 391 · [prot] `public static string PropTerrainAlignment = "TerrainAlignment"`
- 394 · [pub] `public static string PropMultiBlockLayer = "MultiBlockLayer"`
- 396 · [pub] `public static string PropMultiBlockLayer0 = "MultiBlockLayer0"`
- 398 · [pub] `public static string PropDisableCover = "DisableCover"`
- 400 · [prot] `public static string PropIsPlant = "IsPlant"`
- 403 · [prot] `public static string PropHeatMapStrength = "HeatMapStrength"`
- 406 · [prot] `public static string PropFallDamage = "FallDamage"`
- 409 · [prot] `public static string PropBuffsWhenWalkedOn = "BuffsWhenWalkedOn"`
- 412 · [prot] `public static string PropRadiusEffect = "ActiveRadiusEffects"`
- 415 · [prot] `public static string PropCount = "Count"`
- 418 · [prot] `public static string PropAllowAllRotations = "AllowAllRotations"`
- 421 · [prot] `public static string PropActivationDistance = "ActivationDistance"`
- 424 · [prot] `public static string PropPlacementDistance = "PlacementDistance"`
- 427 · [prot] `public static string PropIsReplaceRandom = "IsReplaceRandom"`
- 430 · [prot] `public static string PropCraftExpValue = "CraftComponentExpValue"`
- 433 · [prot] `public static string PropCraftTimeValue = "CraftComponentTimeValue"`
- 436 · [prot] `public static string PropLootExpValue = "LootExpValue"`
- 439 · [prot] `public static string PropDestroyExpValue = "DestroyExpValue"`
- 442 · [prot] `public static string PropParticleOnDeath = "ParticleOnDeath"`
- 445 · [prot] `public static string PropPlaceExpValue = "PlaceExpValue"`
- 448 · [prot] `public static string PropUpgradeExpValue = "UpgradeExpValue"`
- 451 · [prot] `public static string PropEconomicValue = "EconomicValue"`
- 454 · [prot] `public static string PropEconomicSellScale = "EconomicSellScale"`
- 457 · [prot] `public static string PropEconomicBundleSize = "EconomicBundleSize"`
- 460 · [prot] `public static string PropSellableToTrader = "SellableToTrader"`
- 463 · [prot] `public static string PropTraderStageTemplate = "TraderStageTemplate"`
- 466 · [pub] `public static string PropResourceScale = "ResourceScale"`
- 468 · [pub] `public static string PropMaxDamage = "MaxDamage"`
- 470 · [prot] `public static string PropStartDamage = "StartDamage"`
- 473 · [prot] `public static string PropStage2Health = "Stage2Health"`
- 476 · [prot] `public static string PropDamage = "Damage"`
- 479 · [prot] `public static string PropExplosionAffected = "ExplosionAffected"`
- 482 · [pub] `public static string PropDescriptionKey = "DescriptionKey"`
- 484 · [prot] `public static string PropActionSkillGroup = "ActionSkillGroup"`
- 487 · [prot] `public static string PropCraftingSkillGroup = "CraftingSkillGroup"`
- 490 · [prot] `public static string PropShowModelOnFall = "ShowModelOnFall"`
- 493 · [prot] `public static string PropLightOpacity = "LightOpacity"`
- 496 · [prot] `public static string PropHarvestOverdamage = "HarvestOverdamage"`
- 499 · [pub] `public static string PropTintColor = "TintColor"`
- 501 · [pub] `public static string PropCreativeMode = "CreativeMode"`
- 503 · [pub] `public static string PropFilterTag = "FilterTags"`
- 505 · [pub] `public static string PropTag = "Tags"`
- 507 · [pub] `public static string PropCreativeSort1 = "SortOrder1"`
- 509 · [pub] `public static string PropCreativeSort2 = "SortOrder2"`
- 511 · [pub] `public static string PropDisplayType = "DisplayType"`
- 513 · [pub] `public static string PropUnlockedBy = "UnlockedBy"`
- 515 · [pub] `public static string PropNoScrapping = "NoScrapping"`
- 517 · [pub] `public static string PropVehicleHitScale = "VehicleHitScale"`
- 519 · [pub] `public static string PropItemTypeIcon = "ItemTypeIcon"`
- 521 · [pub] `public static string PropAutoShape = "AutoShape"`
- 523 · [pub] `public static string PropBlockAddedEvent = "AddedEvent"`
- 525 · [pub] `public static string PropBlockDestroyedEvent = "DestroyedEvent"`
- 527 · [pub] `public static string PropBlockDowngradeEvent = "DowngradeEvent"`
- 529 · [pub] `public static string PropBlockDowngradedToEvent = "DowngradedToEvent"`
- 531 · [pub] `public static string PropIsTemporaryBlock = "IsTemporaryBlock"`
- 533 · [pub] `public static string PropRefundOnUnload = "RefundOnUnload"`
- 535 · [pub] `public static string PropSoundPickup = "SoundPickup"`
- 537 · [pub] `public static string PropSoundPlace = "SoundPlace"`
- 539 · [pub] `public static string PropSoundHitAdditional = "SoundHitAdditional"`
- 541 · [pub] `public static string PropCustomCommandName = "CustomCommandName"`
- 543 · [pub] `public static string PropCustomCommandIcon = "CustomCommandIcon"`
- 545 · [pub] `public static string PropCustomCommandIconColor = "CustomCommandIconColor"`
- 547 · [pub] `public static string PropCustomCommandEvent = "CustomCommandEvent"`
- 549 · [pub] `public static string PropCustomCommandActivateTime = "CustomCommandActivateTime"`
- 551 · [pub] `public static NameIdMapping nameIdMapping`
- 553 · [pub] `public static byte[] fullMappingDataForClients`
- 555 · [priv] `public static Dictionary<string, Block> nameToBlock`
- 558 · [priv] `public static Dictionary<string, Block> nameToBlockCaseInsensitive`
- 561 · [priv] `public static Dictionary<string, string[]> groupNameStringToGroupNames`
- 564 · [priv] `public static HashSet<string> autoShapeMaterials`
- 567 · [pub] `public static Block[] list`
- 569 · [pub] `public static DynamicPropertiesCache PropertiesCache`
- 571 · [pub] `public static string defaultBlockDescriptionKey = ""`
- 573 · [pub] `public int blockID`
- 578 · [pub] `public BlockShape shape`
- 580 · [pub] `public int BlockingType`
- 582 · [pub] `public BlockValue SiblingBlock`
- 584 · [pub] `public BlockTags BlockTag`
- 586 · [pub] `public BlockPlacement BlockPlacementHelper`
- 588 · [pub] `public bool CanBlocksReplace`
- 590 · [pub] `public float LPHardnessScale`
- 592 · [pub] `public float MovementFactor`
- 594 · [pub] `public bool CanPickup`
- 596 · [pub] `public string PickedUpItemValue`
- 598 · [pub] `public string PickupTarget`
- 600 · [pub] `public string PickupSource`
- 602 · [pub] `public byte BlocksMovement`
- 604 · [pub] `public int FuelValue`
- 606 · [pub] `public DataItem<int> Weight`
- 608 · [pub] `public bool CanMobsSpawnOn`
- 610 · [pub] `public bool CanPlayersSpawnOn`
- 612 · [pub] `public string IndexName`
- 614 · [pub] `public bool CanDecorateOnSlopes`
- 616 · [pub] `public float SlopeMaxCos`
- 618 · [pub] `public bool IsProp`
- 620 · [pub] `public bool IsTerrainDecoration`
- 622 · [pub] `public bool IsDecoration`
- 624 · [pub] `public bool IsDistantDecoration`
- 626 · [pub] `public int BigDecorationRadius`
- 628 · [pub] `public int SmallDecorationRadius`
- 630 · [pub] `public float GroundAlignDistance`
- 632 · [pub] `public bool IgnoreKeystoneOverlay`
- 634 · [pub] `public bool IsLimited`
- 636 · [pub] `public const int cPathScan = -1`
- 638 · [pub] `public const int cPathSolid = 1`
- 640 · [pub] `public int PathType`
- 642 · [pub] `public float PathOffsetX`
- 644 · [pub] `public float PathOffsetZ`
- 646 · [pub] `public BlockFaceFlag WaterFlowMask = BlockFaceFlag.All`
- 648 · [pub] `public bool WaterClipEnabled`
- 650 · [pub] `public Plane WaterClipPlane`
- 652 · [pub] `public BlockValue DowngradeBlock`
- 654 · [pub] `public BlockValue LockpickDowngradeBlock`
- 656 · [pub] `public BlockValue UpgradeBlock`
- 658 · [pub] `public string[] GroupNames = new string[1] { "Decor/Miscellaneous" }`
- 660 · [pub] `public string CustomIcon`
- 662 · [pub] `public Color CustomIconTint`
- 664 · [pub] `public bool bHasPlacementWireframe`
- 666 · [pub] `public bool bUserHidden`
- 668 · [pub] `public float FallDamage`
- 670 · [pub] `public float HeatMapStrength`
- 672 · [pub] `public string[] BuffsWhenWalkedOn`
- 674 · [pub] `public BlockRadiusEffect[] RadiusEffects`
- 676 · [pub] `public string DescriptionKey`
- 678 · [pub] `public string CraftingSkillGroup = ""`
- 680 · [pub] `public string ActionSkillGroup = ""`
- 682 · [pub] `public bool IsReplaceRandom = true`
- 684 · [pub] `public float CraftComponentExp = 1f`
- 686 · [pub] `public float CraftComponentTime = 1f`
- 688 · [pub] `public float LootExp = 1f`
- 690 · [pub] `public float DestroyExp = 1f`
- 692 · [prot] `public string deathParticleName`
- 695 · [pub] `public float EconomicValue`
- 697 · [pub] `public float EconomicSellScale = 1f`
- 699 · [pub] `public int EconomicBundleSize = 1`
- 701 · [pub] `public bool SellableToTrader = true`
- 703 · [pub] `public string TraderStageTemplate`
- 705 · [pub] `public float PlaceExp = 1f`
- 707 · [pub] `public float UpgradeExp = 1f`
- 709 · [pub] `public int Count = 1`
- 711 · [pub] `public int Stacknumber = 500`
- 713 · [pub] `public bool HarvestOverdamage`
- 715 · [pub] `public bool SelectAlternates`
- 717 · [pub] `public EnumCreativeMode CreativeMode`
- 719 · [pub] `public string[] FilterTags`
- 721 · [pub] `public bool NoScrapping`
- 723 · [pub] `public string SortOrder`
- 725 · [pub] `public string DisplayType = "defaultBlock"`
- 730 · [pub] `public string ItemTypeIcon = ""`
- 744 · [pub] `public float VehicleHitScale`
- 767 · [pub] `public int lightOpacity`
- 769 · [pub] `public Color tintColor = Color.clear`
- 771 · [pub] `public Color defaultTintColor = Color.clear`
- 773 · [pub] `public Vector3 tintColorV = Vector3.one`
- 775 · [pub] `public byte MeshIndex`
- 777 · [pub] `public List<SItemNameCount> RepairItems`
- 779 · [pub] `public List<SItemNameCount> RepairItemsMeshDamage`
- 781 · [pub] `public bool bRestrictSubmergedPlacement`
- 783 · [prot] `public string blockAddedEvent`
- 786 · [prot] `public string blockDestroyedEvent`
- 789 · [prot] `public string blockDowngradeEvent`
- 792 · [prot] `public string blockDowngradedToEvent`
- 795 · [pub] `public bool IsTemporaryBlock`
- 797 · [pub] `public bool RefundOnUnload`
- 799 · [pub] `public string SoundPickup = "craft_take_item"`
- 801 · [pub] `public string SoundPlace = "craft_place_item"`
- 803 · [pub] `public string SoundHitAdditional`
- 805 · [pub] `public bool isMultiBlock`
- 807 · [pub] `public MultiBlockArray multiBlockPos`
- 809 · [pub] `public bool isOversized`
- 811 · [pub] `public Bounds oversizedBounds`
- 813 · [pub] `public TerrainAlignmentMode terrainAlignmentMode`
- 815 · [pub] `public const int BT_All = 255`
- 817 · [pub] `public const int BT_None = 0`
- 819 · [pub] `public const int BT_Sight = 1`
- 821 · [pub] `public const int BT_Movement = 2`
- 823 · [pub] `public const int BT_Bullets = 4`
- 825 · [pub] `public const int BT_Rockets = 8`
- 827 · [pub] `public const int BT_Melee = 16`
- 829 · [pub] `public const int BT_Arrows = 32`
- 831 · [pub] `public bool IsCheckCollideWithEntity`
- 833 · [pub] `public bool DisableCover`
- 841 · [pub] `public int TerrainTAIndex = 1`
- 852 · [pub] `public Dictionary<EnumDropEvent, List<SItemDropProb>> itemsToDrop = new EnumDictionary<EnumDropEvent, List<SItemDropProb>>()`
- 854 · [pub] `public bool IsSleeperBlock`
- 856 · [pub] `public bool IsRandomlyTick`
- 864 · [pub] `public MaterialBlock blockMaterial`
- 866 · [pub] `public bool StabilitySupport = true`
- 868 · [pub] `public bool StabilityIgnore`
- 870 · [pub] `public bool StabilityFull`
- 872 · [pub] `public sbyte Density`
- 880 · [pub] `public float ResourceScale`
- 882 · [pub] `public int MaxDamage`
- 884 · [pub] `public int MaxDamagePlusDowngrades`
- 886 · [pub] `public int StartDamage`
- 891 · [pub] `public float Damage`
- 893 · [pub] `public bool IsExplosionAffected`
- 895 · [pub] `public EBlockRotationClasses AllowedRotations`
- 897 · [pub] `public bool PlaceRandomRotation`
- 899 · [pub] `public string CustomPlaceSound`
- 901 · [pub] `public string UpgradeSound`
- 903 · [pub] `public string DowngradeFX`
- 905 · [pub] `public string DestroyFX`
- 913 · [pub] `public int cUVModeBits = 2`
- 915 · [pub] `public int cUVModeMask = 3`
- 917 · [pub] `public int cUVModeSides = 7`
- 922 · [pub] `public bool bImposterExclude`
- 924 · [pub] `public bool bImposterExcludeAndStop`
- 926 · [pub] `public int ImposterExchange`
- 928 · [pub] `public byte ImposterExchangeTexIdx`
- 930 · [pub] `public bool bImposterDontBlock`
- 932 · [pub] `public int MergeIntoId`
- 934 · [pub] `public int[] MergeIntoTexIds`
- 936 · [pub] `public int MirrorSibling`
- 938 · [prot] `public static List<Bounds> staticList_IntersectRayWithBlockList = new List<Bounds>()`
- 941 · [pub] `public BlockFace HandleFace = BlockFace.None`
- 943 · [pub] `public bool EnablePassThroughDamage`
- 945 · [pub] `public List<BlockFace> RemovePaintOnDowngrade`
- 947 · [pub] `public FastTags<TagGroup.Global> Tags`
- 949 · [pub] `public bool HasTileEntity`
- 951 · [pub] `public EnumDisplayInfo DisplayInfo`
- 965 · [priv] `public static readonly Dictionary<string, int> fixedBlockIds = new Dictionary<string, int> { { "air", 0 }, { "water", 240 }, { "terrWaterPOI", 241 }, { "waterdata", `
**Свойства**

- 974 · [pub] `public static bool BlocksLoaded => ...`
- 976 · [pub] `public DynamicProperties Properties {get; set}`
- 992 · [pub] `public RecipeUnlockData[] UnlockedBy {get}`
- 1019 · [pub] `public bool IsCollideMovement => ...`
- 1021 · [pub] `public bool IsCollideSight => ...`
- 1023 · [pub] `public bool IsCollideBullets => ...`
- 1025 · [pub] `public bool IsCollideRockets => ...`
- 1027 · [pub] `public bool IsCollideMelee => ...`
- 1029 · [pub] `public bool IsCollideArrows => ...`
- 1031 · [pub] `public bool IsNotifyOnLoadUnload {get; set}`
- 1047 · [priv] `public List<ShapesFromXml.ShapeCategory> ShapeCategories {get}`
- 1055 · [pub] `public virtual bool AllowBlockTriggers => ...`
- 1057 · [pub] `public BlockActivationCommand[] CustomCmds {get}`
**Методы**

- 1109 · [pub] `public static Dictionary<string, int> BlockIdsByName()`
- 1128 · [pub] `public static Vector3 StringToVector3(string _input)`
- 1150 · [pub] `public virtual void Init()`
- 1725 · [pub] `public virtual void LateInit()`
- 1816 · [pub] `public static void InitStatic()`
- 1829 · [pub] `public static void LateInitAll()`
- 1868 · [pub] `public static void OnWorldUnloaded()`
- 1877 · [pub] `public virtual bool FilterIndexType(BlockValue bv)`
- 1882 · [pub] `public Vector2 GetPathOffset(int _rotation)`
- 1891 · [pub] `public static void Cleanup()`
- 1901 · [pub] `public void CopyDroppedFrom(Block _other)`
- 1933 · [pub] `public virtual BlockFace getInventoryFace()`
- 1938 · [pub] `public virtual byte GetLightValue(BlockValue _blockValue)`
- 1943 · [pub] `public virtual Block SetLightValue(float _lightValueInPercent)`
- 1949 · [pub] `public virtual bool UseBuffsWhenWalkedOn(World world, Vector3i _blockPos, BlockValue _blockValue)`
- 1954 · [pub] `public virtual bool IsMovementBlocked(IBlockAccess _world, Vector3i _blockPos, BlockValue _blockValue, BlockFace _face)`
- 1978 · [pub] `public virtual bool IsSeeThrough(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)`
- 1998 · [pub] `public virtual bool IsMovementBlocked(IBlockAccess _world, Vector3i _blockPos, BlockValue _blockValue, BlockFaceFlag _sides)`
- 2025 · [pub] `public bool IsMovementBlocked(IBlockAccess _world, Vector3i _blockPos, BlockValue _blockValue, Vector3 _entityPos)`
- 2053 · [pub] `public bool IsMovementBlockedAny(IBlockAccess _world, Vector3i _blockPos, BlockValue _blockValue, Vector3 _entityPos)`
- 2081 · [pub] `public virtual float GetStepHeight(IBlockAccess world, Vector3i blockPos, BlockValue blockDef, BlockFace stepFace)`
- 2090 · [pub] `public float MinStepHeight(BlockValue blockDef, BlockFaceFlag stepSides)`
- 2103 · [pub] `public float MaxStepHeight(BlockValue blockDef, BlockFaceFlag stepSides)`
- 2116 · [pub] `public float MinStepHeight(Vector3i blockPos, BlockValue blockDef, Vector3 entityPos)`
- 2122 · [pub] `public float MaxStepHeight(Vector3i blockPos, BlockValue blockDef, Vector3 entityPos)`
- 2128 · [pub] `public virtual float GetHardness()`
- 2133 · [pub] `public virtual int GetWeight()`
- 2143 · [pub] `public UVMode GetUVMode(int side, int channel)`
- 2148 · [pub] `public virtual Rect getUVRectFromSideAndMetadata(int _meshIndex, BlockFace _side, Vector3[] _vertices, BlockValue _blockValue)`
- 2153 · [pub] `public virtual Rect getUVRectFromSideAndMetadata(int _meshIndex, BlockFace _side, Vector3 _worldPos, BlockValue _blockValue)`
- 2185 · [pub] `public virtual void GetCollidingAABB(BlockValue _blockValue, int _x, int _y, int _z, float _distortedAddY, Bounds _aabb, List<Bounds> _aabbList)`
- 2199 · [pub] `public virtual bool HasCollidingAABB(BlockValue _blockValue, int _x, int _y, int _z, float _distortedAddY, Bounds _aabb)`
- 2214 · [pub] `public virtual void GetCollisionAABB(BlockValue _blockValue, int _x, int _y, int _z, float _distortedAddY, List<Bounds> _result)`
- 2227 · [pub] `public virtual IList<Bounds> GetClipBoundsList(BlockValue _blockValue, Vector3 _blockPos)`
- 2232 · [pub] `public virtual bool UpdateTick(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, bool _bRandomTick, ulong _ticksIfLoaded, GameRandom _rnd)`
- 2237 · [pub] `public virtual void DoExchangeAction(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, string _action, int _itemCount)`
- 2241 · [pub] `public virtual void OnBlockLoaded(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)`
- 2249 · [pub] `public virtual void OnBlockUnloaded(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)`
- 2261 · [pub] `public virtual void OnNeighborBlockChange(WorldBase world, Vector3i _myBlockPos, BlockValue _myBlockValue, Vector3i _blockPosThatChanged, BlockValue _newNeighborBloc`
- 2265 · [pub] `public static bool CanFallBelow(WorldBase _world, int _x, int _y, int _z)`
- 2276 · [pub] `public virtual ulong GetTickRate()`
- 2281 · [pub] `public virtual void OnBlockAdded(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue, PlatformUserIdentifierAbs _addedByPlayer)`
- 2307 · [pub] `public virtual void OnBlockReset(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue)`
- 2311 · [pub] `public virtual void OnBlockRemoved(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue)`
- 2331 · [pub] `public virtual void OnBlockValueChanged(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _oldBlockValue, BlockValue _newBlockValue)`
- 2344 · [pub] `public virtual void OnBlockEntityTransformBeforeActivated(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, BlockEntityData _ebcd)`
- 2349 · [pub] `public virtual void OnBlockEntityTransformAfterActivated(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, BlockEntityData _ebcd)`
- 2372 · [pub] `public virtual void ForceAnimationState(BlockValue _blockValue, BlockEntityData _ebcd)`
- 2376 · [pub] `public virtual int DamageBlock(WorldBase _world, BlockValueRef _blockValueRef, BlockValue _blockValue, int _damagePoints, int _entityIdThatDamaged, ItemActionAttack.`
- 2381 · [pub] `public virtual int OnBlockDamaged(WorldBase _world, BlockValueRef _bvRef, BlockValue _blockValue, int _damagePoints, int _entityIdThatDamaged, ItemActionAttack.Attac`
- 2547 · [pub] `public virtual bool IsHealthShownInUI(HitInfoDetails _hit, BlockValue _bv)`
- 2567 · [priv] `public byte convertRotation(BlockValue _oldBV, BlockValue _newBV)`
- 2573 · [pub] `public void AddDroppedId(EnumDropEvent _eEvent, string _name, int _minCount, int _maxCount, float _prob, float _resourceScale, float _stickChance, string _toolCatego`
- 2584 · [pub] `public bool HasItemsToDropForEvent(EnumDropEvent _eEvent)`
- 2589 · [pub] `public void DropItemsOnEvent(WorldBase _world, BlockValue _blockValue, EnumDropEvent _eEvent, float _overallProb, Vector3 _dropPos, Vector3 _randomPosAdd, float _lif`
- 2664 · [pub] `public float GetExplosionResistance()`
- 2669 · [pub] `public bool intersectRayWithBlock(BlockValue _blockValue, int _x, int _y, int _z, Ray _ray, out Vector3 _hitPoint, World _world)`
- 2685 · [pub] `public virtual DestroyedResult OnBlockDestroyedByExplosion(WorldBase _world, BlockValueRef _bvRef, BlockValue _blockValue, int _playerThatStartedExpl)`
- 2691 · [pub] `public virtual void OnBlockStartsToFall(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)`
- 2696 · [pub] `public virtual bool CanPlaceBlockAt(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, bool _bOmitCollideCheck = false)`
- 2737 · [pub] `public Vector3i GetFreePlacementPosition(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityPlacing)`
- 2757 · [priv] `public bool overlapsWithOtherBlock(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)`
- 2782 · [pub] `public bool CanBlocksReplaceOrGroundCover()`
- 2791 · [pub] `public bool IsUnderwater(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)`
- 2812 · [pub] `public virtual BlockValue OnBlockPlaced(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, GameRandom _rnd)`
- 2817 · [pub] `public virtual void OnBlockPlaceBefore(WorldBase _world, ref BlockPlacement.Result _bpResult, EntityAlive _ea, GameRandom _rnd)`
- 2857 · [pub] `public virtual void PlaceBlock(WorldBase _world, BlockPlacement.Result _result, EntityAlive _ea)`
- 2879 · [pub] `public virtual void PlaceProp(WorldBase _world, BlockPlacement.Result _result, EntityAlive _ea)`
- 2897 · [pub] `public virtual DestroyedResult OnBlockDestroyedBy(WorldBase _world, BlockValueRef _bvRef, BlockValue _blockValue, int _entityId, bool _bUseHarvestTool)`
- 2902 · [pub] `public virtual ItemStack OnBlockPickedUp(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, int _entityId)`
- 2928 · [pub] `public virtual bool OnBlockActivated(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)`
- 2960 · [pub] `public void PickupOrDrop(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayer _player, bool forcePickup)`
- 2977 · [pub] `public virtual bool OnEntityCollidedWithBlock(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, Entity _entity)`
- 2982 · [pub] `public virtual void OnEntityWalking(WorldBase _world, int _x, int _y, int _z, BlockValue _blockValue, Entity entity)`
- 2986 · [pub] `public virtual bool CanPlantStay(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)`
- 2991 · [pub] `public void SetBlockName(string _blockName)`
- 2996 · [pub] `public string GetBlockName()`
- 3001 · [pub] `public static HashSet<string> GetAutoShapeMaterials()`
- 3006 · [pub] `public EAutoShapeType GetAutoShapeType()`
- 3011 · [pub] `public string GetAutoShapeBlockName()`
- 3016 · [pub] `public string GetAutoShapeShapeName()`
- 3021 · [pub] `public Block GetAutoShapeHelperBlock()`
- 3026 · [pub] `public string GetLocalizedAutoShapeShapeName()`
- 3031 · [pub] `public bool AutoShapeSupportsShapeName(string _shapeName)`
- 3040 · [pub] `public int AutoShapeAlternateShapeNameIndex(string _shapeName)`
- 3049 · [pub] `public virtual string GetLocalizedBlockName()`
- 3062 · [pub] `public virtual string GetLocalizedBlockName(ItemValue _itemValueRef)`
- 3072 · [pub] `public string GetIconName()`
- 3077 · [pub] `public void SetSideTextureId(int _textureId, int channel)`
- 3083 · [pub] `public void SetSideTextureId(string[] _texIds, int channel)`
- 3093 · [pub] `public int GetSideTextureId(BlockValue _blockValue, BlockFace _side, int channel)`
- 3107 · [pub] `public MaterialBlock GetMaterialForSide(BlockValue _blockValue, BlockFace _side)`
- 3123 · [pub] `public int GetUiBackgroundTextureId(BlockValue _blockValue, BlockFace _side, int channel = 0)`
- 3132 · [pub] `public string GetParticleForSide(BlockValue _blockValue, BlockFace _side)`
- 3146 · [pub] `public string GetDestroyParticle(BlockValue _blockValue)`
- 3163 · [pub] `public Color GetColorForSide(BlockValue _blockValue, BlockFace _side)`
- 3174 · [pub] `public Color GetMapColor(BlockValue _blockValue, Vector3 _normal, int _yPos)`
- 3199 · [pub] `public static bool CanDrop(BlockValue _blockValue)`
- 3204 · [pub] `public virtual bool IsElevator()`
- 3209 · [pub] `public virtual bool IsElevator(int rotation)`
- 3214 · [pub] `public virtual bool IsPlant()`
- 3223 · [pub] `public bool HasTag(BlockTags _tag)`
- 3228 · [pub] `public bool HasAnyFastTags(FastTags<TagGroup.Global> _tags)`
- 3233 · [pub] `public bool HasAllFastTags(FastTags<TagGroup.Global> _tags)`
- 3238 · [pub] `public virtual bool CanRepair(BlockValue _blockValue)`
- 3243 · [pub] `public virtual string GetActivationText(WorldBase _world, BlockValue _blockValue, Vector3i _blockPos, EntityAlive _entityFocusing)`
- 3271 · [pub] `public void SpawnDowngradeFX(WorldBase _world, BlockValue _blockValue, BlockValueRef _bvRef, Color _color, int _entityIdThatCaused)`
- 3284 · [pub] `public void SpawnDestroyFX(WorldBase _world, BlockValue _blockValue, BlockValueRef _bvRef, Color _color, int _entityIdThatCaused)`
- 3297 · [pub] `public virtual void SpawnDestroyParticleEffect(WorldBase _world, BlockValue _blockValue, BlockValueRef _bvRef, float _lightValue, Color _color, int _entityIdThatCaus`
- 3312 · [pub] `public void SpawnFX(WorldBase _world, BlockValueRef _bvRef, float _lightValue, Color _color, int _entityIdThatCaused, string _fxName)`
- 3318 · [pub] `public static BlockValue GetBlockValue(string _blockName, bool _caseInsensitive = false)`
- 3323 · [pub] `public static Block GetBlockByName(string _blockname, bool _caseInsensitive = false)`
- 3341 · [pub] `public BlockValue ToBlockValue()`
- 3349 · [pub] `public static BlockValue GetBlockValue(int _blockType)`
- 3361 · [pub] `public BlockValue GetBlockValueFromProperty(string _propValue)`
- 3376 · [pub] `public virtual bool ShowModelOnFall()`
- 3381 · [pub] `public virtual bool HasBlockActivationCommands(WorldBase _world, BlockValue _blockValue, Vector3i _blockPos, EntityAlive _entityFocusing)`
- 3395 · [pub] `public virtual BlockActivationCommand[] GetBlockActivationCommands(WorldBase _world, BlockValue _blockValue, Vector3i _blockPos, EntityAlive _entityFocusing)`
- 3415 · [pub] `public virtual bool OnBlockActivated(string _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)`
- 3425 · [pub] `public virtual void RenderDecorations(Vector3i _worldPos, BlockValue _blockValue, Vector3 _drawPos, Vector3[] _vertices, LightingAround _lightingAround, TextureFullA`
- 3430 · [pub] `public int GetActivationDistanceSq()`
- 3440 · [pub] `public int GetPlacementDistanceSq()`
- 3454 · [pub] `public virtual void CheckUpdate(BlockValue _oldBV, BlockValue _newBV, out bool bUpdateMesh, out bool bUpdateNotify, out bool bUpdateLight)`
- 3459 · [pub] `public virtual bool RotateVerticesOnCollisionCheck(BlockValue _blockValue)`
- 3464 · [pub] `public virtual bool ActivateBlock(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, bool isOn, bool isPowered)`
- 3469 · [pub] `public virtual bool ActivateBlockOnce(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)`
- 3474 · [pub] `public virtual void OnTriggerAddedFromPrefab(BlockTrigger _trigger, Vector3i _blockPos, BlockValue _blockValue, FastTags<TagGroup.Global> _questTags)`
- 3478 · [pub] `public virtual void OnTriggerRefresh(BlockTrigger _trigger, BlockValue _bv, FastTags<TagGroup.Global> questTag)`
- 3482 · [pub] `public virtual void OnTriggerChanged(BlockTrigger _trigger, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue)`
- 3486 · [pub] `public virtual void OnTriggerChanged(BlockTrigger _trigger, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue, List<BlockChangeInfo> _blockChanges)`
- 3490 · [pub] `public virtual void OnTriggered(EntityPlayer _player, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, List<BlockChangeInfo> _blockChanges, BlockTrigger`
- 3494 · [pub] `public virtual void Refresh(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue)`
- 3498 · [pub] `public void HandleTrigger(EntityPlayer _player, World _world, Vector3i _blockPos, BlockValue _blockValue)`
- 3512 · [pub] `public override string ToString()`
- 3517 · [priv] `public static void assignIdsLinear()`
- 3526 · [priv] `public static void assignId(Block _b, int _id, bool[] _usedIds)`
- 3534 · [priv] `public static void assignLeftOverBlocks(bool[] _usedIds, List<Block> _unassignedBlocks)`
- 3571 · [priv] `public static void assignIdsFromMapping()`
- 3591 · [priv] `public static void createFullMappingForClients()`
- 3602 · [pub] `public static void AssignIds()`
- 3621 · [pub] `public virtual bool IsTileEntitySavedInPrefab()`
- 3626 · [pub] `public virtual string GetCustomDescription(Vector3i _blockPos, BlockValue _bv)`
- 3631 · [pub] `public string GetPlaceAltBlockValue(WorldBase _world)`
- 3640 · [pub] `public Block GetAltBlock(int _typeId)`
- 3650 · [pub] `public BlockValue GetAltBlockValue(int typeID)`
- 3655 · [pub] `public string[] GetAltBlockNames()`
- 3660 · [pub] `public Block[] GetAltBlocks()`
- 3673 · [pub] `public int AlternateBlockCount()`
- 3678 · [pub] `public bool ContainsAlternateBlock(string block)`
- 3690 · [pub] `public int GetAlternateBlockIndex(string block)`
- 3702 · [pub] `public static void GetShapeCategories(IEnumerable<Block> _altBlocks, List<ShapesFromXml.ShapeCategory> _targetList)`
- 3722 · [pub] `public int GetShownMaxDamage()`
- 3731 · [pub] `public bool SupportsRotation(byte _rotation)`
- 3748 · [pub] `public bool SupportsRotationFromMask(int rotationMask)`
- 3760 · [pub] `public void RotateHoldingBlock(ItemInventoryData _blockInventoryData, bool _increaseRotation, bool _playSoundOnRotation = true)`
- 3777 · [pub] `public void GroundAlign(BlockEntityData _data)`
- 3855 · [pub] `public static void CacheStats()`
- 3860 · [pub] `public void GetCollisionCollisionHash(IncrementalHash calcHash)`
- 3871 · [prot] `public void takeItemWithTimer(Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player, float _takeDelay)`
- 3877 · [prot] `public virtual bool takeItemWithTimerCanTake(Vector3i _blockPos, EntityAlive _player)`
- 3883 · [pub] `public static void TakeItemWithTimer(Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player, float _takeDelay, Func<Vector3i, EntityPlayerLocal, bool>`
- 3899 · [pub] `public static void TakeItemWithTimerDone(TimerEventData _timerData)`

### BlockValue

`src/BlockValue.cs:4-452` · 449 LOC · struct · база: IEquatable<BlockValue> · домен BLOCKS

Значение блока в чанке (type, rotation, meta, damage, parent/child…) — struct

**Конструкторы**

- 354 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public BlockValue(uint _rawData)`
- 361 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public BlockValue(uint _rawData, int _damage)`
**Поля**

- 7 · [pub] `public const uint TypeMask = 65535u`
- 9 · [pub] `public const uint RotationMax = 31u`
- 11 · [priv] `[NonSerialized] public const uint RotationMask = 2031616u`
- 15 · [priv] `[NonSerialized] public const int RotationShift = 16`
- 19 · [priv] `[NonSerialized] public const uint Metadata3Max = 1u`
- 23 · [priv] `[NonSerialized] public const uint Metadata3Mask = 2097152u`
- 27 · [priv] `[NonSerialized] public const int Metadata3Shift = 21`
- 31 · [priv] `[NonSerialized] public const uint RotationMeta3Max = 63u`
- 35 · [priv] `[NonSerialized] public const uint RotationMeta3Mask = 4128768u`
- 39 · [pub] `public const uint MetadataMax = 15u`
- 41 · [priv] `[NonSerialized] public const uint Metadata1Mask = 62914560u`
- 45 · [priv] `[NonSerialized] public const int Metadata1Shift = 22`
- 49 · [priv] `[NonSerialized] public const uint Metadata2Mask = 1006632960u`
- 53 · [priv] `[NonSerialized] public const int Metadata2Shift = 26`
- 57 · [priv] `[NonSerialized] public const uint Metadata12Max = 255u`
- 61 · [priv] `[NonSerialized] public const uint ChildMask = 1073741824u`
- 65 · [priv] `[NonSerialized] public const int ChildShift = 30`
- 69 · [priv] `[NonSerialized] public const uint HasDecalMask = 2147483648u`
- 73 · [priv] `[NonSerialized] public const int HasDecalShift = 31`
- 77 · [pub] `public static BlockValue Air`
- 79 · [pub] `public uint rawData`
- 81 · [pub] `public int damage`
**Свойства**

- 83 · [pub] `public Block Block {}`
- 92 · [pub] `public bool isair {}`
- 101 · [pub] `public bool isTerrain {}`
- 110 · [pub] `public bool isWater {}`
- 123 · [pub] `public bool validCover {}`
- 136 · [pub] `public int type {set}`
- 149 · [pub] `public byte rotation {set}`
- 162 · [pub] `public bool isRotated45Degrees {get}`
- 174 · [pub] `public byte meta {set}`
- 187 · [pub] `public byte meta2 {set}`
- 200 · [pub] `public byte meta2and1 {set}`
- 213 · [pub] `public byte meta3 {}`
- 222 · [pub] `public byte rotationAndMeta3 {}`
- 237 · [pub] `public bool hasdecal {set}`
- 250 · [pub] `public BlockFaceFlag rotatedWaterFlowMask {}`
- 259 · [pub] `public BlockFace decalface {set}`
- 272 · [pub] `public byte decaltex {set}`
- 285 · [pub] `public bool ischild {set}`
- 298 · [pub] `public int parentx {}`
- 312 · [pub] `public int parenty {}`
- 326 · [pub] `public int parentz {}`
- 340 · [pub] `public Vector3i parent {get; set}`
**Методы**

- 368 · [pub] `public BlockValue set(int _type, byte _meta, byte _damage, byte _rotation)`
- 377 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static uint GetTypeMasked(uint _v)`
- 383 · [pub] `public static BlockValue Read(PooledBinaryReader br)`
- 392 · [pub] `public readonly void Write(PooledBinaryWriter bw)`
- 398 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public int GetForceToOtherBlock(BlockValue _other)`
- 404 · [pub] `public int ToItemType()`
- 409 · [pub] `public ItemValue ToItemValue()`
- 417 · [pub] `public override int GetHashCode()`
- 422 · [pub] `public override bool Equals(object _other)`
- 431 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool Equals(BlockValue _other)`
- 437 · [pub] `public bool EqualsExceptRotation(BlockValue _other)`
- 444 · [pub] `public override string ToString()`

### BlocksFromXml

`src/BlocksFromXml.cs:8-608` · 601 LOC · class · база: — · домен XML_LOADING

Парсер blocks.xml (CreateBlock: Class/Place/Shape, Extends, drops)

**Методы**

- 10 · [pub] `public static IEnumerator CreateBlocks(XmlFile _xmlFile, bool _fillLookupTable, bool _bEditMode = false)`
- 60 · [pub] `public static void ParseBlock(bool _bEditMode, XElement elementBlock)`
- 73 · [pub] `public static void ParseExtendedBlock(XElement elementBlock, out string extendedBlockName, out string excludedPropertiesList)`
- 90 · [pub] `public static DynamicProperties ParseProperties(XElement elementBlock)`
- 98 · [pub] `public static DynamicProperties CreateProperties(string extendedBlockName = null, string excludedPropertiesList = null)`
- 122 · [pub] `public static void LoadProperties(DynamicProperties properties, XElement elementBlock)`
- 134 · [pub] `public static Block CreateBlock(bool _bEditMode, string blockName, DynamicProperties properties)`
- 405 · [pub] `public static void ParseItemDrops(Block block, XElement elementBlock, out bool dropExtendsOff)`
- 445 · [pub] `public static void LoadExtendedItemDrops(Block block)`
- 454 · [pub] `public static void InitBlock(Block block)`
- 460 · [pub] `public static bool FindExternalModels(XmlFile _xmlFile, string _meshName, Dictionary<string, string> _referencedModels)`
- 516 · [pub] `public static HashSet<int> GetTextureIdsForMesh(XmlFile _xmlFile, string _meshName)`

### TileEntity

`src/TileEntity.cs:6-458` · 453 LOC · class · база: ITileEntity, ILockTarget, IHasWorldAddress · домен TILE_ENTITIES

База тайл-энтити (данные блока в чанке): Read/Write, UpdateTick, Clone; подклассы Workstation/Collector/Light/Powered/VendingMachine/Sleeper/Composite

**Конструкторы**

- 94 · [pub] `public TileEntity(Chunk _chunk)`
**Поля**

- 8 · [priv] `public const int Version = 19`
- 14 · [prot] `public Vector3i chunkPos`
- 17 · [prot] `public Chunk chunk`
- 20 · [prot] `public ulong heapMapLastTime`
- 23 · [prot] `public ulong heapMapUpdateTime`
- 26 · [prot] `public bool bDisableModifiedCheck`
- 29 · [prot] `public bool bUserAccessing`
**Свойства**

- 41 · [pub] `public Vector3i localChunkPos {set}`
- 55 · [pub] `public BlockValue blockValue => ...`
- 57 · [pub] `public Block block {}`
- 66 · [priv] `public bool IsRemoving {get; set}`
- 69 · [pub] `public List<ITileEntityChangedListener> listeners => ...`
- 71 · [pub] `public bool bWaitingForServerResponse => ...`
**Методы**

- 75 · [pub] `public bool UseLocalVersioning()`
- 85 · [pub] `public int GetLegacyForkVersion()`
- 99 · [pub] `public virtual TileEntity Clone()`
- 104 · [pub] `public virtual void CopyFrom(TileEntity _other)`
- 109 · [pub] `public virtual void UpdateTick(World world)`
- 113 · [pub] `public abstract TileEntityType GetTileEntityType()`
- 115 · [pub] `public virtual void OnSetLocalChunkPosition()`
- 119 · [pub] `public Vector3i ToWorldPos()`
- 128 · [pub] `public Vector3 ToWorldCenterPos()`
- 156 · [pub] `public Chunk GetChunk()`
- 161 · [pub] `public void SetChunk(Chunk _chunk)`
- 166 · [pub] `public static TileEntity InstantiateFromRead(PooledBinaryReader _br, StreamModeRead _eStreamMode, TileEntityType _type, Chunk _chunk, int[] _blockIdMapping, Func<int`
- 223 · [pub] `public virtual void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 245 · [pub] `public virtual void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 259 · [pub] `public override string ToString()`
- 264 · [pub] `public virtual void OnRemove(World world)`
- 269 · [pub] `public virtual void OnLoad()`
- 273 · [pub] `public virtual void OnUnload(World world)`
- 277 · [pub] `public virtual void OnReadComplete()`
- 281 · [pub] `public void SetDisableModifiedCheck(bool _b)`
- 286 · [pub] `public void SetModified()`
- 291 · [pub] `public void SetChunkModified()`
- 299 · [pub] `public virtual bool IsActive(World world)`
- 304 · [prot] `public bool IsByWater(World _world, Vector3i _blockPos)`
- 310 · [prot] `public void emitHeatMapEvent(World world, EnumAIDirectorChunkEvent eventType)`
- 330 · [prot] `public virtual void setModified()`
- 366 · [pub] `public override int GetHashCode()`
- 371 · [pub] `public override bool Equals(object obj)`
- 380 · [pub] `public void NotifyListeners()`
- 388 · [pub] `public virtual void UpgradeDowngradeFrom(TileEntity _other)`
- 393 · [pub] `public virtual void ReplacedBy(BlockValue _bvOld, BlockValue _bvNew, TileEntity _teNew)`
- 397 · [pub] `public virtual void SetUserAccessing(bool _bUserAccessing)`
- 402 · [pub] `public bool IsUserAccessing()`
- 407 · [pub] `public virtual WorldAddress GetAddress()`
- 412 · [pub] `public virtual bool IsSharedLock(ushort _channel)`
- 417 · [pub] `public virtual void OnLockRequestLocal(PooledBinaryWriter _bwLocalContext, ushort _channel)`
- 421 · [pub] `public virtual bool OnLockRequestServer(int _lockingPlayerID, PooledBinaryReader _brLocalContext, ushort _channel)`
- 426 · [pub] `public virtual void OnLockResponseServer(int _lockingPlayerID, PooledBinaryWriter _bwServerContext, ushort _channel)`
- 430 · [pub] `public virtual bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)`
- 435 · [pub] `public virtual void OnUnlockedServer(int _unlockingPlayerID, ushort _channel)`
- 439 · [pub] `public virtual void SetHandle(byte _handle)`
- 447 · [pub] `public virtual void OnDestroy()`
- 455 · [pub] `public virtual void Reset(FastTags<TagGroup.Global> questTags)`

### TileEntityComposite

`src/TileEntityComposite.cs:7-657` · 651 LOC · class · база: TileEntity · домен TILE_ENTITIES

Тайл-энтити из набора TEFeature* (блоки с Class=Composite)

**Конструкторы**

- 86 · [pub] `public TileEntityComposite(Chunk _chunk)`
- 91 · [pub] `public TileEntityComposite(Chunk _chunk, BlockValue _blockValue)`
- 98 · [pub] `public TileEntityComposite(Chunk _chunk, BlockCompositeTileEntity _block, TileEntityLegacyUtils.LegacyState _state)`
- 107 · [priv] `public TileEntityComposite(TileEntityComposite _original)`
**Поля**

- 17 · [priv] `public new const int Version = 18`
- 35 · [priv] `public const char ModuleCommandSeparator = ':'`
- 38 · [priv] `public const string TriggerCommandModule = "IFeatureTriggerCapability"`
**Свойства**

- 41 · [priv] `public IFeatureTriggerCapability.ETriggerRole TriggerRole {get}`
- 49 · [priv] `public bool OverridesPhysicalChecks {get}`
- 57 · [pub] `public TileEntityCompositeData TeData => ...`
- 59 · [pub] `public bool PlayerPlaced => ...`
- 61 · [pub] `public bool LocalPlayerIsOwner {get}`
- 73 · [priv] `public PlatformUserIdentifierAbs Owner {get}`
**Методы**

- 81 · [pub] `public override TileEntityType GetTileEntityType()`
- 113 · [priv] `public void InitModulesFromBlock(BlockCompositeTileEntity _block)`
- 137 · [priv] `public void PrecomputeCapabilities()`
- 152 · [pub] `public override TileEntity Clone()`
- 159 · [pub] `public override void CopyFrom(TileEntity _other)`
- 176 · [pub] `public override void UpdateTick(World _world)`
- 186 · [pub] `public void SetBlockEntityData(BlockEntityData _blockEntityData)`
- 195 · [pub] `public override void OnRemove(World _world)`
- 205 · [pub] `public override void OnLoad()`
- 215 · [pub] `public override void OnUnload(World _world)`
- 225 · [pub] `public override void OnDestroy()`
- 235 · [pub] `public void OnBlockTriggered(EntityPlayer _player, Vector3i _blockPos, BlockValue _blockValue, List<BlockChangeInfo> _blockChanges, BlockTrigger _triggeredBy)`
- 250 · [pub] `public IEnumerable<IFeaturePhysicalCapabilities> GetOverridesPhysicalChecksModules()`
- 265 · [pub] `public override void UpgradeDowngradeFrom(TileEntity _other)`
- 279 · [pub] `public override void ReplacedBy(BlockValue _bvOld, BlockValue _bvNew, TileEntity _teNew)`
- 289 · [pub] `public override void Reset(FastTags<TagGroup.Global> _questTags)`
- 299 · [pub] `public override bool IsActive(World world)`
- 304 · [pub] `public void SetOwner(PlatformUserIdentifierAbs _userIdentifier)`
- 310 · [pub] `public string GetActivationText(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing, string _activateHotkeyMarkup, string _focu`
- 324 · [pub] `public BlockActivationCommand[] InitBlockActivationCommands()`
- 363 · [pub] `public bool UpdateBlockActivationCommands(BlockActivationCommand[] _commands, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusi`
- 403 · [pub] `public void OnBlockAdded(Vector3i _blockPos, BlockValue _blockValue, PlatformUserIdentifierAbs _owner)`
- 412 · [pub] `public void OnBlockValueChanged(Vector3i _blockPos, BlockValue _oldBlockValue, BlockValue _newBlockValue)`
- 420 · [pub] `public void OnBlockReset(Vector3i _blockPos, BlockValue _blockValue)`
- 428 · [pub] `public void OnBlockStartsToFall(Vector3i _blockPos, BlockValue _blockValue)`
- 436 · [pub] `public Block.DestroyedResult OnBlockDestroyedBy(Vector3i _blockPos, BlockValue _blockValue, int _entityId, bool _bUseHarvestTool)`
- 450 · [pub] `public Block.DestroyedResult OnBlockDestroyedByExplosion(Vector3i _blockPos, BlockValue _blockValue, int _playerThatStartedExpl)`
- 464 · [pub] `public bool OnBlockActivated(BlockActivationCommand[] _commands, string _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal`
- 483 · [pub] `public ITileEntityFeature GetFeature(ReadOnlyMemory<char> _featureName)`
- 493 · [pub] `public T GetFeature<T>() where T : class`
- 503 · [pub] `public static bool SplitFullCommandName(string _fullCommandName, out ReadOnlyMemory<char> _moduleName, out ReadOnlyMemory<char> _commandName)`
- 517 · [pub] `public override string ToString()`
- 522 · [pub] `public override void read(PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 527 · [pub] `public void read(PooledBinaryReader _br, StreamModeRead _eStreamMode, int[] _blockIdMapping)`
- 636 · [pub] `public override void write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`

### TEFeatureAbs

`src/TEFeatureAbs.cs:6-316` · 311 LOC · class · база: ITileEntityFeature, ITileEntity, ILockTarget, IHasWorldAddress · домен TILE_ENTITIES

База фичи составного тайл-энтити (Storage/Lockable/Door/Pickup/…)

**Конструкторы**

- 312 · [prot] `public TEFeatureAbs()`
**Поля**

- 9 · [pub] `public static bool DebugLogCTE`
**Свойства**

- 11 · [priv] `public TileEntityFeatureData FeatureData {get}`
- 19 · [priv] `public TileEntityComposite Parent {get}`
- 27 · [pub] `public List<ITileEntityChangedListener> listeners => ...`
- 29 · [pub] `public BlockValue blockValue => ...`
- 31 · [pub] `public virtual bool IsRemoving {get; set}`
**События**

- 43 · [pub] `public event XUiEvent_TileEntityDestroyed Destroyed`
**Методы**

- 55 · [pub] `public virtual void Init(TileEntityComposite _parent, TileEntityFeatureData _featureData)`
- 65 · [prot] `public abstract void CopyFromInternal(TileEntityComposite _other)`
- 68 · [pub] `public void CopyFrom(TileEntityComposite _other)`
- 77 · [pub] `public virtual void OnRemove(World _world)`
- 85 · [pub] `public virtual void OnLoad()`
- 93 · [pub] `public virtual void OnUnload(World _world)`
- 101 · [pub] `public virtual void OnDestroy()`
- 109 · [pub] `public virtual void OnAdded(Vector3i _blockPos, BlockValue _blockValue)`
- 117 · [pub] `public virtual void OnBlockValueChanged(Vector3i _blockPos, BlockValue _oldBlockValue, BlockValue _newBlockValue)`
- 125 · [pub] `public virtual void OnBlockReset(Vector3i _blockPos, BlockValue _blockValue)`
- 133 · [pub] `public virtual void OnBlockStartsToFall(Vector3i _blockPos, BlockValue _blockValue)`
- 141 · [pub] `public virtual Block.DestroyedResult OnBlockDestroyedBy(Vector3i _blockPos, BlockValue _blockValue, int _entityId, bool _bUseHarvestTool)`
- 150 · [pub] `public virtual Block.DestroyedResult OnBlockDestroyedByExplosion(Vector3i _blockPos, BlockValue _blockValue, int _playerThatStartedExpl)`
- 159 · [pub] `public virtual void SetBlockEntityData(BlockEntityData _blockEntityData)`
- 167 · [pub] `public virtual void UpgradeDowngradeFrom(TileEntityComposite _other)`
- 175 · [pub] `public virtual void ReplacedBy(BlockValue _bvOld, BlockValue _bvNew, TileEntity _teNew)`
- 183 · [pub] `public virtual void Reset(FastTags<TagGroup.Global> _questTags)`
- 191 · [pub] `public virtual void UpdateTick(World _world)`
- 195 · [pub] `public virtual string GetActivationText(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityAlive _entityFocusing, string _activateHotkeyMarkup, stri`
- 200 · [pub] `public virtual void InitBlockActivationCommands(Action<BlockActivationCommand, TileEntityComposite.EBlockCommandOrder, TileEntityFeatureData> _addCallback)`
- 208 · [pub] `public virtual bool AllowBlockActivationCommand(ITileEntityFeature _module, ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockV`
- 214 · [pub] `public virtual bool OnBlockActivated(ReadOnlySpan<char> _commandName, WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, EntityPlayerLocal _player)`
- 228 · [pub] `public virtual void Read(PooledBinaryReader _br, StreamModeRead _eStreamMode)`
- 236 · [pub] `public virtual void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)`
- 244 · [pub] `public virtual WorldAddress GetAddress()`
- 249 · [pub] `public virtual bool IsSharedLock(ushort _channel)`
- 254 · [pub] `public virtual void OnLockRequestLocal(PooledBinaryWriter _bwLocalContext, ushort _channel)`
- 258 · [pub] `public virtual bool OnLockRequestServer(int _lockingPlayerID, PooledBinaryReader _brLocalContext, ushort _channel)`
- 263 · [pub] `public virtual void OnLockResponseServer(int _lockingPlayerID, PooledBinaryWriter _bwServerContext, ushort _channel)`
- 267 · [pub] `public virtual bool OnLockResponseLocal(bool _success, PooledBinaryReader _brServerContext, ushort _channel)`
- 272 · [pub] `public virtual void OnUnlockedServer(int _unlockingPlayerID, ushort _channel)`
- 276 · [pub] `public void SetUserAccessing(bool _bUserAccessing)`
- 281 · [pub] `public bool IsUserAccessing()`
- 286 · [pub] `public void SetModified()`
- 291 · [pub] `public Chunk GetChunk()`
- 296 · [pub] `public Vector3i ToWorldPos()`
- 301 · [pub] `public Vector3 ToWorldCenterPos()`
- 306 · [prot] `public bool CommandIs(ReadOnlySpan<char> _givenCommand, string _compareCommand)`

### World

`src/World.cs:14-5316` · 5303 LOC · class · база: WorldBase, IBlockAccess, IChunkAccess, IChunkCallback · домен WORLD_CHUNKS

Мир: чанки, блоки (GetBlock/SetBlock), сущности, локальные игроки, спавн, биомы, TileEntity

**Поля**

- 94 · [pub] `public const int cCollisionBlocks = 5`
- 96 · [pub] `public ulong worldTime`
- 98 · [pub] `public int DawnHour`
- 100 · [pub] `public int DuskHour`
- 102 · [pub] `public float Gravity = 0.08f`
- 104 · [pub] `public DictionaryList<int, Entity> Entities = new DictionaryList<int, Entity>()`
- 106 · [pub] `public DictionaryList<int, EntityPlayer> Players = new DictionaryList<int, EntityPlayer>()`
- 108 · [pub] `public List<EntityAlive> EntityAlives = new List<EntityAlive>()`
- 110 · [pub] `public EntityAsyncManager entityAsyncManager`
- 112 · [pub] `public NetEntityDistribution entityDistributer`
- 114 · [pub] `public NetEntityPackageQueue netEntityPackageQueue`
- 116 · [pub] `public AIDirector aiDirector`
- 118 · [pub] `public Manager audioManager`
- 120 · [pub] `public Conductor dmsConductor`
- 122 · [pub] `public IGameManager gameManager`
- 124 · [pub] `public int Seed`
- 126 · [pub] `public WorldBiomes Biomes`
- 128 · [pub] `public SpawnManagerBiomes biomeSpawnManager`
- 130 · [pub] `public BiomeIntensity LocalPlayerBiomeIntensityStandingOn = BiomeIntensity.Default`
- 132 · [pub] `public WorldCreationData wcd`
- 137 · [pub] `public ChunkManager m_ChunkManager`
- 139 · [pub] `public SharedChunkObserverCache m_SharedChunkObserverCache`
- 141 · [pub] `public readonly PrefabCache m_PrefabCache = new PrefabCache()`
- 143 · [pub] `public EventPrefabsClient m_EventPrefabsClient`
- 145 · [pub] `public WorldEnvironment m_WorldEnvironment`
- 147 · [pub] `public BiomeAtmosphereEffects BiomeAtmosphereEffects`
- 149 · [pub] `public FlatAreaManager FlatAreaManager`
- 151 · [pub] `public static bool IsSplatMapAvailable`
- 153 · [pub] `public List<SSpawnedEntity> Last4Spawned = new List<SSpawnedEntity>()`
- 155 · [pub] `public int playerEntityUpdateCount`
- 157 · [pub] `public int clientLastEntityId`
- 159 · [pub] `public Transform EntitiesTransform`
- 188 · [pub] `public const int SleeperVolumeWorldStateSaveVersion = 1`
- 199 · [pub] `public const int TriggerVolumeWorldStateSaveVersion = 1`
- 210 · [pub] `public const int WallVolumeWorldStateSaveVersion = 1`
- 230 · [pub] `public TriggerManager triggerManager`
- 232 · [pub] `public static bool BiomeProgressionEnabled = true`
- 234 · [pub] `public static bool TemperatureSurvival = true`
- 236 · [pub] `public static bool MapEnabled = true`
- 238 · [pub] `public static int BloodMoonWarningHour = 8`
- 240 · [pub] `public static float StormFrequency = 1f`
- 242 · [priv] `public static int[][] supportOrder = new int[8][] { new int[8] { 0, 7, 1, 6, 2, 4, 3, 5 }, new int[8] { 0, 2, 1, 7, 3, 4, 6, 5 }, new int[8] { 2, 1, 3, 0, 4, 6, 5, 7`
- 255 · [priv] `public static int[] supportOffsets = new int[16] { 0, 1, 1, 1, 1, 0, 1, -1, 0, -1, -1, -1, -1, 0, -1, 1 }`
- 277 · [priv] `public const int cCollCacheSize = 50`
- 304 · [prot] `public Queue<Vector3i> fallingBlocks = new Queue<Vector3i>()`
- 307 · [prot] `public HashSet<Vector3i> fallingBlockSet = new HashSet<Vector3i>()`
- 310 · [prot] `public Queue<List<Vector3i>> fallingGroups = new Queue<List<Vector3i>>()`
- 313 · [prot] `public HashSet<Vector3i> groupedBlocks = new HashSet<Vector3i>()`
- 316 · [prot] `public HashSet<Vector3i> processedBlocks = new HashSet<Vector3i>()`
- 328 · [priv] `public const int cWorldNavExtent = 2900`
- 331 · [priv] `public const int cWorldRWGBorder = 90`
- 334 · [pub] `public const float cEdgeHard = 50f`
- 336 · [pub] `public const float cEdgeSoft = 80f`
- 338 · [priv] `public const int cEdgeMinWorldSize = 1024`
- 341 · [priv] `public static List<TraderArea> traderAreas`
- 344 · [pub] `public static TraderAreaStates SandboxUseTraderArea = TraderAreaStates.Default`
- 346 · [priv] `public const int cTraderPlacingProtection = 2`
- 349 · [pub] `public bool isEventBloodMoon`
- 351 · [pub] `public ulong eventWorldTime`
- 353 · [pub] `public int WorldDay`
- 355 · [pub] `public int WorldHour`
- 357 · [prot] `public HashSet<BlockValueRef> pendingUpgradeDowngradeBlocks = new HashSet<BlockValueRef>()`
**Свойства**

- 360 · [pub] `public WorldState WorldState => ...`
- 362 · [pub] `public string Guid {get}`
- 374 · [pub] `public List<TraderArea> TraderAreas => ...`
**Методы**

- 380 · [pub] `public virtual void Init(IGameManager _gameManager, WorldBiomes _biomes)`
- 398 · [pub] `public IEnumerator LoadWorld(string _levelName, PathAbstractions.AbstractedLocation _worldLocation, bool _fixedSizeCC = false)`
- 613 · [pub] `public void Save()`
- 631 · [pub] `public void SaveDecorations()`
- 636 · [pub] `public void SaveWorldState()`
- 642 · [pub] `public virtual void UnloadWorld(bool _bUnloadRespawnableEntities)`
- 673 · [pub] `public virtual void Cleanup()`
- 757 · [pub] `public void ClearCaches()`
- 764 · [pub] `public long GetNextChunkToProvide()`
- 769 · [pub] `public virtual IEnumerator CreateChunkCluster(EnumChunkProviderId _chunkProviderId, string _clusterName, PathAbstractions.AbstractedLocation _worldLocation, bool _bF`
- 779 · [pub] `public override void AddLocalPlayer(EntityPlayerLocal _localPlayer)`
- 791 · [pub] `public override void RemoveLocalPlayer(EntityPlayerLocal _localPlayer)`
- 796 · [pub] `public override List<EntityPlayerLocal> GetLocalPlayers()`
- 801 · [pub] `public override bool IsLocalPlayer(int _playerId)`
- 811 · [pub] `public override EntityPlayerLocal GetLocalPlayerFromID(int _playerId)`
- 816 · [pub] `public override EntityPlayerLocal GetClosestLocalPlayer(Vector3 _position)`
- 835 · [pub] `public override Vector3 GetVectorToClosestLocalPlayer(Vector3 _position)`
- 840 · [pub] `public override float GetSquaredDistanceToClosestLocalPlayer(Vector3 _position)`
- 845 · [pub] `public override float GetDistanceToClosestLocalPlayer(Vector3 _position)`
- 850 · [pub] `public void SetLocalPlayer(EntityPlayerLocal _thePlayer)`
- 858 · [pub] `public override EntityPlayerLocal GetPrimaryPlayer()`
- 863 · [pub] `public int GetPrimaryPlayerId()`
- 872 · [pub] `public override List<EntityPlayer> GetPlayers()`
- 877 · [pub] `public void GetSunAndBlockColors(Vector3i _worldBlockPos, out byte sunLight, out byte blockLight)`
- 892 · [pub] `public override float GetLightBrightness(Vector3i blockPos)`
- 909 · [pub] `public override int GetBlockLightValue(Vector3i blockPos)`
- 927 · [pub] `public override sbyte GetDensity(int _x, int _y, int _z)`
- 937 · [pub] `public void SetDensity(Vector3i _pos, sbyte _density, bool _bFoceDensity = false)`
- 942 · [pub] `public long GetTexture(int _x, int _y, int _z, int channel = 0)`
- 947 · [pub] `public TextureFullArray GetTextureFullArray(int _x, int _y, int _z)`
- 952 · [pub] `public void SetTexture(int _x, int _y, int _z, long _tex, int channel = 0)`
- 957 · [pub] `public override byte GetStability(int worldX, int worldY, int worldZ)`
- 962 · [pub] `public override byte GetStability(Vector3i _pos)`
- 967 · [pub] `public override void SetStability(int worldX, int worldY, int worldZ, byte stab)`
- 972 · [pub] `public override void SetStability(Vector3i _pos, byte stab)`
- 977 · [pub] `public override byte GetHeight(int worldX, int worldZ)`
- 982 · [pub] `public byte GetTerrainHeight(int worldX, int worldZ)`
- 987 · [pub] `public float GetHeightAt(float worldX, float worldZ)`
- 992 · [pub] `public bool GetWaterAt(float worldX, float worldZ)`
- 1019 · [pub] `public override bool IsWater(int _x, int _y, int _z)`
- 1035 · [pub] `public override bool IsWater(Vector3i _pos)`
- 1040 · [pub] `public override bool IsWater(Vector3 _pos)`
- 1045 · [pub] `public override bool IsAir(int _x, int _y, int _z)`
- 1061 · [pub] `public bool CheckForLevelNearbyHeights(float worldX, float worldZ, int distance)`
- 1112 · [pub] `public bool FindRandomSpawnPointNearRandomPlayer(int maxLightValue, out int x, out int y, out int z)`
- 1132 · [pub] `public bool FindRandomSpawnPointNearPlayer(Entity _entityPlayer, int maxLightValue, out int x, out int y, out int z, int maxDistance)`
- 1137 · [pub] `public bool FindRandomSpawnPointNearPositionUnderground(Vector3 _pos, int maxLightValue, out int x, out int y, out int z, Vector3 maxDistance)`
- 1166 · [pub] `public bool FindRandomSpawnPointNearPosition(Vector3 _pos, int maxLightValue, out int x, out int y, out int z, Vector3 maxDistance, bool _bOnGround, bool _bIgnoreCan`
- 1200 · [priv] `public bool isPositionInRangeOfBedrolls(Vector3 _position)`
- 1220 · [pub] `public bool GetRandomSpawnPositionMinMaxToRandomPlayer(int _minRange, int _maxRange, bool _bConsiderBedrolls, out EntityPlayer _player, out Vector3 _position)`
- 1290 · [pub] `public bool GetMobRandomSpawnPosWithWater(Vector3 _targetPos, int _minRange, int _maxRange, int _minPlayerRange, bool _checkBedrolls, out Vector3 _position)`
- 1303 · [pub] `public bool GetRandomSpawnPositionMinMaxToPosition(Vector3 _targetPos, int _minRange, int _maxRange, int _minPlayerRange, bool _checkBedrolls, out Vector3 _position,`
- 1376 · [pub] `public bool GetRandomSpawnPositionInAreaMinMaxToPlayers(Rect _area, int _minDistance, int UNUSED_maxDistance, bool _checkBedrolls, out Vector3 _position, out Chunk _`
- 1427 · [priv] `public bool isPositionFarFromPlayers(Vector3 _position, int _minDistance)`
- 1441 · [pub] `public Vector3 FindSupportingBlockPos(Vector3 pos)`
- 1490 · [pub] `public float GetTerrainOffset(Vector3i _blockPos)`
- 1502 · [pub] `public bool IsInPlayfield(Chunk _c)`
- 1520 · [pub] `public override BlockValue GetBlock(int x, int y, int z)`
- 1525 · [pub] `public WaterValue GetWater(int _x, int _y, int _z)`
- 1530 · [pub] `public WaterValue GetWater(Vector3i _pos)`
- 1535 · [pub] `public float GetWaterPercent(Vector3i _pos)`
- 1540 · [pub] `public override PropValue GetProp(int chunkX, int chunkZ, int propId)`
- 1545 · [pub] `public override PropValue GetProp(long chunkKey, int propId)`
- 1550 · [pub] `public void HandleWaterLevelChanged(Vector3i _pos, float _waterPercent)`
- 1555 · [pub] `public BiomeDefinition GetBiome(string _name)`
- 1560 · [pub] `public BiomeDefinition GetBiome(int _x, int _z)`
- 1571 · [pub] `public BiomeDefinition GetBiomeInWorld(int _x, int _z)`
- 1585 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public override IChunk GetChunkSync(int chunkX, int chunkZ)`
- 1591 · [pub] `public override IChunk GetChunkSync(long _key)`
- 1596 · [pub] `public bool IsChunkAreaLoaded(Vector3 _position)`
- 1601 · [pub] `public bool IsChunkAreaLoaded(int _blockPosX, int _, int _blockPosZ)`
- 1620 · [pub] `public bool IsChunkAreaCollidersLoaded(Vector3 _position)`
- 1625 · [pub] `public bool IsChunkAreaCollidersLoaded(int _blockPosX, int _blockPosZ)`
- 1645 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static int toChunkXZ(int _v)`
- 1651 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector2i toChunkXZ(Vector2i _v)`
- 1657 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector2i toChunkXZ(Vector3 _v)`
- 1663 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector2i toChunkXZ(Vector3i _v)`
- 1669 · [pub] `public static Vector3i toChunkXYZCube(Vector3 _v)`
- 1674 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector3i toChunkXYZ(Vector3i _v)`
- 1680 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static int toChunkY(int _v)`
- 1686 · [pub] `public static Vector3 toChunkXyzWorldPos(Vector3i _v)`
- 1691 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector3i toBlock(Vector3i _p)`
- 1700 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector3i toBlock(int _x, int _y, int _z)`
- 1706 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static int toBlockXZ(int _v)`
- 1712 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static int toBlockY(int _v)`
- 1718 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector3 blockToTransformPos(WorldBase _world, BlockValueRef _bvRef)`
- 1730 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector3 blockToTransformPos(Vector3i _blockPos)`
- 1736 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector3 blockToTransformPos(WorldBase _world, PropRef _propRef)`
- 1744 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public static Vector3i worldToBlockPos(Vector3 _worldPos)`
- 1750 · [pub] `public override void SetBlocksRPC(List<BlockChangeInfo> _blockChangeInfo)`
- 1755 · [pub] `public BlockValue SetBlock(Vector3i _blockPos, BlockValue _blockValue, bool bNotify, bool updateLight)`
- 1760 · [pub] `public override void SetPropsRPC(List<PropChangeInfo> _changes)`
- 1765 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool IsDaytime()`
- 1771 · [pub] `public bool IsDark()`
- 1789 · [pub] `public override TileEntity GetTileEntity(Vector3i _pos)`
- 1805 · [pub] `public void RemoveTileEntity(TileEntity _te)`
- 1818 · [pub] `public BlockTrigger GetBlockTrigger(Vector3i _pos)`
- 1834 · [pub] `public void OnUpdateTick(float _partialTicks, ArraySegment<long> _activeChunks)`
- 1900 · [pub] `public bool UncullPOI(PrefabInstance _pi)`
- 1910 · [pub] `public void UncullChunk(Chunk _c)`
- 1918 · [priv] `public void checkPOIUnculling()`
- 1949 · [priv] `public void updateChunksToUncull()`
- 2002 · [pub] `public Vector3[] GetRandomSpawnPointPositions(int _count)`
- 2034 · [pub] `public Vector3 ClipBoundsMove(Entity _entity, Bounds _aabb, Vector3 move, Vector3 expandDir, float stepHeight)`
- 2197 · [pub] `public List<Bounds> GetCollidingBounds(Entity _entity, Bounds _aabb, List<Bounds> collidingBoundingBoxes)`
- 2328 · [pub] `public List<Entity> GetEntitiesInBounds(Entity _excludeEntity, Bounds _aabbOfEntity)`
- 2345 · [pub] `public List<Entity> GetEntitiesInBounds(Entity _excludeEntity, Bounds _aabbOfEntity, bool _isAlive)`
- 2362 · [pub] `public List<EntityAlive> GetLivingEntitiesInBounds(EntityAlive _excludeEntity, Bounds _aabbOfEntity)`
- 2379 · [pub] `public void GetEntitiesInBounds(FastTags<TagGroup.Global> _tags, Bounds _bb, List<Entity> _list)`
- 2394 · [pub] `public List<Entity> GetEntitiesInBounds(Type _class, Bounds _bb, List<Entity> _list)`
- 2410 · [pub] `public void GetEntitiesAround(EntityFlags _mask, Vector3 _pos, float _radius, List<Entity> _list)`
- 2425 · [pub] `public void GetEntitiesAround(EntityFlags _flags, EntityFlags _mask, Vector3 _pos, float _radius, List<Entity> _list)`
- 2441 · [pub] `public int GetEntityAliveCount(EntityFlags _flags, EntityFlags _mask)`
- 2455 · [pub] `public void GetPlayersAround(Vector3 _pos, float _radius, List<EntityPlayer> _list)`
- 2468 · [pub] `public void SetEntitiesVisibleNearToLocalPlayer()`
- 2487 · [pub] `public void TickEntities(float _partialTicks)`
- 2529 · [pub] `public void TickEntitiesFlush()`
- 2534 · [pub] `public void TickEntitiesSlice()`
- 2539 · [priv] `public void TickEntitiesSlice(int count)`
- 2554 · [priv] `public void TickEntity(Entity e, float _partialTicks)`
- 2621 · [priv] `public void TickEntityRemove(Entity e)`
- 2631 · [pub] `public void EntityActivityUpdate()`
- 2700 · [priv] `public void addToChunk(Entity e)`
- 2709 · [pub] `public override void UnloadEntities(List<Entity> _entityList, bool _forceUnload = false)`
- 2721 · [pub] `public override Entity RemoveEntity(int _entityId, EnumRemoveEntityReason _reason)`
- 2732 · [pub] `public void unloadEntity(Entity _e, EnumRemoveEntityReason _reason)`
- 2824 · [pub] `public override Entity GetEntity(int _entityId)`
- 2831 · [pub] `public override void ChangeClientEntityIdToServer(int _clientEntityId, int _serverEntityId)`
- 2843 · [pub] `public void SpawnEntityInWorld(Entity _entity)`
- 2915 · [pub] `public void AddEntityToMap(Entity _entity)`
- 2959 · [pub] `public void RemoveEntityFromMap(Entity _entity, EnumRemoveEntityReason _reason)`
- 3019 · [pub] `public void RefreshEntitiesOnMap()`
- 3028 · [pub] `public void LockAreaMasterChunksAround(Vector3i _blockPos, ulong _worldTimeToLock)`
- 3048 · [pub] `public bool IsWaterInBounds(Bounds _aabb)`
- 3074 · [pub] `public bool IsMaterialInBounds(Bounds _aabb, MaterialBlock _material)`
- 3098 · [pub] `public void ClearFallingBlocksForChunks(HashSetLong chunks)`
- 3141 · [pub] `public override void AddFallingBlocks(IList<Vector3i> _list)`
- 3149 · [pub] `public void AddFallingBlock(Vector3i _blockPos, bool includeOversized = false)`
- 3162 · [pub] `public void LetBlocksFall()`
- 3226 · [priv] `public void GroupFallingBlocks()`
- 3301 · [priv] `public void CreateFallingBlockGroup(List<Vector3i> groupBlocks)`
- 3322 · [priv] `public BlockValue[] GetBlockValues(List<Vector3i> groupBlocks)`
- 3333 · [priv] `public TextureFullArray[] GetBlockTextureFullArrays(List<Vector3i> groupBlocks)`
- 3344 · [pub] `public override IGameManager GetGameManager()`
- 3349 · [pub] `public override Manager GetAudioManager()`
- 3354 · [pub] `public override AIDirector GetAIDirector()`
- 3359 · [pub] `public override bool IsRemote()`
- 3364 · [pub] `public EntityPlayer GetClosestPlayer(float _x, float _y, float _z, int _notFromThisTeam, double _maxDistance)`
- 3384 · [pub] `public EntityPlayer GetClosestPlayer(Entity _entity, float _distMax, bool _isDead)`
- 3389 · [pub] `public EntityPlayer GetClosestPlayer(Vector3 _pos, float _distMax, bool _isDead)`
- 3414 · [pub] `public EntityPlayer GetClosestPlayerSeen(EntityAlive _entity, float _distMax, float lightMin)`
- 3440 · [pub] `public bool IsPlayerAliveAndNear(Vector3 _pos, float _distMax)`
- 3454 · [pub] `public override WorldBlockTicker GetWBT()`
- 3459 · [pub] `public override bool IsOpenSkyAbove(int _x, int _y, int _z)`
- 3468 · [pub] `public override bool IsEditor()`
- 3473 · [pub] `public int GetGameMode()`
- 3478 · [pub] `public SpawnManagerDynamic GetDynamiceSpawnManager()`
- 3483 · [pub] `public override bool CanPlaceLandProtectionBlockAt(Vector3i blockPos, PersistentPlayerData lpRelative)`
- 3528 · [pub] `public bool IsEmptyPosition(Vector3i blockPos)`
- 3567 · [pub] `public override bool CanPickupBlockAt(Vector3i blockPos, PersistentPlayerData lpRelative)`
- 3576 · [pub] `public override bool CanPlaceBlockAt(Vector3i blockPos, PersistentPlayerData lpRelative, bool traderAllowed = false)`
- 3619 · [pub] `public override float GetLandProtectionHardnessModifier(Vector3i blockPos, EntityAlive lpRelative, PersistentPlayerData ppData)`
- 3679 · [priv] `public float GetLandProtectionHardnessModifier(Chunk chunk, Vector3i blockPos, PersistentPlayerData lpRelative, int halfClaimSize)`
- 3722 · [pub] `public override bool IsMyLandProtectedBlock(Vector3i worldBlockPos, PersistentPlayerData lpRelative)`
- 3727 · [pub] `public override bool IsMyLandProtectedBlock(Vector3i worldBlockPos, PersistentPlayerData lpRelative, bool traderAllowed = false)`
- 3766 · [priv] `public bool IsLandProtectedBlock(Chunk chunk, Vector3i blockPos, PersistentPlayerData lpRelative, int claimSize, int deadZone, bool forKeystone)`
- 3814 · [priv] `public bool IsMyLandClaimInChunk(Chunk chunk, Vector3i blockPos, PersistentPlayerData lpRelative, int claimSize, int deadZone, bool forKeystone)`
- 3854 · [pub] `public override EnumLandClaimOwner GetLandClaimOwner(Vector3i worldBlockPos, PersistentPlayerData lpRelative)`
- 3894 · [priv] `public EnumLandClaimOwner GetLandClaimOwner(Chunk chunk, Vector3i blockPos, PersistentPlayerData lpRelative, int claimSize, int deadZone, bool forKeystone)`
- 3938 · [pub] `public bool GetLandClaimOwnerInParty(EntityPlayer player, PersistentPlayerData lpRelative)`
- 3978 · [priv] `public bool GetLandClaimOwnerInParty(Chunk chunk, EntityPlayer player, Vector3i blockPos, PersistentPlayerData lpRelative, int claimSize, int deadZone)`
- 4030 · [pub] `public bool IsLandProtectionValidForPlayer(PersistentPlayerData ppData)`
- 4040 · [pub] `public float GetLandProtectionHardnessModifierForPlayer(PersistentPlayerData ppData)`
- 4082 · [pub] `public float GetDecorationOffsetY(Vector3i _blockPos)`
- 4089 · [pub] `public EnumDecoAllowed GetDecoAllowedAt(int _x, int _z)`
- 4094 · [pub] `public void SetDecoAllowedAt(int _x, int _z, EnumDecoAllowed _decoAllowed)`
- 4099 · [pub] `public Vector3 GetTerrainNormalAt(int _x, int _z)`
- 4104 · [pub] `public bool GetWorldExtent(out Vector3i _minSize, out Vector3i _maxSize)`
- 4109 · [pub] `public virtual bool IsPositionAvailable(Vector3 _position)`
- 4129 · [pub] `public bool GetBiomeIntensity(Vector3i _position, out BiomeIntensity _biomeIntensity)`
- 4141 · [pub] `public bool CanMobsSpawnAtPos(Vector3 _pos)`
- 4147 · [pub] `public bool CanSleeperSpawnAtPos(Vector3 _pos, bool _checkBelow)`
- 4153 · [pub] `public bool CanPlayersSpawnAtPos(Vector3 _pos, bool _bAllowToSpawnOnAirPos = false)`
- 4159 · [pub] `public void CheckEntityCollisionWithBlocks(Entity _entity)`
- 4171 · [pub] `public void OnChunkAdded(Chunk _c)`
- 4179 · [pub] `public void OnChunkBeforeRemove(Chunk _c)`
- 4192 · [pub] `public void OnChunkBeforeSave(Chunk _c)`
- 4200 · [priv] `public void updateChunkAddedRemovedCallbacks()`
- 4227 · [pub] `public override ulong GetWorldTime()`
- 4232 · [pub] `public override WorldCreationData GetWorldCreationData()`
- 4237 · [pub] `public bool IsEntityInRange(int _entityId, int _refEntity, int _range)`
- 4250 · [pub] `public bool IsEntityInRange(int _entityId, Vector3 _position, int _range)`
- 4259 · [pub] `public bool IsPositionInBounds(Vector3 position)`
- 4277 · [pub] `public float InBoundsForPlayersPercent(Vector3 _pos)`
- 4294 · [pub] `public bool AdjustBoundsForPlayers(ref Vector3 _pos, float _padPercent)`
- 4334 · [pub] `public bool IsPositionRadiated(Vector3 position)`
- 4345 · [pub] `public bool IsPositionWithinPOI(Vector3 position, int offset)`
- 4350 · [pub] `public PrefabInstance GetPOIAtPosition(Vector3 _position, FastTags<TagGroup.Poi>? _excludeTags = null, FastTags<TagGroup.Poi>? _requiredTags = null)`
- 4355 · [pub] `public void GetPOIsAtXZ(int _xMin, int _xMax, int _zMin, int _zMax, List<PrefabInstance> _list)`
- 4360 · [pub] `public Vector3 ClampToValidWorldPos(Vector3 position)`
- 4379 · [pub] `public Vector3 ClampToValidWorldPosForMap(Vector2 position)`
- 4387 · [pub] `public void ObjectOnMapAdd(MapObject _mo)`
- 4395 · [pub] `public void ObjectOnMapRemove(EnumMapObjectType _type, int _key)`
- 4403 · [pub] `public void ObjectOnMapRemove(EnumMapObjectType _type, Vector3 _position)`
- 4411 · [pub] `public void ObjectOnMapRemove(EnumMapObjectType _type)`
- 4419 · [pub] `public List<MapObject> GetObjectOnMapList(EnumMapObjectType _type)`
- 4428 · [pub] `public void DebugAddSpawnedEntity(Entity entity)`
- 4448 · [pub] `public static void SetWorldAreas(List<TraderArea> _traders)`
- 4453 · [priv] `public void SetupTraders()`
- 4472 · [pub] `public bool IsWithinTraderArea(Vector3i _worldBlockPos)`
- 4477 · [pub] `public bool IsWithinTraderPlacingProtection(Vector3i _worldBlockPos)`
- 4491 · [pub] `public bool IsWithinTraderPlacingProtection(Bounds _bounds)`
- 4508 · [pub] `public bool IsWithinTraderArea(Vector3i _minPos, Vector3i _maxPos)`
- 4517 · [pub] `public TraderArea GetTraderAreaAt(Vector3i _pos)`
- 4522 · [pub] `public TraderArea GetTraderAreaOuterAt(Vector3i _pos, int offset)`
- 4527 · [pub] `public override int AddSleeperVolume(SleeperVolume _sleeperVolume)`
- 4544 · [pub] `public override int FindSleeperVolume(Vector3i mins, Vector3i maxs)`
- 4556 · [pub] `public override SleeperVolume GetSleeperVolume(int index)`
- 4568 · [pub] `public void GetAllSleeperVolumes(List<(int, SleeperVolume)> _volumes)`
- 4579 · [pub] `public void CheckSleeperVolumeTouching(EntityPlayer _player)`
- 4605 · [pub] `public void CheckSleeperVolumeNoise(Vector3 position)`
- 4631 · [pub] `public void WriteSleeperVolumes(PooledBinaryWriter _bw)`
- 4645 · [priv] `public void ReadSleeperVolumes(int _version, PooledBinaryReader _br)`
- 4688 · [priv] `public void SetupSleeperVolumes()`
- 4697 · [pub] `public void NotifySleeperVolumesEntityDied(EntityAlive entity)`
- 4708 · [priv] `public void TickSleeperVolumes()`
- 4721 · [pub] `public void RemoveSleeperVolumesFor(PrefabInstance _prefabInstance)`
- 4736 · [pub] `public override int AddTriggerVolume(TriggerVolume _triggerVolume)`
- 4753 · [pub] `public override void ResetTriggerVolumes(long chunkKey)`
- 4769 · [pub] `public override void ResetSleeperVolumes(long chunkKey)`
- 4785 · [pub] `public void ResetSleeperVolumes()`
- 4796 · [pub] `public override int FindTriggerVolume(Vector3i mins, Vector3i maxs)`
- 4808 · [pub] `public override TriggerVolume GetTriggerVolume(int index)`
- 4820 · [pub] `public void CheckTriggerVolumeTrigger(EntityPlayer _player)`
- 4842 · [pub] `public void WriteTriggerVolumes(PooledBinaryWriter _bw)`
- 4856 · [priv] `public void ReadTriggerVolumes(int _version, PooledBinaryReader _br)`
- 4899 · [priv] `public void SetupTriggerVolumes()`
- 4908 · [pub] `public void RemoveTriggerVolumesFor(PrefabInstance prefabInstance)`
- 4923 · [pub] `public override int AddWallVolume(WallVolume _wallVolume)`
- 4945 · [pub] `public void AddWallVolumeAt(int _index, WallVolume _wallVolume)`
- 4965 · [pub] `public void RemoveWallVolumeAt(int _index)`
- 4983 · [pub] `public override int FindWallVolume(Vector3i mins, Vector3i maxs)`
- 4995 · [pub] `public override WallVolume GetWallVolume(int index)`
- 5007 · [pub] `public override List<(int, WallVolume)> GetAllWallVolumes()`
- 5020 · [pub] `public override bool HasWallVolumes(List<int> _wallVolumeIds)`
- 5035 · [pub] `public void WriteWallVolumes(PooledBinaryWriter _bw)`
- 5049 · [priv] `public void ReadWallVolumes(int _version, PooledBinaryReader _br)`
- 5092 · [pub] `public void SetWallVolumesForClient(List<(int, WallVolume)> wallVolumeData)`
- 5103 · [priv] `public void SetupWallVolumes()`
- 5112 · [pub] `public void RemoveWallVolumesFor(PrefabInstance prefabInstance)`
- 5131 · [pub] `public void AddBlockData(Vector3i v3i, object bd)`
- 5136 · [pub] `public object GetBlockData(Vector3i v3i)`
- 5145 · [pub] `public void ClearBlockData(Vector3i v3i)`
- 5150 · [pub] `public void RebuildTerrain(HashSetLong _chunks, Vector3i _areaStart, Vector3i _areaSize, bool _bStopStabilityUpdate, bool _bRegenerateChunk, bool _bFillEmptyBlocks, `
- 5155 · [pub] `public override GameRandom GetGameRandom()`
- 5160 · [pub] `public float RandomRange(float _min, float _max)`
- 5165 · [priv] `public void DuskDawnInit()`
- 5171 · [pub] `public void SetTime(ulong _time)`
- 5180 · [pub] `public void SetTimeJump(ulong _time, bool _isSeek = false)`
- 5190 · [pub] `public bool IsWorldEvent(WorldEvent _event)`
- 5199 · [priv] `public void WorldEventUpdateTime()`
- 5247 · [pub] `public override void AddPendingDowngradeBlock(BlockValueRef _bvRef)`
- 5252 · [pub] `public override bool TryRetrieveAndRemovePendingDowngradeBlock(BlockValueRef _bvRef)`
- 5262 · [pub] `public IEnumerator ResetPOIS(List<PrefabInstance> prefabInstances, FastTags<TagGroup.Global> questTags, int entityID, int[] sharedWith, QuestClass questClass)`
- 5307 · [pub] `public bool IsRandomWorld()`

### GameManager

`src/GameManager.cs:25-5988` · 5964 LOC · class · база: MonoBehaviour, IGameManager · домен GAME_CORE

Центральный менеджер игры (6000 строк): запуск (ModManager.LoadMods → RegisterCommands → loadStaticData → StartGame), RPC серверу/клиенту (SetBlocksRPC, ItemDropServer, ExplosionServer), респавн, чат, мир

**Поля**

- 77 · [priv] `[NonSerialized] public const int cMinSpawnDistanceFromTrader = 250`
- 81 · [priv] `[NonSerialized] public const int cMaxSpawnDistanceFromTrader = 750`
- 85 · [pub] `public static int frameCount`
- 87 · [pub] `public static float frameTime`
- 89 · [pub] `public static int fixedUpdateCount`
- 91 · [pub] `public AudioSource UIAudioSource`
- 93 · [pub] `public AudioClip BackgroundMusicClip`
- 95 · [pub] `public AudioClip CreditsSongClip`
- 97 · [pub] `public bool DebugAILines`
- 99 · [pub] `public bool DebugAIAim`
- 101 · [pub] `public StabilityViewer stabilityViewer`
- 115 · [pub] `public static bool enableNetworkdPrioritization = true`
- 117 · [pub] `public static bool unreliableNetPackets = true`
- 119 · [pub] `public static ServerDateTimeResult ServerClockSync`
- 121 · [pub] `public NetPackageMetrics netpackageMetrics`
- 123 · [pub] `public bool showOpenerMovieOnLoad`
- 125 · [pub] `public bool GameHasStarted`
- 127 · [pub] `public RuntimeAnimatorController FirstPersonWeaponAnimatorController`
- 129 · [pub] `public RuntimeAnimatorController ThirdPersonWeaponAnimatorController`
- 131 · [pub] `public Color backgroundColor = Color.white`
- 137 · [pub] `public static bool bPhysicsActive`
- 139 · [pub] `public static bool bTickingActive`
- 141 · [pub] `public static bool bSavingActive = true`
- 143 · [pub] `public static bool bShowDecorBlocks = true`
- 145 · [pub] `public static bool bShowLootBlocks = true`
- 147 · [pub] `public static bool bShowPaintables = true`
- 149 · [pub] `public static bool bShowUnpaintables = true`
- 151 · [pub] `public static bool bShowTerrain = true`
- 153 · [pub] `public static bool bVolumeBlocksEditing`
- 155 · [pub] `public static bool bHideMainMenuNextTime`
- 157 · [pub] `public static bool bRecordNextSession`
- 159 · [pub] `public static bool bPlayRecordedSession`
- 161 · [priv] `[NonSerialized] public static bool isDedicatedChecked = false`
- 165 · [priv] `[NonSerialized] public static bool isDedicated = false`
- 185 · [pub] `public bool worldInitInfoReceived`
- 187 · [pub] `public bool clientReceivedWorldTimeFromServer`
- 201 · [pub] `public FPS fps = new FPS(5f)`
- 219 · [pub] `public AdminTools adminTools`
- 221 · [pub] `public PersistentPlayerList persistentPlayers`
- 223 · [pub] `public PersistentPlayerData persistentLocalPlayer`
- 225 · [prot] `[NonSerialized] public GUIWindowManager windowManager`
- 229 · [prot] `[NonSerialized] public NGUIWindowManager nguiWindowManager`
- 233 · [pub] `public LootManager lootManager`
- 235 · [pub] `public TraderManager traderManager`
- 265 · [pub] `public bool bCursorVisible = true`
- 323 · [pub] `public GameStateManager gameStateManager`
- 325 · [pub] `public PrefabLODManager prefabLODManager`
- 359 · [pub] `public static long MaxMemoryConsumption`
- 365 · [pub] `public static GameManager Instance`
- 367 · [pub] `public TriggerEffectManager triggerEffectManager`
- 381 · [pub] `public bool bStaticDataLoadSync`
- 383 · [pub] `public bool bStaticDataLoaded`
- 385 · [pub] `public string CurrentLoadAction`
- 415 · [pub] `public bool canSpawnPlayer`
- 445 · [priv] `[NonSerialized] public static List<string> materialsBefore = null`
- 449 · [priv] `[NonSerialized] public static float unusedAssetsTimer = 0f`
- 453 · [priv] `[NonSerialized] public static bool runningAssetsUnused = false`
- 477 · [priv] `[NonSerialized] public static readonly float fileDownloadTimeout = 5f`
- 481 · [pub] `public static bool DebugCensorship`
**Свойства**

- 487 · [pub] `public static bool IsDedicatedServer {get}`
- 507 · [priv] `[field: NonSerialized] public bool GameIsFocused {get}`
- 516 · [pub] `public bool IsMouseCursorVisible {get}`
- 528 · [priv] `[field: NonSerialized] public bool IsStartingGame {get}`
- 537 · [pub] `public bool IsQuitting => ...`
- 539 · [pub] `public World World {}`
- 548 · [priv] `[field: NonSerialized] public static bool UpdatingRemoteResources {get}`
- 557 · [priv] `[field: NonSerialized] public static bool RemoteResourcesLoaded {get}`
- 566 · [pub] `public int persistentPlayerCount {}`
**Методы**

- 581 · [priv] `public IEnumerator waitForGameStart()`
- 615 · [pub] `public void ShowBackground(bool show)`
- 638 · [pub] `public bool ShowBackground()`
- 643 · [pub] `public void IncreaseBackgroundColor()`
- 667 · [pub] `public void DecreaseBackgroundColor()`
- 691 · [pub] `public void BackgroundColorNext()`
- 700 · [pub] `public void BackgroundColorPrev()`
- 709 · [priv] `public void OnUserDetailsUpdated(IPlatformUserData userData, string name)`
- 718 · [pub] `public void ApplyAllOptions()`
- 726 · [prot] `public void Awake()`
- 944 · [priv] `public void InitMultiSourceUiAtlases(GameObject _parent)`
- 1004 · [priv] `public void AddGreyscaleItemIconAtlas(INGUIAtlas _atlas, bool _isLoadingInGame)`
- 1022 · [pub] `public void AddWindows(GUIWindowManager _guiWindowManager)`
- 1033 · [priv] `public IEnumerator loadStaticData()`
- 1049 · [pub] `public void StartGame(bool _offline)`
- 1062 · [priv] `public IEnumerator startGameCo(bool _offline)`
- 1172 · [priv] `public void ResetUnprotectedChunksOnLoad(EnumResetUnprotectedChunksGroupingMode _resetChunksMode)`
- 1183 · [priv] `public void updateTimeOfDay()`
- 1230 · [priv] `public void updateSendClientPlayerPositionToServer()`
- 1346 · [priv] `public void FixedUpdate()`
- 1352 · [prot] `public void Update()`
- 1358 · [priv] `public void gmUpdate()`
- 1627 · [pub] `public void LateUpdate()`
- 1639 · [priv] `public bool UpdateTick()`
- 1697 · [priv] `public void OnNetworkStateChanged(bool connectionState)`
- 1706 · [priv] `public void OnApplicationResume()`
- 1720 · [priv] `public void UpdateMultiplayerServices()`
- 1747 · [priv] `public static string GetLocalizationKey(EMultiShutReason _reason)`
- 1760 · [priv] `public void ShutdownMultiplayerServices(EMultiShutReason _reason)`
- 1766 · [priv] `public IEnumerator ShutdownMultiplayerServicesCoroutine(EMultiShutReason _reason)`
- 1877 · [priv] `public void OnShutdownMultiplayerServicesMessageBoxClosed()`
- 1886 · [pub] `public void CreateStabilityViewer()`
- 1894 · [pub] `public void ClearStabilityViewer()`
- 1904 · [priv] `public void setLocalPlayerEntity(EntityPlayerLocal _playerEntity)`
- 1957 · [priv] `public IEnumerator StartAsServer(bool _offline)`
- 2185 · [priv] `public IEnumerator LogPlayerJoinServerEventAnalyticsCoroutine()`
- 2274 · [priv] `public void LogServerStartEventAnalytics(bool isOffline)`
- 2399 · [priv] `public void StartAsClient()`
- 2428 · [pub] `public bool IsSafeToConnect()`
- 2437 · [pub] `public bool IsSafeToDisconnect()`
- 2454 · [pub] `public void Disconnect()`
- 2511 · [prot] `public IEnumerator disconnectLater()`
- 2521 · [pub] `public void SaveAndCleanupWorld()`
- 2756 · [priv] `public void ShutdownMultiplayerServicesNow()`
- 2776 · [pub] `public void SaveWorld()`
- 2784 · [pub] `public void SaveLocalPlayerData()`
- 2804 · [pub] `public void Cleanup()`
- 2828 · [prot] `public bool OnApplicationQuit()`
- 2856 · [pub] `public void OnApplicationFocus(bool _focus)`
- 2894 · [priv] `public bool isAnyModalWindowOpen()`
- 2908 · [pub] `public bool isAnyCursorWindowOpen(LocalPlayerUI _ui = null)`
- 2928 · [pub] `public void SetCursorEnabledOverride(bool _bOverrideOn, bool _bOverrideState)`
- 2937 · [pub] `public bool GetCursorEnabledOverride()`
- 2942 · [priv] `public void setCursorEnabled(bool _e)`
- 2956 · [priv] `public IEnumerator ApplicationQuitCo(float _delay)`
- 2992 · [pub] `public void ShowMessagePlayerDenied(GameUtils.KickPlayerData _kickData)`
- 2998 · [pub] `public void ShowMessageServerAuthFailed(string _message)`
- 3004 · [pub] `public void PlayerLoginRPC(ClientInfo _cInfo, string _playerName, (PlatformUserIdentifierAbs userId, string token) _platformUserAndToken, (PlatformUserIdentifierAbs `
- 3011 · [pub] `public IEnumerator RequestToEnterGame(ClientInfo _cInfo)`
- 3058 · [pub] `public void WorldInfo(string _gameMode, string _levelName, string _gameName, string _guid, PersistentPlayerList _playerList, ulong _ticks, bool _fixedSizeCC, bool _f`
- 3068 · [priv] `public IEnumerator worldInfoCo(string _levelName, string _gameName, bool _fixedSizeCC, bool _firstTimeJoin, Dictionary<string, uint> _worldFileHashes, long _worldDat`
- 3266 · [pub] `public void DoSpawn()`
- 3279 · [pub] `public void RequestToSpawn(int _nearEntityId = -1)`
- 3284 · [pub] `public void ChunkClusterInfo(string _name, bool _bInifiniteTerrain, Vector2i _cMin, Vector2i _cMax, Vector3 _pos)`
- 3289 · [priv] `public IEnumerator chunkClusterInfoCo(string _name, bool _bInifiniteTerrain, Vector2i _cMin, Vector2i _cMax, Vector3 _pos)`
- 3312 · [pub] `public void RequestToSpawnPlayer(ClientInfo _cInfo, int _chunkViewDim, PlayerProfile _playerProfile, int _nearEntityId)`
- 3463 · [pub] `public void PersistentPlayerLogin(PersistentPlayerData ppData)`
- 3481 · [pub] `public void HandlePersistentPlayerDisconnected(int _entityId)`
- 3491 · [pub] `public void PlayerId(int _playerId, int _teamNumber, PlayerDataFile _playerDataFile, int _chunkViewDim)`
- 3546 · [pub] `public void PlayerSpawnedInWorld(ClientInfo _cInfo, RespawnType _respawnReason, Vector3i _pos, int _entityId)`
- 3581 · [priv] `public void HandleFirstSpawnInteractions(PlayerInteraction _interaction)`
- 3619 · [pub] `public void PlayerDisconnected(ClientInfo _cInfo)`
- 3642 · [pub] `public void SavePlayerData(ClientInfo _cInfo, PlayerDataFile _playerDataFile)`
- 3674 · [priv] `public PlatformUserIdentifierAbs getPersistentPlayerID(ClientInfo _cInfo)`
- 3680 · [priv] `public PersistentPlayerData getPersistentPlayerData(ClientInfo _cInfo)`
- 3686 · [pub] `public PersistentPlayerList GetPersistentPlayerList()`
- 3691 · [pub] `public PersistentPlayerData GetPersistentLocalPlayer()`
- 3696 · [priv] `public IEnumerator createWorld(string _levelName, PathAbstractions.AbstractedLocation _worldLocation, string _sGameName, bool _fixedSizeCC = false)`
- 3810 · [pub] `public SpawnPointList GetSpawnPointList()`
- 3815 · [pub] `public ChunkManager.ChunkObserver AddChunkObserver(Vector3 _initialPosition, bool _bBuildVisualMeshAround, int _viewDim, int _entityIdToSendChunksTo)`
- 3820 · [pub] `public void RemoveChunkObserver(ChunkManager.ChunkObserver _observer)`
- 3825 · [pub] `public void ExplosionServer(Vector3 _worldPos, Vector3i _blockPos, Quaternion _rotation, ExplosionData _explosionData, int _entityId, float _delay, bool _bRemoveBloc`
- 3845 · [prot] `public IEnumerator explodeLater(Vector3 _position, Vector3i _blockPos, Quaternion _rotation, ExplosionData _explosionData, int _entityId, ItemValue _itemValueExplosi`
- 3852 · [priv] `public void explode(Vector3 _worldPos, Vector3i _blockPos, Quaternion _rotation, ExplosionData _explosionData, int _entityId, ItemValue _itemValueExplosionSource)`
- 3914 · [pub] `public GameObject ExplosionClient(Vector3 _center, Quaternion _rotation, int _index, int _blastPower, float _blastRadius, float _blockDamage, int _entityId, List<Blo`
- 3934 · [priv] `public void ExplodeGroupFrameUpdate()`
- 3979 · [pub] `public void ChangeBlocks(PlatformUserIdentifierAbs persistentPlayerId, List<BlockChangeInfo> _blocksToChange)`
- 4174 · [pub] `public void ChangeProps(PlatformUserIdentifierAbs persistentPlayerId, List<PropChangeInfo> propsToChange)`
- 4214 · [pub] `public void SetBlocksRPC(List<BlockChangeInfo> _changes, PlatformUserIdentifierAbs _persistentPlayerId = null)`
- 4228 · [pub] `public void SetPropsRPC(List<PropChangeInfo> _changes, PlatformUserIdentifierAbs _persistentPlayerId = null)`
- 4242 · [pub] `public void SetBlocksOnClients(int _exceptThisEntityId, NetPackageSetBlock package)`
- 4247 · [pub] `public void SetPropsOnClients(int _exceptThisEntityId, NetPackageSetProp package)`
- 4252 · [pub] `public void SetWaterRPC(NetPackageWaterSet package)`
- 4273 · [priv] `public void updateBlockParticles()`
- 4291 · [pub] `public void SpawnBlockParticleEffect(Vector3i _blockPos, ParticleEffect _pe)`
- 4299 · [pub] `public bool HasBlockParticleEffect(Vector3i _blockPos)`
- 4304 · [pub] `public Transform GetBlockParticleEffect(Vector3i _blockPos)`
- 4309 · [pub] `public void RemoveBlockParticleEffect(Vector3i _blockPos)`
- 4333 · [pub] `public void SpawnParticleEffectServer(ParticleEffect _pe, int _entityId, bool _forceCreation = false, bool _worldSpawn = false)`
- 4349 · [pub] `public Transform SpawnParticleEffectClientForceCreation(ParticleEffect _pe, int _entityThatCausedIt, bool _worldSpawn)`
- 4354 · [pub] `public void SpawnParticleEffectClient(ParticleEffect _pe, int _entityThatCausedIt, bool _forceCreation = false, bool _worldSpawn = false)`
- 4359 · [priv] `public void PhysicsInit()`
- 4365 · [priv] `public void PhysicsContactEvent(PhysicsScene scene, NativeArray<ContactPairHeader>.ReadOnly pairHeaders)`
- 4387 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public bool IsEditMode()`
- 4393 · [pub] `public void GameMessage(EnumGameMessages _type, EntityAlive _mainEntity, EntityAlive _otherEntity)`
- 4432 · [pub] `public void GameMessageServer(ClientInfo _cInfo, EnumGameMessages _type, int _mainEntityId, int _secondaryEntityId)`
- 4452 · [priv] `public void FinishGameMessageServer(ClientInfo _cInfo, EnumGameMessages _type, int _mainEntityId, int _secondaryEntityId, string _mainName)`
- 4469 · [pub] `public string DisplayGameMessage(EnumGameMessages _type, int _mainEntity, int _secondaryEntity = -1, bool _log = true)`
- 4525 · [pub] `public void ChatMessageServer(ClientInfo _cInfo, EChatType _chatType, int _senderEntityId, string _msg, List<int> _recipientEntityIds, EMessageSender _msgSender, Gen`
- 4567 · [pub] `public void ChatMessageClient(EChatType _chatType, int _senderEntityId, string _msg, List<int> _recipientEntityIds, EMessageSender _msgSender, GeneratedTextManager.B`
- 4582 · [pub] `public void RemoveChunk(long _chunkKey)`
- 4587 · [pub] `public IBlockTool GetActiveBlockTool()`
- 4596 · [pub] `public void SetActiveBlockTool(IBlockTool _tool)`
- 4601 · [pub] `public DynamicPrefabDecorator GetDynamicPrefabDecorator()`
- 4610 · [pub] `public void SimpleRPC(int _entityId, SimpleRPCType _rpcType, bool _bExeLocal, bool _bOnlyLocal)`
- 4642 · [pub] `public void ItemDropServer(ItemStack _itemStack, Vector3 _dropPos, Vector3 _randomPosAdd, int _entityId = -1, float _lifetime = 60f, bool _bDropPosIsRelativeToHead =`
- 4647 · [pub] `public void ItemDropServer(ItemStack _itemStack, Vector3 _dropPos, Vector3 _randomPosAdd, Vector3 _initialMotion, int _entityId = -1, float _lifetime = 60f, bool _bD`
- 4747 · [pub] `public void AddExpServer(int _entityId, string UNUSED_skill, int _experience)`
- 4755 · [pub] `public void AddScoreServer(int _entityId, int _zombieKills, int _playerKills, int _otherTeamnumber, int _conditions)`
- 4776 · [pub] `public void AwardKill(EntityAlive killer, EntityAlive killedEntity)`
- 4788 · [pub] `public void ItemReloadServer(int _entityId)`
- 4804 · [pub] `public void ItemReloadClient(int _entityId)`
- 4816 · [pub] `public void ItemActionEffectsServer(int _entityId, int _slotIdx, int _itemActionIdx, int _firingState, Vector3 _startPos, Vector3 _direction, int _userData = 0)`
- 4837 · [pub] `public void ItemActionEffectsClient(int _entityId, int _slotIdx, int _itemActionIdx, int _firingState, Vector3 _startPos, Vector3 _direction, int _userData = 0)`
- 4861 · [pub] `public void SetWorldTime(ulong _worldTime)`
- 4873 · [pub] `public void AddVelocityToEntityServer(int _entityId, Vector3 _velToAdd)`
- 4887 · [pub] `public void PickupBlockServer(Vector3i _blockPos, BlockValue _blockValue, int _playerId, PlatformUserIdentifierAbs persistentPlayerId = null)`
- 4911 · [pub] `public void PickupBlockClient(Vector3i _blockPos, BlockValue _blockValue, int _playerId)`
- 4930 · [pub] `public void PlaySoundAtPositionServer(Vector3 _pos, string _audioClipName, AudioRolloffMode _mode, int _distance, float _volumeScale = 1f)`
- 4935 · [pub] `public void PlaySoundAtPositionServer(Vector3 _pos, string _audioClipName, AudioRolloffMode _mode, int _distance, int _entityId, float _volumeScale = 1f)`
- 4959 · [pub] `public void PlaySoundAtPositionClient(Vector3 _pos, string _audioClipName, AudioRolloffMode _mode, int _distance, float _volumeScale)`
- 4971 · [pub] `public void WaypointInviteServer(Waypoint _waypoint, EnumWaypointInviteMode _inviteMode, int _inviterEntityId)`
- 5030 · [pub] `public void RemovePartyInvitesFromAllPlayers(EntityPlayer _player)`
- 5042 · [pub] `public void WaypointInviteClient(Waypoint _waypoint, EnumWaypointInviteMode _inviteMode, int _inviterEntityId, EntityPlayerLocal _player = null)`
- 5082 · [pub] `public void QuestShareServer(NetPackageSharedQuest.SharedQuestData sqd)`
- 5098 · [pub] `public void QuestShareClient(NetPackageSharedQuest.SharedQuestData sqd, EntityPlayerLocal _player = null)`
- 5126 · [pub] `public void SharedKillServer(int _entityID, int _killerID, float _xpModifier = 1f)`
- 5171 · [pub] `public void SharedKillClient(int _entityTypeID, int _xp, EntityPlayerLocal _player = null, int _entityID = -1, int _killerID = -1)`
- 5190 · [pub] `public IEnumerator ShowExitingGameUICoroutine()`
- 5201 · [pub] `public static void ShowTooltipMP(EntityPlayer _player, string _text, string _alertSound = "")`
- 5213 · [pub] `public static void ShowTooltip(EntityPlayerLocal _player, string _text, bool _showImmediately = false, bool _pinTooltip = false, float _timeout = 0f)`
- 5218 · [pub] `public static void ShowTooltip(EntityPlayerLocal _player, string _text, string _arg, string _alertSound = null, ToolTipEvent _handler = null, bool _showImmediately =`
- 5223 · [pub] `public static void ShowTooltip(EntityPlayerLocal _player, string _text, string[] _args, string _alertSound = null, ToolTipEvent _handler = null, bool _showImmediatel`
- 5231 · [pub] `public static void RemovePinnedTooltip(EntityPlayerLocal _player, string _key)`
- 5239 · [pub] `public void ClearTooltips(NGUIWindowManager _nguiWindowManager)`
- 5247 · [pub] `public void ClearCurrentTooltip(NGUIWindowManager _nguiWindowManager)`
- 5255 · [pub] `public void SetToolTipPause(NGUIWindowManager _nguiWindowManager, bool _isPaused)`
- 5263 · [pub] `public static void ShowSubtitle(XUi _xui, string speaker, string content, float duration, bool centerAlign = false)`
- 5268 · [pub] `public static void PlayVideo(string id, bool skippable, XUiC_VideoPlayer.DelegateOnVideoFinished callback = null)`
- 5273 · [pub] `public static bool IsVideoPlaying()`
- 5278 · [pub] `public void CheckDestroyTileEntity(ITileEntity _te, Vector3i _blockPos)`
- 5288 · [pub] `public void DropContentOfLootContainerServer(BlockValue _bvOld, Vector3i _worldPos, TEFeatureStorage _teOld = null)`
- 5318 · [pub] `public void DropContentInLootContainerServer(int _droppedByID, string _containerEntity, Vector3 _pos, ItemStack[] _items, bool _skipIfEmpty = false, Vector3? increme`
- 5356 · [pub] `public GameStateManager GetGameStateManager()`
- 5361 · [pub] `public void IdMappingReceived(string _name, byte[] _data)`
- 5383 · [pub] `public void SetSpawnPointList(SpawnPointList _startPoints)`
- 5388 · [priv] `public IEnumerator setSpawnPointListCo(SpawnPointList _startPoints)`
- 5401 · [pub] `public void RequestToSpawnEntityServer(EntityCreationData _ecd)`
- 5415 · [pub] `public Entity SpawnEntityServer(EntityCreationData _ecd)`
- 5444 · [priv] `public void LocalPlayerInventoryChanged()`
- 5450 · [pub] `public void TriggerSendOfLocalPlayerDataFile(float _sendItInSeconds)`
- 5455 · [priv] `public void doSendLocalInventory(EntityPlayerLocal _player)`
- 5468 · [priv] `public void doSendLocalPlayerData(EntityPlayerLocal _player)`
- 5483 · [pub] `public void SetPauseWindowEffects(bool _bOn)`
- 5498 · [pub] `public static bool ReportUnusedAssets(bool bStart = false)`
- 5572 · [pub] `public bool IsPaused()`
- 5577 · [pub] `public void Pause(bool _bOn)`
- 5582 · [priv] `public void updatePauseState()`
- 5640 · [pub] `public void AddLMPPersistentPlayerData(EntityPlayerLocal _playerEntity)`
- 5644 · [pub] `public void SetBlockTextureServer(BlockValueRef _bvRef, BlockFace _blockFace, int _idx, int _playerIdThatChanged, byte _channel = byte.MaxValue)`
- 5658 · [pub] `public void SetBlockTextureClient(BlockValueRef _bvRef, BlockFace _blockFace, int _idx, byte _channel)`
- 5689 · [priv] `public void handleGlobalActions()`
- 5724 · [pub] `public static bool IsSplatMapAvailable()`
- 5734 · [pub] `public static void LoadRemoteResources(RemoteResourcesCompleteHandler _callback = null)`
- 5754 · [priv] `public IEnumerator UpdateRemoteResourcesRoutine(RemoteResourcesCompleteHandler _callback)`
- 5830 · [priv] `public void EulaProviderCallback(IRemoteFileStorage.EFileDownloadResult _result, string _errorDetails, byte[] _data)`
- 5845 · [priv] `public bool LoadEulaXML(byte[] _data, out string contents)`
- 5873 · [pub] `public static bool HasAcceptedLatestEula()`
- 5878 · [priv] `public void BacktraceConfigProviderCallback(IRemoteFileStorage.EFileDownloadResult _result, string _errorDetails, byte[] _data)`
- 5897 · [priv] `public void GamelogConfigProviderCallback(IRemoteFileStorage.EFileDownloadResult result, string errorDetails, byte[] data)`
- 5916 · [pub] `public bool IsGoreCensored()`
- 5925 · [priv] `public void CalculatePersistentPlayerCount(string worldName, string saveName, UserDataStorageType storage)`
- 5947 · [pub] `public void OnResolutionChanged(int width, int height)`
- 5952 · [priv] `public void RefreshRefreshRate()`
- 5958 · [priv] `public void UpdateFPSCap()`
- 5984 · [pub] `public void OnAnalyticsSessionRefreshed()`

### GamePrefs

`src/GamePrefs.cs:8-1035` · 1028 LOC · class · база: — · домен GAME_CORE

Настройки игры (EnumGamePrefs; 317 ключей), Load/Save, Get*/Set

**Поля**

- 53 · [priv] `public static PropertyDecl[] s_propertyList`
- 59 · [priv] `public static BaseSandboxOption[] sandboxReferences`
- 62 · [priv] `public static GamePrefs m_Instance`
- 65 · [priv] `public static List<IGamePrefsChangedListener> listeners = new List<IGamePrefsChangedListener>()`
**Свойства**

- 68 · [pub] `public static GamePrefs Instance {get}`
**Методы**

- 82 · [priv] `public static void initPropertyDecl()`
- 402 · [pub] `public static void InitPropertyDeclarations()`
- 411 · [pub] `public static void InitPrefs()`
- 421 · [pub] `public static PropertyDecl[] GetPropertyList()`
- 426 · [priv] `public void Load()`
- 467 · [pub] `public void Load(string sdfFileName)`
- 551 · [pub] `public void Save(string sdfFileName)`
- 563 · [pub] `public void Save(string sdfFileName, List<EnumGamePrefs> prefsToSave)`
- 603 · [pub] `public void Save()`
- 636 · [pub] `public static object Parse(EnumGamePrefs _enum, string _val)`
- 666 · [pub] `public static string GetString(EnumGamePrefs _eProperty)`
- 679 · [pub] `public static float GetFloat(EnumGamePrefs _eProperty)`
- 708 · [pub] `public static int GetInt(EnumGamePrefs _eProperty)`
- 737 · [pub] `public static bool GetBool(EnumGamePrefs _eProperty)`
- 766 · [pub] `public static void SetupSandboxReferences()`
- 779 · [pub] `public static object GetObject(EnumGamePrefs _eProperty)`
- 790 · [priv] `public static int find(EnumGamePrefs _eProperty)`
- 803 · [pub] `public static bool Exists(EnumGamePrefs _eProperty)`
- 808 · [pub] `public static void SetPersistent(EnumGamePrefs _eProperty, bool _bPersistent)`
- 825 · [priv] `public void SetObjectInternal(EnumGamePrefs _eProperty, object _value)`
- 840 · [pub] `public static void SetObject(EnumGamePrefs _eProperty, object _value)`
- 845 · [pub] `public static void Set(EnumGamePrefs _eProperty, int _value)`
- 850 · [pub] `public static void Set(EnumGamePrefs _eProperty, float _value)`
- 855 · [pub] `public static void Set(EnumGamePrefs _eProperty, string _value)`
- 860 · [pub] `public static void Set(EnumGamePrefs _eProperty, bool _value)`
- 865 · [pub] `public static object[] GetSettingsCopy()`
- 872 · [pub] `public static void ApplySettingsCopy(object[] _settings)`
- 877 · [pub] `public static bool IsDefault(EnumGamePrefs _eProperty)`
- 892 · [pub] `public static object GetDefault(EnumGamePrefs _eProperty)`
- 906 · [pub] `public static EnumType? GetPrefType(EnumGamePrefs _eProperty)`
- 920 · [priv] `public static void PrintNonStockWarning(PropertyDecl prop, object curVal, object allowedMin, object allowedMax = null)`
- 933 · [pub] `public static bool HasStockSettings()`
- 1016 · [pub] `public static void AddChangeListener(IGamePrefsChangedListener _listener)`
- 1021 · [pub] `public static void RemoveChangeListener(IGamePrefsChangedListener _listener)`
- 1026 · [priv] `public static void notifyListeners(EnumGamePrefs _enum)`

### GameStats

`src/GameStats.cs:5-404` · 400 LOC · class · база: — · домен GAME_CORE

Серверные настройки мира (EnumGameStats, синхронизируются клиентам)

**Поля**

- 39 · [priv] `public static GameStats m_Instance`
**Свойства**

- 42 · [pub] `public static GameStats Instance {get}`
**Методы**

- 58 · [priv] `public void initPropertyDecl()`
- 144 · [priv] `public void initDefault()`
- 156 · [pub] `public void Write(BinaryWriter _write)`
- 186 · [pub] `public void Read(BinaryReader _reader)`
- 217 · [pub] `public static object Parse(EnumGameStats _enum, string _val)`
- 235 · [pub] `public static string GetString(EnumGameStats _eProperty)`
- 248 · [pub] `public static float GetFloat(EnumGameStats _eProperty)`
- 269 · [pub] `public static int GetInt(EnumGameStats _eProperty)`
- 290 · [pub] `public static bool GetBool(EnumGameStats _eProperty)`
- 311 · [pub] `public static void SetupSandboxReferences()`
- 335 · [pub] `public static object GetObject(EnumGameStats _eProperty)`
- 340 · [priv] `public static int find(EnumGameStats _eProperty)`
- 353 · [pub] `public static void SetObject(EnumGameStats _eProperty, object _value)`
- 362 · [pub] `public static void Set(EnumGameStats _eProperty, int _value)`
- 367 · [pub] `public static void Set(EnumGameStats _eProperty, float _value)`
- 372 · [pub] `public static void Set(EnumGameStats _eProperty, string _value)`
- 377 · [pub] `public static void Set(EnumGameStats _eProperty, bool _value)`
- 382 · [pub] `public static bool IsDefault(EnumGameStats _eProperty)`
- 391 · [pub] `public static EnumType? GetStatType(EnumGameStats _eProperty)`

### Localization

`src/Localization.cs:10-784` · 775 LOC · class · база: — · домен GAME_CORE

Локализация: Get(key), LoadPatchDictionaries (CSV модов), языки, форматирование

**Поля**

- 12 · [pub] `public const string DefaultLanguage = "english"`
- 14 · [pub] `public const string HeaderKey = "KEY"`
- 16 · [priv] `public const string KeepLoadedColumnName = "KeepLoaded"`
- 19 · [priv] `public const string UsedInMainMenuColumnName = "UsedInMainMenu"`
- 22 · [priv] `public static readonly string[] ignoredMetaColumnNames = new string[4] { "File", "Type", "NoTranslate", "Context / Alternate Text" }`
- 25 · [pub] `public const string MainLocalizationFilename = "Localization.csv"`
- 27 · [priv] `public static readonly List<string> allLanguages = new List<string>()`
- 30 · [priv] `public static readonly Dictionary<string, int> languageToColumnIndex = new CaseInsensitiveStringDictionary<int>()`
- 33 · [priv] `public static Dictionary<string, string[]> mDictionary`
- 36 · [priv] `public static Dictionary<string, string[]> mDictionaryCaseInsensitive`
- 39 · [priv] `public static readonly Dictionary<string, bool[]> patchedCells = new Dictionary<string, bool[]>()`
- 42 · [priv] `public static int defaultLanguageIndex = -1`
- 45 · [priv] `public static int currentLanguageIndex = -1`
- 48 · [priv] `public static string platformLanguage`
- 51 · [priv] `public static bool initialized`
- 54 · [priv] `public static readonly Regex languageHeaderMatcher = new Regex("^[A-Za-z]+$")`
**Свойства**

- 57 · [priv] `public static bool LocalizationChecks {get}`
- 65 · [pub] `public static Dictionary<string, string[]> Dictionary {get}`
- 74 · [pub] `public static string[] KnownLanguages {get}`
- 83 · [pub] `public static string ActiveLanguage {get; set}`
- 104 · [pub] `public static string RequestedLanguage {get}`
- 121 · [pub] `public static int TotalKeys {get}`
- 130 · [priv] `public static byte[] PatchedData {get}`
**Методы**

- 140 · [priv] `public static void checkLoaded(bool _throwExc = false)`
- 153 · [pub] `public static void Init()`
- 187 · [pub] `public static bool ReloadBaseLocalization()`
- 192 · [pub] `public static bool LoadAndSelectLanguage(bool _forceReload = false)`
- 206 · [priv] `public static bool loadBaseDictionaries()`
- 224 · [pub] `public static bool LoadPatchDictionaries(string _modName, string _folder, bool _loadingInGame)`
- 241 · [pub] `public static bool LoadServerPatchDictionary(byte[] _data)`
- 253 · [pub] `public static void UnloadMetaData()`
- 294 · [pub] `public static void UnloadUnusedLanguages()`
- 331 · [priv] `public static (int defaultLanguage, int userLanguage) findUserLanguageColumns(string[] _headerColumns, string _userLanguage)`
- 354 · [priv] `public static bool selectLanguage()`
- 368 · [priv] `public static void updateLanguages()`
- 385 · [pub] `public static void WriteCsv()`
- 454 · [priv] `public static bool getLanguageEntry(string[] _entry, int _languageColumn, out string _result, string _localizationCheckPrefix = "L_")`
- 479 · [pub] `public static string Get(string _key, bool _caseInsensitive = false, string _languageName = null)`
- 514 · [pub] `public static bool Exists(string _key, bool _caseInsensitive = false)`
- 528 · [pub] `public static bool TryGet(string _key, out string _localizedString)`
- 539 · [pub] `public static string FormatListAnd(params object[] _items)`
- 544 · [pub] `public static string FormatListOr(params object[] _items)`
- 549 · [priv] `public static string formatListX(string _listXTwo, string _listXStart, string _listXMiddle, string _listXEnd, object[] _items)`
- 583 · [pub] `public static IEnumerable<KeyValuePair<string, string[]>> EnumerateAll()`
- 591 · [pub] `public static string GetCurrentLocale()`
- 612 · [priv] `public static bool loadCsv(string _filename, bool _patch = false)`
- 618 · [priv] `public static bool loadCsv(byte[] _asset, bool _patch = false, bool _serverData = false)`
- 685 · [priv] `public static void addCsv(BetterList<string> _temp, int[] _colTranslationTable, int _newLength, int _origColIndexUsedInMainMenu, bool _serverData = false)`
- 766 · [pub] `public static int EstimateOwnedBytes()`

### GameRandom

`src/GameRandom.cs:5-278` · 274 LOC · class · база: IMemoryPoolableObject · домен GAME_CORE

Детерминированный ГСЧ игры (RandomRange/RandomFloat/…)

**Поля**

- 7 · [priv] `public const int MBIG = int.MaxValue`
- 10 · [priv] `public const int MSEED = 161803398`
- 13 · [priv] `public const int MZ = 0`
**Свойства**

- 25 · [pub] `public double RandomDouble => ...`
- 27 · [pub] `public float RandomFloat => ...`
- 29 · [pub] `public int RandomInt => ...`
- 31 · [pub] `public Vector2 RandomInsideUnitCircle {get}`
- 40 · [pub] `public Vector2 RandomOnUnitCircle {get}`
- 49 · [pub] `public Vector3 RandomOnUnitCircleXZ {get}`
- 58 · [pub] `public Vector3 RandomInsideUnitSphere => ...`
- 60 · [pub] `public Vector3 RandomOnUnitSphere => ...`
- 62 · [pub] `public float RandomGaussian {get}`
**Методы**

- 80 · [pub] `public void SetSeed(int _seed)`
- 85 · [pub] `public void SetLock()`
- 89 · [pub] `public void Cleanup()`
- 93 · [pub] `public void Reset()`
- 97 · [pub] `public float RandomRange(float _maxExclusive)`
- 102 · [pub] `public float RandomRange(float _min, float _maxExclusive)`
- 107 · [pub] `public int RandomRange(int _maxExclusive)`
- 112 · [pub] `public int RandomRange(int _min, int _maxExclusive)`
- 117 · [priv] `public static void log(string _format, params object[] _values)`
- 123 · [priv] `public void InternalSetSeed(int Seed)`
- 157 · [priv] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public double Sample()`
- 164 · [priv] `public int InternalSample()`
- 192 · [pub] `public int PeekSample()`
- 216 · [priv] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public int Next()`
- 223 · [priv] `public double GetSampleForLargeRange()`
- 234 · [priv] `public int Next(int minValue, int maxValue)`
- 249 · [priv] `public int Next(int maxValue)`
- 259 · [priv] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public double NextDouble()`
- 266 · [priv] `public void NextBytes(byte[] buffer)`

### Explosion

`src/Explosion.cs:6-470` · 465 LOC · class · база: — · домен WORLD_CHUNKS

Взрывы: урон блокам/сущностям (AttackBlocks/AttackEntites)

**Конструкторы**

- 62 · [pub] `public Explosion(World _world, Vector3 _worldPos, Vector3i _blockPos, ExplosionData _explosionData, int _entityId)`
**Поля**

- 24 · [pub] `public Dictionary<Vector3i, BlockChangeInfo> ChangedBlockPositions`
- 44 · [priv] `public static FastTags<TagGroup.Global> explosionTag = FastTags<TagGroup.Global>.Parse("explosion")`
- 47 · [priv] `public const float cDisintegrationEpicenterPercent = 0.67f`
- 50 · [priv] `public const float cMinZombiesForDisintegration = 4f`
- 53 · [priv] `public const float cMinZombiesForDisintegrationPercent = 0.8f`
- 56 · [priv] `public const float cStepDistance = 0.51f`
- 59 · [priv] `public static Dictionary<int, DamageRecord> hitEntities = new Dictionary<int, DamageRecord>()`
**Методы**

- 73 · [pub] `public void AttackBlocks(int _entityThatCausedExplosion, ItemValue _itemValueExplosionSource)`
- 255 · [pub] `public void AttackEntites(int _entityThatCausedExplosion, ItemValue _itemValueExplosionSource, EnumDamageTypes damageType)`
- 463 · [priv] `[Conditional("DEBUG_EXPLOSION_LOG")] public static void log(string format, params object[] args)`

### XUi

`src/XUi.cs:9-1597` · 1589 LOC · class · база: MonoBehaviour · домен UI_XUI

Корень UI (MonoBehaviour): загрузка XUi XML (PatchAndLoadXuiXml), окна/группы окон, ссылки на текущие слоты, масштаб

**Поля**

- 48 · [priv] `[NonSerialized] public static int lastScreenHeight`
- 52 · [priv] `[NonSerialized] public static float pixelRatioFactor`
- 56 · [priv] `[NonSerialized] public static UIRoot uiRoot`
- 60 · [priv] `[NonSerialized] public static bool inGameMenuOpen`
- 64 · [pub] `public NGUIFont[] NGUIFonts`
- 66 · [pub] `public List<XUiWindowGroup> WindowGroups`
- 84 · [pub] `public XUiM_PlayerInventory PlayerInventory`
- 86 · [pub] `public XUiM_PlayerEquipment PlayerEquipment`
- 88 · [pub] `public XUiM_Vehicle Vehicle`
- 90 · [pub] `public XUiM_AssembleItem AssembleItem`
- 92 · [pub] `public XUiM_Quest QuestTracker`
- 94 · [pub] `public XUiM_Recipes Recipes`
- 96 · [pub] `public XUiM_Trader Trader`
- 98 · [pub] `public XUiM_Dialog Dialog`
- 100 · [pub] `public XUiC_BuffPopoutList BuffPopoutList`
- 102 · [pub] `public XUiC_CollectedItemList CollectedItemList`
- 104 · [pub] `public XUiC_Radial RadialWindow`
- 106 · [pub] `public XUiC_GamepadCalloutWindow CalloutWindow`
- 140 · [priv] `[NonSerialized] public static readonly List<UIBasicSprite> getXUiWindowWorldBoundsList = new List<UIBasicSprite>()`
- 152 · [pub] `public readonly DictionaryList<string, StackPanel> StackPanels = new DictionaryList<string, StackPanel>()`
- 210 · [priv] `[NonSerialized] public static Vector2 previousPagingVector = Vector2.zero`
- 214 · [priv] `[NonSerialized] public static float pagingRepeatTimer`
- 218 · [priv] `[NonSerialized] public static bool initialPagingInput`
- 222 · [priv] `[NonSerialized] public static readonly List<XUiV_Window> forceInputStyleChangedWindowsList = new List<XUiV_Window>()`
**Свойства**

- 226 · [pub] `public static bool InGameMenuOpen {get; set}`
- 257 · [pub] `public float BackgroundGlobalOpacity {get}`
- 270 · [pub] `public float ForegroundGlobalOpacity {get}`
- 283 · [priv] `[field: NonSerialized] public XUiC_DragAndDropWindow DragAndDropWindow {get; set}`
- 287 · [priv] `[field: NonSerialized] public XUiC_OnScreenIcons OnScreenIconsWindow {get; set}`
- 291 · [priv] `[field: NonSerialized] public XUiC_ToolTip ToolTipWindow {get; set}`
- 295 · [priv] `[field: NonSerialized] public XUiC_PopupMenu PopupMenuWindow {get; set}`
- 299 · [priv] `[field: NonSerialized] public XUiC_SaveIndicator SaveIndicator {get; set}`
- 303 · [priv] `[field: NonSerialized] public XUiC_WorkstationToolGrid CurrentWorkstationToolGrid {get; set}`
- 307 · [priv] `[field: NonSerialized] public XUiC_WorkstationFuelGrid CurrentWorkstationFuelGrid {get; set}`
- 311 · [priv] `[field: NonSerialized] public XUiC_WorkstationInputGrid CurrentWorkstationInputGrid {get; set}`
- 315 · [priv] `[field: NonSerialized] public XUiC_WorkstationOutputGrid CurrentWorkstationOutputGrid {get; set}`
- 319 · [priv] `[field: NonSerialized] public XUiC_DewCollectorModGrid CurrentCollectorModGrid {get; set}`
- 323 · [priv] `[field: NonSerialized] public XUiC_CollectorFuelGrid CurrentCollectorFuelGrid {get; set}`
- 327 · [priv] `[field: NonSerialized] public XUiC_CollectorFuelGrid currentCollectorCatalystGrid {get; set}`
- 331 · [priv] `[field: NonSerialized] public XUiC_CombineGrid CurrentCombineGrid {get; set}`
- 335 · [priv] `[field: NonSerialized] public XUiC_PowerSourceSlots CurrentPowerSourceSlots {get; set}`
- 339 · [priv] `[field: NonSerialized] public XUiC_PowerRangedAmmoSlots CurrentPowerAmmoSlots {get; set}`
- 343 · [priv] `[field: NonSerialized] public XUiC_SelectableEntry CurrentSelectedEntry {get; set}`
- 347 · [priv] `[field: NonSerialized] public ProgressionValue SelectedSkill {get; set}`
- 351 · [priv] `[field: NonSerialized] public TEFeatureStorage LootContainer {get; set}`
- 355 · [priv] `[field: NonSerialized] public bool IsUsingItemActionEntryUse {get; set}`
- 359 · [priv] `[field: NonSerialized] public bool IsUsingItemActionEntryPromptComplete {get; set}`
- 363 · [pub] `public bool IsReady {get; set}`
- 379 · [pub] `public LocalPlayerUI playerUI {get}`
- 391 · [pub] `public Transform StackPanelTransform => ...`
**Методы**

- 397 · [pub] `public static bool IsGameRunning()`
- 406 · [pub] `public static XUi Instantiate(LocalPlayerUI _playerUI)`
- 424 · [pub] `public static void Reload(LocalPlayerUI _playerUI)`
- 436 · [pub] `public static bool ReloadWindow(LocalPlayerUI _playerUI, string _windowGroupName)`
- 460 · [pub] `public static void SetXmlsForUi(bool _menuUi)`
- 481 · [pub] `public static IEnumerator PatchAndLoadXuiXml(string _relPathXuiFile)`
- 507 · [pub] `public void Awake()`
- 514 · [pub] `public void Init(bool _menuUi)`
- 544 · [pub] `public void Load(List<string> _windowGroupSubset = null, bool _async = false)`
- 563 · [priv] `public IEnumerator loadAsync(List<string> _windowGroupSubset = null)`
- 644 · [priv] `public void postLoadInit()`
- 666 · [priv] `public void OnDestroy()`
- 675 · [pub] `public void Shutdown(bool _destroyImmediate = false)`
- 681 · [pub] `public void Cleanup(bool _destroyImmediate = false)`
- 698 · [pub] `public void CancelLoading()`
- 707 · [pub] `public void StopAllVideo()`
- 727 · [priv] `public void addWindowOrGroupControllerTypeEntry(XUiController _controller)`
- 739 · [pub] `public void AddWindow(XUiV_Window _window)`
- 744 · [pub] `public void RemoveWindow(XUiV_Window _window)`
- 749 · [pub] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public void SetDataConnections()`
- 765 · [priv] `public void OnGamePrefChanged(EnumGamePrefs _obj)`
- 787 · [priv] `public void OnResolutionChanged(int _arg1, int _arg2)`
- 793 · [priv] `public IEnumerator delayedScaleUpdate()`
- 800 · [pub] `public void SetScale(float _scale = -1f)`
- 813 · [pub] `public float GetScale()`
- 818 · [pub] `public void LoadData<T>(string _path, Action<T> _callback) where T : UnityEngine.Object`
- 823 · [priv] `public void handleLocalPlayersChanged()`
- 839 · [pub] `public void OnUpdateDeltaTime(float _updateDeltaTime)`
- 880 · [pub] `public float GetPixelRatioFactor()`
- 892 · [pub] `public Vector2i GetXUiScreenSize()`
- 897 · [pub] `public Vector2i GetMouseXUiPosition()`
- 903 · [pub] `public Vector2i TranslateScreenVectorToXuiVector(Vector2 _screenSpaceVector)`
- 910 · [pub] `public Vector3 TranslateScreenVectorToXuiVector(Vector3 _screenSpaceVector)`
- 917 · [pub] `public Bounds GetXUiWindowScreenBounds(Transform _xuiElement, bool _includeInactive = false)`
- 925 · [priv] `public static Bounds getXUiWindowWorldBounds(Transform _xuiElement, bool _includeInactive = false)`
- 958 · [priv] `public void initStackPanels()`
- 967 · [pub] `public void SetStackPanelScale(float _scale)`
- 974 · [pub] `public void RecenterWindowGroup(XUiWindowGroup _wg, bool _forceImmediate = false)`
- 993 · [priv] `public IEnumerator recenterLater(XUiWindowGroup _wg)`
- 1009 · [priv] `public void calculateWindowGroupLayouts()`
- 1021 · [priv] `public void calculateWindowGroupLayout(XUiWindowGroup _wg)`
- 1061 · [priv] `public bool layoutWindowsInPanel(XUiWindowGroup _windowGroup, StackPanel _panel)`
- 1098 · [priv] `public void initSounds()`
- 1123 · [pub] `public void PlayMenuSound(UISoundType _soundType)`
- 1147 · [pub] `public void PlayMenuScrollSound()`
- 1152 · [pub] `public void PlayMenuClickSound()`
- 1157 · [pub] `public void PlayMenuConfirmSound()`
- 1162 · [pub] `public void PlayMenuBackSound()`
- 1167 · [pub] `public void PlayMenuSliderSound()`
- 1172 · [pub] `public XUiV_Window GetWindow(string _name)`
- 1184 · [pub] `public XUiController FindWindowGroupByName(string _name)`
- 1196 · [pub] `public XUiController GetChildById(string _id)`
- 1209 · [pub] `public List<XUiController> GetChildrenById(string _id)`
- 1219 · [pub] `public T GetChildByType<T>() where T : XUiController`
- 1232 · [pub] `public List<T> GetChildrenByType<T>() where T : XUiController`
- 1242 · [pub] `public T GetWindowByType<T>() where T : XUiController`
- 1257 · [pub] `public List<T> GetWindowsByType<T>() where T : XUiController`
- 1273 · [pub] `public XUiWindowGroup GetWindowGroupById(string _id)`
- 1285 · [pub] `public void GetOpenWindows(List<XUiV_Window> _list)`
- 1297 · [priv] `public void initAtlases()`
- 1307 · [pub] `public INGUIAtlas GetAtlasByName(string _atlasName, string _spriteName)`
- 1320 · [priv] `public void initFonts()`
- 1331 · [pub] `public NGUIFont GetUIFontByName(string _name, bool _showWarning = true)`
- 1344 · [pub] `public Transform GetAnchor(string _anchorName)`
- 1357 · [pub] `public UIAnchor GetAnchor(UIAnchor.Side _anchorSide)`
- 1362 · [priv] `public void initAnchors()`
- 1377 · [priv] `public void updateAnchors()`
- 1416 · [pub] `public void RefreshAllWindows()`
- 1427 · [pub] `public void CancelAllCrafting()`
- 1436 · [pub] `public CraftingData GetCraftingData()`
- 1472 · [pub] `public void SetCraftingData(CraftingData _cd)`
- 1477 · [priv] `public IEnumerator setCraftingDataAsync(CraftingData _cd)`
- 1512 · [pub] `public static void HandlePaging(XUi _xui, Func<bool> _onPageUp, Func<bool> _onPageDown, bool _useVerticalAxis = false)`
- 1574 · [pub] `public void UpdateWindowSoftCursorBounds(XUiV_Window _window)`
- 1579 · [pub] `public void RemoveWindowFromSoftCursorBounds(XUiV_Window _window)`
- 1588 · [pub] `public void ForceInputStyleChange()`

### XUiController

`src/XUiController.cs:8-952` · 945 LOC · class · база: IXUiElement · домен UI_XUI

База контроллеров UI: Parent/Children, Init/OnOpen/Update, GetBindingValueInternal (значения {binding}), ParseAttribute

**Поля**

- 11 · [prot] `public XUiView viewComponent`
- 14 · [prot] `public XUiController parent`
- 17 · [prot] `public readonly List<XUiController> children = new List<XUiController>()`
- 20 · [prot] `public XUiWindowGroup windowGroup`
- 23 · [pub] `public bool AlwaysUpdate`
- 25 · [pub] `public bool IsDirty`
- 27 · [pub] `public object CustomData`
- 29 · [pub] `public readonly ObservableDictionary<string, object> CustomAttributes = new ObservableDictionary<string, object>()`
- 31 · [pub] `public XUi xui`
- 42 · [pub] `public readonly BindingsManager Bindings = new BindingsManager()`
**Свойства**

- 56 · [pub] `public XUiView ViewComponent {get; set}`
- 68 · [pub] `public XUiController Parent {get; set}`
- 85 · [pub] `public List<XUiController> Children => ...`
- 87 · [pub] `public XUiWindowGroup WindowGroup {get; set}`
- 99 · [pub] `public bool IsOpen => ...`
- 101 · [pub] `[XuiXmlBinding("is_online")] public bool IsOnline => ...`
- 104 · [pub] `[XuiXmlBinding("system_time")] public DateTime SystemTime => ...`
- 107 · [pub] `[XuiXmlBinding("gamelanguage")] public string Language => ...`
- 110 · [pub] `public PlayerInputManager.InputStyle CurrentInputStyle {}`
- 119 · [pub] `public XUiController Controller => ...`
**Методы**

- 145 · [pub] `public void AutoBindComponents()`
- 150 · [pub] `public void AutoBindEvents()`
- 155 · [pub] `public virtual void Init()`
- 170 · [pub] `public virtual void Update(float _dt)`
- 203 · [pub] `public bool TryGetChildController(Type _controllerType, ReadOnlyMemory<char> _id, out XUiController _child)`
- 221 · [pub] `public bool TryGetChildController<T>(ReadOnlyMemory<char> _id, out T _child) where T : XUiController`
- 239 · [pub] `public bool TryGetChildController<T>(string _id, out T _child) where T : XUiController`
- 244 · [pub] `public XUiController[] GetChildControllers(Type _controllerType, ReadOnlyMemory<char> _id, List<XUiController> _list = null)`
- 265 · [pub] `public T[] GetChildControllers<T>(ReadOnlyMemory<char> _id, List<T> _list = null) where T : XUiController`
- 286 · [pub] `public T[] GetChildControllers<T>(string _id, List<T> _list = null) where T : XUiController`
- 291 · [pub] `public bool TryGetChildView(Type _viewType, ReadOnlyMemory<char> _id, out XUiView _child)`
- 309 · [pub] `public bool TryGetChildView<T>(ReadOnlyMemory<char> _id, out T _child) where T : XUiView`
- 327 · [pub] `public bool TryGetChildView<T>(string _id, out T _child) where T : XUiView`
- 332 · [pub] `public XUiView[] GetChildViews(Type _viewType, ReadOnlyMemory<char> _id, List<XUiView> _list = null)`
- 353 · [pub] `public T[] GetChildViews<T>(ReadOnlyMemory<char> _id, List<T> _list = null) where T : XUiView`
- 374 · [pub] `public T[] GetChildViews<T>(string _id, List<T> _list = null) where T : XUiView`
- 379 · [pub] `public bool TryGetChildByIdAndType<T>(string _id, out T _child) where T : XUiController`
- 397 · [pub] `public XUiController GetChildById(string _id)`
- 414 · [pub] `public XUiController[] GetChildrenById(string _id, List<XUiController> _list = null)`
- 435 · [pub] `public T GetChildByType<T>() where T : XUiController`
- 452 · [pub] `public T[] GetChildrenByType<T>(List<T> _list = null) where T : XUiController`
- 473 · [pub] `public T[] GetChildrenByViewType<T>(List<T> _list = null) where T : XUiView`
- 494 · [pub] `public T GetParentByType<T>() where T : XUiController`
- 508 · [pub] `public bool TryGetParentController(Type _controllerType, out XUiController _parent)`
- 523 · [pub] `public bool TryGetParentController<T>(out T _parent) where T : XUiController`
- 538 · [pub] `public bool TryGetParentView(Type _viewType, out XUiView _parent)`
- 553 · [pub] `public bool TryGetParentView<T>(out T _parent) where T : XUiView`
- 568 · [pub] `public bool IsChildOf(XUiController _controller)`
- 581 · [pub] `public bool IsSelfOrChildOf(XUiController _controller)`
- 590 · [pub] `public XUiV_Window GetParentWindow()`
- 599 · [pub] `public void MouseUpDown(bool _pressed)`
- 605 · [pub] `public virtual void Pressed(int _mouseButton)`
- 620 · [pub] `public void DoubleClicked(int _mouseButton)`
- 626 · [pub] `public void Hovered(bool _isOver)`
- 633 · [pub] `public void Scrolled(float _delta)`
- 639 · [pub] `public void Selected(bool _selected)`
- 645 · [pub] `public void Dragged(Vector2 _mouseDelta, EDragType _dragType)`
- 655 · [pub] `public void Held(EHoldType _event, float _holdDuration, float _deltaSinceLastTimedEvent = -1f)`
- 661 · [prot] `public virtual void OnHovered(bool _isOver)`
- 666 · [pub] `public virtual void OnOpen()`
- 677 · [pub] `public virtual void OnClose()`
- 687 · [pub] `public void OnVisibilityChanged(bool _parentVisibleInScene)`
- 700 · [pub] `public void OnEnabledChanged(bool _enabled)`
- 706 · [pub] `public virtual void OnCursorSelected(bool _isActualElement)`
- 715 · [pub] `public virtual void OnCursorUnSelected()`
- 720 · [prot] `public bool handleDirtyUpdateDefault()`
- 732 · [pub] `public virtual bool ParseAttribute(string _name, string _value)`
- 742 · [pub] `public bool GetBindingValue(ref string _value, string _bindingName)`
- 755 · [prot] `public virtual bool GetBindingValueInternal(ref string _value, string _bindingName)`
- 815 · [pub] `public void RefreshBindingsSelfAndChildren()`
- 824 · [pub] `public void RefreshBindings()`
- 829 · [pub] `public virtual void Cleanup()`
- 842 · [pub] `public void FindNavigatableChildren(List<XUiView> _views)`
- 854 · [pub] `public bool TryFindFirstNavigableView(out XUiView _foundView)`
- 877 · [pub] `public bool SelectCursorElement(bool _withDelay = false, bool _overrideCursorMode = false)`
- 904 · [pub] `public void SetAllChildrenDirty()`
- 914 · [prot] `public void registerForInputStyleChanges()`
- 924 · [priv] `public void OnLastInputStyleChanged(PlayerInputManager.InputStyle _style)`
- 931 · [prot] `public virtual void inputStyleChanged(PlayerInputManager.InputStyle _oldStyle, PlayerInputManager.InputStyle _newStyle)`
- 936 · [pub] `public void ForceInputStyleChange(PlayerInputManager.InputStyle _oldStyle, PlayerInputManager.InputStyle _newStyle)`
- 948 · [pub] `public string GetXuiHierarchy()`

### XUiFromXml

`src/XUiFromXml.cs:12-1223` · 1212 LOC · class · база: — · домен XML_LOADING

Парсер XUi XML: резолв controller="X" → XUiC_X (префикс XUiC_), биндинги {…}, стили/шаблоны

**Конструкторы**

- 100 · [priv] `static XUiFromXml()`
**Поля**

- 62 · [priv] `public const string globalStyleName = "global"`
- 65 · [priv] `public static Dictionary<string, XElement> windowData`
- 68 · [priv] `public static IDictionary<string, int> usedWindows`
- 71 · [priv] `public static Dictionary<string, XElement> templateData`
- 74 · [priv] `public static Dictionary<string, Dictionary<string, object>> templateDefaults`
- 77 · [priv] `public static IDictionary<string, int> usedTemplates`
- 80 · [priv] `public static Dictionary<string, StyleData> styles`
- 83 · [priv] `public static Dictionary<string, Expression> expressionCache`
- 86 · [priv] `public static XElement mainXuiXmlRoot`
- 89 · [pub] `public static readonly DebugLevel DebugXuiLoading`
- 91 · [priv] `public static XUiController ncalcCurrentViewParent`
- 94 · [priv] `public static readonly Dictionary<string, string[]> styleNameSplitCache`
- 97 · [priv] `public static readonly Dictionary<string, Dictionary<string, string>> styleNameTypeToStyleKeyCache`
**Методы**

- 116 · [pub] `public static void ClearLoadingData()`
- 141 · [pub] `public static void ClearData()`
- 148 · [pub] `public static bool HasData()`
- 157 · [pub] `public static IEnumerator Load(XmlFile _xmlFile)`
- 213 · [pub] `public static void LoadDone(bool _logUnused)`
- 257 · [pub] `public static void GetWindowGroupNames(out List<string> _windowGroupNames)`
- 269 · [priv] `public static void loadWindows(XElement _root)`
- 293 · [priv] `public static void loadTemplates(XElement _root)`
- 340 · [priv] `public static void loadStyles(XElement _root)`
- 403 · [pub] `public static void LoadXui(XUi _xui, string _windowGroupToLoad)`
- 422 · [priv] `public static bool parseWindowGroup(XUi _xui, string _windowGroupToLoad, XElement _groupElement, out XUiWindowGroup _windowGroup)`
- 479 · [priv] `public static bool parseWindow(XElement _windowElement, XUiWindowGroup _windowGroup, out XUiV_Window _window)`
- 520 · [priv] `public static XUiView parseViewComponents(XElement _node, XUiWindowGroup _windowGroup, XUiController _parent, string _nodeNameOverride = "", Dictionary<string, objec`
- 591 · [priv] `public static void parseTweeners(XElement _node, XUiView _viewComponent, XUiController _parent, Dictionary<string, object> _templateParams)`
- 604 · [priv] `public static bool parseTween(XUiView _view, XElement _tweenElement, XUiController _parent, Dictionary<string, object> _templateParams, out XUiTweenAbs _result)`
- 661 · [priv] `public static XUiView createView(XUi _xui, string _name, string _type, XElement _node, XUiController _parent, XUiWindowGroup _windowGroup, Dictionary<string, object>`
- 685 · [priv] `public static XUiView createFromTemplate(string _templateName, string _viewName, XElement _node, XUiController _parent, XUiWindowGroup _windowGroup, Dictionary<strin`
- 737 · [priv] `public static XUiView createEmptyView(string _viewName, XUiController _parent, XUiWindowGroup _windowGroup, out bool _parseControllerAndAttributes)`
- 752 · [priv] `public static void parseParams(XElement _node, XUiController _parent, Dictionary<string, object> _templateParams)`
- 819 · [priv] `public static void nCalcEvaluateParameter(string _name, ParameterArgs _args)`
- 843 · [priv] `public static void nCalcFunctions(string _name, FunctionArgs _args, bool _ignoreCase)`
- 860 · [priv] `public static void nCalcFuncLength(FunctionArgs _args, bool _ignoreCase)`
- 870 · [priv] `public static void nCalcFuncStyle(FunctionArgs _args, bool _ignoreCase)`
- 884 · [priv] `public static void nCalcFuncIdentifierDefined(FunctionArgs _args, bool _ignoreCase)`
- 894 · [priv] `public static void parseAttributes(XElement _node, XUiView _viewComponent, Dictionary<string, object> _templateParams = null)`
- 937 · [priv] `public static bool tryApplyAttributesFromStyle(string _typeName, string _styleName, XUiView _viewComponent, Dictionary<string, object> _templateParams = null)`
- 968 · [priv] `public static void parseAttribute(XUiView _viewComponent, string _attributeNameLower, string _value, Dictionary<string, object> _templateParams)`
- 981 · [priv] `public static XUiController parseController(XElement _node, XUi _xui, XUiWindowGroup _windowGroup, XUiController _parent)`
- 1011 · [priv] `public static void logForNode(LogType _level, XElement _node, string _message, Exception e = null)`
- 1039 · [priv] `public static void logTree(StringBuilder _sb, XElement _node)`
- 1060 · [pub] `public static bool IsMatchingPlatform(string _platformStr)`
- 1188 · [priv] `public static bool tryResolveStyleRef(string _value, out string _resolved, bool _expectBrackets = true)`

### XUiC_ItemStack

`src/XUiC_ItemStack.cs:7-2061` · 2055 LOC · class · база: XUiC_SelectableEntry, IItemStackController · домен UI_XUI

Контроллер ячейки предмета (слот): иконка, тинт (GetIconTint), качество, перетаскивание

**Поля**

- 55 · [prot] `public ItemStack itemStack = ItemStack.Empty`
- 61 · [prot] `public AudioClip pickupSound`
- 64 · [prot] `public AudioClip placeSound`
- 73 · [prot] `public bool lastClicked`
- 82 · [prot] `public float lockTime`
- 85 · [pub] `public int TimeInterval = 5`
- 87 · [pub] `public int OverrideStackCount = -1`
- 89 · [pub] `public bool _isQuickSwap`
- 91 · [prot] `public Color32 selectionBorderColor`
- 97 · [prot] `public int PickupSnapDistance = 4`
- 100 · [prot] `public Color32 finalPressedColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)`
- 103 · [prot] `public Color32 backgroundColor = new Color32(96, 96, 96, byte.MaxValue)`
- 106 · [prot] `public Color32 highlightColor = new Color32(222, 206, 163, byte.MaxValue)`
- 109 · [prot] `public Color32 holdingColor = new Color32(byte.MaxValue, 128, 0, byte.MaxValue)`
- 112 · [prot] `public Color32 attributeLockColor = new Color32(48, 48, 48, byte.MaxValue)`
- 115 · [prot] `public Color32 modAllowedColor = Color.green`
- 118 · [prot] `public Color32 modAlreadyEquippedColor = Color.yellow`
- 121 · [prot] `public XUiV_Sprite lockTypeIcon`
- 124 · [prot] `public XUiV_Sprite itemIconSprite`
- 127 · [pub] `public XUiV_Label timer`
- 129 · [prot] `public XUiV_Texture backgroundTexture`
- 153 · [prot] `public TweenScale tweenScale`
**Свойства**

- 168 · [pub] `public bool isQuickSwap {get; set}`
- 184 · [pub] `public Color32 SelectionBorderColor {}`
- 202 · [pub] `[XuiXmlBinding("matches_search")] public bool MatchesSearch {get; set}`
- 219 · [priv] `public int SlotNumber {get; set}`
- 222 · [priv] `public StackLocationTypes StackLocation {get; set}`
- 225 · [pub] `public ItemClass itemClass {}`
- 234 · [pub] `public ItemClass itemClassOrMissing {}`
- 243 · [priv] `public float HoverIconGrow {get}`
- 251 · [pub] `public bool AssembleLock {get; set}`
- 264 · [pub] `public bool QuestLock {get; set}`
- 277 · [pub] `public bool ToolLock {get; set}`
- 291 · [pub] `public bool HiddenLock {get; set}`
- 304 · [pub] `XUi IItemStackController.xui {}`
- 313 · [pub] `XUiController IItemStackController.Controller {}`
- 322 · [pub] `public bool AttributeLock {get; set}`
- 335 · [pub] `public bool StackLock => ...`
- 337 · [pub] `public bool IsDragAndDrop {get; set}`
- 354 · [priv] `public bool IsHolding {get; set}`
- 357 · [pub] `[XuiXmlBinding("islocked")] public bool IsLocked {get}`
- 375 · [priv] `public int RepairAmount {get}`
- 383 · [pub] `public bool AllowIconGrow {}`
- 392 · [priv] `public XUiC_ItemInfoWindow InfoWindow {get; set}`
- 395 · [priv] `public bool SimpleClick {get}`
- 403 · [priv] `public bool AllowDropping {get}`
- 411 · [priv] `public bool PrefixId {get}`
- 419 · [priv] `public bool ShowFavorites {get}`
- 427 · [pub] `public float LockTime {get; set}`
- 449 · [pub] `[XuiXmlBinding("userlockedslot")] public bool UserLockedSlot {get; set}`
- 466 · [pub] `public ItemStack ItemStack {get; set}`
- 513 · [pub] `public bool IsFavorite {get}`
- 525 · [pub] `public virtual string ItemIcon {get}`
- 547 · [pub] `[XuiXmlBinding("iconcolor")] public virtual Color ItemIconColor => ...`
- 550 · [pub] `public bool GreyedOut {get; set}`
- 565 · [pub] `public string ItemNameText {get}`
- 588 · [pub] `[XuiXmlBinding("hasdurability")] public bool ShowDurability {}`
- 602 · [pub] `[XuiXmlBinding("stacklockcolor")] public Color StackLockColor {get}`
- 615 · [pub] `public ItemStackGrid Source => ...`
**Методы**

- 631 · [prot] `public virtual void setItemStack(ItemStack _stack)`
- 637 · [prot] `public virtual void updateItemInfoWindow(XUiC_ItemStack _itemStack)`
- 643 · [priv] `public void updateBackgroundTexture()`
- 715 · [priv] `public static bool TryResolvePaintTextureId(int requestedPaintId, int fallbackPaintId, out int resolvedPaintId, out int textureId)`
- 735 · [priv] `public static bool TryGetBlockTextureData(int paintId, out BlockTextureData data)`
- 748 · [pub] `public void ResetTweenScale()`
- 759 · [pub] `public void ForceSetItemStack(ItemStack _stack)`
- 772 · [prot] `public void HandleSlotChangeEvent()`
- 782 · [pub] `public override void Init()`
- 826 · [priv] `public void SlotVisibilityChanged(XUiController sender, bool visibleSelf, bool visibleInScene)`
- 836 · [pub] `public void UpdateTimer(float _dt)`
- 884 · [pub] `public override void Update(float _dt)`
- 1058 · [pub] `public override void OnOpen()`
- 1064 · [priv] `public void updateBorderColor()`
- 1089 · [prot] `public virtual bool CanSwap(ItemStack _stack)`
- 1095 · [prot] `public void HandleItemInspect()`
- 1107 · [prot] `public void HandleStackSwap()`
- 1182 · [prot] `public void HandlePartialStackPickup()`
- 1211 · [prot] `public virtual void HandleDropOne()`
- 1257 · [prot] `public virtual void HandleClickComplete()`
- 1270 · [prot] `public override void OnHovered(bool _isOver)`
- 1309 · [prot] `public virtual void SwapItem()`
- 1351 · [pub] `public void HandleMoveToPreferredLocation()`
- 1658 · [pub] `public void PlayPlaceSound(ItemStack newStack = null)`
- 1682 · [pub] `public void PlayPickupSound(ItemStack newStack = null)`
- 1699 · [pub] `public void UnlockStack()`
- 1711 · [pub] `public void LockStack(LockTypes _lockType, float _time, int _count, BaseItemActionEntry _itemActionEntry)`
- 1738 · [priv] `public void updateLockTypeIcon()`
- 1810 · [priv] `public void setLockTypeIconColor(Color _color)`
- 1819 · [pub] `public void ForceRefreshItemStack()`
- 1824 · [prot] `public override bool GetBindingValueInternal(ref string _value, string _bindingName)`
- 1922 · [priv] `[XuiXmlBinding("ishovered")] public bool bindingIshovered()`
- 1929 · [priv] `[XuiXmlBinding("durabilitycolor")] public Color bindingDurabilityColor()`
- 1936 · [priv] `[XuiXmlBinding("durabilityfill")] public float bindingDurabilityFill()`
- 1951 · [priv] `[XuiXmlBinding("removeddurabilityfill")] public float bindingRemovedDurabilityFill()`
- 1962 · [priv] `[XuiXmlBinding("itemtypeicontint")] public Color bindingItemTypeIconTint()`
- 1969 · [priv] `[XuiXmlBinding("selectionbordercolor")] public Color bindingSelectionBorderColor()`
- 1976 · [priv] `[XuiXmlBinding("backgroundcolor")] public Color bindingBackgroundColor()`
- 1983 · [pub] `public override bool ParseAttribute(string _name, string _value)`
- 2049 · [pub] `public static bool IsStackLocationFromPlayer(StackLocationTypes? location)`

### XUiC_ItemInfoWindow

`src/XUiC_ItemInfoWindow.cs:6-842` · 837 LOC · class · база: XUiC_InfoWindow · домен UI_XUI

Окно информации о предмете (описание/статы/моды)

**Поля**

- 42 · [pub] `public XUiC_Counter BuySellCounter`
- 59 · [pub] `public bool SetMaxCountOnDirty`
- 103 · [priv] `public static readonly Dictionary<string, string> itemGroupToIcon = new CaseInsensitiveStringDictionary<string> { { "basics", "ui_game_symbol_campfire" }, { "buildin`
- 120 · [priv] `public static readonly string defaultItemGroupIcon = "ui_game_symbol_campfire"`
**Свойства**

- 123 · [pub] `public bool isOpenAsTrader {}`
- 136 · [pub] `public XUiC_SelectableEntry HoverEntry {get; set}`
- 168 · [pub] `public ItemStack CompareStack {get; set}`
- 184 · [pub] `public ItemStack EquippedStack {get}`
**Методы**

- 196 · [priv] `public ItemStack GetHoverControllerItemStack()`
- 222 · [pub] `public override void Init()`
- 241 · [priv] `public void DescriptionButton_OnPress(XUiController _sender, int _mouseButton)`
- 250 · [priv] `public void StatButton_OnPress(XUiController _sender, int _mouseButton)`
- 259 · [priv] `public void Counter_OnCountChanged(XUiController _sender, OnCountChangedEventArgs _e)`
- 269 · [pub] `public override void Deselect()`
- 273 · [pub] `public override void Update(float _dt)`
- 309 · [prot] `public override bool GetBindingValueInternal(ref string value, string bindingName)`
- 618 · [priv] `public string GetStatTitle(int index)`
- 634 · [priv] `public string GetStatValue(int index)`
- 653 · [priv] `public void makeVisible(bool _makeVisible)`
- 662 · [priv] `public void ClearSelectedStacks()`
- 672 · [pub] `public void SetItemStack(XUiC_ItemStack stack, bool _makeVisible = false)`
- 685 · [pub] `public void SetItemStack(XUiC_EquipmentStack stack, bool _makeVisible = false)`
- 698 · [pub] `public void SetItemStack(XUiC_BasePartStack stack, bool _makeVisible = false)`
- 711 · [pub] `public void SetItemStack(XUiC_TraderItemEntry stack, bool _makeVisible = false)`
- 724 · [pub] `public void SetItemStack(XUiC_QuestTurnInEntry stack, bool _makeVisible = false)`
- 737 · [priv] `public void ShowEmptyInfo()`
- 749 · [priv] `public void SetInfo(ItemStack stack, XUiController controller, XUiC_ItemActionList.ItemActionListTypes actionListType)`

### XUiM_ItemStack

`src/XUiM_ItemStack.cs:6-781` · 776 LOC · class · база: XUiModel · домен UI_XUI

Модель отображения статов предмета в тултипе (цветные значения, сравнение)

**Поля**

- 8 · [priv] `public static FastTags<TagGroup.Global> primaryFastTags = FastTags<TagGroup.Global>.Parse("primary")`
- 11 · [priv] `public static FastTags<TagGroup.Global> physicalDamageFastTags = FastTags<TagGroup.Global>.Parse("piercing,bashing,slashing,crushing,none,corrosive")`
- 14 · [priv] `public static string localizedTrue = ""`
- 17 · [priv] `public static string localizedFalse = ""`
**Методы**

- 20 · [pub] `public static bool HasItemStats(ItemStack itemStack)`
- 33 · [priv] `public static string BuffActionStrings(ItemAction itemAction, List<string> stringList)`
- 52 · [priv] `public static string getColoredItemStat(string _title, float _value)`
- 66 · [priv] `public static string getColoredItemStatPercentage(string _title, float _value)`
- 80 · [priv] `public static string StringFormatHandler(string title, object value)`
- 86 · [pub] `public static string GetStatItemValueTextWithModInfo(ItemStack itemStack, EntityPlayer player, DisplayInfoEntry infoEntry)`
- 202 · [priv] `public static void degradationMaxMod(PassiveEffects _statType, ItemValue _itemValue, EntityPlayer _player, FastTags<TagGroup.Global> _tags, bool _useMods, ref float `
- 212 · [pub] `public static string GetStatItemValueTextWithModColoring(ItemValue itemValue, EntityPlayerLocal player, DisplayInfoEntry infoEntry)`
- 356 · [pub] `public static string GetStatItemValueTextWithCompareInfo(ItemValue itemValue, ItemValue compareValue, EntityPlayerLocal player, DisplayInfoEntry infoEntry, bool flip`
- 525 · [pub] `public static string ShowLocalizedBool(bool value)`
- 539 · [pub] `public static bool CanCompare(ItemClass item1, ItemClass item2)`
- 564 · [pub] `public static float GetCustomValue(DisplayInfoEntry entry, ItemValue itemValue, bool useMods)`
- 700 · [priv] `public static float GetCustomDisplayValueForItem(ItemValue itemValue, DisplayInfoEntry entry)`
- 742 · [pub] `public static bool CheckKnown(EntityPlayerLocal player, ItemClass itemClass, ItemValue itemValue = null)`

### XUiM_PlayerInventory

`src/XUiM_PlayerInventory.cs:8-632` · 625 LOC · class · база: XUiModel, IInventory · домен UI_XUI

Модель инвентаря игрока для UI (рюкзак/панель, добавление/удаление предметов)

**Конструкторы**

- 45 · [pub] `public XUiM_PlayerInventory(XUi _xui, EntityPlayerLocal _player)`
**Свойства**

- 25 · [pub] `public Bag Backpack => ...`
- 27 · [pub] `public Inventory Toolbelt => ...`
- 29 · [priv] `public int CurrencyAmount {get}`
- 37 · [pub] `public int QuickSwapSlot => ...`
**Методы**

- 60 · [priv] `public void dispatchBackpackItemsChanged()`
- 67 · [priv] `public void dispatchToolbeltItemsChanged()`
- 74 · [pub] `public bool AddItemToPreferredToolbeltSlot(ItemStack _itemStack, int _slot)`
- 79 · [pub] `public bool AddItemNoPartial(ItemStack _itemStack, bool _playCollectSound = true)`
- 88 · [pub] `public bool CanSwapItems(ItemStack _removedStack, ItemStack _addedStack, int _slotNumber = -1)`
- 128 · [pub] `public void SortStacks()`
- 136 · [pub] `public bool AddItem(ItemStack _itemStack, bool _playCollectSound)`
- 291 · [pub] `public int CountAvailableSpaceForItem(ItemValue _itemValue, bool _limitToOneStack = true)`
- 331 · [pub] `public void DropItem(ItemStack _stack)`
- 342 · [pub] `public bool AddItems(ItemStack[] _itemStacks)`
- 352 · [pub] `public bool AddItemsUsingPreferenceTracker(XUiC_ItemStackGrid _srcGrid, PreferenceTracker _preferences)`
- 451 · [pub] `public bool AddItemToBackpack(ItemStack _itemStack)`
- 461 · [pub] `public bool AddItemToToolbelt(ItemStack _itemStack)`
- 471 · [pub] `public bool HasItem(ItemStack _itemStack)`
- 476 · [pub] `public bool HasItems(IList<ItemStack> _itemStacks, int _multiplier = 1)`
- 494 · [pub] `public void RemoveItem(ItemStack _itemStack)`
- 499 · [pub] `public void RemoveItems(IList<ItemStack> _itemStacks, int _multiplier = 1, IList<ItemStack> _removedItems = null)`
- 520 · [pub] `public int GetItemCount(ItemValue _itemValue)`
- 525 · [pub] `public int GetItemCountWithMods(ItemValue _itemValue)`
- 530 · [pub] `public int GetItemCount(int _itemId)`
- 536 · [pub] `public List<ItemStack> GetAllItemStacks()`
- 544 · [pub] `public ItemStack[] GetBackpackItemStacks()`
- 549 · [pub] `public ItemStack[] GetToolbeltItemStacks()`
- 554 · [pub] `public void SetBackpackItemStacks(ItemStack[] _itemStacks)`
- 560 · [pub] `public void SetToolbeltItemStacks(ItemStack[] _itemStacks)`
- 566 · [pub] `public void RefreshCurrency()`
- 576 · [pub] `public void HandleUIShutdown()`
- 587 · [pub] `public bool AddItem(ItemStack _itemStack)`
- 592 · [pub] `public (bool anyMoved, bool allMoved) TryStackItem(int _startIndex, ItemStack _itemStack)`
- 610 · [pub] `public bool HasItem(ItemValue _item)`
- 615 · [pub] `public static bool TryStackItem(int _startIndex, ItemStack _itemStack, ItemStack[] _items)`

### LocalPlayerUI

`src/LocalPlayerUI.cs:7-974` · 968 LOC · class · база: MonoBehaviour · домен UI_XUI

UI локального игрока: xui, камера, windowManager, курсор

**Поля**

- 9 · [priv] `[NonSerialized] public static LocalPlayerUI mPlayerUI`
- 13 · [priv] `[NonSerialized] public static LocalPlayerUI mPrimaryUI`
- 17 · [priv] `[NonSerialized] public static LocalPlayerUI mCleanCopy`
- 57 · [priv] `[NonSerialized] public static readonly List<LocalPlayerUI> playerUIs = new List<LocalPlayerUI>()`
- 61 · [priv] `[NonSerialized] public static readonly Queue<LocalPlayerUI> playerUIQueueForPendingEntity = new Queue<LocalPlayerUI>()`
- 65 · [pub] `public static readonly ReadOnlyCollection<LocalPlayerUI> PlayerUIs = new ReadOnlyCollection<LocalPlayerUI>(playerUIs)`
- 67 · [pub] `public static bool CreatingCleanCopy`
- 69 · [priv] `[NonSerialized] public static List<XUiView> navigationCandidates = new List<XUiView>()`
- 73 · [priv] `[NonSerialized] public static List<XUiView> navigationPrimeCandidates = new List<XUiView>()`
- 77 · [priv] `[NonSerialized] public static List<XUiView> navigationWrapAroundCandidates = new List<XUiView>()`
- 81 · [priv] `[NonSerialized] public static List<XUiView> navigationWrapAroundPrimeCandidates = new List<XUiView>()`
- 85 · [priv] `[NonSerialized] public static List<XUiV_Window> openWindows = new List<XUiV_Window>()`
- 89 · [priv] `[NonSerialized] public static List<XUiView> navViews = new List<XUiView>()`
- 93 · [priv] `[NonSerialized] public const float navigationAngleLimit = 78f`
- 109 · [pub] `public List<XUiC_ItemStackGrid> activeItemStackGrids = new List<XUiC_ItemStackGrid>()`
**Свойства**

- 111 · [pub] `public static LocalPlayerUI primaryUI => ...`
- 113 · [priv] `[field: NonSerialized] public int playerIndex {get}`
- 122 · [pub] `public static int localPlayerCount {}`
- 131 · [pub] `public PlayerActionsLocal playerInput => ...`
- 133 · [pub] `public ActionSetManager ActionSetManager => ...`
- 135 · [pub] `public EntityPlayerLocal entityPlayer {get}`
- 149 · [pub] `public LocalPlayer localPlayer {get}`
- 161 · [pub] `public bool isPrimaryUI => ...`
- 163 · [pub] `public bool IsCleanCopy {get; set}`
- 175 · [pub] `public GUIWindowManager windowManager {get}`
- 187 · [pub] `public NGUIWindowManager nguiWindowManager {get}`
- 199 · [pub] `public UICamera uiCamera {get}`
- 211 · [pub] `public Camera camera {get}`
- 223 · [pub] `public CursorControllerAbs CursorController {get}`
- 240 · [pub] `public XUi xui {get}`
**Методы**

- 256 · [pub] `public static void QueueUIForNewPlayerEntity(LocalPlayerUI _playerUI)`
- 264 · [pub] `public static LocalPlayerUI DispatchNewPlayerForUI(EntityPlayerLocal _entityPlayer)`
- 271 · [pub] `public static LocalPlayerUI GetUIForPrimaryPlayer()`
- 284 · [pub] `public static LocalPlayerUI GetUIForPlayer(EntityPlayerLocal _entityPlayer)`
- 315 · [pub] `public static LocalPlayerUI CreateUIForNewLocalPlayer()`
- 349 · [priv] `public static void PrepareUIForSplitScreen(Transform _uiTransform)`
- 380 · [pub] `public static bool AnyModalWindowOpen()`
- 392 · [pub] `public void UpdateChildCameraIndices()`
- 403 · [priv] `public void Awake()`
- 438 · [priv] `public void Start()`
- 450 · [priv] `public void SetupMenuSoftCursor()`
- 457 · [priv] `public void OnEnable()`
- 463 · [priv] `public void OnDisable()`
- 469 · [priv] `public void DispatchLocalPlayersChanged()`
- 484 · [priv] `public void HandleLocalPlayersChanged()`
- 497 · [priv] `public void Update()`
- 819 · [pub] `public void RefreshNavigationTarget()`
- 858 · [priv] `public void OnDestroy()`
- 872 · [pub] `public void RegisterItemStackGrid(XUiC_ItemStackGrid _grid)`
- 881 · [pub] `public void UnregisterItemStackGrid(XUiC_ItemStackGrid _grid)`
- 887 · [priv] `public void SortItemStackGrids()`
- 893 · [priv] `public bool TryItemStackGridNavigation()`
- 953 · [pub] `public static bool AnyCursorWindowOpen()`

### UIDisplayInfoManager

`src/UIDisplayInfoManager.cs:3-162` · 160 LOC · class · база: — · домен UI_XUI

Хранит ui_display.xml: какие статы показывать в тултипе по display_type

**Конструкторы**

- 40 · [priv] `public UIDisplayInfoManager()`
**Поля**

- 5 · [priv] `public static UIDisplayInfoManager instance`
**Свойства**

- 26 · [pub] `public static UIDisplayInfoManager Current {get}`
- 38 · [pub] `public static bool HasInstance => ...`
**Методы**

- 45 · [pub] `public static void Reset()`
- 53 · [pub] `public bool ContainsItemDisplayStats(string tag)`
- 58 · [pub] `public bool ContainsCraftingCategoryList(string tag)`
- 63 · [pub] `public ItemDisplayEntry GetDisplayStatsForTag(string tag)`
- 72 · [pub] `public void AddItemDisplayStats(string tag, string group)`
- 83 · [pub] `public void AddItemDisplayInfo(string tag, DisplayInfoEntry displayInfo)`
- 92 · [pub] `public void Cleanup()`
- 99 · [pub] `public string GetLocalizedName(PassiveEffects statType)`
- 108 · [pub] `public void AddCharacterDisplayInfo(DisplayInfoEntry displayInfo)`
- 117 · [pub] `public List<DisplayInfoEntry> GetCharacterDisplayInfo()`
- 122 · [pub] `public void AddCraftingCategoryDisplayItem(string categoryListName, CraftingCategoryDisplayEntry entry)`
- 131 · [pub] `public List<CraftingCategoryDisplayEntry> GetCraftingCategoryDisplayList(string categoryListName)`
- 140 · [pub] `public void AddTraderCategoryDIsplayItem(CraftingCategoryDisplayEntry entry)`
- 149 · [pub] `public CraftingCategoryDisplayEntry GetTraderCategoryDisplay(string name)`
- 158 · [pub] `public IReadOnlyList<CraftingCategoryDisplayEntry> GetTraderCategoryDisplayList()`

### NetPackage

`src/NetPackage.cs:4-109` · 106 LOC · class · база: — · домен NETWORK

База сетевых пакетов: read/write/ProcessPackage(World,GameManager), Channel, Compress, AllowedBeforeAuth

**Конструкторы**

- 105 · [prot] `public NetPackage()`
**Свойства**

- 13 · [pub] `public virtual int Channel => ...`
- 15 · [pub] `public virtual bool Compress => ...`
- 17 · [pub] `public virtual bool FlushQueue => ...`
- 19 · [pub] `public virtual NetPackageDirection PackageDirection => ...`
- 21 · [pub] `public virtual bool AllowedBeforeAuth => ...`
- 23 · [pub] `public int PackageId => ...`
- 25 · [priv] `public ClientInfo Sender {get; set}`
- 28 · [pub] `public virtual bool ReliableDelivery => ...`
**Методы**

- 30 · [pub] `public abstract void read(PooledBinaryReader _reader)`
- 32 · [pub] `public virtual void write(PooledBinaryWriter _writer)`
- 37 · [pub] `public virtual bool ShouldProcess(World _world, GameManager _callbacks)`
- 42 · [pub] `public abstract void ProcessPackage(World _world, GameManager _callbacks)`
- 44 · [pub] `public virtual void HandleSkipped(World _world, GameManager _callbacks)`
- 49 · [pub] `public override string ToString()`
- 54 · [pub] `public void RegisterSendQueue()`
- 59 · [pub] `public void SendQueueHandled()`
- 67 · [prot] `public bool ValidEntityIdForSender(int _entityId, bool _allowAttachedToEntity = false)`
- 90 · [prot] `public bool ValidUserIdForSender(PlatformUserIdentifierAbs _userId)`

### NetPackageManager

`src/NetPackageManager.cs:6-329` · 324 LOC · class · база: — · домен NETWORK

Реестр пакетов: все подклассы NetPackage находятся рефлексией (в т.ч. из DLL модов), сервер присылает клиенту таблицу id↔имя (NetPackagePackageIds)

**Конструкторы**

- 197 · [priv] `static NetPackageManager()`
**Поля**

- 178 · [priv] `public static Type[] packageIdToClass`
- 181 · [priv] `public static IPackageInformation[] packageIdToPackageInformation`
- 184 · [priv] `public static Dictionary<Type, int> packageClassToPackageId`
- 187 · [priv] `public static readonly Dictionary<string, Type> knownPackageTypes`
- 190 · [priv] `public static readonly Type packageIdsType`
**Свойства**

- 193 · [pub] `public static int KnownPackageCount => ...`
- 195 · [pub] `public static Type[] PackageMappings => ...`
**Методы**

- 209 · [pub] `public static void ResetMappings()`
- 216 · [priv] `public static void AddPackageMapping(int _id, Type _type)`
- 225 · [priv] `public static void SetupBaseMapping()`
- 234 · [pub] `public static void StartServer()`
- 249 · [pub] `public static void StartClient()`
- 255 · [pub] `public static void IdMappingsReceived(string[] _mappings)`
- 273 · [pub] `public static NetPackage ParsePackage(PooledBinaryReader _reader, ClientInfo _sender)`
- 281 · [pub] `public static void FreePackage(NetPackage _package)`
- 286 · [priv] `public static IPackageInformation getPackageInfoByType(int _packageTypeId)`
- 296 · [pub] `public static TPackage GetPackage<TPackage>() where TPackage : NetPackage`
- 301 · [pub] `public static int GetPackageId(Type _type)`
- 306 · [pub] `public static string GetPackageName(int _id)`
- 311 · [pub] `public static void LogStats()`

### ConnectionManager

`src/ConnectionManager.cs:11-943` · 933 LOC · class · база: SingletonMonoBehaviour<ConnectionManager> · домен NETWORK

Подключения клиент/сервер (IsServer/IsClient), SendToServer, SendPackage

**Поля**

- 15 · [pub] `public const int CHANNELCOUNT = 2`
- 17 · [pub] `public static bool VerboseNetLogging`
- 27 · [pub] `public readonly AntiCheatEncryptionAuthClient AntiCheatEncryptionAuthClient = new AntiCheatEncryptionAuthClient()`
- 29 · [pub] `public readonly ClientInfoCollection Clients = new ClientInfoCollection()`
- 31 · [pub] `public readonly AntiCheatEncryptionAuthServer AntiCheatEncryptionAuthServer = new AntiCheatEncryptionAuthServer()`
- 37 · [priv] `[NonSerialized] public const int badPacketDisconnectThreshold = 3`
- 45 · [pub] `public bool IsConnected`
- 47 · [pub] `public int ReceivedBytesThisFrame`
**Свойства**

- 61 · [pub] `public bool HasRunningServers => ...`
- 63 · [pub] `public ProtocolManager.NetworkType CurrentMode => ...`
- 65 · [pub] `public bool IsServer => ...`
- 67 · [pub] `public bool IsClient => ...`
- 69 · [pub] `public bool IsSinglePlayer {get}`
- 81 · [priv] `[field: NonSerialized] public GameServerInfo LastGameServerInfo {get; set}`
- 85 · [priv] `[field: NonSerialized] public GameServerInfo LocalServerInfo {get; set}`
- 89 · [pub] `public GameServerInfo CurrentGameServerInfoServerOrClient {get}`
- 105 · [priv] `[field: NonSerialized] public string LastJoinSource {get; set}`
**Методы**

- 115 · [prot] `public override void singletonAwake()`
- 128 · [prot] `public override void singletonDestroy()`
- 135 · [priv] `public void OnGamePrefChanged(EnumGamePrefs _pref)`
- 144 · [pub] `public void Disconnect()`
- 171 · [pub] `public void BeginHeartbeat(float seconds)`
- 177 · [priv] `public void openConnectProgressWindow(GameServerInfo _gameServerInfo)`
- 200 · [pub] `public void Connect(GameServerInfo _gameServerInfo)`
- 228 · [pub] `public void SetConnectionToServer(INetConnection[] _cons)`
- 233 · [pub] `public INetConnection[] GetConnectionToServer()`
- 238 · [pub] `public void DisconnectFromServer()`
- 252 · [pub] `public void SendToServer(NetPackage _package, bool _flush = false)`
- 270 · [pub] `public NetworkConnectionError StartServers(string _password, bool _offline)`
- 307 · [pub] `public void MakeServerOffline()`
- 312 · [pub] `public void StopServers()`
- 333 · [pub] `public void ServerReady()`
- 342 · [pub] `public int ClientCount()`
- 347 · [pub] `public void AddClient(ClientInfo _cInfo)`
- 355 · [pub] `public void DisconnectClient(ClientInfo _cInfo, bool _bShutdown = false, bool _clientDisconnect = false)`
- 425 · [pub] `public void SetClientEntityId(ClientInfo _cInfo, int _entityId, PlayerDataFile _pdf)`
- 432 · [pub] `public void SendPackage(List<NetPackage> _packages, bool _onlyClientsAttachedToAnEntity = false, int _attachedToEntityId = -1, int _allButAttachedToEntityId = -1, in`
- 484 · [pub] `public void SendPackage(NetPackage _package, bool _onlyClientsAttachedToAnEntity = false, int _attachedToEntityId = -1, int _allButAttachedToEntityId = -1, int _enti`
- 506 · [pub] `public void FlushClientSendQueues()`
- 516 · [priv] `public void UpdatePings()`
- 525 · [pub] `public string GetRequiredPortsString()`
- 530 · [pub] `public void SendToClientsOrServer(NetPackage _package)`
- 542 · [prot] `public void Update()`
- 624 · [priv] `public void LateUpdate()`
- 630 · [priv] `public void ProcessPackages(INetConnection _connection, NetPackageDirection _disallowedDirection, ClientInfo _clientInfo = null)`
- 678 · [pub] `public void PlayerAllowed(string _gameInfo, PlatformLobbyId _platformLobbyId, (PlatformUserIdentifierAbs userId, string token) _platformUserAndToken, (PlatformUserId`
- 792 · [pub] `public void PlayerDenied(string _reason)`
- 802 · [pub] `public void ServerConsoleCommand(ClientInfo _cInfo, string _cmd)`
- 846 · [pub] `public void SendLogin()`
- 854 · [pub] `public void Net_ConnectionFailed(string _message)`
- 862 · [pub] `public void Net_InvalidPassword()`
- 875 · [pub] `public void Net_DisconnectedFromServer(string _reason)`
- 882 · [pub] `public void Net_DataReceivedClient(int _channel, byte[] _data, int _size)`
- 890 · [pub] `public void Net_DataReceivedServer(ClientInfo _cInfo, int _channel, byte[] _data, int _size)`
- 898 · [pub] `public void Net_PlayerConnected(ClientInfo _cInfo)`
- 904 · [pub] `public void Net_PlayerDisconnected(ClientInfo _cInfo)`
- 913 · [pub] `public void SetLatencySimulation(bool _enable, int _min, int _max)`
- 918 · [pub] `public void SetPacketLossSimulation(bool _enable, int _chance)`
- 923 · [pub] `public void EnableNetworkStatistics()`
- 928 · [pub] `public void DisableNetworkStatistics()`
- 933 · [pub] `public string PrintNetworkStatistics()`
- 938 · [pub] `public void ResetNetworkStatistics()`

### SdtdConsole

`src/SdtdConsole.cs:7-379` · 373 LOC · class · база: SingletonMonoBehaviour<SdtdConsole> · домен CONSOLE

Консоль: RegisterCommands (рефлексия по IConsoleCommand), ExecuteSync, серверы (telnet, web)

**Свойства**

- 55 · [pub] `public int HideCommandExecutionLog {}`
**Методы**

- 68 · [prot] `public override void singletonAwake()`
- 76 · [priv] `public void LogCallback(string _formattedMessage, string _plainMessage, string _trace, LogType _type, DateTime _timestamp, long _uptime, in LoggerData data = default`
- 97 · [prot] `public void Update()`
- 125 · [pub] `public void Output(string _line)`
- 130 · [pub] `public void Output(string _format, params object[] _args)`
- 135 · [priv] `public void RegisterCommand(SortedList<string, IConsoleCommand> _commandsList, string _className, IConsoleCommand _command)`
- 153 · [pub] `public void RegisterCommands()`
- 194 · [pub] `public void RegisterServer(IConsoleServer _server)`
- 202 · [pub] `public void Cleanup()`
- 219 · [pub] `public IConsoleCommand GetCommand(string _command, bool _alreadyTokenized = false)`
- 236 · [pub] `public IList<IConsoleCommand> GetCommands()`
- 241 · [pub] `public void ExecuteAsync(string _command, IConsoleConnection _sender)`
- 250 · [pub] `public List<string> ExecuteSync(string _command, ClientInfo _cInfo)`
- 261 · [priv] `public List<string> executeCommand(string _command, CommandSenderInfo _senderInfo)`
- 325 · [priv] `public List<string> tokenizeCommand(string _command)`

### ConsoleCmdAbstract

`src/ConsoleCmdAbstract.cs:4-62` · 59 LOC · class · база: IConsoleCommand · домен CONSOLE

База консольной команды: abstract getCommands()/getDescription()/Execute(List<string>, CommandSenderInfo); virtual getHelp, IsExecuteOnClient, DefaultPermissionLevel, AllowedInMainMenu, AllowedDeviceTypes

**Конструкторы**

- 30 · [pub] `public ConsoleCmdAbstract()`
**Свойства**

- 18 · [pub] `public virtual bool IsExecuteOnClient => ...`
- 20 · [pub] `public virtual int DefaultPermissionLevel => ...`
- 22 · [pub] `public virtual bool AllowedInMainMenu => ...`
- 24 · [pub] `public virtual DeviceFlag AllowedDeviceTypes => ...`
- 26 · [pub] `public virtual DeviceFlag AllowedDeviceTypesClient => ...`
- 28 · [pub] `public virtual string PrimaryCommand => ...`
**Методы**

- 34 · [prot] `public abstract string[] getCommands()`
- 37 · [pub] `public virtual string[] GetCommands()`
- 42 · [prot] `public abstract string getDescription()`
- 45 · [pub] `public virtual string GetDescription()`
- 50 · [prot] `public virtual string getHelp()`
- 56 · [pub] `public virtual string GetHelp()`
- 61 · [pub] `public abstract void Execute(List<string> _params, CommandSenderInfo _senderInfo)`

### ClientInfo

`src/ClientInfo.cs:6-122` · 117 LOC · class · база: IEquatable<ClientInfo> · домен NETWORK

Клиент на сервере: id, ip, SendPackage

**Конструкторы**

- 65 · [pub] `public ClientInfo()`
**Поля**

- 18 · [priv] `public static int lastClientNumber`
- 21 · [pub] `public INetworkServer network`
- 23 · [pub] `public readonly int ClientNumber`
- 25 · [pub] `public long litenetPeerConnectId = -1L`
- 27 · [pub] `public PlatformUserIdentifierAbs PlatformId = new UserIdentifierLocal("<none>")`
- 29 · [pub] `public PlatformUserIdentifierAbs CrossplatformId`
- 31 · [pub] `public ulong DiscordUserId`
- 33 · [pub] `public bool requiresAntiCheat = true`
- 35 · [pub] `public EDeviceType device = EDeviceType.Unknown`
- 37 · [pub] `public bool loginDone`
- 39 · [pub] `public bool acAuthDone`
- 41 · [pub] `public INetConnection[] netConnection`
- 43 · [pub] `public bool bAttachedToEntity`
- 45 · [pub] `public int entityId = -1`
- 47 · [pub] `public string playerName`
- 49 · [pub] `public string compatibilityVersion`
- 51 · [pub] `public readonly Dictionary<string, int> groupMemberships = new Dictionary<string, int>(StringComparer.Ordinal)`
- 53 · [pub] `public int groupMembershipsWaiting`
- 55 · [pub] `public PlayerDataFile latestPlayerData`
- 57 · [pub] `public int ping`
- 59 · [pub] `public bool disconnecting`
**Свойства**

- 61 · [pub] `public PlatformUserIdentifierAbs InternalId => ...`
- 63 · [pub] `public string ip => ...`
**Методы**

- 80 · [pub] `public override string ToString()`
- 90 · [pub] `public void UpdatePing()`
- 95 · [pub] `public void SendPackage(NetPackage _package)`
- 109 · [pub] `public void SetAntiCheatEncryption(IEncryptionModule encryptionModule)`
- 118 · [pub] `public bool Equals(ClientInfo _other)`

### QuestClass

`src/QuestClass.cs:7-728` · 722 LOC · class · база: — · домен QUESTS_TRADERS

Определение квеста (quests.xml): objectives/rewards/actions/requirements/criteria

**Конструкторы**

- 238 · [priv] `public QuestClass(string id)`
**Поля**

- 15 · [pub] `public static Dictionary<string, QuestClass> s_Quests = new CaseInsensitiveStringDictionary<QuestClass>()`
- 17 · [pub] `public static string PropCategory = "category"`
- 19 · [pub] `public static string PropCategoryKey = "category_key"`
- 21 · [pub] `public static string PropGroupName = "group_name"`
- 23 · [pub] `public static string PropGroupNameKey = "group_name_key"`
- 25 · [pub] `public static string PropName = "name"`
- 27 · [pub] `public static string PropNameKey = "name_key"`
- 29 · [pub] `public static string PropSubtitle = "subtitle"`
- 31 · [pub] `public static string PropSubtitleKey = "subtitle_key"`
- 33 · [pub] `public static string PropDescription = "description"`
- 35 · [pub] `public static string PropDescriptionKey = "description_key"`
- 37 · [pub] `public static string PropOffer = "offer"`
- 39 · [pub] `public static string PropOfferKey = "offer_key"`
- 41 · [pub] `public static string PropIcon = "icon"`
- 43 · [pub] `public static string PropRepeatable = "repeatable"`
- 45 · [pub] `public static string PropShareable = "shareable"`
- 47 · [pub] `public static string PropDifficulty = "difficulty"`
- 49 · [pub] `public static string PropCompletionType = "completiontype"`
- 51 · [pub] `public static string PropCurrentVersion = "currentversion"`
- 53 · [pub] `public static string PropStatementText = "statement_text"`
- 55 · [pub] `public static string PropResponseText = "response_text"`
- 57 · [pub] `public static string PropCompleteText = "completion_text"`
- 59 · [pub] `public static string PropStatementKey = "statement_key"`
- 61 · [pub] `public static string PropResponseKey = "response_key"`
- 63 · [pub] `public static string PropCompleteKey = "completion_key"`
- 65 · [pub] `public static string PropVariations = "variations"`
- 67 · [pub] `public static string PropQuestFaction = "quest_faction"`
- 69 · [pub] `public static string PropDifficultyTier = "difficulty_tier"`
- 71 · [pub] `public static string PropLoginRallyReset = "login_rally_reset"`
- 73 · [pub] `public static string PropUniqueKey = "unique_key"`
- 75 · [pub] `public static string PropReturnToQuestGiver = "return_to_quest_giver"`
- 77 · [pub] `public static string PropQuestType = "quest_type"`
- 79 · [pub] `public static string PropAddsToTierComplete = "add_to_tier_complete"`
- 81 · [pub] `public static string PropRewardChoicesCount = "reward_choices_count"`
- 83 · [pub] `public static string PropExtraTags = "extra_tags"`
- 85 · [pub] `public static string PropFilterTags = "filter_tags"`
- 87 · [pub] `public static string PropQuestStage = "quest_stage"`
- 89 · [pub] `public static string PropQuestHints = "quest_hints"`
- 91 · [pub] `public static string PropQuestHintRequirement = "quest_hint_requirement"`
- 93 · [pub] `public static string PropQuestGameStageMod = "gamestage_mod"`
- 95 · [pub] `public static string PropQuestGameStageBonus = "gamestage_bonus"`
- 97 · [pub] `public static string PropSpawnMultiplier = "spawn_multiplier"`
- 99 · [pub] `public static string PropResetTraderQuests = "reset_trader_quests"`
- 101 · [pub] `public static string PropSingleQuest = "single_quest"`
- 103 · [pub] `public static string PropAlwaysAllow = "always_allow"`
- 105 · [pub] `public static string PropAllowRemove = "allow_remove"`
- 107 · [pub] `public static string PropMaxQuestCount = "max_quest_count"`
- 109 · [pub] `public List<string> QuestHints`
- 111 · [pub] `public global::SandboxOptions.SandboxOptions QuestHintRequirement = global::SandboxOptions.SandboxOptions.Max`
- 113 · [pub] `public int RewardChoicesCount = 2`
- 115 · [pub] `public FastTags<TagGroup.Global> ExtraTags = FastTags<TagGroup.Global>.none`
- 117 · [pub] `public FastTags<TagGroup.Global> FilterTags = FastTags<TagGroup.Global>.none`
- 119 · [pub] `public float GameStageMod`
- 121 · [pub] `public float GameStageBonus`
- 123 · [pub] `public float SpawnMultiplier = 1f`
- 125 · [pub] `public bool ResetTraderQuests`
- 127 · [pub] `public bool SingleQuest`
- 129 · [pub] `public bool AlwaysAllow`
- 131 · [pub] `public bool AllowRemove = true`
- 133 · [pub] `public int MaxQuestCount`
- 135 · [pub] `public CompletionTypes CompletionType`
- 137 · [pub] `public List<BaseQuestCriteria> Criteria = new List<BaseQuestCriteria>()`
- 139 · [pub] `public List<BaseQuestAction> Actions = new List<BaseQuestAction>()`
- 141 · [pub] `public List<QuestEvent> Events = new List<QuestEvent>()`
- 143 · [pub] `public List<BaseRequirement> Requirements = new List<BaseRequirement>()`
- 145 · [pub] `public List<BaseObjective> Objectives = new List<BaseObjective>()`
- 147 · [pub] `public List<BaseReward> Rewards = new List<BaseReward>()`
- 149 · [pub] `public Dictionary<string, string> Variables = new Dictionary<string, string>()`
- 151 · [pub] `public DynamicProperties Properties = new DynamicProperties()`
**Свойства**

- 153 · [priv] `public string ID {get}`
- 161 · [priv] `public string Name {get; set}`
- 164 · [priv] `public string GroupName {get; set}`
- 167 · [priv] `public string SubTitle {get; set}`
- 170 · [priv] `public string Description {get; set}`
- 173 · [priv] `public string Offer {get; set}`
- 176 · [priv] `public string Difficulty {get; set}`
- 179 · [priv] `public string Icon {get; set}`
- 182 · [priv] `public bool Repeatable {get; set}`
- 185 · [priv] `public bool Shareable {get; set}`
- 188 · [priv] `public string Category {get; set}`
- 191 · [priv] `public string StatementText {get; set}`
- 194 · [priv] `public string ResponseText {get; set}`
- 197 · [priv] `public string CompleteText {get; set}`
- 200 · [priv] `public byte CurrentVersion {get; set}`
- 203 · [priv] `public byte HighestPhase {get; set}`
- 206 · [priv] `public byte QuestFaction {get; set}`
- 209 · [priv] `public byte DifficultyTier {get; set}`
- 212 · [priv] `public bool LoginRallyReset {get; set}`
- 215 · [priv] `public bool ReturnToQuestGiver {get; set}`
- 218 · [priv] `public string UniqueKey {get; set}`
- 221 · [priv] `public string QuestType {get; set}`
- 224 · [priv] `public bool AddsToTierComplete {get; set}`
**Методы**

- 227 · [pub] `public static QuestClass NewClass(string id)`
- 247 · [int] `public static QuestClass GetQuest(string questID)`
- 257 · [int] `public DynamicProperties AssignValuesFrom(QuestClass oldQuest)`
- 317 · [pub] `public static Quest CreateQuest(string ID)`
- 322 · [pub] `public Quest CreateQuest()`
- 365 · [pub] `public void ResetObjectives()`
- 373 · [int] `public BaseQuestAction AddAction(BaseQuestAction action)`
- 383 · [pub] `public QuestEvent AddEvent(QuestEvent questEvent)`
- 392 · [int] `public BaseRequirement AddRequirement(BaseRequirement requirement)`
- 402 · [int] `public BaseObjective AddObjective(BaseObjective objective)`
- 413 · [int] `public BaseReward AddReward(BaseReward reward)`
- 423 · [int] `public BaseQuestCriteria AddCriteria(BaseQuestCriteria criteria)`
- 433 · [pub] `public bool CheckCriteriaQuestGiver(EntityNPC entityNPC)`
- 445 · [pub] `public bool CheckCriteriaOffer(EntityPlayer player)`
- 457 · [pub] `public bool CanActivate()`
- 473 · [pub] `public string GetCurrentHint(int phase)`
- 496 · [int] `public void Init()`
- 683 · [pub] `public void HandleVariablesForProperties(DynamicProperties properties)`
- 694 · [pub] `public void HandleTemplateInit()`

### Quest

`src/Quest.cs:15-2059` · 2045 LOC · class · база: — · домен QUESTS_TRADERS

Экземпляр квеста игрока (состояние, цели, позиция)

**Конструкторы**

- 592 · [pub] `public Quest(string id)`
**Поля**

- 52 · [pub] `public const string POINameKey = "POINameKey"`
- 54 · [pub] `public QuestJournal OwnerJournal`
- 56 · [pub] `public static byte FileVersion = 9`
- 58 · [priv] `public static readonly QuestState[] _endableStates = new QuestState[3] { QuestState.Completed, QuestState.Failed, QuestState.Cancelled }`
- 75 · [pub] `public string QuestUniqueId`
- 77 · [pub] `public int QuestCode`
- 79 · [pub] `public int QuestGiverID = -1`
- 81 · [pub] `public static int MaxQuestTier = 5`
- 83 · [pub] `public static int QuestsPerTier = 10`
- 85 · [pub] `public static string StarterQuest = "quest_whiteRiverCitizen1"`
- 87 · [pub] `public byte QuestFaction`
- 89 · [pub] `public bool RallyMarkerActivated`
- 91 · [pub] `public FastTags<TagGroup.Global> QuestTags = FastTags<TagGroup.Global>.none`
- 93 · [pub] `public bool NeedsNPCSetPosition`
- 95 · [pub] `public int QuestProgressDay = int.MinValue`
- 109 · [pub] `public PrefabInstance QuestPrefab`
- 111 · [pub] `public NavObject NavObject`
- 113 · [pub] `public Dictionary<PositionDataTypes, Vector3> PositionData = new EnumDictionary<PositionDataTypes, Vector3>()`
- 115 · [pub] `public Dictionary<string, string> DataVariables = new Dictionary<string, string>()`
- 117 · [pub] `public List<BaseQuestAction> Actions = new List<BaseQuestAction>()`
- 119 · [pub] `public List<BaseRequirement> Requirements = new List<BaseRequirement>()`
- 121 · [pub] `public List<BaseObjective> Objectives = new List<BaseObjective>()`
- 123 · [pub] `public List<BaseReward> Rewards = new List<BaseReward>()`
- 125 · [pub] `public TrackingHandler TrackingHelper = new TrackingHandler()`
**Свойства**

- 127 · [pub] `public QuestState CurrentState {get; set}`
- 143 · [priv] `public string ID {get}`
- 151 · [priv] `public byte CurrentQuestVersion {get; set}`
- 154 · [priv] `public byte CurrentFileVersion {get; set}`
- 157 · [priv] `public string PreviousQuest {get; set}`
- 160 · [priv] `public bool OptionalComplete {get}`
- 168 · [priv] `public ulong FinishTime {get; set}`
- 171 · [priv] `public byte CurrentPhase {get; set}`
- 174 · [pub] `public int SharedOwnerID {get; set}`
- 189 · [pub] `public static int QuestsPerDay => ...`
- 191 · [pub] `public bool Active {get}`
- 203 · [pub] `public Vector3 Position {get; set}`
- 215 · [pub] `public bool HasPosition {get}`
- 227 · [pub] `public string RequirementsString {get}`
- 247 · [pub] `public bool Tracked {get; set}`
- 267 · [pub] `public int ActiveObjectives {get}`
- 283 · [pub] `public QuestClass QuestClass {get}`
- 295 · [pub] `public bool IsShareable {get}`
- 307 · [pub] `public MapObject MapObject {get}`
- 324 · [pub] `public bool AddsProgression => ...`
**Методы**

- 326 · [pub] `public void AddQuestTag(FastTags<TagGroup.Global> tag)`
- 331 · [pub] `public byte GetActionIndex(BaseQuestAction action)`
- 343 · [pub] `public byte GetObjectiveIndex(BaseObjective objective)`
- 355 · [pub] `public void HandleMapObject(PositionDataTypes dataType, string navObjectName, int defaultTreasureRadius = -1)`
- 506 · [priv] `public void SetMapObjectSelected(bool isSelected)`
- 538 · [pub] `public void SetupQuestCode()`
- 547 · [pub] `public void RemoveMapObject()`
- 578 · [int] `public void UnhookQuest()`
- 599 · [pub] `public void SetupTags()`
- 614 · [pub] `public bool SetupPosition(EntityNPC ownerNPC, EntityPlayer player = null, List<Vector2> usedPOILocations = null, int entityIDforQuests = -1)`
- 626 · [pub] `public void SetPosition(EntityNPC ownerNPC, Vector3 position, Vector3 size)`
- 640 · [pub] `public void SetObjectivePosition(PositionDataTypes dataType, Vector3i position)`
- 654 · [pub] `public bool HandleRallyMarkerActivation(Vector3 prefabPos, bool rallyMarkerActivated, QuestEventManager.POILockoutReasonTypes lockoutReason, ulong extraData)`
- 682 · [pub] `public void RefreshRallyMarker()`
- 694 · [pub] `public bool CheckIsQuestGiver(int entityID)`
- 704 · [pub] `public Vector3 GetQuestGiverLocation()`
- 714 · [pub] `public Vector3 GetLocation()`
- 732 · [pub] `public Vector3 GetLocationSize()`
- 742 · [pub] `public Rect GetLocationRect()`
- 757 · [pub] `public void StartQuest(QuestSource source, bool newQuest = true, bool notify = true)`
- 881 · [pub] `public void SetupSharedQuest()`
- 910 · [priv] `public void AdvancePhase()`
- 950 · [pub] `public void SetupRewards()`
- 985 · [pub] `public bool HandleActivateListReceived(Vector3 prefabPos, List<Vector3i> activateList)`
- 997 · [prot] `public IEnumerator trackLater(Quest q)`
- 1035 · [pub] `public bool CheckRequirements()`
- 1047 · [pub] `public Quest Clone()`
- 1102 · [pub] `public void ResetObjectives()`
- 1110 · [pub] `public void ResetQuest()`
- 1117 · [pub] `public void ResetToRallyPointObjective()`
- 1142 · [pub] `public void RefreshQuestCompletion(QuestClass.CompletionTypes currentCompletionType = QuestClass.CompletionTypes.AutoComplete, List<BaseReward> rewardChoice = null, `
- 1148 · [priv] `public void refreshQuestCompletion(QuestClass.CompletionTypes currentCompletionType, List<BaseReward> rewardChoice, bool playObjectiveComplete, EntityNPC turnInNPC)`
- 1237 · [pub] `public void CloseQuest(QuestState finalState, List<BaseReward> rewardChoice = null)`
- 1378 · [pub] `public void HandleUnlockPOI(EntityPlayer player = null)`
- 1398 · [pub] `public void HandleQuestEvent(Quest ownerQuest, string eventType)`
- 1409 · [priv] `public void QuestRewardsLater_Event(object obj)`
- 1416 · [prot] `public IEnumerator GiveRewardsLater(Quest q)`
- 1433 · [int] `public BaseQuestAction AddAction(BaseQuestAction action)`
- 1443 · [int] `public BaseRequirement AddRequirement(BaseRequirement requirement)`
- 1453 · [int] `public BaseObjective AddObjective(BaseObjective objective)`
- 1463 · [int] `public BaseReward AddReward(BaseReward reward)`
- 1473 · [pub] `public string ParseVariable(string value)`
- 1491 · [pub] `public void Read(PooledBinaryReader _br)`
- 1618 · [pub] `public void Write(PooledBinaryWriter _bw)`
- 1673 · [pub] `public void AddSharedLocation(Vector3 pos, Vector3 size)`
- 1680 · [pub] `public void AddSharedKill(string enemyType)`
- 1692 · [pub] `public int GetSharedWithCount()`
- 1701 · [pub] `public int GetSharedWithCountNotInRange()`
- 1730 · [pub] `public List<EntityPlayer> GetSharedWithListNotInRange()`
- 1759 · [pub] `public void RemoveSharedNotInRange()`
- 1786 · [pub] `public int[] GetSharedWithIDList()`
- 1800 · [pub] `public bool HasSharedWith(EntityPlayer player)`
- 1816 · [pub] `public void AddSharedWith(EntityPlayer player)`
- 1828 · [pub] `public bool RemoveSharedWith(EntityPlayer player)`
- 1850 · [pub] `public void SetPositionData(PositionDataTypes dataType, Vector3 value)`
- 1866 · [pub] `public void RemovePositionData(PositionDataTypes dataType)`
- 1874 · [pub] `public bool GetPositionData(out Vector3 pos, PositionDataTypes dataType)`
- 1885 · [pub] `public string GetParsedText(string text)`
- 1894 · [priv] `public string ParseBindingVariables(string response)`
- 1921 · [priv] `public string GetVariableText(string field, int index, string variableName)`
- 1997 · [pub] `public string GetPOIName()`
- 2006 · [pub] `public string GetPOINameKey()`
- 2026 · [pub] `public bool CanTurnInQuest(List<BaseReward> rewardChoice)`

### QuestEventManager

`src/QuestEventManager.cs:9-1403` · 1395 LOC · class · база: — · домен QUESTS_TRADERS

Рассылка игровых событий целям квестов (BlockPlaced, ItemAdded, CraftedItem…)

**Конструкторы**

- 297 · [priv] `public QuestEventManager()`
**Поля**

- 43 · [priv] `public static QuestEventManager instance = null`
- 61 · [pub] `public Dictionary<int, NPCQuestData> npcQuestData = new Dictionary<int, NPCQuestData>()`
- 63 · [pub] `public List<QuestTierReward> questTierRewards = new List<QuestTierReward>()`
- 65 · [pub] `public Dictionary<Vector3, SleeperEventData> SleeperVolumeUpdateDictionary = new Dictionary<Vector3, SleeperEventData>()`
- 67 · [pub] `public List<Vector3> SleeperVolumeLocationList = new List<Vector3>()`
- 69 · [pub] `public Dictionary<int, TreasureQuestData> TreasureQuestDictionary = new Dictionary<int, TreasureQuestData>()`
- 71 · [pub] `public Dictionary<int, RestorePowerQuestData> BlockActivateQuestDictionary = new Dictionary<int, RestorePowerQuestData>()`
- 73 · [pub] `public Dictionary<int, List<PrefabInstance>> tierPrefabList = new Dictionary<int, List<PrefabInstance>>()`
- 75 · [pub] `public Dictionary<TraderArea, List<PrefabListData>> TraderPrefabList = new Dictionary<TraderArea, List<PrefabListData>>()`
- 77 · [pub] `public Rect QuestBounds`
- 79 · [pub] `public List<Vector3i> ActiveQuestBlocks = new List<Vector3i>()`
- 81 · [pub] `public Dictionary<int, int> ForceResetQuestTrader = new Dictionary<int, int>()`
- 83 · [pub] `public static FastTags<TagGroup.Global> manualResetTag = FastTags<TagGroup.Global>.Parse("manual")`
- 85 · [pub] `public static FastTags<TagGroup.Global> traderTag = FastTags<TagGroup.Global>.Parse("trader")`
- 87 · [pub] `public static FastTags<TagGroup.Global> clearTag = FastTags<TagGroup.Global>.Parse("clear")`
- 89 · [pub] `public static FastTags<TagGroup.Global> treasureTag = FastTags<TagGroup.Global>.Parse("treasure")`
- 91 · [pub] `public static FastTags<TagGroup.Global> fetchTag = FastTags<TagGroup.Global>.Parse("fetch")`
- 93 · [pub] `public static FastTags<TagGroup.Global> craftingTag = FastTags<TagGroup.Global>.Parse("crafting")`
- 95 · [pub] `public static FastTags<TagGroup.Global> restorePowerTag = FastTags<TagGroup.Global>.Parse("restore_power")`
- 97 · [pub] `public static FastTags<TagGroup.Global> infestedTag = FastTags<TagGroup.Global>.Parse("infested")`
- 99 · [pub] `public static FastTags<TagGroup.Global> banditTag = FastTags<TagGroup.Global>.Parse("bandit")`
- 101 · [pub] `public static FastTags<TagGroup.Global> allQuestTags = FastTags<TagGroup.Global>.CombineTags(FastTags<TagGroup.Global>.CombineTags(traderTag, clearTag, treasureTag, `
- 103 · [priv] `public const int cTreasurePointAttempts = 5`
- 106 · [priv] `public const float cTreasurePointDistanceAdd = 2.5f`
- 109 · [priv] `public const float cTreasurePointMaxDistanceAdd = 25f`
**Свойства**

- 112 · [pub] `public static QuestEventManager Current {get}`
- 124 · [pub] `public static bool HasInstance => ...`
**Методы**

- 200 · [pub] `public void SetupTraderPrefabList(TraderArea area)`
- 235 · [pub] `public List<PrefabInstance> GetPrefabsForTrader(TraderArea traderArea, int difficulty, int index, GameRandom gameRandom)`
- 257 · [pub] `public int GetTraderPoiCount(TraderArea traderArea, int difficulty, int index)`
- 275 · [pub] `public List<PrefabInstance> GetPrefabsByDifficultyTier(int difficulty)`
- 302 · [pub] `public void BlockActivated(string blockName, Vector3i blockPos)`
- 310 · [pub] `public void BlockChanged(Block blockOld, Block blockNew, Vector3i blockPos)`
- 318 · [pub] `public void BlockDestroyed(Block block, BlockValueRef bvRef, Entity byEntity = null)`
- 345 · [pub] `public void BlockPickedUp(string blockName, Vector3i blockPos)`
- 353 · [pub] `public void BlockPlaced(string blockName, Vector3i blockPos)`
- 361 · [pub] `public void BlockUpgraded(string blockName, Vector3i blockPos)`
- 369 · [pub] `public void ItemAdded(ItemStack newStack)`
- 377 · [pub] `public void HarvestedItem(ItemValue heldItem, ItemStack newStack, BlockValue bv)`
- 385 · [pub] `public void AssembledItem(ItemStack newStack)`
- 393 · [pub] `public void CraftedItem(ItemStack newStack)`
- 401 · [pub] `public void ExchangedFromItem(ItemStack newStack)`
- 409 · [pub] `public void ScrappedItem(ItemStack newStack)`
- 417 · [pub] `public void RepairedItem(ItemValue newValue)`
- 425 · [pub] `public void HeldItem(ItemValue newValue)`
- 433 · [pub] `public void WoreItem(ItemValue newValue)`
- 441 · [pub] `public void SpendSkillPoint(ProgressionValue skill)`
- 449 · [pub] `public void ChangedWindow(string windowName)`
- 457 · [pub] `public void OpenedContainer(Vector3i containerLocation, TEFeatureStorage tileEntity, bool firstTimeTouched)`
- 465 · [pub] `public void ClosedContainer(Vector3i containerLocation, TEFeatureStorage tileEntity)`
- 473 · [pub] `public void EntityKilled(EntityAlive killedBy, EntityAlive killedEntity)`
- 481 · [pub] `public void NPCInteracted(EntityNPC entityNPC)`
- 489 · [pub] `public void NPCMet(EntityNPC entityNPC)`
- 497 · [pub] `public void ClearedSleepers(Vector3 prefabPos)`
- 505 · [pub] `public void DetectedExplosion(Vector3 explosionPos, int entityID, float blockDamage)`
- 513 · [pub] `public void BoughtItems(string traderName, int itemCount)`
- 521 · [pub] `public void SoldItems(string traderName, int itemCount)`
- 529 · [pub] `public void ChallengeCompleted(ChallengeClass challenge, bool isRedeemed)`
- 537 · [pub] `public void TwitchEventReceived(TwitchObjectiveTypes actionType, string param)`
- 545 · [pub] `public void QuestCompleted(FastTags<TagGroup.Global> questTags, QuestClass questClass)`
- 553 · [pub] `public void ChallengeAwardCredited(string challengeStat, int creditAmount)`
- 561 · [pub] `public void QuestAwardCredited(string stat, int creditAmount)`
- 569 · [pub] `public void BiomeEntered(BiomeDefinition biomeDef)`
- 577 · [pub] `public void UsedItem(ItemValue newValue)`
- 585 · [pub] `public void TimeSurvived(float time)`
- 593 · [pub] `public void BloodMoonSurvived()`
- 601 · [pub] `public void ForceUpdate()`
- 606 · [pub] `public void Update()`
- 643 · [pub] `public void HandlePlayerDisconnect(EntityPlayer player)`
- 656 · [pub] `public void HandleAllPlayersDisconnect()`
- 665 · [int] `public void AddTraderResetQuestsForPlayer(int playerID, int traderID)`
- 678 · [pub] `public void ClearTraderResetQuestsForPlayer(int playerID)`
- 686 · [priv] `public bool CheckResetQuestTrader(int playerEntityID, int npcEntityID)`
- 697 · [pub] `public void AddObjectiveToBeUpdated(BaseObjective obj)`
- 705 · [pub] `public void RemoveObjectiveToBeUpdated(BaseObjective obj)`
- 713 · [pub] `public void AddObjectiveToBeUpdated(BaseChallengeObjective obj)`
- 721 · [pub] `public void RemoveObjectiveToBeUpdated(BaseChallengeObjective obj)`
- 729 · [pub] `public void AddTrackerToBeUpdated(TrackingHandler track)`
- 737 · [pub] `public void RemoveTrackerToBeUpdated(TrackingHandler track)`
- 745 · [pub] `public void AddTrackerToBeUpdated(ChallengeTrackingHandler track)`
- 750 · [pub] `public void RemoveTrackerToBeUpdated(ChallengeTrackingHandler track)`
- 755 · [pub] `public void SleeperVolumePositionAdded(Vector3 pos)`
- 763 · [pub] `public void SleeperVolumePositionRemoved(Vector3 pos)`
- 771 · [pub] `public void AddSleeperVolumeLocation(Vector3 newLocation)`
- 776 · [pub] `public void SubscribeToUpdateEvent(int entityID, Vector3 prefabPos)`
- 799 · [pub] `public void UnSubscribeToUpdateEvent(int entityID, Vector3 prefabPos)`
- 828 · [pub] `public IEnumerator QuestLockPOI(int entityID, QuestClass questClass, Vector3 prefabPos, FastTags<TagGroup.Global> questTags, int[] sharedWithList)`
- 851 · [pub] `public void QuestUnlockPOI(int entityID, Vector3 prefabPos)`
- 860 · [pub] `public POILockoutReasonTypes CheckForPOILockouts(int entityId, Vector2 prefabPos, out ulong extraData)`
- 896 · [pub] `public void SetupRepairForMP(List<Vector3i> repairBlockList, List<bool> repairStates, World _world, Vector3 prefabPos)`
- 938 · [pub] `public void SetupActivateForMP(int entityID, int questCode, string completeEvent, List<Vector3i> activateBlockList, World _world, Vector3 prefabPos, string indexName`
- 1017 · [prot] `public IEnumerator UpdateBlocks(List<BlockChangeInfo> blockChanges)`
- 1027 · [pub] `public void SetupFetchForMP(int entityID, Vector3 prefabPos, ObjectiveFetchFromContainer.FetchModeTypes fetchMode, int[] sharedWithList)`
- 1033 · [pub] `public void HandleContainerPositions(World _world, int _entityID, Vector3i _prefabPosition, Vector3i _prefabSize, ObjectiveFetchFromContainer.FetchModeTypes fetchMod`
- 1123 · [pub] `public void Cleanup()`
- 1156 · [pub] `public void SetupQuestList(EntityTrader npc, int playerEntityID, List<Quest> questList)`
- 1179 · [pub] `public List<Quest> GetQuestList(World world, int npcEntityID, int playerEntityID)`
- 1204 · [pub] `public void ClearQuestList(int npcEntityID)`
- 1212 · [pub] `public void ClearQuestListForPlayer(int npcEntityID, int playerID)`
- 1224 · [pub] `public void AddQuestTierReward(QuestTierReward reward)`
- 1233 · [pub] `public void HandleNewCompletedQuest(EntityPlayer player, byte questFaction, int completedQuestTier, bool addsToTierComplete)`
- 1254 · [pub] `public void HandleRallyMarkerActivate(EntityPlayerLocal _player, Vector3i blockPos, BlockValue blockValue)`
- 1292 · [pub] `public void AddTreasureQuest(int _questCode, int _entityID, int _blocksPerReduction, Vector3i _position, Vector3 _treasureOffset)`
- 1301 · [pub] `public void SetTreasureContainerPosition(int _questCode, Vector3i _updatedPosition)`
- 1309 · [pub] `public bool GetTreasureContainerPosition(int _questCode, float _distance, int _offset, float _treasureRadius, Vector3 _startPosition, int _entityID, bool _useNearby,`
- 1345 · [pub] `public void UpdateTreasureBlocksPerReduction(int _questCode, int _newBlocksPerReduction)`
- 1360 · [pub] `public void FinishTreasureQuest(int _questCode, EntityPlayer _player)`
- 1383 · [pub] `public void AddRestorePowerQuest(int _questCode, int _entityID, Vector3i _position, string _completeEvent)`
- 1396 · [pub] `public void FinishManagedQuest(int _questCode, EntityPlayer _player)`

### GameEventManager

`src/GameEventManager.cs:8-1400` · 1393 LOC · class · база: — · домен GAME_EVENTS

Менеджер game events (последовательностей действий): HandleAction, спавн/удаление, боссы

**Конструкторы**

- 298 · [priv] `public GameEventManager()`
**Поля**

- 178 · [priv] `public static GameEventManager instance = null`
- 181 · [pub] `public static Dictionary<string, GameEventActionSequence> GameEventSequences = new Dictionary<string, GameEventActionSequence>()`
- 183 · [pub] `public GameRandom Random`
- 185 · [pub] `public List<string> ActiveRecipients = new List<string>()`
- 187 · [pub] `public List<GameEventActionSequence> ActionSequenceUpdates = new List<GameEventActionSequence>()`
- 189 · [pub] `public List<SpawnEntry> spawnEntries = new List<SpawnEntry>()`
- 191 · [pub] `public List<SpawnedBlocksEntry> blockEntries = new List<SpawnedBlocksEntry>()`
- 193 · [pub] `public List<Category> CategoryList = new List<Category>()`
- 195 · [pub] `public HomerunManager HomerunManager = new HomerunManager()`
- 197 · [pub] `public int MaxSpawnCount = 20`
- 199 · [pub] `public int ReservedCount`
- 201 · [pub] `public const int AttackTime = 12000`
- 206 · [pub] `public bool BossGroupInitialized`
- 208 · [pub] `public List<BossGroup> BossGroups = new List<BossGroup>()`
- 225 · [pub] `public List<SequenceLink> SequenceLinks = new List<SequenceLink>()`
**Свойства**

- 227 · [pub] `public static GameEventManager Current {get}`
- 239 · [pub] `public static bool HasInstance => ...`
- 241 · [pub] `public BossGroup CurrentBossGroup {get; set}`
- 272 · [pub] `public int CurrentCount => ...`
**Методы**

- 304 · [pub] `public void AddSequence(GameEventActionSequence action)`
- 312 · [pub] `public void Cleanup()`
- 321 · [pub] `public void ClearActions()`
- 330 · [pub] `public GameEventActionSequence.TargetTypes GetTargetType(string gameEventName)`
- 339 · [pub] `public bool HandleAction(string name, EntityPlayer requester, Entity entity, bool twitchActivated, string extraData = "", string tag = "", bool crateShare = false, b`
- 344 · [pub] `public bool HandleAction(string name, EntityPlayer requester, Entity entity, bool twitchActivated, ActionTarget target, string extraData = "", string tag = "", bool `
- 423 · [pub] `public bool HandleActionClient(string name, Entity entity, bool twitchActivated, ActionTarget target, List<Tuple<string, string>> variables, string extraData = "", s`
- 429 · [pub] `public void Update(float deltaTime)`
- 442 · [priv] `public void HandleSpawnUpdates(float deltaTime)`
- 496 · [pub] `public void RemoveSpawnedEntry(Entity spawnedEntity)`
- 520 · [priv] `public void HandleActionUpdates()`
- 558 · [pub] `public void RegisterSpawnedEntity(Entity spawned, Entity target, EntityPlayer requester, GameEventActionSequence gameEvent, bool isAggressive = true)`
- 569 · [pub] `public SpawnedBlocksEntry RegisterSpawnedBlocks(List<Vector3i> blockList, Entity target, EntityPlayer requester, GameEventActionSequence gameEvent, float timeAlive, `
- 586 · [pub] `public void HandleGameEventAccessApproved()`
- 594 · [pub] `public void HandleGameEntitySpawned(string gameEventID, int entityID, string tag)`
- 602 · [pub] `public void HandleGameEntityDespawned(int entityID)`
- 610 · [pub] `public void HandleGameEntityKilled(int entityID)`
- 618 · [pub] `public void HandleGameBlocksAdded(string gameEventID, int blockGroupID, List<Vector3i> blockList, string tag)`
- 626 · [pub] `public void BlockRemoved(Vector3i blockPos)`
- 649 · [pub] `public void HandleGameBlockRemoved(Vector3i blockPos)`
- 657 · [pub] `public void HandleGameBlocksRemoved(int blockGroupID, bool isDespawn)`
- 665 · [pub] `public void HandleGameEventApproved(string gameEventID, int targetEntityID, string extraData, string tag)`
- 673 · [pub] `public void HandleGameEventDenied(string gameEventID, int targetEntityID, string extraData, string tag)`
- 681 · [pub] `public void HandleTwitchPartyGameEventApproved(string gameEventID, int targetEntityID, string extraData, string tag)`
- 689 · [pub] `public void HandleTwitchRefundNeeded(string gameEventID, int targetEntityID, string extraData, string tag)`
- 697 · [pub] `public void HandleGameEventCompleted(string gameEventID, int targetEntityID, string extraData, string tag)`
- 705 · [pub] `public void HandleGameEventSequenceItemForClient(string gameEventID, string key)`
- 711 · [pub] `public void HandleTwitchSetOwner(int targetEntityID, int entitySpawnedID, string extraData)`
- 720 · [prot] `public void HandleBlockUpdates(float deltaTime)`
- 748 · [pub] `public void RefundSpawnedBlock(Vector3i blockPos)`
- 761 · [pub] `public void SendBlockDamageUpdate(Vector3i blockPos)`
- 773 · [pub] `public void SetGameEventFlag(GameEventFlagTypes flag, bool value, float duration, bool isPermanent)`
- 818 · [pub] `public bool CheckGameEventFlag(GameEventFlagTypes flag)`
- 830 · [prot] `public void HandleEventFlagUpdates(float deltaTime)`
- 852 · [priv] `public void HandleFlagBuffUpdates(GameEventFlagTypes flag, float deltaTime)`
- 886 · [prot] `public void HandleFlagChanged(GameEventFlagTypes flag, bool oldValue, bool newValue)`
- 1056 · [pub] `public void HandleSpawnModifier(EntityAlive alive)`
- 1102 · [pub] `public void HandleForceBossDespawn(EntityPlayer player)`
- 1114 · [pub] `public int SetupBossGroup(EntityPlayer target, EntityAlive boss, List<EntityAlive> minions, BossGroup.BossGroupTypes bossGroupType, string bossIcon)`
- 1129 · [pub] `public void UpdateBossGroupType(int bossGroupID, BossGroup.BossGroupTypes bossGroupType)`
- 1150 · [pub] `public void SetupClientBossGroup(int bossGroupID, BossGroup.BossGroupTypes bossGroupType, int bossID, List<int> minionIDs, string bossIcon1)`
- 1163 · [pub] `public void RemoveClientBossGroup(int bossGroupID)`
- 1176 · [pub] `public void RemoveEntityFromBossGroup(int bossGroupID, int entityID)`
- 1187 · [pub] `public void SendBossGroups(int entityID)`
- 1196 · [pub] `public void RequestBossGroupStatRefresh(int bossGroupID, int playerID)`
- 1204 · [pub] `public void HandleBossGroupUpdates(float deltaTime)`
- 1230 · [pub] `public void UpdateCurrentBossGroup(EntityPlayerLocal player)`
- 1273 · [pub] `public void RegisterLink(EntityPlayer player, GameEventActionSequence seq, string tag)`
- 1290 · [pub] `public bool HasSequenceLink(GameEventActionSequence seq)`
- 1302 · [pub] `public GameEventActionSequence GetSequenceLink(EntityPlayer player, string tag)`
- 1318 · [pub] `public void UnRegisterLink(EntityPlayer player, string tag)`
- 1329 · [pub] `public static int GetIntValue(EntityAlive alive, string value, int defaultValue = 0)`
- 1365 · [pub] `public static float GetFloatValue(EntityAlive alive, string value, float defaultValue = 0f)`

### GameEventActionSequence

`src/GameEventActionSequence.cs:6-528` · 523 LOC · class · база: — · домен GAME_EVENTS

Последовательность действий из gameevents.xml

**Поля**

- 22 · [pub] `public string Name`
- 24 · [pub] `public int PhaseMax = 1`
- 26 · [pub] `public int CurrentPhase`
- 28 · [pub] `public string ExtraData = ""`
- 30 · [pub] `public string Tag = ""`
- 32 · [pub] `public int ReservedSpawnCount`
- 34 · [pub] `public ActionTypes ActionType`
- 36 · [pub] `public bool AllowUserTrigger = true`
- 38 · [pub] `public bool AllowWhileDead`
- 40 · [pub] `public bool RefundInactivity = true`
- 42 · [pub] `public bool CrateShare`
- 44 · [pub] `public bool SingleInstance`
- 46 · [prot] `public static string PropAllowUserTrigger = "allow_user_trigger"`
- 49 · [prot] `public static string PropActionType = "action_type"`
- 52 · [prot] `public static string PropAllowWhileDead = "allow_while_dead"`
- 55 · [prot] `public static string PropTargetType = "target_type"`
- 58 · [prot] `public static string PropRefundInactivity = "refund_inactivity"`
- 61 · [prot] `public static string PropCategory = "category"`
- 64 · [prot] `public static string PropSingleInstance = "single_instance"`
- 67 · [pub] `public Dictionary<string, List<Entity>> EntityGroups`
- 69 · [pub] `public string[] CategoryNames`
- 71 · [pub] `public List<BaseRequirement> Requirements = new List<BaseRequirement>()`
- 73 · [pub] `public List<BaseAction> Actions = new List<BaseAction>()`
- 75 · [pub] `public EntityPlayer Requester`
- 77 · [pub] `public Entity Target`
- 79 · [pub] `public Vector3 TargetPosition`
- 81 · [pub] `public Vector3i POIPosition`
- 83 · [pub] `public TargetTypes TargetType`
- 85 · [pub] `public PrefabInstance POIInstance`
- 87 · [pub] `public BlockValue blockValue`
- 89 · [pub] `public int CurrentBossGroupID = -1`
- 91 · [pub] `public bool IsComplete`
- 93 · [pub] `public bool AllowRefunds = true`
- 95 · [pub] `public bool TwitchActivated`
- 97 · [pub] `public Dictionary<string, string> Variables = new Dictionary<string, string>()`
- 99 · [pub] `public GameEventVariables eventVariables`
- 101 · [pub] `public DynamicProperties Properties`
- 103 · [pub] `public float StartTime = -1f`
- 105 · [pub] `public bool HasDespawn`
- 107 · [pub] `public GameEventActionSequence OwnerSequence`
**Свойства**

- 109 · [pub] `public GameEventVariables EventVariables {get}`
- 121 · [pub] `public bool DeadCheck {get}`
**Методы**

- 133 · [pub] `public bool HasTarget()`
- 154 · [pub] `public void SetupTarget()`
- 195 · [pub] `public void StartSequence(GameEventManager manager)`
- 200 · [pub] `public void Init()`
- 223 · [pub] `public bool CanPerform(Entity player)`
- 242 · [pub] `public void HandleVariablesForProperties(DynamicProperties properties)`
- 257 · [pub] `public void ParseProperties(DynamicProperties properties)`
- 280 · [pub] `public void Update()`
- 366 · [pub] `public void HandleClientPerform(EntityPlayer player, string key)`
- 371 · [pub] `public void AddEntitiesToGroup(string groupName, List<Entity> entityList, bool twitchNegative)`
- 397 · [pub] `public void AddEntityToGroup(string groupName, Entity entity)`
- 413 · [pub] `public List<Entity> GetEntityGroup(string groupName)`
- 422 · [pub] `public int GetEntityGroupLiveCount(string groupName)`
- 440 · [pub] `public void ClearEntityGroup(string groupName)`
- 448 · [pub] `public GameEventActionSequence Clone()`
- 470 · [int] `public DynamicProperties AssignValuesFrom(GameEventActionSequence oldSeq)`
- 499 · [pub] `public void HandleTemplateInit()`
- 513 · [pub] `public void SetRefundNeeded()`

### EAIManager

`src/EAIManager.cs:7-556` · 550 LOC · class · база: — · домен AI

Менеджер ИИ-задач сущности (AITask-N/AITarget-N из entityclasses.xml); GetType -> класс EAI+Имя

**Конструкторы**

- 47 · [pub] `public EAIManager(EntityAlive _entity)`
**Поля**

- 9 · [pub] `public const float cInterestDistanceMax = 10f`
- 11 · [pub] `public float interestDistance`
- 13 · [pub] `public float lookTime`
- 15 · [pub] `public const float cSenseScaleMax = 1.6f`
- 17 · [pub] `public float feralSense`
- 19 · [pub] `public float groupCircle`
- 21 · [pub] `public float noiseSeekDist`
- 23 · [pub] `public float pathCostScale`
- 25 · [pub] `public float partialPathHeightScale`
- 27 · [pub] `public float seeOffset`
- 32 · [pub] `public GameRandom random`
- 43 · [pub] `public static int FeralSense`
- 45 · [pub] `public static bool isAnimFreeze`
**Методы**

- 57 · [pub] `public void AddItemTasks(ItemClass ic)`
- 80 · [pub] `public void RemoveItemTasks(string itemKey)`
- 92 · [pub] `public void CopyPropertiesFromEntityClass(EntityClass ec)`
- 176 · [priv] `public void ParseTasks(string _str, EAITaskList _list)`
- 227 · [priv] `public static EAIBase CreateInstance(string _className)`
- 233 · [priv] `public static Type GetType(string _className)`
- 288 · [pub] `public void Update()`
- 296 · [pub] `public void UpdateDebugName()`
- 305 · [pub] `public string MakeDebugName(EntityPlayer player)`
- 361 · [pub] `public bool CheckPath(PathInfo pathInfo)`
- 374 · [pub] `public void DamagedByEntity()`
- 379 · [pub] `public void SleeperWokeUp()`
- 387 · [pub] `public void FallHitGround(float distance)`
- 420 · [pub] `public float GetSeeDistance(Entity _seeEntity)`
- 425 · [pub] `public static float CalcSenseScale()`
- 447 · [pub] `public void SetTargetOnlyPlayers(float _distance)`
- 467 · [pub] `public List<T> GetTasks<T>() where T : class`
- 472 · [pub] `public T GetTargetTask<T>() where T : class`
- 477 · [pub] `public List<T> GetTargetTasks<T>() where T : class`
- 482 · [priv] `public T getTaskType<T>(EAITaskList taskList) where T : class`
- 496 · [priv] `public List<T> getTaskTypes<T>(EAITaskList taskList) where T : class`
- 515 · [priv] `public void ClearTaskDelay<T>(EAITaskList taskList) where T : class`
- 528 · [pub] `public void StopAllTasks()`
- 534 · [pub] `public static void ToggleAnimFreeze()`

### EAIBase

`src/EAIBase.cs:7-153` · 147 LOC · class · база: — · домен AI

База ИИ-задач (CanExecute/Start/Update/Reset)

**Конструкторы**

- 149 · [prot] `public EAIBase()`
**Поля**

- 10 · [pub] `public EAIManager manager`
- 12 · [pub] `public EntityAlive theEntity`
- 14 · [pub] `public float executeWaitTime`
- 16 · [pub] `public float executeDelay`
- 18 · [pub] `public int MutexBits`
**Свойства**

- 26 · [pub] `public GameRandom Random {}`
- 36 · [pub] `public float RandomFloat {}`
**Методы**

- 46 · [pub] `public virtual void Init(EntityAlive _theEntity)`
- 53 · [pub] `public virtual void SetData(Dictionary<string, string> data)`
- 57 · [prot] `public void GetData(Dictionary<string, string> data, string name, ref float value)`
- 66 · [prot] `public void GetData(Dictionary<string, string> data, string name, ref int value)`
- 75 · [pub] `public abstract bool CanExecute()`
- 77 · [pub] `public virtual bool Continue()`
- 82 · [pub] `public virtual bool IsContinuous()`
- 87 · [pub] `public virtual void Start()`
- 91 · [pub] `public virtual void Reset()`
- 95 · [pub] `public virtual void Update()`
- 99 · [pub] `public virtual bool IsPathUsageBlocked(PathEntity _path)`
- 104 · [prot] `public static Vector3 GetTargetPos(EntityAlive theEntity)`
- 114 · [prot] `public static bool EntityHasTarget(EntityAlive theEntity)`
- 124 · [prot] `[MethodImpl(MethodImplOptions.AggressiveInlining)] public int GetRandom(int maxExclusive)`
- 131 · [pub] `public override string ToString()`
- 140 · [pub] `public string GetTypeName()`

### AIDirector

`src/AIDirector.cs:9-550` · 542 LOC · class · база: — · домен AI

ИИ-директор: события активности, шум, орды; компоненты AIDirector*Component

**Конструкторы**

- 69 · [pub] `public AIDirector(World _world)`
**Поля**

- 20 · [priv] `public const float cActivityDuration = 720f`
- 23 · [priv] `public const float cActivityNoiseDuration = 240f`
- 26 · [pub] `public readonly World World`
- 28 · [pub] `public GameRandom random`
- 30 · [pub] `public static float HeatMapSensitivityModifier = 1f`
- 47 · [priv] `public const int cDebugSendNameInfoTickRate = 5`
- 50 · [priv] `public static List<int> debugSendNameInfoToPlayerIds = new List<int>()`
- 56 · [pub] `public static bool debugFreezePos`
- 58 · [priv] `public const string cLatencyName = "DebugLatency"`
- 61 · [priv] `public static MemoryStream latencyStream = new MemoryStream()`
- 64 · [priv] `public static List<int> debugSendLatencyToPlayerIds = new List<int>()`
**Свойства**

- 67 · [pub] `public AIDirectorBloodMoonComponent BloodMoonComponent => ...`
**Методы**

- 76 · [priv] `public void Init()`
- 83 · [priv] `public void CreateComponents()`
- 97 · [priv] `public T CreateComponent<T>() where T : AIDirectorComponent, new()`
- 113 · [priv] `public void ComponentsInitNewGame()`
- 122 · [pub] `public T GetComponent<T>() where T : AIDirectorComponent`
- 132 · [pub] `public void Load(PooledBinaryReader stream)`
- 142 · [pub] `public void Save(PooledBinaryWriter stream)`
- 148 · [priv] `public void ComponentsLoad(PooledBinaryReader reader, int version)`
- 157 · [priv] `public void ComponentsSave(PooledBinaryWriter writer)`
- 166 · [pub] `public void Tick(double dt)`
- 172 · [priv] `public void ComponentsTick(double _dt)`
- 181 · [pub] `public static bool CanSpawn(float _priority = 1f)`
- 186 · [pub] `public static ulong GetActivityWorldTimeDelay()`
- 193 · [pub] `public void NotifyActivity(EnumAIDirectorChunkEvent type, Vector3i position, float value, float _duration = 720f)`
- 202 · [pub] `public void NotifyNoise(Entity instigator, Vector3 position, string clipName, float volumeScale)`
- 239 · [pub] `public void NotifyIntentToAttack(EntityAlive zombie, EntityAlive player)`
- 243 · [pub] `public void UpdatePlayerInventory(EntityPlayerLocal player)`
- 248 · [pub] `public void UpdatePlayerInventory(int entityId, AIDirectorPlayerInventory inventory)`
- 253 · [pub] `public void OnSoundPlayedAtPosition(int _entityThatCausedSound, Vector3 _position, string clipName, float volumeScale)`
- 263 · [pub] `public void AddEntity(Entity entity)`
- 272 · [pub] `public void RemoveEntity(Entity entity)`
- 281 · [priv] `public void AddPlayer(EntityPlayer player)`
- 288 · [priv] `public void RemovePlayer(EntityPlayer player)`
- 295 · [pub] `public static void LogAI(string _format, params object[] _args)`
- 301 · [pub] `public static void LogAIExtra(string _format, params object[] _args)`
- 309 · [pub] `public void DebugFrameLateUpdate()`
- 317 · [priv] `public void DebugTick()`
- 326 · [pub] `public static void DebugToggleSendNameInfo(int playerId)`
- 341 · [priv] `public void DebugSendNameInfo()`
- 378 · [pub] `public static void DebugReceiveNameInfo(int entityId, byte[] _data)`
- 393 · [pub] `public static void DebugToggleFreezePos()`
- 399 · [pub] `public static void DebugToggleSendLatency(int playerId)`
- 421 · [priv] `public void DebugSendLatency()`
- 476 · [pub] `public static void DebugReceiveLatency(int entityId, byte[] _data)`
- 530 · [pub] `public static void DebugLatencyOff()`
