# 02. РЕЕСТРЫ: все допустимые имена в XML и семейства классов

Назначение: быстро узнать, **какие значения можно писать в XML** (`action=`, `requirement name=`, `Class`, `trigger=`, `passive_effect name=`…) и в каком C#-файле они реализованы. Номера строк — для архива 3.50 build 16.

Правила резолва имён (префиксы) — см. `00_ATLAS.md` §5. «Строковые ключи» — идентификаторо-подобные строковые литералы внутри класса (почти всегда это имена XML-атрибутов/свойств, которые класс читает) — список автоматический, может содержать и лишнее (имена ивентов, тегов).

## A. Триггеры `trigger="..."` (enum `MinEventTypes`, 115 шт.)

Колонка «XML» — сколько раз встречается в Config/*.xml; «Где вызывается в коде» — файлы, где есть `MinEventTypes.<Имя>` (там срабатывает событие или оно обрабатывается). Неизвестный trigger = исключение.

| Триггер | В XML | Файлов в коде | Где (файл×раз) |
|---|---|---|---|
| `onSelfBuffStart` | 936 | 1 | EntityBuffs.cs×1 |
| `onSelfBuffUpdate` | 1253 | 1 | EntityBuffs.cs×1 |
| `onSelfBuffFinish` | 120 | 1 | EntityBuffs.cs×1 |
| `onSelfBuffRemove` | 428 | 1 | EntityBuffs.cs×1 |
| `onSelfBuffStack` | 93 | 1 | EntityBuffs.cs×3 |
| `onSelfProgressionUpdate` | 13 | 1 | Progression.cs×1 |
| `onSelfChallengeCompleteUpdate` | 0 | 1 | ChallengeJournal.cs×1 |
| `onOtherDamagedSelf` | 66 | 2 | DynamicMusicManager.cs×1, EntityAlive.cs×1 |
| `onOtherAttackedSelf` | 20 | 2 | EntityAlive.cs×2, DynamicMusicManager.cs×1 |
| `onOtherHealedSelf` | 0 | 1 | NetPackageEntityStatChanged.cs×1 |
| `onSelfDamagedOther` | 20 | 2 | ItemActionAttack.cs×2, DynamicMusicManager.cs×1 |
| `onSelfAttackedOther` | 224 | 2 | ItemActionAttack.cs×3, DynamicMusicManager.cs×1 |
| `onSelfVehicleAttackedOther` | 2 | 1 | EntityVehicle.cs×1 |
| `onSelfHealedOther` | 0 | 1 | ItemActionUseOther.cs×1 |
| `onSelfExplosionAttackedOther` | 0 | 1 | Explosion.cs×1 |
| `onSelfExplosionDamagedOther` | 0 | 1 | Explosion.cs×1 |
| `onSelfExplosionMissEntity` | 2 | 1 | Explosion.cs×2 |
| `onSelfDamagedSelf` | 0 | 0 |  |
| `onSelfHealedSelf` | 0 | 0 |  |
| `onSelfKilledOther` | 36 | 2 | Explosion.cs×2, ItemActionAttack.cs×2 |
| `onOtherKilledSelf` | 0 | 1 | EntityBuffs.cs×1 |
| `onBlockKilledSelf` | 0 | 1 | EntityBuffs.cs×1 |
| `onSelfKilledSelf` | 0 | 1 | EntityBuffs.cs×1 |
| `onSelfDied` | 40 | 2 | DynamicMusicManager.cs×2, EntityBuffs.cs×1 |
| `onSelfPrimaryActionStart` | 5 | 5 | ItemActionOpenLootBundle.cs×2, ItemActionOpenBundle.cs×2, ItemActionEat.cs×2, ItemActionDynamicMelee.cs×1 |
| `onSelfPrimaryActionRayHit` | 42 | 2 | ItemActionRanged.cs×1, ItemActionDynamic.cs×1 |
| `onSelfPrimaryActionRayMiss` | 1 | 2 | ItemActionRanged.cs×1, ItemActionDynamicMelee.cs×1 |
| `onSelfPrimaryActionGrazeHit` | 6 | 1 | ItemActionDynamic.cs×1 |
| `onSelfPrimaryActionGrazeMiss` | 0 | 1 | ItemActionDynamic.cs×1 |
| `onSelfPrimaryActionEnd` | 1822 | 9 | ItemActionOpenLootBundle.cs×2, ItemActionOpenBundle.cs×2, ItemActionEat.cs×2, ItemActionDynamicMelee.cs×1 |
| `onSelfPrimaryActionUpdate` | 0 | 1 | MinEvent.cs×1 |
| `onSelfPrimaryActionMissEntity` | 2 | 3 | ItemActionRanged.cs×1, ItemActionDynamicMelee.cs×1, ProjectileMoveScript.cs×1 |
| `onSelfSecondaryActionStart` | 7 | 2 | ItemActionDynamicMelee.cs×1, MinEvent.cs×1 |
| `onSelfSecondaryActionRayHit` | 85 | 2 | ItemActionRanged.cs×1, ItemActionDynamic.cs×1 |
| `onSelfSecondaryActionRayMiss` | 0 | 2 | ItemActionRanged.cs×1, ItemActionDynamicMelee.cs×1 |
| `onSelfSecondaryActionGrazeHit` | 6 | 1 | ItemActionDynamic.cs×1 |
| `onSelfSecondaryActionGrazeMiss` | 0 | 1 | ItemActionDynamic.cs×1 |
| `onSelfSecondaryActionEnd` | 112 | 4 | ItemActionDynamicMelee.cs×1, MinEvent.cs×1, ItemActionUseOther.cs×1, XUiM_ItemStack.cs×1 |
| `onSelfSecondaryActionUpdate` | 0 | 1 | MinEvent.cs×1 |
| `onSelfSecondaryActionMissEntity` | 2 | 2 | ItemActionRanged.cs×1, ItemActionDynamicMelee.cs×1 |
| `onSelfAction2Start` | 0 | 1 | MinEvent.cs×1 |
| `onSelfAction2Update` | 0 | 1 | MinEvent.cs×1 |
| `onSelfAction2End` | 9 | 1 | MinEvent.cs×1 |
| `onSelfRepairBlock` | 0 | 1 | ItemActionRepair.cs×1 |
| `onSelfPlaceBlock` | 0 | 2 | ItemActionPlaceAsBlock.cs×1, BlockToolSelection.cs×1 |
| `onSelfUpgradedBlock` | 0 | 1 | ItemActionRepair.cs×1 |
| `onSelfDamagedBlock` | 6 | 1 | ItemActionAttack.cs×1 |
| `onSelfDestroyedBlock` | 0 | 1 | ItemActionAttack.cs×1 |
| `onSelfHarvestBlock` | 0 | 1 | GameUtils.cs×1 |
| `onSelfHarvestOther` | 0 | 1 | GameUtils.cs×1 |
| `onOtherEnteredRange` | 0 | 0 |  |
| `onOtherLeftRange` | 0 | 0 |  |
| `onSelfRangedBurstShotStart` | 11 | 1 | ItemActionRanged.cs×1 |
| `onSelfRangedBurstShotEnd` | 3 | 1 | ItemActionRanged.cs×1 |
| `onSelfEquipStart` | 222 | 3 | Equipment.cs×3, Hand.cs×1, DroneWeapons.cs×1 |
| `onSelfEquipChanged` | 4 | 1 | Equipment.cs×1 |
| `onSelfEquipUpdate` | 10 | 2 | Equipment.cs×1, Hand.cs×1 |
| `onSelfEquipStop` | 66 | 3 | Equipment.cs×2, Hand.cs×1, DroneWeapons.cs×1 |
| `onReloadStart` | 4 | 2 | AnimatorRangedReloadState.cs×1, Animator3PRangedReloadState.cs×1 |
| `onReloadUpdate` | 0 | 1 | AnimatorRangedReloadState.cs×1 |
| `onReloadStop` | 3 | 1 | AnimatorRangedReloadState.cs×1 |
| `onSelfFirstSpawn` | 13 | 2 | EntityPlayerLocal.cs×1, EntityAlive.cs×1 |
| `onSelfRespawn` | 2 | 2 | EntityPlayerLocal.cs×1, DynamicMusicManager.cs×1 |
| `onSelfLeaveGame` | 54 | 2 | GameManager.cs×1, DynamicMusicManager.cs×1 |
| `onSelfEnteredGame` | 158 | 2 | EntityPlayerLocal.cs×2, DynamicMusicManager.cs×1 |
| `onSelfTeleported` | 1 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfJump` | 15 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfLandJump` | 0 | 0 |  |
| `onSelfRun` | 1 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfWalk` | 1 | 1 | EntityPlayerLocal.cs×2 |
| `onSelfCrouch` | 3 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfStand` | 1 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfAimingGunStart` | 1 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfAimingGunStop` | 1 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfCrouchRun` | 2 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfCrouchWalk` | 2 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfSwimStart` | 0 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfSwimStop` | 1 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfSwimRun` | 0 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfSwimIdle` | 0 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfWaterSurface` | 8 | 1 | EntityAlive.cs×1 |
| `onSelfWaterSubmerge` | 11 | 1 | EntityAlive.cs×1 |
| `onSelfHoldingItemThrown` | 2 | 1 | ItemActionThrownWeapon.cs×1 |
| `onSelfHoldingItemCreated` | 15 | 1 | Hand.cs×1 |
| `onSelfItemCrafted` | 0 | 0 |  |
| `onSelfItemRepaired` | 0 | 0 |  |
| `onSelfItemLooted` | 0 | 0 |  |
| `onSelfItemLost` | 0 | 0 |  |
| `onSelfItemGained` | 0 | 0 |  |
| `onSelfItemSold` | 0 | 0 |  |
| `onSelfItemBought` | 0 | 0 |  |
| `onSelfItemActivate` | 18 | 4 | Equipment.cs×6, Hand.cs×4, EntityAlive.cs×2, XUiC_Radial.cs×1 |
| `onSelfItemDeactivate` | 18 | 3 | Equipment.cs×4, Hand.cs×2, XUiC_Radial.cs×1 |
| `onSelfItemJammedUse` | 2 | 1 | ItemActionRanged.cs×1 |
| `onSelfChangedView` | 6 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfFallImpact` | 13 | 1 | EntityPlayerLocal.cs×1 |
| `onProjectilePreImpact` | 5 | 1 | ProjectileMoveScript.cs×1 |
| `onProjectileImpact` | 18 | 3 | ItemClassTimeBomb.cs×2, ThrownWeaponMoveScript.cs×2, ProjectileMoveScript.cs×2 |
| `onPerkLevelChanged` | 48 | 3 | XUiC_SkillPerkLevel.cs×1, ItemActionGainSkill.cs×1, RewardSkill.cs×1 |
| `onSelfEnteredBiome` | 0 | 2 | EntityPlayerLocal.cs×1, DynamicMusicManager.cs×1 |
| `onSelfLootContainer` | 0 | 1 | LootManager.cs×2 |
| `onSelfOpenLootContainer` | 1 | 2 | LootManager.cs×4, TEFeatureStorage.cs×1 |
| `onSelfCloseLootContainer` | 1 | 1 | XUiC_LootWindow.cs×1 |
| `onSelfBiomeLootStageMaxEntered` | 0 | 1 | EntityPlayerLocal.cs×1 |
| `onSelfBiomeLootStageMaxExited` | 0 | 1 | EntityPlayerLocal.cs×1 |
| `onDismember` | 0 | 1 | EntityAlive.cs×1 |
| `onCombatEntered` | 3 | 1 | EntityAlive.cs×2 |
| `onTrackedEntityLost` | 0 | 0 |  |
| `onTreasureRadiusEntered` | 2 | 1 | ObjectiveTreasureChest.cs×1 |
| `onTreasureRadiusExited` | 1 | 1 | ObjectiveTreasureChest.cs×1 |
| `onTreasureRadiusCompleted` | 2 | 1 | ObjectiveTreasureChest.cs×3 |
| `onSelfPickupOther` | 0 | 1 | EntityAlive.cs×1 |
| `onSelfDroppedOther` | 0 | 1 | ItemClassHeldEntity.cs×1 |
| `onSelfPickedUpByOther` | 0 | 1 | EntityAlive.cs×1 |
| `COUNT` | 0 | 0 |  |

## B. Пассивные эффекты `<passive_effect name="...">` (enum `PassiveEffects`, 204 шт.)

«В XML» — число использований в Config (без комментариев); «Читает код» — файлы с `PassiveEffects.<Имя>` (это те места, где значение реально учитывается: `EffectManager.GetValue/ModifyValue`). Имя, которого нет в enum → исключение при парсинге. Если «В XML»=0 и код читает — эффект доступен моду, но ваниль его не использует.

| Пассивка | В XML | Файлов в коде | Читает код (файл×раз) |
|---|---|---|---|
| `None` | 0 | 5 | Stat.cs×3, ProgressionValue.cs×2, GameGraphManager.cs×1, ItemValue.cs×1 |
| `EntityDamage` | 331 | 6 | AutoTurretFireController.cs×1, ItemActionThrownWeapon.cs×1, ItemActionAttack.cs×1, DroneWeapons.cs×1 |
| `EntityHeal` | 0 | 0 |  |
| `BlockDamage` | 255 | 6 | AutoTurretFireController.cs×1, ItemActionThrownWeapon.cs×1, ItemActionAttack.cs×1, DroneWeapons.cs×1 |
| `BlockRepairAmount` | 0 | 0 |  |
| `DamageModifier` | 191 | 1 | ItemActionAttack.cs×2 |
| `LandClaimDamageModifier` | 1 | 1 | World.cs×1 |
| `DegradationPerUse` | 166 | 14 | ItemActionEat.cs×2, ItemActionConnectPower.cs×2, GameEvent.SequenceActions/ActionAddItemDurability.cs×2, ItemActionOpenLootBundle.cs×1 |
| `DegradationMax` | 154 | 3 | XUiM_ItemStack.cs×2, EntityDrone.cs×1, ItemValue.cs×1 |
| `MagazineSize` | 51 | 9 | ItemActionRanged.cs×5, XUiC_HUDStatBar.cs×3, AnimatorRangedReloadState.cs×1, DroneWeapons.cs×1 |
| `DamageFalloffRange` | 67 | 2 | ItemActionRanged.cs×3, AutoTurretFireController.cs×1 |
| `MaxRange` | 83 | 7 | ItemActionRanged.cs×3, DroneWeapons.cs×2, EAIApproachAndAttackTarget.cs×2, ItemActionDynamic.cs×2 |
| `BlockRange` | 44 | 1 | ItemActionDynamic.cs×1 |
| `WeaponHandling` | 75 | 1 | ItemActionRanged.cs×2 |
| `IncrementalSpreadMultiplier` | 38 | 1 | ItemActionRanged.cs×1 |
| `BurstRoundCount` | 48 | 2 | ItemActionRanged.cs×1, MiniTurretFireController.cs×1 |
| `RoundRayCount` | 5 | 4 | ItemActionRanged.cs×1, AutoTurretFireController.cs×1, DroneWeapons.cs×1, MiniTurretFireController.cs×1 |
| `RoundsPerMinute` | 51 | 3 | ItemActionRanged.cs×2, ItemActionCatapult.cs×1, MiniTurretFireController.cs×1 |
| `AttacksPerMinute` | 57 | 2 | ItemActionDynamicMelee.cs×2, AnimatorMeleeAttackState.cs×1 |
| `ExplosionBlockDamage` | 5 | 2 | ExplosionData.cs×2, Explosion.cs×1 |
| `ExplosionEntityDamage` | 5 | 2 | ExplosionData.cs×2, Explosion.cs×1 |
| `ExplosionRadius` | 0 | 1 | Explosion.cs×2 |
| `ExplosionIncomingDamage` | 3 | 1 | Explosion.cs×1 |
| `ModSlots` | 232 | 1 | ItemValue.cs×1 |
| `ModPowerBonus` | 190 | 1 | EffectManager.cs×3 |
| `SpreadMultiplierHip` | 13 | 1 | ItemActionRanged.cs×1 |
| `SpreadMultiplierAiming` | 41 | 1 | ItemActionRanged.cs×1 |
| `SpreadMultiplierRunning` | 26 | 1 | ItemActionRanged.cs×1 |
| `SpreadMultiplierWalking` | 29 | 1 | ItemActionRanged.cs×1 |
| `SpreadMultiplierCrouching` | 28 | 1 | ItemActionRanged.cs×1 |
| `SpreadMultiplierIdle` | 12 | 1 | ItemActionRanged.cs×1 |
| `SpreadDegreesVertical` | 52 | 4 | ItemActionRanged.cs×2, EntityPlayerLocal.cs×2, MiniTurretFireController.cs×2, AutoTurretFireController.cs×1 |
| `SpreadDegreesHorizontal` | 52 | 4 | ItemActionRanged.cs×2, EntityPlayerLocal.cs×2, MiniTurretFireController.cs×2, AutoTurretFireController.cs×1 |
| `KickDegreesVerticalMin` | 35 | 1 | EntityPlayerLocal.cs×1 |
| `KickDegreesHorizontalMin` | 35 | 1 | EntityPlayerLocal.cs×1 |
| `KickDegreesVerticalMax` | 35 | 1 | EntityPlayerLocal.cs×1 |
| `KickDegreesHorizontalMax` | 35 | 1 | EntityPlayerLocal.cs×1 |
| `SphereCastRadius` | 2 | 0 |  |
| `GrazeDamageMultiplier` | 1 | 1 | ItemActionDynamic.cs×1 |
| `GrazeStaminaMultiplier` | 0 | 1 | ItemActionDynamicMelee.cs×1 |
| `GeneralDamageResist` | 17 | 1 | EntityAlive.cs×1 |
| `PhysicalDamageResist` | 156 | 4 | Equipment.cs×2, XUiM_PlayerDefense.cs×2, XUiC_CharacterFrameWindow.cs×1, ItemValue.cs×1 |
| `PhysicalDamageResistMax` | 0 | 0 |  |
| `ElementalDamageResist` | 136 | 3 | Equipment.cs×1, XUiM_PlayerDefense.cs×1, ItemValue.cs×1 |
| `ElementalDamageResistMax` | 0 | 0 |  |
| `HypothermalResist` | 33 | 1 | PlayerEntityStats.cs×1 |
| `HyperthermalResist` | 24 | 1 | PlayerEntityStats.cs×1 |
| `FallDamageReduction` | 0 | 1 | EntityPlayerLocal.cs×1 |
| `Tier` | 0 | 0 |  |
| `LightIntensity` | 2 | 1 | Vehicle.cs×1 |
| `VehicleFuelMaxPer` | 1 | 1 | Vehicle.cs×1 |
| `VehicleFuelUsePer` | 10 | 1 | Vehicle.cs×1 |
| `VehicleVelocityMaxPer` | 6 | 1 | Vehicle.cs×1 |
| `VehicleMotorTorquePer` | 6 | 1 | Vehicle.cs×1 |
| `VehicleCarryCapacity` | 0 | 0 |  |
| `VehicleEntityDamage` | 3 | 1 | Vehicle.cs×1 |
| `VehicleBlockDamage` | 3 | 1 | Vehicle.cs×1 |
| `VehicleSelfDamage` | 2 | 1 | Vehicle.cs×1 |
| `VehicleStrongSelfDamage` | 2 | 1 | Vehicle.cs×1 |
| `VehicleSeats` | 1 | 1 | Vehicle.cs×1 |
| `VehicleTankSize` | 0 | 0 |  |
| `VehicleHopStrength` | 0 | 0 |  |
| `VehiclePlayerStaminaDrainRate` | 0 | 0 |  |
| `BatteryMaxLoadInVolts` | 0 | 0 |  |
| `BatteryDischargeTimeInMinutes` | 0 | 0 |  |
| `DistractionResistance` | 1 | 1 | EntityAlive.cs×2 |
| `DistractionRadius` | 2 | 1 | EntityItem.cs×1 |
| `DistractionLifetime` | 2 | 1 | EntityItem.cs×1 |
| `DistractionStrength` | 2 | 1 | EntityItem.cs×1 |
| `DistractionEatTicks` | 0 | 1 | EntityItem.cs×1 |
| `ProjectileGravity` | 0 | 2 | ThrownWeaponMoveScript.cs×1, ProjectileMoveScript.cs×1 |
| `ProjectileVelocity` | 23 | 2 | ThrownWeaponMoveScript.cs×1, ProjectileMoveScript.cs×1 |
| `ProjectileStickChance` | 9 | 1 | ProjectileMoveScript.cs×2 |
| `RecipeTagUnlocked` | 170 | 1 | Recipe.cs×1 |
| `JunkTurretActiveRange` | 1 | 1 | EntityTurret.cs×1 |
| `JunkTurretActiveCount` | 2 | 1 | EntityTurret.cs×1 |
| `EconomicValue` | 0 | 1 | XUiM_Trader.cs×2 |
| `LockPickTime` | 3 | 1 | TEFeatureLockPickable.cs×1 |
| `LockPickBreakChance` | 4 | 1 | TEFeatureLockPickable.cs×1 |
| `LootProb` | 129 | 1 | LootContainer.cs×4 |
| `LootDropProb` | 7 | 1 | EntityAlive.cs×1 |
| `LootQuantity` | 19 | 1 | LootContainer.cs×1 |
| `Tracking` | 5 | 2 | MapObjectAnimal.cs×1, NavObject.cs×1 |
| `AttributeLevel` | 16 | 2 | Progression.cs×2, ProgressionValue.cs×1 |
| `SkillLevel` | 4 | 2 | Progression.cs×2, ProgressionValue.cs×1 |
| `PerkLevel` | 6 | 2 | Progression.cs×2, ProgressionValue.cs×1 |
| `SkillExpGain` | 0 | 1 | Progression.cs×1 |
| `PlayerExpGain` | 24 | 3 | XUiM_Quest.cs×2, XUiC_QuestTurnInRewardsWindow.cs×1, Progression.cs×1 |
| `NoiseMultiplier` | 45 | 1 | PlayerStealth.cs×2 |
| `LightMultiplier` | 5 | 1 | PlayerStealth.cs×1 |
| `CraftingTime` | 19 | 2 | XUiM_Recipes.cs×1, ItemActionEntryRepair.cs×1 |
| `CraftingTier` | 69 | 1 | Recipe.cs×1 |
| `CraftingOutputCount` | 0 | 1 | XUiM_Recipes.cs×1 |
| `ActiveCraftingSlots` | 0 | 0 |  |
| `CraftingSlots` | 0 | 0 |  |
| `CraftingSmeltTime` | 1 | 1 | TileEntityWorkstation.cs×2 |
| `ExpDeficitMaxPercentage` | 3 | 1 | Progression.cs×3 |
| `ExpDeficitPerDeathPercentage` | 3 | 1 | Progression.cs×2 |
| `CarryCapacity` | 17 | 2 | EntityPlayer.cs×1, Twitch/TwitchAction.cs×1 |
| `BagSize` | 4 | 1 | EntityPlayer.cs×2 |
| `RepairTime` | 0 | 0 |  |
| `RepairAmount` | 0 | 1 | ItemActionEntryRepair.cs×1 |
| `ReloadSpeedMultiplier` | 58 | 2 | AvatarMultiBodyController.cs×1, LegacyAvatarController.cs×1 |
| `WaterRegenRate` | 0 | 0 |  |
| `HealthMax` | 188 | 2 | PlayerEntityStats.cs×2, EntityStats.cs×2 |
| `HealthChangeOT` | 35 | 2 | PlayerEntityStats.cs×3, EntityStats.cs×2 |
| `HealthGain` | 0 | 2 | PlayerEntityStats.cs×1, EntityStats.cs×1 |
| `HealthLoss` | 6 | 2 | PlayerEntityStats.cs×1, EntityStats.cs×1 |
| `HealthMaxBlockage` | 21 | 1 | PlayerEntityStats.cs×1 |
| `StaminaMax` | 14 | 1 | PlayerEntityStats.cs×2 |
| `StaminaChangeOT` | 137 | 1 | PlayerEntityStats.cs×2 |
| `StaminaGain` | 0 | 1 | PlayerEntityStats.cs×1 |
| `StaminaLoss` | 106 | 6 | PlayerEntityStats.cs×1, EntityPlayerLocal.cs×1, ItemActionThrownWeapon.cs×1, ItemActionDynamicMelee.cs×1 |
| `StaminaMaxBlockage` | 14 | 1 | PlayerEntityStats.cs×1 |
| `FoodMax` | 1 | 1 | PlayerEntityStats.cs×2 |
| `FoodChangeOT` | 8 | 1 | PlayerEntityStats.cs×1 |
| `FoodGain` | 0 | 1 | PlayerEntityStats.cs×1 |
| `FoodLoss` | 0 | 1 | PlayerEntityStats.cs×1 |
| `FoodLossPerHealthPointLost` | 0 | 0 |  |
| `FoodLossPerStaminaPointGained` | 18 | 1 | Stat.cs×1 |
| `FoodLossPerHealthPointGained` | 3 | 1 | Stat.cs×1 |
| `FoodMaxBlockage` | 0 | 1 | PlayerEntityStats.cs×1 |
| `WaterMax` | 2 | 1 | PlayerEntityStats.cs×2 |
| `WaterChangeOT` | 15 | 1 | PlayerEntityStats.cs×1 |
| `WaterGain` | 0 | 1 | PlayerEntityStats.cs×1 |
| `WaterLoss` | 0 | 1 | PlayerEntityStats.cs×1 |
| `WaterLossPerHealthPointGained` | 2 | 1 | Stat.cs×1 |
| `WaterLossPerStaminaPointGained` | 19 | 1 | Stat.cs×1 |
| `WaterMaxBlockage` | 0 | 1 | PlayerEntityStats.cs×1 |
| `CoreTempChangeOT` | 0 | 0 |  |
| `CoreTempGain` | 0 | 0 |  |
| `CoreTempLoss` | 0 | 0 |  |
| `JumpStrength` | 44 | 3 | EntityPlayer.cs×1, EntityPlayerLocal.cs×1, EntityAlive.cs×1 |
| `WalkSpeed` | 48 | 3 | EntityAlive.cs×4, EntityPlayer.cs×2, EntityHuman.cs×2 |
| `RunSpeed` | 65 | 3 | EntityAlive.cs×3, EntityPlayer.cs×1, EntityHuman.cs×1 |
| `CrouchSpeed` | 22 | 3 | EntityAlive.cs×2, EntityPlayer.cs×1, EntityHuman.cs×1 |
| `Mobility` | 54 | 1 | EntityPlayerLocal.cs×1 |
| `LandMineImmunity` | 0 | 1 | BlockMine.cs×1 |
| `ScavengingTime` | 4 | 2 | XUiC_LootWindowGroup.cs×1, XUiC_BagStorageWindowGroup.cs×1 |
| `ScavengingTier` | 0 | 0 |  |
| `ScavengingItemCount` | 0 | 0 |  |
| `HarvestCount` | 98 | 1 | GameUtils.cs×2 |
| `ScrappingTime` | 1 | 1 | ItemActionEntryScrap.cs×1 |
| `DismemberSelfChance` | 2 | 1 | EntityAlive.cs×1 |
| `DismemberChance` | 23 | 1 | ItemAction.cs×1 |
| `TreasureRadius` | 0 | 6 | ObjectiveTreasureChest.cs×7, XUiC_CompassWindow.cs×2, Quest.cs×1, XUiC_QuestEntry.cs×1 |
| `TreasureBlocksPerReduction` | 2 | 1 | ObjectiveTreasureChest.cs×3 |
| `BreathHoldDuration` | 0 | 0 |  |
| `BarteringBuying` | 12 | 1 | XUiM_Trader.cs×1 |
| `BarteringSelling` | 9 | 1 | XUiM_Trader.cs×1 |
| `SecretStash` | 0 | 1 | XUiC_TraderWindow.cs×1 |
| `LootTier` | 0 | 0 |  |
| `HeatGain` | 0 | 0 |  |
| `MovementFactorMultiplier` | 0 | 2 | BlockDamage.cs×1, EntityAlive.cs×1 |
| `QuestBonusItemReward` | 1 | 1 | RewardItem.cs×1 |
| `QuestRewardOptionCount` | 0 | 2 | XUiC_QuestTurnInRewardsWindow.cs×1, XUiM_Quest.cs×1 |
| `QuestRewardChoiceCount` | 1 | 2 | XUiC_QuestTurnInRewardsWindow.cs×4, XUiC_QuestRewardsWindow.cs×1 |
| `GameStage` | 0 | 1 | EntityPlayer.cs×3 |
| `TraderStage` | 2 | 1 | EntityPlayer.cs×1 |
| `LootStage` | 16 | 1 | EntityPlayer.cs×2 |
| `LootStageMax` | 0 | 2 | EntityPlayer.cs×1, EntityPlayerLocal.cs×1 |
| `DamageBonus` | 13 | 1 | EntityAlive.cs×1 |
| `InternalDamageModifier` | 16 | 1 | ItemActionAttack.cs×1 |
| `TargetArmor` | 66 | 2 | Equipment.cs×1, ItemValue.cs×1 |
| `FallingBlockDamage` | 1 | 2 | EntityFallingBlock.cs×1, EntityFallingBlocks.cs×1 |
| `SilenceBlockSteps` | 2 | 1 | EntityAlive.cs×1 |
| `TrackDistance` | 1 | 2 | HasTrackedEntity.cs×1, NavObject.cs×1 |
| `HealthSteal` | 0 | 1 | EntityAlive.cs×1 |
| `TurretWakeUp` | 1 | 1 | AutoTurretFireController.cs×1 |
| `ElectricalTrapXP` | 1 | 2 | EntityBuffs.cs×1, EntityAlive.cs×1 |
| `TrapDoorTriggerDelay` | 1 | 1 | BlockTrapDoor.cs×1 |
| `LandMineTriggerDelay` | 2 | 1 | BlockMine.cs×2 |
| `TrapIncomingDamage` | 1 | 1 | BlockMine.cs×3 |
| `BlockPickup` | 4 | 1 | Block.cs×5 |
| `HeadShotOnly` | 2 | 1 | EntityAlive.cs×1 |
| `NegateDamageSelf` | 2 | 1 | EntityAlive.cs×1 |
| `NegateDamageOther` | 1 | 1 | EntityAlive.cs×1 |
| `DisableItem` | 5 | 13 | ItemActionThrowAway.cs×2, ItemActionOpenLootBundle.cs×1, ItemActionRepair.cs×1, ItemActionPlaceAsBlock.cs×1 |
| `DisableLoot` | 1 | 2 | XUiC_LootWindowGroup.cs×1, XUiC_BagStorageWindowGroup.cs×1 |
| `NoVehicle` | 2 | 1 | EntityVehicle.cs×1 |
| `FlipControls` | 1 | 2 | EntityVehicle.cs×1, EntityPlayerLocal.cs×1 |
| `CelebrationKill` | 2 | 1 | EntityAlive.cs×1 |
| `ShuffledBackpack` | 2 | 2 | XUiC_Backpack.cs×1, XUiM_PlayerInventory.cs×1 |
| `EnemySearchDuration` | 9 | 1 | EntityAlive.cs×1 |
| `TwitchViewerPointRate` | 2 | 1 | Twitch/TwitchViewerData.cs×3 |
| `TwitchSpawnMultiplier` | 1 | 1 | GameEvent.SequenceActions/ActionBaseSpawn.cs×2 |
| `TwitchAddCooldown` | 0 | 1 | Twitch/TwitchManager.cs×1 |
| `TwitchAddPimpPot` | 1 | 1 | Twitch/TwitchManager.cs×1 |
| `InfiniteAmmo` | 1 | 1 | ItemActionRanged.cs×1 |
| `NoTimeDisplay` | 1 | 3 | XUiC_CompassWindow.cs×3, AudioObject.cs×2, XUiC_MapStats.cs×1 |
| `DisableGameEventNotify` | 1 | 2 | GameEvent.SequenceActions/ActionPlaySound.cs×1, Twitch/TwitchManager.cs×1 |
| `NoTrader` | 1 | 1 | EntityAlive.cs×1 |
| `DisableMovement` | 1 | 1 | EntityPlayerLocal.cs×1 |
| `ExperienceGain` | 2 | 2 | EntityPlayer.cs×1, GameManager.cs×1 |
| `CriticalChance` | 0 | 3 | ThrownWeaponMoveScript.cs×1, ItemActionDynamic.cs×1, ProjectileMoveScript.cs×1 |
| `BuffProcChance` | 8 | 3 | ItemAction.cs×1, Explosion.cs×1, ItemActionAttack.cs×1 |
| `BuffBlink` | 166 | 1 | XUiC_BuffPopoutList.cs×1 |
| `BuffResistance` | 161 | 2 | EntityBuffs.cs×1, ItemValue.cs×1 |
| `CraftingIngredientCount` | 570 | 11 | XUiC_RecipeTrackerIngredientsList.cs×2, Recipe.cs×2, XUiC_IngredientList.cs×1, ItemActionEntryCraft.cs×1 |
| `EntityPenetrationCount` | 12 | 5 | ItemActionRanged.cs×1, AutoTurretFireController.cs×1, ItemActionDynamicMelee.cs×1, DroneWeapons.cs×1 |
| `BlockPenetrationFactor` | 6 | 4 | ItemActionRanged.cs×1, AutoTurretFireController.cs×1, DroneWeapons.cs×1, MiniTurretFireController.cs×1 |
| `JunkDroneModCooldown` | 2 | 1 | DroneWeapons.cs×1 |
| `HeadshotDamageModifier` | 11 | 1 | ItemActionAttack.cs×1 |
| `Count` | 0 | 4 | MinEffectGroup.cs×2, XUiM_PlayerBuffs.cs×2, MinEffectController.cs×2, ExplosionData.cs×1 |

## C. Действия triggered_effect (`action="..."`)

- Базовый класс: `MinEventActionBase`; в XML задаётся как `<triggered_effect trigger=".." action="Имя" ...>` → класс `MinEventAction`+Имя (MinEventActionBase.ParseAction, строка ~57). Неизвестное имя: пропуск + лог `Unable to find class`.


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `AddBuff` | MinEventActionAddBuff | MinEventActionAddBuff.cs:9 | MinEventActionBuffModifierBase | duration |
| `AddChatMessage` | MinEventActionAddChatMessage | MinEventActionAddChatMessage.cs:4 | MinEventActionTargetedBase | message, message_key |
| `AddHealth` | MinEventActionAddHealth | MinEventActionAddHealth.cs:4 | MinEventActionTargetedBase | health, show_splatter |
| `AddOrRemoveBuff` | MinEventActionAddOrRemoveBuff | MinEventActionAddOrRemoveBuff.cs:3 | MinEventActionAddBuff |  |
| `AddPart` | MinEventActionAddPart | MinEventActionAddPart.cs:5 | MinEventActionTargetedBase | _EMISSION, colorTint, localPos, localRot, parentTransform, part, prefab |
| `AddPartFPV` | MinEventActionAddPartFPV | MinEventActionAddPartFPV.cs:3 | MinEventActionAddPart |  |
| `AddPartTPV` | MinEventActionAddPartTPV | MinEventActionAddPartTPV.cs:3 | MinEventActionAddPart |  |
| `AddProgressionLevel` | MinEventActionAddProgressionLevel | MinEventActionAddProgressionLevel.cs:10 | MinEventActionTargetedBase | Magazine, level, progression_name, show_message |
| `AltSounds` | MinEventActionAltSounds | MinEventActionAltSounds.cs:5 | MinEventActionTargetedBase | enabled |
| `AnimatorFireTrigger` | MinEventActionAnimatorFireTrigger | MinEventActionAnimatorFireTrigger.cs:4 | MinEventActionTargetedBase | property |
| `AnimatorResetTrigger` | MinEventActionAnimatorResetTrigger | MinEventActionAnimatorResetTrigger.cs:4 | MinEventActionTargetedBase | property |
| `AnimatorSetBool` | MinEventActionAnimatorSetBool | MinEventActionAnimatorSetBool.cs:4 | MinEventActionTargetedBase | property, value |
| `AnimatorSetFloat` | MinEventActionAnimatorSetFloat | MinEventActionAnimatorSetFloat.cs:4 | MinEventActionTargetedBase | property, value |
| `AnimatorSetInt` | MinEventActionAnimatorSetInt | MinEventActionAnimatorSetInt.cs:4 | MinEventActionTargetedBase | property, value |
| `AnimatorSetWalkType` | MinEventActionAnimatorSetWalkType | MinEventActionAnimatorSetWalkType.cs:4 | MinEventActionTargetedBase | value |
| `AttachParticleEffectToEntity` | MinEventActionAttachParticleEffectToEntity | MinEventActionAttachParticleEffectToEntity.cs:6 | MinEventActionTargetedBase | Item, LOD0, Ptl_, Spine1, body, local_offset, local_rotation, oneshot, parent_transform, particle, shape_mesh, sound, torso, usePassedInTransform |
| `AttachPrefabToEntity` | MinEventActionAttachPrefabToEntity | MinEventActionAttachPrefabToEntity.cs:5 | MinEventActionTargetedBase | local_offset, local_rotation, local_scale, parent_transform, prefab, tempPrefab_ |
| `AttachPrefabToHeldItem` | MinEventActionAttachPrefabToHeldItem | MinEventActionAttachPrefabToHeldItem.cs:5 | MinEventActionBase | InactiveItems, local_offset, local_rotation, parent_transform, prefab, tempMod_ |
| `AwardChallenge` | MinEventActionAwardChallenge | MinEventActionAwardChallenge.cs:4 | MinEventActionTargetedBase | challenge_stat, count |
| `AwardQuestStat` | MinEventActionAwardQuestStat | MinEventActionAwardQuestStat.cs:4 | MinEventActionTargetedBase | count, stat |
| `BuffModifierBase` | MinEventActionBuffModifierBase | MinEventActionBuffModifierBase.cs:4 | MinEventActionTargetedBase | Buffs.xml, buff, buffs, false, fireOneBuff, weight, weights |
| `CVarLogValue` | MinEventActionCVarLogValue | MinEventActionCVarLogValue.cs:4 | MinEventActionTargetedBase | cvar |
| `CallGameEvent` | MinEventActionCallGameEvent | MinEventActionCallGameEvent.cs:4 | MinEventActionTargetedBase | allow_client_call, event, sequence_link |
| `Damage` | MinEventActionDamage | MinEventActionDamage.cs:4 | MinEventActionTargetedBase | amount |
| `Explode` | MinEventActionExplode | MinEventActionExplode.cs:6 | MinEventActionTargetedBase | blast_power, block_damage, block_radius, block_tags, damage_type, entity_damage, entity_radius |
| `FadeOutSound` | MinEventActionFadeOutSound | MinEventActionFadeOutSound.cs:4 | MinEventActionSoundBase |  |
| `GetBuffDuration` | MinEventActionGetBuffDuration | MinEventActionGetBuffDuration.cs:4 | MinEventActionTargetedBase | reference |
| `GiveExp` | MinEventActionGiveExp | MinEventActionGiveExp.cs:4 | MinEventActionTargetedBase | exp, experience |
| `GiveSkillExp` | MinEventActionGiveSkillExp | MinEventActionGiveSkillExp.cs:4 | MinEventActionTargetedBase | experience, level_percentage, skill |
| `LogItemData` | MinEventActionLogItemData | MinEventActionLogItemData.cs:3 | MinEventActionBase |  |
| `LogMessage` | MinEventActionLogMessage | MinEventActionLogMessage.cs:4 | MinEventActionBase | message |
| `ModifyCVar` | MinEventActionModifyCVar | MinEventActionModifyCVar.cs:6 | MinEventActionTargetedBase | cvar, operation, randomfloat, randomint, seed_type, value |
| `ModifyScreenEffect` | MinEventActionModifyScreenEffect | MinEventActionModifyScreenEffect.cs:4 | MinEventActionBase | effect_name, fade, intensity |
| `ModifyStat` | MinEventActionModifyStat | MinEventActionModifyStat.cs:4 | MinEventActionTargetedBase | health, operation, stamina, stat, value, water |
| `ModifyStats` | MinEventActionModifyStats | MinEventActionModifyStats.cs:6 | MinEventActionTargetedBase | food, health, max, modifiedmax, operation, stamina, stat, value, value_type, water |
| `PinToolbeltMessage` | MinEventActionPinToolbeltMessage | MinEventActionPinToolbeltMessage.cs:4 | MinEventActionBase | message_key |
| `PlaySound` | MinEventActionPlaySound | MinEventActionPlaySound.cs:5 | MinEventActionSoundBase |  |
| `Ragdoll` | MinEventActionRagdoll | MinEventActionRagdoll.cs:5 | MinEventActionTargetedBase | duration, force, massScale, scaleY |
| `Rage` | MinEventActionRage | MinEventActionRage.cs:4 | MinEventActionTargetedBase | enabled, speed, time |
| `RefreshPerks` | MinEventActionRefreshPerks | MinEventActionRefreshPerks.cs:4 | MinEventActionBase | attribute |
| `RemoveAllNegativeBuffs` | MinEventActionRemoveAllNegativeBuffs | MinEventActionRemoveAllNegativeBuffs.cs:3 | MinEventActionTargetedBase |  |
| `RemoveBuff` | MinEventActionRemoveBuff | MinEventActionRemoveBuff.cs:3 | MinEventActionBuffModifierBase |  |
| `RemoveCVar` | MinEventActionRemoveCVar | MinEventActionRemoveCVar.cs:4 | MinEventActionTargetedBase | cvar |
| `RemovePart` | MinEventActionRemovePart | MinEventActionRemovePart.cs:4 | MinEventActionTargetedBase | part |
| `RemoveParticleEffectFromEntity` | MinEventActionRemoveParticleEffectFromEntity | MinEventActionRemoveParticleEffectFromEntity.cs:4 | MinEventActionTargetedBase | Ptl_, particle |
| `RemovePrefabFromEntity` | MinEventActionRemovePrefabFromEntity | MinEventActionRemovePrefabFromEntity.cs:5 | MinEventActionTargetedBase | parent_transform, prefab, prefab_name, tempPrefab_ |
| `RemoveToolbeltMessage` | MinEventActionRemoveToolbeltMessage | MinEventActionRemoveToolbeltMessage.cs:4 | MinEventActionBase | message_key |
| `ResetHeldItem` | MinEventActionResetHeldItem | MinEventActionResetHeldItem.cs:3 | MinEventActionTargetedBase |  |
| `ResetProgression` | MinEventActionResetProgression | MinEventActionResetProgression.cs:5 | MinEventActionTargetedBase | reset_books, reset_crafting, reset_levels, reset_skills |
| `SetAudioMixerState` | MinEventActionSetAudioMixerState | MinEventActionSetAudioMixerState.cs:5 | MinEventActionTargetedBase | enabled, state |
| `SetBigHead` | MinEventActionSetBigHead | MinEventActionSetBigHead.cs:4 | MinEventActionTargetedBase | enabled, instant |
| `SetDancing` | MinEventActionSetDancing | MinEventActionSetDancing.cs:4 | MinEventActionTargetedBase | enabled |
| `SetHeadSize` | MinEventActionSetHeadSize | MinEventActionSetHeadSize.cs:4 | MinEventActionTargetedBase | size |
| `SetHeldItemJammed` | MinEventActionSetHeldItemJammed | MinEventActionSetHeldItemJammed.cs:3 | MinEventActionBase |  |
| `SetItemInSlot` | MinEventActionSetItemInSlot | MinEventActionSetItemInSlot.cs:5 | MinEventActionTargetedBase | equip_slot, item_name |
| `SetItemMetaFloat` | MinEventActionSetItemMetaFloat | MinEventActionSetItemMetaFloat.cs:4 | MinEventActionBase | change, key, relative |
| `SetNavObject` | MinEventActionSetNavObject | MinEventActionSetNavObject.cs:4 | MinEventActionTargetedBase | add, cvar_to_text, nav_object, sprite, text |
| `SetOverrideLoot` | MinEventActionSetOverrideLoot | MinEventActionSetOverrideLoot.cs:4 | MinEventActionTargetedBase | items |
| `SetPartActive` | MinEventActionSetPartActive | MinEventActionSetPartActive.cs:4 | MinEventActionBase | active, part |
| `SetPitch` | MinEventActionSetPitch | MinEventActionSetPitch.cs:4 | MinEventActionTargetedBase | pitch |
| `SetProgressionLevel` | MinEventActionSetProgressionLevel | MinEventActionSetProgressionLevel.cs:9 | MinEventActionTargetedBase | Book, Learn, level, progression_name |
| `SetScale` | MinEventActionSetScale | MinEventActionSetScale.cs:4 | MinEventActionTargetedBase | scale |
| `SetTransformActive` | MinEventActionSetTransformActive | MinEventActionSetTransformActive.cs:5 | MinEventActionBase | active, parent_transform, transform_path |
| `SetTransformChildrenActive` | MinEventActionSetTransformChildrenActive | MinEventActionSetTransformChildrenActive.cs:5 | MinEventActionBase | active, parent_transform, transform_path |
| `SetTwitchCooldown` | MinEventActionSetTwitchCooldown | MinEventActionSetTwitchCooldown.cs:4 | MinEventActionTargetedBase | state |
| `SetTwitchProgressionDisabled` | MinEventActionSetTwitchProgressionDisabled | MinEventActionSetTwitchProgressionDisabled.cs:5 | MinEventActionTargetedBase | disabled |
| `ShakeCamera` | MinEventActionShakeCamera | MinEventActionShakeCamera.cs:6 | MinEventActionTargetedBase | shake_amplitude, shake_speed, shake_time |
| `ShowToolbeltMessage` | MinEventActionShowToolbeltMessage | MinEventActionShowToolbeltMessage.cs:4 | MinEventActionTargetedBase | message, message_key, show_immediately, sound |
| `SoundBase` | MinEventActionSoundBase | MinEventActionSoundBase.cs:3 | MinEventActionTargetedBase | Female, Male, loop, play_at_self, play_in_head, silent_on_equip, sound, soundGroup, toggle_dms |
| `StopSound` | MinEventActionStopSound | MinEventActionStopSound.cs:5 | MinEventActionSoundBase |  |
| `TargetedBase` | MinEventActionTargetedBase | MinEventActionTargetedBase.cs:5 | MinEventActionBase | ally, enemy, party, range, target, target_tags |
| `UnregisterSequenceLink` | MinEventActionUnregisterSequenceLink | MinEventActionUnregisterSequenceLink.cs:4 | MinEventActionTargetedBase | sequence_link |

- Общие ключи промежуточной базы `MinEventActionAddBuff` (MinEventActionAddBuff.cs:9): duration
- Общие ключи промежуточной базы `MinEventActionAddPart` (MinEventActionAddPart.cs:5): _EMISSION, colorTint, localPos, localRot, parentTransform, part, prefab
- Общие ключи промежуточной базы `MinEventActionBuffModifierBase` (MinEventActionBuffModifierBase.cs:4): Buffs.xml, buff, buffs, false, fireOneBuff, weight, weights
- Общие ключи промежуточной базы `MinEventActionSoundBase` (MinEventActionSoundBase.cs:3): Female, Male, loop, play_at_self, play_in_head, silent_on_equip, sound, soundGroup, toggle_dms
- Общие ключи промежуточной базы `MinEventActionTargetedBase` (MinEventActionTargetedBase.cs:5): ally, enemy, party, range, target, target_tags
- Ключи базового `MinEventActionBase` (MinEventActionBase.cs:6): MinEventAction, action, delay, trigger

## D. Требования (`<requirement name="..."/>`)

- Базовый класс: `RequirementBase`; в XML задаётся как `<requirement name="Класс" .../>` — **точное имя C#-класса** (Type.GetType, без префикса!); `!Имя` инвертирует; неизвестное — молча отбрасывается (RequirementBase.cs:~147).


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `ArmorGroupCount` | ArmorGroupCount | ArmorGroupCount.cs:5 | TargetedCompareRequirementBase | group_name |
| `ArmorGroupLowestQuality` | ArmorGroupLowestQuality | ArmorGroupLowestQuality.cs:5 | TargetedCompareRequirementBase | group_name |
| `BlockHasTags` | BlockHasTags | BlockHasTags.cs:5 | TargetedCompareRequirementBase | has_all_tags, tags |
| `BlockStandingOn` | BlockStandingOn | BlockStandingOn.cs:5 | TargetedCompareRequirementBase | has_all_tags, tags |
| `BurstRoundCount` | BurstRoundCount | BurstRoundCount.cs:3 | TargetedCompareRequirementBase |  |
| `CVarCompare` | CVarCompare | CVarCompare.cs:5 | TargetedCompareRequirementBase | cvar |
| `CatapultStrainAmount` | CatapultStrainAmount | CatapultStrainAmount.cs:3 | TargetedCompareRequirementBase |  |
| `CompareItemMetaFloat` | CompareItemMetaFloat | CompareItemMetaFloat.cs:4 | TargetedCompareRequirementBase | key |
| `CompareLightLevel` | CompareLightLevel | CompareLightLevel.cs:3 | TargetedCompareRequirementBase |  |
| `EntityHasMovementTag` | EntityHasMovementTag | EntityHasMovementTag.cs:4 | TargetedCompareRequirementBase | has_all_tags, tags |
| `EntityHasStanceTag` | EntityHasStanceTag | EntityHasStanceTag.cs:3 | TargetedCompareRequirementBase | has_all_tags, tags |
| `EntityTagCompare` | EntityTagCompare | EntityTagCompare.cs:4 | TargetedCompareRequirementBase | has_all_tags, tags |
| `GameStatBool` | GameStatBool | GameStatBool.cs:5 | RequirementBase | gamestat |
| `GameStatFloat` | GameStatFloat | GameStatFloat.cs:5 | TargetedCompareRequirementBase | gamestat |
| `GameStatInt` | GameStatInt | GameStatInt.cs:5 | TargetedCompareRequirementBase | gamestat |
| `HasAttachedPrefab` | HasAttachedPrefab | HasAttachedPrefab.cs:6 | TargetedCompareRequirementBase | parent_transform, prefab, prefab_name, tempPrefab_ |
| `HasBuff` | HasBuff | HasBuff.cs:5 | TargetedCompareRequirementBase | buff |
| `HasParticle` | HasParticle | HasParticle.cs:4 | TargetedCompareRequirementBase | particle |
| `HasTrackedEntity` | HasTrackedEntity | HasTrackedEntity.cs:6 | TargetedCompareRequirementBase | has_all_tags, tags |
| `HitLocation` | HitLocation | HitLocation.cs:5 | TargetedCompareRequirementBase | body_parts |
| `HoldingItemBroken` | HoldingItemBroken | HoldingItemBroken.cs:3 | TargetedCompareRequirementBase |  |
| `HoldingItemHasTags` | HoldingItemHasTags | HoldingItemHasTags.cs:5 | TargetedCompareRequirementBase | has_all_tags, tags |
| `InBiome` | InBiome | InBiome.cs:5 | TargetedCompareRequirementBase | biome |
| `InSafeZone` | InSafeZone | InSafeZone.cs:4 | TargetedCompareRequirementBase |  |
| `IsAlive` | IsAlive | IsAlive.cs:4 | TargetedCompareRequirementBase |  |
| `IsAlly` | IsAlly | IsAlly.cs:3 | TargetedCompareRequirementBase |  |
| `IsAttachedToEntity` | IsAttachedToEntity | IsAttachedToEntity.cs:4 | TargetedCompareRequirementBase |  |
| `IsBloodMoon` | IsBloodMoon | IsBloodMoon.cs:4 | TargetedCompareRequirementBase |  |
| `IsCorpse` | IsCorpse | IsCorpse.cs:4 | TargetedCompareRequirementBase |  |
| `IsDay` | IsDay | IsDay.cs:4 | TargetedCompareRequirementBase |  |
| `IsDayNumber` | IsDayNumber | IsDayNumber.cs:3 | TargetedCompareRequirementBase |  |
| `IsEquipped` | IsEquipped | IsEquipped.cs:3 | TargetedCompareRequirementBase |  |
| `IsFPV` | IsFPV | IsFPV.cs:3 | TargetedCompareRequirementBase |  |
| `IsHeldItem` | IsHeldItem | IsHeldItem.cs:4 | TargetedCompareRequirementBase |  |
| `IsIndoors` | IsIndoors | IsIndoors.cs:4 | TargetedCompareRequirementBase |  |
| `IsInstigator` | IsInstigator | IsInstigator.cs:3 | TargetedCompareRequirementBase |  |
| `IsItemActive` | IsItemActive | IsItemActive.cs:3 | TargetedCompareRequirementBase |  |
| `IsLocalPlayer` | IsLocalPlayer | IsLocalPlayer.cs:3 | TargetedCompareRequirementBase |  |
| `IsLookingAtBlock` | IsLookingAtBlock | IsLookingAtBlock.cs:3 | RequirementBase | has_all_tags, tags |
| `IsLookingAtEntity` | IsLookingAtEntity | IsLookingAtEntity.cs:3 | IsLookingAtBlock | has_all_tags, tags |
| `IsMale` | IsMale | IsMale.cs:4 | TargetedCompareRequirementBase |  |
| `IsNight` | IsNight | IsNight.cs:4 | TargetedCompareRequirementBase |  |
| `IsOnLadder` | IsOnLadder | IsOnLadder.cs:4 | TargetedCompareRequirementBase |  |
| `IsPrimaryAttack` | IsPrimaryAttack | IsPrimaryAttack.cs:3 | TargetedCompareRequirementBase |  |
| `IsSDCS` | IsSDCS | IsSDCS.cs:3 | TargetedCompareRequirementBase |  |
| `IsSecondaryAttack` | IsSecondaryAttack | IsSecondaryAttack.cs:3 | TargetedCompareRequirementBase |  |
| `IsSheltered` | IsSheltered | IsSheltered.cs:4 | TargetedCompareRequirementBase |  |
| `IsSleeping` | IsSleeping | IsSleeping.cs:4 | TargetedCompareRequirementBase |  |
| `IsStatAtMax` | IsStatAtMax | IsStatAtMax.cs:4 | TargetedCompareRequirementBase | stat |
| `ItemHasTags` | ItemHasTags | ItemHasTags.cs:5 | TargetedCompareRequirementBase | has_all_tags, tags |
| `NPCIsAlert` | NPCIsAlert | NPCIsAlert.cs:3 | TargetedCompareRequirementBase |  |
| `NotHasBuff` | NotHasBuff | NotHasBuff.cs:5 | TargetedCompareRequirementBase | buff |
| `PerksUnlocked` | PerksUnlocked | PerksUnlocked.cs:5 | TargetedCompareRequirementBase | skill_name |
| `PlayerItemCount` | PlayerItemCount | PlayerItemCount.cs:5 | TargetedCompareRequirementBase | item_name |
| `PlayerItemCountByTags` | PlayerItemCountByTags | PlayerItemCountByTags.cs:4 | TargetedCompareRequirementBase | item_tags |
| `PlayerLevel` | PlayerLevel | PlayerLevel.cs:4 | TargetedCompareRequirementBase | NOT |
| `ProgressionLevel` | ProgressionLevel | ProgressionLevel.cs:5 | TargetedCompareRequirementBase | NOT, progression_name |
| `ProjectileHasTags` | ProjectileHasTags | ProjectileHasTags.cs:3 | TargetedCompareRequirementBase | has_all_tags, tags |
| `RandomRoll` | RandomRoll | RandomRoll.cs:7 | TargetedCompareRequirementBase | min_max, seed_additive, seed_type |
| `RecipeUnlocked` | RecipeUnlocked | RecipeUnlocked.cs:5 | TargetedCompareRequirementBase | item_name |
| `RequirementItemModTier` | RequirementItemModTier | RequirementItemModTier.cs:5 | RequirementBase | mod_name |
| `RequirementItemTier` | RequirementItemTier | RequirementItemTier.cs:4 | RequirementBase |  |
| `RoundsInMagazine` | RoundsInMagazine | RoundsInMagazine.cs:4 | TargetedCompareRequirementBase |  |
| `SandboxOptionBool` | SandboxOptionBool | SandboxOptionBool.cs:6 | RequirementBase | option |
| `SandboxOptionFloat` | SandboxOptionFloat | SandboxOptionFloat.cs:6 | TargetedCompareRequirementBase | option |
| `SandboxOptionInt` | SandboxOptionInt | SandboxOptionInt.cs:6 | TargetedCompareRequirementBase | option |
| `StatCompareAbs` | StatCompareAbs | StatCompareAbs.cs:4 | TargetedCompareRequirementBase | NOT, sample, stat |
| `StatCompareCurrent` | StatCompareCurrent | StatCompareCurrent.cs:3 | StatCompareAbs |  |
| `StatCompareMax` | StatCompareMax | StatCompareMax.cs:3 | StatCompareAbs |  |
| `StatCompareModMax` | StatCompareModMax | StatCompareModMax.cs:3 | StatCompareAbs |  |
| `StatComparePercCurrentToMax` | StatComparePercCurrentToMax | StatComparePercCurrentToMax.cs:3 | StatCompareAbs |  |
| `StatComparePercCurrentToModMax` | StatComparePercCurrentToModMax | StatComparePercCurrentToModMax.cs:3 | StatCompareAbs |  |
| `StatComparePercModMaxToMax` | StatComparePercModMaxToMax | StatComparePercModMaxToMax.cs:3 | StatCompareAbs |  |
| `TargetRange` | TargetRange | TargetRange.cs:4 | TargetedCompareRequirementBase |  |
| `TargetedCompareRequirementBase` | TargetedCompareRequirementBase | TargetedCompareRequirementBase.cs:3 | RequirementBase | target |
| `TimeOfDay` | TimeOfDay | TimeOfDay.cs:4 | TargetedCompareRequirementBase |  |
| `TriggerHasTags` | TriggerHasTags | TriggerHasTags.cs:5 | TargetedCompareRequirementBase | has_all_tags, tags |
| `WasAlive` | WasAlive | WasAlive.cs:4 | TargetedCompareRequirementBase |  |
| `WornItemMods` | WornItemMods | WornItemMods.cs:5 | TargetedCompareRequirementBase | tags |
| `WornItems` | WornItems | WornItems.cs:5 | TargetedCompareRequirementBase | tags |

- Общие ключи промежуточной базы `IsLookingAtBlock` (IsLookingAtBlock.cs:3): has_all_tags, tags
- Общие ключи промежуточной базы `StatCompareAbs` (StatCompareAbs.cs:4): NOT, sample, stat
- Общие ключи промежуточной базы `TargetedCompareRequirementBase` (TargetedCompareRequirementBase.cs:3): target
- Ключи базового `RequirementBase` (RequirementBase.cs:5): compare_type, desc_key, invert, name, operation, requirement, requirement_group, requirements, value

## E. ItemAction (`<property class="ActionN"><property name="Class" value="..."/>`)

- Базовый класс: `ItemAction`; в XML задаётся как `Class` у `ActionN` → `ItemAction`+Значение (ItemClassesFromXml.cs:285, ItemModificationsFromXml.cs:273)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Activate` | ItemActionActivate | ItemActionActivate.cs:5 | ItemAction | twitch_no_attack |
| `Attachment` | ItemActionAttachment | ItemActionAttachment.cs:3 | ItemAction |  |
| `Attack` | ItemActionAttack | ItemActionAttack.cs:6 | ItemAction | Block_range, Bullet_use_per_shot, DamageBlock, DamageEntity, Damage_type, E_BP_, E_Vehicle, Hitmask_override, Infinite_ammo, ItemIconAtlas, ItemIconAtlasGreyscale, Magazine_item_ray_counts, Magazine_item_ray_spreads, Magazine_items… |
| `BailLiquid` | ItemActionBailLiquid | ItemActionBailLiquid.cs:4 | ItemAction |  |
| `Cancel` | ItemActionCancel | ItemActionCancel.cs:3 | ItemAction |  |
| `Catapult` | ItemActionCatapult | ItemActionCatapult.cs:5 | ItemActionLauncher | Max_strain_time, Sound_cancel, Sound_draw |
| `CollectWater` | ItemActionCollectWater | ItemActionCollectWater.cs:5 | ItemAction | Change_item_to, ReduceWater |
| `ConnectPower` | ItemActionConnectPower | ItemActionConnectPower.cs:5 | ItemAction | Camera, Graphics, MaxWireLength, WireOffset, dust, sparks, ttCantHaveParent, ttWireLimit, ui_denied, wire_dead_break, wire_dead_connect, wire_live_break, wire_live_connect, wire_mesh… |
| `DisconnectPower` | ItemActionDisconnectPower | ItemActionDisconnectPower.cs:4 | ItemAction |  |
| `DumpWater` | ItemActionDumpWater | ItemActionDumpWater.cs:4 | ItemAction | Change_item_to, ttCannotUseAtThisTime |
| `Dynamic` | ItemActionDynamic | ItemActionDynamic.cs:7 | ItemAction | DamageType, Damage_type, EntityPenetrationCount, GrazeDamagePercentage, GrazeEnd, GrazeSounds, GrazeStaminaPercentage, GrazeStart, HarvestHitEffectOn, HarvestLength, HitSounds, Hitmask_override, InvertSwing, IsHorizontalSwing… |
| `DynamicMelee` | ItemActionDynamicMelee | ItemActionDynamicMelee.cs:6 | ItemActionDynamic | IsHarvesting, PowerAttack, RayHit, player1stamina, player2stamina, primary, secondary, ttOutOfStamina, twitch_no_attack |
| `Eat` | ItemActionEat | ItemActionEat.cs:8 | ItemAction | BlocksAllowed, Consume, Create_item, Create_item_count, PromptDescription, PromptTitle, SmellUse, Use_jar_refund, lblContextActionDrink, twitch_no_attack |
| `ExchangeBlock` | ItemActionExchangeBlock | ItemActionExchangeBlock.cs:5 | ItemAction | Sourceblock, Targetblock, placeblock |
| `ExchangeItem` | ItemActionExchangeItem | ItemActionExchangeItem.cs:6 | ItemAction | Change_block_to, Change_item_to, Do_block_action, Focused_blockname_ |
| `GainSkill` | ItemActionGainSkill | ItemActionGainSkill.cs:6 | ItemAction | Description, Skills_to_gain, Title, ttSkillLevelUp, ttSkillMaxLevel |
| `Launcher` | ItemActionLauncher | ItemActionLauncher.cs:7 | ItemActionRanged | ProjectileJoint |
| `LearnRecipe` | ItemActionLearnRecipe | ItemActionLearnRecipe.cs:6 | ItemAction | Description, Recipes_to_learn, Title, alreadyKnown, lblAttributeRecipe, lblKnown, learnable, ttRecipeUnlocked |
| `MakeFertile` | ItemActionMakeFertile | ItemActionMakeFertile.cs:6 | ItemActionMelee | Adjacentblock, Fertileblock |
| `Melee` | ItemActionMelee | ItemActionMelee.cs:5 | ItemActionAttack | MeleeHit, primary, secondary |
| `OpenBundle` | ItemActionOpenBundle | ItemActionOpenBundle.cs:6 | ItemAction | Condition_raycast_block, Consume, Create_item, Create_item_count, Random_count, Random_item, Random_item_count, Unique_random_only, twitch_no_attack |
| `OpenLootBundle` | ItemActionOpenLootBundle | ItemActionOpenLootBundle.cs:6 | ItemAction | Consume, LootList, twitch_no_attack |
| `PlaceAsBlock` | ItemActionPlaceAsBlock | ItemActionPlaceAsBlock.cs:7 | ItemAction | Blockname, Change_item_to, blockCantPlaced, keystone_build_warning, keystone_placed, lpblock, placeblock, twitch_no_attack |
| `Projectile` | ItemActionProjectile | ItemActionProjectile.cs:3 | ItemActionAttack | CollisionRadius, DeadTime, FlyTime, Gravity, LifeTime, Velocity |
| `Quest` | ItemActionQuest | ItemActionQuest.cs:5 | ItemAction | Description, QuestGiven, Title, questunavailable, toolbelt, twitch_no_attack |
| `Ranged` | ItemActionRanged | ItemActionRanged.cs:8 | ItemActionAttack | AutoReload, BarrelOffset, BarrelRotation, BarrelScale, BlockPenetrationFactor, DEVELOPMENT_BUILD, Delay, EntityPenetrationCount, GunIsJammed, Muzzle, Muzzle_L, Muzzle_R, RapidTrigger, ScopeOffset… |
| `Repair` | ItemActionRepair | ItemActionRepair.cs:6 | ItemActionAttack | Allowed_upgrade_items, Item, Repair_action_sound, Repair_amount, Restricted_upgrade_items, UpgradeBlock, UpgradeHitCount, Upgrade_action_sound, Upgrade_hit_offset, _xpFromRepairBlock, _xpFromUpgradeBlock, lblBlkRpr, twitch_no_attack |
| `ReplaceBlock` | ItemActionReplaceBlock | ItemActionReplaceBlock.cs:7 | ItemActionRanged | CopyBlock, UIAtlas, air, ui_game_symbol_brick, ui_game_symbol_destruction, ui_game_symbol_paint_brush, ui_game_symbol_paint_copy_block, ui_game_symbol_paint_spraygun, ui_game_symbol_x, xuiReplaceBlockKeepPaint, xuiReplaceBlockMulti, xuiReplaceBlockNoBlockCopied, xuiReplaceBlockPlaceAir, xuiReplaceBlockRemovePaint… |
| `SpawnEntity` | ItemActionSpawnEntity | ItemActionSpawnEntity.cs:4 | ItemAction | AnimType, AnimWait, Entity, EntityOffset, SoundAttack, SoundWarn |
| `SpawnTurret` | ItemActionSpawnTurret | ItemActionSpawnTurret.cs:6 | ItemAction | CanPlaceInAir, PreviewSize, Scale, Turret, placeblock, uiCannotAddTurret, xuiMaxDeployedDronesReached |
| `SpawnVehicle` | ItemActionSpawnVehicle | ItemActionSpawnVehicle.cs:7 | ItemAction | Vehicle, VehicleSize, placeblock, uiCannotAddVehicle |
| `TerrainTool` | ItemActionTerrainTool | ItemActionTerrainTool.cs:5 | ItemActionRanged | Mode |
| `TextureBlock` | ItemActionTextureBlock | ItemActionTextureBlock.cs:10 | ItemActionRanged | DefaultTextureID, ItemActionTextureBlock.autoChannel, ItemActionTextureBlock.getHitBlockFace, RemoveTexture, UIAtlas, _Color, materials, ttPaintTextureIsLocked, ttPaintedTextureReplaced, ui_denied, ui_game_symbol_book, ui_game_symbol_flood_fill, ui_game_symbol_paint_allsides, ui_game_symbol_paint_brush… |
| `ThrowAway` | ItemActionThrowAway | ItemActionThrowAway.cs:5 | ItemAction | Max_strain_time, Throw_strength_default, Throw_strength_max, twitch_no_attack |
| `ThrownWeapon` | ItemActionThrownWeapon | ItemActionThrownWeapon.cs:5 | ItemActionThrowAway | CollisionRadius, DamageBlock, DamageEntity, FlyTime, Gravity, Hitmask_override, LifeTime, Velocity, WeaponFire, WeaponPreFire, WeaponPreFireCancel, primary, secondary, usePassedInTransform |
| `UseOther` | ItemActionUseOther | ItemActionUseOther.cs:6 | ItemAction | Consume, Create_item, Create_item_count, buffInjuryBleeding, medical, noMedBuffs, stopsBleeding, twitch_no_attack |
| `Vomit` | ItemActionVomit | ItemActionVomit.cs:4 | ItemActionLauncher | AnimType, Sound_warning, WarningDelay, WarningMax |
| `Zoom` | ItemActionZoom | ItemActionZoom.cs:7 | ItemAction | Attachments, NoEffect, Scope, ScopeCameraOffset, SightsCameraOffset, WeaponCameraFOV, Zoom_max_in, Zoom_max_out, Zoom_overlay, scope, zoomTriggerEffectPullDualsense, zoomTriggerEffectPullXb, zoomTriggerEffectShootDualsense, zoomTriggerEffectShootXb |

- Общие ключи промежуточной базы `ItemActionAttack` (ItemActionAttack.cs:6): Block_range, Bullet_use_per_shot, DamageBlock, DamageEntity, Damage_type, E_BP_, E_Vehicle, Hitmask_override, Infinite_ammo, ItemIconAtlas, ItemIconAtlasGreyscale, Magazine_item_ray_counts, Magazine_item_ray_spreads, Magazine_items, Magazine_size, Particles_muzzle_fire, Particles_muzzle_fire_fpv, Particles_muzzle_smoke, Particles_muzzle_smoke_fpv, Range
- Общие ключи промежуточной базы `ItemActionDynamic` (ItemActionDynamic.cs:7): DamageType, Damage_type, EntityPenetrationCount, GrazeDamagePercentage, GrazeEnd, GrazeSounds, GrazeStaminaPercentage, GrazeStart, HarvestHitEffectOn, HarvestLength, HitSounds, Hitmask_override, InvertSwing, IsHorizontalSwing, IsVerticalSwing, Override, Range, Sphere, SwingAngle, SwingDegrees
- Общие ключи промежуточной базы `ItemActionLauncher` (ItemActionLauncher.cs:7): ProjectileJoint
- Общие ключи промежуточной базы `ItemActionMelee` (ItemActionMelee.cs:5): MeleeHit, primary, secondary
- Общие ключи промежуточной базы `ItemActionRanged` (ItemActionRanged.cs:8): AutoReload, BarrelOffset, BarrelRotation, BarrelScale, BlockPenetrationFactor, DEVELOPMENT_BUILD, Delay, EntityPenetrationCount, GunIsJammed, Muzzle, Muzzle_L, Muzzle_R, RapidTrigger, ScopeOffset, ScopeRotation, ScopeScale, SideOffset, SideRotation, SideScale, Sound_end
- Общие ключи промежуточной базы `ItemActionThrowAway` (ItemActionThrowAway.cs:5): Max_strain_time, Throw_strength_default, Throw_strength_max, twitch_no_attack
- Ключи базового `ItemAction` (ItemAction.cs:7): ActionExp, ActionExpBonusMultiplier, Buff, Delay, Description, DurabilityModifier, E_BP_Head, Particle_harvesting, Sound_in_head, Sound_start, UseAnimation, arm, head, itembreak, lblEffect, leg, ttDegradationRepair, ttItemNeedsRepair, ttItemNoLongerRepairable

## F. ItemActionData (рантайм-данные действия)

- Базовый класс: `ItemActionData`; в XML задаётся как создаётся самим ItemAction (CreateModifierData); в XML не указывается


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `ItemAction` | ItemAction | ItemAction.cs:7 | XMLData.Item.ItemActionData | ActionExp, ActionExpBonusMultiplier, Buff, Delay, Description, DurabilityModifier, E_BP_Head, Particle_harvesting, Sound_in_head, Sound_start, UseAnimation, arm, head, itembreak… |
| `ItemActionActivate` | ItemActionActivate | ItemActionActivate.cs:5 | ItemAction | twitch_no_attack |
| `ItemActionAttachment` | ItemActionAttachment | ItemActionAttachment.cs:3 | ItemAction |  |
| `ItemActionAttack` | ItemActionAttack | ItemActionAttack.cs:6 | ItemAction | Block_range, Bullet_use_per_shot, DamageBlock, DamageEntity, Damage_type, E_BP_, E_Vehicle, Hitmask_override, Infinite_ammo, ItemIconAtlas, ItemIconAtlasGreyscale, Magazine_item_ray_counts, Magazine_item_ray_spreads, Magazine_items… |
| `ItemActionAttackData` | ItemActionAttackData | ItemActionAttackData.cs:3 | ItemActionData |  |
| `ItemActionBailLiquid` | ItemActionBailLiquid | ItemActionBailLiquid.cs:4 | ItemAction |  |
| `ItemActionCancel` | ItemActionCancel | ItemActionCancel.cs:3 | ItemAction |  |
| `ItemActionCatapult` | ItemActionCatapult | ItemActionCatapult.cs:5 | ItemActionLauncher | Max_strain_time, Sound_cancel, Sound_draw |
| `ItemActionCollectWater` | ItemActionCollectWater | ItemActionCollectWater.cs:5 | ItemAction | Change_item_to, ReduceWater |
| `ItemActionConnectPower` | ItemActionConnectPower | ItemActionConnectPower.cs:5 | ItemAction | Camera, Graphics, MaxWireLength, WireOffset, dust, sparks, ttCantHaveParent, ttWireLimit, ui_denied, wire_dead_break, wire_dead_connect, wire_live_break, wire_live_connect, wire_mesh… |
| `ItemActionDisconnectPower` | ItemActionDisconnectPower | ItemActionDisconnectPower.cs:4 | ItemAction |  |
| `ItemActionDumpWater` | ItemActionDumpWater | ItemActionDumpWater.cs:4 | ItemAction | Change_item_to, ttCannotUseAtThisTime |
| `ItemActionDynamic` | ItemActionDynamic | ItemActionDynamic.cs:7 | ItemAction | DamageType, Damage_type, EntityPenetrationCount, GrazeDamagePercentage, GrazeEnd, GrazeSounds, GrazeStaminaPercentage, GrazeStart, HarvestHitEffectOn, HarvestLength, HitSounds, Hitmask_override, InvertSwing, IsHorizontalSwing… |
| `ItemActionDynamicMelee` | ItemActionDynamicMelee | ItemActionDynamicMelee.cs:6 | ItemActionDynamic | IsHarvesting, PowerAttack, RayHit, player1stamina, player2stamina, primary, secondary, ttOutOfStamina, twitch_no_attack |
| `ItemActionEat` | ItemActionEat | ItemActionEat.cs:8 | ItemAction | BlocksAllowed, Consume, Create_item, Create_item_count, PromptDescription, PromptTitle, SmellUse, Use_jar_refund, lblContextActionDrink, twitch_no_attack |
| `ItemActionExchangeBlock` | ItemActionExchangeBlock | ItemActionExchangeBlock.cs:5 | ItemAction | Sourceblock, Targetblock, placeblock |
| `ItemActionExchangeItem` | ItemActionExchangeItem | ItemActionExchangeItem.cs:6 | ItemAction | Change_block_to, Change_item_to, Do_block_action, Focused_blockname_ |
| `ItemActionGainSkill` | ItemActionGainSkill | ItemActionGainSkill.cs:6 | ItemAction | Description, Skills_to_gain, Title, ttSkillLevelUp, ttSkillMaxLevel |
| `ItemActionLauncher` | ItemActionLauncher | ItemActionLauncher.cs:7 | ItemActionRanged | ProjectileJoint |
| `ItemActionLearnRecipe` | ItemActionLearnRecipe | ItemActionLearnRecipe.cs:6 | ItemAction | Description, Recipes_to_learn, Title, alreadyKnown, lblAttributeRecipe, lblKnown, learnable, ttRecipeUnlocked |
| `ItemActionMakeFertile` | ItemActionMakeFertile | ItemActionMakeFertile.cs:6 | ItemActionMelee | Adjacentblock, Fertileblock |
| `ItemActionMelee` | ItemActionMelee | ItemActionMelee.cs:5 | ItemActionAttack | MeleeHit, primary, secondary |
| `ItemActionOpenBundle` | ItemActionOpenBundle | ItemActionOpenBundle.cs:6 | ItemAction | Condition_raycast_block, Consume, Create_item, Create_item_count, Random_count, Random_item, Random_item_count, Unique_random_only, twitch_no_attack |
| `ItemActionOpenLootBundle` | ItemActionOpenLootBundle | ItemActionOpenLootBundle.cs:6 | ItemAction | Consume, LootList, twitch_no_attack |
| `ItemActionPlaceAsBlock` | ItemActionPlaceAsBlock | ItemActionPlaceAsBlock.cs:7 | ItemAction | Blockname, Change_item_to, blockCantPlaced, keystone_build_warning, keystone_placed, lpblock, placeblock, twitch_no_attack |
| `ItemActionProjectile` | ItemActionProjectile | ItemActionProjectile.cs:3 | ItemActionAttack | CollisionRadius, DeadTime, FlyTime, Gravity, LifeTime, Velocity |
| `ItemActionQuest` | ItemActionQuest | ItemActionQuest.cs:5 | ItemAction | Description, QuestGiven, Title, questunavailable, toolbelt, twitch_no_attack |
| `ItemActionRanged` | ItemActionRanged | ItemActionRanged.cs:8 | ItemActionAttack | AutoReload, BarrelOffset, BarrelRotation, BarrelScale, BlockPenetrationFactor, DEVELOPMENT_BUILD, Delay, EntityPenetrationCount, GunIsJammed, Muzzle, Muzzle_L, Muzzle_R, RapidTrigger, ScopeOffset… |
| `ItemActionRepair` | ItemActionRepair | ItemActionRepair.cs:6 | ItemActionAttack | Allowed_upgrade_items, Item, Repair_action_sound, Repair_amount, Restricted_upgrade_items, UpgradeBlock, UpgradeHitCount, Upgrade_action_sound, Upgrade_hit_offset, _xpFromRepairBlock, _xpFromUpgradeBlock, lblBlkRpr, twitch_no_attack |
| `ItemActionReplaceBlock` | ItemActionReplaceBlock | ItemActionReplaceBlock.cs:7 | ItemActionRanged | CopyBlock, UIAtlas, air, ui_game_symbol_brick, ui_game_symbol_destruction, ui_game_symbol_paint_brush, ui_game_symbol_paint_copy_block, ui_game_symbol_paint_spraygun, ui_game_symbol_x, xuiReplaceBlockKeepPaint, xuiReplaceBlockMulti, xuiReplaceBlockNoBlockCopied, xuiReplaceBlockPlaceAir, xuiReplaceBlockRemovePaint… |
| `ItemActionSpawnEntity` | ItemActionSpawnEntity | ItemActionSpawnEntity.cs:4 | ItemAction | AnimType, AnimWait, Entity, EntityOffset, SoundAttack, SoundWarn |
| `ItemActionSpawnTurret` | ItemActionSpawnTurret | ItemActionSpawnTurret.cs:6 | ItemAction | CanPlaceInAir, PreviewSize, Scale, Turret, placeblock, uiCannotAddTurret, xuiMaxDeployedDronesReached |
| `ItemActionSpawnVehicle` | ItemActionSpawnVehicle | ItemActionSpawnVehicle.cs:7 | ItemAction | Vehicle, VehicleSize, placeblock, uiCannotAddVehicle |
| `ItemActionTerrainTool` | ItemActionTerrainTool | ItemActionTerrainTool.cs:5 | ItemActionRanged | Mode |
| `ItemActionTextureBlock` | ItemActionTextureBlock | ItemActionTextureBlock.cs:10 | ItemActionRanged | DefaultTextureID, ItemActionTextureBlock.autoChannel, ItemActionTextureBlock.getHitBlockFace, RemoveTexture, UIAtlas, _Color, materials, ttPaintTextureIsLocked, ttPaintedTextureReplaced, ui_denied, ui_game_symbol_book, ui_game_symbol_flood_fill, ui_game_symbol_paint_allsides, ui_game_symbol_paint_brush… |
| `ItemActionThrowAway` | ItemActionThrowAway | ItemActionThrowAway.cs:5 | ItemAction | Max_strain_time, Throw_strength_default, Throw_strength_max, twitch_no_attack |
| `ItemActionThrownWeapon` | ItemActionThrownWeapon | ItemActionThrownWeapon.cs:5 | ItemActionThrowAway | CollisionRadius, DamageBlock, DamageEntity, FlyTime, Gravity, Hitmask_override, LifeTime, Velocity, WeaponFire, WeaponPreFire, WeaponPreFireCancel, primary, secondary, usePassedInTransform |
| `ItemActionUseOther` | ItemActionUseOther | ItemActionUseOther.cs:6 | ItemAction | Consume, Create_item, Create_item_count, buffInjuryBleeding, medical, noMedBuffs, stopsBleeding, twitch_no_attack |
| `ItemActionVomit` | ItemActionVomit | ItemActionVomit.cs:4 | ItemActionLauncher | AnimType, Sound_warning, WarningDelay, WarningMax |
| `ItemActionZoom` | ItemActionZoom | ItemActionZoom.cs:7 | ItemAction | Attachments, NoEffect, Scope, ScopeCameraOffset, SightsCameraOffset, WeaponCameraFOV, Zoom_max_in, Zoom_max_out, Zoom_overlay, scope, zoomTriggerEffectPullDualsense, zoomTriggerEffectPullXb, zoomTriggerEffectShootDualsense, zoomTriggerEffectShootXb |

- Общие ключи промежуточной базы `ItemAction` (ItemAction.cs:7): ActionExp, ActionExpBonusMultiplier, Buff, Delay, Description, DurabilityModifier, E_BP_Head, Particle_harvesting, Sound_in_head, Sound_start, UseAnimation, arm, head, itembreak, lblEffect, leg, ttDegradationRepair, ttItemNeedsRepair, ttItemNoLongerRepairable
- Общие ключи промежуточной базы `ItemActionAttack` (ItemActionAttack.cs:6): Block_range, Bullet_use_per_shot, DamageBlock, DamageEntity, Damage_type, E_BP_, E_Vehicle, Hitmask_override, Infinite_ammo, ItemIconAtlas, ItemIconAtlasGreyscale, Magazine_item_ray_counts, Magazine_item_ray_spreads, Magazine_items, Magazine_size, Particles_muzzle_fire, Particles_muzzle_fire_fpv, Particles_muzzle_smoke, Particles_muzzle_smoke_fpv, Range
- Общие ключи промежуточной базы `ItemActionDynamic` (ItemActionDynamic.cs:7): DamageType, Damage_type, EntityPenetrationCount, GrazeDamagePercentage, GrazeEnd, GrazeSounds, GrazeStaminaPercentage, GrazeStart, HarvestHitEffectOn, HarvestLength, HitSounds, Hitmask_override, InvertSwing, IsHorizontalSwing, IsVerticalSwing, Override, Range, Sphere, SwingAngle, SwingDegrees
- Общие ключи промежуточной базы `ItemActionLauncher` (ItemActionLauncher.cs:7): ProjectileJoint
- Общие ключи промежуточной базы `ItemActionMelee` (ItemActionMelee.cs:5): MeleeHit, primary, secondary
- Общие ключи промежуточной базы `ItemActionRanged` (ItemActionRanged.cs:8): AutoReload, BarrelOffset, BarrelRotation, BarrelScale, BlockPenetrationFactor, DEVELOPMENT_BUILD, Delay, EntityPenetrationCount, GunIsJammed, Muzzle, Muzzle_L, Muzzle_R, RapidTrigger, ScopeOffset, ScopeRotation, ScopeScale, SideOffset, SideRotation, SideScale, Sound_end
- Общие ключи промежуточной базы `ItemActionThrowAway` (ItemActionThrowAway.cs:5): Max_strain_time, Throw_strength_default, Throw_strength_max, twitch_no_attack
- Ключи базового `ItemActionData` (ItemActionData.cs:3): action2, primary, secondary

## G. Классы блоков (`<property name="Class" value="..."/>` в blocks.xml)

- Базовый класс: `Block`; в XML задаётся как `Class` → `Block`+Значение (BlocksFromXml.cs:140). Без Class — базовый `Block`.


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Activate` | BlockActivate | BlockActivate.cs:5 | Block | ActivateSound, BlockChangeTo, activate, electric_switch, questBlockActivate, trigger, wrench |
| `ActivateSingle` | BlockActivateSingle | BlockActivateSingle.cs:5 | Block | ActivateSound, ActivatedAnimBool, ActivatedAnimState, ActivatedAnimTrigger, activate, electric_switch, questBlockActivate, trigger, wrench |
| `ActivateSwitch` | BlockActivateSwitch | BlockActivateSwitch.cs:6 | Block | ActivateSound, SingleUse, activate, electric_switch, questBlockActivate, trigger, wrench |
| `Barbed` | BlockBarbed | BlockBarbed.cs:3 | BlockDamage |  |
| `BatteryBank` | BlockBatteryBank | BlockBatteryBank.cs:3 | BlockPowerSource | battery |
| `BladeTrap` | BlockBladeTrap | BlockBladeTrap.cs:4 | BlockPoweredTrap | RunningSound, RunningSoundBreaking, RunningSoundBroken |
| `Cactus` | BlockCactus | BlockCactus.cs:5 | BlockDamage |  |
| `Campfire` | BlockCampfire | BlockCampfire.cs:3 | BlockWorkstation |  |
| `Collector` | BlockCollector | BlockCollector.cs:6 | Block | ActivateSound, ActivationEvent, CatalystConvert, CatalystGridHeight, CatalystMultiplier, CatalystRequirements, CatalystTitleSprite, CatalystTitleSpriteAtlas, CatalystTitleText, CatalystTypes, CatalystTypesSprites, CloseEvent, CloseSound, CollectorEmptyText… |
| `CompositeTileEntity` | BlockCompositeTileEntity | BlockCompositeTileEntity.cs:6 | Block |  |
| `Damage` | BlockDamage | BlockDamage.cs:5 | Block | DamageType, Damage_received |
| `Deadgrass` | BlockDeadgrass | BlockDeadgrass.cs:3 | Block |  |
| `ElectricWire` | BlockElectricWire | BlockElectricWire.cs:5 | BlockPowered | BrokenPercentage, Buff |
| `Forge` | BlockForge | BlockForge.cs:4 | BlockWorkstation | _EmissionMultiply, useForgeMaterials, useWorkstation |
| `GameEvent` | BlockGameEvent | BlockGameEvent.cs:5 | Block | ActivateEvent, ActivateTime, AddedEvent, DamageEvent, DestroyOnEvent, SendDamageUpdate, TriggeredEvent, activate, electric_switch, questBlockActivate, trigger, wrench |
| `Generator` | BlockGenerator | BlockGenerator.cs:3 | BlockPowerSource | electric_generator, gasoline |
| `Hay` | BlockHay | BlockHay.cs:5 | Block |  |
| `Hazard` | BlockHazard | BlockHazard.cs:6 | BlockParticle | DamageBuffs, DamageOffset, DamageSize, HazardDamage, Model, SecondaryBuffs, SecondaryDamage, SecondaryOffset, SecondarySize, StartSound, StopSound, electric_switch, light, trigger… |
| `Info` | BlockInfo | BlockInfo.cs:4 | Block | InfoType, TakeDelay, hand, showCalendarDate, showClockTime, showTimeAndDay, take |
| `JumpPad` | BlockJumpPad | BlockJumpPad.cs:3 | Block |  |
| `Ladder` | BlockLadder | BlockLadder.cs:3 | Block |  |
| `Launcher` | BlockLauncher | BlockLauncher.cs:6 | BlockPowered | Activated, AmmoItem, PlaySound, hand, options, take, tool, vendingMachineActivate |
| `Light` | BlockLight | BlockLight.cs:5 | Block | IgnoreLightsOff, MainLight, Model, RuntimeSwitch, edit, electric_switch, light, tool, trigger, useSwitchLightOff, useSwitchLightOn, wrench |
| `LiquidSource` | BlockLiquidSource | BlockLiquidSource.cs:3 | Block | water |
| `Liquidv2` | BlockLiquidv2 | BlockLiquidv2.cs:5 | Block | deplete |
| `Mine` | BlockMine | BlockMine.cs:4 | Block | NoImmunity, TriggerDelay, TriggerSound, landmine_trigger |
| `ModelTree` | BlockModelTree | BlockModelTree.cs:5 | BlockPlantGrowing | FallOver, fallingTree, trunkbreak |
| `MotionSensor` | BlockMotionSensor | BlockMotionSensor.cs:5 | BlockPowered | _EmissionColor, hand, options, switch_down, switch_up, take, tool, vendingMachineActivate |
| `Music` | BlockMusic | BlockMusic.cs:3 | Block |  |
| `Particle` | BlockParticle | BlockParticle.cs:5 | Block | BlockParticleLights, ParticleName, ParticleOffset |
| `Plant` | BlockPlant | BlockPlant.cs:3 | Block |  |
| `PlantGrowing` | BlockPlantGrowing | BlockPlantGrowing.cs:5 | BlockPlant | FertileLevel, GrowIfAnythinOnTop, GrowOnTop, GrowthDeviation, GrowthRate, IsGrowOnTopEnabled, IsRandom, LightLevelGrow, LightLevelStay, Next, PlantGrowing |
| `PowerSource` | BlockPowerSource | BlockPowerSource.cs:7 | Block | Activated, OutputPerStack, SlotItem, TakeDelay, carBattery, electric_switch, hand, light, open, take, ttGeneratorRequiresFuel, ttPowerSourceUnderwater, ttRequiresOneComponent, ui_denied… |
| `Powered` | BlockPowered | BlockPowered.cs:5 | Block | PoweredType, RequiredPower, TakeDelay, hand, pickupPrompt, take |
| `PoweredDoor` | BlockPoweredDoor | BlockPoweredDoor.cs:5 | BlockPowered | CloseSound, OpenSound, hand, take |
| `PoweredLight` | BlockPoweredLight | BlockPoweredLight.cs:4 | BlockPowered | MainLight, RuntimeSwitch, electric_switch, hand, light, pickupPrompt, take, useSwitchLightOff, useSwitchLightOn |
| `PoweredTrap` | BlockPoweredTrap | BlockPoweredTrap.cs:5 | BlockPowered | Damage, Damage_received |
| `PressurePlate` | BlockPressurePlate | BlockPressurePlate.cs:3 | BlockPowered | hand, options, take, tool, vendingMachineActivate |
| `QuestActivate` | BlockQuestActivate | BlockQuestActivate.cs:7 | Block | ActivateTime, ValidQuestTags, activate, electric_switch, generator_start, questBlockActivate, quest_restorepower_generator, trigger, wrench |
| `RallyMarker` | BlockRallyMarker | BlockRallyMarker.cs:3 | Block | activate, electric_switch, questRallyActivate |
| `Ranged` | BlockRanged | BlockRanged.cs:3 | BlockPowered | AmmoItem, hand, options, take, tool, vendingMachineActivate |
| `SiblingRemove` | BlockSiblingRemove | BlockSiblingRemove.cs:4 | Block | SiblingDirection |
| `Sign` | BlockSign | BlockSign.cs:4 | Block | UpwardsCount |
| `Sleeper` | BlockSleeper | BlockSleeper.cs:5 | Block | Crawler, ExcludeWalkType, LookIdentity, Pose, SpawnGroup, SpawnMode, dummy, open |
| `SleepingBag` | BlockSleepingBag | BlockSleepingBag.cs:5 | BlockSiblingRemove | sleepingBagOwnership |
| `SolarPanel` | BlockSolarPanel | BlockSolarPanel.cs:4 | BlockPowerSource | electric_solar, solarpanel_idle |
| `SpawnEntity` | BlockSpawnEntity | BlockSpawnEntity.cs:6 | Block | SpawnClass, edit, editBlockSpawnEntity, tool |
| `Speaker` | BlockSpeaker | BlockSpeaker.cs:5 | BlockPowered | PlaySound |
| `SpeakerTrader` | BlockSpeakerTrader | BlockSpeakerTrader.cs:4 | Block | CloseSound, OpenSound, WarningSound, _announce_closed, _announce_closing, _announce_open |
| `Spikes` | BlockSpikes | BlockSpikes.cs:5 | BlockDamage | DontDamageOnTouch |
| `Spotlight` | BlockSpotlight | BlockSpotlight.cs:5 | BlockPowered | MainLight, _EmissionColor, aim, electric_switch, hand, light, map_cursor, switch_down, switch_up, take, vendingMachineActivate |
| `Stairs` | BlockStairs | BlockStairs.cs:3 | Block |  |
| `Switch` | BlockSwitch | BlockSwitch.cs:5 | BlockPowered | SwitchActivated, SwitchOffStatic, SwitchOnStatic, SwitchTrigger, _EMISSION, _EmissionColor, electric_switch, hand, light, switch_down, switch_up, take, useSwitchLightOff, useSwitchLightOn |
| `TNT` | BlockTNT | BlockTNT.cs:4 | Block |  |
| `Tallgrass` | BlockTallgrass | BlockTallgrass.cs:3 | BlockPlant |  |
| `TimerRelay` | BlockTimerRelay | BlockTimerRelay.cs:3 | BlockPowered | hand, options, take, tool, vendingMachineActivate |
| `Torch` | BlockTorch | BlockTorch.cs:4 | BlockParticle |  |
| `TorchHeatMap` | BlockTorchHeatMap | BlockTorchHeatMap.cs:4 | BlockTorch | MainLight |
| `TrapDoor` | BlockTrapDoor | BlockTrapDoor.cs:6 | Block | TriggerDelay, TriggerSound, trapdoor_trigger, trigger, wrench |
| `TriggerDowngrade` | BlockTriggerDowngrade | BlockTriggerDowngrade.cs:4 | Block | questBlockActivate, trigger, wrench |
| `TripWire` | BlockTripWire | BlockTripWire.cs:3 | BlockPowered | hand, options, take, tool, vendingMachineActivate |
| `Trunk` | BlockTrunk | BlockTrunk.cs:3 | Block |  |
| `TrunkTip` | BlockTrunkTip | BlockTrunkTip.cs:3 | BlockDamage |  |
| `VendingMachine` | BlockVendingMachine | BlockVendingMachine.cs:6 | Block | Buff, TraderID, coin, hand, interact_vending, keypad, restock, sleepingBagPlayerUnknown, take, trade, ui_trader_inv_reset, vending, vendingMachineActivate, xuiVendingWithOwner |
| `Workstation` | BlockWorkstation | BlockWorkstation.cs:4 | BlockParticle | TakeDelay, ToolNames, Workstation, campfire, craft, extract, hand, open, store_all_up, take, ttWorkstationNotEmpty, ui_denied, useWorkstation |

- Общие ключи промежуточной базы `BlockDamage` (BlockDamage.cs:5): DamageType, Damage_received
- Общие ключи промежуточной базы `BlockParticle` (BlockParticle.cs:5): BlockParticleLights, ParticleName, ParticleOffset
- Общие ключи промежуточной базы `BlockPlantGrowing` (BlockPlantGrowing.cs:5): FertileLevel, GrowIfAnythinOnTop, GrowOnTop, GrowthDeviation, GrowthRate, IsGrowOnTopEnabled, IsRandom, LightLevelGrow, LightLevelStay, Next, PlantGrowing
- Общие ключи промежуточной базы `BlockPowerSource` (BlockPowerSource.cs:7): Activated, OutputPerStack, SlotItem, TakeDelay, carBattery, electric_switch, hand, light, open, take, ttGeneratorRequiresFuel, ttPowerSourceUnderwater, ttRequiresOneComponent, ui_denied, vendingMachineActivate
- Общие ключи промежуточной базы `BlockPowered` (BlockPowered.cs:5): PoweredType, RequiredPower, TakeDelay, hand, pickupPrompt, take
- Общие ключи промежуточной базы `BlockPoweredTrap` (BlockPoweredTrap.cs:5): Damage, Damage_received
- Общие ключи промежуточной базы `BlockSiblingRemove` (BlockSiblingRemove.cs:4): SiblingDirection
- Общие ключи промежуточной базы `BlockWorkstation` (BlockWorkstation.cs:4): TakeDelay, ToolNames, Workstation, campfire, craft, extract, hand, open, store_all_up, take, ttWorkstationNotEmpty, ui_denied, useWorkstation
- Ключи базового `Block` (Block.cs:8): ActionSkillGroup, ActivationDistance, ActiveRadiusEffects, AddedEvent, AllowAllRotations, AllowedRotations, AutoShape, BigDecorationRadius, BuffsWhenWalkedOn, CanBlocksReplace, CanDecorateOnSlopes, CanMobsSpawnOn, CanPickup, CanPlayersSpawnOn, CopyPaintOnDowngrade, Count, CraftComponentExpValue, CraftComponentTimeValue, CraftingSkillGroup, CreativeMode, CustomCommandActivateTime, CustomCommandEvent, CustomCommandIcon, CustomCommandIconColor, CustomCommandName

## H. Формы блоков (`Shape`)

- Базовый класс: `BlockShape`; в XML задаётся как `Shape` → `BlockShape`+Значение (BlocksFromXml.cs:184); см. также shapes.xml


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `BillboardAbstract` | BlockShapeBillboardAbstract | BlockShapeBillboardAbstract.cs:4 | BlockShape |  |
| `BillboardComplex` | BlockShapeBillboardComplex | BlockShapeBillboardComplex.cs:4 | BlockShapeBillboardAbstract |  |
| `BillboardCross` | BlockShapeBillboardCross | BlockShapeBillboardCross.cs:4 | BlockShapeBillboardAbstract |  |
| `BillboardDiagonal` | BlockShapeBillboardDiagonal | BlockShapeBillboardDiagonal.cs:4 | BlockShapeBillboardAbstract |  |
| `BillboardPlant` | BlockShapeBillboardPlant | BlockShapeBillboardPlant.cs:6 | BlockShapeBillboardRotatedAbstract |  |
| `BillboardRotatedAbstract` | BlockShapeBillboardRotatedAbstract | BlockShapeBillboardRotatedAbstract.cs:1 | BlockShapeRotatedAbstract |  |
| `Cube` | BlockShapeCube | BlockShapeCube.cs:5 | BlockShape |  |
| `DistantDeco` | BlockShapeDistantDeco | BlockShapeDistantDeco.cs:4 | BlockShapeModelEntity | T_Deco |
| `DistantDecoTree` | BlockShapeDistantDecoTree | BlockShapeDistantDecoTree.cs:4 | BlockShapeDistantDeco | T_Deco, rootBall |
| `Grass` | BlockShapeGrass | BlockShapeGrass.cs:4 | BlockShapeBillboardAbstract |  |
| `GrassShort` | BlockShapeGrassShort | BlockShapeGrassShort.cs:4 | BlockShapeGrass |  |
| `Invisible` | BlockShapeInvisible | BlockShapeInvisible.cs:4 | BlockShape |  |
| `ModelEntity` | BlockShapeModelEntity | BlockShapeModelEntity.cs:9 | BlockShapeInvisible | LODCullScale, MeshDamage, Model, ModelOffset, OnBlockAddedOrLoaded.RegisterSleeperBlock, SymType, _CGore, _CGore., _Color, _Damage |
| `New` | BlockShapeNew | BlockShapeNew.cs:8 | BlockShape | Collider, Frame, LOD0, Model, ModelOffset, Solid, SymType_0, SymType_2, SymType_3, SymType_4 |
| `RotatedAbstract` | BlockShapeRotatedAbstract | BlockShapeRotatedAbstract.cs:4 | BlockShape |  |
| `Terrain` | BlockShapeTerrain | BlockShapeTerrain.cs:4 | BlockShapeCube |  |
| `Water` | BlockShapeWater | BlockShapeWater.cs:4 | BlockShapeCube |  |

- Общие ключи промежуточной базы `BlockShapeDistantDeco` (BlockShapeDistantDeco.cs:4): T_Deco
- Общие ключи промежуточной базы `BlockShapeModelEntity` (BlockShapeModelEntity.cs:9): LODCullScale, MeshDamage, Model, ModelOffset, OnBlockAddedOrLoaded.RegisterSleeperBlock, SymType, _CGore, _CGore., _Color, _Damage

## I. Размещение блоков (`Place`)

- Базовый класс: `BlockPlacement`; в XML задаётся как `Place` → `BlockPlacement`+Значение (BlocksFromXml.cs:160)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Door` | BlockPlacementDoor | BlockPlacementDoor.cs:4 | BlockPlacementTowardsPlacerInverted |  |
| `DrawBridge` | BlockPlacementDrawBridge | BlockPlacementDrawBridge.cs:3 | BlockPlacementTowardsPlacer |  |
| `PineLeaves` | BlockPlacementPineLeaves | BlockPlacementPineLeaves.cs:4 | BlockPlacement |  |
| `Plate` | BlockPlacementPlate | BlockPlacementPlate.cs:4 | BlockPlacement |  |
| `Spotlight` | BlockPlacementSpotlight | BlockPlacementSpotlight.cs:4 | BlockPlacement |  |
| `Torch` | BlockPlacementTorch | BlockPlacementTorch.cs:4 | BlockPlacement |  |
| `TowardsPlacer` | BlockPlacementTowardsPlacer | BlockPlacementTowardsPlacer.cs:4 | BlockPlacement |  |
| `TowardsPlacer90` | BlockPlacementTowardsPlacer90 | BlockPlacementTowardsPlacer90.cs:4 | BlockPlacement |  |
| `TowardsPlacerInverted` | BlockPlacementTowardsPlacerInverted | BlockPlacementTowardsPlacerInverted.cs:4 | BlockPlacement |  |


## J. ИИ-задачи EAI (entityclasses.xml: `<property name="AITask-N" value="Имя ..."/>`)

- Базовый класс: `EAIBase`; в XML задаётся как `EAIManager.GetType` → `EAI`+Имя (EAIManager.cs:284); параметры задачи — строка `param1=..;param2=..`


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `ApproachAndAttackTarget` | EAIApproachAndAttackTarget | EAIApproachAndAttackTarget.cs:7 | EAIBase | blood_eat, class, eat_player |
| `ApproachDistraction` | EAIApproachDistraction | EAIApproachDistraction.cs:5 | EAIBase |  |
| `ApproachSpot` | EAIApproachSpot | EAIApproachSpot.cs:5 | EAIBase |  |
| `BlockIf` | EAIBlockIf | EAIBlockIf.cs:4 | EAIBase | condition |
| `BlockingTargetTask` | EAIBlockingTargetTask | EAIBlockingTargetTask.cs:3 | EAIBase |  |
| `BreakBlock` | EAIBreakBlock | EAIBreakBlock.cs:5 | EAIBase |  |
| `DestroyArea` | EAIDestroyArea | EAIDestroyArea.cs:6 | EAIBase | DEBUG_AIDESTROY |
| `Dodge` | EAIDodge | EAIDodge.cs:5 | EAIBase | cooldown, duration, maxRange, maxXZDistance, minRange, tags, unreachableRange |
| `DroneItemModHealWeapon` | EAIDroneItemModHealWeapon | EAIDroneItemModHealWeapon.cs:4 | EAIDroneItemTask |  |
| `DroneItemModStunWeapon` | EAIDroneItemModStunWeapon | EAIDroneItemModStunWeapon.cs:4 | EAIDroneItemTask |  |
| `DroneItemTask` | EAIDroneItemTask | EAIDroneItemTask.cs:7 | EAIItemTask | actionTime, enterTime, exitTime, fleeDist |
| `ItemTask` | EAIItemTask | EAIItemTask.cs:3 | EAIBase |  |
| `Leap` | EAILeap | EAILeap.cs:6 | EAIBase | legs |
| `Look` | EAILook | EAILook.cs:4 | EAIBase |  |
| `MeleeAttackTarget` | EAIMeleeAttackTarget | EAIMeleeAttackTarget.cs:6 | EAIBase | cooldown, duration, itemType, maxRange, minRange, releaseDelay, slot, sndRelease, sndStart, startAnimType, unreachableRange |
| `PathTest` | EAIPathTest | EAIPathTest.cs:5 | EAIBase |  |
| `RangedAttackTarget` | EAIRangedAttackTarget | EAIRangedAttackTarget.cs:6 | EAIBase | cooldown, duration, itemType, maxRange, minRange, releaseDelay, sndRelease, sndStart, startAnimType, unreachableRange |
| `RunAway` | EAIRunAway | EAIRunAway.cs:6 | EAIBase | fleeDistance |
| `RunawayFromEntity` | EAIRunawayFromEntity | EAIRunawayFromEntity.cs:5 | EAIRunAway | dangerDistance, flags, safeDistance, safeFlags |
| `RunawayWhenHurt` | EAIRunawayWhenHurt | EAIRunawayWhenHurt.cs:5 | EAIRunAway | healthPer, healthPerMax, runChance |
| `SetAsTargetIfHurt` | EAISetAsTargetIfHurt | EAISetAsTargetIfHurt.cs:6 | EAITarget | class |
| `SetNearestCorpseAsTarget` | EAISetNearestCorpseAsTarget | EAISetNearestCorpseAsTarget.cs:4 | EAITarget | flags, maxDistance2d |
| `SetNearestEntityAsTarget` | EAISetNearestEntityAsTarget | EAISetNearestEntityAsTarget.cs:6 | EAITarget | class |
| `Target` | EAITarget | EAITarget.cs:3 | EAIBase |  |
| `Territorial` | EAITerritorial | EAITerritorial.cs:5 | EAIBase |  |
| `Wander` | EAIWander | EAIWander.cs:5 | EAIBase | exePer, fade, lookMax, lookMin |

- Общие ключи промежуточной базы `EAIDroneItemTask` (EAIDroneItemTask.cs:7): actionTime, enterTime, exitTime, fleeDist
- Общие ключи промежуточной базы `EAIRunAway` (EAIRunAway.cs:6): fleeDistance

## K. UAI-задачи (utilityai.xml)

- Базовый класс: `UAITaskBase`; в XML задаётся как `UAI.UAITask`+Имя (UAIFromXml.cs:103)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `UAITaskAttackTargetBlock` | UAITaskAttackTargetBlock | UAI/UAITaskAttackTargetBlock.cs:6 | UAITaskBase |  |
| `UAITaskAttackTargetEntity` | UAITaskAttackTargetEntity | UAI/UAITaskAttackTargetEntity.cs:6 | UAITaskBase |  |
| `UAITaskFleeFromTarget` | UAITaskFleeFromTarget | UAI/UAITaskFleeFromTarget.cs:5 | UAITaskBase | max_distance |
| `UAITaskMoveToTarget` | UAITaskMoveToTarget | UAI/UAITaskMoveToTarget.cs:6 | UAITaskBase | break_walls, distance, run |
| `UAITaskWander` | UAITaskWander | UAI/UAITaskWander.cs:5 | UAITaskBase | max_distance |


## L. UAI-соображения

- Базовый класс: `UAIConsiderationBase`; в XML задаётся как `UAI.UAIConsideration`+Имя (UAIFromXml.cs:126)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `UAIConsiderationPathBlocked` | UAIConsiderationPathBlocked | UAI/UAIConsiderationPathBlocked.cs:7 | UAIConsiderationBase |  |
| `UAIConsiderationSelfHealth` | UAIConsiderationSelfHealth | UAI/UAIConsiderationSelfHealth.cs:6 | UAIConsiderationBase | max, min |
| `UAIConsiderationSelfVisible` | UAIConsiderationSelfVisible | UAI/UAIConsiderationSelfVisible.cs:5 | UAIConsiderationBase |  |
| `UAIConsiderationTargetDistance` | UAIConsiderationTargetDistance | UAI/UAIConsiderationTargetDistance.cs:7 | UAIConsiderationBase | max, min |
| `UAIConsiderationTargetFactionStanding` | UAIConsiderationTargetFactionStanding | UAI/UAIConsiderationTargetFactionStanding.cs:6 | UAIConsiderationBase | max, min |
| `UAIConsiderationTargetHealth` | UAIConsiderationTargetHealth | UAI/UAIConsiderationTargetHealth.cs:6 | UAIConsiderationBase |  |
| `UAIConsiderationTargetType` | UAIConsiderationTargetType | UAI/UAIConsiderationTargetType.cs:8 | UAIConsiderationBase | type |
| `UAIConsiderationTargetVisible` | UAIConsiderationTargetVisible | UAI/UAIConsiderationTargetVisible.cs:6 | UAIConsiderationBase |  |

- Ключи базового `UAIConsiderationBase` (UAI/UAIConsiderationBase.cs:7): curve, exponent, flip_x, flip_y, slope_intercept, x_intercept, y_intercept

## M. Фичи составного тайл-энтити (TEFeature*)

- Базовый класс: `TEFeatureAbs`; в XML задаётся как `<property name="Class" value="Composite"/>` + `<property class="Features"/>` в blocks.xml (см. BlockCompositeTileEntity, TileEntityComposite)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `AreaRepair` | TEFeatureAreaRepair | TEFeatureAreaRepair.cs:7 | TEFeatureAbs |  |
| `Canvas` | TEFeatureCanvas | TEFeatureCanvas.cs:5 | TEFeatureAbs | edit, pen, report, ttNoInteractItem, ui_denied, useWorkstation |
| `Combine` | TEFeatureCombine | TEFeatureCombine.cs:6 | TEFeatureAbs | CloseSound, CombineCompleteSound, Open, OpenSound, campfire, combine, ttNoInteractItem, ui_denied, useWorkstation |
| `Door` | TEFeatureDoor | TEFeatureDoor.cs:8 | TEFeatureAbs | AutoCloseTime, CloseSound, HonkOpenDistance, HonkOpenType, IsDrawBridge, LockedSound, OpenSound, TintableMaterials, close, door, open, tooltipLocked, tooltipUnlocked |
| `Explodable` | TEFeatureExplodable | TEFeatureExplodable.cs:5 | TEFeatureAbs |  |
| `LandClaim` | TEFeatureLandClaim | TEFeatureLandClaim.cs:6 | TEFeatureAbs | activeBlockPrompt, frames, hide_bounds, inactiveBlockPrompt, keystone_destroyed, land_claim, remove, show_bounds, tooltipJammed, tooltipLocked, useWorkstation |
| `LockPickable` | TEFeatureLockPickable | TEFeatureLockPickable.cs:7 | TEFeatureAbs | LockPickBreakChance, LockPickDowngradeBlock, LockPickFailedEvent, LockPickItem, LockPickSuccessEvent, LockPickTime, pick, tooltipLocked, ttLockpickBroken, ttLockpickMissing, ttNoInteractItem, ui_denied, unlock |
| `Lockable` | TEFeatureLockable | TEFeatureLockable.cs:8 | TEFeatureAbs | containerLocked, containerUnlocked, keypad, lock, tooltipJammed, tooltipLocked, tooltipUnlocked, unlock |
| `Pickup` | TEFeaturePickup | TEFeaturePickup.cs:4 | TEFeatureAbs | Take, TakeDelay, hand |
| `Signable` | TEFeatureSignable | TEFeatureSignable.cs:6 | TEFeatureAbs | FontSize, LineCount, LineSpacing, LineWidth, OpenReportWindow, edit, pen, report, signMultiline, tooltipJammed, tooltipLocked, ttNoInteractItem, ui_denied, useWorkstation… |
| `Storage` | TEFeatureStorage | TEFeatureStorage.cs:8 | TEFeatureAbs | AlternateLootList, DroppedLootContainer, IsJammed, IsQuestLoot, LootList, LootStageBonus, LootStageMod, Search, lootTooltipEmpty, lootTooltipNew, lootTooltipTouched, search, tooltipJammed, tooltipLocked… |

- Ключи базового `TEFeatureAbs` (TEFeatureAbs.cs:6): trigger

## N. Классы тайл-энтити

- Базовый класс: `TileEntity`; в XML задаётся как внутренний enum `TileEntityType`; создаются блоками


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Collector` | TileEntityCollector | TileEntityCollector.cs:7 | TileEntity | DroppedLootContainer, dewcollector, ttNoInteractItem, ui_denied |
| `Composite` | TileEntityComposite | TileEntityComposite.cs:7 | TileEntity | Blocks, IFeatureTriggerCapability, TileEntityComposite, _order, read, wrench |
| `Forge` | TileEntityForge | TileEntityForge.cs:4 | TileEntity |  |
| `Light` | TileEntityLight | TileEntityLight.cs:3 | TileEntity |  |
| `PowerSource` | TileEntityPowerSource | TileEntityPowerSource.cs:4 | TileEntityPowered | DroppedLootContainer, powersource, ttNoInteractItem, ui_denied |
| `Powered` | TileEntityPowered | TileEntityPowered.cs:6 | TileEntity | RequiredPower, WireOffset, ttNoInteractItem, ui_denied, wire_dead_break, wire_dead_connect, wire_live_break, wire_live_connect |
| `PoweredBlock` | TileEntityPoweredBlock | TileEntityPoweredBlock.cs:1 | TileEntityPowered |  |
| `PoweredMeleeTrap` | TileEntityPoweredMeleeTrap | TileEntityPoweredMeleeTrap.cs:1 | TileEntityPoweredBlock |  |
| `PoweredRangedTrap` | TileEntityPoweredRangedTrap | TileEntityPoweredRangedTrap.cs:4 | TileEntityPoweredBlock | BurstFireRate, DroppedLootContainer, ShowTargeting, powerrangedtrap, ttNoInteractItem, ui_denied |
| `PoweredTrigger` | TileEntityPoweredTrigger | TileEntityPoweredTrigger.cs:1 | TileEntityPowered | powertrigger, ttNoInteractItem, ui_denied |
| `Sleeper` | TileEntitySleeper | TileEntitySleeper.cs:1 | TileEntity |  |
| `VendingMachine` | TileEntityVendingMachine | TileEntityVendingMachine.cs:5 | TileEntity | trader, ttNoInteractPerson, ui_denied |
| `Workstation` | TileEntityWorkstation | TileEntityWorkstation.cs:4 | TileEntity | DroppedLootContainer, InputMaterials, Modules, Workstation, _nosmelting, forge, ttNoInteractItem, ui_denied, unit_ |

- Общие ключи промежуточной базы `TileEntityPowered` (TileEntityPowered.cs:6): RequiredPower, WireOffset, ttNoInteractItem, ui_denied, wire_dead_break, wire_dead_connect, wire_live_break, wire_live_connect

## O. Части транспорта (VP*)

- Базовый класс: `VehiclePart`; в XML задаётся как vehicles.xml → `VP`+Имя (Vehicle.cs:525)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Chassis` | VPChassis | VPChassis.cs:3 | VehiclePart |  |
| `Engine` | VPEngine | VPEngine.cs:6 | VehiclePart | _vehicleFood, foodDrain, fuelKmPerL, gear, particleBroken, particleDamaged, particleOn, sound_no_fuel_shut_off, sound_shut_off, sound_start, vehicle_turbo |
| `FuelTank` | VPFuelTank | VPFuelTank.cs:3 | VehiclePart | capacity |
| `Headlight` | VPHeadlight | VPHeadlight.cs:5 | VehiclePart | LOD, _EmissionColor, bright, matEmissive, matT, modMatEmissive, modOnT, modT, tailEmissive |
| `Pedals` | VPPedals | VPPedals.cs:4 | VehiclePart | Pedal, chain, particleBroken, particleDamaged, pedalSound, staminaDrain |
| `Seat` | VPSeat | VPSeat.cs:4 | VehiclePart |  |
| `Steering` | VPSteering | VPSteering.cs:4 | VehiclePart | steerAngle, steerMaxAngle |
| `Storage` | VPStorage | VPStorage.cs:3 | VehiclePart |  |
| `Wheel` | VPWheel | VPWheel.cs:3 | VehiclePart |  |

- Ключи базового `VehiclePart` (VehiclePart.cs:5): LOD, Position, Rotation, mod, modHideT, modRBT, modRot, modT, paint, transform

## P. Цели квестов (`<objective type="...">`)

- Базовый класс: `BaseObjective`; в XML задаётся как `Objective`+Имя (QuestsFromXml.cs:285)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Assemble` | ObjectiveAssemble | ObjectiveAssemble.cs:4 | BaseObjective | ObjectiveAssemble_keyword, expected_item_id |
| `BaseFetchContainer` | ObjectiveBaseFetchContainer | ObjectiveBaseFetchContainer.cs:4 | BaseObjective | ObjectiveFetchContainer_keyword, default_container, expected_item_id, item_count, questItem, quest_item, quest_item_ID |
| `BlockActivate` | ObjectiveBlockActivate | ObjectiveBlockActivate.cs:4 | BaseObjective | ObjectiveBlockActivate_keyword |
| `BlockPickup` | ObjectiveBlockPickup | ObjectiveBlockPickup.cs:5 | BaseObjective | ObjectiveBlockPickup_keyword, block_id, count |
| `BlockPlace` | ObjectiveBlockPlace | ObjectiveBlockPlace.cs:5 | BaseObjective | ObjectiveBlockPlace_keyword, block_id, count |
| `BlockUpgrade` | ObjectiveBlockUpgrade | ObjectiveBlockUpgrade.cs:5 | BaseObjective | ObjectiveBlockUpgrade_keyword, block_id, count |
| `Buff` | ObjectiveBuff | ObjectiveBuff.cs:4 | BaseObjective | ObjectiveBuff_keyword, name |
| `ClearSleepers` | ObjectiveClearSleepers | ObjectiveClearSleepers.cs:5 | BaseObjective | ObjectiveClearAreas_keyword, gotolocation, position, ui_game_symbol_quest |
| `ClosestPOIGoto` | ObjectiveClosestPOIGoto | ObjectiveClosestPOIGoto.cs:5 | ObjectiveGoto | ObjectiveRallyPointHeadTo, ui_game_symbol_quest |
| `Craft` | ObjectiveCraft | ObjectiveCraft.cs:5 | BaseObjective | ObjectiveCraft_keyword, count, expected_item_id, item |
| `EntityKill` | ObjectiveEntityKill | ObjectiveEntityKill.cs:5 | BaseObjective | ObjectiveZombieKill_keyword, count, entity_names, needed_count, objective_name_key, target, target_ids, target_tags, targetwithcount |
| `ExchangeItemFrom` | ObjectiveExchangeItemFrom | ObjectiveExchangeItemFrom.cs:5 | BaseObjective | ObjectiveExchangeItemFrom_keyword, count, expected_item_id |
| `Fetch` | ObjectiveFetch | ObjectiveFetch.cs:5 | BaseObjective | INVALID, ObjectiveFetch_keyword, count, expected_item_id, items, itemswithcount, keep_items |
| `FetchAnyContainer` | ObjectiveFetchAnyContainer | ObjectiveFetchAnyContainer.cs:4 | ObjectiveBaseFetchContainer | ObjectiveFetch_keyword |
| `FetchFromContainer` | ObjectiveFetchFromContainer | ObjectiveFetchFromContainer.cs:4 | ObjectiveBaseFetchContainer | ObjectiveFetchContainer_keyword, ObjectiveNearby_keyword, completed, failed, fetch_mode, fetchcontainer, hidden_cache |
| `FetchFromTreasure` | ObjectiveFetchFromTreasure | ObjectiveFetchFromTreasure.cs:5 | BaseObjective | ObjectiveFetchContainer_keyword, alt_block, block, container_name, container_position, count, expected_item_id, item_count, questItem, quest_item_ID |
| `FetchKeep` | ObjectiveFetchKeep | ObjectiveFetchKeep.cs:3 | ObjectiveFetch |  |
| `GameEvent` | ObjectiveGameEvent | ObjectiveGameEvent.cs:4 | BaseObjective | ObjectiveAssemble_keyword, event, event_id, event_tag, quest |
| `Goto` | ObjectiveGoto | ObjectiveGoto.cs:5 | BaseObjective | ObjectiveGoto_keyword, POIName, POINameKey, allow_current_poi, biome_filter, biome_filter_type, completed, direction, directionfull, distance, failed, gotolocation, location, location_name… |
| `InteractWithNPC` | ObjectiveInteractWithNPC | ObjectiveInteractWithNPC.cs:5 | BaseObjective | ObjectiveTalkToTrader_keyword, interacted_npc, use_closest |
| `OpenWindow` | ObjectiveOpenWindow | ObjectiveOpenWindow.cs:4 | BaseObjective | ObjectiveOpenWindow_keyword, window_name |
| `POIBlockActivate` | ObjectivePOIBlockActivate | ObjectivePOIBlockActivate.cs:5 | BaseObjective | ObjectiveRestorePower_keyword, block_id, block_index, complete_event, count |
| `POIBlockUpgrade` | ObjectivePOIBlockUpgrade | ObjectivePOIBlockUpgrade.cs:5 | BaseObjective | ObjectiveBlockUpgrade_keyword, TEST, block_id, block_index, count |
| `POIStayWithin` | ObjectivePOIStayWithin | ObjectivePOIStayWithin.cs:5 | BaseObjective | ObjectiveStayWithin_keyword, QuestBounds, position, radius |
| `RallyPoint` | ObjectiveRallyPoint | ObjectiveRallyPoint.cs:7 | BaseObjective | ObjectiveBlockActivate_keyword, ObjectiveRallyPointActivate, ObjectiveRallyPointHeadTo, ObjectiveRallyPointInvalidStartTime, ObjectiveWaitForActivate_keyword, Rally, activate_event, allowed_end_hour, allowed_start_hour, block_id, completed, failed, poiLockoutBedroll, poiLockoutLandClaim… |
| `RandomGoto` | ObjectiveRandomGoto | ObjectiveRandomGoto.cs:5 | BaseObjective | ObjectiveRallyPointHeadTo, biome_filter, biome_filter_type, completed, completion_distance, distance, failed, position, ui_game_symbol_quest |
| `RandomGotoNPC` | ObjectiveRandomGotoNPC | ObjectiveRandomGotoNPC.cs:5 | ObjectiveRandomGoto |  |
| `RandomPOIGoto` | ObjectiveRandomPOIGoto | ObjectiveRandomPOIGoto.cs:5 | ObjectiveGoto | ObjectiveRallyPointHeadTo, POIName, POINameKey, direction, distance, name, poi_tier, ui_game_symbol_quest |
| `Repair` | ObjectiveRepair | ObjectiveRepair.cs:5 | BaseObjective | ObjectiveRepair_keyword, count, expected_item_id |
| `ReturnToNPC` | ObjectiveReturnToNPC | ObjectiveReturnToNPC.cs:4 | ObjectiveRandomGoto | ObjectiveReturnToTrader_keyword, ui_game_symbol_quest |
| `Scrap` | ObjectiveScrap | ObjectiveScrap.cs:5 | BaseObjective | ObjectiveScrap_keyword, count, expected_item_id |
| `SpendSkillPoints` | ObjectiveSpendSkillPoints | ObjectiveSpendSkillPoints.cs:5 | BaseObjective | Any, ObjectiveSpendSkillPoints_keyword, count |
| `StatAwarded` | ObjectiveStatAwarded | ObjectiveStatAwarded.cs:5 | BaseObjective | count, stat_name, stat_text, stat_text_key |
| `StayWithin` | ObjectiveStayWithin | ObjectiveStayWithin.cs:5 | BaseObjective | ObjectiveStayWithin_keyword, completed, failed, max_distance, radius |
| `Time` | ObjectiveTime | ObjectiveTime.cs:5 | BaseObjective | ObjectiveTime_keyword, completed, day, failed, override_offset, override_type, time |
| `TreasureChest` | ObjectiveTreasureChest | ObjectiveTreasureChest.cs:6 | BaseObjective | ObjectiveLocateSupplies_keyword, ObjectiveNearby_keyword, ObjectiveTreasureChest_keyword, Projector, TreasureRadiusReduction, alt_block, block, blocks_per_reduction, completed, container_type, default_radius, destroyed_block_count, direct_nav_object, direction… |
| `TwitchVote` | ObjectiveTwitchVote | ObjectiveTwitchVote.cs:6 | BaseObjective | ObjectiveAssemble_keyword, vote_type |
| `Wear` | ObjectiveWear | ObjectiveWear.cs:4 | BaseObjective | ObjectiveWear_keyword, expected_item_id |

- Общие ключи промежуточной базы `ObjectiveBaseFetchContainer` (ObjectiveBaseFetchContainer.cs:4): ObjectiveFetchContainer_keyword, default_container, expected_item_id, item_count, questItem, quest_item, quest_item_ID
- Общие ключи промежуточной базы `ObjectiveFetch` (ObjectiveFetch.cs:5): INVALID, ObjectiveFetch_keyword, count, expected_item_id, items, itemswithcount, keep_items
- Общие ключи промежуточной базы `ObjectiveGoto` (ObjectiveGoto.cs:5): ObjectiveGoto_keyword, POIName, POINameKey, allow_current_poi, biome_filter, biome_filter_type, completed, direction, directionfull, distance, failed, gotolocation, location, location_name, location_tag, name, position, quest_whiterivercitizen1, trader, ui_game_symbol_map_trader
- Общие ключи промежуточной базы `ObjectiveRandomGoto` (ObjectiveRandomGoto.cs:5): ObjectiveRallyPointHeadTo, biome_filter, biome_filter_type, completed, completion_distance, distance, failed, position, ui_game_symbol_quest
- Ключи базового `BaseObjective` (BaseObjective.cs:5): force_phase_finish, hidden, nav_object, objective_hidden, objective_optional, objective_phase, objective_state, optional, phase, value

## Q. Награды квестов

- Базовый класс: `BaseReward`; в XML задаётся как `Reward`+Имя (QuestsFromXml.cs:378)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Exp` | RewardExp | RewardExp.cs:4 | BaseReward | RewardExp_keyword, _xpFromQuest, quest, ui_game_symbol_trophy |
| `Item` | RewardItem | RewardItem.cs:5 | BaseReward | ItemIconAtlas, basics, books, building, chemicals, clothing, dukes, mods, resources, science, ui_game_symbol_assemble, ui_game_symbol_book, ui_game_symbol_chair, ui_game_symbol_fork… |
| `Level` | RewardLevel | RewardLevel.cs:4 | BaseReward | RewardLevel_keyword, ui_game_symbol_trophy |
| `LootItem` | RewardLootItem | RewardLootItem.cs:4 | BaseReward | ItemIconAtlas, basics, books, building, chemicals, clothing, loot_tier, mods, resources, science, ui_game_symbol_assemble, ui_game_symbol_book, ui_game_symbol_chair, ui_game_symbol_fork… |
| `Quest` | RewardQuest | RewardQuest.cs:4 | BaseReward | RewardQuest_keyword, chainquest, quest, ui_game_symbol_quest |
| `Recipe` | RewardRecipe | RewardRecipe.cs:3 | BaseReward | RewardRecipe_keyword, ui_game_symbol_hammer |
| `ShowMessageWindow` | RewardShowMessageWindow | RewardShowMessageWindow.cs:3 | BaseReward | message, title, ui_game_symbol_pen |
| `Skill` | RewardSkill | RewardSkill.cs:4 | BaseReward | RewardSkill_keyword |
| `SkillPoints` | RewardSkillPoints | RewardSkillPoints.cs:3 | BaseReward | RewardSkillPoint_keyword, ui_game_symbol_skills |
| `TreasureItem` | RewardTreasureItem | RewardTreasureItem.cs:4 | BaseReward | ItemIconAtlas, treasurecontainer, ui_game_symbol_hand |

- Ключи базового `BaseReward` (BaseReward.cs:1): UIAtlas, aftercomplete, chainreward, complete, hidden, ischosen, isfixed, optional, stage, start, value

## R. Действия квестов

- Базовый класс: `BaseQuestAction`; в XML задаётся как `QuestAction`+Имя (QuestsFromXml.cs:151)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `GameEvent` | QuestActionGameEvent | QuestActionGameEvent.cs:3 | BaseQuestAction | event |
| `SetCVar` | QuestActionSetCVar | QuestActionSetCVar.cs:3 | BaseQuestAction | cvar |
| `ShowMessageWindow` | QuestActionShowMessageWindow | QuestActionShowMessageWindow.cs:3 | BaseQuestAction | message, title, ui_game_symbol_pen |
| `SpawnEnemy` | QuestActionSpawnEnemy | QuestActionSpawnEnemy.cs:7 | BaseQuestAction |  |
| `SpawnGSEnemy` | QuestActionSpawnGSEnemy | QuestActionSpawnGSEnemy.cs:6 | BaseQuestAction | count, gamestage_list |
| `TrackChallenge` | QuestActionTrackChallenge | QuestActionTrackChallenge.cs:4 | BaseQuestAction | challenge |
| `TrackQuest` | QuestActionTrackQuest | QuestActionTrackQuest.cs:3 | BaseQuestAction |  |
| `TreasureChest` | QuestActionTreasureChest | QuestActionTreasureChest.cs:4 | BaseQuestAction | treasurecontainer |
| `UnlockPOI` | QuestActionUnlockPOI | QuestActionUnlockPOI.cs:3 | BaseQuestAction |  |

- Ключи базового `BaseQuestAction` (BaseQuestAction.cs:5): delay, on_complete, phase, value

## S. Критерии квестов

- Базовый класс: `BaseQuestCriteria`; в XML задаётся как `QuestCriteria`+Имя (QuestsFromXml.cs:462)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Level` | QuestCriteriaLevel | QuestCriteriaLevel.cs:1 | BaseQuestCriteria |  |
| `POIWithinDistance` | QuestCriteriaPOIWithinDistance | QuestCriteriaPOIWithinDistance.cs:1 | BaseQuestCriteria |  |


## T. Действия диалогов

- Базовый класс: `BaseDialogAction`; в XML задаётся как `DialogAction`+Имя (DialogFromXml.cs:238)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `AddBuff` | DialogActionAddBuff | DialogActionAddBuff.cs:3 | BaseDialogAction |  |
| `AddItem` | DialogActionAddItem | DialogActionAddItem.cs:5 | BaseDialogAction |  |
| `AddQuest` | DialogActionAddQuest | DialogActionAddQuest.cs:3 | BaseDialogAction | questunavailable |
| `CompleteQuest` | DialogActionCompleteQuest | DialogActionCompleteQuest.cs:4 | BaseDialogAction |  |
| `Trader` | DialogActionTrader | DialogActionTrader.cs:3 | BaseDialogAction | drone_attack_mode_aggressive, drone_attack_mode_passive, drone_command_follow, drone_command_heal, drone_command_stay, drone_commands_unstuck, drone_dont_heal_allies, drone_heal_allies, drone_light_off, drone_light_on, drone_storage, reset_quests, restock, trade… |
| `Voice` | DialogActionVoice | DialogActionVoice.cs:3 | BaseDialogAction |  |


## U. Требования диалогов

- Базовый класс: `BaseDialogRequirement`; в XML задаётся как `DialogRequirement`+Имя (DialogFromXml.cs:266)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `Admin` | DialogRequirementAdmin | DialogRequirementAdmin.cs:3 | BaseDialogRequirement | RequirementAdmin_keyword |
| `Buff` | DialogRequirementBuff | DialogRequirementBuff.cs:3 | BaseDialogRequirement | RequirementBuff_keyword |
| `CanTrade` | DialogRequirementCanTrade | DialogRequirementCanTrade.cs:4 | BaseDialogRequirement |  |
| `CheckCVar` | DialogRequirementCheckCVar | DialogRequirementCheckCVar.cs:3 | BaseDialogRequirement |  |
| `DroneState` | DialogRequirementDroneState | DialogRequirementDroneState.cs:4 | BaseDialogRequirement | Heal, LightOff, LightOn |
| `QuestStatus` | DialogRequirementQuestStatus | DialogRequirementQuestStatus.cs:3 | BaseDialogRequirement |  |
| `QuestTier` | DialogRequirementQuestTier | DialogRequirementQuestTier.cs:3 | BaseDialogRequirement |  |
| `QuestTierHighest` | DialogRequirementQuestTierHighest | DialogRequirementQuestTierHighest.cs:4 | BaseDialogRequirement | DisableQuesting |
| `QuestsAvailable` | DialogRequirementQuestsAvailable | DialogRequirementQuestsAvailable.cs:4 | BaseDialogRequirement | introquest |
| `Skill` | DialogRequirementSkill | DialogRequirementSkill.cs:4 | BaseDialogRequirement |  |


## V. Требования лута (loot.xml)

- Базовый класс: `BaseLootEntryRequirement`; в XML задаётся как `LootEntryRequirement`+Имя (LootFromXml.cs:128) — своя система, не RequirementBase


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `BaseOperationLootEntryRequirement` | BaseOperationLootEntryRequirement | BaseOperationLootEntryRequirement.cs:5 | BaseLootEntryRequirement | operation |
| `Biome` | LootEntryRequirementBiome | LootEntryRequirementBiome.cs:4 | BaseLootEntryRequirement | biomes |
| `CVar` | LootEntryRequirementCVar | LootEntryRequirementCVar.cs:4 | BaseOperationLootEntryRequirement | cvar, value |
| `Progression` | LootEntryRequirementProgression | LootEntryRequirementProgression.cs:4 | BaseOperationLootEntryRequirement | name, value |
| `QuestTags` | LootEntryRequirementQuestTags | LootEntryRequirementQuestTags.cs:4 | BaseLootEntryRequirement | quest_tags |
| `RandomRoll` | LootEntryRequirementRandomRoll | LootEntryRequirementRandomRoll.cs:5 | BaseOperationLootEntryRequirement | min_max, value |
| `SandboxOption` | LootEntryRequirementSandboxOption | LootEntryRequirementSandboxOption.cs:6 | BaseOperationLootEntryRequirement | option, value |

- Общие ключи промежуточной базы `BaseOperationLootEntryRequirement` (BaseOperationLootEntryRequirement.cs:5): operation

## W. Цели челленджей

- Базовый класс: `BaseChallengeObjective`; в XML задаётся как `Challenges.ChallengeObjective`+Имя (ChallengesFromXml.cs:179)


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `ChallengeBaseTrackedItemObjective` | ChallengeBaseTrackedItemObjective | Challenges/ChallengeBaseTrackedItemObjective.cs:6 | BaseChallengeObjective | disable_tracking, item, override_tracker_index, quest_resource, track_distance |
| `ChallengeObjectiveBlockPlace` | ChallengeObjectiveBlockPlace | Challenges/ChallengeObjectiveBlockPlace.cs:6 | BaseChallengeObjective | alternate_item, block, xuiWorldPrefabsPlace |
| `ChallengeObjectiveBlockUpgrade` | ChallengeObjectiveBlockUpgrade | Challenges/ChallengeObjectiveBlockUpgrade.cs:6 | BaseChallengeObjective | block, challengeObjectiveUpgrade, held, needed_resource, needed_resource_count |
| `ChallengeObjectiveBloodmoon` | ChallengeObjectiveBloodmoon | Challenges/ChallengeObjectiveBloodmoon.cs:5 | BaseChallengeObjective | challengeObjectiveBloodMoonCompleted |
| `ChallengeObjectiveChallengeComplete` | ChallengeObjectiveChallengeComplete | Challenges/ChallengeObjectiveChallengeComplete.cs:7 | BaseChallengeObjective | Challenges, challenge, challengeObjectiveComplete, challengeObjectiveRedeem, challengeTargetAnyChallenge, is_group, is_redeemed |
| `ChallengeObjectiveChallengeStatAwarded` | ChallengeObjectiveChallengeStatAwarded | Challenges/ChallengeObjectiveChallengeStatAwarded.cs:6 | BaseChallengeObjective | challenge_stat, quest_resource, stat_text, stat_text_key, track_distance, tracker_index, tracker_nav_object |
| `ChallengeObjectiveCraft` | ChallengeObjectiveCraft | Challenges/ChallengeObjectiveCraft.cs:6 | BaseChallengeObjective | item, lblContextActionCraft |
| `ChallengeObjectiveCureDebuff` | ChallengeObjectiveCureDebuff | Challenges/ChallengeObjectiveCureDebuff.cs:6 | BaseChallengeObjective | challengeObjectiveCure, debuff, item |
| `ChallengeObjectiveEnterBiome` | ChallengeObjectiveEnterBiome | Challenges/ChallengeObjectiveEnterBiome.cs:6 | BaseChallengeObjective | biome, biome_, challengeObjectiveEnter |
| `ChallengeObjectiveGather` | ChallengeObjectiveGather | Challenges/ChallengeObjectiveGather.cs:5 | ChallengeBaseTrackedItemObjective | challengeObjectiveGather |
| `ChallengeObjectiveGatherByTag` | ChallengeObjectiveGatherByTag | Challenges/ChallengeObjectiveGatherByTag.cs:6 | ChallengeBaseTrackedItemObjective | challengeObjectiveGather, gather_tags, target_name, target_name_key |
| `ChallengeObjectiveGatherIngredient` | ChallengeObjectiveGatherIngredient | Challenges/ChallengeObjectiveGatherIngredient.cs:6 | ChallengeBaseTrackedItemObjective | challengeObjectiveGather |
| `ChallengeObjectiveHarvest` | ChallengeObjectiveHarvest | Challenges/ChallengeObjectiveHarvest.cs:6 | ChallengeBaseTrackedItemObjective | block_tag, challengeObjectiveHarvest, held, is_block, required_held |
| `ChallengeObjectiveHarvestByTag` | ChallengeObjectiveHarvestByTag | Challenges/ChallengeObjectiveHarvestByTag.cs:6 | ChallengeBaseTrackedItemObjective | block_tag, challengeObjectiveHarvest, harvest_tags, held, is_block, override_nav_object, quest_resource, required_held, target_name, target_name_key |
| `ChallengeObjectiveHold` | ChallengeObjectiveHold | Challenges/ChallengeObjectiveHold.cs:6 | BaseChallengeObjective | challengeObjectiveHold, item |
| `ChallengeObjectiveKill` | ChallengeObjectiveKill | Challenges/ChallengeObjectiveKill.cs:6 | BaseChallengeObjective | biome_, challengeObjectiveKill, challengeObjectiveKillIn, entity_names, is_enemy |
| `ChallengeObjectiveKillByTag` | ChallengeObjectiveKillByTag | Challenges/ChallengeObjectiveKillByTag.cs:6 | BaseChallengeObjective | biome_, challengeObjectiveKill, challengeObjectiveKillIn, entity_tags, is_enemy, is_twitch_spawn, killed_has_bufftag, killer_has_bufftag, target_name, target_name_key |
| `ChallengeObjectiveLootContainer` | ChallengeObjectiveLootContainer | Challenges/ChallengeObjectiveLootContainer.cs:5 | BaseChallengeObjective | ObjectiveLootContainer_keyword |
| `ChallengeObjectiveMeetTrader` | ChallengeObjectiveMeetTrader | Challenges/ChallengeObjectiveMeetTrader.cs:6 | BaseChallengeObjective | challengeObjectiveMeet, challengeObjectiveMeetAnyTrader, trader_name |
| `ChallengeObjectiveQuestComplete` | ChallengeObjectiveQuestComplete | Challenges/ChallengeObjectiveQuestComplete.cs:6 | BaseChallengeObjective | challengeObjectiveQuestCompleted, challengeTargetAnyQuest, quest_tag, quest_text_key, tier |
| `ChallengeObjectiveScrap` | ChallengeObjectiveScrap | Challenges/ChallengeObjectiveScrap.cs:6 | BaseChallengeObjective | challengeObjectiveScrap, item, xuiItems |
| `ChallengeObjectiveSpendSkillPoint` | ChallengeObjectiveSpendSkillPoint | Challenges/ChallengeObjectiveSpendSkillPoint.cs:6 | BaseChallengeObjective | ObjectiveSpendSkillPoints_keyword, Skills, goAnyValue, skill_name |
| `ChallengeObjectiveSurvive` | ChallengeObjectiveSurvive | Challenges/ChallengeObjectiveSurvive.cs:5 | BaseChallengeObjective | challengeObjectiveSurvive |
| `ChallengeObjectiveTime` | ChallengeObjectiveTime | Challenges/ChallengeObjectiveTime.cs:6 | BaseChallengeObjective | biome_, challengeObjectiveTime, challengeObjectiveTimeInBiome, max_time, timeAbbreviationSeconds |
| `ChallengeObjectiveTrader` | ChallengeObjectiveTrader | Challenges/ChallengeObjectiveTrader.cs:6 | BaseChallengeObjective | challengeObjectiveBuyItems, challengeObjectiveBuyItemsFrom, challengeObjectiveSellItems, challengeObjectiveSellItemsTo, is_buy, trader_name |
| `ChallengeObjectiveTwitch` | ChallengeObjectiveTwitch | Challenges/ChallengeObjectiveTwitch.cs:7 | BaseChallengeObjective | challengeObjectiveTwitchBadActions, challengeObjectiveTwitchBitPotRewarded, challengeObjectiveTwitchBossHordesDefeated, challengeObjectiveTwitchChannelPointRedeems, challengeObjectiveTwitchEnableExtras, challengeObjectiveTwitchEnabled, challengeObjectiveTwitchGoodActions, challengeObjectiveTwitchHelperRewards, challengeObjectiveTwitchPimpPotRewarded, challengeObjectiveTwitchVotesCompleted, objective_param, objective_type |
| `ChallengeObjectiveUseItem` | ChallengeObjectiveUseItem | Challenges/ChallengeObjectiveUseItem.cs:6 | BaseChallengeObjective | challengeObjectiveUse, item, item_tags, override_text, override_text_key |
| `ChallengeObjectiveWear` | ChallengeObjectiveWear | Challenges/ChallengeObjectiveWear.cs:6 | BaseChallengeObjective | challengeObjectiveWear, item, tags, wear_name, wear_name_key |
| `ChallengeObjectiveWindowOpen` | ChallengeObjectiveWindowOpen | Challenges/ChallengeObjectiveWindowOpen.cs:5 | BaseChallengeObjective | ObjectiveOpenWindow_keyword, windowpaging, xui |

- Общие ключи промежуточной базы `ChallengeBaseTrackedItemObjective` (Challenges/ChallengeBaseTrackedItemObjective.cs:6): disable_tracking, item, override_tracker_index, quest_resource, track_distance
- Ключи базового `BaseChallengeObjective` (Challenges/BaseChallengeObjective.cs:6): biome, count, show_requirements

## X. GameEvent: действия (`<action class="...">`)

- Базовый класс: `BaseAction`; в XML задаётся как `GameEvent.SequenceActions.Action`+Имя (GameEventsFromXml.cs:168); также Loop/Wait/Decision/Requirement-префиксы


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `ActionAddAllPlayersToGroup` | ActionAddAllPlayersToGroup | GameEvent.SequenceActions/ActionAddAllPlayersToGroup.cs:6 | BaseAction | group_name, twitch_negative |
| `ActionAddBuff` | ActionAddBuff | GameEvent.SequenceActions/ActionAddBuff.cs:5 | ActionBaseTargetAction | alt_vision_buff_name, buff_name, check_already_exists, duration, removes_buff, sequence_link |
| `ActionAddChatMessage` | ActionAddChatMessage | GameEvent.SequenceActions/ActionAddChatMessage.cs:5 | ActionBaseClientAction | text, text_key |
| `ActionAddClosestEntityToGroup` | ActionAddClosestEntityToGroup | GameEvent.SequenceActions/ActionAddClosestEntityToGroup.cs:7 | BaseAction | entity_tags, exclude_target, group_name, max_distance, target_is_owner, twitch_negative |
| `ActionAddEntitiesToGroup` | ActionAddEntitiesToGroup | GameEvent.SequenceActions/ActionAddEntitiesToGroup.cs:7 | BaseAction | allow_players, entity_state, entity_tags, exclude_target, group_name, max_distance, target_is_owner, twitch_negative, y_height |
| `ActionAddItemDurability` | ActionAddItemDurability | GameEvent.SequenceActions/ActionAddItemDurability.cs:5 | ActionBaseItemAction | amount, is_negative, is_percent |
| `ActionAddItems` | ActionAddItems | GameEvent.SequenceActions/ActionAddItems.cs:6 | ActionBaseClientAction | added_item_counts, added_items |
| `ActionAddPartyToGroup` | ActionAddPartyToGroup | GameEvent.SequenceActions/ActionAddPartyToGroup.cs:6 | BaseAction | exclude_target, exclude_twitch_active, group_name, twitch_negative |
| `ActionAddPlayerLevel` | ActionAddPlayerLevel | GameEvent.SequenceActions/ActionAddPlayerLevel.cs:5 | ActionBaseClientAction | _xpOther, levels |
| `ActionAddPlayerToGroup` | ActionAddPlayerToGroup | GameEvent.SequenceActions/ActionAddPlayerToGroup.cs:6 | BaseAction | group_name, player_name, twitch_negative |
| `ActionAddQuest` | ActionAddQuest | GameEvent.SequenceActions/ActionAddQuest.cs:5 | ActionBaseClientAction | notify, quest |
| `ActionAddRandomBuff` | ActionAddRandomBuff | GameEvent.SequenceActions/ActionAddRandomBuff.cs:5 | ActionBaseTargetAction | buff_names, removes_buff |
| `ActionAddSkillPoints` | ActionAddSkillPoints | GameEvent.SequenceActions/ActionAddSkillPoints.cs:10 | ActionBaseClientAction | Earn, skill_points |
| `ActionAddSpawnedEntitiesToGroup` | ActionAddSpawnedEntitiesToGroup | GameEvent.SequenceActions/ActionAddSpawnedEntitiesToGroup.cs:6 | BaseAction | entity_tags, exclude_buff, group_name, target_only |
| `ActionAddStartingItems` | ActionAddStartingItems | GameEvent.SequenceActions/ActionAddStartingItems.cs:5 | ActionBaseClientAction |  |
| `ActionAddXP` | ActionAddXP | GameEvent.SequenceActions/ActionAddXP.cs:5 | ActionBaseClientAction | xp_amount |
| `ActionAddXPDeficit` | ActionAddXPDeficit | GameEvent.SequenceActions/ActionAddXPDeficit.cs:5 | ActionBaseClientAction | xp_amount |
| `ActionBaseBlockAction` | ActionBaseBlockAction | GameEvent.SequenceActions/ActionBaseBlockAction.cs:8 | BaseAction | allow_terrain, block_tags, exclude_tags, inner_offset, max_count, max_offset, min_offset, random_chance, safe_allowed, spacing |
| `ActionBaseClientAction` | ActionBaseClientAction | GameEvent.SequenceActions/ActionBaseClientAction.cs:5 | ActionBaseTargetAction |  |
| `ActionBaseContainersAction` | ActionBaseContainersAction | GameEvent.SequenceActions/ActionBaseContainersAction.cs:6 | BaseAction | max_distance, new_name, targeting_type, viewer |
| `ActionBaseItemAction` | ActionBaseItemAction | GameEvent.SequenceActions/ActionBaseItemAction.cs:8 | ActionBaseClientAction | count, count_type, items_location, items_tags |
| `ActionBaseSpawn` | ActionBaseSpawn | GameEvent.SequenceActions/ActionBaseSpawn.cs:8 | BaseAction | add_to_group, air_spawn, attack_target, clear_position_on_complete, entity_group, entity_names, ignore_multiplier, is_aggressive, max_distance, min_distance, party_addition, raycast_offset, safe_spawn, single_choice… |
| `ActionBaseTargetAction` | ActionBaseTargetAction | GameEvent.SequenceActions/ActionBaseTargetAction.cs:6 | BaseAction | target_group |
| `ActionBaseTeleport` | ActionBaseTeleport | GameEvent.SequenceActions/ActionBaseTeleport.cs:6 | ActionBaseTargetAction | teleport_delay |
| `ActionBeltTooltip` | ActionBeltTooltip | GameEvent.SequenceActions/ActionBeltTooltip.cs:5 | ActionBaseClientAction | sound, text, text_key |
| `ActionBlockAnimateBlock` | ActionBlockAnimateBlock | GameEvent.SequenceActions/ActionBlockAnimateBlock.cs:8 | ActionBaseBlockAction | animation_bool, animation_bool_value, animation_integer, animation_integer_value, animation_trigger |
| `ActionBlockDoorState` | ActionBlockDoorState | GameEvent.SequenceActions/ActionBlockDoorState.cs:5 | ActionBaseBlockAction | animate, set_lock, set_open, trader_only |
| `ActionBlockDowngrade` | ActionBlockDowngrade | GameEvent.SequenceActions/ActionBlockDowngrade.cs:5 | ActionBaseBlockAction |  |
| `ActionBlockGameEvent` | ActionBlockGameEvent | GameEvent.SequenceActions/ActionBlockGameEvent.cs:6 | ActionBaseBlockAction | game_events |
| `ActionBlockGrowCrops` | ActionBlockGrowCrops | GameEvent.SequenceActions/ActionBlockGrowCrops.cs:5 | ActionBaseBlockAction |  |
| `ActionBlockHealth` | ActionBlockHealth | GameEvent.SequenceActions/ActionBlockHealth.cs:6 | ActionBaseBlockAction | health_amount, health_state |
| `ActionBlockPickup` | ActionBlockPickup | GameEvent.SequenceActions/ActionBlockPickup.cs:6 | ActionBaseBlockAction |  |
| `ActionBlockReplace` | ActionBlockReplace | GameEvent.SequenceActions/ActionBlockReplace.cs:5 | ActionBaseBlockAction | block_to, empty_only |
| `ActionBlockReplaceAttack` | ActionBlockReplaceAttack | GameEvent.SequenceActions/ActionBlockReplaceAttack.cs:6 | ActionBlockReplace | refund_on_remove, remove_sound, time_alive |
| `ActionBlockTriggerFall` | ActionBlockTriggerFall | GameEvent.SequenceActions/ActionBlockTriggerFall.cs:6 | ActionBaseBlockAction |  |
| `ActionBlockTriggerMines` | ActionBlockTriggerMines | GameEvent.SequenceActions/ActionBlockTriggerMines.cs:6 | ActionBaseBlockAction | use_trigger |
| `ActionBlockUpgrade` | ActionBlockUpgrade | GameEvent.SequenceActions/ActionBlockUpgrade.cs:5 | ActionBaseBlockAction |  |
| `ActionCallGameEvent` | ActionCallGameEvent | GameEvent.SequenceActions/ActionCallGameEvent.cs:6 | BaseAction | game_events, target_group |
| `ActionClearGroup` | ActionClearGroup | GameEvent.SequenceActions/ActionClearGroup.cs:5 | BaseAction | group_name |
| `ActionCloseWindow` | ActionCloseWindow | GameEvent.SequenceActions/ActionCloseWindow.cs:5 | ActionBaseClientAction | window |
| `ActionCompleteChallenge` | ActionCompleteChallenge | GameEvent.SequenceActions/ActionCompleteChallenge.cs:5 | ActionBaseClientAction | challenges, force_redeem |
| `ActionDelay` | ActionDelay | GameEvent.SequenceActions/ActionDelay.cs:6 | BaseAction | time |
| `ActionDestroySafeZone` | ActionDestroySafeZone | GameEvent.SequenceActions/ActionDestroySafeZone.cs:8 | BaseAction | Sphere, buffTwitchDontBreakLeg, destruction_type, new_name, playerSignWood1x3, viewer |
| `ActionDropHeldItem` | ActionDropHeldItem | GameEvent.SequenceActions/ActionDropHeldItem.cs:8 | ActionBaseItemAction | DroppedLootContainerTwitch, drop_sound |
| `ActionDropItems` | ActionDropItems | GameEvent.SequenceActions/ActionDropItems.cs:8 | ActionBaseItemAction | DroppedLootContainerTwitch, drop_sound, replaced_by_item |
| `ActionEjectFromVehicle` | ActionEjectFromVehicle | GameEvent.SequenceActions/ActionEjectFromVehicle.cs:5 | ActionBaseTargetAction |  |
| `ActionEmptyContainers` | ActionEmptyContainers | GameEvent.SequenceActions/ActionEmptyContainers.cs:6 | ActionBaseContainersAction | include_fuel, include_inputs, include_outputs, include_tools |
| `ActionEnemyToCrawler` | ActionEnemyToCrawler | GameEvent.SequenceActions/ActionEnemyToCrawler.cs:5 | ActionBaseTargetAction |  |
| `ActionExplodePosition` | ActionExplodePosition | GameEvent.SequenceActions/ActionExplodePosition.cs:6 | BaseAction | blast_power, block_damage, block_radius, block_tags, entity_damage, entity_radius, ignore_heatmap, particle_index |
| `ActionExplodeTarget` | ActionExplodeTarget | GameEvent.SequenceActions/ActionExplodeTarget.cs:5 | ActionBaseTargetAction | blast_power, block_damage, block_radius, block_tags, entity_damage, entity_radius, ignore_heatmap, particle_index |
| `ActionFailQuest` | ActionFailQuest | GameEvent.SequenceActions/ActionFailQuest.cs:5 | ActionBaseClientAction | quest, remove_quest |
| `ActionFillArea` | ActionFillArea | GameEvent.SequenceActions/ActionFillArea.cs:8 | BaseAction | Sphere, block, block_tags, destroy_claim, exclude_block_tags, fill_type, max_density, new_name, playerSignWood1x3, replace_all, terrDirtTwitch, viewer |
| `ActionFillSafeZone` | ActionFillSafeZone | GameEvent.SequenceActions/ActionFillSafeZone.cs:8 | BaseAction | Sphere, block, block_tags, destroy_claim, fill_type, new_name, playerSignWood1x3, terrDirtTwitch, viewer |
| `ActionFlipRotation` | ActionFlipRotation | GameEvent.SequenceActions/ActionFlipRotation.cs:6 | ActionBaseClientAction |  |
| `ActionGetLandClaimPosition` | ActionGetLandClaimPosition | GameEvent.SequenceActions/ActionGetLandClaimPosition.cs:6 | BaseAction |  |
| `ActionGetNearbyPoint` | ActionGetNearbyPoint | GameEvent.SequenceActions/ActionGetNearbyPoint.cs:6 | BaseAction | air_spawn, max_distance, min_distance, safe_spawn, target_group, target_type, yoffset |
| `ActionKill` | ActionKill | GameEvent.SequenceActions/ActionKill.cs:5 | ActionBaseTargetAction |  |
| `ActionModifyCVar` | ActionModifyCVar | GameEvent.SequenceActions/ActionModifyCVar.cs:5 | ActionBaseClientAction | cvar, operation, value |
| `ActionModifyEntityStat` | ActionModifyEntityStat | GameEvent.SequenceActions/ActionModifyEntityStat.cs:5 | ActionBaseClientAction | is_percent, operation, stat, value |
| `ActionModifyProgression` | ActionModifyProgression | GameEvent.SequenceActions/ActionModifyProgression.cs:5 | ActionBaseClientAction | modify_type, progression_names, values |
| `ActionModifyVarBool` | ActionModifyVarBool | GameEvent.SequenceActions/ActionModifyVarBool.cs:5 | ActionBaseClientAction | value, var_name |
| `ActionModifyVarFloat` | ActionModifyVarFloat | GameEvent.SequenceActions/ActionModifyVarFloat.cs:5 | ActionBaseClientAction | operation, value, var_name |
| `ActionModifyVarInt` | ActionModifyVarInt | GameEvent.SequenceActions/ActionModifyVarInt.cs:5 | ActionBaseClientAction | min_value, operation, value, var_name |
| `ActionPOIReset` | ActionPOIReset | GameEvent.SequenceActions/ActionPOIReset.cs:8 | BaseAction |  |
| `ActionPOISetLightState` | ActionPOISetLightState | GameEvent.SequenceActions/ActionPOISetLightState.cs:8 | BaseAction | enable_lights, index_block_name |
| `ActionPauseBuff` | ActionPauseBuff | GameEvent.SequenceActions/ActionPauseBuff.cs:5 | ActionBaseClientAction | buff_tags, check_already_exists, state |
| `ActionPlaySound` | ActionPlaySound | GameEvent.SequenceActions/ActionPlaySound.cs:8 | ActionBaseTargetAction | behind_player, can_disable, delay, inside_head, loop_duration, sound |
| `ActionPrimeEntity` | ActionPrimeEntity | GameEvent.SequenceActions/ActionPrimeEntity.cs:5 | ActionBaseTargetAction | override_time |
| `ActionPullEntities` | ActionPullEntities | GameEvent.SequenceActions/ActionPullEntities.cs:8 | BaseAction | max_distance, min_distance, pull_sound, target_group |
| `ActionPushEntity` | ActionPushEntity | GameEvent.SequenceActions/ActionPushEntity.cs:6 | ActionBaseTargetAction | direction, distance |
| `ActionRagdoll` | ActionRagdoll | GameEvent.SequenceActions/ActionRagdoll.cs:5 | ActionBaseTargetAction | stun_duration |
| `ActionRageZombies` | ActionRageZombies | GameEvent.SequenceActions/ActionRageZombies.cs:5 | ActionBaseTargetAction | speed_percent, time |
| `ActionRandomTeleport` | ActionRandomTeleport | GameEvent.SequenceActions/ActionRandomTeleport.cs:6 | ActionBaseTeleport | max_distance, max_tries, min_distance |
| `ActionRandomizeRotation` | ActionRandomizeRotation | GameEvent.SequenceActions/ActionRandomizeRotation.cs:6 | ActionBaseClientAction |  |
| `ActionRemoveBuff` | ActionRemoveBuff | GameEvent.SequenceActions/ActionRemoveBuff.cs:5 | ActionBaseTargetAction | buff_name |
| `ActionRemoveBuffsByTag` | ActionRemoveBuffsByTag | GameEvent.SequenceActions/ActionRemoveBuffsByTag.cs:5 | ActionBaseTargetAction | buff_tag |
| `ActionRemoveDeathBuffs` | ActionRemoveDeathBuffs | GameEvent.SequenceActions/ActionRemoveDeathBuffs.cs:5 | ActionBaseTargetAction | exclude_tags |
| `ActionRemoveEntities` | ActionRemoveEntities | GameEvent.SequenceActions/ActionRemoveEntities.cs:8 | BaseAction | target_group |
| `ActionRemoveFuel` | ActionRemoveFuel | GameEvent.SequenceActions/ActionRemoveFuel.cs:5 | ActionBaseTargetAction |  |
| `ActionRemoveItems` | ActionRemoveItems | GameEvent.SequenceActions/ActionRemoveItems.cs:5 | ActionBaseItemAction |  |
| `ActionRemoveSpawnedBlocks` | ActionRemoveSpawnedBlocks | GameEvent.SequenceActions/ActionRemoveSpawnedBlocks.cs:5 | BaseAction | despawn, target_only |
| `ActionRemoveVehicles` | ActionRemoveVehicles | GameEvent.SequenceActions/ActionRemoveVehicles.cs:7 | ActionRemoveEntities | DroppedLootContainerTwitch, return_fuel, return_items, return_vehicle_type |
| `ActionRenameSigns` | ActionRenameSigns | GameEvent.SequenceActions/ActionRenameSigns.cs:7 | ActionBaseContainersAction |  |
| `ActionReplaceBuff` | ActionReplaceBuff | GameEvent.SequenceActions/ActionReplaceBuff.cs:5 | ActionBaseTargetAction | replace_buff, replace_with_buff |
| `ActionReplaceEntities` | ActionReplaceEntities | GameEvent.SequenceActions/ActionReplaceEntities.cs:8 | ActionBaseTargetAction | attack_target, entity_names, single_choice |
| `ActionReplaceItems` | ActionReplaceItems | GameEvent.SequenceActions/ActionReplaceItems.cs:5 | ActionBaseItemAction | replaced_by_item |
| `ActionReplaceItemsContainers` | ActionReplaceItemsContainers | GameEvent.SequenceActions/ActionReplaceItemsContainers.cs:6 | ActionBaseContainersAction | include_outputs, items_tags, replaced_by_item |
| `ActionResetMap` | ActionResetMap | GameEvent.SequenceActions/ActionResetMap.cs:5 | ActionBaseClientAction | remove_discovery, remove_waypoints |
| `ActionResetPlayerData` | ActionResetPlayerData | GameEvent.SequenceActions/ActionResetPlayerData.cs:6 | ActionBaseClientAction | IntroComplete, _craftCount_, land_claim, remove_backpack, remove_bedroll, remove_challenges, remove_landclaims, remove_quests, reset_books, reset_crafting, reset_levels, reset_skills, reset_stats |
| `ActionResetRegions` | ActionResetRegions | GameEvent.SequenceActions/ActionResetRegions.cs:8 | BaseAction | reset_type |
| `ActionResetSleepers` | ActionResetSleepers | GameEvent.SequenceActions/ActionResetSleepers.cs:5 | BaseAction |  |
| `ActionRespawnEntities` | ActionRespawnEntities | GameEvent.SequenceActions/ActionRespawnEntities.cs:8 | BaseAction | add_to_group, is_multi, respawn_sound, target_group |
| `ActionRespawnEntity` | ActionRespawnEntity | GameEvent.SequenceActions/ActionRespawnEntity.cs:7 | BaseAction | add_to_group, delay, respawn_sound, target_group |
| `ActionSetDayTime` | ActionSetDayTime | GameEvent.SequenceActions/ActionSetDayTime.cs:5 | BaseAction | day, hours, minutes |
| `ActionSetEventFlag` | ActionSetEventFlag | GameEvent.SequenceActions/ActionSetEventFlag.cs:5 | ActionBaseTargetAction | duration, enable, event_flag |
| `ActionSetFuel` | ActionSetFuel | GameEvent.SequenceActions/ActionSetFuel.cs:5 | ActionBaseTargetAction | setting_type |
| `ActionSetHordeNight` | ActionSetHordeNight | GameEvent.SequenceActions/ActionSetHordeNight.cs:5 | BaseAction | keep_bm_day |
| `ActionSetInvestigationPosition` | ActionSetInvestigationPosition | GameEvent.SequenceActions/ActionSetInvestigationPosition.cs:5 | ActionBaseTargetAction | is_alert, time |
| `ActionSetItemSlots` | ActionSetItemSlots | GameEvent.SequenceActions/ActionSetItemSlots.cs:5 | ActionBaseClientAction | item_counts, items, items_location, slot_numbers |
| `ActionSetScreenEffect` | ActionSetScreenEffect | GameEvent.SequenceActions/ActionSetScreenEffect.cs:5 | ActionBaseClientAction | fade_time, intensity, screen_effect |
| `ActionSetStorm` | ActionSetStorm | GameEvent.SequenceActions/ActionSetStorm.cs:5 | BaseAction | hours |
| `ActionSetWeather` | ActionSetWeather | GameEvent.SequenceActions/ActionSetWeather.cs:5 | BaseAction | default, time, weather_group |
| `ActionSetupBossGroup` | ActionSetupBossGroup | GameEvent.SequenceActions/ActionSetupBossGroup.cs:6 | BaseAction | boss_group_name, boss_icon1, group_type, minion_group_name |
| `ActionShowMessageWindow` | ActionShowMessageWindow | GameEvent.SequenceActions/ActionShowMessageWindow.cs:5 | ActionBaseClientAction | message, title, ui_game_symbol_pen |
| `ActionShowWindow` | ActionShowWindow | GameEvent.SequenceActions/ActionShowWindow.cs:5 | ActionBaseClientAction | window |
| `ActionShuffleContainers` | ActionShuffleContainers | GameEvent.SequenceActions/ActionShuffleContainers.cs:6 | ActionBaseContainersAction | include_outputs |
| `ActionShuffleItems` | ActionShuffleItems | GameEvent.SequenceActions/ActionShuffleItems.cs:9 | ActionBaseClientAction | items_location |
| `ActionSpawnContainer` | ActionSpawnContainer | GameEvent.SequenceActions/ActionSpawnContainer.cs:5 | ActionBaseSpawn | override_loot_list, override_name |
| `ActionSpawnEntity` | ActionSpawnEntity | GameEvent.SequenceActions/ActionSpawnEntity.cs:6 | ActionBaseSpawn | add_buffs, only_target_players |
| `ActionSpawnEntitySpawner` | ActionSpawnEntitySpawner | GameEvent.SequenceActions/ActionSpawnEntitySpawner.cs:5 | ActionSpawnEntity | Damaged, _spawner, spawn_on_hit, spawner_min |
| `ActionStartHomerun` | ActionStartHomerun | GameEvent.SequenceActions/ActionStartHomerun.cs:6 | ActionBaseTargetAction | duration |
| `ActionTeleport` | ActionTeleport | GameEvent.SequenceActions/ActionTeleport.cs:6 | ActionBaseTeleport | offset_type, target_position |
| `ActionTeleportNearby` | ActionTeleportNearby | GameEvent.SequenceActions/ActionTeleportNearby.cs:6 | ActionBaseTeleport |  |
| `ActionTeleportToSpecial` | ActionTeleportToSpecial | GameEvent.SequenceActions/ActionTeleportToSpecial.cs:7 | ActionBaseClientAction | special_type, teleport_delay |
| `ActionTeleportToTarget` | ActionTeleportToTarget | GameEvent.SequenceActions/ActionTeleportToTarget.cs:7 | ActionBaseTeleport | air_spawn, max_distance, min_distance, safe_spawn, teleport_to_group, yoffset |
| `ActionTimeChange` | ActionTimeChange | GameEvent.SequenceActions/ActionTimeChange.cs:5 | BaseAction | time, time_preset |
| `ActionTwitchAddActionCooldown` | ActionTwitchAddActionCooldown | GameEvent.SequenceActions/ActionTwitchAddActionCooldown.cs:6 | ActionBaseClientAction | action_name, search_type, time |
| `ActionTwitchAddEntitiesToSpawned` | ActionTwitchAddEntitiesToSpawned | GameEvent.SequenceActions/ActionTwitchAddEntitiesToSpawned.cs:6 | ActionBaseTargetAction |  |
| `ActionTwitchAddPoints` | ActionTwitchAddPoints | GameEvent.SequenceActions/ActionTwitchAddPoints.cs:7 | ActionBaseClientAction | amount, award_text, point_type, recipient_type, requester_only, viewer |
| `ActionTwitchChallengeAction` | ActionTwitchChallengeAction | GameEvent.SequenceActions/ActionTwitchChallengeAction.cs:6 | ActionBaseClientAction | objective_param, objective_type |
| `ActionTwitchEndCooldown` | ActionTwitchEndCooldown | GameEvent.SequenceActions/ActionTwitchEndCooldown.cs:6 | ActionBaseClientAction | play_sound |
| `ActionTwitchSendChannelMessage` | ActionTwitchSendChannelMessage | GameEvent.SequenceActions/ActionTwitchSendChannelMessage.cs:6 | ActionBaseClientAction | target, text, text_key, viewer |
| `ActionTwitchStartCooldown` | ActionTwitchStartCooldown | GameEvent.SequenceActions/ActionTwitchStartCooldown.cs:6 | ActionBaseClientAction | time |
| `ActionTwitchStartVote` | ActionTwitchStartVote | GameEvent.SequenceActions/ActionTwitchStartVote.cs:6 | BaseAction | vote_type |
| `ActionTwitchVoteDelay` | ActionTwitchVoteDelay | GameEvent.SequenceActions/ActionTwitchVoteDelay.cs:7 | BaseAction | time |
| `ActionUnloadItems` | ActionUnloadItems | GameEvent.SequenceActions/ActionUnloadItems.cs:7 | ActionBaseItemAction | DroppedLootContainerTwitch |
| `ActionUpdateBossGroup` | ActionUpdateBossGroup | GameEvent.SequenceActions/ActionUpdateBossGroup.cs:5 | BaseAction | group_type |
| `ActionWaitForDead` | ActionWaitForDead | GameEvent.SequenceActions/ActionWaitForDead.cs:7 | BaseAction | phase_on_despawn, target_group |
| `BaseWait` | BaseWait | GameEvent.SequenceActions/BaseWait.cs:5 | BaseAction | condition_type |
| `WaitUntil` | WaitUntil | GameEvent.SequenceActions/WaitUntil.cs:5 | BaseWait |  |
| `WaitWhile` | WaitWhile | GameEvent.SequenceActions/WaitWhile.cs:5 | BaseWait |  |

- Общие ключи промежуточной базы `ActionBaseBlockAction` (GameEvent.SequenceActions/ActionBaseBlockAction.cs:8): allow_terrain, block_tags, exclude_tags, inner_offset, max_count, max_offset, min_offset, random_chance, safe_allowed, spacing
- Общие ключи промежуточной базы `ActionBaseContainersAction` (GameEvent.SequenceActions/ActionBaseContainersAction.cs:6): max_distance, new_name, targeting_type, viewer
- Общие ключи промежуточной базы `ActionBaseItemAction` (GameEvent.SequenceActions/ActionBaseItemAction.cs:8): count, count_type, items_location, items_tags
- Общие ключи промежуточной базы `ActionBaseSpawn` (GameEvent.SequenceActions/ActionBaseSpawn.cs:8): add_to_group, air_spawn, attack_target, clear_position_on_complete, entity_group, entity_names, ignore_multiplier, is_aggressive, max_distance, min_distance, party_addition, raycast_offset, safe_spawn, single_choice, spawn_count, spawn_sound, spawn_type, target_group, yoffset
- Общие ключи промежуточной базы `ActionBaseTargetAction` (GameEvent.SequenceActions/ActionBaseTargetAction.cs:6): target_group
- Общие ключи промежуточной базы `ActionBaseTeleport` (GameEvent.SequenceActions/ActionBaseTeleport.cs:6): teleport_delay
- Общие ключи промежуточной базы `ActionBlockReplace` (GameEvent.SequenceActions/ActionBlockReplace.cs:5): block_to, empty_only
- Общие ключи промежуточной базы `ActionRemoveEntities` (GameEvent.SequenceActions/ActionRemoveEntities.cs:8): target_group
- Общие ключи промежуточной базы `ActionSpawnEntity` (GameEvent.SequenceActions/ActionSpawnEntity.cs:6): add_buffs, only_target_players
- Общие ключи промежуточной базы `BaseWait` (GameEvent.SequenceActions/BaseWait.cs:5): condition_type
- Ключи базового `BaseAction` (GameEvent.SequenceActions/BaseAction.cs:9): ignore_refund, phase, phase_on_complete, phase_on_denied

## Y. GameEvent: требования

- Базовый класс: `BaseRequirement`; в XML задаётся как `GameEvent.SequenceRequirements.Requirement`+Имя


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `BaseOperationRequirement` | BaseOperationRequirement | GameEvent.SequenceRequirements/BaseOperationRequirement.cs:6 | BaseRequirement | operation |
| `RequirementCVar` | RequirementCVar | GameEvent.SequenceRequirements/RequirementCVar.cs:5 | BaseOperationRequirement | cvar, value |
| `RequirementEventActive` | RequirementEventActive | GameEvent.SequenceRequirements/RequirementEventActive.cs:5 | BaseRequirement | event_name |
| `RequirementFullHealth` | RequirementFullHealth | GameEvent.SequenceRequirements/RequirementFullHealth.cs:5 | BaseRequirement |  |
| `RequirementGameStatBool` | RequirementGameStatBool | GameEvent.SequenceRequirements/RequirementGameStatBool.cs:5 | BaseRequirement | gamestat |
| `RequirementGameStatFloat` | RequirementGameStatFloat | GameEvent.SequenceRequirements/RequirementGameStatFloat.cs:5 | BaseOperationRequirement | gamestat, value |
| `RequirementGameStatInt` | RequirementGameStatInt | GameEvent.SequenceRequirements/RequirementGameStatInt.cs:5 | BaseOperationRequirement | gamestat, value |
| `RequirementGamestage` | RequirementGamestage | GameEvent.SequenceRequirements/RequirementGamestage.cs:5 | BaseOperationRequirement | game_stage |
| `RequirementGroupLiveCount` | RequirementGroupLiveCount | GameEvent.SequenceRequirements/RequirementGroupLiveCount.cs:5 | BaseOperationRequirement | count, target_group |
| `RequirementHasBuff` | RequirementHasBuff | GameEvent.SequenceRequirements/RequirementHasBuff.cs:5 | BaseRequirement | buff_name |
| `RequirementHasBuffByTag` | RequirementHasBuffByTag | GameEvent.SequenceRequirements/RequirementHasBuffByTag.cs:5 | BaseRequirement | buff_tags |
| `RequirementHasEntityTag` | RequirementHasEntityTag | GameEvent.SequenceRequirements/RequirementHasEntityTag.cs:5 | BaseRequirement | entity_tags |
| `RequirementHasHeld` | RequirementHasHeld | GameEvent.SequenceRequirements/RequirementHasHeld.cs:5 | BaseRequirement |  |
| `RequirementHasParty` | RequirementHasParty | GameEvent.SequenceRequirements/RequirementHasParty.cs:5 | BaseRequirement |  |
| `RequirementHasSequenceLink` | RequirementHasSequenceLink | GameEvent.SequenceRequirements/RequirementHasSequenceLink.cs:5 | BaseRequirement |  |
| `RequirementHasSpawnedEntities` | RequirementHasSpawnedEntities | GameEvent.SequenceRequirements/RequirementHasSpawnedEntities.cs:5 | BaseRequirement | entity_tags, target_only |
| `RequirementInBiome` | RequirementInBiome | GameEvent.SequenceRequirements/RequirementInBiome.cs:5 | BaseRequirement | biomes |
| `RequirementInPOI` | RequirementInPOI | GameEvent.SequenceRequirements/RequirementInPOI.cs:5 | BaseRequirement | name, tags, tier |
| `RequirementInQuestZone` | RequirementInQuestZone | GameEvent.SequenceRequirements/RequirementInQuestZone.cs:6 | BaseRequirement |  |
| `RequirementInSafeZone` | RequirementInSafeZone | GameEvent.SequenceRequirements/RequirementInSafeZone.cs:5 | BaseRequirement |  |
| `RequirementInTraderArea` | RequirementInTraderArea | GameEvent.SequenceRequirements/RequirementInTraderArea.cs:5 | BaseRequirement |  |
| `RequirementInVehicle` | RequirementInVehicle | GameEvent.SequenceRequirements/RequirementInVehicle.cs:5 | BaseRequirement |  |
| `RequirementIsBlock` | RequirementIsBlock | GameEvent.SequenceRequirements/RequirementIsBlock.cs:6 | BaseRequirement | block_name |
| `RequirementIsHomerunActive` | RequirementIsHomerunActive | GameEvent.SequenceRequirements/RequirementIsHomerunActive.cs:5 | BaseRequirement |  |
| `RequirementIsIndoors` | RequirementIsIndoors | GameEvent.SequenceRequirements/RequirementIsIndoors.cs:5 | BaseRequirement |  |
| `RequirementIsTwitchActive` | RequirementIsTwitchActive | GameEvent.SequenceRequirements/RequirementIsTwitchActive.cs:5 | BaseRequirement |  |
| `RequirementIsWeatherGracePeriod` | RequirementIsWeatherGracePeriod | GameEvent.SequenceRequirements/RequirementIsWeatherGracePeriod.cs:5 | BaseRequirement |  |
| `RequirementNearbyEntities` | RequirementNearbyEntities | GameEvent.SequenceRequirements/RequirementNearbyEntities.cs:7 | BaseRequirement | entity_state, entity_tags, max_distance, target_is_owner |
| `RequirementOnQuest` | RequirementOnQuest | GameEvent.SequenceRequirements/RequirementOnQuest.cs:5 | BaseRequirement | quest |
| `RequirementProgression` | RequirementProgression | GameEvent.SequenceRequirements/RequirementProgression.cs:5 | BaseOperationRequirement | name, value |
| `RequirementRandomRoll` | RequirementRandomRoll | GameEvent.SequenceRequirements/RequirementRandomRoll.cs:6 | BaseOperationRequirement | min_max, value |
| `RequirementSandboxBool` | RequirementSandboxBool | GameEvent.SequenceRequirements/RequirementSandboxBool.cs:6 | BaseRequirement | option |
| `RequirementSandboxFloat` | RequirementSandboxFloat | GameEvent.SequenceRequirements/RequirementSandboxFloat.cs:6 | BaseOperationRequirement | option, value |
| `RequirementSandboxInt` | RequirementSandboxInt | GameEvent.SequenceRequirements/RequirementSandboxInt.cs:6 | BaseOperationRequirement | option, value |
| `RequirementVarBool` | RequirementVarBool | GameEvent.SequenceRequirements/RequirementVarBool.cs:5 | BaseRequirement | value, var_name |
| `RequirementVarFloat` | RequirementVarFloat | GameEvent.SequenceRequirements/RequirementVarFloat.cs:5 | BaseOperationRequirement | value, var_name |
| `RequirementVarInt` | RequirementVarInt | GameEvent.SequenceRequirements/RequirementVarInt.cs:5 | BaseOperationRequirement | value, var_name |
| `RequirementVarString` | RequirementVarString | GameEvent.SequenceRequirements/RequirementVarString.cs:5 | BaseOperationRequirement | value, var_name |

- Общие ключи промежуточной базы `BaseOperationRequirement` (GameEvent.SequenceRequirements/BaseOperationRequirement.cs:6): operation
- Ключи базового `BaseRequirement` (GameEvent.SequenceRequirements/BaseRequirement.cs:5): invert

## Z. Twitch-команды (не XML-классы, чат-команды)

- Базовый класс: `BaseTwitchCommand`; в XML задаётся как команды чата Twitch


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `AddBitCredit` | TwitchCommandAddBitCredit | Twitch/TwitchCommandAddBitCredit.cs:5 | BaseTwitchCommand | TwitchCommand_AddBitCredit |
| `AddPoints` | TwitchCommandAddPoints | Twitch/TwitchCommandAddPoints.cs:5 | BaseTwitchCommand | TwitchCommand_AddPoints |
| `AddSpecialPoints` | TwitchCommandAddSpecialPoints | Twitch/TwitchCommandAddSpecialPoints.cs:5 | BaseTwitchCommand | TwitchCommand_AddSpecialPoints |
| `CheckCredit` | TwitchCommandCheckCredit | Twitch/TwitchCommandCheckCredit.cs:5 | BaseTwitchCommand | TwitchCommand_CheckCredit |
| `CheckPoints` | TwitchCommandCheckPoints | Twitch/TwitchCommandCheckPoints.cs:5 | BaseTwitchCommand | TwitchCommand_CheckPoints1, TwitchCommand_CheckPoints2 |
| `Commands` | TwitchCommandCommands | Twitch/TwitchCommandCommands.cs:5 | BaseTwitchCommand | TwitchCommand_Commands |
| `Debug` | TwitchCommandDebug | Twitch/TwitchCommandDebug.cs:6 | BaseTwitchCommand |  |
| `DisableCommand` | TwitchCommandDisableCommand | Twitch/TwitchCommandDisableCommand.cs:5 | BaseTwitchCommand | TwitchCommand_Disable |
| `EnableCommand` | TwitchCommandEnableCommand | Twitch/TwitchCommandEnableCommand.cs:5 | BaseTwitchCommand | TwitchCommand_Enable |
| `Gamestage` | TwitchCommandGamestage | Twitch/TwitchCommandGamestage.cs:5 | BaseTwitchCommand | TwitchCommand_Gamestage1 |
| `PauseCommand` | TwitchCommandPauseCommand | Twitch/TwitchCommandPauseCommand.cs:5 | BaseTwitchCommand | TwitchCommand_Pause |
| `RedeemBits` | TwitchCommandRedeemBits | Twitch/TwitchCommandRedeemBits.cs:5 | BaseTwitchCommand | TwitchCommand_RedeemBits |
| `RedeemCharity` | TwitchCommandRedeemCharity | Twitch/TwitchCommandRedeemCharity.cs:5 | BaseTwitchCommand | TwitchCommand_RedeemCharity |
| `RedeemCreatorGoal` | TwitchCommandRedeemCreatorGoal | Twitch/TwitchCommandRedeemCreatorGoal.cs:5 | BaseTwitchCommand | TwitchCommand_RedeemGoal |
| `RedeemGiftSub` | TwitchCommandRedeemGiftSub | Twitch/TwitchCommandRedeemGiftSub.cs:5 | BaseTwitchCommand | TwitchCommand_RedeemGiftSubs |
| `RedeemHypeTrain` | TwitchCommandRedeemHypeTrain | Twitch/TwitchCommandRedeemHypeTrain.cs:5 | BaseTwitchCommand | TwitchCommand_RedeemHypeTrain |
| `RedeemRaid` | TwitchCommandRedeemRaid | Twitch/TwitchCommandRedeemRaid.cs:5 | BaseTwitchCommand | TwitchCommand_RedeemRaid |
| `RedeemSub` | TwitchCommandRedeemSub | Twitch/TwitchCommandRedeemSub.cs:5 | BaseTwitchCommand | TwitchCommand_RedeemSub, prime |
| `RemoveViewer` | TwitchCommandRemoveViewer | Twitch/TwitchCommandRemoveViewer.cs:5 | BaseTwitchCommand | TwitchCommand_RemoveViewer |
| `ResetCooldowns` | TwitchCommandResetCooldowns | Twitch/TwitchCommandResetCooldowns.cs:5 | BaseTwitchCommand | TwitchCommand_ResetCooldowns |
| `SetBitPot` | TwitchCommandSetBitPot | Twitch/TwitchCommandSetBitPot.cs:5 | BaseTwitchCommand | TwitchCommand_SetBitPot |
| `SetCooldown` | TwitchCommandSetCooldown | Twitch/TwitchCommandSetCooldown.cs:5 | BaseTwitchCommand | TwitchCommand_SetCooldown |
| `SetPot` | TwitchCommandSetPot | Twitch/TwitchCommandSetPot.cs:5 | BaseTwitchCommand | TwitchCommand_SetPot |
| `TeleportBackpack` | TwitchCommandTeleportBackpack | Twitch/TwitchCommandTeleportBackpack.cs:5 | BaseTwitchCommand | TwitchCommand_TeleportBackpack1, TwitchCommand_TeleportBackpack2, action_teleport_backpack |
| `UnpauseCommand` | TwitchCommandUnpauseCommand | Twitch/TwitchCommandUnpauseCommand.cs:5 | BaseTwitchCommand | TwitchCommand_Unpause |
| `UseProgression` | TwitchCommandUseProgression | Twitch/TwitchCommandUseProgression.cs:5 | BaseTwitchCommand | TwitchCommand_UseProgression, Yes |

- Ключи базового `BaseTwitchCommand` (Twitch/BaseTwitchCommand.cs:5): lblAll

## AA. Мини-языки вне XML: ConsoleCmd (консоль)

- Базовый класс: `ConsoleCmdAbstract`; в XML задаётся как регистрируются рефлексией: все классы, реализующие IConsoleCommand (SdtdConsole.RegisterCommands), в т.ч. из DLL модов. Команды/описания — см. `07_CONSOLE_COMMANDS.md`


| XML-имя | Класс | Файл:строка | База | Строковые ключи в коде (атрибуты/свойства) |
|---|---|---|---|---|
| `AdminSpeedConsoleCmd` | AdminSpeedConsoleCmd | AdminSpeedConsoleCmd.cs:5 | ConsoleCmdAbstract | AdminSpeed, nope |
| `AI` | ConsoleCmdAI | ConsoleCmdAI.cs:5 | ConsoleCmdAbstract | activityclear, aim, anim, animmove, attack, attack2, freezepos, latency, pathgrid, pathlines, ragdoll, rage, sendnames |
| `AIDirectorDebug` | ConsoleCmdAIDirectorDebug | ConsoleCmdAIDirectorDebug.cs:5 | ConsoleCmdAbstract | aiddebug |
| `AIDirectorShowNextWanderingHordeTime` | ConsoleCmdAIDirectorShowNextWanderingHordeTime | ConsoleCmdAIDirectorShowNextWanderingHordeTime.cs:4 | ConsoleCmdAbstract | shownexthordetime |
| `AIDirectorSpawnAirDrop` | ConsoleCmdAIDirectorSpawnAirDrop | ConsoleCmdAIDirectorSpawnAirDrop.cs:4 | ConsoleCmdAbstract | spawnairdrop |
| `AIDirectorSpawnHorde` | ConsoleCmdAIDirectorSpawnHorde | ConsoleCmdAIDirectorSpawnHorde.cs:4 | ConsoleCmdAbstract | spawnw, spawnwandering |
| `AIDirectorSpawnScouts` | ConsoleCmdAIDirectorSpawnScouts | ConsoleCmdAIDirectorSpawnScouts.cs:5 | ConsoleCmdAbstract | spawnscouts |
| `AIDirectorSpawnSupplyCrate` | ConsoleCmdAIDirectorSpawnSupplyCrate | ConsoleCmdAIDirectorSpawnSupplyCrate.cs:5 | ConsoleCmdAbstract | sc_General, spawnsupplycrate |
| `AccDecay` | ConsoleCmdAccDecay | ConsoleCmdAccDecay.cs:4 | ConsoleCmdAbstract | AccDecay, SetAccDecay, SetAccuracyDecay, reset, sad |
| `Admin` | ConsoleCmdAdmin | ConsoleCmdAdmin.cs:5 | ConsoleCmdAbstract | add, addgroup, admin, list, remove, removegroup |
| `AudioManager` | ConsoleCmdAudioManager | ConsoleCmdAudioManager.cs:5 | ConsoleCmdAbstract | audio, hitdelay, hitdis, occlusion, off, play |
| `AutoMove` | ConsoleCmdAutoMove | ConsoleCmdAutoMove.cs:6 | ConsoleCmdAbstract | automove, cla, clearlookat, gototarget, line, off, orbit, relative, setlookat, settarget, sla |
| `Automation` | ConsoleCmdAutomation | ConsoleCmdAutomation.cs:6 | ConsoleCmdAbstract | abort, add, auto, automation, cleanup, clear, complete, consolecmd, deletesave, exit, false, list, load, loadgame… |
| `Ban` | ConsoleCmdBan | ConsoleCmdBan.cs:7 | ConsoleCmdAbstract | Joel, add, ban, day, days, hour, hours, list, min, minute, minutes, month, months, remove… |
| `Bents` | ConsoleCmdBents | ConsoleCmdBents.cs:5 | ConsoleCmdAbstract | _BlockEntities, bents, culloff, cullon, info, off |
| `Buff` | ConsoleCmdBuff | ConsoleCmdBuff.cs:6 | ConsoleCmdAbstract | buff, buffplayer |
| `BuffPlayer` | ConsoleCmdBuffPlayer | ConsoleCmdBuffPlayer.cs:4 | ConsoleCmdAbstract | buff, buffplayer, lpi |
| `BugReportOcclusionManager` | ConsoleCmdBugReportOcclusionManager | ConsoleCmdBugReportOcclusionManager.cs:4 | ConsoleCmdAbstract | OcclusionManagerUsedUpAllEntries, testoccreport, toccr |
| `CCPhysics` | ConsoleCmdCCPhysics | ConsoleCmdCCPhysics.cs:6 | ConsoleCmdAbstract | ccphysics, disabled, enabled, off |
| `CVar` | ConsoleCmdCVar | ConsoleCmdCVar.cs:4 | ConsoleCmdAbstract | cvar, get, list, set, track |
| `Camera` | ConsoleCmdCamera | ConsoleCmdCamera.cs:4 | ConsoleCmdAbstract | cam, camera, list, load, lock, save, unlock |
| `Censor` | ConsoleCmdCensor | ConsoleCmdCensor.cs:4 | ConsoleCmdAbstract | tcc, testCensor |
| `Challenges` | ConsoleCmdChallenges | ConsoleCmdChallenges.cs:7 | ConsoleCmdAbstract | all, category, challenge, challenges, complete, first, group, groups, list, redeem |
| `ChunkCache` | ConsoleCmdChunkCache | ConsoleCmdChunkCache.cs:4 | ConsoleCmdAbstract | chunkcache |
| `ChunkReset` | ConsoleCmdChunkReset | ConsoleCmdChunkReset.cs:6 | ConsoleCmdAbstract | chunkreset, utimed |
| `CommandPermissions` | ConsoleCmdCommandPermissions | ConsoleCmdCommandPermissions.cs:5 | ConsoleCmdAbstract | add, commandpermission, list, remove |
| `Config` | ConsoleCmdConfig | ConsoleCmdConfig.cs:5 | ConsoleCmdAbstract | config, export, import |
| `CreateWebUser` | ConsoleCmdCreateWebUser | ConsoleCmdCreateWebUser.cs:8 | ConsoleCmdAbstract | createwebuser, xuiOpenUserCreationConfirmationText |
| `CreativeMenu` | ConsoleCmdCreativeMenu | ConsoleCmdCreativeMenu.cs:5 | ConsoleCmdAbstract | creativemenu, off |
| `DMS` | ConsoleCmdDMS | ConsoleCmdDMS.cs:5 | ConsoleCmdAbstract | dms, state |
| `DamageReset` | ConsoleCmdDamageReset | ConsoleCmdDamageReset.cs:4 | ConsoleCmdAbstract | damagereset, true |
| `Debuff` | ConsoleCmdDebuff | ConsoleCmdDebuff.cs:5 | ConsoleCmdAbstract | debuff, debuffplayer |
| `DebuffPlayer` | ConsoleCmdDebuffPlayer | ConsoleCmdDebuffPlayer.cs:4 | ConsoleCmdAbstract | debuff, debuffplayer, lpi |
| `DebugGameStats` | ConsoleCmdDebugGameStats | ConsoleCmdDebugGameStats.cs:7 | ConsoleCmdAbstract | GameStats.tsv, LOG, PRINT, debuggamestats |
| `DebugJiggle` | ConsoleCmdDebugJiggle | ConsoleCmdDebugJiggle.cs:4 | ConsoleCmdAbstract | debugjiggle, dgj |
| `DebugMenu` | ConsoleCmdDebugMenu | ConsoleCmdDebugMenu.cs:4 | ConsoleCmdAbstract | debugmenu, off |
| `DebugPanels` | ConsoleCmdDebugPanels | ConsoleCmdDebugPanels.cs:5 | ConsoleCmdAbstract | debugpanels |
| `DebugShot` | ConsoleCmdDebugShot | ConsoleCmdDebugShot.cs:5 | ConsoleCmdAbstract | dbs, debugshot |
| `DebugWeather` | ConsoleCmdDebugWeather | ConsoleCmdDebugWeather.cs:5 | ConsoleCmdAbstract | debugweather |
| `DecoMgr` | ConsoleCmdDecoMgr | ConsoleCmdDecoMgr.cs:5 | ConsoleCmdAbstract | deco.png, decomgr, decostate.png, state |
| `Discord` | ConsoleCmdDiscord | ConsoleCmdDiscord.cs:5 | ConsoleCmdAbstract | discord |
| `Dismemberment` | ConsoleCmdDismemberment | ConsoleCmdDismemberment.cs:5 | ConsoleCmdAbstract | arms, blood, bodypart, debuglog, explosions, explosive, legacy, matrix, noparts, tds, testDismemberment |
| `DynamicProperties` | ConsoleCmdDynamicProperties | ConsoleCmdDynamicProperties.cs:5 | ConsoleCmdAbstract | block, cachestats, dprop, dynamicproperties |
| `Exhausted` | ConsoleCmdExhausted | ConsoleCmdExhausted.cs:4 | ConsoleCmdAbstract | exhausted |
| `ExportCurrentConfigs` | ConsoleCmdExportCurrentConfigs | ConsoleCmdExportCurrentConfigs.cs:6 | ConsoleCmdAbstract | Configs, ConfigsDump, ExportedConfigs, SavesLocal, exportcurrentconfigs, loadingscreen, rwgmixer |
| `ExportPrefab` | ConsoleCmdExportPrefab | ConsoleCmdExportPrefab.cs:4 | ConsoleCmdAbstract | Parts, exportprefab |
| `FallingBlocks` | ConsoleCmdFallingBlocks | ConsoleCmdFallingBlocks.cs:5 | ConsoleCmdAbstract | enable, fallingblocks |
| `FloatingOrigin` | ConsoleCmdFloatingOrigin | ConsoleCmdFloatingOrigin.cs:5 | ConsoleCmdAbstract | floatingorigin, off |
| `ForceEventDate` | ConsoleCmdForceEventDate | ConsoleCmdForceEventDate.cs:5 | ConsoleCmdAbstract | ForceEventDate, now |
| `Fov` | ConsoleCmdFov | ConsoleCmdFov.cs:4 | ConsoleCmdAbstract | fov |
| `GameStage` | ConsoleCmdGameStage | ConsoleCmdGameStage.cs:5 | ConsoleCmdAbstract | gamestage |
| `GetGamePrefs` | ConsoleCmdGetGamePrefs | ConsoleCmdGetGamePrefs.cs:5 | ConsoleCmdAbstract | adminfilename, controlpanel, getgamepref, historycache, last, options, password, telnet, token, userdatafolder |
| `GetGameStats` | ConsoleCmdGetGameStats | ConsoleCmdGetGameStats.cs:5 | ConsoleCmdAbstract | getgamestat, ggs, last |
| `GetLogfilePath` | ConsoleCmdGetLogfilePath | ConsoleCmdGetLogfilePath.cs:5 | ConsoleCmdAbstract | getlogpath, glp |
| `GetOptions` | ConsoleCmdGetOptions | ConsoleCmdGetOptions.cs:6 | ConsoleCmdAbstract | getoptions, option |
| `GetSandboxOptions` | ConsoleCmdGetSandboxOptions | ConsoleCmdGetSandboxOptions.cs:6 | ConsoleCmdAbstract | _logTarget, getsandboxoptions, gso, true |
| `GetTime` | ConsoleCmdGetTime | ConsoleCmdGetTime.cs:5 | ConsoleCmdAbstract | gettime |
| `Gfx` | ConsoleCmdGfx | ConsoleCmdGfx.cs:12 | ConsoleCmdAbstract | CommandConsole, Cubemap, Texture2D, active, ambientocclusion, antialiasing, autoexposure, bloom, budget, chromaticaberration, colorgrading, contactshadows, depthoffield, discard… |
| `Give` | ConsoleCmdGive | ConsoleCmdGive.cs:5 | ConsoleCmdAbstract | give, listitems, lpi |
| `GiveQualityItem` | ConsoleCmdGiveQualityItem | ConsoleCmdGiveQualityItem.cs:6 | ConsoleCmdAbstract | giveself |
| `GiveQuest` | ConsoleCmdGiveQuest | ConsoleCmdGiveQuest.cs:5 | ConsoleCmdAbstract | complete, givequest, tieradd |
| `GiveXp` | ConsoleCmdGiveXp | ConsoleCmdGiveXp.cs:5 | ConsoleCmdAbstract | _xpOther, givexp |
| `Graph` | ConsoleCmdGraph | ConsoleCmdGraph.cs:6 | ConsoleCmdAbstract | FPS, SPF, cvar, fps, graph, mem, spf, stat, stream, tex |
| `Help` | ConsoleCmdHelp | ConsoleCmdHelp.cs:7 | ConsoleCmdAbstract | help, output, outputdetailed, search |
| `JunkDrone` | ConsoleCmdJunkDrone | ConsoleCmdJunkDrone.cs:5 | ConsoleCmdAbstract | clear, dcam, debug, debugcam, debuglog, debugrecon, drc, eir, entityJunkDrone, friendlyfire, help, junkDrone, log, none… |
| `Kick` | ConsoleCmdKick | ConsoleCmdKick.cs:5 | ConsoleCmdAbstract | kick |
| `KickAll` | ConsoleCmdKickAll | ConsoleCmdKickAll.cs:6 | ConsoleCmdAbstract | kickall |
| `Kill` | ConsoleCmdKill | ConsoleCmdKill.cs:4 | ConsoleCmdAbstract | kill |
| `KillAll` | ConsoleCmdKillAll | ConsoleCmdKillAll.cs:4 | ConsoleCmdAbstract | alive, all, killall |
| `Lights` | ConsoleCmdLights | ConsoleCmdLights.cs:6 | ConsoleCmdAbstract | Cleared., Lights.txt, clearreg, disable, disableall, disabled, enable, enableall, enabled, level, lights, list, liste, listfile… |
| `ListDLC` | ConsoleCmdListDLC | ConsoleCmdListDLC.cs:6 | ConsoleCmdAbstract | dlcs, listdlc |
| `ListEntities` | ConsoleCmdListEntities | ConsoleCmdListEntities.cs:5 | ConsoleCmdAbstract | float.Max, listents |
| `ListGameObjects` | ConsoleCmdListGameObjects | ConsoleCmdListGameObjects.cs:5 | ConsoleCmdAbstract | lgo, listgameobjects |
| `ListItems` | ConsoleCmdListItems | ConsoleCmdListItems.cs:5 | ConsoleCmdAbstract | listitems |
| `ListPlayerIds` | ConsoleCmdListPlayerIds | ConsoleCmdListPlayerIds.cs:5 | ConsoleCmdAbstract | listplayerids, lpi |
| `ListPlayers` | ConsoleCmdListPlayers | ConsoleCmdListPlayers.cs:5 | ConsoleCmdAbstract | listplayers |
| `ListThreads` | ConsoleCmdListThreads | ConsoleCmdListThreads.cs:4 | ConsoleCmdAbstract | listthreads |
| `LogChunkGenerationDebugInfo` | ConsoleCmdLogChunkGenerationDebugInfo | ConsoleCmdLogChunkGenerationDebugInfo.cs:4 | ConsoleCmdAbstract | fellthroughworld, ftw, lcg, logChunkGenerationState, respawnstuck, worldstuck |
| `LogEnvironment` | ConsoleCmdLogEnvironment | ConsoleCmdLogEnvironment.cs:6 | ConsoleCmdAbstract | logenv |
| `LogGameState` | ConsoleCmdLogGameState | ConsoleCmdLogGameState.cs:6 | ConsoleCmdAbstract | Entities, GameObjects, Players, Threads, lgs, loggamestate, true |
| `LogLevel` | ConsoleCmdLogLevel | ConsoleCmdLogLevel.cs:6 | ConsoleCmdAbstract | Disabling, Enabling, all, err, exc, inf, loglevel, wrn |
| `LogOwnedEntities` | ConsoleCmdLogOwnedEntities | ConsoleCmdLogOwnedEntities.cs:6 | ConsoleCmdAbstract | help, none, playerOwnedEntities, poe |
| `Loot` | ConsoleCmdLoot | ConsoleCmdLoot.cs:4 | ConsoleCmdAbstract | container, loot |
| `MapData` | ConsoleCmdMapData | ConsoleCmdMapData.cs:5 | ConsoleCmdAbstract | clear, mapdata, mapdata.png, start |
| `Mem` | ConsoleCmdMem | ConsoleCmdMem.cs:8 | ConsoleCmdAbstract | Observers, alloc, arraypools, clear, clearperm, editor, enable, force, inc, inctime, log, mem, obj, objs… |
| `MemCl` | ConsoleCmdMemCl | ConsoleCmdMemCl.cs:3 | ConsoleCmdMem | memcl |
| `MemoryProfiler` | ConsoleCmdMemoryProfiler | ConsoleCmdMemoryProfiler.cs:5 | ConsoleCmdAbstract | memprofile, mprof |
| `MeshDataManager` | ConsoleCmdMeshDataManager | ConsoleCmdMeshDataManager.cs:5 | ConsoleCmdAbstract | disabled, enabled, mdm, meshdatamanager |
| `MumblePositionalAudio` | ConsoleCmdMumblePositionalAudio | ConsoleCmdMumblePositionalAudio.cs:4 | ConsoleCmdAbstract | disable, enable, mpa, mumblepositionalaudio, reinit, uiversion |
| `NetworkClient` | ConsoleCmdNetworkClient | ConsoleCmdNetworkClient.cs:3 | ConsoleCmdNetworkServer | netc, networkclient |
| `NetworkServer` | ConsoleCmdNetworkServer | ConsoleCmdNetworkServer.cs:4 | ConsoleCmdAbstract | latencysim, nets, networkserver, packetlosssim, pls |
| `NewAvatarTest` | ConsoleCmdNewAvatarTest | ConsoleCmdNewAvatarTest.cs:4 | ConsoleCmdAbstract |  |
| `NewWeatherSurvival` | ConsoleCmdNewWeatherSurvival | ConsoleCmdNewWeatherSurvival.cs:4 | ConsoleCmdAbstract | newweathersurvival, off |
| `Occlusion` | ConsoleCmdOcclusion | ConsoleCmdOcclusion.cs:4 | ConsoleCmdAbstract | full, occlusion, off, toggleVisible, view |
| `OverlapRecovery` | ConsoleCmdOverlapRecovery | ConsoleCmdOverlapRecovery.cs:4 | ConsoleCmdAbstract | overlap |
| `OverrideServerMaxPlayerCount` | ConsoleCmdOverrideServerMaxPlayerCount | ConsoleCmdOverrideServerMaxPlayerCount.cs:4 | ConsoleCmdAbstract | overridemaxplayercount |
| `PIRS` | ConsoleCmdPIRS | ConsoleCmdPIRS.cs:7 | ConsoleCmdAbstract | Navezgane, Playing..., Recording..., _perftest, auto, load, pirs, play, record, reset, save, stop, tbd |
| `POIWaypoints` | ConsoleCmdPOIWaypoints | ConsoleCmdPOIWaypoints.cs:5 | ConsoleCmdAbstract | poiwaypoints, pwp |
| `PPList` | ConsoleCmdPPList | ConsoleCmdPPList.cs:4 | ConsoleCmdAbstract | pplist |
| `PathTest` | ConsoleCmdPathTest | ConsoleCmdPathTest.cs:12 | ConsoleCmdAbstract | breakblocks, climbladders, climbwalls, pathtest |
| `PerformanceProfiler` | ConsoleCmdPerformanceProfiler | ConsoleCmdPerformanceProfiler.cs:5 | ConsoleCmdAbstract | performanceprofiler, start, stop |
| `PermissionsAllowed` | ConsoleCmdPermissionsAllowed | ConsoleCmdPermissionsAllowed.cs:9 | ConsoleCmdAbstract | DebugPermissionsMask, false, grant, info, off, pallowed, permissionsallowed, res, resolve, rev, revoke, true |
| `PlaceBlockRotations` | ConsoleCmdPlaceBlockRotations | ConsoleCmdPlaceBlockRotations.cs:6 | ConsoleCmdAbstract | pbr, placeblockrotations |
| `PlaceBlockShapes` | ConsoleCmdPlaceBlockShapes | ConsoleCmdPlaceBlockShapes.cs:5 | ConsoleCmdAbstract | pbs, placeblockshapes |
| `PlaceObserver` | ConsoleCmdPlaceObserver | ConsoleCmdPlaceObserver.cs:5 | ConsoleCmdAbstract | add, chunkobserver, list, remove |
| `PlayerVisitMap` | ConsoleCmdPlayerVisitMap | ConsoleCmdPlayerVisitMap.cs:9 | ConsoleCmdAbstract | dumplog, height, logfile, playervisitmap, pvm, stepradius, stepsperlog, stop |
| `Pois` | ConsoleCmdPois | ConsoleCmdPois.cs:5 | ConsoleCmdAbstract | off, pois |
| `Prefab` | ConsoleCmdPrefab | ConsoleCmdPrefab.cs:7 | ConsoleCmdAbstract | Combined, Exported, bulk, bulkins, clear, combine, convert, count, density, export, load, prefab, save, simplify… |
| `PrefabEditor` | ConsoleCmdPrefabEditor | ConsoleCmdPrefabEditor.cs:4 | ConsoleCmdAbstract | predit, prefabedit, prefabeditor |
| `PrefabUpdater` | ConsoleCmdPrefabUpdater | ConsoleCmdPrefabUpdater.cs:6 | ConsoleCmdAbstract | block, clearxml, createmapping, loadtable, loadxml, name, old, prefabupdater, unloadtables, updateblocks |
| `PrintChunkExpiryInfo` | ConsoleCmdPrintChunkExpiryInfo | ConsoleCmdPrintChunkExpiryInfo.cs:6 | ConsoleCmdAbstract | Chunk, Expiry, expiryinfo |
| `ProfileNetwork` | ConsoleCmdProfileNetwork | ConsoleCmdProfileNetwork.cs:9 | ConsoleCmdAbstract | Cnt, CntRX, CntSum, CntTX, Past, RateRX, RateTX, SizeAvg, SizeRX, SizeSum, SizeTX, client, profilenetwork, server |
| `Profiler` | ConsoleCmdProfiler | ConsoleCmdProfiler.cs:6 | ConsoleCmdAbstract | csv, listrawmetrics, mem, pretty, profiler |
| `Profiling` | ConsoleCmdProfiling | ConsoleCmdProfiling.cs:7 | ConsoleCmdAbstract | profilenetwork, profiling, stop |
| `RegionReset` | ConsoleCmdRegionReset | ConsoleCmdRegionReset.cs:4 | ConsoleCmdAbstract | CurrentlySynced, regionreset |
| `ReloadEntityClasses` | ConsoleCmdReloadEntityClasses | ConsoleCmdReloadEntityClasses.cs:4 | ConsoleCmdAbstract | entitybandits, entityclasses, rec, reloadentityclasses |
| `RemoveQuest` | ConsoleCmdRemoveQuest | ConsoleCmdRemoveQuest.cs:5 | ConsoleCmdAbstract | removequest |
| `RepairChunkDensity` | ConsoleCmdRepairChunkDensity | ConsoleCmdRepairChunkDensity.cs:5 | ConsoleCmdAbstract | fix, rcd, repairchunkdensity |
| `ResetAchievementStats` | ConsoleCmdResetAchievementStats | ConsoleCmdResetAchievementStats.cs:5 | ConsoleCmdAbstract | resetallstats |
| `SDCS` | ConsoleCmdSDCS | ConsoleCmdSDCS.cs:5 | ConsoleCmdAbstract | sdcs |
| `SaveChunkAgeMap` | ConsoleCmdSaveChunkAgeMap | ConsoleCmdSaveChunkAgeMap.cs:5 | ConsoleCmdAbstract | agemap |
| `SaveDataManagerInfo` | ConsoleCmdSaveDataManagerInfo | ConsoleCmdSaveDataManagerInfo.cs:6 | ConsoleCmdAbstract | sdminfo |
| `SaveWorld` | ConsoleCmdSaveWorld | ConsoleCmdSaveWorld.cs:5 | ConsoleCmdAbstract | saveworld |
| `ScreenEffect` | ConsoleCmdScreenEffect | ConsoleCmdScreenEffect.cs:4 | ConsoleCmdAbstract | ScreenEffect, clear, reload |
| `SelfExp` | ConsoleCmdSelfExp | ConsoleCmdSelfExp.cs:6 | ConsoleCmdAbstract | _xpOther, giveselfxp |
| `ServerJunkDrone` | ConsoleCmdServerJunkDrone | ConsoleCmdServerJunkDrone.cs:6 | ConsoleCmdAbstract | active, assign, clear, clearall, eir, help, jds, log, man, remove, save, tele, teleport, unassign… |
| `ServerMessage` | ConsoleCmdServerMessage | ConsoleCmdServerMessage.cs:5 | ConsoleCmdAbstract | say |
| `SetGamePref` | ConsoleCmdSetGamePref | ConsoleCmdSetGamePref.cs:5 | ConsoleCmdAbstract | setgamepref |
| `SetGameStat` | ConsoleCmdSetGameStat | ConsoleCmdSetGameStat.cs:5 | ConsoleCmdAbstract | setgamestat, sgs |
| `SetTargetFps` | ConsoleCmdSetTargetFps | ConsoleCmdSetTargetFps.cs:5 | ConsoleCmdAbstract | settargetfps |
| `SetTempUnit` | ConsoleCmdSetTempUnit | ConsoleCmdSetTempUnit.cs:4 | ConsoleCmdAbstract | settempunit, stu |
| `SetTime` | ConsoleCmdSetTime | ConsoleCmdSetTime.cs:4 | ConsoleCmdAbstract | day, night, settime |
| `SetTriggerEffect` | ConsoleCmdSetTriggerEffect | ConsoleCmdSetTriggerEffect.cs:4 | ConsoleCmdAbstract | sette |
| `SetWaterValue` | ConsoleCmdSetWaterValue | ConsoleCmdSetWaterValue.cs:4 | ConsoleCmdAbstract | setwatervalue, swv |
| `Show` | ConsoleCmdShow | ConsoleCmdShow.cs:5 | ConsoleCmdAbstract | SHOW_BLOCK_AO, SHOW_LIGHTING, SHOW_NORMALS, SHOW_OCCLUSION, blockAO, lighting, none, normals, occlusion, off, show |
| `ShowAlbedo` | ConsoleCmdShowAlbedo | ConsoleCmdShowAlbedo.cs:4 | ConsoleCmdAbstract | albedo, off, showalbedo |
| `ShowChunkData` | ConsoleCmdShowChunkData | ConsoleCmdShowChunkData.cs:5 | ConsoleCmdAbstract | showchunkdata |
| `ShowClouds` | ConsoleCmdShowClouds | ConsoleCmdShowClouds.cs:5 | ConsoleCmdAbstract | myCloudTexture, showClouds |
| `ShowHits` | ConsoleCmdShowHits | ConsoleCmdShowHits.cs:4 | ConsoleCmdAbstract | damage, hits, off, showhits |
| `ShowNormals` | ConsoleCmdShowNormals | ConsoleCmdShowNormals.cs:4 | ConsoleCmdAbstract | norms, off, shownormals |
| `ShowSpecular` | ConsoleCmdShowSpecular | ConsoleCmdShowSpecular.cs:4 | ConsoleCmdAbstract | off, showspecular, spec |
| `ShowSwings` | ConsoleCmdShowSwings | ConsoleCmdShowSwings.cs:5 | ConsoleCmdAbstract | showswings |
| `ShowTriggers` | ConsoleCmdShowTriggers | ConsoleCmdShowTriggers.cs:4 | ConsoleCmdAbstract | Disabled, Enabled, showtriggers |
| `Shutdown` | ConsoleCmdShutdown | ConsoleCmdShutdown.cs:5 | ConsoleCmdAbstract | shutdown |
| `SignEditorDebug` | ConsoleCmdSignEditorDebug | ConsoleCmdSignEditorDebug.cs:4 | ConsoleCmdAbstract | sed, signeditordebug |
| `SignTextureManager` | ConsoleCmdSignTextureManager | ConsoleCmdSignTextureManager.cs:5 | ConsoleCmdAbstract | signtexman, stm |
| `Sleep` | ConsoleCmdSleep | ConsoleCmdSleep.cs:5 | ConsoleCmdAbstract | sleep |
| `Sleeper` | ConsoleCmdSleeper | ConsoleCmdSleeper.cs:6 | ConsoleCmdAbstract | draw, list, listall, sleeper |
| `SmoothPOI` | ConsoleCmdSmoothPOI | ConsoleCmdSmoothPOI.cs:5 | ConsoleCmdAbstract | air, land, smoothpoi |
| `SmoothWorldAll` | ConsoleCmdSmoothWorldAll | ConsoleCmdSmoothWorldAll.cs:6 | ConsoleCmdAbstract | CommandConsole, noregion, smoothworldall, swa |
| `SpawnEntity` | ConsoleCmdSpawnEntity | ConsoleCmdSpawnEntity.cs:5 | ConsoleCmdAbstract | entityJunkDrone, spawnentity |
| `SpawnEntityAt` | ConsoleCmdSpawnEntityAt | ConsoleCmdSpawnEntityAt.cs:6 | ConsoleCmdAbstract | entityJunkDrone, sea, spawnentityat |
| `SpawnScreen` | ConsoleCmdSpawnScreen | ConsoleCmdSpawnScreen.cs:5 | ConsoleCmdAbstract | SpawnScreen |
| `SpectatorMode` | ConsoleCmdSpectatorMode | ConsoleCmdSpectatorMode.cs:4 | ConsoleCmdAbstract | spectator, spectatormode |
| `Spectrum` | ConsoleCmdSpectrum | ConsoleCmdSpectrum.cs:4 | ConsoleCmdAbstract | Auto, Biome, BloodMoon, Foggy, Rainy, Snowy, Stormy, spectrum |
| `SquareSpiral` | ConsoleCmdSquareSpiral | ConsoleCmdSquareSpiral.cs:7 | ConsoleCmdAbstract | displayed, meshes, minimal, pause, reset, sqs, squarespiral, start, waitmode |
| `Stab` | ConsoleCmdStab | ConsoleCmdStab.cs:4 | ConsoleCmdAbstract | Clear, Redo, stab, stability |
| `Starve` | ConsoleCmdStarve | ConsoleCmdStarve.cs:5 | ConsoleCmdAbstract | food, hungry, starve |
| `SwitchView` | ConsoleCmdSwitchView | ConsoleCmdSwitchView.cs:4 | ConsoleCmdAbstract | FPV, TPV, switchview |
| `SystemInfo` | ConsoleCmdSystemInfo | ConsoleCmdSystemInfo.cs:5 | ConsoleCmdAbstract | SystemInfo |
| `Teleport` | ConsoleCmdTeleport | ConsoleCmdTeleport.cs:6 | ConsoleCmdTeleportsAbs | offset, teleport, teleportplayer |
| `TeleportPlayer` | ConsoleCmdTeleportPlayer | ConsoleCmdTeleportPlayer.cs:6 | ConsoleCmdTeleportsAbs | lpi, tele, teleportplayer |
| `TeleportPoi` | ConsoleCmdTeleportPoi | ConsoleCmdTeleportPoi.cs:4 | ConsoleCmdAbstract | tppoi |
| `TeleportPoiRelative` | ConsoleCmdTeleportPoiRelative | ConsoleCmdTeleportPoiRelative.cs:5 | ConsoleCmdTeleportsAbs | teleportpoirelative, tppr |
| `TeleportsAbs` | ConsoleCmdTeleportsAbs | ConsoleCmdTeleportsAbs.cs:5 | ConsoleCmdAbstract | east, north, northeast, northwest, south, southeast, southwest, west |
| `TestLoop` | ConsoleCmdTestLoop | ConsoleCmdTestLoop.cs:5 | ConsoleCmdAbstract | Test, child, container, containerBaseTest, containerTest, containermove, mat, meshclr, meshd, meshf, meshnew, test, testloop |
| `TestSystemAbs` | ConsoleCmdTestSystemAbs | ConsoleCmdTestSystemAbs.cs:3 | ConsoleCmdAbstract | Tests |
| `Thirsty` | ConsoleCmdThirsty | ConsoleCmdThirsty.cs:5 | ConsoleCmdAbstract | thirsty |
| `TraderArea` | ConsoleCmdTraderArea | ConsoleCmdTraderArea.cs:4 | ConsoleCmdAbstract | traderarea |
| `TransformDebug` | ConsoleCmdTransformDebug | ConsoleCmdTransformDebug.cs:4 | ConsoleCmdAbstract | tdbg, transformdebug |
| `Trees` | ConsoleCmdTrees | ConsoleCmdTrees.cs:4 | ConsoleCmdAbstract | off, trees |
| `TwitchAdminCommand` | ConsoleCmdTwitchAdminCommand | ConsoleCmdTwitchAdminCommand.cs:7 | ConsoleCmdAbstract | all, both, cleanup, export, import, pointstotal, reset, twitchadmin |
| `TwitchCommand` | ConsoleCmdTwitchCommand | ConsoleCmdTwitchCommand.cs:6 | ConsoleCmdAbstract | refresh, twitch |
| `UIOptions` | ConsoleCmdUIOptions | ConsoleCmdUIOptions.cs:4 | ConsoleCmdAbstract | optionsvideowindow, uio, uioptions |
| `Version` | ConsoleCmdVersion | ConsoleCmdVersion.cs:5 | ConsoleCmdAbstract | version |
| `VersionUi` | ConsoleCmdVersionUi | ConsoleCmdVersionUi.cs:5 | ConsoleCmdAbstract | versionui |
| `VisitMap` | ConsoleCmdVisitMap | ConsoleCmdVisitMap.cs:6 | ConsoleCmdAbstract | check, densitymismatch.json, full, stop, visitmap |
| `VisitPois` | ConsoleCmdVisitPois | ConsoleCmdVisitPois.cs:6 | ConsoleCmdAbstract | pause, reset, start, visitpois, vpois |
| `Weather` | ConsoleCmdWeather | ConsoleCmdWeather.cs:5 | ConsoleCmdAbstract | Defaults, IndoorFogOff, IndoorFogOn, clouds, fog, fogcolor, rain, simrand, snowfall, storm, temp, thunder, weather, wind |
| `WeatherSurvival` | ConsoleCmdWeatherSurvival | ConsoleCmdWeatherSurvival.cs:4 | ConsoleCmdAbstract | off, weathersurvival |
| `Whitelist` | ConsoleCmdWhitelist | ConsoleCmdWhitelist.cs:5 | ConsoleCmdAbstract | ACTIVATED, DISABLED, add, addgroup, list, remove, removegroup, whitelist |
| `WorkstationMaterials` | ConsoleCmdWorkstationMaterials | ConsoleCmdWorkstationMaterials.cs:5 | ConsoleCmdAbstract | all, unit_, workstationmaterials, wsmats |
| `WorldChunkReset` | ConsoleCmdWorldChunkReset | ConsoleCmdWorldChunkReset.cs:4 | ConsoleCmdAbstract | wcr, worldchunkreset |
| `Xui` | ConsoleCmdXui | ConsoleCmdXui.cs:6 | ConsoleCmdAbstract | close, instances, limits, list, open, reload, uiLimitsTest, windows, xui |
| `ConsoleCommandUnlockInventories` | ConsoleCommandUnlockInventories | ConsoleCommandUnlockInventories.cs:5 | ConsoleCmdAbstract | unlock |
| `DynamicMeshConsoleCmd` | DynamicMeshConsoleCmd | DynamicMeshConsoleCmd.cs:13 | ConsoleCmdAbstract | Console, Documents, Tars.qef, Trader, Users, activesyncs, air, all, ammo762mmBulletBall, ammoRocketHE, area, areaaround, autosend, block… |
| `DynamicMeshDebugConsoleCmd` | DynamicMeshDebugConsoleCmd | DynamicMeshDebugConsoleCmd.cs:7 | ConsoleCmdAbstract | Console, air, areaaround, checkprefabs, dolog, fog, forcegen, log, lognet, resend, tars, vox |
| `EnableOpenIDDebug` | EnableOpenIDDebug | Webserver.Commands/EnableOpenIDDebug.cs:6 | ConsoleCmdAbstract | openiddebug |
| `EnableRendering` | EnableRendering | MapRendering.Commands/EnableRendering.cs:6 | ConsoleCmdAbstract | enablerendering |
| `InvalidateCachesCmd` | InvalidateCachesCmd | Webserver.FileCache/InvalidateCachesCmd.cs:6 | ConsoleCmdAbstract | TODO, invalidatecaches |
| `RenderMap` | RenderMap | MapRendering.Commands/RenderMap.cs:6 | ConsoleCmdAbstract | rendermap |
| `WebPermissionsCmd` | WebPermissionsCmd | Webserver.Commands/WebPermissionsCmd.cs:7 | ConsoleCmdAbstract | add, global, inherit, list, remove, webpermission |
| `WebTokens` | WebTokens | Webserver.Commands/WebTokens.cs:8 | ConsoleCmdAbstract | add, list, remove, webtokens |

- Общие ключи промежуточной базы `ConsoleCmdMem` (ConsoleCmdMem.cs:8): Observers, alloc, arraypools, clear, clearperm, editor, enable, force, inc, inctime, log, mem, obj, objs, perm, pools, prefab
- Общие ключи промежуточной базы `ConsoleCmdNetworkServer` (ConsoleCmdNetworkServer.cs:4): latencysim, nets, networkserver, packetlosssim, pls
- Общие ключи промежуточной базы `ConsoleCmdTeleportsAbs` (ConsoleCmdTeleportsAbs.cs:5): east, north, northeast, northwest, south, southeast, southwest, west
