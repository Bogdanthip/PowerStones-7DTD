# Домен ENTITIES: Сущности: Entity, EntityAlive, игроки, зомби, животные, транспорт, модели, анимации

Типов (с вложенными): 305; верхнего уровня: 197; файлов: 197; строк кода ≈ 66640.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **EntityAlive** (`EntityAlive.cs:13`, 7695 LOC) — Живая сущность: здоровье/статы, баффы, инвентарь, ИИ-цели, урон/смерть (DamageEntity, Kill, dropItemOnDeath → мешок с лутом), Progression, EffectManager-вызовы
- **EntityPlayerLocal** (`EntityPlayerLocal.cs:18`, 6223 LOC) — Локальный игрок (камера, ввод, HUD, интеракции); 6200 строк
- **EntityDrone** (`EntityDrone.cs:10`, 4790 LOC) — Дрон-компаньон (оружие, команды, хранилище)
- **EntityVehicle** (`EntityVehicle.cs:10`, 4152 LOC) — Транспорт (физика, колёса, водитель, хранилище)
- **Entity** (`Entity.cs:9`, 3803 LOC) — База всех сущностей (MonoBehaviour): позиция/вращение, DamageEntity, Kill, Read/Write, блокировки (OnLockRequest*), активация
- **EModelBase** (`EModelBase.cs:10`, 2182 LOC) — Модель сущности (меш, анимации, ragdoll, IK, позиции головы/груди)
- **EntityPlayer** (`EntityPlayer.cs:15`, 1894 LOC) — Игрок: party, gameStage, persistent data, инвентарь, respawn/teleport
- **AvatarController** (`AvatarController.cs:5`, 1646 LOC) — Контроллер анимаций (Animator) сущности; потомки Avatar*Controller для игроков/зомби/бандитов
- **MultiBlockManager** (`MultiBlockManager.cs:11`, 1467 LOC) — Много-блочные структуры/оверсайз-блоки/terrain-aligned
- **EntityClass** (`EntityClass.cs:6`, 1215 LOC) — Определение сущности (entityclasses.xml): Properties, Effects, Prop* ключи; статические реестры (GetEntityClass), LootDropPick
- **DecoManager** (`DecoManager.cs:7`, 1192 LOC) — Декорации мира (деревья, камни)
- **EntityTrader** (`EntityTrader.cs:7`, 900 LOC) — NPC-торговец (TraderInfo, квесты)
- **EntityItem** (`EntityItem.cs:8`, 744 LOC) — Выпавший предмет в мире (EntityItem), подбор OnCollectServer/Local
- **EntityFactory** (`EntityFactory.cs:6`, 488 LOC) — Создание сущностей по типу/классу (CreateEntity, Type.GetType(Class))
- **EntityStats** (`EntityStats.cs:5`, 215 LOC) — Статы сущности (health/stamina/food/water…), тики, Read/Write
- **EntityBackpack** (`EntityBackpack.cs:9`, 207 LOC) — Рюкзак игрока после смерти
- **EntityLootContainer** (`EntityLootContainer.cs:5`, 149 LOC) — Сущность-мешок с лутом (zpack): Read/Write, GetLootList, SetContent
- **DamageResponse** (`DamageResponse.cs:1`, 69 LOC) — Результат расчёта урона (структура)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AllyStore | class |  | AllyStore.cs:6 | 356 | методы: AllyUpdateRequest, ProcessAllyRequest, ApplyTransition, AllyUpdateResponse, IsAlly |
| AllyStore.AllyChangeEvent | delegate |  | AllyStore.cs:32 | 1 | delegate: public delegate void AllyChangeEvent(PlatformUserIdentifierAbs _source, PlatformUserIdenti |
| AllyStore.AllyEvent | enum | byte | AllyStore.cs:17 | 14 | enum (11): None, OutgoingSent, OutgoingCanceled, IncomingAccepted, IncomingDeclined, AllyRemoved… |
| AllyStore.AllyStatus | enum | byte | AllyStore.cs:9 | 7 | enum (4): NotAllied, Allies, OutgoingInvite, IncomingInvite |
| AnimationDelayData | class |  | AnimationDelayData.cs:3 | 34 | методы: InitStatic, Cleanup |
| AnimationDelayData.AnimationDelays | struct |  | AnimationDelayData.cs:6 | 14 |  |
| AnimationEventBridge | class | RootTransformRefEntity | AnimationEventBridge.cs:5 | 152 | методы: PlaySound, playSound, PlayWeaponSound, PlayLocalSound, PlayStepSound |
| AnimationGunjointOffsetData | class |  | AnimationGunjointOffsetData.cs:3 | 25 | методы: InitStatic, Cleanup |
| AnimationGunjointOffsetData.AnimationGunjointOffsets | struct |  | AnimationGunjointOffsetData.cs:5 | 6 |  |
| AnimationParameters | class | MonoBehaviour | AnimationParameters.cs:4 | 103 |  |
| AnimationRandomTransition | class | StateMachineBehaviour | AnimationRandomTransition.cs:3 | 15 | методы: OnStateExit |
| AnimationStateRagdoll | class | StateMachineBehaviour | AnimationStateRagdoll.cs:3 | 25 | методы: OnStateEnter, OnStateExit |
| AnimationStateRandomBlend | class | StateMachineBehaviour | AnimationStateRandomBlend.cs:3 | 18 | методы: OnStateEnter |
| AnimationTestSceneTools | class | MonoBehaviour | AnimationTestSceneTools.cs:4 | 256 |  |
| AnimationTPVHolsterUnholster | class | StateMachineBehaviour | AnimationTPVHolsterUnholster.cs:3 | 4 |  |
| Animator3PRangedReloadState | class | StateMachineBehaviour | Animator3PRangedReloadState.cs:5 | 85 | методы: OnStateEnter, OnStateExit, OnStateUpdate |
| AnimatorDoorState | class | StateMachineBehaviour | AnimatorDoorState.cs:6 | 242 | методы: OnStateEnter, OnStateUpdate, LogDoor |
| AnimatorDrawbridgeState | class | AnimatorDoorState | AnimatorDrawbridgeState.cs:4 | 47 |  |
| AnimatorMeleeAttackState | class | StateMachineBehaviour | AnimatorMeleeAttackState.cs:5 | 176 | методы: OnStateEnter, OnStateExit, OnStateUpdate |
| AnimatorRangedAttackState | class | StateMachineBehaviour | AnimatorRangedAttackState.cs:3 | 19 | методы: OnStateEnter, OnStateExit, OnStateUpdate |
| AnimatorRangedHoldState | class | StateMachineBehaviour | AnimatorRangedHoldState.cs:5 | 62 | методы: OnStateEnter, OnStateExit, OnStateUpdate |
| AnimatorRangedReloadState | class | StateMachineBehaviour | AnimatorRangedReloadState.cs:5 | 141 | методы: OnStateEnter, OnStateExit, OnStateUpdate |
| AnimatorRangedSpecialAttackState | class | StateMachineBehaviour | AnimatorRangedSpecialAttackState.cs:3 | 19 | методы: OnStateEnter, OnStateExit, OnStateUpdate |
| AnimatorSpeedSetter | class | StateMachineBehaviour | AnimatorSpeedSetter.cs:3 | 36 | методы: OnStateEnter, OnStateExit, OnStateUpdate, OnStateMove, OnStateIK |
| AnimatorStateHold | class | StateMachineBehaviour | AnimatorStateHold.cs:3 | 7 | методы: OnStateUpdate |
| AnimatorStateHolstering | class | StateMachineBehaviour | AnimatorStateHolstering.cs:3 | 19 | методы: OnStateEnter, OnStateExit |
| AnimatorStateRaycast | class | StateMachineBehaviour | AnimatorStateRaycast.cs:3 | 16 | методы: OnStateEnter |
| AnimatorStateRaycastOnExit | class | StateMachineBehaviour | AnimatorStateRaycastOnExit.cs:3 | 9 | методы: OnStateUpdate |
| AnimatorStateTPVHold | class | StateMachineBehaviour | AnimatorStateTPVHold.cs:3 | 3 |  |
| AnimatorStateTPVHolsterUnholster | class | StateMachineBehaviour | AnimatorStateTPVHolsterUnholster.cs:3 | 8 | методы: OnStateEnter |
| AnimatorStateUnholstering | class | StateMachineBehaviour | AnimatorStateUnholstering.cs:3 | 10 | методы: OnStateEnter, OnStateExit |
| AnimatorThrownWeaponHoldState | class | StateMachineBehaviour | AnimatorThrownWeaponHoldState.cs:3 | 19 | методы: OnStateEnter, OnStateMove, OnStateIK |
| AnimatorThrownWeaponHolsterState | class | StateMachineBehaviour | AnimatorThrownWeaponHolsterState.cs:3 | 19 | методы: OnStateEnter, OnStateMove, OnStateIK |
| AnimatorWeaponRangedReloadState | class | StateMachineBehaviour | AnimatorWeaponRangedReloadState.cs:5 | 54 | методы: OnStateEnter, OnStateUpdate, OnStateExit, OnStateMove, OnStateIK |
| AnimJumpMode | enum |  | AnimJumpMode.cs:1 | 5 | enum (2): Start, Land |
| AnimParamData | struct |  | AnimParamData.cs:3 | 91 | методы: CreateFromBinary, Write, ToString |
| AnimParamData.ValueTypes | enum | byte | AnimParamData.cs:5 | 8 | enum (5): Bool, Trigger, Float, Int, DataFloat |
| ApplyExplosionForce | class | MonoBehaviour | ApplyExplosionForce.cs:4 | 34 | методы: Explode |
| AttachedToEntitySlotExit | struct |  | AttachedToEntitySlotExit.cs:4 | 7 |  |
| AttachedToEntitySlotInfo | class |  | AttachedToEntitySlotInfo.cs:5 | 23 |  |
| AvatarAnimalController | class | AvatarController | AvatarAnimalController.cs:5 | 616 | методы: RemoveLimb, SwitchModelAndView, GetRightHandTransform, GetActionState, IsActionActive |
| AvatarBanditController | class | AvatarHumanController | AvatarBanditController.cs:8 | 1938 | методы: SwitchModelAndView, SetCrouching, CurrentCoverMode, CurrentCoverType, CurrentCoverEngageType |
| AvatarCharacterController | class | AvatarMultiBodyController | AvatarCharacterController.cs:5 | 289 | методы: SwitchModelAndView, GetAnimator, GetFirstPersonReloadStates, GetThirdPersonReloadStates, GetFirstPersonHitStates |
| AvatarCharacterController.AnimationStates | class |  | AvatarCharacterController.cs:7 | 18 |  |
| AvatarController | class | MonoBehaviour | AvatarController.cs:5 | 1646 | Контроллер анимаций (Animator) сущности; потомки Avatar*Controller для игроков/зомби/бандитов |
| AvatarController.ActionState | enum |  | AvatarController.cs:78 | 7 | enum (4): None, Start, Ready, Active |
| AvatarController.ChangedAnimationParameters | class |  | AvatarController.cs:12 | 65 | методы: Add, GetParameterLists |
| AvatarController.CoverEngageType | enum |  | AvatarController.cs:101 | 6 | enum (3): None, Peek, Lean |
| AvatarController.CoverMode | enum |  | AvatarController.cs:86 | 7 | enum (4): None, Stand, Crouch, Prone |
| AvatarController.CoverType | enum |  | AvatarController.cs:94 | 6 | enum (3): Left, Center, Right |
| AvatarController.DataTypes | enum |  | AvatarController.cs:7 | 4 | enum (1): HitDuration |
| AvatarControllerDummy | class | LegacyAvatarController | AvatarControllerDummy.cs:4 | 107 | методы: SwitchModelAndView, GetRightHandTransform, IsAnimationSpecialAttackPlaying, StartAnimationSpecialAttack, IsAnimationSpecialAttack2Playing |
| AvatarHumanController | class | AvatarController | AvatarHumanController.cs:5 | 199 | методы: SwitchModelAndView, SetVisible, GetActiveModelRoot, GetRightHandTransform, TriggerSleeperPose |
| AvatarLocalPlayerController | class | AvatarCharacterController | AvatarLocalPlayerController.cs:5 | 219 | методы: SwitchModelAndView, TPVResetAnimPose, SetInRightHand, GetActiveModelRoot |
| AvatarMultiBodyController | class | AvatarController | AvatarMultiBodyController.cs:5 | 746 | методы: PlayPlayerFPRevive, IsAnimationPlayerFPRevivePlaying, SwitchModelAndView, IsAnimationToDodge, IsAnimationAttackPlaying |
| AvatarNpcController | class | LegacyAvatarController | AvatarNpcController.cs:6 | 223 | методы: SwitchModelAndView, GetRightHandTransform, GetMeshTransform, IsAnimationHitRunning |
| AvatarRootMotion | class | MonoBehaviour | AvatarRootMotion.cs:4 | 25 | методы: Init |
| AvatarSDCSController | class | LegacyAvatarController | AvatarSDCSController.cs:6 | 286 | методы: SetInRightHand, SwitchModelAndView, GetRightHandTransform, GetMeshTransform, IsAnimationHitRunning |
| AvatarUMAController | class | LegacyAvatarController | AvatarUMAController.cs:6 | 275 | методы: SwitchModelAndView, GetRightHandTransform, GetMeshTransform, IsAnimationHitRunning |
| AvatarZombieController | class | AvatarHumanController | AvatarZombieController.cs:8 | 1767 | методы: SetInRightHand, ResetAnimations, SetMeleeAttackSpeed, GetActionState, IsActionActive |
| BodyDamage | struct |  | BodyDamage.cs:3 | 194 | методы: Read, Write |
| BodyPrimaryHit | enum |  | BodyPrimaryHit.cs:1 | 14 | enum (11): None, Torso, Head, LeftUpperArm, RightUpperArm, LeftUpperLeg… |
| BossGroup | class |  | BossGroup.cs:6 | 488 | методы: Update, IsPlayerWithinRange, IsPlayerWithinServerRange, RemoveMinion, AddNavObjects |
| BossGroup.BossGroupTypes | enum |  | BossGroup.cs:8 | 7 | enum (4): Standard, ImmortalBoss, ImmortalMinions, Specialized |
| ChannelPointsRedemptionEvent | class |  | ChannelPointsRedemptionEvent.cs:3 | 18 |  |
| DamageMultiplier | class |  | DamageMultiplier.cs:3 | 59 | методы: Get, Read, Write |
| DamageResponse | struct |  | DamageResponse.cs:1 | 69 | Результат расчёта урона (структура) |
| DamageSource | class |  | DamageSource.cs:3 | 373 | методы: AffectedByArmor, GetEntityDamageEquipmentSlot, GetEntityDamageEquipmentSlotGroup, GetEntityDamageBodyPart, TagToBodyPart |
| DamageSourceEntity | class | DamageSource | DamageSourceEntity.cs:3 | 43 | методы: getHitTransformPosition, getHitTransformName, getUVHit |
| DamageText | class | MonoBehaviour | DamageText.cs:5 | 80 | методы: Create |
| DecoChunk | class |  | DecoChunk.cs:7 | 330 | методы: Reset, RestoreGeneratedDecos, RestoreGeneratedDecos, MakeKey16, ToDecoChunkPos |
| DecoManager | class |  | DecoManager.cs:7 | 1192 | Декорации мира (деревья, камни) |
| DecoManager.SAddDecoInfo | struct |  | DecoManager.cs:9 | 11 |  |
| DecoObject | class | IEquatable<DecoObject> | DecoObject.cs:5 | 156 | методы: Init, GetModelName, CreateGameObject, CreateGameObjectCallback, Destroy |
| DecoOccupiedMap | class |  | DecoOccupiedMap.cs:5 | 185 | методы: Get, Get, Set, Set, CheckArea |
| DecoState | enum |  | DecoState.cs:1 | 6 | enum (3): GeneratedActive, GeneratedInactive, Dynamic |
| DecoSuppressArea | class | IDesignatedArea | DecoSuppressArea.cs:3 | 15 |  |
| DismemberedPart | class |  | DismemberedPart.cs:4 | 135 | методы: SetDetachedTransform, FadeDetached, Update, Hide, CleanupDetached |
| DismemberedPartData | class |  | DismemberedPartData.cs:3 | 76 | методы: SetRot, Log |
| DismembermentAccessoryMan | class | MonoBehaviour | DismembermentAccessoryMan.cs:4 | 169 | методы: HidePart |
| DismembermentManager | class |  | DismembermentManager.cs:4 | 912 | методы: GetAssetBundlePath, IsDefaultGib, GetShaderTexture, SetShaderTexture, Init |
| DismembermentManager.DamageKeys | class |  | DismembermentManager.cs:6 | 10 |  |
| DismembermentManager.DamageTags | enum |  | DismembermentManager.cs:17 | 7 | enum (4): none, blade, blunt, any |
| DismembermentManager.ParseKeys | class |  | DismembermentManager.cs:25 | 28 |  |
| DynamicObserver | class |  | DynamicObserver.cs:4 | 75 | методы: Start, ContainsPoint, HasFallingBlocks, Stop |
| eFlatAreaSizeFilter | enum |  | eFlatAreaSizeFilter.cs:1 | 7 | enum (4): All, Small, Large, Count |
| EModelBase | class | MonoBehaviour | EModelBase.cs:10 | 2182 | Модель сущности (меш, анимации, ragdoll, IK, позиции головы/груди) |
| EModelBase.ERagdollState | enum |  | EModelBase.cs:27 | 12 | enum (8): Off, On, BlendOutGround, BlendOutStand, Stand, StandCollide… |
| EModelBase.HeadStates | enum |  | EModelBase.cs:13 | 7 | enum (4): Standard, Growing, BigHead, Shrinking |
| EModelBase.RagdollMode | enum |  | EModelBase.cs:21 | 5 | enum (2): Default, FullForce |
| EModelBase.RagdollPose | struct |  | EModelBase.cs:40 | 10 |  |
| EModelCustom | class | EModelBase | EModelCustom.cs:3 | 4 |  |
| EModelDrone | class | EModelBase | EModelDrone.cs:4 | 35 | методы: Init |
| EModelInstanceAssets | class |  | EModelInstanceAssets.cs:3 | 123 | методы: Load, WaitForComplete, Release |
| EModelNpc | class | EModelBase | EModelNpc.cs:5 | 61 | методы: Init |
| EModelPlayer | class | EModelBase | EModelPlayer.cs:4 | 15 | методы: SetSkinTexture |
| EModelSDCS | class | EModelPlayer | EModelSDCS.cs:6 | 257 | методы: Awake, Init, UpdateEquipment, SwitchModelAndView, GenerateMeshes |
| EModelStandard | class | EModelBase | EModelStandard.cs:4 | 13 | методы: PostInit |
| EModelSupplyCrate | class | EModelBase | EModelSupplyCrate.cs:4 | 29 | методы: Init, SetSkinTexture |
| Entity | class | MonoBehaviour, ILockTarget | Entity.cs:9 | 3803 | База всех сущностей (MonoBehaviour): позиция/вращение, DamageEntity, Kill, Read/Write, блокировки (OnLockRequest*), активация |
| Entity.EnumPositionUpdateMovementType | enum |  | Entity.cs:23 | 6 | enum (3): Lerp, MoveTowards, Instant |
| Entity.MoveHitSurface | struct |  | Entity.cs:12 | 10 |  |
| Entity.StopAnimatorAudioType | enum |  | Entity.cs:30 | 5 | enum (2): StopOnReloadCancel, StopOnStopHolding |
| EntityActivationCommand | struct |  | EntityActivationCommand.cs:4 | 33 |  |
| EntityAlive | class | Entity | EntityAlive.cs:13 | 7695 | Живая сущность: здоровье/статы, баффы, инвентарь, ИИ-цели, урон/смерть (DamageEntity, Kill, dropItemOnDeath → мешок с лутом), Progression, EffectManager-вызовы |
| EntityAlive.CelebrateModes | enum |  | EntityAlive.cs:34 | 6 | enum (3): Disabled, Enabled, HeadshotOnly |
| EntityAlive.DestroyBlockBehavior | class |  | EntityAlive.cs:80 | 32 |  |
| EntityAlive.DestroyBlockBehavior.Op | enum |  | EntityAlive.cs:83 | 6 | enum (3): None, Ragdoll, Stumble |
| EntityAlive.EntityNetworkHoldingData | class |  | EntityAlive.cs:144 | 6 |  |
| EntityAlive.EntityNetworkStats | class |  | EntityAlive.cs:151 | 223 | методы: FillFromEntity, ToEntity, read, write, SetName |
| EntityAlive.EnumApproachState | enum |  | EntityAlive.cs:113 | 8 | enum (5): Ok, TooFarAway, BlockedByWorldMesh, BlockedByEntity, Unknown |
| EntityAlive.FallBehavior | class |  | EntityAlive.cs:41 | 38 |  |
| EntityAlive.FallBehavior.Op | enum |  | EntityAlive.cs:44 | 9 | enum (6): None, Land, LandLow, LandHard, Stumble, Ragdoll |
| EntityAlive.HeadShotOnlyModes | enum |  | EntityAlive.cs:27 | 6 | enum (3): None, HeadshotOnly, HeadshotFinisher |
| EntityAlive.ImpactData | struct |  | EntityAlive.cs:130 | 5 |  |
| EntityAlive.JumpState | enum |  | EntityAlive.cs:16 | 10 | enum (7): Off, Climb, Leap, Air, Land, SwimStart… |
| EntityAlive.NetworkStatChange | class |  | EntityAlive.cs:136 | 7 |  |
| EntityAlive.WeightBehavior | struct |  | EntityAlive.cs:122 | 7 |  |
| EntityAnimal | class | EntityAlive | EntityAnimal.cs:5 | 134 | сущность (база EntityAlive) |
| EntityAnimalRabbit | class | EntityAnimal | EntityAnimalRabbit.cs:4 | 25 | сущность (база EntityAnimal) |
| EntityAnimalSnake | class | EntityEnemyAnimal | EntityAnimalSnake.cs:4 | 10 | сущность (база EntityEnemyAnimal) |
| EntityAnimalStag | class | EntityAnimal | EntityAnimalStag.cs:4 | 15 | сущность (база EntityAnimal) |
| EntityAsyncManager | class |  | EntityAsyncManager.cs:5 | 178 | методы: StartCreateEntity, Update, IsEntityPending, EnsureEntity, CompletePendingCreateTasks |
| EntityAsyncManager.EntityCreateHandle | class |  | EntityAsyncManager.cs:7 | 66 | методы: TryComplete, WaitForComplete |
| EntityBackpack | class | EntityContainerAbs | EntityBackpack.cs:9 | 207 | Рюкзак игрока после смерти |
| EntityBandit | class | EntityHuman | EntityBandit.cs:4 | 113 | сущность (база EntityHuman) |
| EntityBandit.InvSlots | enum |  | EntityBandit.cs:7 | 8 | enum (4): Melee, Ranged, Thrown, Heal |
| EntityBedrollPositionList | class |  | EntityBedrollPositionList.cs:1 | 50 | методы: GetPos, Set, Clear |
| EntityBicycle | class | EntityDriveable | EntityBicycle.cs:3 | 4 | сущность (база EntityDriveable) |
| EntityCar | class | EntityAlive | EntityCar.cs:5 | 278 | сущность (база EntityAlive) |
| EntityClass | class |  | EntityClass.cs:6 | 1215 | Определение сущности (entityclasses.xml): Properties, Effects, Prop* ключи; статические реестры (GetEntityClass), LootDropPick |
| EntityClass.CensorModeType | enum |  | EntityClass.cs:9 | 7 | enum (4): None, ZPrefab, Dismemberment, ZPrefabAndDismemberment |
| EntityClass.EntityTierTypes | enum |  | EntityClass.cs:38 | 9 | enum (6): Normal, Strong, Special, Feral, Radiated, Elite |
| EntityClass.LootDrop | struct |  | EntityClass.cs:24 | 6 |  |
| EntityClass.ParticleData | struct |  | EntityClass.cs:31 | 6 |  |
| EntityClass.UserSpawnType | enum |  | EntityClass.cs:17 | 6 | enum (3): None, Console, Menu |
| EntityCollisionRules | class | MonoBehaviour | EntityCollisionRules.cs:3 | 8 | сущность (база MonoBehaviour) |
| EntityContainerAbs | class | EntityItem | EntityContainerAbs.cs:6 | 127 | сущность (база EntityItem) |
| EntityCreationData | class |  | EntityCreationData.cs:7 | 704 | методы: ApplyToEntity, Clone, read, write, readXml |
| EntityDriveable | class | EntityVehicle | EntityDriveable.cs:3 | 12 | сущность (база EntityVehicle) |
| EntityDrone | class | EntityNPC, ILockable | EntityDrone.cs:10 | 4790 | Дрон-компаньон (оружие, команды, хранилище) |
| EntityDrone.AllyHealMode | enum |  | EntityDrone.cs:94 | 5 | enum (2): DoNotHeal, HealAllies |
| EntityDrone.AttackMode | enum |  | EntityDrone.cs:88 | 5 | enum (2): Passive, Aggressive |
| EntityDrone.DroneSensors | class |  | EntityDrone.cs:257 | 144 | методы: Init, Update, IsEnemyInRange, GetNearestEnemyInRange, GetNearestEnemyInRange |
| EntityDrone.EntitySteering | class | SteeringMan | EntityDrone.cs:528 | 174 | сущность (база SteeringMan) |
| EntityDrone.LoggingTypes | enum |  | EntityDrone.cs:73 | 8 | enum (4): Any, Init, Animation, Shutdown |
| EntityDrone.ModKeys | class |  | EntityDrone.cs:40 | 19 |  |
| EntityDrone.NetPackageDroneDataSync | class | NetPackage | EntityDrone.cs:167 | 89 | сетевой пакет DroneDataSync |
| EntityDrone.Orders | enum |  | EntityDrone.cs:82 | 5 | enum (2): Follow, Stay |
| EntityDrone.PathTracker | class |  | EntityDrone.cs:100 | 66 | методы: IsStuck |
| EntityDrone.SoundKeys | class |  | EntityDrone.cs:13 | 26 |  |
| EntityDrone.State | enum |  | EntityDrone.cs:60 | 12 | enum (9): Idle, Sentry, Follow, Heal, Attack, Shutdown… |
| EntityDrone.SteeringMan | class |  | EntityDrone.cs:402 | 125 | методы: Seek, Seek2D, Flee, Flee2D, GetDir |
| EntityEnemy | class | EntityAlive | EntityEnemy.cs:3 | 85 | сущность (база EntityAlive) |
| EntityEnemyAnimal | class | EntityEnemy | EntityEnemyAnimal.cs:5 | 65 | сущность (база EntityEnemy) |
| EntityFactory | class |  | EntityFactory.cs:6 | 488 | Создание сущностей по типу/классу (CreateEntity, Type.GetType(Class)) |
| EntityFactory.CreateEntityOperation | class |  | EntityFactory.cs:9 | 277 | методы: Start, WaitForLoadingComplete, CompleteEntity |
| EntityFallingBlock | class | Entity | EntityFallingBlock.cs:7 | 501 | сущность (база Entity) |
| EntityFallingBlocks | class | Entity | EntityFallingBlocks.cs:7 | 493 | сущность (база Entity) |
| EntityFallingTree | class | Entity | EntityFallingTree.cs:9 | 465 | сущность (база Entity) |
| EntityFallingTree.NetPackageTreeFade | class | NetPackage | EntityFallingTree.cs:12 | 37 | сетевой пакет TreeFade |
| EntityFlags | enum | uint | EntityFlags.cs:3 | 14 | enum (10): None, Player, Zombie, Animal, Bandit, Edible… |
| EntityFlying | class | EntityEnemy | EntityFlying.cs:4 | 46 | сущность (база EntityEnemy) |
| EntityGroups | class |  | EntityGroups.cs:3 | 148 | методы: GetRandomEntityFromGroupMaxTier, GetRandomFromGroup, IsEnemyGroup, Normalize, Cleanup |
| EntityGroupSpawnState | class |  | EntityGroupSpawnState.cs:3 | 53 | методы: GetRandomFromGroup, DidSpawn |
| EntityGroupSpawnState.State | struct |  | EntityGroupSpawnState.cs:5 | 9 |  |
| EntityHomerunGoal | class | Entity | EntityHomerunGoal.cs:7 | 125 | сущность (база Entity) |
| EntityHomerunGoal.Direction | enum |  | EntityHomerunGoal.cs:10 | 9 | enum (6): YPositive, XPositive, XNegative, ZPositive, ZNegative, Max |
| EntityHuman | class | EntityEnemy | EntityHuman.cs:6 | 607 | сущность (база EntityEnemy) |
| EntityInstanceAssets | class |  | EntityInstanceAssets.cs:3 | 62 | методы: Load, OnPrefabLoaded, WaitForComplete, Release |
| EntityItem | class | Entity | EntityItem.cs:8 | 744 | Выпавший предмет в мире (EntityItem), подбор OnCollectServer/Local |
| EntityLookHelper | class |  | EntityLookHelper.cs:1 | 22 | методы: onUpdateLook |
| EntityLootContainer | class | EntityContainerAbs | EntityLootContainer.cs:5 | 149 | Сущность-мешок с лутом (zpack): Read/Write, GetLootList, SetContent |
| EntityMeshCache | class | MonoBehaviour | EntityMeshCache.cs:4 | 44 | сущность (база MonoBehaviour) |
| EntityMinEvents | class |  | EntityMinEvents.cs:1 | 3 |  |
| EntityMinibike | class | EntityDriveable | EntityMinibike.cs:3 | 4 | сущность (база EntityDriveable) |
| EntityMotorcycle | class | EntityDriveable | EntityMotorcycle.cs:3 | 4 | сущность (база EntityDriveable) |
| EntityMoveHelper | class |  | EntityMoveHelper.cs:6 | 1660 | методы: SetMoveTo, SetMoveTo, SetMoveTo, Stop, SetFocusPos |
| EntityMoveHelper.DestroyData | struct |  | EntityMoveHelper.cs:8 | 11 |  |
| EntityNewStyleAvatar | class | Entity | EntityNewStyleAvatar.cs:6 | 105 | сущность (база Entity) |
| EntityNewStyleAvatar.BodySlot | class |  | EntityNewStyleAvatar.cs:26 | 9 |  |
| EntityNewStyleAvatar.StringTags | class |  | EntityNewStyleAvatar.cs:9 | 16 | методы: AddTag, HasTag |
| EntityNPC | class | EntityAlive | EntityNPC.cs:3 | 106 | сущность (база EntityAlive) |
| EntityPlayer | class | EntityAlive | EntityPlayer.cs:15 | 1894 | Игрок: party, gameStage, persistent data, инвентарь, respawn/teleport |
| EntityPlayer.OnPlayerTeleportDelegate | delegate |  | EntityPlayer.cs:18 | 1 | delegate: public delegate void OnPlayerTeleportDelegate() |
| EntityPlayer.TwitchActionsStates | enum |  | EntityPlayer.cs:20 | 7 | enum (4): Disabled, Enabled, TempDisabled, TempDisabledEnding |
| EntityPlayerLocal | class | EntityPlayer, IGamePrefsChangedListener | EntityPlayerLocal.cs:18 | 6223 | Локальный игрок (камера, ввод, HUD, интеракции); 6200 строк |
| EntityPlayerLocal.AutoMove | class |  | EntityPlayerLocal.cs:79 | 181 | методы: StartLine, StartOrbit, StartRelative, SetLookAt, Update |
| EntityPlayerLocal.AutoMove.Mode | enum |  | EntityPlayerLocal.cs:81 | 8 | enum (4): Off, Line, Orbit, Relative |
| EntityPlayerLocal.DegradeOnDeathTypes | enum |  | EntityPlayerLocal.cs:21 | 7 | enum (4): None, Durability, MaxDurability, Both |
| EntityPlayerLocal.DropOption | enum |  | EntityPlayerLocal.cs:68 | 10 | enum (7): None, All, Toolbelt, Backpack, Equipment, ToolbeltBackpack… |
| EntityPlayerLocal.HolsterState | enum |  | EntityPlayerLocal.cs:29 | 7 | enum (3): Holstered, Unholstered, Undefined |
| EntityPlayerLocal.LocationSlotInfo | struct |  | EntityPlayerLocal.cs:53 | 14 |  |
| EntityPlayerLocal.LocationSlotInfo.LocationTypes | enum |  | EntityPlayerLocal.cs:56 | 6 | enum (3): Backpack, Toolbelt, Equipment |
| EntityPlayerLocal.MoveState | enum |  | EntityPlayerLocal.cs:37 | 15 | enum (11): None, Off, Attached, Idle, Walk, Run… |
| EntityPlayerLocal.SpawnRequest | class |  | EntityPlayerLocal.cs:261 | 13 |  |
| EntitySeeCache | class |  | EntitySeeCache.cs:4 | 83 | методы: CanSee, GetLastTimePlayerSeen, SetLastTimePlayerSeen, SetCanSee, Clear |
| EntitySpawner | class |  | EntitySpawner.cs:5 | 375 | методы: ModifySpawnCountByGameDifficulty, GetEntityIdsSpaned, Write, Read, Spawn |
| EntitySpawner.ES_CheckSpawnPrecondition | delegate |  | EntitySpawner.cs:7 | 1 | delegate: public delegate bool ES_CheckSpawnPrecondition(EntitySpawner _es, out EntityPlayer _outPla |
| EntitySpawner.ES_GetSpawnPosition | delegate |  | EntitySpawner.cs:9 | 1 | delegate: public delegate bool ES_GetSpawnPosition(EntitySpawner _es, EntityPlayer _inPlayerToAttack |
| EntitySpawner.ES_ModifySpawnCount | delegate |  | EntitySpawner.cs:11 | 1 | delegate: public delegate int ES_ModifySpawnCount(EntitySpawner _es, int spawnCount) |
| EntitySpawnerClass | class |  | EntitySpawnerClass.cs:4 | 171 | методы: Init, Cleanup |
| EntitySpawnerClassForDay | class |  | EntitySpawnerClassForDay.cs:3 | 65 | методы: AddForDay, Day, Count |
| EntityStats | class |  | EntityStats.cs:5 | 215 | Статы сущности (health/stamina/food/water…), тики, Read/Write |
| EntitySupplyCrate | class | EntityAlive | EntitySupplyCrate.cs:6 | 368 | сущность (база EntityAlive) |
| EntitySupplyPlane | class | Entity | EntitySupplyPlane.cs:6 | 103 | сущность (база Entity) |
| EntitySurvivor | class | EntityNPC | EntitySurvivor.cs:3 | 8 | сущность (база EntityNPC) |
| EntitySwarm | class | EntityVulture | EntitySwarm.cs:5 | 35 | сущность (база EntityVulture) |
| EntityTrader | class | EntityNPC, ITrader | EntityTrader.cs:7 | 900 | NPC-торговец (TraderInfo, квесты) |
| EntityTrader.AnimReaction | enum |  | EntityTrader.cs:10 | 6 | enum (3): Happy, Neutral, Angry |
| EntityTrader.LockChannel | enum |  | EntityTrader.cs:17 | 6 | enum (2): Interaction, Trade |
| EntityTrader.TraderWindowState | enum |  | EntityTrader.cs:24 | 7 | enum (4): Dialog, Trade, QuestComplete, Close |
| EntityTurret | class | EntityAlive | EntityTurret.cs:6 | 544 | сущность (база EntityAlive) |
| EntityType | enum |  | EntityType.cs:1 | 8 | enum (5): Unknown, Player, Zombie, Animal, Bandit |
| EntityUINotification | interface |  | EntityUINotification.cs:3 | 16 | интерфейс: GetColor |
| EntityVBlimp | class | EntityDriveable | EntityVBlimp.cs:4 | 47 | сущность (база EntityDriveable) |
| EntityVehicle | class | EntityAlive, ILockable | EntityVehicle.cs:10 | 4152 | Транспорт (физика, колёса, водитель, хранилище) |
| EntityVehicle.DelayedAttach | struct |  | EntityVehicle.cs:164 | 6 |  |
| EntityVehicle.Force | class |  | EntityVehicle.cs:40 | 35 |  |
| EntityVehicle.Force.Trigger | enum |  | EntityVehicle.cs:43 | 17 | enum (14): Off, On, InputForward, InputStrafe, InputUp, InputDown… |
| EntityVehicle.Force.Type | enum |  | EntityVehicle.cs:61 | 5 | enum (2): Relative, RelativeTorque |
| EntityVehicle.LockChannel | enum |  | EntityVehicle.cs:171 | 6 | enum (2): Interaction, Collect |
| EntityVehicle.Motor | class |  | EntityVehicle.cs:76 | 45 |  |
| EntityVehicle.Motor.Trigger | enum |  | EntityVehicle.cs:79 | 10 | enum (7): Off, On, InputForward, InputStrafe, InputUp, InputDown… |
| EntityVehicle.Motor.Type | enum |  | EntityVehicle.cs:90 | 6 | enum (3): Spin, Relative, RelativeTorque |
| EntityVehicle.RemoteData | struct |  | EntityVehicle.cs:13 | 26 |  |
| EntityVehicle.RemoteData.Part | struct |  | EntityVehicle.cs:16 | 6 |  |
| EntityVehicle.Wheel | class |  | EntityVehicle.cs:122 | 41 |  |
| EntityVGyroCopter | class | EntityDriveable | EntityVGyroCopter.cs:3 | 9 | сущность (база EntityDriveable) |
| EntityVHelicopter | class | EntityDriveable | EntityVHelicopter.cs:5 | 103 | сущность (база EntityDriveable) |
| EntityVJeep | class | EntityDriveable | EntityVJeep.cs:3 | 10 | сущность (база EntityDriveable) |
| EntityVulture | class | EntityFlying | EntityVulture.cs:6 | 881 | сущность (база EntityFlying) |
| EntityVulture.State | enum |  | EntityVulture.cs:9 | 11 | enum (7): Attack, AttackReposition, AttackStop, Home, Stun, WanderStart… |
| EntityZombie | class | EntityHuman | EntityZombie.cs:3 | 14 | сущность (база EntityHuman) |
| EntityZombieCop | class | EntityZombie | EntityZombieCop.cs:5 | 201 | сущность (база EntityZombie) |
| EntityZombieDog | class | EntityEnemyAnimal | EntityZombieDog.cs:4 | 49 | сущность (база EntityEnemyAnimal) |
| EnumBodyPartHit | enum |  | EnumBodyPartHit.cs:3 | 23 | enum (19): None, Torso, Head, LeftUpperArm, RightUpperArm, LeftUpperLeg… |
| EnumDamageSource | enum |  | EnumDamageSource.cs:1 | 5 | enum (2): External, Internal |
| EnumDamageTypes | enum |  | EnumDamageTypes.cs:1 | 34 | enum (31): None, Piercing, Slashing, Bashing, Crushing, Corrosive… |
| EnumDecoAllowed | enum | byte | EnumDecoAllowed.cs:3 | 11 | enum (7): Everything, SlopeLo, SlopeHi, SizeLo, SizeHi, StreetOnly… |
| EnumDecoAllowedSize | enum | byte | EnumDecoAllowedSize.cs:1 | 6 | enum (3): Any, OnlySmall, None |
| EnumDecoAllowedSlope | enum | byte | EnumDecoAllowedSlope.cs:1 | 7 | enum (4): Flat, Sloped, Steep, Unused |
| EnumDecoOccupied | enum | byte | EnumDecoOccupied.cs:1 | 12 | enum (9): Free, SmallSlope, Stop_BigDeco, Perimeter, Stop_AnyDeco, Deco… |
| EnumEntityModelView | enum |  | EnumEntityModelView.cs:3 | 6 | enum (2): FirstPerson, ThirdPerson |
| EnumEntityStunType | enum |  | EnumEntityStunType.cs:3 | 11 | enum (7): None, Kneel, Prone, Getup, Stumble, StumbleBreakThrough… |
| EnumEntityUINotificationDisplayMode | enum |  | EnumEntityUINotificationDisplayMode.cs:1 | 6 | enum (3): IconOnly, IconPlusCurrentValue, IconPlusDetail |
| EnumEntityUINotificationSubject | enum |  | EnumEntityUINotificationSubject.cs:1 | 7 | enum (4): Buff, Food, Water, CoreTemp |
| EnumSelectionBoxAvailabilities | enum |  | EnumSelectionBoxAvailabilities.cs:1 | 6 | enum (3): CanShowProperties, CanResize, CanMirror |
| eWayPointListType | enum |  | eWayPointListType.cs:1 | 5 | enum (2): Vehicle, Drone |
| ExplosionDamageArea | class | MonoBehaviour | ExplosionDamageArea.cs:4 | 53 |  |
| ExplosionData | struct |  | ExplosionData.cs:4 | 209 | методы: ToByteArray, Read, Write |
| FactionManager | class |  | FactionManager.cs:5 | 253 | методы: PrintData, Init, Update, GetRelationshipTier, CreateFaction |
| FactionManager.Relationship | enum |  | FactionManager.cs:7 | 9 | enum (6): Hate, Dislike, Neutral, Like, Love, Leader |
| FlatArea | class |  | FlatArea.cs:4 | 140 | методы: IsValid, IsInArea, GetPositions, GetRandomPosition, Equals |
| FlatAreaManager | class |  | FlatAreaManager.cs:5 | 186 | методы: DefineFlatAreas, IsPositionValid, Cleanup, GetAreasWithinRange, GetAreasWithinRange |
| GameObjectAnimalAnimation | class | AvatarController | GameObjectAnimalAnimation.cs:5 | 337 | методы: SetAlwaysWalk, IsAnimationAttackPlaying, StartAnimationAttack, StartAnimationHit, StartAnimationJumping |
| GameObjectAnimalAnimation.State | enum |  | GameObjectAnimalAnimation.cs:8 | 12 | enum (8): None, Attack, Idle, Jump, Pain, Run… |
| HazardDamageController | class | MonoBehaviour | HazardDamageController.cs:5 | 116 |  |
| IDynamicDecorator | interface |  | IDynamicDecorator.cs:1 | 6 | интерфейс: DecorateChunk, Cleanup |
| IEntityBuffsChanged | interface |  | IEntityBuffsChanged.cs:1 | 6 | интерфейс: EntityBuffAdded, EntityBuffRemoved |
| IEntityUINotificationChanged | interface |  | IEntityUINotificationChanged.cs:1 | 6 | интерфейс: EntityUINotificationAdded, EntityUINotificationRemoved |
| ILockable | interface |  | ILockable.cs:3 | 31 | интерфейс: IsLocked, SetLocked, GetOwner, SetOwner |
| ILockTarget | interface | IHasWorldAddress | ILockTarget.cs:1 | 29 | интерфейс: IsSharedLock, OnLockRequestLocal, OnLockRequestServer, OnLockResponseServer |
| InvAttachmentPoint | class | MonoBehaviour | InvAttachmentPoint.cs:4 | 36 | методы: Attach |
| ISelectionBoxCallback | interface |  | ISelectionBoxCallback.cs:3 | 20 | интерфейс: OnSelectionBoxActivated, OnSelectionBoxMoved, OnSelectionBoxSized, OnSelectionBoxMirrored |
| LegacyAvatarController | class | AvatarController | LegacyAvatarController.cs:5 | 788 | методы: GetActiveModelRoot, SetInRightHand, GetRightHandTransform, IsAnimationAttackPlaying, StartAnimationAttack |
| MovableSharedChunkObserver | class | IDisposable | MovableSharedChunkObserver.cs:4 | 41 | методы: SetPosition, Dispose |
| MultiBlockManager | class |  | MultiBlockManager.cs:11 | 1467 | Много-блочные структуры/оверсайз-блоки/terrain-aligned |
| MultiBlockManager.FeatureFlags | enum |  | MultiBlockManager.cs:330 | 11 | enum (7): None, POIMBTracking, Serialization, CrossChunkMBTracking, OversizedStability, TerrainAlignment… |
| MultiBlockManager.FeatureRequirement | enum |  | MultiBlockManager.cs:342 | 7 | enum (3): AllEnabled, OneOrMoreEnabled, AllDisabled |
| MultiBlockManager.Mode | enum |  | MultiBlockManager.cs:320 | 9 | enum (6): Disabled, Normal, WorldEditor, PrefabPlaytest, PrefabEditor, Client |
| MultiBlockManager.TrackedBlockData | struct |  | MultiBlockManager.cs:24 | 8 |  |
| MultiBlockManager.TrackedDataMap | class |  | MultiBlockManager.cs:33 | 286 | методы: ContainsKey, TryGetValue, Clear, AddOrMergeTrackedData, RemoveTrackedData |
| MultiBlockManager.TrackedDataMap.SubsetAccessor | struct | IEnumerator<KeyValuePair<Vector3i, TrackedBlockData>>, IEnum | MultiBlockManager.cs:36 | 81 | методы: MoveNext, Reset, Dispose, ContainsKey, TryGetValue |
| MultiBlockManager.TrackingTypeFlags | enum | byte | MultiBlockManager.cs:13 | 10 | enum (6): None, PoiMultiBlock, CrossChunkMultiBlock, OversizedBlock, TerrainAlignedBlock, All |
| NPCInfo | class |  | NPCInfo.cs:4 | 53 | методы: InitStatic, Init, Cleanup |
| NPCInfo.StanceTypes | enum |  | NPCInfo.cs:6 | 7 | enum (4): None, Like, Neutral, Dislike |
| NPCQuestData | class |  | NPCQuestData.cs:3 | 30 |  |
| NPCQuestData.PlayerQuestData | class |  | NPCQuestData.cs:5 | 25 |  |
| ObserverRequest | enum |  | ObserverRequest.cs:1 | 6 | enum (3): None, Start, Stop |
| OwnedEntityData | class |  | OwnedEntityData.cs:4 | 76 | методы: SetLastKnownPosition, ClearLastKnownPostition, Read, Write, ToString |
| PackageDestinationAttachedToEntity | class | IPackageDestinationFilter | PackageDestinationAttachedToEntity.cs:1 | 7 | методы: Exclude |
| PoiMapBlock | class |  | PoiMapBlock.cs:1 | 15 |  |
| PoiMapDecal | class |  | PoiMapDecal.cs:1 | 15 |  |
| PoiMapElement | class |  | PoiMapElement.cs:3 | 63 | методы: GetDecal, GetRandomDecal, GetRandomBlockOnTop |
| RagdollWhenHit | class | RootTransformRefEntity | RagdollWhenHit.cs:4 | 103 |  |
| SelectionBox | class | MonoBehaviour | SelectionBox.cs:5 | 897 | методы: SetOwner, SetAllFacesColor, ResetAllFacesColor, SetFaceColor, SetCaption |
| SelectionBox.SizeTextMeshDefinition | class |  | SelectionBox.cs:7 | 19 |  |
| SelectionBoxManager | class | MonoBehaviour | SelectionBoxManager.cs:6 | 708 | методы: SetupCategories, GetCategory, TryGetSelectionBox, CreateCategory, SetActive |
| SEntityClassAndProb | struct |  | SEntityClassAndProb.cs:1 | 8 |  |
| SleeperEventData | class |  | SleeperEventData.cs:5 | 124 | методы: SetupData, Update |
| SleeperPreview | class | MonoBehaviour | SleeperPreview.cs:4 | 22 | методы: SetPose, SetRotation |
| SpawnManagerAbstract | class |  | SpawnManagerAbstract.cs:1 | 12 | методы: Update |
| SpawnManagerBiomes | class | SpawnManagerAbstract | SpawnManagerBiomes.cs:4 | 252 | методы: Cleanup, Update |
| SpawnManagerDynamic | class | SpawnManagerAbstract | SpawnManagerDynamic.cs:5 | 67 | методы: Write, Read, Update |
| SpawnPoint | class |  | SpawnPoint.cs:3 | 55 | методы: Read, Read, Write, GetHashCode |
| SpawnPointList | class | List<SpawnPoint> | SpawnPointList.cs:4 | 99 | методы: Find, GetRandomSpawnPosition, Read, Read, Write |
| SpawnPointManager | class | ISelectionBoxCallback | SpawnPointManager.cs:7 | 135 | методы: Cleanup, OnSelectionBoxActivated, OnSelectionBoxMoved, OnSelectionBoxSized, OnSelectionBoxMirrored |
| SSpawnedEntity | struct |  | SSpawnedEntity.cs:3 | 10 |  |
| ToggleCapsLock | class | MonoBehaviour | ToggleCapsLock.cs:3 | 7 | методы: GetScrollLock |
| Trajectory | class |  | Trajectory.cs:4 | 75 | методы: Calculate, SuggestVelocity_CustomArc |
| Trajectory.AimTrajectory | struct |  | Trajectory.cs:6 | 10 |  |
| TrajectorySimulation | class |  | TrajectorySimulation.cs:5 | 280 | методы: TryGetSolution, IsValid, Cleanup, Queue, UpdateSimulationQueue |
| TrajectorySimulation.ProjectileInfo | struct |  | TrajectorySimulation.cs:17 | 10 |  |
| TrajectorySimulation.State | enum |  | TrajectorySimulation.cs:7 | 9 | enum (6): Init, Invalid, ReadyToSimulate, Simulating, DoneWithSolution, DoneWithoutSolution |
