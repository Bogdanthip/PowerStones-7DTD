# Домен WORLD_GEN: Генерация мира, POI, префабы

Типов (с вложенными): 141; верхнего уровня: 77; файлов: 75; строк кода ≈ 25503.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **Prefab** (`Prefab.cs:14`, 5437 LOC) — Префаб/POI: блоки, сущности, тайл-энтити, метаданные (теги, сложность)
- **WorldBuilder** (`WorldGenerationEngineFinal/WorldBuilder.cs:18`, 3378 LOC) — Генерация мира RWG (WorldGenerationEngineFinal)
- **PrefabInstance** (`PrefabInstance.cs:7`, 779 LOC) — Размещённый в мире экземпляр префаба

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BiomeType | enum | byte | WorldGenerationEngineFinal/BiomeType.cs:3 | 11 | enum (8): forest, burntForest, desert, snow, wasteland, count… |
| DataMap | class |  | WorldGenerationEngineFinal/DataMap.cs:6 | 43 | методы: Get, Set, Replace |
| District | class |  | WorldGenerationEngineFinal/District.cs:6 | 81 | методы: Init |
| District.Type | enum |  | WorldGenerationEngineFinal/District.cs:8 | 10 | enum (7): None, Commercial, Downtown, Gateway, Industrial, Residential… |
| DistrictPlanner | class |  | WorldGenerationEngineFinal/DistrictPlanner.cs:7 | 253 | методы: PlanTownship |
| DistrictPlannerStatic | class |  | WorldGenerationEngineFinal/DistrictPlannerStatic.cs:5 | 4 |  |
| DynamicPrefabDecorator | class | IDynamicDecorator, ISelectionBoxCallback | DynamicPrefabDecorator.cs:12 | 1445 | методы: Load, GetNextId, Save, Cleanup, GetAllPrefabs |
| HighwayPlanner | class |  | WorldGenerationEngineFinal/HighwayPlanner.cs:6 | 405 | методы: Plan |
| HighwayPlanner.ExitConnection | class |  | WorldGenerationEngineFinal/HighwayPlanner.cs:8 | 15 |  |
| ITileArea | interface |  | ITileArea.cs:1 | 12 | интерфейс: Cleanup |
| Marker | class | PrefabVolumeAbs<Marker> | PrefabVolumes/Marker.cs:7 | 265 | методы: Reset, Read, Write |
| Marker.MarkerSize | enum | byte | PrefabVolumes/Marker.cs:17 | 9 | enum (6): One, ExtraSmall, Small, Medium, Large, Custom |
| Marker.MarkerTypes | enum | byte | PrefabVolumes/Marker.cs:9 | 7 | enum (4): None, POISpawn, RoadExit, PartSpawn |
| Path | class |  | WorldGenerationEngineFinal/Path.cs:8 | 593 | методы: Cleanup, RemoveFromStreetTiles, DrawPathToRoadIds, Crosses, IsConnectedTo |
| PathingUtils | class |  | WorldGenerationEngineFinal/PathingUtils.cs:10 | 1223 | методы: GetPathCost, GetPath, GetPathPoint, FindDetailedPath, DiagonalDist |
| PathingUtils.CalcPathBounds_0000BA87_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/PathingUtils.cs:281 | 57 | методы: Constructor, Initialize, Invoke |
| PathingUtils.CalcPathBounds_0000BA87_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/PathingUtils.cs:278 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void CalcPathBounds_0000BA87_00 |
| PathingUtils.Data | struct |  | WorldGenerationEngineFinal/PathingUtils.cs:13 | 20 |  |
| PathingUtils.FindClosestPathPoint_0000BA88_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/PathingUtils.cs:342 | 56 | методы: Constructor, Initialize, Invoke |
| PathingUtils.FindClosestPathPoint_0000BA88_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/PathingUtils.cs:339 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate float FindClosestPathPoint_0000 |
| PathingUtils.FindClosestPathPoint_0000BA89_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/PathingUtils.cs:402 | 56 | методы: Constructor, Initialize, Invoke |
| PathingUtils.FindClosestPathPoint_0000BA89_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/PathingUtils.cs:399 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate float FindClosestPathPoint_0000 |
| PathingUtils.FindDetailedPath_0000BA84_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/PathingUtils.cs:161 | 56 | методы: Constructor, Initialize, Invoke |
| PathingUtils.FindDetailedPath_0000BA84_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/PathingUtils.cs:158 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate int FindDetailedPath_0000BA84_0 |
| PathingUtils.FindDetailedPath_0000BA86_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/PathingUtils.cs:221 | 56 | методы: Constructor, Initialize, Invoke |
| PathingUtils.FindDetailedPath_0000BA86_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/PathingUtils.cs:218 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate int FindDetailedPath_0000BA86_0 |
| PathingUtils.IsPointOnPath_0000BA8A_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/PathingUtils.cs:462 | 56 | методы: Constructor, Initialize, Invoke |
| PathingUtils.IsPointOnPath_0000BA8A_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/PathingUtils.cs:459 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate bool IsPointOnPath_0000BA8A_002 |
| PathingUtils.MinHeapBinned | struct |  | WorldGenerationEngineFinal/PathingUtils.cs:34 | 113 | методы: Init, Reset, ExtractFirst, Add, Cleanup |
| PathingUtils.PathNodeType | enum |  | WorldGenerationEngineFinal/PathingUtils.cs:148 | 9 | enum (5): Free, Road, Prefab, CityLimits, Blocked |
| PathNode | struct |  | WorldGenerationEngineFinal/PathNode.cs:5 | 21 | методы: Set |
| PathNodePool | struct |  | WorldGenerationEngineFinal/PathNodePool.cs:6 | 58 | методы: Init, Alloc, ReturnAll, Node, Node |
| PathShared | class |  | WorldGenerationEngineFinal/PathShared.cs:5 | 38 | методы: ConvertIdsToColors |
| PathTile | struct |  | WorldGenerationEngineFinal/PathTile.cs:3 | 12 |  |
| PathTile.PathTileStates | enum | byte | WorldGenerationEngineFinal/PathTile.cs:5 | 7 | enum (4): Free, Blocked, Highway, Country |
| POISmoother | class |  | WorldGenerationEngineFinal/POISmoother.cs:5 | 31 | методы: SmoothStreetTiles |
| Prefab | class | INeighborBlockCache, IChunkAccess | Prefab.cs:14 | 5437 | Префаб/POI: блоки, сущности, тайл-энтити, метаданные (теги, сложность) |
| Prefab.BlockStatistics | struct |  | Prefab.cs:16 | 26 | методы: Clear, ToString |
| Prefab.CellPool | class |  | Prefab.cs:83 | 78 | методы: Cleanup, Alloc, CellFromOffset, PtrFromOffset, ToString |
| Prefab.Cells | class |  | Prefab.cs:162 | 600 | методы: Cleanup, ToString, AllocCell, GetCell, GetData |
| Prefab.Cells.Cell | struct |  | Prefab.cs:174 | 191 | методы: Cleanup, ToString, Size, UsedCount, Set |
| Prefab.Cells.CellsAtX | class |  | Prefab.cs:164 | 4 |  |
| Prefab.Cells.CellsAtZ | class |  | Prefab.cs:169 | 4 |  |
| Prefab.Cells.DataFormat | enum |  | Prefab.cs:366 | 6 | enum (2): Empty, RLE |
| Prefab.Data | struct |  | Prefab.cs:43 | 39 | методы: Init, Expand |
| Prefab.PrefabChunk | class | IChunk, IBlockAccess | Prefab.cs:763 | 293 | методы: GetAvailable, GetBlock, GetBlock, GetBlock, GetBlockNoDamage |
| PrefabCache | class |  | PrefabCache.cs:3 | 105 | методы: GetPrefabRotated, GetPrefab, Clear, CalculateStats |
| PrefabCheckState | enum |  | PrefabCheckState.cs:1 | 8 | enum (5): Waiting, Ready, WaitingForCompleteCheck, Run, Warming |
| PrefabData | class |  | PrefabData.cs:4 | 109 | методы: Init, RotatePOIMarkers, LoadPrefabData |
| PrefabDataInstance | class |  | PrefabDataInstance.cs:3 | 50 |  |
| PrefabEditModeManager | class |  | PrefabEditModeManager.cs:7 | 1276 | методы: Init, Update, IsActive, LoadRecentlyUsedOrCreateNew, LoadRecentlyUsed |
| PrefabHelpers | class |  | PrefabHelpers.cs:7 | 910 | методы: IteratePrefabs, Cleanup, convert, convertInsideOutside, SimplifyPrefab |
| PrefabInfoVolume | class | PrefabVolumeAbs<PrefabInfoVolume> | PrefabVolumes/PrefabInfoVolume.cs:3 | 6 |  |
| PrefabInfoVolumeList | class | PrefabVolumeListAbs<PrefabInfoVolumeList, PrefabInfoVolume> | PrefabVolumes/PrefabInfoVolumeList.cs:6 | 66 | методы: ReadFromProperties, WriteToProperties |
| PrefabInsideDataFile | class |  | PrefabInsideDataFile.cs:4 | 139 | методы: Init, Add, Add, Contains, Clone |
| PrefabInstance | class |  | PrefabInstance.cs:7 | 779 | Размещённый в мире экземпляр префаба |
| PrefabInstance.POIMetadata | class |  | PrefabInstance.cs:49 | 70 | методы: Write, ToPrefabInstance |
| PrefabInstance.Serializable | struct |  | PrefabInstance.cs:9 | 39 | методы: Write, GetLength |
| PrefabInstanceClientManager | class |  | PrefabInstanceClientManager.cs:4 | 165 | методы: Cleanup, StartAsServer, StartAsClient, PrefabLoadedClient, PrefabChangedClient |
| PrefabInstanceGizmo | class | MonoBehaviour | PrefabInstanceGizmo.cs:3 | 87 |  |
| PrefabLODManager | class |  | PrefabLODManager.cs:5 | 588 | методы: TriggerUpdate, FrameUpdate, GetInstance, UpdatePrefabsAround, meshLoadedCallback |
| PrefabLODManager.MeshPrefabSet | class |  | PrefabLODManager.cs:20 | 13 |  |
| PrefabLODManager.PrefabGameObject | class |  | PrefabLODManager.cs:7 | 12 |  |
| PrefabManager | class |  | WorldGenerationEngineFinal/PrefabManager.cs:10 | 350 | методы: LoadPrefabs, ShufflePrefabData, Clear, ClearDisplayed, Cleanup |
| PrefabManager.POIWeightData | class |  | WorldGenerationEngineFinal/PrefabManager.cs:12 | 27 |  |
| PrefabManagerData | class |  | WorldGenerationEngineFinal/PrefabManagerData.cs:6 | 78 | методы: LoadPrefabs, ShufflePrefabData, Cleanup, GetPreviewPrefabWithAnyTags |
| PrefabManagerStatic | class |  | WorldGenerationEngineFinal/PrefabManagerStatic.cs:5 | 8 |  |
| PrefabMarkerVolumeList | class | PrefabVolumeListAbs<PrefabMarkerVolumeList, Marker> | PrefabVolumes/PrefabMarkerVolumeList.cs:7 | 222 | методы: ReadFromProperties, WriteToProperties, AddNewVolume, SetVolume, AddSelectionBox |
| PrefabPreviewManager | class |  | PrefabPreviewManager.cs:7 | 342 | методы: InitPrefabs, RemovePrefabs, Update, ForceUpdate, ClearDisplayedPrefabs |
| PrefabPreviewManager.PrefabGameObject | class |  | PrefabPreviewManager.cs:9 | 7 |  |
| PrefabSleeperVolume | class | PrefabVolumeAbs<PrefabSleeperVolume> | PrefabVolumes/PrefabSleeperVolume.cs:5 | 128 | методы: Reset, Read, Write, SetTrigger, SetTriggeredByFlag |
| PrefabSleeperVolumeList | class | PrefabVolumeListAbs<PrefabSleeperVolumeList, PrefabSleeperVo | PrefabVolumes/PrefabSleeperVolumeList.cs:7 | 248 | методы: ReadFromProperties, WriteToProperties, AddNewVolume, SetVolume, CopyVolumesIntoWorld |
| PrefabTeleportVolume | class | PrefabVolumeAbs<PrefabTeleportVolume> | PrefabVolumes/PrefabTeleportVolume.cs:3 | 6 |  |
| PrefabTeleportVolumeList | class | PrefabVolumeListAbs<PrefabTeleportVolumeList, PrefabTeleport | PrefabVolumes/PrefabTeleportVolumeList.cs:6 | 82 | методы: ReadFromProperties, WriteToProperties, CanCreateVolume, AddExistingVolume |
| PrefabTriggerData | class |  | PrefabTriggerData.cs:5 | 349 | методы: ResetData, Update, HandleNeedTriggers, RefreshTriggers, RefreshTriggersForQuest |
| PrefabTriggerVolume | class | PrefabVolumeAbs<PrefabTriggerVolume> | PrefabVolumes/PrefabTriggerVolume.cs:6 | 87 | методы: Reset, Read, Write, SetTriggersFlag, RemoveTriggersFlag |
| PrefabTriggerVolumeList | class | PrefabVolumeListAbs<PrefabTriggerVolumeList, PrefabTriggerVo | PrefabVolumes/PrefabTriggerVolumeList.cs:6 | 114 | методы: ReadFromProperties, WriteToProperties, CopyVolumesIntoWorld |
| PrefabVolumeAbs | class |  | PrefabVolumes/PrefabVolumeAbs.cs:6 | 162 | методы: Use, Reset, MarkUnused, Read, Write |
| PrefabVolumeAbs | class | PrefabVolumeAbs | PrefabVolumes/PrefabVolumeAbs.cs:168 | 36 | методы: Clone, CloneGeneric, CopyValues |
| PrefabVolumeAbs.EVolumeType | enum | byte | PrefabVolumes/PrefabVolumeAbs.cs:8 | 9 | enum (6): Sleeper, Teleport, Info, Wall, Trigger, Marker |
| PrefabVolumeListAbs | class |  | PrefabVolumes/PrefabVolumeListAbs.cs:6 | 45 | методы: Get, CopyFrom, ReadFromProperties, WriteToProperties, SendAllVolumesToClient |
| PrefabVolumeListAbs | class | PrefabVolumeListAbs | PrefabVolumes/PrefabVolumeListAbs.cs:51 | 301 | методы: Get, CopyFrom, SendAllVolumesToClient, Move, RotateY |
| PrefabVolumeManager | class | ISelectionBoxCallback | PrefabVolumeManager.cs:5 | 265 | методы: AddVolumeServer, CloneVolumeServer, UpdatePropertiesServer, AddUpdatePropertiesClient, GetPrefabIdAndVolumeId |
| PrefabWallVolume | class | PrefabVolumeAbs<PrefabWallVolume> | PrefabVolumes/PrefabWallVolume.cs:3 | 6 |  |
| PrefabWallVolumeList | class | PrefabVolumeListAbs<PrefabWallVolumeList, PrefabWallVolume> | PrefabVolumes/PrefabWallVolumeList.cs:6 | 90 | методы: ReadFromProperties, WriteToProperties, CopyVolumesIntoWorld |
| Rand | class |  | WorldGenerationEngineFinal/Rand.cs:5 | 86 | методы: Cleanup, Free, SetSeed, Float, Int |
| RandomCountyNameGenerator | class |  | WorldGenerationEngineFinal/RandomCountyNameGenerator.cs:5 | 59 | методы: GetName |
| RawStamp | class |  | WorldGenerationEngineFinal/RawStamp.cs:8 | 166 | методы: SmoothAlpha, BoxAlpha, Clear, SmoothAlpha_0024BurstManaged |
| RawStamp.Data | struct |  | WorldGenerationEngineFinal/RawStamp.cs:11 | 16 |  |
| RawStamp.SmoothAlpha_0000BAD3_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/RawStamp.cs:31 | 57 | методы: Constructor, Initialize, Invoke |
| RawStamp.SmoothAlpha_0000BAD3_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/RawStamp.cs:28 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void SmoothAlpha_0000BAD3_0024P |
| Stamp | class |  | WorldGenerationEngineFinal/Stamp.cs:7 | 127 |  |
| StampGroup | class |  | WorldGenerationEngineFinal/StampGroup.cs:5 | 12 |  |
| StampManager | class |  | WorldGenerationEngineFinal/StampManager.cs:12 | 801 | методы: ClearStamps, DrawStampGroup, DrawStampGroup, DrawWaterStampGroup, DrawStamp |
| StampManager.DrawStamp_0000BAF6_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/StampManager.cs:36 | 57 | методы: Constructor, Initialize, Invoke |
| StampManager.DrawStamp_0000BAF6_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/StampManager.cs:33 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void DrawStamp_0000BAF6_0024Pos |
| StampManager.DrawWaterStamp_0000BAF9_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/StampManager.cs:97 | 57 | методы: Constructor, Initialize, Invoke |
| StampManager.DrawWaterStamp_0000BAF9_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/StampManager.cs:94 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void DrawWaterStamp_0000BAF9_00 |
| StampManager.RotateParams | struct |  | WorldGenerationEngineFinal/StampManager.cs:15 | 17 |  |
| StreetTile | class |  | WorldGenerationEngineFinal/StreetTile.cs:9 | 1727 | методы: SetTownship, HasRoadExit, UpdateValidity, GetStamp, GetNeighbors |
| StreetTile.RoadShapeTypes | enum |  | WorldGenerationEngineFinal/StreetTile.cs:11 | 9 | enum (5): straight, t, intersection, cap, corner |
| StreetTileData | struct |  | WorldGenerationEngineFinal/StreetTileData.cs:3 | 8 |  |
| StreetTileShared | class |  | WorldGenerationEngineFinal/StreetTileShared.cs:5 | 77 |  |
| TerrainType | enum | byte | WorldGenerationEngineFinal/TerrainType.cs:3 | 7 | enum (4): plains, hills, mountains, none |
| TileArea | class | ITileArea<T> | TileArea.cs:3 | 68 | методы: Remove |
| TileAreaCache | class | ITileArea<T[,]> | TileAreaCache.cs:3 | 111 | методы: Cleanup |
| TileAreaConfig | struct |  | TileAreaConfig.cs:1 | 61 | методы: checkCoordinates |
| TileAreaSimple | class | ITileArea<T> | TileAreaSimple.cs:3 | 22 |  |
| TileAreaUtils | class |  | TileAreaUtils.cs:3 | 20 | методы: MakeKey, GetTileXPos, GetTileZPos |
| TileFile | class | IDisposable | TileFile.cs:3 | 58 | методы: IsInDatabase, LoadTile, Dispose |
| TileGroup | class |  | WorldGenerationEngineFinal/TileGroup.cs:5 | 6 |  |
| TownPlanner | class |  | WorldGenerationEngineFinal/TownPlanner.cs:6 | 609 | методы: Plan, SpawnPrefabs |
| TownPlanner.BiomeStats | class |  | WorldGenerationEngineFinal/TownPlanner.cs:8 | 7 |  |
| TownPlanner.TownshipSpawnInfo | class |  | WorldGenerationEngineFinal/TownPlanner.cs:16 | 18 |  |
| Township | class |  | WorldGenerationEngineFinal/Township.cs:7 | 270 | методы: Cleanup, GetTypeName, IsBig, IsRoadside, IsRural |
| TownshipData | class |  | WorldGenerationEngineFinal/TownshipData.cs:5 | 49 |  |
| TownshipData.eCategory | enum |  | WorldGenerationEngineFinal/TownshipData.cs:7 | 7 | enum (4): Normal, Roadside, Rural, Wilderness |
| TownshipShared | class |  | WorldGenerationEngineFinal/TownshipShared.cs:3 | 20 |  |
| TranslationData | struct |  | WorldGenerationEngineFinal/TranslationData.cs:3 | 27 |  |
| WildernessPathPlanner | class |  | WorldGenerationEngineFinal/WildernessPathPlanner.cs:7 | 202 | методы: Plan |
| WildernessPlanner | class |  | WorldGenerationEngineFinal/WildernessPlanner.cs:7 | 135 | методы: AddPathInfo, Plan |
| WildernessPlanner.WildernessPathInfo | class |  | WorldGenerationEngineFinal/WildernessPlanner.cs:9 | 18 |  |
| WorldBuilder | class |  | WorldGenerationEngineFinal/WorldBuilder.cs:18 | 3378 | Генерация мира RWG (WorldGenerationEngineFinal) |
| WorldBuilder.AdjustHeights_0000BBD7_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/WorldBuilder.cs:380 | 57 | методы: Constructor, Initialize, Invoke |
| WorldBuilder.AdjustHeights_0000BBD7_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/WorldBuilder.cs:377 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void AdjustHeights_0000BBD7_002 |
| WorldBuilder.BiomeLayout | enum |  | WorldGenerationEngineFinal/WorldBuilder.cs:21 | 8 | enum (5): CenterForest, CenterWasteland, Circle, Circle2, Line |
| WorldBuilder.BiomeTypeData | class |  | WorldGenerationEngineFinal/WorldBuilder.cs:136 | 22 |  |
| WorldBuilder.ClearWaterUnderTerrain_0000BBBA_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/WorldBuilder.cs:197 | 57 | методы: Constructor, Initialize, Invoke |
| WorldBuilder.ClearWaterUnderTerrain_0000BBBA_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/WorldBuilder.cs:194 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void ClearWaterUnderTerrain_000 |
| WorldBuilder.Data | struct |  | WorldGenerationEngineFinal/WorldBuilder.cs:30 | 98 | методы: Init, Cleanup, GetHeight, GetHeight, InWorldBounds |
| WorldBuilder.FinalizeWater_0000BBBD_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/WorldBuilder.cs:258 | 57 | методы: Constructor, Initialize, Invoke |
| WorldBuilder.FinalizeWater_0000BBBD_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/WorldBuilder.cs:255 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void FinalizeWater_0000BBBD_002 |
| WorldBuilder.GenerationSelections | enum |  | WorldGenerationEngineFinal/WorldBuilder.cs:169 | 7 | enum (4): None, Few, Default, Many |
| WorldBuilder.PlayerSpawn | struct |  | WorldGenerationEngineFinal/WorldBuilder.cs:177 | 16 | методы: IsTooClose |
| WorldBuilder.PreviewPoint | struct |  | WorldGenerationEngineFinal/WorldBuilder.cs:159 | 9 |  |
| WorldBuilder.SaveDataPromptMode | enum |  | WorldGenerationEngineFinal/WorldBuilder.cs:129 | 6 | enum (3): On, OnInsufficientSpace, Off |
| WorldBuilder.SmoothRoadTerrainTask_0000BBC4_0024BurstDirectCall | class |  | WorldGenerationEngineFinal/WorldBuilder.cs:319 | 57 | методы: Constructor, Initialize, Invoke |
| WorldBuilder.SmoothRoadTerrainTask_0000BBC4_0024PostfixBurstDelegate | delegate |  | WorldGenerationEngineFinal/WorldBuilder.cs:316 | 2 | delegate: [PublicizedFrom(EAccessModifier.Internal)] public delegate void SmoothRoadTerrainTask_0000 |
| WorldBuilderConstants | class |  | WorldGenerationEngineFinal/WorldBuilderConstants.cs:6 | 34 |  |
| WorldBuilderStatic | class |  | WorldGenerationEngineFinal/WorldBuilderStatic.cs:5 | 8 |  |
| WorldGenerationFromXml | class |  | WorldGenerationEngineFinal/WorldGenerationFromXml.cs:9 | 216 |  |
