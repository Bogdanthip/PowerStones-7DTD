# Домен EFFECTS: Система эффектов: пассивки, MinEvent*, требования, EffectManager

Типов (с вложенными): 196; верхнего уровня: 173; файлов: 173; строк кода ≈ 10483.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **PassiveEffect** (`PassiveEffect.cs:5`, 694 LOC) — <passive_effect name operation value level tier tags …>; операции base_set/base_add/base_subtract/perc_set/perc_add/perc_subtract; ParsePassiveEffect, ModifyValue
- **FastTags** (`FastTags.cs:5`, 654 LOC) — Битовые теги (struct FastTags<TagGroup.Global>): Parse("a,b"), Test_AnySet/Test_AllSet — вся логика tags= в предметах/пассивках
- **EffectManager** (`EffectManager.cs:4`, 332 LOC) — Подсчёт пассивок: GetValue/ModifyValue(PassiveEffects, base, tags) собирает эффекты из EntityClass→предмет(+моды)→в руках→экипировка→прогрессия→челленджи→рецепт→верстак→баффы; итог = base*perc
- **MinEventActionTargetedBase** (`MinEventActionTargetedBase.cs:5`, 324 LOC) — База действий с target= (self/other/selfAOE/otherAOE/…) и tags
- **RequirementBase** (`RequirementBase.cs:5`, 239 LOC) — База <requirement name=…>; ParseRequirement резолвит класс по ТОЧНОМУ имени (Type.GetType); "!Имя" = инверсия; IsValid(MinEventParams)
- **PassiveEffects** (`PassiveEffects.cs:1`, 207 LOC) — ENUM всех имён пассивок (204)
- **MinEffectController** (`MinEffectController.cs:5`, 193 LOC) — Контейнер эффектов (список MinEffectGroup) одного владельца (предмет/бафф/перк/блок/сущность); ParseXml, ModifyValue, FireEvent
- **MinEffectGroup** (`MinEffectGroup.cs:5`, 185 LOC) — Одна <effect_group>: passive_effect + triggered_effect + requirement(s); атрибут tiered/name
- **MinEventTypes** (`MinEventTypes.cs:1`, 118 LOC) — ENUM триггеров <triggered_effect trigger=…> (115)
- **MinEventParams** (`MinEventParams.cs:4`, 80 LOC) — Контекст события (Self, Other, ItemValue, Buff, tags, DamageResponse…) для требований и действий
- **MinEventActionBase** (`MinEventActionBase.cs:6`, 71 LOC) — База действий <triggered_effect action=…>; ParseAction резолвит класс MinEventAction+Имя; Execute/CanExecute
- **TargetedCompareRequirementBase** (`TargetedCompareRequirementBase.cs:3`, 55 LOC) — База требований с target/operation/value (GTE, LT, E…)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| ArmorGroupCount | class | TargetedCompareRequirementBase | ArmorGroupCount.cs:5 | 36 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| ArmorGroupLowestQuality | class | TargetedCompareRequirementBase | ArmorGroupLowestQuality.cs:5 | 36 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| BlockHasTags | class | TargetedCompareRequirementBase | BlockHasTags.cs:5 | 51 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| BlockStandingOn | class | TargetedCompareRequirementBase | BlockStandingOn.cs:5 | 49 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| BurstRoundCount | class | TargetedCompareRequirementBase | BurstRoundCount.cs:3 | 28 | методы: IsValid, GetInfoStrings |
| CatapultStrainAmount | class | TargetedCompareRequirementBase | CatapultStrainAmount.cs:3 | 34 | методы: IsValid |
| CompareItemMetaFloat | class | TargetedCompareRequirementBase | CompareItemMetaFloat.cs:4 | 39 | методы: IsValid, ParseXAttribute |
| CompareLightLevel | class | TargetedCompareRequirementBase | CompareLightLevel.cs:3 | 24 | методы: IsValid, GetInfoStrings |
| CVarCompare | class | TargetedCompareRequirementBase | CVarCompare.cs:5 | 31 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| CVarOperation | enum |  | CVarOperation.cs:1 | 11 | enum (8): set, setvalue, add, subtract, multiply, divide… |
| EffectDisplayValue | class |  | EffectDisplayValue.cs:4 | 150 | методы: IsValid, GetValue, ParseDisplayValue |
| EffectGroupDescription | class |  | EffectGroupDescription.cs:3 | 71 | методы: ParseDescription |
| EffectManager | class |  | EffectManager.cs:4 | 332 | Подсчёт пассивок: GetValue/ModifyValue(PassiveEffects, base, tags) собирает эффекты из EntityClass→предмет(+моды)→в руках→экипировка→прогрессия→челленджи→рецепт→верстак→б |
| EffectManager.ModifierValuesAndSources | class |  | EffectManager.cs:6 | 53 |  |
| EffectManager.ModifierValuesAndSources.ModTypes | enum |  | EffectManager.cs:34 | 6 | enum (3): None, Base, Percentage |
| EffectManager.ModifierValuesAndSources.ValueSourceType | enum |  | EffectManager.cs:8 | 18 | enum (15): None, Self, Held, Worn, Attribute, Skill… |
| EffectManager.ModifierValuesAndSources.ValueTypes | enum |  | EffectManager.cs:27 | 6 | enum (3): None, BaseValue, PercentValue |
| EntityHasMovementTag | class | TargetedCompareRequirementBase | EntityHasMovementTag.cs:4 | 50 | сущность (база TargetedCompareRequirementBase) |
| EntityHasStanceTag | class | TargetedCompareRequirementBase | EntityHasStanceTag.cs:3 | 49 | сущность (база TargetedCompareRequirementBase) |
| EntityTagCompare | class | TargetedCompareRequirementBase | EntityTagCompare.cs:4 | 50 | сущность (база TargetedCompareRequirementBase) |
| FastTags | struct |  | FastTags.cs:5 | 654 | Битовые теги (struct FastTags<TagGroup.Global>): Parse("a,b"), Test_AnySet/Test_AllSet — вся логика tags= в предметах/пассивках |
| GameStatBool | class | RequirementBase | GameStatBool.cs:5 | 30 | методы: IsValid, ParseXAttribute |
| GameStatFloat | class | TargetedCompareRequirementBase | GameStatFloat.cs:5 | 31 | методы: IsValid, ParseXAttribute |
| GameStatInt | class | TargetedCompareRequirementBase | GameStatInt.cs:5 | 31 | методы: IsValid, ParseXAttribute |
| HasAttachedPrefab | class | TargetedCompareRequirementBase | HasAttachedPrefab.cs:6 | 57 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| HasBuff | class | TargetedCompareRequirementBase | HasBuff.cs:5 | 39 | методы: IsValid, ParseXAttribute, GetInfoStrings |
| HasParticle | class | TargetedCompareRequirementBase | HasParticle.cs:4 | 30 | методы: IsValid, ParseXAttribute |
| HasTrackedEntity | class | TargetedCompareRequirementBase | HasTrackedEntity.cs:6 | 70 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| HitLocation | class | TargetedCompareRequirementBase | HitLocation.cs:5 | 43 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| HoldingItemBroken | class | TargetedCompareRequirementBase | HoldingItemBroken.cs:3 | 21 | методы: IsValid |
| HoldingItemHasTags | class | TargetedCompareRequirementBase | HoldingItemHasTags.cs:5 | 49 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| IMinEventAction | interface |  | IMinEventAction.cs:3 | 10 | интерфейс: CanExecute, Execute, ParseXmlAttribute, ParseXMLPostProcess |
| InBiome | class | TargetedCompareRequirementBase | InBiome.cs:5 | 39 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| InSafeZone | class | TargetedCompareRequirementBase | InSafeZone.cs:4 | 25 | методы: IsValid, GetInfoStrings |
| IsAlive | class | TargetedCompareRequirementBase | IsAlive.cs:4 | 25 | методы: IsValid, GetInfoStrings |
| IsAlly | class | TargetedCompareRequirementBase | IsAlly.cs:3 | 21 | методы: IsValid |
| IsAttachedToEntity | class | TargetedCompareRequirementBase | IsAttachedToEntity.cs:4 | 21 | методы: IsValid, GetInfoStrings |
| IsBloodMoon | class | TargetedCompareRequirementBase | IsBloodMoon.cs:4 | 17 | методы: IsValid, GetInfoStrings |
| IsCorpse | class | TargetedCompareRequirementBase | IsCorpse.cs:4 | 17 | методы: IsValid, GetInfoStrings |
| IsDay | class | TargetedCompareRequirementBase | IsDay.cs:4 | 21 | методы: IsValid, GetInfoStrings |
| IsDayNumber | class | TargetedCompareRequirementBase | IsDayNumber.cs:3 | 17 | методы: IsValid |
| IsEquipped | class | TargetedCompareRequirementBase | IsEquipped.cs:3 | 46 | методы: IsValid |
| IsFPV | class | TargetedCompareRequirementBase | IsFPV.cs:3 | 24 | методы: IsValid |
| IsHeldItem | class | TargetedCompareRequirementBase | IsHeldItem.cs:4 | 22 | методы: IsValid, GetInfoStrings |
| IsIndoors | class | TargetedCompareRequirementBase | IsIndoors.cs:4 | 21 | методы: IsValid, GetInfoStrings |
| IsInstigator | class | TargetedCompareRequirementBase | IsInstigator.cs:3 | 12 | методы: IsValid |
| IsItemActive | class | TargetedCompareRequirementBase | IsItemActive.cs:3 | 28 | методы: IsValid |
| IsLocalPlayer | class | TargetedCompareRequirementBase | IsLocalPlayer.cs:3 | 16 | методы: IsValid |
| IsLookingAtBlock | class | RequirementBase | IsLookingAtBlock.cs:3 | 42 | методы: IsValid, ParseXAttribute |
| IsLookingAtEntity | class | IsLookingAtBlock | IsLookingAtEntity.cs:3 | 28 | методы: ParseXAttribute |
| IsMale | class | TargetedCompareRequirementBase | IsMale.cs:4 | 21 | методы: IsValid, GetInfoStrings |
| IsNight | class | TargetedCompareRequirementBase | IsNight.cs:4 | 21 | методы: IsValid, GetInfoStrings |
| IsOnLadder | class | TargetedCompareRequirementBase | IsOnLadder.cs:4 | 21 | методы: IsValid, GetInfoStrings |
| IsPrimaryAttack | class | TargetedCompareRequirementBase | IsPrimaryAttack.cs:3 | 20 | методы: IsValid |
| IsSDCS | class | TargetedCompareRequirementBase | IsSDCS.cs:3 | 17 | методы: IsValid |
| IsSecondaryAttack | class | TargetedCompareRequirementBase | IsSecondaryAttack.cs:3 | 20 | методы: IsValid |
| IsSheltered | class | TargetedCompareRequirementBase | IsSheltered.cs:4 | 21 | методы: IsValid, GetInfoStrings |
| IsSleeping | class | TargetedCompareRequirementBase | IsSleeping.cs:4 | 26 | методы: IsValid, GetInfoStrings |
| IsStatAtMax | class | TargetedCompareRequirementBase | IsStatAtMax.cs:4 | 64 | методы: IsValid, ParseXAttribute |
| IsStatAtMax.StatTypes | enum |  | IsStatAtMax.cs:7 | 9 | enum (5): None, Health, Stamina, Food, Water |
| ItemHasTags | class | TargetedCompareRequirementBase | ItemHasTags.cs:5 | 51 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| MinEffectController | class |  | MinEffectController.cs:5 | 193 | Контейнер эффектов (список MinEffectGroup) одного владельца (предмет/бафф/перк/блок/сущность); ParseXml, ModifyValue, FireEvent |
| MinEffectController.SourceParentType | enum |  | MinEffectController.cs:7 | 11 | enum (8): None, ItemClass, ItemModifierClass, EntityClass, ProgressionClass, BuffClass… |
| MinEffectGameVars | class |  | MinEffectGameVars.cs:1 | 11 | методы: GetValueForVar |
| MinEffectGroup | class |  | MinEffectGroup.cs:5 | 185 | Одна <effect_group>: passive_effect + triggered_effect + requirement(s); атрибут tiered/name |
| MinEvent | class |  | MinEvent.cs:1 | 23 |  |
| MinEventActionAddBuff | class | MinEventActionBuffModifierBase | MinEventActionAddBuff.cs:9 | 133 | triggered_effect action="AddBuff" |
| MinEventActionAddChatMessage | class | MinEventActionTargetedBase | MinEventActionAddChatMessage.cs:4 | 52 | triggered_effect action="AddChatMessage" |
| MinEventActionAddHealth | class | MinEventActionTargetedBase | MinEventActionAddHealth.cs:4 | 58 | triggered_effect action="AddHealth" |
| MinEventActionAddOrRemoveBuff | class | MinEventActionAddBuff | MinEventActionAddOrRemoveBuff.cs:3 | 24 | triggered_effect action="AddOrRemoveBuff" |
| MinEventActionAddPart | class | MinEventActionTargetedBase | MinEventActionAddPart.cs:5 | 149 | triggered_effect action="AddPart" |
| MinEventActionAddPartFPV | class | MinEventActionAddPart | MinEventActionAddPartFPV.cs:3 | 12 | triggered_effect action="AddPartFPV" |
| MinEventActionAddPartTPV | class | MinEventActionAddPart | MinEventActionAddPartTPV.cs:3 | 12 | triggered_effect action="AddPartTPV" |
| MinEventActionAddProgressionLevel | class | MinEventActionTargetedBase | MinEventActionAddProgressionLevel.cs:10 | 118 | triggered_effect action="AddProgressionLevel" |
| MinEventActionAltSounds | class | MinEventActionTargetedBase | MinEventActionAltSounds.cs:5 | 37 | triggered_effect action="AltSounds" |
| MinEventActionAnimatorFireTrigger | class | MinEventActionTargetedBase | MinEventActionAnimatorFireTrigger.cs:4 | 31 | triggered_effect action="AnimatorFireTrigger" |
| MinEventActionAnimatorResetTrigger | class | MinEventActionTargetedBase | MinEventActionAnimatorResetTrigger.cs:4 | 31 | triggered_effect action="AnimatorResetTrigger" |
| MinEventActionAnimatorSetBool | class | MinEventActionTargetedBase | MinEventActionAnimatorSetBool.cs:4 | 40 | triggered_effect action="AnimatorSetBool" |
| MinEventActionAnimatorSetFloat | class | MinEventActionTargetedBase | MinEventActionAnimatorSetFloat.cs:4 | 40 | triggered_effect action="AnimatorSetFloat" |
| MinEventActionAnimatorSetInt | class | MinEventActionTargetedBase | MinEventActionAnimatorSetInt.cs:4 | 40 | triggered_effect action="AnimatorSetInt" |
| MinEventActionAnimatorSetWalkType | class | MinEventActionTargetedBase | MinEventActionAnimatorSetWalkType.cs:4 | 29 | triggered_effect action="AnimatorSetWalkType" |
| MinEventActionAttachParticleEffectToEntity | class | MinEventActionTargetedBase | MinEventActionAttachParticleEffectToEntity.cs:6 | 240 | triggered_effect action="AttachParticleEffectToEntity" |
| MinEventActionAttachPrefabToEntity | class | MinEventActionTargetedBase | MinEventActionAttachPrefabToEntity.cs:5 | 90 | triggered_effect action="AttachPrefabToEntity" |
| MinEventActionAttachPrefabToHeldItem | class | MinEventActionBase | MinEventActionAttachPrefabToHeldItem.cs:5 | 125 | triggered_effect action="AttachPrefabToHeldItem" |
| MinEventActionAwardChallenge | class | MinEventActionTargetedBase | MinEventActionAwardChallenge.cs:4 | 69 | triggered_effect action="AwardChallenge" |
| MinEventActionAwardQuestStat | class | MinEventActionTargetedBase | MinEventActionAwardQuestStat.cs:4 | 69 | triggered_effect action="AwardQuestStat" |
| MinEventActionBase | class | IMinEventAction | MinEventActionBase.cs:6 | 71 | База действий <triggered_effect action=…>; ParseAction резолвит класс MinEventAction+Имя; Execute/CanExecute |
| MinEventActionBuffModifierBase | class | MinEventActionTargetedBase | MinEventActionBuffModifierBase.cs:4 | 86 | triggered_effect action="BuffModifierBase" |
| MinEventActionCallGameEvent | class | MinEventActionTargetedBase | MinEventActionCallGameEvent.cs:4 | 48 | triggered_effect action="CallGameEvent" |
| MinEventActionCVarLogValue | class | MinEventActionTargetedBase | MinEventActionCVarLogValue.cs:4 | 25 | triggered_effect action="CVarLogValue" |
| MinEventActionDamage | class | MinEventActionTargetedBase | MinEventActionDamage.cs:4 | 40 | triggered_effect action="Damage" |
| MinEventActionExplode | class | MinEventActionTargetedBase | MinEventActionExplode.cs:6 | 85 | triggered_effect action="Explode" |
| MinEventActionFadeOutSound | class | MinEventActionSoundBase | MinEventActionFadeOutSound.cs:4 | 12 | triggered_effect action="FadeOutSound" |
| MinEventActionGetBuffDuration | class | MinEventActionTargetedBase | MinEventActionGetBuffDuration.cs:4 | 34 | triggered_effect action="GetBuffDuration" |
| MinEventActionGiveExp | class | MinEventActionTargetedBase | MinEventActionGiveExp.cs:4 | 65 | triggered_effect action="GiveExp" |
| MinEventActionGiveSkillExp | class | MinEventActionTargetedBase | MinEventActionGiveSkillExp.cs:4 | 69 | triggered_effect action="GiveSkillExp" |
| MinEventActionLogItemData | class | MinEventActionBase | MinEventActionLogItemData.cs:3 | 14 | triggered_effect action="LogItemData" |
| MinEventActionLogMessage | class | MinEventActionBase | MinEventActionLogMessage.cs:4 | 22 | triggered_effect action="LogMessage" |
| MinEventActionModifyCVar | class | MinEventActionTargetedBase | MinEventActionModifyCVar.cs:6 | 192 | triggered_effect action="ModifyCVar" |
| MinEventActionModifyCVar.RandomRollTypes | enum | byte | MinEventActionModifyCVar.cs:17 | 8 | enum (4): none, randomInt, randomFloat, tierList |
| MinEventActionModifyCVar.SeedType | enum |  | MinEventActionModifyCVar.cs:9 | 7 | enum (3): Item, Player, Random |
| MinEventActionModifyScreenEffect | class | MinEventActionBase | MinEventActionModifyScreenEffect.cs:4 | 51 | triggered_effect action="ModifyScreenEffect" |
| MinEventActionModifyStat | class | MinEventActionTargetedBase | MinEventActionModifyStat.cs:4 | 106 | triggered_effect action="ModifyStat" |
| MinEventActionModifyStat.OperationTypes | enum |  | MinEventActionModifyStat.cs:7 | 12 | enum (8): set, setvalue, add, subtract, multiply, divide… |
| MinEventActionModifyStats | class | MinEventActionTargetedBase | MinEventActionModifyStats.cs:6 | 191 | triggered_effect action="ModifyStats" |
| MinEventActionModifyStats.OperationTypes | enum |  | MinEventActionModifyStats.cs:9 | 12 | enum (8): set, setvalue, add, subtract, multiply, divide… |
| MinEventActionPinToolbeltMessage | class | MinEventActionBase | MinEventActionPinToolbeltMessage.cs:4 | 25 | triggered_effect action="PinToolbeltMessage" |
| MinEventActionPlaySound | class | MinEventActionSoundBase | MinEventActionPlaySound.cs:5 | 35 | triggered_effect action="PlaySound" |
| MinEventActionRagdoll | class | MinEventActionTargetedBase | MinEventActionRagdoll.cs:5 | 96 | triggered_effect action="Ragdoll" |
| MinEventActionRage | class | MinEventActionTargetedBase | MinEventActionRage.cs:4 | 52 | triggered_effect action="Rage" |
| MinEventActionRefreshPerks | class | MinEventActionBase | MinEventActionRefreshPerks.cs:4 | 25 | triggered_effect action="RefreshPerks" |
| MinEventActionRemoveAllNegativeBuffs | class | MinEventActionTargetedBase | MinEventActionRemoveAllNegativeBuffs.cs:3 | 17 | triggered_effect action="RemoveAllNegativeBuffs" |
| MinEventActionRemoveBuff | class | MinEventActionBuffModifierBase | MinEventActionRemoveBuff.cs:3 | 8 | triggered_effect action="RemoveBuff" |
| MinEventActionRemoveCVar | class | MinEventActionTargetedBase | MinEventActionRemoveCVar.cs:4 | 28 | triggered_effect action="RemoveCVar" |
| MinEventActionRemovePart | class | MinEventActionTargetedBase | MinEventActionRemovePart.cs:4 | 34 | triggered_effect action="RemovePart" |
| MinEventActionRemoveParticleEffectFromEntity | class | MinEventActionTargetedBase | MinEventActionRemoveParticleEffectFromEntity.cs:4 | 34 | triggered_effect action="RemoveParticleEffectFromEntity" |
| MinEventActionRemovePrefabFromEntity | class | MinEventActionTargetedBase | MinEventActionRemovePrefabFromEntity.cs:5 | 59 | triggered_effect action="RemovePrefabFromEntity" |
| MinEventActionRemoveToolbeltMessage | class | MinEventActionBase | MinEventActionRemoveToolbeltMessage.cs:4 | 25 | triggered_effect action="RemoveToolbeltMessage" |
| MinEventActionResetHeldItem | class | MinEventActionTargetedBase | MinEventActionResetHeldItem.cs:3 | 8 | triggered_effect action="ResetHeldItem" |
| MinEventActionResetProgression | class | MinEventActionTargetedBase | MinEventActionResetProgression.cs:5 | 70 | triggered_effect action="ResetProgression" |
| MinEventActionSetAudioMixerState | class | MinEventActionTargetedBase | MinEventActionSetAudioMixerState.cs:5 | 70 | triggered_effect action="SetAudioMixerState" |
| MinEventActionSetAudioMixerState.AudioMixerStates | enum |  | MinEventActionSetAudioMixerState.cs:8 | 5 | enum (2): Stunned, Deafened |
| MinEventActionSetBigHead | class | MinEventActionTargetedBase | MinEventActionSetBigHead.cs:4 | 57 | triggered_effect action="SetBigHead" |
| MinEventActionSetDancing | class | MinEventActionTargetedBase | MinEventActionSetDancing.cs:4 | 24 | triggered_effect action="SetDancing" |
| MinEventActionSetHeadSize | class | MinEventActionTargetedBase | MinEventActionSetHeadSize.cs:4 | 25 | triggered_effect action="SetHeadSize" |
| MinEventActionSetHeldItemJammed | class | MinEventActionBase | MinEventActionSetHeldItemJammed.cs:3 | 12 | triggered_effect action="SetHeldItemJammed" |
| MinEventActionSetItemInSlot | class | MinEventActionTargetedBase | MinEventActionSetItemInSlot.cs:5 | 41 | triggered_effect action="SetItemInSlot" |
| MinEventActionSetItemMetaFloat | class | MinEventActionBase | MinEventActionSetItemMetaFloat.cs:4 | 70 | triggered_effect action="SetItemMetaFloat" |
| MinEventActionSetNavObject | class | MinEventActionTargetedBase | MinEventActionSetNavObject.cs:4 | 65 | triggered_effect action="SetNavObject" |
| MinEventActionSetOverrideLoot | class | MinEventActionTargetedBase | MinEventActionSetOverrideLoot.cs:4 | 43 | triggered_effect action="SetOverrideLoot" |
| MinEventActionSetPartActive | class | MinEventActionBase | MinEventActionSetPartActive.cs:4 | 71 | triggered_effect action="SetPartActive" |
| MinEventActionSetPitch | class | MinEventActionTargetedBase | MinEventActionSetPitch.cs:4 | 25 | triggered_effect action="SetPitch" |
| MinEventActionSetProgressionLevel | class | MinEventActionTargetedBase | MinEventActionSetProgressionLevel.cs:9 | 102 | triggered_effect action="SetProgressionLevel" |
| MinEventActionSetScale | class | MinEventActionTargetedBase | MinEventActionSetScale.cs:4 | 27 | triggered_effect action="SetScale" |
| MinEventActionSetTransformActive | class | MinEventActionBase | MinEventActionSetTransformActive.cs:5 | 64 | triggered_effect action="SetTransformActive" |
| MinEventActionSetTransformChildrenActive | class | MinEventActionBase | MinEventActionSetTransformChildrenActive.cs:5 | 67 | triggered_effect action="SetTransformChildrenActive" |
| MinEventActionSetTwitchCooldown | class | MinEventActionTargetedBase | MinEventActionSetTwitchCooldown.cs:4 | 41 | triggered_effect action="SetTwitchCooldown" |
| MinEventActionSetTwitchProgressionDisabled | class | MinEventActionTargetedBase | MinEventActionSetTwitchProgressionDisabled.cs:5 | 36 | triggered_effect action="SetTwitchProgressionDisabled" |
| MinEventActionShakeCamera | class | MinEventActionTargetedBase | MinEventActionShakeCamera.cs:6 | 122 | triggered_effect action="ShakeCamera" |
| MinEventActionShowToolbeltMessage | class | MinEventActionTargetedBase | MinEventActionShowToolbeltMessage.cs:4 | 75 | triggered_effect action="ShowToolbeltMessage" |
| MinEventActionSoundBase | class | MinEventActionTargetedBase | MinEventActionSoundBase.cs:3 | 69 | triggered_effect action="SoundBase" |
| MinEventActionStopSound | class | MinEventActionSoundBase | MinEventActionStopSound.cs:5 | 27 | triggered_effect action="StopSound" |
| MinEventActionTargetedBase | class | MinEventActionBase | MinEventActionTargetedBase.cs:5 | 324 | База действий с target= (self/other/selfAOE/otherAOE/…) и tags |
| MinEventActionTargetedBase.TargetTypes | enum |  | MinEventActionTargetedBase.cs:7 | 9 | enum (6): self, other, selfAOE, otherAOE, positionAOE, selfOtherPlayers |
| MinEventActionUnregisterSequenceLink | class | MinEventActionTargetedBase | MinEventActionUnregisterSequenceLink.cs:4 | 27 | triggered_effect action="UnregisterSequenceLink" |
| MinEventParams | class |  | MinEventParams.cs:4 | 80 | Контекст события (Self, Other, ItemValue, Buff, tags, DamageResponse…) для требований и действий |
| MinEventTarget | class |  | MinEventTarget.cs:4 | 7 |  |
| MinEventTypes | enum |  | MinEventTypes.cs:1 | 118 | ENUM триггеров <triggered_effect trigger=…> (115) |
| NotHasBuff | class | TargetedCompareRequirementBase | NotHasBuff.cs:5 | 35 | методы: IsValid, ParseXAttribute, GetInfoStrings |
| NPCIsAlert | class | TargetedCompareRequirementBase | NPCIsAlert.cs:3 | 24 | методы: IsValid, GetInfoStrings |
| PassiveEffect | class |  | PassiveEffect.cs:5 | 694 | <passive_effect name operation value level tier tags …>; операции base_set/base_add/base_subtract/perc_set/perc_add/perc_subtract; ParsePassiveEffect, ModifyValue |
| PassiveEffect.ValueModifierTypes | enum |  | PassiveEffect.cs:7 | 10 | enum (7): base_set, base_add, base_subtract, perc_set, perc_add, perc_subtract… |
| PassiveEffects | enum | byte | PassiveEffects.cs:1 | 207 | ENUM всех имён пассивок (204) |
| PerksUnlocked | class | TargetedCompareRequirementBase | PerksUnlocked.cs:5 | 45 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| PlayerItemCount | class | TargetedCompareRequirementBase | PlayerItemCount.cs:5 | 48 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| PlayerItemCountByTags | class | TargetedCompareRequirementBase | PlayerItemCountByTags.cs:4 | 32 | методы: IsValid, ParseXAttribute |
| PlayerLevel | class | TargetedCompareRequirementBase | PlayerLevel.cs:4 | 26 | методы: IsValid, GetInfoStrings |
| ProgressionLevel | class | TargetedCompareRequirementBase | ProgressionLevel.cs:5 | 50 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| ProjectileHasTags | class | TargetedCompareRequirementBase | ProjectileHasTags.cs:3 | 47 | методы: IsValid, ParseXAttribute |
| RandomRoll | class | TargetedCompareRequirementBase | RandomRoll.cs:7 | 76 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| RandomRoll.SeedType | enum |  | RandomRoll.cs:10 | 7 | enum (3): Item, Player, Random |
| RecipeUnlocked | class | TargetedCompareRequirementBase | RecipeUnlocked.cs:5 | 49 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| RequirementBase | class | IRequirement | RequirementBase.cs:5 | 239 | База <requirement name=…>; ParseRequirement резолвит класс по ТОЧНОМУ имени (Type.GetType); "!Имя" = инверсия; IsValid(MinEventParams) |
| RequirementBase.OperationTypes | enum |  | RequirementBase.cs:7 | 23 | enum (19): None, Equals, EQ, E, NotEquals, NEQ… |
| RequirementGroup | class |  | RequirementGroup.cs:3 | 119 | методы: IsValid, GetInfoStrings |
| RequirementGroup | class | BaseRequirement | Quests.Requirements/RequirementGroup.cs:6 | 73 | методы: SetupRequirement, CheckRequirement, Clone |
| RequirementGroup.GroupOperator | enum |  | Quests.Requirements/RequirementGroup.cs:9 | 5 | enum (2): AND, OR |
| RequirementGroup.Op | enum |  | RequirementGroup.cs:5 | 5 | enum (2): And, Or |
| RequirementItemModTier | class | RequirementBase | RequirementItemModTier.cs:5 | 57 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| RequirementItemTier | class | RequirementBase | RequirementItemTier.cs:4 | 25 | методы: IsValid, GetInfoStrings |
| RoundsInMagazine | class | TargetedCompareRequirementBase | RoundsInMagazine.cs:4 | 25 | методы: IsValid, GetInfoStrings |
| SandboxOptionBool | class | RequirementBase | SandboxOptionBool.cs:6 | 30 | методы: IsValid, ParseXAttribute |
| SandboxOptionFloat | class | TargetedCompareRequirementBase | SandboxOptionFloat.cs:6 | 31 | методы: IsValid, ParseXAttribute |
| SandboxOptionInt | class | TargetedCompareRequirementBase | SandboxOptionInt.cs:6 | 31 | методы: IsValid, ParseXAttribute |
| StatCompareAbs | class | TargetedCompareRequirementBase | StatCompareAbs.cs:4 | 81 | методы: IsValid, Compare, GetInfoStrings, ParseXAttribute |
| StatCompareAbs.StatSample | enum |  | StatCompareAbs.cs:17 | 6 | enum (2): Current, StartOfFrame |
| StatCompareAbs.StatTypes | enum |  | StatCompareAbs.cs:6 | 10 | enum (6): None, Health, Stamina, Food, Water, Armor |
| StatCompareCurrent | class | StatCompareAbs | StatCompareCurrent.cs:3 | 29 | методы: Compare |
| StatCompareMax | class | StatCompareAbs | StatCompareMax.cs:3 | 26 | методы: Compare |
| StatCompareModMax | class | StatCompareAbs | StatCompareModMax.cs:3 | 26 | методы: Compare |
| StatComparePercCurrentToMax | class | StatCompareAbs | StatComparePercCurrentToMax.cs:3 | 48 | методы: Compare |
| StatComparePercCurrentToModMax | class | StatCompareAbs | StatComparePercCurrentToModMax.cs:3 | 30 | методы: Compare |
| StatComparePercModMaxToMax | class | StatCompareAbs | StatComparePercModMaxToMax.cs:3 | 13 | методы: Compare |
| TagGroup | class |  | TagGroup.cs:1 | 18 |  |
| TagGroup.Global | class | TagsGroupAbs | TagGroup.cs:11 | 3 |  |
| TagGroup.Poi | class | TagsGroupAbs | TagGroup.cs:15 | 3 |  |
| TagGroup.TagsGroupAbs | class |  | TagGroup.cs:3 | 7 |  |
| TargetedCompareRequirementBase | class | RequirementBase | TargetedCompareRequirementBase.cs:3 | 55 | База требований с target/operation/value (GTE, LT, E…) |
| TargetedCompareRequirementBase.TargetTypes | enum |  | TargetedCompareRequirementBase.cs:5 | 7 | enum (3): self, other, instigator |
| TargetRange | class | TargetedCompareRequirementBase | TargetRange.cs:4 | 33 | методы: IsValid, GetInfoStrings |
| TimeOfDay | class | TargetedCompareRequirementBase | TimeOfDay.cs:4 | 33 | методы: IsValid, GetInfoStrings |
| TriggerHasTags | class | TargetedCompareRequirementBase | TriggerHasTags.cs:5 | 48 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| ValueModifierBase | class |  | ValueModifierBase.cs:1 | 3 |  |
| WasAlive | class | TargetedCompareRequirementBase | WasAlive.cs:4 | 25 | методы: IsValid, GetInfoStrings |
| WornItemMods | class | TargetedCompareRequirementBase | WornItemMods.cs:5 | 54 | методы: IsValid, GetInfoStrings, ParseXAttribute |
| WornItems | class | TargetedCompareRequirementBase | WornItems.cs:5 | 41 | методы: IsValid, GetInfoStrings, ParseXAttribute |
