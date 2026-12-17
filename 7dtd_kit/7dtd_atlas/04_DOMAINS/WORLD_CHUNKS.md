# Домен WORLD_CHUNKS: Мир, чанки, регионы, сохранения, освещение, декорации

Типов (с вложенными): 310; верхнего уровня: 217; файлов: 217; строк кода ≈ 53526.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **World** (`World.cs:14`, 5303 LOC) — Мир: чанки, блоки (GetBlock/SetBlock), сущности, локальные игроки, спавн, биомы, TileEntity
- **Chunk** (`Chunk.cs:11`, 4412 LOC) — Чанк 16x16x256: блоки, плотность, TileEntity, сущности, освещение
- **WeatherManager** (`WeatherManager.cs:7`, 2115 LOC) — Погода/температура/осадки
- **ChunkManager** (`ChunkManager.cs:9`, 2063 LOC) — Загрузка/выгрузка/отправка клиентам чанков, observer-ы
- **ChunkCluster** (`ChunkCluster.cs:6`, 1644 LOC) — Кластер чанков мира; доступ к блокам (GetBlock/SetBlock) и стабильности
- **SaveDataManager** (`SaveDataManager.cs:11`, 1370 LOC) — Управление сохранениями/лимитами размера (платформенное)
- **SkyManager** (`SkyManager.cs:6`, 1229 LOC) — Небо/солнце/луна/освещение
- **Explosion** (`Explosion.cs:6`, 465 LOC) — Взрывы: урон блокам/сущностям (AttackBlocks/AttackEntites)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AssetMappings | class |  | AssetMappings.cs:5 | 35 | методы: Add, ToDictionary |
| AssetMappings.AssetAddress | class |  | AssetMappings.cs:7 | 7 |  |
| AtmosphereEffect | class |  | AtmosphereEffect.cs:1 | 38 | методы: Load |
| AtmosphereEffect.ESpecIdx | enum |  | AtmosphereEffect.cs:3 | 10 | enum (7): Sky, Ambient, Sun, Moon, Fog, FogFade… |
| BiomeAtmosphereEffects | class |  | BiomeAtmosphereEffects.cs:4 | 131 | методы: Init, Reload, Update, GetSkyColorSpectrum, GetAmbientColorSpectrum |
| BiomeBlockDecoration | class |  | BiomeBlockDecoration.cs:1 | 49 | методы: GetRandomRotation |
| BiomeBluffDecoration | class |  | BiomeBluffDecoration.cs:1 | 18 |  |
| BiomeDefinition | class |  | BiomeDefinition.cs:6 | 449 | методы: LocalizedBiomeName, AddLayer, AddDecoBlock, AddDecoPrefab, AddBluff |
| BiomeDefinition.BiomeType | enum |  | BiomeDefinition.cs:8 | 18 | enum (15): Any, Snow, Forest, PineForest, Plains, Desert… |
| BiomeDefinition.Probabilities | class |  | BiomeDefinition.cs:27 | 88 | методы: AddProbability, CalcMinMaxPossibleValue, GetRandomValue, Normalize |
| BiomeDefinition.Probabilities.ProbType | enum |  | BiomeDefinition.cs:29 | 9 | enum (6): Temperature, Precipitation, CloudThickness, Wind, Fog, Count |
| BiomeDefinition.WeatherGroup | class |  | BiomeDefinition.cs:116 | 23 | методы: AddProbability |
| BiomeFilterTypes | enum |  | BiomeFilterTypes.cs:1 | 7 | enum (4): AnyBiome, OnlyBiome, ExcludeBiome, SameBiome |
| BiomeImageLoader | struct |  | BiomeImageLoader.cs:7 | 146 | методы: Load |
| BiomeImageLoader.BiomePixel | struct |  | BiomeImageLoader.cs:9 | 11 |  |
| BiomeImageLoader.PixelToBiomeValue | delegate |  | BiomeImageLoader.cs:21 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate uint PixelToBiomeValue(BiomePixe |
| BiomeIntensity | struct | IEquatable<BiomeIntensity> | BiomeIntensity.cs:4 | 219 | методы: FromArray, ToArray, Write, Read, Equals |
| BiomeIntensityMap | class |  | BiomeIntensityMap.cs:4 | 102 | методы: Load, Save, SetBiomeIntensity, GetBiomeIntensity |
| BiomeLayer | class |  | BiomeLayer.cs:3 | 34 | методы: AddResource |
| BiomeParticleManager | class |  | BiomeParticleManager.cs:4 | 97 | методы: RegisterEffect, SpawnParticles |
| BiomeParticleManager.ParticleEffectData | struct |  | BiomeParticleManager.cs:6 | 8 |  |
| BiomePrefabDecoration | class |  | BiomePrefabDecoration.cs:1 | 18 |  |
| BiomeSpawnEntityGroupData | class |  | BiomeSpawnEntityGroupData.cs:1 | 34 |  |
| BiomeSpawnEntityGroupData.eType | enum |  | BiomeSpawnEntityGroupData.cs:3 | 6 | enum (3): Normal, Animal, Rare |
| BiomeSpawnEntityGroupList | class |  | BiomeSpawnEntityGroupList.cs:3 | 16 | методы: Find |
| BiomeSpawningClass | class |  | BiomeSpawningClass.cs:1 | 9 | методы: Cleanup |
| BoundsUtils | class |  | BoundsUtils.cs:6 | 277 | методы: BoundsForMinMax, BoundsForMinMax, ExpandBounds, ContractBounds, ClipBoundsMoveY |
| Chunk | class | IChunk, IBlockAccess | Chunk.cs:11 | 4412 | Чанк 16x16x256: блоки, плотность, TileEntity, сущности, освещение |
| Chunk.DensityMismatchInformation | struct |  | Chunk.cs:26 | 24 | методы: ToJsonString, ToString |
| Chunk.DisplayState | enum |  | Chunk.cs:19 | 6 | enum (3): Start, BlockEntities, Done |
| Chunk.LIGHT_TYPE | enum |  | Chunk.cs:13 | 5 | enum (2): BLOCK, SUN |
| ChunkAreaBiomeSpawnData | class |  | ChunkAreaBiomeSpawnData.cs:6 | 370 | методы: IsSpawnNeeded, CanSpawn, SetCounts, IncCount, DecCount |
| ChunkAreaBiomeSpawnData.CountsAndTime | struct |  | ChunkAreaBiomeSpawnData.cs:8 | 14 | методы: ToString |
| ChunkCache | class | IBlockAccess | ChunkCache.cs:3 | 116 | методы: Init, Clear, GetBlock, GetBlock, GetBlock |
| ChunkCacheNeighborBlocks | class | INeighborBlockCache | ChunkCacheNeighborBlocks.cs:3 | 248 | методы: Init, Clear, GetChunk, GetNeighborChunk, IsBlockInCache |
| ChunkCacheNeighborChunks | class |  | ChunkCacheNeighborChunks.cs:3 | 43 | методы: Init, Clear |
| ChunkCaveShadowMeshManager | class | MonoBehaviour | ChunkCaveShadowMeshManager.cs:3 | 3 |  |
| ChunkCluster | class | WorldChunkCache, IBlockAccess | ChunkCluster.cs:6 | 1644 | Кластер чанков мира; доступ к блокам (GetBlock/SetBlock) и стабильности |
| ChunkCluster.ChunkRegenerationState | enum | byte | ChunkCluster.cs:18 | 9 | enum (5): Start, FindingMeshLayer, GeneratingMeshLayer, AddingMeshLayer, Complete |
| ChunkCluster.OnBlockChangedDelegate | delegate |  | ChunkCluster.cs:16 | 1 | delegate: public delegate void OnBlockChangedDelegate(Vector3i pos, BlockValue bvOld, sbyte densOld, |
| ChunkCluster.OnBlockDamagedDelegate | delegate |  | ChunkCluster.cs:8 | 1 | delegate: public delegate void OnBlockDamagedDelegate(BlockValueRef _bvRef, BlockValue _blockValue,  |
| ChunkCluster.OnChunksFinishedDisplayingDelegate | delegate |  | ChunkCluster.cs:12 | 1 | delegate: public delegate void OnChunksFinishedDisplayingDelegate() |
| ChunkCluster.OnChunksFinishedLoadingDelegate | delegate |  | ChunkCluster.cs:10 | 1 | delegate: public delegate void OnChunksFinishedLoadingDelegate() |
| ChunkCluster.OnChunkVisibleDelegate | delegate |  | ChunkCluster.cs:14 | 1 | delegate: public delegate void OnChunkVisibleDelegate(long _key, bool _isDisplayed) |
| ChunkConditions | class |  | ChunkConditions.cs:1 | 10 |  |
| ChunkConditions.Delegate | delegate |  | ChunkConditions.cs:3 | 1 | delegate: public delegate bool Delegate(Chunk chunk) |
| ChunkCoordinates | class |  | ChunkCoordinates.cs:3 | 44 | методы: Equals, GetHashCode, getDistance, getDistanceSquared |
| ChunkCustomData | class |  | ChunkCustomData.cs:3 | 61 | методы: Read, Write, OnRemove |
| ChunkCustomData.TriggerWriteData | delegate |  | ChunkCustomData.cs:5 | 1 | delegate: public delegate void TriggerWriteData() |
| ChunkGameObject | class | MonoBehaviour | ChunkGameObject.cs:7 | 472 | методы: SetStatic, GetChunk, SetChunk, StartCopyMeshLayer, EndCopyMeshLayer |
| ChunkGameObjectLayer | class | IMemoryPoolableObject | ChunkGameObjectLayer.cs:5 | 154 | методы: Init, Reset, Cleanup |
| ChunkGroupVisualiser | class | SingletonMonoBehaviour<ChunkGroupVisualiser> | ChunkGroupVisualiser.cs:5 | 46 |  |
| ChunkKey | struct | IEquatable<ChunkKey> | ChunkKey.cs:3 | 37 | методы: GetHashCode, Equals, Equals |
| ChunkManager | class | IChunkProviderIndicator | ChunkManager.cs:9 | 2063 | Загрузка/выгрузка/отправка клиентам чанков, observer-ы |
| ChunkManager.BakeCollider | class |  | ChunkManager.cs:69 | 12 |  |
| ChunkManager.ChunkObserver | class |  | ChunkManager.cs:11 | 49 | методы: SetPosition |
| ChunkManager.ThreadRegeneratingData | class |  | ChunkManager.cs:61 | 7 |  |
| ChunkMemoryStreamReader | class | MemoryStream | ChunkMemoryStreamReader.cs:3 | 19 | методы: Close |
| ChunkMemoryStreamWriter | class | MemoryStream | ChunkMemoryStreamWriter.cs:3 | 48 | методы: Init, Close |
| ChunkPreviewData | class |  | ChunkPreviewData.cs:1 | 11 |  |
| ChunkPreviewManager | class |  | ChunkPreviewManager.cs:7 | 263 | методы: AddChunkPreviewLoadData, ClearAll, AddPreviewChunk, IsPositionInArea, ActivationChanged |
| ChunkProtectionLevel | enum |  | ChunkProtectionLevel.cs:3 | 23 | enum (19): None, NearOfflinePlayer, NearBedroll, NearSupplyCrate, NearQuestObjective, NearDroppedBackpack… |
| ChunkProviderAbstract | class | IChunkProvider | ChunkProviderAbstract.cs:6 | 156 | методы: Init, Update, StopUpdate, Cleanup, RequestChunk |
| ChunkProviderDisc | class | ChunkProviderAbstract | ChunkProviderDisc.cs:7 | 266 | методы: Init, GetDynamicPrefabDecorator, GetSpawnPointList, SetSpawnPointList, GetOverviewMap |
| ChunkProviderDummy | class | ChunkProviderAbstract | ChunkProviderDummy.cs:3 | 41 | методы: Init, Cleanup, GetProviderId, setChunkPrerequisits, UnloadChunk |
| ChunkProviderGenerateFlat | class | ChunkProviderAbstract | ChunkProviderGenerateFlat.cs:6 | 282 | методы: Init, GetDynamicPrefabDecorator, GetSpawnPointList, SetSpawnPointList, GetOverviewMap |
| ChunkProviderGenerateWorld | class | ChunkProviderAbstract | ChunkProviderGenerateWorld.cs:7 | 640 | методы: GetDynamicPrefabDecorator, GetEventPrefabs, Init, SaveAll, SaveRandomChunks |
| ChunkProviderGenerateWorldFromImage | class | ChunkProviderGenerateWorld | ChunkProviderGenerateWorldFromImage.cs:6 | 166 | методы: Cleanup, Init, ReloadAllChunks, GetProviderId, GetWorldExtent |
| ChunkProviderGenerateWorldFromRaw | class | ChunkProviderGenerateWorld | ChunkProviderGenerateWorldFromRaw.cs:12 | 1063 | методы: Init, ARGB32ToColor, RoadSmooth, RoadSmooth, ReloadAllChunks |
| ChunkProviderGenerateWorldFromRaw.Bluff | class |  | ChunkProviderGenerateWorldFromRaw.cs:15 | 25 | методы: Load |
| ChunkProviderGenerateWorldFromRaw.ProcessFilesCallback | delegate |  | ChunkProviderGenerateWorldFromRaw.cs:41 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate void ProcessFilesCallback(Textur |
| ChunkProviderGenerateWorldFromRaw.RoadSmooth_00005759_0024BurstDirectCall | class |  | ChunkProviderGenerateWorldFromRaw.cs:47 | 57 | методы: Constructor, Initialize, Invoke |
| ChunkProviderGenerateWorldFromRaw.RoadSmooth_00005759_0024PostfixBurstDelegate | delegate |  | ChunkProviderGenerateWorldFromRaw.cs:44 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void RoadSmooth_00005759_0024Po |
| ChunkProviderParameter | class |  | ChunkProviderParameter.cs:1 | 21 |  |
| ChunkQueue | class |  | ChunkQueue.cs:3 | 31 | методы: Add, Clear, Contains, Remove |
| ChunkResetCommandHelpers | class |  | ChunkResetCommandHelpers.cs:3 | 134 | методы: TryParseProtectionMode, TryParseGroupingMode, TryParseRegion, ExecuteReset |
| ChunkSnapshotUtil | class | IRegionFileChunkSnapshotUtil | ChunkSnapshotUtil.cs:3 | 92 | методы: TakeSnapshot, WriteSnapshot, LoadChunk, Free, Cleanup |
| ChunkVertexLayer | class | IMemoryPoolableObject | ChunkVertexLayer.cs:3 | 92 | методы: Reset, Cleanup, getAt, getAt, setAt |
| DChunkSquareMesh | class |  | DChunkSquareMesh.cs:3 | 43 | методы: Init |
| DelayedLightIgnition | class | MonoBehaviour | DelayedLightIgnition.cs:4 | 35 | методы: Awake, Start, Update |
| DynamicRegionState | enum |  | DynamicRegionState.cs:1 | 9 | enum (6): Unloaded, Loaded, StartLoad, Loading, Unloading, LoadItems |
| EDaytime | enum |  | EDaytime.cs:1 | 6 | enum (3): Any, Day, Night |
| EnumChunkProviderId | enum |  | EnumChunkProviderId.cs:1 | 11 | enum (8): None, Disc, GenerateFromDtm, NetworkClient, ChunkDataDriven, Random… |
| EnumInsideOutside | enum |  | EnumInsideOutside.cs:1 | 6 | enum (3): Inside, Outside, Border |
| EnumResetUnprotectedChunksGroupingMode | enum |  | EnumResetUnprotectedChunksGroupingMode.cs:1 | 7 | enum (4): Disabled, NoGrouping, SeparatePOIs, GroupedPOIs |
| EnumSpawnerSource | enum |  | EnumSpawnerSource.cs:1 | 8 | enum (5): Unknown, Biome, StaticSpawner, Dynamic, Delete |
| Explosion | class |  | Explosion.cs:6 | 465 | Взрывы: урон блокам/сущностям (AttackBlocks/AttackEntites) |
| Explosion.DamageRecord | struct |  | Explosion.cs:8 | 15 |  |
| GameTimer | class |  | GameTimer.cs:3 | 72 | методы: Reset, updateTimer |
| GearBoneMap | class | MonoBehaviour | GearBoneMap.cs:7 | 196 | методы: GetPartBones, GetPartNames, SetBones, ClearAll, Bake |
| GearBoneMap.PartBones | class |  | GearBoneMap.cs:10 | 9 |  |
| IBiomeProvider | interface |  | IBiomeProvider.cs:3 | 31 | интерфейс: InitData, Init, GetSubBiomeIdxAt, GetBiomeAt |
| IChunk | interface | IBlockAccess | IChunk.cs:4 | 79 | интерфейс: GetAvailable, GetBlockNoDamage, GetBlockColumn, IsOnlyTerrain |
| IChunkAccess | interface |  | IChunkAccess.cs:3 | 117 | интерфейс: GetChunkSync, GetChunkSync, GetChunkSync, GetChunkSync |
| IChunkCallback | interface |  | IChunkCallback.cs:1 | 8 | интерфейс: OnChunkAdded, OnChunkBeforeRemove, OnChunkBeforeSave |
| IChunkProvider | interface |  | IChunkProvider.cs:6 | 62 | интерфейс: Init, Update, StopUpdate, Cleanup |
| IChunkProviderIndicator | interface |  | IChunkProviderIndicator.cs:1 | 4 | интерфейс: GetNextChunkToProvide |
| IHasWorldAddress | interface |  | IHasWorldAddress.cs:1 | 4 | интерфейс: GetAddress |
| ILightProcessor | interface |  | ILightProcessor.cs:1 | 14 | интерфейс: LightChunk, GenerateSunlight, SpreadLight, UnspreadLight |
| IRegionFileChunkSnapshot | interface |  | IRegionFileChunkSnapshot.cs:1 | 10 | интерфейс: Update, Write, Reset |
| IRegionFilePlatformFactory | interface |  | IRegionFilePlatformFactory.cs:1 | 8 | интерфейс: CreateRegionFileAccess, CreateSnapshotUtil, CreateDebugUtil |
| ISaveDataManager | interface |  | ISaveDataManager.cs:6 | 64 | интерфейс: Init, Cleanup, GetWriteMode, SetWriteMode |
| ISaveDataPrefs | interface |  | ISaveDataPrefs.cs:1 | 41 | интерфейс: GetFloat, GetFloat, SetFloat, GetInt |
| ITerrainGenerator | interface |  | ITerrainGenerator.cs:3 | 16 | интерфейс: Init, GenerateTerrain, GenerateTerrain, GetTerrainHeightByteAt |
| IWorldDecorator | interface |  | IWorldDecorator.cs:1 | 4 | интерфейс: DecorateChunkOverlapping |
| LightAnim | class | MonoBehaviour | LightAnim.cs:4 | 56 |  |
| LightbarGradients | class | ScriptableObject | LightbarGradients.cs:4 | 18 |  |
| LightFlicker | class | MonoBehaviour | LightFlicker.cs:5 | 87 | методы: Start, Update, Reset |
| LightFlicker.Interval | class |  | LightFlicker.cs:7 | 7 |  |
| Lighting | struct |  | Lighting.cs:3 | 51 | методы: ToColor, ToColor, ToColor |
| Lighting3DArray | class | Array3DWithOffset<Lighting> | Lighting3DArray.cs:1 | 86 | методы: SetBlockCache, SetPosition |
| LightingAround | class |  | LightingAround.cs:1 | 50 | методы: SetStab |
| LightingAround.Pos | enum |  | LightingAround.cs:3 | 12 | enum (9): Middle, X0Y0Z0, X1Y0Z0, X1Y0Z1, X0Y0Z1, X0Y1Z0… |
| LightLOD | class | MonoBehaviour | LightLOD.cs:5 | 716 | методы: GetLight, SetEmissiveColor, SetEmissiveColor, SetEmissiveColor, SetRange |
| LightLOD.MaxIntensityEvent | delegate |  | LightLOD.cs:7 | 1 | delegate: public delegate void MaxIntensityEvent() |
| LightLODHeld | class | LightLOD | LightLODHeld.cs:4 | 131 |  |
| LightManager | class |  | LightManager.cs:7 | 584 | методы: Init, RegisterMovingLight, UnRegisterMovingLight, RegisterLight, UnRegisterLight |
| LightManager.Client | class | IDisposable | LightManager.cs:125 | 19 | методы: Dispose, SetPlayerLightLevel |
| LightManager.NetPackageLight | class | NetPackage | LightManager.cs:23 | 51 | сетевой пакет Light |
| LightManager.RegLightGroup | struct |  | LightManager.cs:17 | 5 |  |
| LightManager.SearchDir | enum |  | LightManager.cs:9 | 7 | enum (3): All, Forward, Right |
| LightManager.Server | class | IDisposable | LightManager.cs:75 | 49 | методы: SendLightLevel, AttachLocalPlayer, EntityAddedToWorld, EntityRemovedFromWorld, Dispose |
| LightProcessor | class | ILightProcessor | LightProcessor.cs:5 | 251 | методы: GenerateSunlight, LightChunk, RefreshSunlightAtLocalPos, RefreshLightAtLocalPos, UnspreadLight |
| LightState | class | MonoBehaviour | LightState.cs:4 | 42 | методы: Kill |
| LightStateType | enum | byte | LightStateType.cs:1 | 7 | enum (4): Static, Blinking, Pulsing, Fluctuating |
| LightViewer | class | MonoBehaviour | LightViewer.cs:5 | 255 | методы: SetEnabled, OnDestroy, SetUpdateFrequency, Disable, TurnOnAllLights |
| NameIdMapping | class | IMemoryPoolableObject, IDisposable | NameIdMapping.cs:5 | 310 | методы: InitMapping, AddMapping, GetIdForName, GetNameForId, createIdTranslationTable |
| NameIdMapping.MissingEntryCallbackDelegate | delegate |  | NameIdMapping.cs:7 | 1 | delegate: public delegate int MissingEntryCallbackDelegate(string _entryName, int _sourceId) |
| Occludee | class | MonoBehaviour | Occludee.cs:5 | 56 | методы: Add, Refresh |
| OcclusionManager | class | MonoBehaviour | OcclusionManager.cs:7 | 1388 | методы: Load, EnableCulling, SetMultipleCameras, WorldChanging, AddChunkTransforms |
| OcclusionManager.OccludeeEntity | class |  | OcclusionManager.cs:158 | 8 |  |
| OcclusionManager.OccludeeLayer | class |  | OcclusionManager.cs:131 | 21 | методы: AddTransform |
| OcclusionManager.OccludeeLight | class |  | OcclusionManager.cs:167 | 8 |  |
| OcclusionManager.OccludeeRenderers | class |  | OcclusionManager.cs:153 | 4 |  |
| OcclusionManager.OccludeeZone | class |  | OcclusionManager.cs:47 | 83 | методы: GetIndex, AddTransform, RemoveTransform |
| OcclusionManager.OcclusionEntry | class |  | OcclusionManager.cs:16 | 30 |  |
| OcclusionManager.RenderItem | struct |  | OcclusionManager.cs:9 | 6 |  |
| pulsingLightEmissive | class | LightState | pulsingLightEmissive.cs:4 | 6 |  |
| RegionFile | class |  | RegionFile.cs:4 | 87 | методы: ConstructFullFilePath, Close, GetPositionAndPath, SaveHeaderData, GetTimestampInfo |
| RegionFileAccessAbstract | class |  | RegionFileAccessAbstract.cs:4 | 59 | методы: ExtractKey, MakeFilename, Close, ReadDirectory, GetOutputStream |
| RegionFileAccessMultipleChunks | class | RegionFileAccessAbstract | RegionFileAccessMultipleChunks.cs:7 | 279 | методы: GetOutputStream, GetInputStream, Write, Remove, OptimizeLayouts |
| RegionFileAccessMultipleChunks.Region | class | Dictionary<Vector2, RegionExtensions> | RegionFileAccessMultipleChunks.cs:9 | 8 |  |
| RegionFileAccessMultipleChunks.RegionExtensions | class | Dictionary<string, RegionFile> | RegionFileAccessMultipleChunks.cs:18 | 4 |  |
| RegionFileAccessRaw | class | RegionFileAccessMultipleChunks | RegionFileAccessRaw.cs:3 | 27 | методы: ReadDirectory |
| RegionFileAccessSectorBased | class | RegionFileAccessMultipleChunks | RegionFileAccessSectorBased.cs:3 | 22 | методы: ReadDirectory |
| RegionFileChunkReader | class |  | RegionFileChunkReader.cs:5 | 82 | методы: readIntoLoadStream, WriteBackup |
| RegionFileChunkSnapshot | class | IRegionFileChunkSnapshot, IMemoryPoolableObject | RegionFileChunkSnapshot.cs:3 | 64 | методы: Update, Write, Cleanup, Reset |
| RegionFileChunkWriter | class |  | RegionFileChunkWriter.cs:4 | 38 | методы: WriteStreamCompressed |
| RegionFileDebugUtilRaw | class | IRegionFileDebugUtil | RegionFileDebugUtilRaw.cs:3 | 9 | методы: GetLocationString |
| RegionFileDebugUtilSectorBased | class | IRegionFileDebugUtil | RegionFileDebugUtilSectorBased.cs:3 | 9 | методы: GetLocationString |
| RegionFileFactoryRaw | class | IRegionFilePlatformFactory | RegionFileFactoryRaw.cs:1 | 17 | методы: CreateRegionFileAccess, CreateSnapshotUtil, CreateDebugUtil |
| RegionFileFactorySectorBased | class | IRegionFilePlatformFactory | RegionFileFactorySectorBased.cs:1 | 17 | методы: CreateRegionFileAccess, CreateSnapshotUtil, CreateDebugUtil |
| RegionFileLog | class |  | RegionFileLog.cs:3 | 9 | методы: Region |
| RegionFileManager | class | WorldChunkCache | RegionFileManager.cs:8 | 2031 | методы: GetChunkProtectionLevelForWorldPos, GetChunkProtectionLevel, GetChunkProtectionLevel, RebuildChunkGroupsFromPOIs, AddGroupedChunks |
| RegionFileManager.ProtectedPositionCache | class |  | RegionFileManager.cs:10 | 34 | методы: ClearAll |
| RegionFilePlatform | class |  | RegionFilePlatform.cs:1 | 7 | методы: CreateFactory |
| RegionFileRaw | class | RegionFile | RegionFileRaw.cs:7 | 381 | методы: Load, New, ReadData, WriteData, SaveHeaderData |
| RegionFileSectorBased | class | RegionFile | RegionFileSectorBased.cs:5 | 141 | методы: Get, GetTimestampInfo, SetTimestampInfo, HasChunk, GetChunkByteCount |
| RegionFileV1 | class | RegionFileSectorBased | RegionFileV1.cs:4 | 125 | методы: SaveHeaderData, ReadData, WriteData, OptimizeLayout, ChunkCount |
| RegionFileV2 | class | RegionFileSectorBased | RegionFileV2.cs:5 | 249 | методы: SaveHeaderData, ReadData, WriteData, RemoveChunk, OptimizeLayout |
| RegionItemData | class |  | RegionItemData.cs:3 | 30 | методы: Update, Update |
| SaveBufferPool | class |  | SaveBufferPool.cs:6 | 199 | методы: Alloc, Free, DebugInit, DebugLogStats, DebugAlloc |
| SaveDataLimit | class |  | SaveDataLimit.cs:1 | 45 | методы: SetLimitToPref, GetLimitFromPref |
| SaveDataLimitExtensions | class |  | SaveDataLimitExtensions.cs:3 | 76 | методы: IsSupported, CalculateTotalSize, TryCalculateSaveDataLimitType |
| SaveDataLimitType | enum |  | SaveDataLimitType.cs:1 | 8 | enum (5): Unlimited, Short, Medium, Long, VeryLong |
| SaveDataLimitUIHelper | class |  | SaveDataLimitUIHelper.cs:5 | 82 | методы: AddComboBox |
| SaveDataLimitUtils | class |  | SaveDataLimitUtils.cs:3 | 24 | методы: CalculatePlayerMapSize |
| SaveDataManagedPath | class | IEquatable<SaveDataManagedPath>, IComparable<SaveDataManaged | SaveDataManagedPath.cs:5 | 377 | методы: GetOriginalPath, GetChildPath, TryGetParentPath, IsParentOf, ToString |
| SaveDataManager | class | SaveDataManagerBase | SaveDataManager.cs:11 | 1370 | Управление сохранениями/лимитами размера (платформенное) |
| SaveDataManager.CachedStream | class | IDisposable | SaveDataManager.cs:13 | 356 | методы: EnterLock, ExitLock, EnterCommitLock, ExitCommitLock, Commit |
| SaveDataManager.CachedStream.VirtualFileStream | class | MemoryStream | SaveDataManager.cs:16 | 71 | методы: Read, ReadByte |
| SaveDataManager.SlotSizeData | class |  | SaveDataManager.cs:370 | 134 | методы: SetFileSize, TryGetFileSize, TryGetFileSize, RemoveFileSize, RemoveFileSizes |
| SaveDataManager_Minimal | class | SaveDataManagerBase | SaveDataManager_Minimal.cs:4 | 73 |  |
| SaveDataManager_Placeholder | class | ISaveDataManager | SaveDataManager_Placeholder.cs:7 | 173 | методы: Init, GetWriteMode, SetWriteMode, Cleanup, RegisterRegionFileManager |
| SaveDataManagerBase | class | ISaveDataManager | SaveDataManagerBase.cs:9 | 383 | методы: DebugLog, Init, GetWriteMode, SetWriteMode, Cleanup |
| SaveDataManagerBase.WrappedStream | class | Stream, IDisposable | SaveDataManagerBase.cs:11 | 122 | методы: Flush, Read, Seek, SetLength, Write |
| SaveDataMergedPlatformSaveGameIOProvider | class | IPlatformSaveGameProvider, IPlatformSaveGameIOProvider | SaveDataMergedPlatformSaveGameIOProvider.cs:9 | 632 | методы: Init, Destroy, ShouldBackup, ShouldCommit, GetCommitProgress |
| SaveDataPrefsFile | class | ISaveDataPrefs | SaveDataPrefsFile.cs:8 | 574 | методы: GetFloat, SetFloat, GetInt, SetInt, GetString |
| SaveDataPrefsFile.Pref | class |  | SaveDataPrefsFile.cs:10 | 174 | методы: TryGet, TryGet, TryGet, Set, Set |
| SaveDataPrefsFile.Pref.PrefRefs | struct |  | SaveDataPrefsFile.cs:24 | 7 |  |
| SaveDataPrefsFile.Pref.PrefValues | struct |  | SaveDataPrefsFile.cs:13 | 10 |  |
| SaveDataPrefsUninitialized | class | ISaveDataPrefs | SaveDataPrefsUninitialized.cs:3 | 75 | методы: GetFloat, SetFloat, GetInt, SetInt, GetString |
| SaveDataPrefsUnity | class | ISaveDataPrefs | SaveDataPrefsUnity.cs:4 | 69 | методы: GetFloat, SetFloat, GetInt, SetInt, GetString |
| SaveDataSizes | struct |  | SaveDataSizes.cs:1 | 14 |  |
| SaveDataSlot | struct | IEquatable<SaveDataSlot>, IComparable<SaveDataSlot> | SaveDataSlot.cs:3 | 146 | методы: GetSimpleSlot, ToString, Equals, Equals, GetHashCode |
| SaveDataType | enum |  | SaveDataType.cs:1 | 7 | enum (4): User, Saves, SavesLocal, GeneratedWorlds |
| SaveDataTypeExtensions | class |  | SaveDataTypeExtensions.cs:3 | 61 | методы: IsRoot, GetSlotPathDepth, GetPathRaw, GetPath |
| SaveDataUtils | class |  | SaveDataUtils.cs:8 | 210 | методы: InitStaticCoroutine, IsManaged, TryGetManagedPath, GetBackupPath, GetRestorePath |
| SaveDataWriteMode | enum |  | SaveDataWriteMode.cs:1 | 6 | enum (3): None, Immediate, Deferred |
| SaveInfoProvider | class |  | SaveInfoProvider.cs:9 | 931 | методы: GetWorldEntryKey, SetDirty, ClearResources, TryGetLocalSaveEntry, TryGetRemoteSaveEntry |
| SaveInfoProvider.PlayerEntryInfo | class | IComparable | SaveInfoProvider.cs:162 | 58 | методы: CompareTo |
| SaveInfoProvider.PlayerEntryInfoPlatformDataResolver | class |  | SaveInfoProvider.cs:221 | 58 | методы: StartNew |
| SaveInfoProvider.SaveEntryInfo | class | IComparable | SaveInfoProvider.cs:115 | 46 | методы: CompareTo |
| SaveInfoProvider.SaveSizeInfo | struct |  | SaveInfoProvider.cs:11 | 38 |  |
| SaveInfoProvider.WorldEntryInfo | class | IComparable | SaveInfoProvider.cs:50 | 64 | методы: ShouldBeMovedWithSave, CompareTo |
| ScopedChunkAccess | class |  | ScopedChunkAccess.cs:1 | 17 | методы: GetChunkReadAccess, GetChunkWriteAccess, GetChunkWriteAccess |
| ScopedChunkReadAccess | struct | IDisposable | ScopedChunkReadAccess.cs:3 | 21 | методы: Dispose |
| ScopedChunkWriteAccess | struct | IDisposable | ScopedChunkWriteAccess.cs:3 | 21 | методы: Dispose |
| SkyManager | class | MonoBehaviour | SkyManager.cs:6 | 1229 | Небо/солнце/луна/освещение |
| SpectrumWeatherType | enum |  | SpectrumWeatherType.cs:1 | 10 | enum (7): Biome, Snowy, Stormy, Rainy, Foggy, BloodMoon… |
| StabilityCalculator | class |  | StabilityCalculator.cs:7 | 594 | методы: Init, Cleanup, BlockRemovedAt, BlockPlacedAt, GetBlockStability |
| StabilityCalculator.UpdatePhysics | class | IEnumerator<object>, IEnumerator | StabilityCalculator.cs:9 | 94 | методы: MoveNext, Dispose, Reset |
| StabilityInitializer | class |  | StabilityInitializer.cs:4 | 371 | методы: DistributeStability, BlockRemovedAt, BlockPlacedAt |
| StabilityViewer | class |  | StabilityViewer.cs:7 | 525 | методы: GetBlock, OnDestroy, Clear, StartSearch, Update |
| StabilityViewer.BuildStabilityBlocks | class |  | StabilityViewer.cs:9 | 210 |  |
| TerrainAlignmentMode | enum |  | TerrainAlignmentMode.cs:1 | 6 | enum (3): None, Vehicle, Flat |
| TerrainAlignmentUtils | class |  | TerrainAlignmentUtils.cs:5 | 126 | методы: AlignToTerrain |
| TerrainFromDTM | class | TerrainGeneratorWithBiomeResource | TerrainFromDTM.cs:3 | 81 | методы: Init, GetDensityAt, GetTerrainHeightByteAt, GetTerrainHeightAt |
| TerrainFromRaw | class | TerrainGeneratorWithBiomeResource | TerrainFromRaw.cs:5 | 135 | методы: Init, checkCoordinates, GetDensityAt, GetTerrainHeightByteAt, GetTerrainHeightAt |
| TerrainGeneratorWithBiomeResource | class | ITerrainGenerator | TerrainGeneratorWithBiomeResource.cs:3 | 173 | методы: Init, GetTerrainHeightByteAt, GetTerrainHeightAt, GetTerrainNormalAt, GetDensityAt |
| TerrainMapGenerator | class |  | TerrainMapGenerator.cs:5 | 160 | методы: GenerateTerrain |
| TerrainSubMesh | struct |  | TerrainSubMesh.cs:4 | 129 | методы: Contains, CanAdd, Add, Add, GetColorForTextureId |
| UnsafeChunkData | struct | IDisposable | UnsafeChunkData.cs:5 | 169 | методы: Get, Get, CheckSameValues, CheckSameValue, Set |
| UnsafeChunkData.LayerData | struct |  | UnsafeChunkData.cs:7 | 5 |  |
| UnsafeChunkXZMap | struct | IDisposable | UnsafeChunkXZMap.cs:5 | 66 | методы: Get, Set, Clear, Dispose, CalculateOwnedBytes |
| Vector2d | struct | IEquatable<Vector2d> | Vector2d.cs:5 | 114 | методы: Equals, Equals, Equals, GetHashCode, Dot |
| Vector2EqualityComparer | class | IEqualityComparer<Vector2> | Vector2EqualityComparer.cs:4 | 19 | методы: Equals, GetHashCode |
| Vector2F | struct | IEquatable<Vector2F> | Vector2F.cs:3 | 79 | методы: Lengthsquared, GetHashCode, Lengthsquared, Equals, Equals |
| Vector2i | struct | IEquatable<Vector2i> | Vector2i.cs:5 | 211 | методы: Set, AsVector2Int, AsVector2, Equals, Equals |
| Vector3b | struct | IEquatable<Vector3b> | Vector3b.cs:4 | 58 | методы: ToVector3i, GetHashCode, Equals, Equals |
| Vector3d | struct | IEquatable<Vector3d> | Vector3d.cs:4 | 109 | методы: Equals, Equals, Equals, GetHashCode, ToString |
| Vector3EqualityComparer | class | IEqualityComparer<Vector3> | Vector3EqualityComparer.cs:4 | 19 | методы: Equals, GetHashCode |
| Vector3i | struct | IEquatable<Vector3i> | Vector3i.cs:5 | 362 | методы: FloorToInt, RoundToInt, Equals, Equals, Equals |
| Vector3ToFixedEqualityComparer | class | IEqualityComparer<Vector3> | Vector3ToFixedEqualityComparer.cs:5 | 28 | методы: Equals, GetHashCode |
| Voxel | class |  | Voxel.cs:4 | 662 | методы: Raycast, Raycast, Raycast, GoBackOnVoxels, OneVoxelStep |
| Voxel.DeletageNextBlockHit | delegate |  | Voxel.cs:6 | 1 | delegate: public delegate bool DeletageNextBlockHit(int _x, int _y, int _z) |
| VoxelMesh | class |  | VoxelMesh.cs:8 | 1559 | методы: Create, SetTemperature, Write, Read, BlockFaceToColor |
| VoxelMesh.CreateFlags | enum |  | VoxelMesh.cs:26 | 7 | enum (4): None, Collider, Cracks, Default |
| VoxelMesh.EnumMeshType | enum |  | VoxelMesh.cs:10 | 7 | enum (4): Blocks, Models, Terrain, Decals |
| VoxelMesh.MeshFilterState | class |  | VoxelMesh.cs:18 | 7 |  |
| VoxelMeshExt3dModel | class | VoxelMesh, (_meshIndex, _minSize) | VoxelMeshExt3dModel.cs:4 | 98 | методы: Write, Read, AddMesh, CopyToColliders, ClearMesh |
| VoxelMeshLayer | class | IMemoryPoolableObject | VoxelMeshLayer.cs:4 | 137 | методы: Reset, Cleanup, StaticCleanup, SizeToChunkDefaults, HasContent |
| VoxelMeshTerrain | class | VoxelMesh | VoxelMeshTerrain.cs:6 | 510 | методы: EncodeTexIds, DecodeMainTexId, DecodeSideTexId, UpdateColors, GetColorForTextureId |
| WaterClippingUtils | class |  | WaterClippingUtils.cs:5 | 113 | методы: GetCubePlaneIntersectionEdgeLoop, DebugDrawIntersectionSurface, DebugDrawCubeVertPlaneOffsets |
| WaterClippingVolume | class |  | WaterClippingVolume.cs:3 | 32 | методы: Prepare, ApplyClipping |
| WaterConstants | class |  | WaterConstants.cs:1 | 19 | методы: GetStableMassBelow |
| WaterDataHandle | struct | IDisposable | WaterDataHandle.cs:7 | 375 | методы: AllocateNew, IsInGroundWater, SetVoxelActive, SetVoxelActive, EnqueueVoxelActive |
| WaterDebug | class |  | WaterDebug.cs:3 | 59 | методы: Init, InitializeForChunk, Draw, Cleanup |
| WaterDebugAssets | class |  | WaterDebugAssets.cs:4 | 46 | методы: GenerateCubeMesh, CreateDebugMaterial |
| WaterDebugManager | class |  | WaterDebugManager.cs:5 | 147 | методы: InitializeDebugRender, DebugDraw, Cleanup |
| WaterDebugManager.InitializedRenderer | struct |  | WaterDebugManager.cs:7 | 7 |  |
| WaterDebugManager.RendererHandle | struct |  | WaterDebugManager.cs:15 | 55 | методы: SetChunkOrigin, SetWater, Reset |
| WaterDebugPools | class |  | WaterDebugPools.cs:1 | 26 | методы: CreatePools, Cleanup |
| WaterDebugRenderer | class | IMemoryPoolableObject | WaterDebugRenderer.cs:4 | 103 | методы: SetChunkOrigin, SetWater, LoadFromChunk, Draw, Clear |
| WaterDebugRendererLayer | class | IMemoryPoolableObject | WaterDebugRendererLayer.cs:5 | 221 | методы: SetLayerOrigin, SetWater, Draw, Reset, Cleanup |
| WaterEvaporationManager | class | MonoBehaviour | WaterEvaporationManager.cs:5 | 309 | методы: Start, Update, UpdateEvaporation, ClearAll, AddToRestList |
| WaterEvaporationManager.BlockData | class |  | WaterEvaporationManager.cs:7 | 16 |  |
| WaterFlow | struct |  | WaterFlow.cs:1 | 6 |  |
| WaterInfo | struct |  | WaterInfo.cs:1 | 12 |  |
| WaterMeshUtils | class |  | WaterMeshUtils.cs:3 | 7 | методы: RenderFace |
| WaterNeighborCacheNative | struct |  | WaterNeighborCacheNative.cs:4 | 71 | методы: InitializeCache, SetChunk, SetVoxel, TryGetNeighbor |
| WaterSimulationApplyChanges | class |  | WaterSimulationApplyChanges.cs:5 | 333 | методы: GetChangeWriter, DiscardChangesForChunks, ApplyChanges, HasNetWorkLimitBeenReached, SetupForSend |
| WaterSimulationApplyChanges.ChangesForChunk | class | IMemoryPoolableObject | WaterSimulationApplyChanges.cs:7 | 57 | методы: Cleanup, Reset |
| WaterSimulationApplyChanges.ChangesForChunk.Writer | struct | IDisposable | WaterSimulationApplyChanges.cs:9 | 27 | методы: RecordChange, Dispose |
| WaterSimulationApplyFlows | struct | IJobParallelFor | WaterSimulationApplyFlows.cs:7 | 98 | методы: Execute |
| WaterSimulationCalcFlows | struct | IJobParallelFor | WaterSimulationCalcFlows.cs:7 | 276 | методы: Execute |
| WaterSimulationNative | class |  | WaterSimulationNative.cs:10 | 408 | методы: Init, InitializeChunk, SetPaused, Step, Update |
| WaterSimulationNative.ChunkHandle | struct |  | WaterSimulationNative.cs:20 | 60 | методы: SetWaterMass, SetVoxelSolid, WakeNeighbours, Reset |
| WaterSimulationNative.HandleInitRequest | struct |  | WaterSimulationNative.cs:12 | 7 |  |
| WaterSimulationPostProcess | struct | IJob | WaterSimulationPostProcess.cs:6 | 32 | методы: Execute |
| WaterSimulationPreProcess | struct | IJob | WaterSimulationPreProcess.cs:8 | 87 | методы: Execute |
| WaterSourceInfo | class | MonoBehaviour | WaterSourceInfo.cs:3 | 10 |  |
| WaterSplashCubes | class |  | WaterSplashCubes.cs:5 | 268 | методы: MakeKey, GetSyncRoot, Update, RemoveSplashAt, AddSplashAt |
| WaterSplashCubes.ParticlePlacement | class |  | WaterSplashCubes.cs:15 | 15 |  |
| WaterSplashCubes.SplashType | enum |  | WaterSplashCubes.cs:7 | 7 | enum (4): Splash, Slope, Area, Mist |
| WaterStats | struct |  | WaterStats.cs:3 | 47 | методы: Sum, ResetFrame |
| WaterStatsProfiler | class |  | WaterStatsProfiler.cs:4 | 50 | методы: SampleTick |
| WaterStatsProfiler.Timer | struct |  | WaterStatsProfiler.cs:6 | 25 | методы: Start, Stop, Sample |
| WaterUtils | class |  | WaterUtils.cs:1 | 73 | методы: GetVoxelKey2D, GetVoxelKey, IsChunkSafeToUpdate, TryOpenChunkForUpdate, CanWaterFlowThrough |
| WaterValue | struct |  | WaterValue.cs:3 | 99 | методы: HasMass, GetMass, GetMassPercent, SetMass, ToString |
| WaterVoxelState | struct | IEquatable<WaterVoxelState> | WaterVoxelState.cs:4 | 102 | методы: IsDefault, IsSolidYPos, IsSolidYNeg, IsSolidXPos, IsSolidXNeg |
| WaterVoxelUpdate | struct |  | WaterVoxelUpdate.cs:3 | 6 |  |
| WeatherManager | class | MonoBehaviour | WeatherManager.cs:7 | 2115 | Погода/температура/осадки |
| WeatherManager.BiomeWeather | class |  | WeatherManager.cs:148 | 240 | методы: CloudThickness, FogPercent, Wind, FrameUpdate, ParamsFrameUpdate |
| WeatherManager.CloudTypes | enum |  | WeatherManager.cs:9 | 7 | enum (3): Whispy, Fluffy, ThickOvercast |
| WeatherManager.DistantStormGrid | class |  | WeatherManager.cs:389 | 253 | методы: Init, Update |
| WeatherManager.DistantStormGrid.Item | struct |  | WeatherManager.cs:392 | 12 |  |
| WeatherManager.Param | class |  | WeatherManager.cs:62 | 85 | методы: FrameUpdate, Clamp, Set, SetTarget |
| WeatherManager.ParticleData | class |  | WeatherManager.cs:17 | 44 |  |
| WeatherPackage | class |  | WeatherPackage.cs:1 | 34 | методы: CopyTo, ToString |
| WeatherParams | class |  | WeatherParams.cs:1 | 9 |  |
| World | class | WorldBase, IBlockAccess | World.cs:14 | 5303 | Мир: чанки, блоки (GetBlock/SetBlock), сущности, локальные игроки, спавн, биомы, TileEntity |
| World.ClipBlock | class |  | World.cs:20 | 52 | методы: ResetStorage, New |
| World.GroupBounds | struct |  | World.cs:73 | 15 | методы: IsWithinSize |
| World.OnEntityLoadedDelegate | delegate |  | World.cs:16 | 1 | delegate: public delegate void OnEntityLoadedDelegate(Entity _entity) |
| World.OnEntityUnloadedDelegate | delegate |  | World.cs:18 | 1 | delegate: public delegate void OnEntityUnloadedDelegate(Entity _entity, EnumRemoveEntityReason _reas |
| World.WorldEvent | enum |  | World.cs:89 | 4 | enum (1): BloodMoon |
| WorldAddress | struct |  | WorldAddress.cs:3 | 122 | методы: Create, CreateForTileEntity, CreateForTEFeature, CreateForEntity, Resolve |
| WorldAddress.WorldObjectType | enum | byte | WorldAddress.cs:5 | 7 | enum (4): None, TileEntity, TEFeature, Entity |
| WorldBase | class | IBlockAccess, IChunkAccess | WorldBase.cs:6 | 272 | методы: GetChunkSync, GetChunkSync, GetChunkSync, GetChunkSync, GetChunkSync |
| WorldBiomeProviderFromHeight | class | IBiomeProvider | WorldBiomeProviderFromHeight.cs:3 | 94 | методы: GetWorldName, SetBiomeSizeFactor, InitData, Init, GetSubBiomeIdxAt |
| WorldBiomeProviderFromImage | class | IBiomeProvider | WorldBiomeProviderFromImage.cs:6 | 573 | методы: InitData, GetWorldName, Init, GetBiomeAt, GetBiomeAt |
| WorldBiomes | class |  | WorldBiomes.cs:7 | 470 | методы: Cleanup, CleanupStatic, GetBiomeCount, GetBiomeMap, GetBiome |
| WorldBlockFiller | class |  | WorldBlockFiller.cs:3 | 215 | методы: resetBlockInformation, setBlockToFill, fillChunk |
| WorldBlockTicker | class |  | WorldBlockTicker.cs:6 | 355 | методы: Cleanup, Tick, AddScheduledBlockUpdate, OnChunkAdded, OnChunkRemoved |
| WorldBlockTicker.EntryComparer | class | IComparer | WorldBlockTicker.cs:8 | 26 | методы: Compare |
| WorldBlockTickerEntry | class |  | WorldBlockTickerEntry.cs:3 | 68 | методы: Read, Write, Equals, GetHashCode, ToHashCode |
| WorldChunkCache | class | IChunkAccess | WorldChunkCache.cs:5 | 356 | методы: MakeChunkKey, extractX, extractZ, extractXZ, GetChunkSync |
| WorldConstants | class |  | WorldConstants.cs:3 | 110 | методы: MapBlockToUVRect, MapDamageToUVRect |
| WorldCreationData | class |  | WorldCreationData.cs:4 | 39 | методы: Apply |
| WorldDecoratorBlocksFromBiome | class | IWorldDecorator | WorldDecoratorBlocksFromBiome.cs:5 | 393 | методы: DecorateChunkOverlapping |
| WorldDecoratorPOIFromImage | class | IWorldDecorator | WorldDecoratorPOIFromImage.cs:8 | 406 | методы: InitData, GetWaterChunks16x16, LoadWaterInfo, DecorateChunkOverlapping |
| WorldEnvironment | class | MonoBehaviour | WorldEnvironment.cs:6 | 634 | методы: Init, OnXMLChanged, CreateUnityTerrain, CreateUnityTerrainOld, OnChunkDisplayed |
| WorldGridCompressedData | class |  | WorldGridCompressedData.cs:4 | 83 | методы: GetData, GetData, Contains |
| WorldPreviewTerrain | class |  | WorldPreviewTerrain.cs:6 | 217 | методы: Init, SetTexture, GenerateTerrain, Cleanup |
| WorldRayHitInfo | class |  | WorldRayHitInfo.cs:3 | 62 | методы: Clear, CopyFrom, Clone |
| WorldRefMono | class | MonoBehaviour | WorldRefMono.cs:3 | 4 |  |
| WorldState | class |  | WorldState.cs:4 | 617 | методы: Load, Save, Save, SetFrom, ResetDynamicData |
| WorldStats | class |  | WorldStats.cs:5 | 360 | методы: FromProperties, ToProperties, CaptureWorldStats, CaptureCameraStatsCo |
| WorldStats.MeshStats | class |  | WorldStats.cs:7 | 31 | методы: FromProperties, ToProperties |
