# Домен MISC: Прочее (не попало в правила)

Типов (с вложенными): 218; верхнего уровня: 170; файлов: 170; строк кода ≈ 18803.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AddSnowToGlass | class | MonoBehaviour | AddSnowToGlass.cs:4 | 49 |  |
| AdminBlacklist | class | AdminSectionAbs, (_parent, "blacklist") | AdminBlacklist.cs:6 | 135 | методы: Clear, Save, AddBan, RemoveBan, IsBanned |
| AdminBlacklist.BannedUser | struct |  | AdminBlacklist.cs:8 | 50 | методы: ToXml, TryParse |
| AdminSectionAbs | class |  | AdminSectionAbs.cs:3 | 38 | методы: Clear, Parse, Save |
| AdminUsers | class | AdminSectionAbs, (_parent, "users") | AdminUsers.cs:5 | 268 | методы: Clear, Save, AddUser, RemoveUser, HasEntry |
| AdminUsers.GroupPermission | struct |  | AdminUsers.cs:55 | 62 | методы: ToXml, TryParse |
| AdminUsers.UserPermission | struct |  | AdminUsers.cs:7 | 47 | методы: ToXml, TryParse |
| AllowSpawnNearFriend | enum |  | AllowSpawnNearFriend.cs:1 | 6 | enum (3): Disabled, Always, InForest |
| AssetLoaderManager | class |  | AssetLoaderManager.cs:4 | 37 | методы: Add, Add, Update, Cleanup |
| AssetManagers | class |  | AssetManagers.cs:3 | 11 | методы: Initialize |
| BakeScheduler | class |  | BakeScheduler.cs:6 | 180 | методы: Clear, ResetRequests, TickOnce |
| BakeScheduler.BakeJob | struct |  | BakeScheduler.cs:17 | 27 | методы: Begin, End |
| BakeScheduler.BakeJobState | enum |  | BakeScheduler.cs:8 | 8 | enum (5): None, Pending, InProgress, GeneratingMips, Complete |
| BaseStatement | class | BaseDialogItem | BaseStatement.cs:3 | 25 | методы: ToString |
| BenchmarkObject | class |  | BenchmarkObject.cs:7 | 128 | методы: StartTimer, SwitchObject, UpdateName, StopTimer, PrintAll |
| BenchmarkObject.BenchmarkContainer | class |  | BenchmarkObject.cs:9 | 28 |  |
| bleedingScale | class | MonoBehaviour | bleedingScale.cs:3 | 23 |  |
| BlendCycleTimer | class |  | BlendCycleTimer.cs:1 | 100 | методы: Tick, FadeIn, FadeOut, Restart |
| BlendCycleTimer.Dir | enum |  | BlendCycleTimer.cs:3 | 7 | enum (4): In, Hold, Out, Done |
| BlendTimer | class |  | BlendTimer.cs:3 | 61 | методы: Tick, BlendTo, BlendToRate |
| BoundaryProjector | class | MonoBehaviour | BoundaryProjector.cs:5 | 147 | методы: SetRadius, SetAlpha, SetGlow, SetAutoRotate, SetMoveToPosition |
| BoundaryProjector.ProjectorEffectData | class |  | BoundaryProjector.cs:14 | 10 |  |
| BoundaryProjector.ProjectorEntry | class |  | BoundaryProjector.cs:7 | 6 |  |
| BoundaryProjectorTreasure | class | BoundaryProjector | BoundaryProjectorTreasure.cs:3 | 37 |  |
| BrushSettings | class |  | BrushSettings.cs:4 | 222 |  |
| CBCLayer | class | IMemoryPoolableObject | CBCLayer.cs:3 | 24 | методы: Reset, Cleanup, CopyFrom |
| CC | class | ICharacterController | CC.cs:4 | 148 | методы: Move, BeforeCharacterUpdate, OnCollisionOverlap, GetCollisionOverlapScale, UpdateRotation |
| ChannelCalculator | class |  | ChannelCalculator.cs:4 | 269 | методы: BlockRemovedAt, BlockPlacedAt |
| CollisionCallForward | class | MonoBehaviour | CollisionCallForward.cs:3 | 35 | методы: OnCollisionEnter, OnCollisionStay, FindEntity |
| CollisionParticleController | class |  | CollisionParticleController.cs:3 | 42 | методы: Init, CheckCollision, Reset |
| CompanionGroup | class |  | CompanionGroup.cs:3 | 28 | методы: Add, Remove, IndexOf |
| ControllerCamera | class | MonoBehaviour | ControllerCamera.cs:4 | 89 |  |
| ControllerGUI | class | MonoBehaviour | ControllerGUI.cs:4 | 585 |  |
| ControllerMouseSimulation | class | MonoBehaviour | ControllerMouseSimulation.cs:3 | 3 |  |
| CountdownTimer | class |  | CountdownTimer.cs:3 | 91 | методы: SetTimeout, HasPassed, SetPassedIn, Reset, ResetAndRestart |
| CraftCompleteData | class |  | CraftCompleteData.cs:1 | 63 | методы: Write, Read, ReadLegacy |
| CustomController | class | MonoBehaviour | CustomController.cs:4 | 70 |  |
| DangerRoomEnvironmentSim | class | MonoBehaviour | DangerRoomEnvironmentSim.cs:3 | 21 |  |
| DatabaseWithFixedDS | class |  | DatabaseWithFixedDS.cs:6 | 318 | методы: GetAllKeys, GetDS, SetDS, ContainsDS, CountDS |
| DesignatedAreaStore | class |  | DesignatedAreaStore.cs:5 | 112 | методы: Clear, Add, OverlapsBounds, GetAt, GetOuterAt |
| DetectLeaks | class | MonoBehaviour | DetectLeaks.cs:4 | 28 |  |
| Detonator | class | MonoBehaviour | Detonator.cs:4 | 60 | методы: StartCountdown |
| DisplayInfoEntry | class |  | DisplayInfoEntry.cs:1 | 44 |  |
| DisplayInfoEntry.DisplayTypes | enum |  | DisplayInfoEntry.cs:3 | 9 | enum (6): Integer, Decimal1, Decimal2, Bool, Percent, Time |
| Documentation | class | Attribute | Documentation.cs:3 | 11 |  |
| DynamicClassFactory | class |  | DynamicClassFactory.cs:3 | 35 | методы: Instantiate |
| DynamicRagdollFlags | enum |  | DynamicRagdollFlags.cs:3 | 8 | enum (4): None, Active, RagdollOnFall, UseBoneVelocities |
| DynamicRagdollFlagsExtension | class |  | DynamicRagdollFlagsExtension.cs:1 | 7 | методы: HasFlag |
| EAccessModifier | enum |  | EAccessModifier.cs:3 | 11 | enum (7): Unknown, Public, Private, Protected, Internal, ProtectedInternal… |
| eControllerJoystickLayout | enum |  | eControllerJoystickLayout.cs:1 | 7 | enum (4): Standard, Southpaw, Legacy, LegacySouthpaw |
| EDragType | enum |  | EDragType.cs:1 | 6 | enum (3): DragStart, Dragging, DragEnd |
| EHoldType | enum |  | EHoldType.cs:1 | 7 | enum (4): HoldStart, Hold, HoldTimed, HoldEnd |
| eLastKnownPositionEntityType | enum |  | eLastKnownPositionEntityType.cs:1 | 7 | enum (4): None, Vehicle, Drone, Animal |
| EMessageSender | enum |  | EMessageSender.cs:1 | 6 | enum (3): None, Server, SenderIdAsPlayer |
| EnumArmorDamageModifier | enum |  | EnumArmorDamageModifier.cs:1 | 5 | enum (2): Disabled, ItemDegradation |
| EnumCreativeMode | enum |  | EnumCreativeMode.cs:1 | 9 | enum (6): All, Player, Console, Dev, Test, None |
| EnumDamageBonusType | enum |  | EnumDamageBonusType.cs:1 | 6 | enum (3): None, Sneak, Stun |
| EnumDeathPenalty | enum |  | EnumDeathPenalty.cs:1 | 7 | enum (4): None, XPOnly, Injured, Permadeath |
| EnumDropEvent | enum |  | EnumDropEvent.cs:1 | 6 | enum (3): Destroy, Fall, Harvest |
| EnumEnemyDifficulty | enum |  | EnumEnemyDifficulty.cs:1 | 5 | enum (2): Normal, Feral |
| EnumLandClaimDecayMode | enum |  | EnumLandClaimDecayMode.cs:1 | 6 | enum (3): DecaySlowly, DecayQuickly, BuffedUntilExpired |
| EnumLandClaimOwner | enum |  | EnumLandClaimOwner.cs:1 | 7 | enum (4): None, Self, Ally, Other |
| EnumMirrorAlong | enum |  | EnumMirrorAlong.cs:1 | 6 | enum (3): XAxis, YAxis, ZAxis |
| EnumRemoveEntityReason | enum |  | EnumRemoveEntityReason.cs:1 | 8 | enum (5): Undef, Unloaded, Killed, Despawned, Captured |
| EnumSelOpMode | enum |  | EnumSelOpMode.cs:1 | 8 | enum (5): None, Move, Scale, Mirror, Focus |
| EquipItems | class | MonoBehaviour | EquipItems.cs:3 | 37 |  |
| EquipRandomItem | class | MonoBehaviour | EquipRandomItem.cs:4 | 24 |  |
| ERoutineState | enum |  | ERoutineState.cs:1 | 9 | enum (6): NotStarted, Running, Succeeded, Failed, Cancelled, Suspended |
| eTPCameraCheckResult | enum |  | eTPCameraCheckResult.cs:1 | 6 | enum (3): Pass, AngleCheckFailed, LineOfSightCheckFailed |
| ExportMeshResult | enum |  | ExportMeshResult.cs:1 | 12 | enum (9): Failed, Missing, Success, SuccessNoLoad, PreviewSuccess, PreviewDelay… |
| FaceSpriteAtCamera | class | MonoBehaviour | FaceSpriteAtCamera.cs:4 | 43 |  |
| FirstPersonAnimator | class | BodyAnimator | FirstPersonAnimator.cs:3 | 16 | методы: SetDrunk |
| FlexibleCursor | class | CursorControllerAbs | FlexibleCursor.cs:6 | 392 | методы: UpdateMoveSpeed, GetScreenPosition, GetLocalScreenPosition, SetScreenPosition, SetScreenPosition |
| FloodFillEntityPathGenerator | class | RaycastEntityPathGenerator | FloodFillEntityPathGenerator.cs:7 | 155 |  |
| FPS | class |  | FPS.cs:3 | 38 | методы: Update |
| FrameRateLimiter | class | MonoBehaviour | FrameRateLimiter.cs:4 | 26 |  |
| FurCombPainter | class |  | FurCombPainter.cs:3 | 99 | методы: Paint |
| FurCombPainter.PaintMode | enum |  | FurCombPainter.cs:5 | 11 | enum (8): Albedo, Direction, Matting, DirectionAndMatting, Length, Roughness… |
| GenerateVoxelCubeSurface | class |  | GenerateVoxelCubeSurface.cs:3 | 165 | методы: GenerateCubeSurfacePositions |
| GridCompressedData | class |  | GridCompressedData.cs:3 | 203 | методы: SetValue, SetValue, SetSameValue, Fill, GetValue |
| HideIfAttribute | class | PropertyAttribute | HideIfAttribute.cs:4 | 13 |  |
| HitInfoDetails | struct |  | HitInfoDetails.cs:4 | 226 | методы: Clear, CopyFrom, Clone |
| HitInfoDetails.PropData | struct | IEquatable<PropData> | HitInfoDetails.cs:79 | 87 | методы: GetFrom, ToString, Clear, Equals, Equals |
| HitInfoDetails.VoxelData | struct | IEquatable<VoxelData> | HitInfoDetails.cs:6 | 72 | методы: Set, GetFrom, GetFrom, GetFrom, IsOnlyAir |
| HypeTrainProgressEvent | class |  | HypeTrainProgressEvent.cs:3 | 6 |  |
| IDataItemFormatter | interface |  | IDataItemFormatter.cs:1 | 4 | интерфейс: ToString |
| IDesignatedArea | interface |  | IDesignatedArea.cs:3 | 4 | интерфейс |
| IdPalette | class | ScriptableObject | IdPalette.cs:5 | 48 | методы: ResetStatic |
| IEncryptionModule | interface |  | IEncryptionModule.cs:3 | 6 | интерфейс: EncryptStream, DecryptStream |
| IFeaturePhysicalCapabilities | interface |  | IFeaturePhysicalCapabilities.cs:1 | 10 | интерфейс: IsMovementBlocked, IsMovementBlocked, IsSeeThrough, GetStepHeight |
| IFeatureTriggerCapability | interface |  | IFeatureTriggerCapability.cs:4 | 15 | интерфейс: OnBlockTriggered |
| IFeatureTriggerCapability.ETriggerRole | enum |  | IFeatureTriggerCapability.cs:6 | 8 | enum (4): None, TriggeredBy, Source, Both |
| IFocusCondition | interface |  | IFocusCondition.cs:1 | 4 | интерфейс: IsFocusDisabled |
| IFocusTarget | interface |  | IFocusTarget.cs:1 | 3 | интерфейс |
| IKController | class | MonoBehaviour | IKController.cs:6 | 188 | методы: Start, SetTargets, Cleanup, ModifyRig, OnAnimatorIK |
| IKController.Constraint | struct |  | IKController.cs:20 | 9 |  |
| IKController.Target | struct |  | IKController.cs:8 | 11 |  |
| InGameService | class |  | InGameService.cs:3 | 24 |  |
| InGameService.InGameServiceTypes | enum |  | InGameService.cs:5 | 4 | enum (1): VendingRent |
| IntVect | struct |  | IntVect.cs:1 | 46 | методы: Equals, GetHashCode |
| IRequirement | interface |  | IRequirement.cs:4 | 14 | интерфейс: IsValid, ParseXAttribute, GetInfoStrings, GetInfoString |
| JunkSledgeFireController | class | MiniTurretFireController | JunkSledgeFireController.cs:5 | 85 | методы: Update, Fire |
| JunkSledgeFireController.ArmStates | enum |  | JunkSledgeFireController.cs:7 | 6 | enum (3): Idle, Extending, Retracting |
| LayerComplexityInfo | struct |  | LayerComplexityInfo.cs:1 | 26 |  |
| LiveStats | class |  | LiveStats.cs:4 | 151 | методы: Copy, Reset, AddStats, OnUpdate, Read |
| LoadLevelOnClick | class | MonoBehaviour | LoadLevelOnClick.cs:4 | 14 |  |
| LongSetGroups | class |  | LongSetGroups.cs:3 | 186 | методы: MergeOrCreateGroup, RemoveGroupedKeys, TryGetGroup, Clear |
| LongSetGroups.Group | class |  | LongSetGroups.cs:5 | 82 | методы: AddSet, RemoveSet, Contains, MergeFrom |
| MiniTurretFireController | class | MonoBehaviour | MiniTurretFireController.cs:6 | 901 | методы: Init, GetRange, GetBurstRoundCount, Update, Fire |
| MiniTurretFireController.TurretEntitySorter | class | IComparer<Entity> | MiniTurretFireController.cs:16 | 37 | методы: Compare, DistanceSqr |
| MiniTurretFireController.TurretState | enum |  | MiniTurretFireController.cs:8 | 7 | enum (3): Asleep, Awake, Overheated |
| MinScript | class |  | MinScript.cs:8 | 378 | методы: ConvertFromUIText, ConvertToUIText, SetText, Reset, Restart |
| MinScript.CmdLine | struct |  | MinScript.cs:10 | 7 |  |
| ModelViewerCam | class | MonoBehaviour | ModelViewerCam.cs:4 | 173 |  |
| Morphable | class | MonoBehaviour | Morphable.cs:4 | 34 | методы: MorphHeadgear |
| MultiSourceAtlasManager | class | MonoBehaviour | MultiSourceAtlasManager.cs:5 | 83 | методы: GetAtlasForSprite, AddAtlas, CleanupAfterGame, Create |
| MultiSourceAtlasManager.BaseAtlas | class |  | MultiSourceAtlasManager.cs:7 | 9 |  |
| MuzzleFlash | class | MonoBehaviour | MuzzleFlash.cs:4 | 53 |  |
| NativeSafeHandle | struct | IDisposable | NativeSafeHandle.cs:5 | 18 | методы: Dispose |
| NewAvatarRootMotion | class | MonoBehaviour | NewAvatarRootMotion.cs:3 | 7 |  |
| ObjectDuplicateChecker | class |  | ObjectDuplicateChecker.cs:5 | 58 | методы: AddValue, GenerateReport |
| ObjectDuplicateChecker.ObjectInfo | class |  | ObjectDuplicateChecker.cs:7 | 9 |  |
| ObjectMessaging | class |  | ObjectMessaging.cs:6 | 207 | методы: CheckedSendMessage, CheckedSendMessage, SendMessage, SendMessage, GenerateMethodSignature |
| ObjectMessaging.CacheDisposition | enum |  | ObjectMessaging.cs:8 | 5 | enum (2): CacheTypeInfo, Uncached |
| ObjectMessaging.MethodSignature | class |  | ObjectMessaging.cs:14 | 25 | методы: GetHashCode |
| OnActivateItemGameObjectReference | class | MonoBehaviour | OnActivateItemGameObjectReference.cs:3 | 21 | методы: ActivateItem, IsActivated |
| OnAnimatorIKForwardCall | class | MonoBehaviour | OnAnimatorIKForwardCall.cs:3 | 12 | методы: OnAnimatorIK |
| OnCompanionGroupChanged | delegate |  | OnCompanionGroupChanged.cs:1 | 1 | delegate: public delegate void OnCompanionGroupChanged() |
| OnCountChangedEventArgs | class | EventArgs | OnCountChangedEventArgs.cs:3 | 5 |  |
| OnGameBlockRemoved | delegate |  | OnGameBlockRemoved.cs:1 | 1 | delegate: public delegate void OnGameBlockRemoved(Vector3i blockRemoved) |
| OnGameBlocksAdded | delegate |  | OnGameBlocksAdded.cs:3 | 1 | delegate: public delegate void OnGameBlocksAdded(string gameEventID, int blockGroupID, List<Vector3i |
| OnGameBlocksRemoved | delegate |  | OnGameBlocksRemoved.cs:1 | 1 | delegate: public delegate void OnGameBlocksRemoved(int blockGroupRemoved, bool isDespawn) |
| OnGameEntityAdded | delegate |  | OnGameEntityAdded.cs:1 | 1 | delegate: public delegate void OnGameEntityAdded(string gameEventID, int entityID, string tag) |
| OnGameEntityChanged | delegate |  | OnGameEntityChanged.cs:1 | 1 | delegate: public delegate void OnGameEntityChanged(int entityID) |
| OnGameEventAccessApproved | delegate |  | OnGameEventAccessApproved.cs:1 | 1 | delegate: public delegate void OnGameEventAccessApproved() |
| OnGameEventStatus | delegate |  | OnGameEventStatus.cs:1 | 1 | delegate: public delegate void OnGameEventStatus(string gameEventID, int targetEntityID, string extr |
| OnPostRenderDispatcher | class | MonoBehaviour | OnPostRenderDispatcher.cs:5 | 33 | методы: Add, Remove |
| OpenSimplex2 | class |  | OpenSimplex2.cs:3 | 605 | методы: Noise2, Noise2_ImproveX, Noise3_ImproveXY, Noise3_ImproveXZ, Noise3_Fallback |
| OpenSimplex2S | class |  | OpenSimplex2S.cs:3 | 1952 | методы: Noise2, Noise2_ImproveX, Noise3_ImproveXY, Noise3_ImproveXZ, Noise3_Fallback |
| OpenSimplex2S.LatticeVertex4D | class |  | OpenSimplex2S.cs:5 | 32 |  |
| Origin | class | MonoBehaviour | Origin.cs:7 | 344 | методы: Cleanup, Add, Remove, Reposition, UpdateLocalPlayer |
| Origin.TransformLevel | struct |  | Origin.cs:9 | 16 |  |
| OriginParticles | class | MonoBehaviour | OriginParticles.cs:3 | 12 | методы: OnEnable, OnDisable |
| PaletteEntry | class |  | PaletteEntry.cs:4 | 9 |  |
| ParentControllerState | class |  | ParentControllerState.cs:1 | 62 | методы: Hide, Restore |
| PlayIdleAnimations | class | MonoBehaviour | PlayIdleAnimations.cs:5 | 82 |  |
| PreserveCheckPatch | class |  | PreserveCheckPatch.cs:3 | 12 | методы: Enable, Disable |
| ProjectileMoveScript | class | MonoBehaviour | ProjectileMoveScript.cs:6 | 562 | методы: Fire, OnEntityUnloaded, OnUnloaded, OnDestroy, TryCollect |
| ProjectileMoveScript.State | enum |  | ProjectileMoveScript.cs:8 | 9 | enum (6): Idle, Active, Sticky, StickyDestroyed, Dead, Destroyed |
| PropChangeInfo | class |  | PropChangeInfo.cs:4 | 174 | методы: Read, Write, ToString |
| PropChangeInfo.Builder | class |  | PropChangeInfo.cs:17 | 71 | методы: Build, SetPropId, SetPosition, SetRotation, SetScale |
| PropChangeInfo.Flags | enum | byte | PropChangeInfo.cs:6 | 10 | enum (5): HasPropId, HasPosition, HasRotation, HasScale, HasBlockValue |
| PropEntityData | class |  | PropEntityData.cs:4 | 9 |  |
| PropRef | struct | IEquatable<PropRef> | PropRef.cs:3 | 65 | методы: Read, Write, ToString, Equals, Equals |
| PropReference | class | MonoBehaviour | PropReference.cs:3 | 44 | методы: ToString |
| PropValue | struct | IEquatable<PropValue> | PropValue.cs:5 | 111 | методы: Read, Write, ToString, Equals, Equals |
| QTDataElement | class |  | QTDataElement.cs:1 | 25 |  |
| RaidEvent | class |  | RaidEvent.cs:3 | 14 |  |
| RaycastEntityPathGenerator | class |  | RaycastEntityPathGenerator.cs:7 | 145 | методы: pathToArray, pathToList, CreatePath, Clear, IsConfinedSpace |
| RaycastPathManager | class |  | RaycastPathManager.cs:5 | 62 | методы: Init, Add, Remove, Update |
| SandboxPresetGroupData | struct | IEquatable<SandboxPresetGroupData> | SandboxPresetGroupData.cs:3 | 31 | методы: ToString, Equals, Equals, GetHashCode |
| SandboxPresetInfo | struct | IEquatable<SandboxPresetInfo> | SandboxPresetInfo.cs:4 | 46 | методы: ToString, Equals, Equals, GetHashCode |
| SBlockPosValue | struct |  | SBlockPosValue.cs:1 | 6 |  |
| ScoreConditions | enum |  | ScoreConditions.cs:3 | 5 | enum (1): MagnumKill |
| ScreenshotData | class | MonoBehaviour | ScreenshotData.cs:3 | 22 | методы: Start, Update, OnGUI |
| ScreenSpaceParticleAspectScaler | class | MonoBehaviour | ScreenSpaceParticleAspectScaler.cs:3 | 11 |  |
| ScriptBase | class | MonoBehaviour | ScriptBase.cs:4 | 88 |  |
| Serializable | interface |  | Serializable.cs:1 | 6 | интерфейс: Serialize |
| SimpleGraph | class |  | SimpleGraph.cs:3 | 77 | методы: Init, Cleanup, Update |
| SimpleMeshFile | class |  | SimpleMeshFile.cs:9 | 564 | методы: WriteGameObject, ReadGameObject, ReadGameObject, ReadGameObject, CreateUnityObjects |
| SimpleMeshFile.GameObjectLoadedCallback | delegate |  | SimpleMeshFile.cs:11 | 1 | delegate: public delegate void GameObjectLoadedCallback(GameObject _go, object _userCallbackData) |
| SimpleMeshFile.GameObjectMeshesReadCallback | delegate |  | SimpleMeshFile.cs:13 | 1 | delegate: public delegate void GameObjectMeshesReadCallback(SimpleMeshInfo _meshInfo, object _userCa |
| SimpleMeshFile.SimpleMeshDataArray | class | IDisposable | SimpleMeshFile.cs:15 | 197 | методы: Dispose, ApplyAndDisposeWritableMeshData, ReadFromReader, ToMeshes |
| SimpleMeshFile.SimpleMeshDataArray.SimpleMeshDataWrapper | struct |  | SimpleMeshFile.cs:18 | 22 |  |
| SimpleMeshInfo | class |  | SimpleMeshInfo.cs:4 | 21 |  |
| SimpleRPCType | enum | byte | SimpleRPCType.cs:1 | 5 | enum (2): OnActivateItem, OnResetItem |
| SkinnedMeshCombiner | class | MonoBehaviour | SkinnedMeshCombiner.cs:4 | 114 | методы: CombineMeshes |
| SoftCursor | class | CursorControllerAbs | SoftCursor.cs:8 | 793 | методы: UpdateMoveSpeed, GetScreenPosition, GetLocalScreenPosition, SetScreenPosition, SetScreenPosition |
| SpawnMethod | enum |  | SpawnMethod.cs:1 | 10 | enum (7): Invalid, NewRandomSpawn, NearDeath, OnBedRoll, NearBedroll, NearBackpack… |
| StateHistory | class | IEnumerable<T>, IEnumerable | StateHistory.cs:5 | 115 | методы: Add, Clear, GetEnumerator, ToString |
| TelnetConnection | class | ConsoleConnectionAbstract | TelnetConnection.cs:9 | 303 | методы: Close, SendLine, SendLines, SendLog, GetDescription |
| TemporaryObject | class | MonoBehaviour | TemporaryObject.cs:6 | 103 | методы: SetLife, Restart, LogTO |
| ThrownWeaponMoveScript | class | MonoBehaviour | ThrownWeaponMoveScript.cs:6 | 290 | методы: Fire, DropStuckProjectile, OnDestroy, TryCollect |
| TintableMaterialBaker | class |  | TintableMaterialBaker.cs:5 | 196 | методы: ProcessGameObject, Cleanup |
| TitleStorageOverridesManager | class |  | TitleStorageOverridesManager.cs:7 | 235 | методы: FetchFromSource, ClearOverrides |
| TitleStorageOverridesManager.TSOverrides | struct |  | TitleStorageOverridesManager.cs:9 | 14 |  |
| TokenManager | class |  | TokenManager.cs:5 | 239 | методы: TryClaimToken, ReleaseClaimToken, HasClaimToken, Init, Cleanup |
| TokenManager.EntityTokenState | class |  | TokenManager.cs:27 | 24 |  |
| TokenManager.TokenRequester | class |  | TokenManager.cs:7 | 10 |  |
| TokenManager.TokenState | struct |  | TokenManager.cs:18 | 8 |  |
| ToolbeltConfig | class |  | ToolbeltConfig.cs:1 | 33 |  |
| Transvoxel | class |  | Transvoxel.cs:3 | 1769 |  |
| Transvoxel.BuildTriangle | struct |  | Transvoxel.cs:34 | 12 |  |
| Transvoxel.BuildVertex | struct |  | Transvoxel.cs:5 | 28 |  |
| Transvoxel.InternalEdgeData | class |  | Transvoxel.cs:93 | 12 |  |
| Transvoxel.RegularCellData | class |  | Transvoxel.cs:47 | 22 | методы: GetVertexCount, GetTriangleCount |
| Transvoxel.RegularVertexData | class |  | Transvoxel.cs:106 | 288 |  |
| Transvoxel.RegularVertexData.Row | class |  | Transvoxel.cs:108 | 9 |  |
| Transvoxel.TransitionCellData | class |  | Transvoxel.cs:70 | 22 | методы: GetVertexCount, GetTriangleCount |
| Transvoxel.TransitionVertexData | class |  | Transvoxel.cs:395 | 755 |  |
| Transvoxel.TransitionVertexData.Row | class |  | Transvoxel.cs:397 | 12 |  |
| TripWireController | class | MonoBehaviour | TripWireController.cs:3 | 49 | методы: Init |
| TurretTracker | class |  | TurretTracker.cs:8 | 272 | методы: Init, AddTrackedTurret, RemoveTrackedTurret, TriggerSave, Update |
| Tutorial5 | class | MonoBehaviour | Tutorial5.cs:3 | 11 | методы: SetDurationToCurrentProgress |
| UVRectTiling | struct |  | UVRectTiling.cs:5 | 57 | методы: ToString, ToXML, FromXML |
| VideoData | class |  | VideoData.cs:3 | 15 |  |
| VideoManager | class |  | VideoManager.cs:3 | 38 | методы: Init, AddVideo, GetVideoData |
| VideoSubtitle | struct |  | VideoSubtitle.cs:1 | 8 |  |
| VolumeKey | struct | IEquatable<VolumeKey> | VolumeKey.cs:3 | 58 | методы: GetHashCode, Equals, Equals, ToString |
| WallVolume | class |  | WallVolume.cs:5 | 64 | методы: Create, AddToPrefabInstance, Read, Write |
| water_reflectionMirror | class | MonoBehaviour | water_reflectionMirror.cs:5 | 224 | методы: OnWillRenderObject |
| WaveCleanUp | class | MonoBehaviour | WaveCleanUp.cs:8 | 128 | методы: Create |
| WaveReader | class |  | WaveReader.cs:4 | 52 | методы: Read, Cleanup |
| WinFormConnection | class | Form, IConsoleConnection | WinFormConnection.cs:8 | 260 | методы: CloseTerminal, SendLine, SendLines, SendLog, EnableLogLevel |
| WinFormInstance | class | IConsoleServer | WinFormInstance.cs:7 | 77 | методы: Disconnect, SendLine, SendLog |
| WorkBatch | class |  | WorkBatch.cs:4 | 70 | методы: Count, Clear, DoWork, Add, Remove |
| XmlLoadException | class | Exception | XmlLoadException.cs:5 | 29 |  |
| XNames | class |  | XNames.cs:3 | 56 |  |
