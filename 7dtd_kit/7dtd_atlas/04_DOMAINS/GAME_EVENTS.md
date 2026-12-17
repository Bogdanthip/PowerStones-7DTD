# Домен GAME_EVENTS: Game events (последовательности действий для Twitch/квестов)

Типов (с вложенными): 237; верхнего уровня: 185; файлов: 185; строк кода ≈ 17059.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **GameEventManager** (`GameEventManager.cs:8`, 1393 LOC) — Менеджер game events (последовательностей действий): HandleAction, спавн/удаление, боссы
- **GameEventActionSequence** (`GameEventActionSequence.cs:6`, 523 LOC) — Последовательность действий из gameevents.xml

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| ActionAddAllPlayersToGroup | class | BaseAction | GameEvent.SequenceActions/ActionAddAllPlayersToGroup.cs:6 | 43 | GameEvent-действие `AddAllPlayersToGroup` |
| ActionAddBuff | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionAddBuff.cs:5 | 120 | GameEvent-действие `AddBuff` |
| ActionAddChatMessage | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionAddChatMessage.cs:5 | 48 | GameEvent-действие `AddChatMessage` |
| ActionAddClosestEntityToGroup | class | BaseAction | GameEvent.SequenceActions/ActionAddClosestEntityToGroup.cs:7 | 123 | GameEvent-действие `AddClosestEntityToGroup` |
| ActionAddEntitiesToGroup | class | BaseAction | GameEvent.SequenceActions/ActionAddEntitiesToGroup.cs:7 | 152 | GameEvent-действие `AddEntitiesToGroup` |
| ActionAddEntitiesToGroup.EntityStates | enum |  | GameEvent.SequenceActions/ActionAddEntitiesToGroup.cs:10 | 6 | enum (2): Live, Dead |
| ActionAddItemDurability | class | ActionBaseItemAction | GameEvent.SequenceActions/ActionAddItemDurability.cs:5 | 148 | GameEvent-действие `AddItemDurability` |
| ActionAddItems | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionAddItems.cs:6 | 74 | GameEvent-действие `AddItems` |
| ActionAddPartyToGroup | class | BaseAction | GameEvent.SequenceActions/ActionAddPartyToGroup.cs:6 | 80 | GameEvent-действие `AddPartyToGroup` |
| ActionAddPlayerLevel | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionAddPlayerLevel.cs:5 | 36 | GameEvent-действие `AddPlayerLevel` |
| ActionAddPlayerToGroup | class | BaseAction | GameEvent.SequenceActions/ActionAddPlayerToGroup.cs:6 | 64 | GameEvent-действие `AddPlayerToGroup` |
| ActionAddQuest | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionAddQuest.cs:5 | 38 | GameEvent-действие `AddQuest` |
| ActionAddRandomBuff | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionAddRandomBuff.cs:5 | 70 | GameEvent-действие `AddRandomBuff` |
| ActionAddSkillPoints | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionAddSkillPoints.cs:10 | 60 | GameEvent-действие `AddSkillPoints` |
| ActionAddSpawnedEntitiesToGroup | class | BaseAction | GameEvent.SequenceActions/ActionAddSpawnedEntitiesToGroup.cs:6 | 64 | GameEvent-действие `AddSpawnedEntitiesToGroup` |
| ActionAddStartingItems | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionAddStartingItems.cs:5 | 20 | GameEvent-действие `AddStartingItems` |
| ActionAddXP | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionAddXP.cs:5 | 40 | GameEvent-действие `AddXP` |
| ActionAddXPDeficit | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionAddXPDeficit.cs:5 | 43 | GameEvent-действие `AddXPDeficit` |
| ActionBaseBlockAction | class | BaseAction | GameEvent.SequenceActions/ActionBaseBlockAction.cs:8 | 211 | GameEvent-действие `BaseBlockAction` |
| ActionBaseClientAction | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionBaseClientAction.cs:5 | 26 | GameEvent-действие `BaseClientAction` |
| ActionBaseContainersAction | class | BaseAction | GameEvent.SequenceActions/ActionBaseContainersAction.cs:6 | 200 | GameEvent-действие `BaseContainersAction` |
| ActionBaseContainersAction.ContainerActionStates | enum |  | GameEvent.SequenceActions/ActionBaseContainersAction.cs:9 | 6 | enum (2): FindContainers, Action |
| ActionBaseContainersAction.TargetingTypes | enum |  | GameEvent.SequenceActions/ActionBaseContainersAction.cs:16 | 6 | enum (2): SafeZone, Distance |
| ActionBaseItemAction | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionBaseItemAction.cs:8 | 229 | GameEvent-действие `BaseItemAction` |
| ActionBaseItemAction.CountTypes | enum |  | GameEvent.SequenceActions/ActionBaseItemAction.cs:21 | 6 | enum (2): Items, Slots |
| ActionBaseItemAction.ItemLocations | enum |  | GameEvent.SequenceActions/ActionBaseItemAction.cs:11 | 9 | enum (5): Toolbelt, Backpack, Equipment, BiomeBadge, Held |
| ActionBaseSpawn | class | BaseAction | GameEvent.SequenceActions/ActionBaseSpawn.cs:8 | 716 | GameEvent-действие `BaseSpawn` |
| ActionBaseSpawn.SpawnEntry | class |  | GameEvent.SequenceActions/ActionBaseSpawn.cs:28 | 7 |  |
| ActionBaseSpawn.SpawnTypes | enum |  | GameEvent.SequenceActions/ActionBaseSpawn.cs:11 | 8 | enum (4): NearTarget, Position, NearPosition, WanderingHorde |
| ActionBaseSpawn.SpawnUpdateTypes | enum |  | GameEvent.SequenceActions/ActionBaseSpawn.cs:20 | 7 | enum (3): NeedSpawnEntries, NeedPosition, SpawnEntities |
| ActionBaseTargetAction | class | BaseAction | GameEvent.SequenceActions/ActionBaseTargetAction.cs:6 | 121 | GameEvent-действие `BaseTargetAction` |
| ActionBaseTeleport | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionBaseTeleport.cs:6 | 28 | GameEvent-действие `BaseTeleport` |
| ActionBeltTooltip | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionBeltTooltip.cs:5 | 63 | GameEvent-действие `BeltTooltip` |
| ActionBlockAnimateBlock | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockAnimateBlock.cs:8 | 139 | GameEvent-действие `BlockAnimateBlock` |
| ActionBlockDoorState | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockDoorState.cs:5 | 98 | GameEvent-действие `BlockDoorState` |
| ActionBlockDoorState.OpenDoorStates | enum |  | GameEvent.SequenceActions/ActionBlockDoorState.cs:8 | 6 | enum (3): Open, Close, Toggle |
| ActionBlockDowngrade | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockDowngrade.cs:5 | 27 | GameEvent-действие `BlockDowngrade` |
| ActionBlockGameEvent | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockGameEvent.cs:6 | 37 | GameEvent-действие `BlockGameEvent` |
| ActionBlockGrowCrops | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockGrowCrops.cs:5 | 20 | GameEvent-действие `BlockGrowCrops` |
| ActionBlockHealth | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockHealth.cs:6 | 115 | GameEvent-действие `BlockHealth` |
| ActionBlockHealth.HealthStates | enum |  | GameEvent.SequenceActions/ActionBlockHealth.cs:9 | 9 | enum (5): OneHealth, Half, Full, Remove, RemoveNoBreak |
| ActionBlockPickup | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockPickup.cs:6 | 29 | GameEvent-действие `BlockPickup` |
| ActionBlockReplace | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockReplace.cs:5 | 71 | GameEvent-действие `BlockReplace` |
| ActionBlockReplaceAttack | class | ActionBlockReplace | GameEvent.SequenceActions/ActionBlockReplaceAttack.cs:6 | 98 | GameEvent-действие `BlockReplaceAttack` |
| ActionBlockTriggerFall | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockTriggerFall.cs:6 | 28 | GameEvent-действие `BlockTriggerFall` |
| ActionBlockTriggerMines | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockTriggerMines.cs:6 | 46 | GameEvent-действие `BlockTriggerMines` |
| ActionBlockUpgrade | class | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBlockUpgrade.cs:5 | 26 | GameEvent-действие `BlockUpgrade` |
| ActionCallGameEvent | class | BaseAction | GameEvent.SequenceActions/ActionCallGameEvent.cs:6 | 56 | GameEvent-действие `CallGameEvent` |
| ActionClearGroup | class | BaseAction | GameEvent.SequenceActions/ActionClearGroup.cs:5 | 30 | GameEvent-действие `ClearGroup` |
| ActionCloseWindow | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionCloseWindow.cs:5 | 40 | GameEvent-действие `CloseWindow` |
| ActionCompleteChallenge | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionCompleteChallenge.cs:5 | 41 | GameEvent-действие `CompleteChallenge` |
| ActionDelay | class | BaseAction | GameEvent.SequenceActions/ActionDelay.cs:6 | 49 | GameEvent-действие `Delay` |
| ActionDestroySafeZone | class | BaseAction | GameEvent.SequenceActions/ActionDestroySafeZone.cs:8 | 386 | GameEvent-действие `DestroySafeZone` |
| ActionDestroySafeZone.DestroySafeZoneStates | enum |  | GameEvent.SequenceActions/ActionDestroySafeZone.cs:11 | 11 | enum (7): FindClaim, HandleChunks, SetupChanges, AddSigns, Action, ResetChunks… |
| ActionDestroySafeZone.DestructionTypes | enum |  | GameEvent.SequenceActions/ActionDestroySafeZone.cs:23 | 8 | enum (4): Cube, Sphere, Cylinder, LandClaimOnly |
| ActionDropHeldItem | class | ActionBaseItemAction | GameEvent.SequenceActions/ActionDropHeldItem.cs:8 | 57 | GameEvent-действие `DropHeldItem` |
| ActionDropItems | class | ActionBaseItemAction | GameEvent.SequenceActions/ActionDropItems.cs:8 | 125 | GameEvent-действие `DropItems` |
| ActionEjectFromVehicle | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionEjectFromVehicle.cs:5 | 30 | GameEvent-действие `EjectFromVehicle` |
| ActionEmptyContainers | class | ActionBaseContainersAction | GameEvent.SequenceActions/ActionEmptyContainers.cs:6 | 222 | GameEvent-действие `EmptyContainers` |
| ActionEnemyToCrawler | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionEnemyToCrawler.cs:5 | 30 | GameEvent-действие `EnemyToCrawler` |
| ActionExplodePosition | class | BaseAction | GameEvent.SequenceActions/ActionExplodePosition.cs:6 | 94 | GameEvent-действие `ExplodePosition` |
| ActionExplodeTarget | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionExplodeTarget.cs:5 | 94 | GameEvent-действие `ExplodeTarget` |
| ActionFailQuest | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionFailQuest.cs:5 | 67 | GameEvent-действие `FailQuest` |
| ActionFillArea | class | BaseAction | GameEvent.SequenceActions/ActionFillArea.cs:8 | 455 | GameEvent-действие `FillArea` |
| ActionFillArea.FillSafeZoneStates | enum |  | GameEvent.SequenceActions/ActionFillArea.cs:11 | 9 | enum (5): HandleChunks, SetupChanges, AddSigns, Action, ResetChunks |
| ActionFillArea.FillTypes | enum |  | GameEvent.SequenceActions/ActionFillArea.cs:21 | 7 | enum (3): Cube, Sphere, Cylinder |
| ActionFillSafeZone | class | BaseAction | GameEvent.SequenceActions/ActionFillSafeZone.cs:8 | 444 | GameEvent-действие `FillSafeZone` |
| ActionFillSafeZone.FillSafeZoneStates | enum |  | GameEvent.SequenceActions/ActionFillSafeZone.cs:11 | 10 | enum (6): FindClaim, HandleChunks, SetupChanges, AddSigns, Action, ResetChunks |
| ActionFillSafeZone.FillTypes | enum |  | GameEvent.SequenceActions/ActionFillSafeZone.cs:22 | 8 | enum (4): Cube, Sphere, Cylinder, Pyramid |
| ActionFlipRotation | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionFlipRotation.cs:6 | 41 | GameEvent-действие `FlipRotation` |
| ActionGetLandClaimPosition | class | BaseAction | GameEvent.SequenceActions/ActionGetLandClaimPosition.cs:6 | 38 | GameEvent-действие `GetLandClaimPosition` |
| ActionGetNearbyPoint | class | BaseAction | GameEvent.SequenceActions/ActionGetNearbyPoint.cs:6 | 95 | GameEvent-действие `GetNearbyPoint` |
| ActionGetNearbyPoint.TargetTypes | enum |  | GameEvent.SequenceActions/ActionGetNearbyPoint.cs:9 | 6 | enum (2): Target, TargetGroup_Random |
| ActionKill | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionKill.cs:5 | 22 | GameEvent-действие `Kill` |
| ActionModifyCVar | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionModifyCVar.cs:5 | 80 | GameEvent-действие `ModifyCVar` |
| ActionModifyCVar.OperationTypes | enum |  | GameEvent.SequenceActions/ActionModifyCVar.cs:8 | 10 | enum (6): Set, Add, Subtract, Multiply, PercentAdd, PercentSubtract |
| ActionModifyEntityStat | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionModifyEntityStat.cs:5 | 132 | GameEvent-действие `ModifyEntityStat` |
| ActionModifyEntityStat.OperationTypes | enum |  | GameEvent.SequenceActions/ActionModifyEntityStat.cs:18 | 9 | enum (5): Set, SetMax, Add, Subtract, Multiply |
| ActionModifyEntityStat.StatTypes | enum |  | GameEvent.SequenceActions/ActionModifyEntityStat.cs:8 | 9 | enum (5): Health, Stamina, Food, Water, SightRange |
| ActionModifyProgression | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionModifyProgression.cs:5 | 83 | GameEvent-действие `ModifyProgression` |
| ActionModifyProgression.ModifyTypes | enum |  | GameEvent.SequenceActions/ActionModifyProgression.cs:8 | 7 | enum (3): Set, Add, Remove |
| ActionModifyVarBool | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionModifyVarBool.cs:5 | 38 | GameEvent-действие `ModifyVarBool` |
| ActionModifyVarFloat | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionModifyVarFloat.cs:5 | 48 | GameEvent-действие `ModifyVarFloat` |
| ActionModifyVarInt | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionModifyVarInt.cs:5 | 64 | GameEvent-действие `ModifyVarInt` |
| ActionPauseBuff | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionPauseBuff.cs:5 | 92 | GameEvent-действие `PauseBuff` |
| ActionPlaySound | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionPlaySound.cs:8 | 165 | GameEvent-действие `PlaySound` |
| ActionPOIReset | class | BaseAction | GameEvent.SequenceActions/ActionPOIReset.cs:8 | 66 | GameEvent-действие `POIReset` |
| ActionPOIReset.State | enum |  | GameEvent.SequenceActions/ActionPOIReset.cs:11 | 6 | enum (2): Start, Wait |
| ActionPOISetLightState | class | BaseAction | GameEvent.SequenceActions/ActionPOISetLightState.cs:8 | 95 | GameEvent-действие `POISetLightState` |
| ActionPrimeEntity | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionPrimeEntity.cs:5 | 35 | GameEvent-действие `PrimeEntity` |
| ActionPullEntities | class | BaseAction | GameEvent.SequenceActions/ActionPullEntities.cs:8 | 116 | GameEvent-действие `PullEntities` |
| ActionPushEntity | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionPushEntity.cs:6 | 101 | GameEvent-действие `PushEntity` |
| ActionPushEntity.Direction | enum |  | GameEvent.SequenceActions/ActionPushEntity.cs:9 | 8 | enum (5): Random, Forward, Backward, Left, Right |
| ActionRagdoll | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionRagdoll.cs:5 | 46 | GameEvent-действие `Ragdoll` |
| ActionRageZombies | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionRageZombies.cs:5 | 55 | GameEvent-действие `RageZombies` |
| ActionRandomizeRotation | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionRandomizeRotation.cs:6 | 41 | GameEvent-действие `RandomizeRotation` |
| ActionRandomTeleport | class | ActionBaseTeleport | GameEvent.SequenceActions/ActionRandomTeleport.cs:6 | 69 | GameEvent-действие `RandomTeleport` |
| ActionRemoveBuff | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionRemoveBuff.cs:5 | 54 | GameEvent-действие `RemoveBuff` |
| ActionRemoveBuffsByTag | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionRemoveBuffsByTag.cs:5 | 48 | GameEvent-действие `RemoveBuffsByTag` |
| ActionRemoveDeathBuffs | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionRemoveDeathBuffs.cs:5 | 48 | GameEvent-действие `RemoveDeathBuffs` |
| ActionRemoveEntities | class | BaseAction | GameEvent.SequenceActions/ActionRemoveEntities.cs:8 | 68 | GameEvent-действие `RemoveEntities` |
| ActionRemoveFuel | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionRemoveFuel.cs:5 | 29 | GameEvent-действие `RemoveFuel` |
| ActionRemoveItems | class | ActionBaseItemAction | GameEvent.SequenceActions/ActionRemoveItems.cs:5 | 70 | GameEvent-действие `RemoveItems` |
| ActionRemoveSpawnedBlocks | class | BaseAction | GameEvent.SequenceActions/ActionRemoveSpawnedBlocks.cs:5 | 49 | GameEvent-действие `RemoveSpawnedBlocks` |
| ActionRemoveVehicles | class | ActionRemoveEntities | GameEvent.SequenceActions/ActionRemoveVehicles.cs:7 | 211 | GameEvent-действие `RemoveVehicles` |
| ActionRemoveVehicles.ReturnVehicleTypes | enum |  | GameEvent.SequenceActions/ActionRemoveVehicles.cs:10 | 7 | enum (3): None, Vehicle, Parts |
| ActionRenameSigns | class | ActionBaseContainersAction | GameEvent.SequenceActions/ActionRenameSigns.cs:7 | 42 | GameEvent-действие `RenameSigns` |
| ActionReplaceBuff | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionReplaceBuff.cs:5 | 44 | GameEvent-действие `ReplaceBuff` |
| ActionReplaceEntities | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionReplaceEntities.cs:8 | 146 | GameEvent-действие `ReplaceEntities` |
| ActionReplaceItems | class | ActionBaseItemAction | GameEvent.SequenceActions/ActionReplaceItems.cs:5 | 100 | GameEvent-действие `ReplaceItems` |
| ActionReplaceItemsContainers | class | ActionBaseContainersAction | GameEvent.SequenceActions/ActionReplaceItemsContainers.cs:6 | 157 | GameEvent-действие `ReplaceItemsContainers` |
| ActionResetMap | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionResetMap.cs:5 | 59 | GameEvent-действие `ResetMap` |
| ActionResetPlayerData | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionResetPlayerData.cs:6 | 276 | GameEvent-действие `ResetPlayerData` |
| ActionResetRegions | class | BaseAction | GameEvent.SequenceActions/ActionResetRegions.cs:8 | 81 | GameEvent-действие `ResetRegions` |
| ActionResetRegions.ResetTypes | enum |  | GameEvent.SequenceActions/ActionResetRegions.cs:11 | 6 | enum (2): None, Full |
| ActionResetSleepers | class | BaseAction | GameEvent.SequenceActions/ActionResetSleepers.cs:5 | 16 | GameEvent-действие `ResetSleepers` |
| ActionRespawnEntities | class | BaseAction | GameEvent.SequenceActions/ActionRespawnEntities.cs:8 | 138 | GameEvent-действие `RespawnEntities` |
| ActionRespawnEntity | class | BaseAction | GameEvent.SequenceActions/ActionRespawnEntity.cs:7 | 131 | GameEvent-действие `RespawnEntity` |
| ActionSetDayTime | class | BaseAction | GameEvent.SequenceActions/ActionSetDayTime.cs:5 | 49 | GameEvent-действие `SetDayTime` |
| ActionSetEventFlag | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionSetEventFlag.cs:5 | 44 | GameEvent-действие `SetEventFlag` |
| ActionSetFuel | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionSetFuel.cs:5 | 60 | GameEvent-действие `SetFuel` |
| ActionSetFuel.FuelSettingTypes | enum |  | GameEvent.SequenceActions/ActionSetFuel.cs:8 | 6 | enum (2): Remove, Fill |
| ActionSetHordeNight | class | BaseAction | GameEvent.SequenceActions/ActionSetHordeNight.cs:5 | 32 | GameEvent-действие `SetHordeNight` |
| ActionSetInvestigationPosition | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionSetInvestigationPosition.cs:5 | 43 | GameEvent-действие `SetInvestigationPosition` |
| ActionSetItemSlots | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionSetItemSlots.cs:5 | 132 | GameEvent-действие `SetItemSlots` |
| ActionSetItemSlots.ItemLocations | enum |  | GameEvent.SequenceActions/ActionSetItemSlots.cs:8 | 7 | enum (3): Toolbelt, Backpack, Equipment |
| ActionSetManager | class |  | ActionSetManager.cs:7 | 203 | методы: Insert, Remove, Push, Push, Pop |
| ActionSetManager.EDebugLevel | enum |  | ActionSetManager.cs:10 | 6 | enum (3): Off, Normal, Verbose |
| ActionSetScreenEffect | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionSetScreenEffect.cs:5 | 49 | GameEvent-действие `SetScreenEffect` |
| ActionSetStorm | class | BaseAction | GameEvent.SequenceActions/ActionSetStorm.cs:5 | 32 | GameEvent-действие `SetStorm` |
| ActionSetupBossGroup | class | BaseAction | GameEvent.SequenceActions/ActionSetupBossGroup.cs:6 | 69 | GameEvent-действие `SetupBossGroup` |
| ActionSetWeather | class | BaseAction | GameEvent.SequenceActions/ActionSetWeather.cs:5 | 39 | GameEvent-действие `SetWeather` |
| ActionShowMessageWindow | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionShowMessageWindow.cs:5 | 41 | GameEvent-действие `ShowMessageWindow` |
| ActionShowWindow | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionShowWindow.cs:5 | 33 | GameEvent-действие `ShowWindow` |
| ActionShuffleContainers | class | ActionBaseContainersAction | GameEvent.SequenceActions/ActionShuffleContainers.cs:6 | 146 | GameEvent-действие `ShuffleContainers` |
| ActionShuffleItems | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionShuffleItems.cs:9 | 103 | GameEvent-действие `ShuffleItems` |
| ActionShuffleItems.ItemLocations | enum |  | GameEvent.SequenceActions/ActionShuffleItems.cs:12 | 6 | enum (2): Toolbelt, Backpack |
| ActionSpawnContainer | class | ActionBaseSpawn | GameEvent.SequenceActions/ActionSpawnContainer.cs:5 | 67 | GameEvent-действие `SpawnContainer` |
| ActionSpawnEntity | class | ActionBaseSpawn | GameEvent.SequenceActions/ActionSpawnEntity.cs:6 | 87 | GameEvent-действие `SpawnEntity` |
| ActionSpawnEntitySpawner | class | ActionSpawnEntity | GameEvent.SequenceActions/ActionSpawnEntitySpawner.cs:5 | 104 | GameEvent-действие `SpawnEntitySpawner` |
| ActionStartHomerun | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionStartHomerun.cs:6 | 58 | GameEvent-действие `StartHomerun` |
| ActionTarget | struct | IEquatable<ActionTarget> | ActionTarget.cs:4 | 151 | методы: Read, Write, Equals, Equals, GetHashCode |
| ActionTargetType | enum | byte | ActionTargetType.cs:1 | 6 | enum (3): None, Position, BlockValueRef |
| ActionTeleport | class | ActionBaseTeleport | GameEvent.SequenceActions/ActionTeleport.cs:6 | 66 | GameEvent-действие `Teleport` |
| ActionTeleport.OffsetTypes | enum |  | GameEvent.SequenceActions/ActionTeleport.cs:9 | 7 | enum (3): None, Relative, World |
| ActionTeleportNearby | class | ActionBaseTeleport | GameEvent.SequenceActions/ActionTeleportNearby.cs:6 | 25 | GameEvent-действие `TeleportNearby` |
| ActionTeleportToSpecial | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionTeleportToSpecial.cs:7 | 102 | GameEvent-действие `TeleportToSpecial` |
| ActionTeleportToSpecial.SpecialPointTypes | enum |  | GameEvent.SequenceActions/ActionTeleportToSpecial.cs:10 | 7 | enum (3): Bedroll, Landclaim, Backpack |
| ActionTeleportToTarget | class | ActionBaseTeleport | GameEvent.SequenceActions/ActionTeleportToTarget.cs:7 | 114 | GameEvent-действие `TeleportToTarget` |
| ActionTeleportToTarget.TargetTypes | enum |  | GameEvent.SequenceActions/ActionTeleportToTarget.cs:10 | 6 | enum (2): Target, TargetGroup_Random |
| ActionTimeChange | class | BaseAction | GameEvent.SequenceActions/ActionTimeChange.cs:5 | 117 | GameEvent-действие `TimeChange` |
| ActionTimeChange.TimePresets | enum |  | GameEvent.SequenceActions/ActionTimeChange.cs:8 | 12 | enum (8): Current, Morning, Noon, Night, NextMorning, NextNoon… |
| ActionTwitchAddActionCooldown | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionTwitchAddActionCooldown.cs:6 | 109 | GameEvent-действие `TwitchAddActionCooldown` |
| ActionTwitchAddActionCooldown.SearchTypes | enum |  | GameEvent.SequenceActions/ActionTwitchAddActionCooldown.cs:9 | 7 | enum (3): Name, Positive, Negative |
| ActionTwitchAddEntitiesToSpawned | class | ActionBaseTargetAction | GameEvent.SequenceActions/ActionTwitchAddEntitiesToSpawned.cs:6 | 44 | GameEvent-действие `TwitchAddEntitiesToSpawned` |
| ActionTwitchAddPoints | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionTwitchAddPoints.cs:7 | 130 | GameEvent-действие `TwitchAddPoints` |
| ActionTwitchAddPoints.RecipientTypes | enum |  | GameEvent.SequenceActions/ActionTwitchAddPoints.cs:10 | 7 | enum (3): Requester, All, Random |
| ActionTwitchChallengeAction | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionTwitchChallengeAction.cs:6 | 37 | GameEvent-действие `TwitchChallengeAction` |
| ActionTwitchEndCooldown | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionTwitchEndCooldown.cs:6 | 32 | GameEvent-действие `TwitchEndCooldown` |
| ActionTwitchSendChannelMessage | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionTwitchSendChannelMessage.cs:6 | 70 | GameEvent-действие `TwitchSendChannelMessage` |
| ActionTwitchStartCooldown | class | ActionBaseClientAction | GameEvent.SequenceActions/ActionTwitchStartCooldown.cs:6 | 33 | GameEvent-действие `TwitchStartCooldown` |
| ActionTwitchStartVote | class | BaseAction | GameEvent.SequenceActions/ActionTwitchStartVote.cs:6 | 38 | GameEvent-действие `TwitchStartVote` |
| ActionTwitchVoteDelay | class | BaseAction | GameEvent.SequenceActions/ActionTwitchVoteDelay.cs:7 | 38 | GameEvent-действие `TwitchVoteDelay` |
| ActionUnloadItems | class | ActionBaseItemAction | GameEvent.SequenceActions/ActionUnloadItems.cs:7 | 54 | GameEvent-действие `UnloadItems` |
| ActionUpdateBossGroup | class | BaseAction | GameEvent.SequenceActions/ActionUpdateBossGroup.cs:5 | 30 | GameEvent-действие `UpdateBossGroup` |
| ActionWaitForDead | class | BaseAction | GameEvent.SequenceActions/ActionWaitForDead.cs:7 | 104 | GameEvent-действие `WaitForDead` |
| BaseAction | class |  | GameEvent.SequenceActions/BaseAction.cs:9 | 312 | методы: FindKey, SetActionKeyData, GetActionKey, Init, CanPerform |
| BaseAction.ActionCompleteStates | enum |  | GameEvent.SequenceActions/BaseAction.cs:11 | 7 | enum (4): InComplete, InCompleteRefund, RequirementsNotMet, Complete |
| BaseDecision | class | BaseAction | GameEvent.SequenceDecisions/BaseDecision.cs:7 | 138 | методы: SetActionKeyData, HandleTemplateInit, Clone |
| BaseLoop | class | BaseAction | GameEvent.SequenceLoops/BaseLoop.cs:7 | 133 | методы: SetActionKeyData, HandleTemplateInit, Clone |
| BaseOperationRequirement | class | BaseRequirement | GameEvent.SequenceRequirements/BaseOperationRequirement.cs:6 | 163 | методы: CanPerform, ParseProperties |
| BaseOperationRequirement.OperationTypes | enum |  | GameEvent.SequenceRequirements/BaseOperationRequirement.cs:9 | 23 | enum (19): None, Equals, EQ, E, NotEquals, NEQ… |
| BaseRequirement | class |  | GameEvent.SequenceRequirements/BaseRequirement.cs:5 | 53 | методы: Init, CanPerform, ParseProperties, Clone |
| BaseWait | class | BaseAction | GameEvent.SequenceActions/BaseWait.cs:5 | 63 | методы: OnPerformAction, ParseProperties |
| BaseWait.ConditionTypes | enum |  | GameEvent.SequenceActions/BaseWait.cs:8 | 5 | enum (2): Any, All |
| DecisionIf | class | BaseDecision | GameEvent.SequenceDecisions/DecisionIf.cs:6 | 90 | методы: OnPerformAction, ParseProperties |
| DecisionIf.ConditionTypes | enum |  | GameEvent.SequenceDecisions/DecisionIf.cs:9 | 5 | enum (2): Any, All |
| GameEventActionSequence | class |  | GameEventActionSequence.cs:6 | 523 | Последовательность действий из gameevents.xml |
| GameEventActionSequence.ActionTypes | enum |  | GameEventActionSequence.cs:8 | 6 | enum (3): TwitchAction, TwitchVote, Game |
| GameEventActionSequence.TargetTypes | enum |  | GameEventActionSequence.cs:15 | 6 | enum (3): Entity, POI, Block |
| GameEventManager | class |  | GameEventManager.cs:8 | 1393 | Менеджер game events (последовательностей действий): HandleAction, спавн/удаление, боссы |
| GameEventManager.Category | class |  | GameEventManager.cs:10 | 8 |  |
| GameEventManager.GameEventFlag | class |  | GameEventManager.cs:150 | 9 |  |
| GameEventManager.GameEventFlagTypes | enum |  | GameEventManager.cs:19 | 10 | enum (7): Invalid, BigHeadSandbox, BigHead, Dancing, BucketHead, TinyZombies… |
| GameEventManager.SequenceLink | class |  | GameEventManager.cs:160 | 17 | методы: CheckLink |
| GameEventManager.SpawnedBlocksEntry | class |  | GameEventManager.cs:59 | 90 | методы: RemoveBlock |
| GameEventManager.SpawnEntry | class |  | GameEventManager.cs:30 | 28 | методы: HandleUpdate |
| GameEventVariables | class |  | GameEventVariables.cs:3 | 126 | методы: ModifyEventVariable, ModifyEventVariable, SetEventVariable, SetEventVariable, ParseVarInt |
| GameEventVariables.OperationTypes | enum |  | GameEventVariables.cs:5 | 7 | enum (4): Set, Add, Subtract, Multiply |
| HomerunData | class |  | GameEvent.GameEventHelpers/HomerunData.cs:9 | 342 | методы: SetupEntityIDs, Update, Cleanup, AddScoreDisplay, RemoveScoreDisplay |
| HomerunData.ScoreDisplay | class |  | GameEvent.GameEventHelpers/HomerunData.cs:11 | 46 | методы: Update, Cleanup |
| HomerunGoalController | class | MonoBehaviour | GameEvent.GameEventHelpers/HomerunGoalController.cs:7 | 82 |  |
| HomerunGoalController.Direction | enum |  | GameEvent.GameEventHelpers/HomerunGoalController.cs:9 | 9 | enum (6): YPositive, XPositive, XNegative, ZPositive, ZNegative, Max |
| HomerunManager | class |  | GameEvent.GameEventHelpers/HomerunManager.cs:6 | 40 | методы: Cleanup, Update, AddPlayerToHomerun, HasHomerunActive |
| LoopFor | class | BaseLoop | GameEvent.SequenceLoops/LoopFor.cs:6 | 59 | методы: OnPerformAction, ParseProperties |
| LoopWhile | class | BaseLoop | GameEvent.SequenceLoops/LoopWhile.cs:6 | 96 | методы: OnPerformAction, ParseProperties |
| LoopWhile.ConditionTypes | enum |  | GameEvent.SequenceLoops/LoopWhile.cs:9 | 5 | enum (2): Any, All |
| RequirementCVar | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementCVar.cs:5 | 51 | GameEvent-требование `CVar` |
| RequirementEventActive | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementEventActive.cs:5 | 43 | GameEvent-требование `EventActive` |
| RequirementFullHealth | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementFullHealth.cs:5 | 30 | GameEvent-требование `FullHealth` |
| RequirementGamestage | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementGamestage.cs:5 | 43 | GameEvent-требование `Gamestage` |
| RequirementGameStatBool | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementGameStatBool.cs:5 | 39 | GameEvent-требование `GameStatBool` |
| RequirementGameStatFloat | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementGameStatFloat.cs:5 | 46 | GameEvent-требование `GameStatFloat` |
| RequirementGameStatInt | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementGameStatInt.cs:5 | 51 | GameEvent-требование `GameStatInt` |
| RequirementGroupLiveCount | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementGroupLiveCount.cs:5 | 51 | GameEvent-требование `GroupLiveCount` |
| RequirementHasBuff | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementHasBuff.cs:5 | 64 | GameEvent-требование `HasBuff` |
| RequirementHasBuffByTag | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementHasBuffByTag.cs:5 | 37 | GameEvent-требование `HasBuffByTag` |
| RequirementHasEntityTag | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementHasEntityTag.cs:5 | 39 | GameEvent-требование `HasEntityTag` |
| RequirementHasHeld | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementHasHeld.cs:5 | 28 | GameEvent-требование `HasHeld` |
| RequirementHasParty | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementHasParty.cs:5 | 23 | GameEvent-требование `HasParty` |
| RequirementHasSequenceLink | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementHasSequenceLink.cs:5 | 21 | GameEvent-требование `HasSequenceLink` |
| RequirementHasSpawnedEntities | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementHasSpawnedEntities.cs:5 | 57 | GameEvent-требование `HasSpawnedEntities` |
| RequirementInBiome | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementInBiome.cs:5 | 46 | GameEvent-требование `InBiome` |
| RequirementInPOI | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementInPOI.cs:5 | 78 | GameEvent-требование `InPOI` |
| RequirementInQuestZone | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementInQuestZone.cs:6 | 21 | GameEvent-требование `InQuestZone` |
| RequirementInSafeZone | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementInSafeZone.cs:5 | 18 | GameEvent-требование `InSafeZone` |
| RequirementInTraderArea | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementInTraderArea.cs:5 | 18 | GameEvent-требование `InTraderArea` |
| RequirementInVehicle | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementInVehicle.cs:5 | 30 | GameEvent-требование `InVehicle` |
| RequirementIsBlock | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementIsBlock.cs:6 | 58 | GameEvent-требование `IsBlock` |
| RequirementIsHomerunActive | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementIsHomerunActive.cs:5 | 26 | GameEvent-требование `IsHomerunActive` |
| RequirementIsIndoors | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementIsIndoors.cs:5 | 25 | GameEvent-требование `IsIndoors` |
| RequirementIsTwitchActive | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementIsTwitchActive.cs:5 | 25 | GameEvent-требование `IsTwitchActive` |
| RequirementIsWeatherGracePeriod | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementIsWeatherGracePeriod.cs:5 | 22 | GameEvent-требование `IsWeatherGracePeriod` |
| RequirementNearbyEntities | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementNearbyEntities.cs:7 | 106 | GameEvent-требование `NearbyEntities` |
| RequirementNearbyEntities.EntityStates | enum |  | GameEvent.SequenceRequirements/RequirementNearbyEntities.cs:10 | 6 | enum (2): Live, Dead |
| RequirementOnQuest | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementOnQuest.cs:5 | 50 | GameEvent-требование `OnQuest` |
| RequirementProgression | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementProgression.cs:5 | 62 | GameEvent-требование `Progression` |
| RequirementRandomRoll | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementRandomRoll.cs:6 | 55 | GameEvent-требование `RandomRoll` |
| RequirementSandboxBool | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementSandboxBool.cs:6 | 39 | GameEvent-требование `SandboxBool` |
| RequirementSandboxFloat | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementSandboxFloat.cs:6 | 46 | GameEvent-требование `SandboxFloat` |
| RequirementSandboxInt | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementSandboxInt.cs:6 | 51 | GameEvent-требование `SandboxInt` |
| RequirementVarBool | class | BaseRequirement | GameEvent.SequenceRequirements/RequirementVarBool.cs:5 | 47 | GameEvent-требование `VarBool` |
| RequirementVarFloat | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementVarFloat.cs:5 | 53 | GameEvent-требование `VarFloat` |
| RequirementVarInt | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementVarInt.cs:5 | 53 | GameEvent-требование `VarInt` |
| RequirementVarString | class | BaseOperationRequirement | GameEvent.SequenceRequirements/RequirementVarString.cs:5 | 53 | GameEvent-требование `VarString` |
| WaitUntil | class | BaseWait | GameEvent.SequenceActions/WaitUntil.cs:5 | 45 | методы: OnPerformAction |
| WaitWhile | class | BaseWait | GameEvent.SequenceActions/WaitWhile.cs:5 | 45 | методы: OnPerformAction |
