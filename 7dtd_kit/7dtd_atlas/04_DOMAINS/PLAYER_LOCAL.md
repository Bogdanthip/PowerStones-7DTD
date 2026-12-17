# Домен PLAYER_LOCAL: Локальный игрок, камера, управление, vp_ (UFPS)

Типов (с вложенными): 290; верхнего уровня: 207; файлов: 185; строк кода ≈ 42428.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **PlayerMoveController** (`PlayerMoveController.cs:10`, 2819 LOC) — Контроллер ввода/движения локального игрока
- **PlayerDataFile** (`PlayerDataFile.cs:7`, 884 LOC) — Сохранение/загрузка данных игрока (ToPlayer/FromPlayer, Load/Save, сетевые Read/Write)
- **PlayerStealth** (`PlayerStealth.cs:6`, 781 LOC) — Подсистема скрытности игрока (шум, запах, видимость)
- **PersistentPlayerList** (`PersistentPlayerList.cs:7`, 482 LOC) — Постоянные данные игроков (land claim, события, имена)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| Archetype | class |  | Archetype.cs:4 | 130 | методы: InitializeStatics, SetArchetype, GetArchetype, AddEquipmentSlot, Clone |
| ArchetypePreviewIKController | class | MonoBehaviour | ArchetypePreviewIKController.cs:4 | 58 |  |
| BodyAnimator | class |  | BodyAnimator.cs:3 | 203 | методы: StartDeathAnimation, SetDrunk, Update, LateUpdate |
| BodyAnimator.BodyParts | class |  | BodyAnimator.cs:12 | 12 |  |
| BodyAnimator.EnumState | enum |  | BodyAnimator.cs:5 | 6 | enum (3): Visible, OnlyColliders, Disabled |
| CameraControl | class | MonoBehaviour | CameraControl.cs:5 | 97 |  |
| CameraMatrixOverride | class | MonoBehaviour | CameraMatrixOverride.cs:6 | 275 |  |
| CameraMatrixOverride.AdvancedSettings | class |  | CameraMatrixOverride.cs:23 | 22 |  |
| CameraMatrixOverride.ProjectionMode | enum |  | CameraMatrixOverride.cs:8 | 6 | enum (3): Custom, Reference, ReferenceNonJittered |
| CameraMatrixOverride.RendererSettings | class |  | CameraMatrixOverride.cs:46 | 13 |  |
| CameraMatrixOverride.UpdateTiming | enum |  | CameraMatrixOverride.cs:15 | 7 | enum (4): LateUpdate, OnPreCull, OnPreRender, None |
| CameraPerspectives | class |  | CameraPerspectives.cs:6 | 203 | методы: Load, Save |
| CameraPerspectives.Perspective | class | IEquatable<Perspective> | CameraPerspectives.cs:8 | 127 | методы: ToPlayer, Equals, Equals, GetHashCode, ToXml |
| CharacterConfigurator | class | MonoBehaviour | CharacterConfigurator.cs:10 | 733 | методы: UpdateCharacter, GetSexTypes, GetRaceTypes, GetVariantTypes, GetHairTypes |
| CharacterConfigurator.SDCSGearXmlCatalog | class |  | CharacterConfigurator.cs:12 | 254 | методы: BuildFromXml, GetOrderedKeys, TryGetPart |
| CharacterConfigurator.SDCSGearXmlCatalog.Entry | class |  | CharacterConfigurator.cs:15 | 18 |  |
| CharacterConfigurator.SDCSGearXmlCatalog.GearSet | class |  | CharacterConfigurator.cs:34 | 7 |  |
| CharacterConfiguratorUIController | class | MonoBehaviour | CharacterConfiguratorUIController.cs:6 | 488 | методы: OnSexDropdownChanged, RefreshAllDropdowns |
| CharacterConstruct | class | MonoBehaviour | CharacterConstruct.cs:9 | 683 | методы: RespawnAllGroups, RespawnHatHairGroup, GetGearTypes, GetRaceTypes, GetVariantTypes |
| CharacterConstructUIController | class | MonoBehaviour | CharacterConstructUIController.cs:5 | 212 | методы: OnShowCharactersToggled, OnShowGearToggled, OnShowHairToggled, OnShowHatHairToggled, OnShowFacialHairToggled |
| CosmeticSet | class | ScriptableObject | CosmeticSet.cs:4 | 24 |  |
| CosmeticSet.Item | struct |  | CosmeticSet.cs:7 | 9 |  |
| CosmeticSetRegistrar | class |  | CosmeticSetRegistrar.cs:4 | 54 | методы: RegisterAddressablePrefixes, RegisterCosmeticMappings |
| CosmeticSets | class |  | CosmeticSets.cs:1 | 58 |  |
| CrosshairDrawer | class | MonoBehaviour | CrosshairDrawer.cs:3 | 29 |  |
| eCameraSnapMode | enum |  | eCameraSnapMode.cs:1 | 5 | enum (2): Zoom, MeleeAttack |
| EnumCameraRestriction | enum |  | EnumCameraRestriction.cs:1 | 6 | enum (3): Disabled, FirstPersonOnly, ThirdPersonOnly |
| EnumCameraShake | enum |  | EnumCameraShake.cs:1 | 7 | enum (4): None, Tiny, Small, Big |
| EnumPersistentPlayerDataReason | enum |  | EnumPersistentPlayerDataReason.cs:1 | 6 | enum (3): Login, New, Disconnected |
| EnumPlayerKillingMode | enum |  | EnumPlayerKillingMode.cs:1 | 7 | enum (4): NoKilling, KillAlliesOnly, KillStrangersOnly, KillEveryone |
| EnumWaypointInviteMode | enum |  | EnumWaypointInviteMode.cs:1 | 5 | enum (2): Friends, Everyone |
| FreeCamera | class | MonoBehaviour | FreeCamera.cs:4 | 82 |  |
| Hand | class |  | Hand.cs:6 | 615 | методы: BindToolbelt, Cleanup, GetSlotData, SelectSlot, SelectHoldingMode |
| Hand.HoldingMode | enum |  | Hand.cs:8 | 6 | enum (3): Current, Bare, Transient |
| LocalPlayer | class | MonoBehaviour | LocalPlayer.cs:5 | 112 |  |
| LocalPlayerCamera | class | MonoBehaviour | LocalPlayerCamera.cs:4 | 151 | методы: AddToCamera, SetUI, SetCameraDepth |
| LocalPlayerCamera.CameraType | enum |  | LocalPlayerCamera.cs:7 | 7 | enum (4): None, Main, Weapon, UI |
| LocalPlayerFinalCamera | class | MonoBehaviour | LocalPlayerFinalCamera.cs:3 | 16 |  |
| LocalPlayerManager | class |  | LocalPlayerManager.cs:4 | 35 | методы: LocalPlayersChanged, Init, Destroy |
| MotionSensorController | class | MonoBehaviour, IPowerSystemCamera | MotionSensorController.cs:5 | 496 | методы: OnDestroy, Init, SetPitch, SetYaw, GetPitch |
| MovementInput | class |  | MovementInput.cs:3 | 80 | методы: IsMoving, Clear, Copy, Equals |
| OnPartyChanged | delegate |  | OnPartyChanged.cs:1 | 1 | delegate: public delegate void OnPartyChanged(Party _affectedParty, EntityPlayer _player) |
| OnPartyMembersChanged | delegate |  | OnPartyMembersChanged.cs:1 | 1 | delegate: public delegate void OnPartyMembersChanged(EntityPlayer player) |
| Party | class |  | Party.cs:6 | 646 | методы: GetHighestLootStage, AddPlayer, KickPlayer, RemovePlayer, ContainsMember |
| PartyManager | class |  | PartyManager.cs:3 | 82 | методы: CreateParty, CreateClientParty, RemoveParty, GetParty, Cleanup |
| PartyQuests | class |  | PartyQuests.cs:4 | 220 | методы: EnforeInstance, ShareAllQuestsWithParty, ShareQuestWithParty, AcceptSharedQuest |
| PartyVoice | class |  | PartyVoice.cs:4 | 245 | методы: GetVoiceMemberState, Update |
| PersistentPlayerData | class |  | PersistentPlayerData.cs:8 | 693 | методы: Update, AddDroppedBackpack, TryUpdateBackpackPosition, TryRemoveDroppedBackpack, ProcessBackpacks |
| PersistentPlayerData.PlayerEventHandler | delegate |  | PersistentPlayerData.cs:11 | 1 | delegate: public delegate void PlayerEventHandler(PersistentPlayerData ppData, PersistentPlayerData  |
| PersistentPlayerData.ProtectedBackpack | struct |  | PersistentPlayerData.cs:13 | 8 |  |
| PersistentPlayerList | class |  | PersistentPlayerList.cs:7 | 482 | Постоянные данные игроков (land claim, события, имена) |
| PersistentPlayerName | class |  | PersistentPlayerName.cs:1 | 87 | методы: Update, Update, SetCollisionSuffix |
| PlayerAutoPilotControllor | class |  | PlayerAutoPilotControllor.cs:3 | 22 | методы: IsEnabled, Update, GetForwardMovement |
| PlayerData | class |  | PlayerData.cs:4 | 41 | методы: Read, Write |
| PlayerDataFile | class |  | PlayerDataFile.cs:7 | 884 | Сохранение/загрузка данных игрока (ToPlayer/FromPlayer, Load/Save, сетевые Read/Write) |
| PlayerDetails | class |  | PlayerDetails.cs:4 | 10 |  |
| PlayerEntityStats | class | EntityStats | PlayerEntityStats.cs:8 | 498 | методы: CopyFrom, SimpleClone, AddUINotificationChangedDelegate, RemoveUINotificationChangedDelegate, AddBuffChangedDelegate |
| PlayerEquippedSlots | class | MonoBehaviour | PlayerEquippedSlots.cs:5 | 232 | методы: Init, ListParts, ListEquipment, IsEquipped, Equip |
| PlayerEquippedSlots.EquippedPart | class |  | PlayerEquippedSlots.cs:32 | 11 |  |
| PlayerEquippedSlots.PartInfo | class |  | PlayerEquippedSlots.cs:7 | 24 | методы: IsInSlot, RefMatchesSlot |
| PlayerIdAuthorizer | class | AuthorizerAbs | PlayerIdAuthorizer.cs:3 | 18 | методы: Authorize |
| PlayerInputRecordingSystem | class |  | PlayerInputRecordingSystem.cs:5 | 188 | методы: Record, Record, Reset, Play, SetStartPosition |
| PlayerInputRecordingSystem.SPosRot | struct |  | PlayerInputRecordingSystem.cs:7 | 23 | методы: Write, Read |
| PlayerInteractions | class |  | PlayerInteractions.cs:5 | 101 | методы: JoinedMultiplayerServer, PlayerSpawnedInMultiplayerServer, Shutdown |
| PlayerIteractionEvent | delegate |  | PlayerIteractionEvent.cs:3 | 1 | delegate: public delegate void PlayerIteractionEvent(PlayerInteraction playerInteraction) |
| PlayerMetaInfo | struct |  | PlayerMetaInfo.cs:6 | 136 | методы: TryRead, Write, FromStream, Write |
| PlayerMoveController | class | MonoBehaviour | PlayerMoveController.cs:10 | 2819 | Контроллер ввода/движения локального игрока |
| PlayerMoveController.RespawnConditionTimer | struct |  | PlayerMoveController.cs:12 | 49 | методы: HasReachedTimeout, LogTimeoutReached, Reset |
| PlayerNameAuthorizer | class | AuthorizerAbs | PlayerNameAuthorizer.cs:3 | 18 | методы: Authorize |
| PlayerProfile | class |  | PlayerProfile.cs:3 | 287 | методы: CreateTempArchetype, Clone, Write, Read, LoadLocalProfile |
| PlayerReflectionProbe | class | MonoBehaviour | PlayerReflectionProbe.cs:5 | 259 | методы: UpdateCamera, SetReflectionSettings |
| PlayerSignStore | class |  | PlayerSignStore.cs:6 | 197 | методы: BuildImage, Write, TryLoad, PreserveUnreadable, GetStoredLibraryIds |
| PlayerSlotsAuthorizer | class | AuthorizerAbs | PlayerSlotsAuthorizer.cs:4 | 61 | методы: Authorize |
| PlayerStealth | struct |  | PlayerStealth.cs:6 | 781 | Подсистема скрытности игрока (шум, запах, видимость) |
| PlayerStealth.NoiseData | struct |  | PlayerStealth.cs:8 | 7 |  |
| RespawnProgress | enum | byte | RespawnProgress.cs:1 | 14 | enum (11): Done, WaitingForVideoToPlay, WaitingForRespawnTime, WaitingForSpawnWindowToOpen, WaitingForSpawnWindowToClose, WaitingForSpawnPointSelection… |
| RespawnType | enum | byte | RespawnType.cs:1 | 10 | enum (7): NewGame, LoadedGame, Died, Teleport, EnterMultiplayer, JoinMultiplayer… |
| SpawnPosition | struct | IEquatable<SpawnPosition> | SpawnPosition.cs:4 | 103 | методы: ToBlockPos, Read, Read, Write, IsUndef |
| vp_3DUtility | class |  | vp_3DUtility.cs:3 | 133 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_3rdPersonWeaponAim | class | MonoBehaviour | vp_3rdPersonWeaponAim.cs:4 | 241 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Activity | class | vp_Event | vp_Activity.cs:7 | 312 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Activity | class | vp_Activity | vp_Activity.cs:319 | 17 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Activity.Callback | delegate |  | vp_Activity.cs:10 | 1 | delegate: public delegate void Callback() |
| vp_Activity.Condition | delegate |  | vp_Activity.cs:12 | 1 | delegate: public delegate bool Condition() |
| vp_AmmoPickup | class | vp_Pickup | vp_AmmoPickup.cs:1 | 45 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_AngleBob | class | MonoBehaviour | vp_AngleBob.cs:4 | 76 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Attempt | class | vp_Event | vp_Attempt.cs:7 | 42 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Attempt | class | vp_Attempt | vp_Attempt.cs:49 | 52 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Attempt.Tryer | delegate |  | vp_Attempt.cs:10 | 1 | delegate: public delegate bool Tryer() |
| vp_Attempt.Tryer | delegate |  | vp_Attempt.cs:52 | 1 | delegate: public new delegate bool Tryer<T>(T value) |
| vp_AudioUtility | class |  | vp_AudioUtility.cs:4 | 28 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Billboard | class | MonoBehaviour | vp_Billboard.cs:4 | 28 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Bob | class | MonoBehaviour | vp_Bob.cs:4 | 67 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_BodyAnimator | class | MonoBehaviour | vp_BodyAnimator.cs:5 | 951 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Climb | class | vp_Interactable | vp_Climb.cs:6 | 366 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Climb.vp_ClimbingSounds | class |  | vp_Climb.cs:8 | 15 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Component | class | MonoBehaviour | vp_Component.cs:7 | 523 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_ComponentPreset | class |  | vp_ComponentPreset.cs:9 | 848 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_ComponentPreset.Field | class |  | vp_ComponentPreset.cs:20 | 13 |  |
| vp_ComponentPreset.ReadMode | enum |  | vp_ComponentPreset.cs:12 | 7 | enum (3): Normal, LineComment, BlockComment |
| vp_CustomType | class | vp_ItemType | vp_CustomType.cs:3 | 7 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_DamageHandler | class | MonoBehaviour | vp_DamageHandler.cs:6 | 488 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_DamageInfo | class |  | vp_DamageInfo.cs:4 | 23 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Debris | class | MonoBehaviour | vp_Debris.cs:5 | 106 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_DecalManager | class |  | vp_DecalManager.cs:4 | 139 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_DemoManager | class |  | vp_DemoManager.cs:4 | 477 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_DemoManager.FadeState | enum |  | vp_DemoManager.cs:6 | 7 | enum (3): None, FadeOut, FadeIn |
| vp_DemoManager.LoadLevelCallback | delegate |  | vp_DemoManager.cs:14 | 1 | delegate: public delegate void LoadLevelCallback() |
| vp_DoomsDayDevice | class | MonoBehaviour | vp_DoomsDayDevice.cs:4 | 140 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Event | class |  | vp_Event.cs:7 | 246 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_EventDump | class |  | vp_EventDump.cs:6 | 176 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_EventHandler | class | MonoBehaviour | vp_EventHandler.cs:7 | 255 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_EventHandler.ScriptMethods | class |  | vp_EventHandler.cs:10 | 40 |  |
| vp_Explosion | class | MonoBehaviour | vp_Explosion.cs:5 | 312 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FootstepManager | class | MonoBehaviour | vp_FootstepManager.cs:5 | 180 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FootstepManager.vp_SurfaceTypes | class |  | vp_FootstepManager.cs:7 | 17 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPBodyAnimator | class | vp_BodyAnimator | vp_FPBodyAnimator.cs:5 | 371 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPCamera | class | vp_Component | vp_FPCamera.cs:6 | 1115 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPCamera.BobStepDelegate | delegate |  | vp_FPCamera.cs:11 | 1 | delegate: public delegate void BobStepDelegate() |
| vp_FPController | class | vp_Component | vp_FPController.cs:6 | 1377 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPEarthquake | class | MonoBehaviour | vp_FPEarthquake.cs:5 | 105 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPInput | class | vp_Component | vp_FPInput.cs:5 | 470 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPInteractManager | class | MonoBehaviour | vp_FPInteractManager.cs:5 | 255 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPInventory | class | vp_Inventory | vp_FPInventory.cs:5 | 750 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPInventory.AutoWieldSection | class |  | vp_FPInventory.cs:7 | 13 |  |
| vp_FPInventory.MiscSection | class |  | vp_FPInventory.cs:21 | 5 |  |
| vp_FPPistolReloader | class | vp_FPWeaponReloader | vp_FPPistolReloader.cs:4 | 44 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPPlayerDamageHandler | class | vp_PlayerDamageHandler | vp_FPPlayerDamageHandler.cs:4 | 165 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPPlayerEventHandler | class | vp_PlayerEventHandler | vp_FPPlayerEventHandler.cs:4 | 47 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPSDemo1 | class | MonoBehaviour | vp_FPSDemo1.cs:4 | 953 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPSDemo2 | class | MonoBehaviour | vp_FPSDemo2.cs:5 | 525 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPSDemo3 | class | MonoBehaviour | vp_FPSDemo3.cs:4 | 168 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPSDemoManager | class | vp_DemoManager | vp_FPSDemoManager.cs:3 | 244 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPSDemoPlaceHolderMessenger | class | MonoBehaviour | vp_FPSDemoPlaceHolderMessenger.cs:4 | 63 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPWeapon | class | vp_Weapon | vp_FPWeapon.cs:6 | 1012 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPWeaponHandler | class | vp_WeaponHandler | vp_FPWeaponHandler.cs:1 | 12 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPWeaponMeleeAttack | class | vp_Component | vp_FPWeaponMeleeAttack.cs:5 | 251 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPWeaponReloader | class | vp_WeaponReloader | vp_FPWeaponReloader.cs:3 | 19 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPWeaponShooter | class | vp_WeaponShooter | vp_FPWeaponShooter.cs:4 | 184 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FPWeaponThrower | class | vp_WeaponThrower | vp_FPWeaponThrower.cs:4 | 162 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_FractalNoise | class |  | vp_FractalNoise.cs:4 | 103 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Gameplay | class |  | vp_Gameplay.cs:1 | 26 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Gizmo | class | MonoBehaviour | vp_Gizmo.cs:3 | 26 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalCallback | delegate |  | vp_GlobalCallback.cs:1 | 1 | delegate: public delegate void vp_GlobalCallback() |
| vp_GlobalCallback | delegate |  | vp_GlobalCallback.cs:2 | 1 | delegate: public delegate void vp_GlobalCallback<T>(T arg1) |
| vp_GlobalCallback | delegate |  | vp_GlobalCallback.cs:3 | 1 | delegate: public delegate void vp_GlobalCallback<T, U>(T arg1, U arg2) |
| vp_GlobalCallback | delegate |  | vp_GlobalCallback.cs:4 | 1 | delegate: public delegate void vp_GlobalCallback<T, U, V>(T arg1, U arg2, V arg3) |
| vp_GlobalCallbackReturn | delegate |  | vp_GlobalCallbackReturn.cs:1 | 1 | delegate: public delegate R vp_GlobalCallbackReturn<R>() |
| vp_GlobalCallbackReturn | delegate |  | vp_GlobalCallbackReturn.cs:2 | 1 | delegate: public delegate R vp_GlobalCallbackReturn<T, R>(T arg1) |
| vp_GlobalCallbackReturn | delegate |  | vp_GlobalCallbackReturn.cs:3 | 1 | delegate: public delegate R vp_GlobalCallbackReturn<T, U, R>(T arg1, U arg2) |
| vp_GlobalCallbackReturn | delegate |  | vp_GlobalCallbackReturn.cs:4 | 1 | delegate: public delegate R vp_GlobalCallbackReturn<T, U, V, R>(T arg1, U arg2, V arg3) |
| vp_GlobalEvent | class |  | vp_GlobalEvent.cs:6 | 69 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalEvent | class |  | vp_GlobalEvent.cs:75 | 75 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalEvent | class |  | vp_GlobalEvent.cs:150 | 79 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalEvent | class |  | vp_GlobalEvent.cs:229 | 84 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalEventInternal | class |  | vp_GlobalEventInternal.cs:4 | 31 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalEventInternal.SendException | class | Exception | vp_GlobalEventInternal.cs:15 | 7 |  |
| vp_GlobalEventInternal.UnregisterException | class | Exception | vp_GlobalEventInternal.cs:7 | 7 |  |
| vp_GlobalEventMode | enum |  | vp_GlobalEventMode.cs:1 | 5 | enum (2): DONT_REQUIRE_LISTENER, REQUIRE_LISTENER |
| vp_GlobalEventReturn | class |  | vp_GlobalEventReturn.cs:6 | 74 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalEventReturn | class |  | vp_GlobalEventReturn.cs:80 | 77 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalEventReturn | class |  | vp_GlobalEventReturn.cs:157 | 81 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_GlobalEventReturn | class |  | vp_GlobalEventReturn.cs:238 | 88 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Grenade | class | MonoBehaviour | vp_Grenade.cs:4 | 59 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_HealthPickup | class | vp_Pickup | vp_HealthPickup.cs:3 | 19 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_HitscanBullet | class | MonoBehaviour | vp_HitscanBullet.cs:5 | 189 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Input | class | MonoBehaviour | vp_Input.cs:5 | 315 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Input.vp_InputAxis | class |  | vp_Input.cs:7 | 7 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Interactable | class | MonoBehaviour | vp_Interactable.cs:5 | 116 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Interactable.vp_InteractType | enum |  | vp_Interactable.cs:8 | 6 | enum (3): Normal, Trigger, CollisionTrigger |
| vp_Inventory | class | MonoBehaviour | vp_Inventory.cs:5 | 1035 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Inventory.ItemCap | class |  | vp_Inventory.cs:23 | 15 |  |
| vp_Inventory.ItemCapsSection | class |  | vp_Inventory.cs:13 | 4 |  |
| vp_Inventory.ItemRecordsSection | class |  | vp_Inventory.cs:8 | 4 |  |
| vp_Inventory.Mode | enum |  | vp_Inventory.cs:39 | 5 | enum (2): Weight, Volume |
| vp_Inventory.SpaceLimitSection | class |  | vp_Inventory.cs:18 | 4 |  |
| vp_Inventory.StartItemRecord | struct |  | vp_Inventory.cs:45 | 9 |  |
| vp_ItemIdentifier | class | MonoBehaviour | vp_ItemIdentifier.cs:3 | 28 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_ItemInstance | class |  | vp_ItemInstance.cs:4 | 20 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_ItemPickup | class | MonoBehaviour | vp_ItemPickup.cs:5 | 310 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_ItemPickup.ItemSection | class |  | vp_ItemPickup.cs:9 | 5 |  |
| vp_ItemPickup.MessageSection | class |  | vp_ItemPickup.cs:33 | 11 |  |
| vp_ItemPickup.RecipientTagsSection | class |  | vp_ItemPickup.cs:15 | 5 |  |
| vp_ItemPickup.SoundSection | class |  | vp_ItemPickup.cs:21 | 11 |  |
| vp_ItemType | class | ScriptableObject | vp_ItemType.cs:4 | 15 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_KillZone | class | MonoBehaviour | vp_KillZone.cs:4 | 28 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Layer | class |  | vp_Layer.cs:3 | 82 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Layer.Mask | class |  | vp_Layer.cs:5 | 12 |  |
| vp_MathUtility | class |  | vp_MathUtility.cs:3 | 61 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Message | class | vp_Event | vp_Message.cs:6 | 48 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Message | class | vp_Message | vp_Message.cs:54 | 54 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Message | class | vp_Message | vp_Message.cs:108 | 53 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Message.Sender | delegate |  | vp_Message.cs:9 | 2 | delegate: [Preserve] public delegate void Sender() |
| vp_Message.Sender | delegate |  | vp_Message.cs:57 | 2 | delegate: [Preserve] public new delegate void Sender<T>(T value) |
| vp_Message.Sender | delegate |  | vp_Message.cs:110 | 2 | delegate: [Preserve] public new delegate TResult Sender<T, TResult>(T value) |
| vp_MovingPlatform | class | MonoBehaviour | vp_MovingPlatform.cs:6 | 561 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_MovingPlatform.Direction | enum |  | vp_MovingPlatform.cs:27 | 6 | enum (3): Forward, Backwards, Direct |
| vp_MovingPlatform.MovementInterpolationMode | enum |  | vp_MovingPlatform.cs:34 | 9 | enum (6): EaseInOut, EaseIn, EaseOut, EaseOut2, Slerp, Lerp |
| vp_MovingPlatform.PathMoveType | enum |  | vp_MovingPlatform.cs:20 | 6 | enum (3): PingPong, Loop, Target |
| vp_MovingPlatform.RotateInterpolationMode | enum |  | vp_MovingPlatform.cs:44 | 7 | enum (4): SyncToMovement, EaseOut, CustomEaseOut, CustomRotate |
| vp_MovingPlatform.WaypointComparer | class | IComparer | vp_MovingPlatform.cs:10 | 9 |  |
| vp_MuzzleFlash | class | MonoBehaviour | vp_MuzzleFlash.cs:4 | 161 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PainHUD | class | MonoBehaviour | vp_PainHUD.cs:5 | 218 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PainHUD.Inflictor | class |  | vp_PainHUD.cs:7 | 13 |  |
| vp_Perlin | class |  | vp_Perlin.cs:3 | 176 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Pickup | class | MonoBehaviour | vp_Pickup.cs:5 | 308 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Placement | class |  | vp_Placement.cs:3 | 45 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PlatformSwitch | class | vp_Interactable | vp_PlatformSwitch.cs:5 | 99 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PlayerDamageHandler | class | vp_DamageHandler | vp_PlayerDamageHandler.cs:5 | 209 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PlayerEventHandler | class | vp_StateEventHandler | vp_PlayerEventHandler.cs:5 | 169 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PlayerInventory | class | vp_Inventory | vp_PlayerInventory.cs:5 | 749 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PlayerInventory.AutoWieldSection | class |  | vp_PlayerInventory.cs:7 | 13 |  |
| vp_PlayerInventory.MiscSection | class |  | vp_PlayerInventory.cs:21 | 5 |  |
| vp_PlayerRespawner | class | vp_Respawner | vp_PlayerRespawner.cs:4 | 54 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PoolManager | class | MonoBehaviour | vp_PoolManager.cs:7 | 183 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PoolManager.vp_CustomPooledObject | class |  | vp_PoolManager.cs:10 | 9 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_PulsingLight | class | MonoBehaviour | vp_PulsingLight.cs:4 | 27 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_RagdollHandler | class | MonoBehaviour | vp_RagdollHandler.cs:5 | 329 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_RandomSpawner | class | MonoBehaviour | vp_RandomSpawner.cs:5 | 40 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Remover | class | MonoBehaviour | vp_Remover.cs:4 | 23 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Respawner | class | MonoBehaviour | vp_Respawner.cs:6 | 254 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Respawner.ObstructionSolver | enum |  | vp_Respawner.cs:15 | 5 | enum (2): Wait, AdjustPlacement |
| vp_Respawner.SpawnMode | enum |  | vp_Respawner.cs:9 | 5 | enum (2): SamePosition, SpawnPoint |
| vp_RigidbodyImpulse | class | MonoBehaviour | vp_RigidbodyImpulse.cs:4 | 33 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_RigidbodyImpulse_random | class | MonoBehaviour | vp_RigidbodyImpulse_random.cs:4 | 39 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SecurityCamTurret | class | vp_SimpleAITurret | vp_SecurityCamTurret.cs:4 | 55 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Shell | class | MonoBehaviour | vp_Shell.cs:5 | 139 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Shell.RestAngleFunc | delegate |  | vp_Shell.cs:10 | 1 | delegate: public delegate void RestAngleFunc() |
| vp_Shooter | class | vp_Component | vp_Shooter.cs:4 | 395 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Shooter.FirePositionFunc | delegate |  | vp_Shooter.cs:9 | 1 | delegate: public delegate Vector3 FirePositionFunc() |
| vp_Shooter.FireRotationFunc | delegate |  | vp_Shooter.cs:11 | 1 | delegate: public delegate Quaternion FireRotationFunc() |
| vp_Shooter.FireSeedFunc | delegate |  | vp_Shooter.cs:13 | 1 | delegate: public delegate int FireSeedFunc() |
| vp_Shooter.NetworkFunc | delegate |  | vp_Shooter.cs:7 | 1 | delegate: public delegate void NetworkFunc() |
| vp_SimpleAITurret | class | MonoBehaviour | vp_SimpleAITurret.cs:4 | 83 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SimpleCrosshair | class | MonoBehaviour | vp_SimpleCrosshair.cs:4 | 61 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SimpleFiring | class | MonoBehaviour | vp_SimpleFiring.cs:4 | 39 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SimpleHUD | class | MonoBehaviour | vp_SimpleHUD.cs:4 | 392 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SimpleInventory | class | MonoBehaviour | vp_SimpleInventory.cs:6 | 424 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SimpleInventory.InventoryItemStatus | class |  | vp_SimpleInventory.cs:18 | 11 |  |
| vp_SimpleInventory.InventoryWeaponStatus | class | InventoryItemStatus | vp_SimpleInventory.cs:30 | 9 |  |
| vp_SimpleInventory.InventoryWeaponStatusComparer | class | IComparer | vp_SimpleInventory.cs:8 | 9 |  |
| vp_SlomoPickup | class | vp_Pickup | vp_SlomoPickup.cs:4 | 42 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SmoothRandom | class |  | vp_SmoothRandom.cs:3 | 45 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SpawnPoint | class | MonoBehaviour | vp_SpawnPoint.cs:6 | 146 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SpeedPickup | class | vp_Pickup | vp_SpeedPickup.cs:3 | 31 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Spin | class | MonoBehaviour | vp_Spin.cs:4 | 20 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Spring | class |  | vp_Spring.cs:3 | 350 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Spring.UpdateDelegate | delegate |  | vp_Spring.cs:18 | 2 | delegate: [PublicizedFrom(EAccessModifier.Protected)] public delegate void UpdateDelegate() |
| vp_Spring.UpdateMode | enum |  | vp_Spring.cs:5 | 12 | enum (9): Position, PositionAdditiveLocal, PositionAdditiveGlobal, PositionAdditiveSelf, Rotation, RotationAdditiveLocal… |
| vp_State | class |  | vp_State.cs:6 | 87 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_StateEventHandler | class | vp_EventHandler | vp_StateEventHandler.cs:6 | 122 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_StateManager | class |  | vp_StateManager.cs:6 | 139 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_SurfaceIdentifier | class | MonoBehaviour | vp_SurfaceIdentifier.cs:3 | 4 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Switch | class | vp_Interactable | vp_Switch.cs:4 | 78 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEvent | class |  | vp_TargetEvent.cs:4 | 66 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEvent | class |  | vp_TargetEvent.cs:70 | 61 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEvent | class |  | vp_TargetEvent.cs:131 | 61 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEvent | class |  | vp_TargetEvent.cs:192 | 61 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEventHandler | class |  | vp_TargetEventHandler.cs:6 | 336 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEventOptions | enum |  | vp_TargetEventOptions.cs:1 | 6 | enum (3): DontRequireReceiver, RequireReceiver, IncludeInactive |
| vp_TargetEventReturn | class |  | vp_TargetEventReturn.cs:4 | 66 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEventReturn | class |  | vp_TargetEventReturn.cs:70 | 61 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEventReturn | class |  | vp_TargetEventReturn.cs:131 | 61 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_TargetEventReturn | class |  | vp_TargetEventReturn.cs:192 | 61 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Timer | class | MonoBehaviour | vp_Timer.cs:6 | 687 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Timer.ArgCallback | delegate |  | vp_Timer.cs:10 | 1 | delegate: public delegate void ArgCallback(object args) |
| vp_Timer.Callback | delegate |  | vp_Timer.cs:8 | 1 | delegate: public delegate void Callback() |
| vp_Timer.Event | class |  | vp_Timer.cs:21 | 148 | методы: Execute |
| vp_Timer.Handle | class |  | vp_Timer.cs:170 | 258 | методы: Cancel, Execute |
| vp_Timer.Stats | struct |  | vp_Timer.cs:12 | 8 |  |
| vp_TimeUtility | class |  | vp_TimeUtility.cs:3 | 82 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_UnitBankInstance | class | vp_ItemInstance | vp_UnitBankInstance.cs:4 | 139 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_UnitBankType | class | vp_ItemType | vp_UnitBankType.cs:4 | 15 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_UnitType | class | vp_ItemType | vp_UnitType.cs:3 | 4 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Utility | class |  | vp_Utility.cs:7 | 386 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Value | class | vp_Event | vp_Value.cs:6 | 111 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Value.Getter | delegate |  | vp_Value.cs:9 | 2 | delegate: [Preserve] public delegate T Getter<T>() |
| vp_Value.Setter | delegate |  | vp_Value.cs:12 | 2 | delegate: [Preserve] public delegate void Setter<T>(T o) |
| vp_WaypointGizmo | class | MonoBehaviour | vp_WaypointGizmo.cs:4 | 28 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Weapon | class | vp_Component | vp_Weapon.cs:4 | 303 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_Weapon.Grip | enum |  | vp_Weapon.cs:14 | 6 | enum (3): Custom, OneHanded, TwoHanded |
| vp_Weapon.Type | enum |  | vp_Weapon.cs:6 | 7 | enum (4): Custom, Firearm, Melee, Thrown |
| vp_WeaponHandler | class | MonoBehaviour | vp_WeaponHandler.cs:6 | 526 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_WeaponHandler.WeaponComparer | class | IComparer | vp_WeaponHandler.cs:8 | 9 |  |
| vp_WeaponPickup | class | vp_Pickup | vp_WeaponPickup.cs:1 | 23 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_WeaponReloader | class | MonoBehaviour | vp_WeaponReloader.cs:4 | 93 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_WeaponShooter | class | vp_Shooter | vp_WeaponShooter.cs:4 | 235 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| vp_WeaponThrower | class | MonoBehaviour | vp_WeaponThrower.cs:4 | 301 | компонент UFPS (vp_*): первое лицо/оружие/инвентарь/камера |
| Waypoint | class |  | Waypoint.cs:1 | 180 | методы: Clone, Read, Write, Equals, GetHashCode |
| WaypointCollection | class |  | WaypointCollection.cs:4 | 311 | методы: Read, Write, Clone, ContainsWaypoint, ContainsLastKnownPositionWaypoint |
