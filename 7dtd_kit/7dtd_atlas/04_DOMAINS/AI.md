# Домен AI: ИИ: EAI*, AI-директор, UAI, поиск пути, чувства

Типов (с вложенными): 191; верхнего уровня: 133; файлов: 133; строк кода ≈ 20192.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **SleeperVolume** (`SleeperVolume.cs:8`, 1558 LOC) — Объём со спящими зомби в POI (спавн по триггеру/шуму)
- **EAIManager** (`EAIManager.cs:7`, 550 LOC) — Менеджер ИИ-задач сущности (AITask-N/AITarget-N из entityclasses.xml); GetType -> класс EAI+Имя
- **AIDirector** (`AIDirector.cs:9`, 542 LOC) — ИИ-директор: события активности, шум, орды; компоненты AIDirector*Component
- **EAIBase** (`EAIBase.cs:7`, 147 LOC) — База ИИ-задач (CanExecute/Start/Update/Reset)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| ActionData | struct |  | UAI/ActionData.cs:5 | 46 | методы: ClearData |
| AIAimFocusOffset | enum |  | AIAimFocusOffset.cs:1 | 7 | enum (4): Feet, Belly, Chest, Head |
| AIAirDrop | class |  | AIAirDrop.cs:6 | 394 | методы: Tick, Angle |
| AIAirDrop.FlightPath | class |  | AIAirDrop.cs:33 | 14 |  |
| AIAirDrop.PlayerCluster | class |  | AIAirDrop.cs:20 | 12 |  |
| AIAirDrop.SupplyCrateSpawn | class |  | AIAirDrop.cs:9 | 10 |  |
| AIClaimTokenFlags | enum |  | AIClaimTokenFlags.cs:3 | 6 | enum (2): None, UpdateTimeout |
| AIDirector | class |  | AIDirector.cs:9 | 542 | ИИ-директор: события активности, шум, орды; компоненты AIDirector*Component |
| AIDirector.HordeEvent | enum |  | AIDirector.cs:12 | 7 | enum (4): None, Warn1, Warn2, Spawn |
| AIDirectorAirDropComponent | class | AIDirectorComponent | AIDirectorAirDropComponent.cs:6 | 349 | методы: Connect, InitNewGame, Tick, Read, Write |
| AIDirectorAirDropComponent.SupplyCrateCache | class |  | AIDirectorAirDropComponent.cs:9 | 18 |  |
| AIDirectorAirDropComponent.UlongAsUshorts | struct |  | AIDirectorAirDropComponent.cs:28 | 18 |  |
| AIDirectorBloodMoonComponent | class | AIDirectorComponent | AIDirectorBloodMoonComponent.cs:5 | 358 | методы: InitNewGame, Tick, SetForToday, Read, Write |
| AIDirectorBloodMoonParty | class |  | AIDirectorBloodMoonParty.cs:5 | 432 | методы: Tick, PlayerLoggedOut, KillPartyZombies, IsMemberOfParty, TryAddPlayer |
| AIDirectorBloodMoonParty.ManagedZombie | class |  | AIDirectorBloodMoonParty.cs:8 | 16 |  |
| AIDirectorChunkData | class |  | AIDirectorChunkData.cs:4 | 155 | методы: StartNeighborCooldown, GetEvent, Write, Read, AddEvent |
| AIDirectorChunkEvent | class |  | AIDirectorChunkEvent.cs:3 | 63 | методы: Write, Read |
| AIDirectorChunkEventComponent | class | AIDirectorHordeComponent | AIDirectorChunkEventComponent.cs:5 | 340 | методы: Clear, Tick, Read, Write, GetActiveCount |
| AIDirectorChunkEventComponent.Horde | class | AIScoutHordeSpawner.IHorde | AIDirectorChunkEventComponent.cs:8 | 86 | методы: SpawnMore, SetSpawnPos, Destroy, Tick |
| AIDirectorComponent | class |  | AIDirectorComponent.cs:1 | 31 | методы: Connect, InitNewGame, Tick, Read, Write |
| AIDirectorConstants | class |  | AIDirectorConstants.cs:3 | 61 |  |
| AIDirectorData | class |  | AIDirectorData.cs:3 | 51 | методы: InitStatic, Cleanup, AddNoisySound, FindNoise |
| AIDirectorData.Noise | struct |  | AIDirectorData.cs:5 | 12 |  |
| AIDirectorGameStagePartySpawner | class |  | AIDirectorGameStagePartySpawner.cs:5 | 261 | методы: SetScaling, ResetPartyLevel, CalcPartyLevel, SetPartyLevel, Tick |
| AIDirectorHordeComponent | class | AIDirectorComponent | AIDirectorHordeComponent.cs:4 | 293 |  |
| AIDirectorMarkerManagementComponent | class | AIDirectorComponent | AIDirectorMarkerManagementComponent.cs:5 | 48 | методы: Tick, FindBestMarker |
| AIDirectorPlayerInventory | struct | IEquatable<AIDirectorPlayerInventory> | AIDirectorPlayerInventory.cs:4 | 123 | методы: FromEntity, Equals, TrackedItemsFromBag, TrackedItemsFromInventory |
| AIDirectorPlayerInventory.ItemId | struct | IEquatable<ItemId> | AIDirectorPlayerInventory.cs:6 | 39 | методы: FromStack, Read, Write, Equals |
| AIDirectorPlayerManagementComponent | class | AIDirectorComponent | AIDirectorPlayerManagementComponent.cs:3 | 65 | методы: Tick, AddPlayer, RemovePlayer, UpdatePlayerInventory, UpdatePlayerInventory |
| AIDirectorPlayerState | class | IMemoryPoolableObject | AIDirectorPlayerState.cs:3 | 55 | методы: Construct, Reset, Cleanup |
| AIDirectorPooledMarker | class | MonoBehaviour | AIDirectorPooledMarker.cs:3 | 12 |  |
| AIDirectorPrivateData | class |  | AIDirectorPrivateData.cs:3 | 4 |  |
| AIDirectorSmellMarker | class | IAIDirectorMarker, IMemoryPoolableObject | AIDirectorSmellMarker.cs:5 | 199 | методы: Reference, Release, Reset, Cleanup, Tick |
| AIDirectorWanderingHordeComponent | class | AIDirectorHordeComponent | AIDirectorWanderingHordeComponent.cs:4 | 203 | методы: InitNewGame, Tick, Read, Write, StartSpawning |
| AIDirectorZombieState | class | IMemoryPoolableObject | AIDirectorZombieState.cs:3 | 23 | методы: Construct, Reset, Cleanup |
| AIFocus | struct |  | AIFocus.cs:1 | 14 | методы: SetFocus, ClearFocus |
| AIFocusAim | struct | IFocusTarget | AIFocusAim.cs:3 | 31 | методы: GetActiveFocus |
| AIFocusBody | struct | IFocusTarget | AIFocusBody.cs:1 | 63 | методы: TryGetValue, GetActiveFocusForPriority, GetActiveFocus |
| AIFocusConditionDistance | struct |  | AIFocusConditionDistance.cs:3 | 69 | методы: IsFocusDisabled |
| AIHordeSpawner | class |  | AIHordeSpawner.cs:5 | 113 | методы: Tick, Cleanup |
| AIScoutHordeSpawner | class |  | AIScoutHordeSpawner.cs:5 | 277 | методы: Update, Cleanup |
| AIScoutHordeSpawner.IHorde | interface |  | AIScoutHordeSpawner.cs:27 | 12 | интерфейс: SpawnMore, SetSpawnPos, Destroy |
| AIScoutHordeSpawner.ZombieCommand | class |  | AIScoutHordeSpawner.cs:8 | 18 |  |
| AITokenClaim | enum |  | AITokenClaim.cs:1 | 7 | enum (4): NoneAvailable, AlreadyClaimed, CanClaim, Claimed |
| AITokenConfig | struct |  | AITokenConfig.cs:1 | 4 |  |
| AITokenType | enum |  | AITokenType.cs:1 | 7 | enum (4): None, MeleeAttack, RangedAttack, ThrowProjectile |
| AIWanderingHordeSpawner | class |  | AIWanderingHordeSpawner.cs:5 | 284 | методы: Update, Cleanup, RandomPos |
| AIWanderingHordeSpawner.ECommand | enum |  | AIWanderingHordeSpawner.cs:16 | 7 | enum (3): PitStop, Wander, EndPos |
| AIWanderingHordeSpawner.HordeArrivedDelegate | delegate |  | AIWanderingHordeSpawner.cs:8 | 1 | delegate: public delegate void HordeArrivedDelegate() |
| AIWanderingHordeSpawner.SpawnType | enum |  | AIWanderingHordeSpawner.cs:10 | 5 | enum (2): Bandits, Horde |
| AIWanderingHordeSpawner.ZombieCommand | class |  | AIWanderingHordeSpawner.cs:24 | 12 |  |
| ASPPathFinder | class | PathFinder | GamePath/ASPPathFinder.cs:6 | 296 | методы: Calculate, Cancel |
| ASPPathFinderThread | class | PathFinderThread | GamePath/ASPPathFinderThread.cs:7 | 107 | методы: GetFinishedCount, GetQueueCount, StartWorkerThreads, Cleanup, FindPath |
| ASPPathNavigate | class | PathNavigate | GamePath/ASPPathNavigate.cs:6 | 153 | методы: GetPathTo, SetPath, UpdateNavigation |
| AstarManager | class | MonoBehaviour | AstarManager.cs:8 | 776 | методы: Init, CreateNavigator, Cleanup, AddLocation, AddLocationLine |
| AstarManager.Area | class |  | AstarManager.cs:10 | 16 |  |
| AstarManager.Bounds2i | struct |  | AstarManager.cs:27 | 42 | методы: Contains, Encapsulate, ToBounds |
| AstarManager.Location | class |  | AstarManager.cs:70 | 9 |  |
| AstarManager.MergedLocations | struct |  | AstarManager.cs:80 | 7 |  |
| AStarPathFinderThread | class | PathFinderThread | GamePath/AStarPathFinderThread.cs:8 | 140 | методы: GetFinishedCount, GetQueueCount, StartWorkerThreads, Cleanup, IsCalculatingPath |
| AstarVoxelGrid | class | LayerGridGraph | AstarVoxelGrid.cs:8 | 1355 | методы: Init, Validate, RecalculateCell, CalculateConnections, ClearConnections |
| AstarVoxelGrid.HitData | struct |  | AstarVoxelGrid.cs:18 | 8 |  |
| AstarVoxelGrid.HitDataFlags | enum | ushort | AstarVoxelGrid.cs:10 | 7 | enum (3): None, InvalidCover, InsideOversized |
| AstarVoxelGrid.ProceduralGridMover | class |  | AstarVoxelGrid.cs:89 | 262 | методы: UpdateGraph |
| AstarVoxelGrid.VoxelNode | class | LevelGridNode, IMemoryPoolableObject | AstarVoxelGrid.cs:27 | 61 | методы: Reset, Cleanup, ClearCustomConnections, UpdateRecursiveG |
| ConsiderationData | class |  | UAI/ConsiderationData.cs:7 | 13 |  |
| Context | class |  | UAI/Context.cs:6 | 23 |  |
| cPathNodeType | enum |  | RaycastPathing/cPathNodeType.cs:3 | 8 | enum (5): Unassigned, Air, Solid, Door, Half |
| CurveType | enum |  | UAI/CurveType.cs:3 | 13 | enum (10): Constant, Linear, Quadratic, Logistic, Logit, Threshold… |
| dColor | class |  | RaycastPathing/dColor.cs:6 | 10 |  |
| EAIApproachAndAttackTarget | class | EAIBase | EAIApproachAndAttackTarget.cs:7 | 548 | ИИ-задача `ApproachAndAttackTarget` |
| EAIApproachAndAttackTarget.TargetClass | struct |  | EAIApproachAndAttackTarget.cs:10 | 7 |  |
| EAIApproachDistraction | class | EAIBase | EAIApproachDistraction.cs:5 | 130 | ИИ-задача `ApproachDistraction` |
| EAIApproachSpot | class | EAIBase | EAIApproachSpot.cs:5 | 138 | ИИ-задача `ApproachSpot` |
| EAIBase | class |  | EAIBase.cs:7 | 147 | База ИИ-задач (CanExecute/Start/Update/Reset) |
| EAIBlockIf | class | EAIBase | EAIBlockIf.cs:4 | 109 | ИИ-задача `BlockIf` |
| EAIBlockIf.Condition | struct |  | EAIBlockIf.cs:23 | 9 |  |
| EAIBlockIf.eOp | enum |  | EAIBlockIf.cs:15 | 7 | enum (3): None, e, ne |
| EAIBlockIf.eType | enum |  | EAIBlockIf.cs:7 | 7 | enum (3): None, Alert, Investigate |
| EAIBlockingTargetTask | class | EAIBase | EAIBlockingTargetTask.cs:3 | 21 | ИИ-задача `BlockingTargetTask` |
| EAIBreakBlock | class | EAIBase | EAIBreakBlock.cs:5 | 138 | ИИ-задача `BreakBlock` |
| EAIDestroyArea | class | EAIBase | EAIDestroyArea.cs:6 | 300 | ИИ-задача `DestroyArea` |
| EAIDestroyArea.eState | enum |  | EAIDestroyArea.cs:9 | 11 | enum (7): FindExistingPos, FindPos, FindPath, WaitForPath, HasPath, EndPath… |
| EAIDodge | class | EAIBase | EAIDodge.cs:5 | 142 | ИИ-задача `Dodge` |
| EAIDroneItemModHealWeapon | class | EAIDroneItemTask | EAIDroneItemModHealWeapon.cs:4 | 153 | ИИ-задача `DroneItemModHealWeapon` |
| EAIDroneItemModStunWeapon | class | EAIDroneItemTask | EAIDroneItemModStunWeapon.cs:4 | 154 | ИИ-задача `DroneItemModStunWeapon` |
| EAIDroneItemTask | class | EAIItemTask | EAIDroneItemTask.cs:7 | 297 | ИИ-задача `DroneItemTask` |
| EAIItemTask | class | EAIBase | EAIItemTask.cs:3 | 34 | ИИ-задача `ItemTask` |
| EAILeap | class | EAIBase | EAILeap.cs:6 | 117 | ИИ-задача `Leap` |
| EAILook | class | EAIBase | EAILook.cs:4 | 77 | ИИ-задача `Look` |
| EAIManager | class |  | EAIManager.cs:7 | 550 | Менеджер ИИ-задач сущности (AITask-N/AITarget-N из entityclasses.xml); GetType -> класс EAI+Имя |
| EAIMeleeAttackTarget | class | EAIBase | EAIMeleeAttackTarget.cs:6 | 240 | ИИ-задача `MeleeAttackTarget` |
| EAIMeleeAttackTarget.State | enum |  | EAIMeleeAttackTarget.cs:9 | 8 | enum (4): StartAnim, ReleaseAnim, Attack, Release |
| EAIPathTest | class | EAIBase | EAIPathTest.cs:5 | 92 | ИИ-задача `PathTest` |
| EAIRangedAttackTarget | class | EAIBase | EAIRangedAttackTarget.cs:6 | 232 | ИИ-задача `RangedAttackTarget` |
| EAIRangedAttackTarget.State | enum |  | EAIRangedAttackTarget.cs:9 | 8 | enum (4): StartAnim, ReleaseAnim, Attack, Release |
| EAIRunAway | class | EAIBase | EAIRunAway.cs:6 | 133 | ИИ-задача `RunAway` |
| EAIRunawayFromEntity | class | EAIRunAway | EAIRunawayFromEntity.cs:5 | 113 | ИИ-задача `RunawayFromEntity` |
| EAIRunawayWhenHurt | class | EAIRunAway | EAIRunawayWhenHurt.cs:5 | 70 | ИИ-задача `RunawayWhenHurt` |
| EAISetAsTargetIfHurt | class | EAITarget | EAISetAsTargetIfHurt.cs:6 | 141 | ИИ-задача `SetAsTargetIfHurt` |
| EAISetAsTargetIfHurt.TargetClass | struct |  | EAISetAsTargetIfHurt.cs:9 | 5 |  |
| EAISetNearestCorpseAsTarget | class | EAITarget | EAISetNearestCorpseAsTarget.cs:4 | 95 | ИИ-задача `SetNearestCorpseAsTarget` |
| EAISetNearestEntityAsTarget | class | EAITarget | EAISetNearestEntityAsTarget.cs:6 | 400 | ИИ-задача `SetNearestEntityAsTarget` |
| EAISetNearestEntityAsTarget.TargetClass | struct |  | EAISetNearestEntityAsTarget.cs:9 | 9 |  |
| EAISetNearestEntityAsTargetSorter | class | IComparer<Entity> | EAISetNearestEntityAsTargetSorter.cs:4 | 26 | методы: Compare |
| EAITarget | class | EAIBase | EAITarget.cs:3 | 103 | ИИ-задача `Target` |
| EAITaskEntry | class |  | EAITaskEntry.cs:3 | 17 |  |
| EAITaskList | class |  | EAITaskList.cs:4 | 151 | методы: AddTask, AddTaskList, RemoveTask, GetExecutingTasks, GetTask |
| EAITerritorial | class | EAIBase | EAITerritorial.cs:5 | 42 | ИИ-задача `Territorial` |
| EAIWander | class | EAIBase | EAIWander.cs:5 | 112 | ИИ-задача `Wander` |
| EnumAIDirectorChunkEvent | enum |  | EnumAIDirectorChunkEvent.cs:1 | 10 | enum (7): Campfire, Forge, KillAnimal, Sound, Smell, Carcass… |
| Faction | class |  | Faction.cs:4 | 76 | методы: ModifyRelationship, SetRelationship, GetRelationship, SetAlly, Write |
| FloodFillNode | class | RaycastNode | RaycastPathing/FloodFillNode.cs:6 | 44 |  |
| FloodFillNodeScore | class |  | RaycastPathing/FloodFillNodeScore.cs:5 | 9 |  |
| FloodFillPath | class | RaycastPath, (start, target) | RaycastPathing/FloodFillPath.cs:7 | 48 | методы: IsPosOpen, IsPosClosed, getLowestScore, DebugDraw |
| IAIDirectorMarker | interface |  | IAIDirectorMarker.cs:3 | 34 | интерфейс: Reference, Release, Tick, IntensityForPosition |
| MultiTargetPathSelection | enum |  | GamePath/MultiTargetPathSelection.cs:3 | 6 | enum (3): None, Random, Closest |
| NavObject | class |  | NavObject.cs:5 | 509 | методы: IsTrackedTransform, IsTrackedPosition, IsTrackedEntity, IsValidPlayer, AddNavObjectClass |
| NavObject.TrackTypes | enum |  | NavObject.cs:7 | 7 | enum (4): None, Transform, Position, Entity |
| NavObjectClass | class |  | NavObjectClass.cs:4 | 112 | методы: Reset, GetMapSettings, GetCompassSettings, GetOnScreenSettings, GetNavObjectClass |
| NavObjectClass.RequirementTypes | enum |  | NavObjectClass.cs:6 | 17 | enum (14): None, CVar, QuestBounds, Tracking, NoTag, InParty… |
| NavObjectCompassSettings | class | NavObjectSettings | NavObjectCompassSettings.cs:4 | 99 | методы: Init |
| NavObjectCompassSettings.HotZoneSettings | class |  | NavObjectCompassSettings.cs:6 | 17 |  |
| NavObjectCompassSettings.HotZoneSettings.HotZoneTypes | enum |  | NavObjectCompassSettings.cs:8 | 6 | enum (3): None, Treasure, Custom |
| NavObjectManager | class |  | NavObjectManager.cs:5 | 364 | методы: Cleanup, RegisterNavObject, RegisterNavObject, RegisterNavObject, UnRegisterNavObject |
| NavObjectManager.includeInList | delegate |  | NavObjectManager.cs:9 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate bool includeInList(NavObject nav |
| NavObjectManager.NavObjectChangedDelegate | delegate |  | NavObjectManager.cs:7 | 1 | delegate: public delegate void NavObjectChangedDelegate(NavObject newNavObject) |
| NavObjectMapSettings | class | NavObjectSettings | NavObjectMapSettings.cs:3 | 25 | методы: Init |
| NavObjectScreenSettings | class | NavObjectSettings | NavObjectScreenSettings.cs:3 | 63 | методы: Init |
| NavObjectScreenSettings.ShowTextTypes | enum |  | NavObjectScreenSettings.cs:5 | 7 | enum (4): None, Distance, Name, SpawnName |
| NavObjectScreenSettings.SpriteFillTypes | enum |  | NavObjectScreenSettings.cs:13 | 5 | enum (2): None, Health |
| NavObjectSettings | class |  | NavObjectSettings.cs:3 | 26 | методы: Init |
| PathAbstractions | class |  | PathAbstractions.cs:7 | 981 | методы: InvalidateCaches |
| PathAbstractions.AbstractedLocation | struct | IEquatable<AbstractedLocation>, IComparable<AbstractedLocati | PathAbstractions.cs:19 | 178 | методы: Exists, Equals, Equals, GetHashCode, ToString |
| PathAbstractions.Contextual | class |  | PathAbstractions.cs:886 | 54 | методы: FindDownloadedRemoteWorld, FindActiveWorld, FindActiveWorldLocation, DoesWorldExist |
| PathAbstractions.EAbstractedLocationType | enum |  | PathAbstractions.cs:9 | 9 | enum (6): HostSave, LocalSave, UserDataPath, Mods, GameData, None |
| PathAbstractions.SearchDefinition | class |  | PathAbstractions.cs:198 | 137 | методы: GetLocation, GetAvailablePathsList, GetAvailablePathsList, BuildLocation, BuildLocation |
| PathAbstractions.SearchPath | class |  | PathAbstractions.cs:336 | 186 | методы: SetOwner, GetLocation, GetAvailablePathsList, InvalidateCache, TryBuildLocation |
| PathAbstractions.SearchPathBasic | class | SearchPath | PathAbstractions.cs:523 | 81 | методы: GetLocation, GetAvailablePathsList, TryBuildLocation, TryGetBasePath, CanHandleLocationType |
| PathAbstractions.SearchPathMods | class | SearchPath | PathAbstractions.cs:802 | 83 | методы: GetLocation, GetAvailablePathsList, TryBuildLocation, TryGetBasePath, CanHandleLocationType |
| PathAbstractions.SearchPathSaves | class | SearchPath | PathAbstractions.cs:693 | 108 | методы: GetLocation, GetAvailablePathsList, TryBuildLocation, TryGetBasePath, CanHandleLocationType |
| PathAbstractions.SearchPathUserData | class | SearchPath | PathAbstractions.cs:605 | 87 | методы: GetLocation, GetAvailablePathsList, TryBuildLocation, TryGetBasePath, CanHandleLocationType |
| PathEntity | class |  | GamePath/PathEntity.cs:5 | 148 | методы: Destruct, SetPoints, HasPoints, isFinished, NodeCountRemaining |
| PathFinder | class |  | GamePath/PathFinder.cs:5 | 27 | методы: Calculate, Destruct |
| PathFinderThread | class |  | GamePath/PathFinderThread.cs:5 | 48 | методы: GetFinishedCount, GetQueueCount, StartWorkerThreads, Cleanup, IsCalculatingPath |
| PathInfo | class |  | GamePath/PathInfo.cs:6 | 53 | методы: SetStartPos, ResetPathInfo |
| PathInfo.State | enum |  | GamePath/PathInfo.cs:8 | 6 | enum (3): Queued, Pathing, Done |
| PathInfoFleeRandom | class | PathInfo | GamePath/PathInfoFleeRandom.cs:5 | 16 |  |
| PathInfoFleeTarget | class | PathInfoFleeRandom | GamePath/PathInfoFleeTarget.cs:5 | 10 |  |
| PathInfoMultiSource | class | PathInfo | GamePath/PathInfoMultiSource.cs:7 | 14 |  |
| PathInfoMultiTarget | class | PathInfo | GamePath/PathInfoMultiTarget.cs:7 | 18 |  |
| PathInfoSingleTarget | class | PathInfo | GamePath/PathInfoSingleTarget.cs:6 | 19 |  |
| PathNavigate | class |  | GamePath/PathNavigate.cs:3 | 132 | методы: setMoveSpeed, setCanDrown, getCanDrown, noPath, isPlanningPath |
| PathPoint | class |  | GamePath/PathPoint.cs:5 | 106 | методы: Allocate, CompactPool, Release, makeHash, Equals |
| RaycastNode | class |  | RaycastPathing/RaycastNode.cs:7 | 85 | методы: SetParent, AddNeighbor, GetNeighbor, AddChild, SetWaypoint |
| RaycastNodeHierarcy | class |  | RaycastPathing/RaycastNodeHierarcy.cs:7 | 68 | методы: SetWayPoint, SetParent, AddNeighbor, GetNeighbor, AddChild |
| RaycastNodeInfo | class |  | RaycastPathing/RaycastNodeInfo.cs:6 | 39 |  |
| RaycastPath | class |  | RaycastPathing/RaycastPath.cs:7 | 112 | методы: Destruct, AddNode, AddProjectedPoint, DebugDraw |
| RaycastPathInfo | class |  | RaycastPathing/RaycastPathInfo.cs:6 | 48 |  |
| RaycastPathUtils | class |  | RaycastPathing/RaycastPathUtils.cs:6 | 118 | методы: IsPositionBlocked, IsPositionBlocked, IsPointBlocked, CheckPositionBlocked, CheckPositionBlocked |
| RaycastPathWorldUtils | class |  | RaycastPathing/RaycastPathWorldUtils.cs:7 | 586 | методы: GetBlockPosition, GetCenterPosition, IsConfinedSpace, IsUnderground, isPosUnderWater |
| SleeperVolume | class |  | SleeperVolume.cs:8 | 1558 | Объём со спящими зомби в POI (спавн по триггеру/шуму) |
| SleeperVolume.ETriggerType | enum |  | SleeperVolume.cs:10 | 8 | enum (5): Active, Passive, Attack, Trigger, Wander |
| SleeperVolume.GroupCount | struct |  | SleeperVolume.cs:19 | 7 |  |
| SleeperVolume.RespawnData | struct |  | SleeperVolume.cs:27 | 7 |  |
| SleeperVolume.SpawnPoint | struct |  | SleeperVolume.cs:35 | 62 | методы: GetBlock, Read, Write |
| SleeperVolumeToolManager | class |  | SleeperVolumeToolManager.cs:5 | 453 | методы: RegisterSleeperBlock, UnRegisterSleeperBlock, CleanUp, RegisterSleeperVolume, UnRegisterSleeperVolume |
| SleeperVolumeToolManager.BlockData | class |  | SleeperVolumeToolManager.cs:7 | 9 |  |
| TraversalProvider | class | ITraversalProvider | GamePath/TraversalProvider.cs:5 | 30 | методы: CanTraverseConnection, CanTraverse, GetTraversalCost |
| TraversalProviderNoBreak | class | ITraversalProvider | GamePath/TraversalProviderNoBreak.cs:5 | 53 | методы: CanTraverseConnection, CanTraverse, GetTraversalCost |
| UAIAction | class |  | UAI/UAIAction.cs:6 | 75 | методы: GetScore, AddConsideration, AddTask, GetConsiderations, GetTasks |
| UAIBase | class |  | UAI/UAIBase.cs:6 | 128 | методы: Update, Cleanup, Reload |
| UAIConsiderationBase | class |  | UAI/UAIConsiderationBase.cs:7 | 123 | методы: Init, GetScore, ComputeResponseCurve |
| UAIConsiderationPathBlocked | class | UAIConsiderationBase | UAI/UAIConsiderationPathBlocked.cs:7 | 153 | методы: GetScore, IsPathUsageBlocked, CanAttackBlocks, CanAttackBlocks |
| UAIConsiderationSelfHealth | class | UAIConsiderationBase | UAI/UAIConsiderationSelfHealth.cs:6 | 39 | методы: Init, GetScore |
| UAIConsiderationSelfVisible | class | UAIConsiderationBase | UAI/UAIConsiderationSelfVisible.cs:5 | 16 | методы: GetScore |
| UAIConsiderationTargetDistance | class | UAIConsiderationBase | UAI/UAIConsiderationTargetDistance.cs:7 | 41 | методы: Init, GetScore |
| UAIConsiderationTargetFactionStanding | class | UAIConsiderationBase | UAI/UAIConsiderationTargetFactionStanding.cs:6 | 40 | методы: Init, GetScore |
| UAIConsiderationTargetHealth | class | UAIConsiderationBase | UAI/UAIConsiderationTargetHealth.cs:6 | 19 | методы: GetScore |
| UAIConsiderationTargetType | class | UAIConsiderationBase | UAI/UAIConsiderationTargetType.cs:8 | 35 | методы: Init, GetScore |
| UAIConsiderationTargetVisible | class | UAIConsiderationBase | UAI/UAIConsiderationTargetVisible.cs:6 | 17 | методы: GetScore |
| UAIPackage | class |  | UAI/UAIPackage.cs:6 | 76 | методы: DecideAction, GetActions, AddAction |
| UAITaskAttackTargetBlock | class | UAITaskBase | UAI/UAITaskAttackTargetBlock.cs:6 | 58 | методы: Start, Update |
| UAITaskAttackTargetEntity | class | UAITaskBase | UAI/UAITaskAttackTargetEntity.cs:6 | 55 | методы: Start, Update |
| UAITaskBase | class |  | UAI/UAITaskBase.cs:6 | 48 | методы: Init, Start, Update, Stop, Reset |
| UAITaskFleeFromTarget | class | UAITaskBase | UAI/UAITaskFleeFromTarget.cs:5 | 41 | методы: Start, Update |
| UAITaskMoveToTarget | class | UAITaskBase | UAI/UAITaskMoveToTarget.cs:6 | 65 | методы: Start, Update |
| UAITaskWander | class | UAITaskBase | UAI/UAITaskWander.cs:5 | 31 | методы: Start, Update |
| UAIUtils | class |  | UAI/UAIUtils.cs:6 | 79 | методы: DistanceSqr, DistanceSqr, ConvertToEntityAlive |
| UAIUtils.NearestEntitySorter | class | IComparer<Entity> | UAI/UAIUtils.cs:34 | 25 | методы: Compare |
| UAIUtils.NearestWaypointSorter | class | IComparer<Vector3> | UAI/UAIUtils.cs:8 | 25 | методы: Compare |
