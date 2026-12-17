# Домен CHALLENGES: Челленджи

Типов (с вложенными): 55; верхнего уровня: 49; файлов: 49; строк кода ≈ 6381.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **Challenge** (`Challenges/Challenge.cs:11`, 479 LOC) — Челлендж игрока; цели ChallengeObjective*

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BaseChallengeObjective | class |  | Challenges/BaseChallengeObjective.cs:6 | 359 | методы: BaseInit, ResetComplete, Init, HandleOnCreated, HandleCheckStatus |
| BaseRequirementObjectiveGroup | class |  | Challenges/BaseRequirementObjectiveGroup.cs:6 | 154 | методы: CreateRequirements, HandleAddHooks, CheckPrerequisites, HandleRemoveHooks, HasPrerequisiteCondition |
| Challenge | class |  | Challenges/Challenge.cs:11 | 479 | Челлендж игрока; цели ChallengeObjective* |
| Challenge.ChallengeStates | enum | byte | Challenges/Challenge.cs:14 | 6 | enum (3): Active, Completed, Redeemed |
| ChallengeBaseTrackedItemObjective | class | BaseChallengeObjective | Challenges/ChallengeBaseTrackedItemObjective.cs:6 | 124 | методы: Init, SetupItem, HandleAddHooks, HandleTrackingStarted, HandleTrackingEnded |
| ChallengeCategory | class |  | Challenges/ChallengeCategory.cs:7 | 92 | методы: CanShow, ParseElement |
| ChallengeCategory.ShowTypes | enum |  | Challenges/ChallengeCategory.cs:9 | 7 | enum (4): Normal, CVar, Twitch, BiomeProgression |
| ChallengeClass | class |  | Challenges/ChallengeClass.cs:9 | 410 | методы: NewClass, Cleanup, InitChallenges, HasEventsOrPassives, ModifyValue |
| ChallengeClass.ResourceRequiredTypes | enum |  | Challenges/ChallengeClass.cs:19 | 7 | enum (4): Resource, Ore, Seed, Crop |
| ChallengeClass.UINavTypes | enum |  | Challenges/ChallengeClass.cs:12 | 6 | enum (3): None, Crafting, TwitchActions |
| ChallengeGroup | class |  | Challenges/ChallengeGroup.cs:7 | 244 | методы: NewClass, GetGroup, AddChallengeCount, AddChallenge, ParseElement |
| ChallengeGroup.ChallengeCount | class |  | Challenges/ChallengeGroup.cs:9 | 6 |  |
| ChallengeGroupEntry | class |  | Challenges/ChallengeGroupEntry.cs:5 | 83 | методы: CreateChallenges, Update, AddAnyMissingChallenges, ResetChallenges |
| ChallengeJournal | class |  | ChallengeJournal.cs:8 | 446 | методы: Read, Write, Clone, Update, FireEvent |
| ChallengeObjectiveBlockPlace | class | BaseChallengeObjective | Challenges/ChallengeObjectiveBlockPlace.cs:6 | 85 | методы: HandleOnCreated, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveBlockUpgrade | class | BaseChallengeObjective | Challenges/ChallengeObjectiveBlockUpgrade.cs:6 | 104 | методы: HandleOnCreated, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveBloodmoon | class | BaseChallengeObjective | Challenges/ChallengeObjectiveBloodmoon.cs:5 | 62 | методы: Init, HandleAddHooks, HandleRemoveHooks, Clone |
| ChallengeObjectiveChallengeComplete | class | BaseChallengeObjective | Challenges/ChallengeObjectiveChallengeComplete.cs:7 | 161 | методы: BaseInit, HandleOnCreated, HandleAddHooks, HandleRemoveHooks, ParseElement |
| ChallengeObjectiveChallengeStatAwarded | class | BaseChallengeObjective | Challenges/ChallengeObjectiveChallengeStatAwarded.cs:6 | 121 | методы: HandleAddHooks, HandleRemoveHooks, HandleTrackingStarted, HandleTrackingEnded, ParseElement |
| ChallengeObjectiveCraft | class | BaseChallengeObjective | Challenges/ChallengeObjectiveCraft.cs:6 | 196 | методы: Init, HandleOnCreated, HandleAddHooks, HandleRemoveHooks, HandleTrackingStarted |
| ChallengeObjectiveCureDebuff | class | BaseChallengeObjective | Challenges/ChallengeObjectiveCureDebuff.cs:6 | 101 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveEnterBiome | class | BaseChallengeObjective | Challenges/ChallengeObjectiveEnterBiome.cs:6 | 55 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveGather | class | ChallengeBaseTrackedItemObjective | Challenges/ChallengeObjectiveGather.cs:5 | 165 | методы: Init, HandleAddHooks, HandleTrackingStarted, HandleTrackingEnded, CheckObjectiveComplete |
| ChallengeObjectiveGatherByTag | class | ChallengeBaseTrackedItemObjective | Challenges/ChallengeObjectiveGatherByTag.cs:6 | 190 | методы: Init, HandleAddHooks, HandleTrackingStarted, HandleTrackingEnded, CheckObjectiveComplete |
| ChallengeObjectiveGatherIngredient | class | ChallengeBaseTrackedItemObjective | Challenges/ChallengeObjectiveGatherIngredient.cs:6 | 207 | методы: Init, HandleAddHooks, CheckObjectiveComplete, UpdateStatus, HandleRemoveHooks |
| ChallengeObjectiveHarvest | class | ChallengeBaseTrackedItemObjective | Challenges/ChallengeObjectiveHarvest.cs:6 | 135 | методы: Init, HandleOnCreated, HandleAddHooks, HandleRemoveHooks, HandleTrackingStarted |
| ChallengeObjectiveHarvestByTag | class | ChallengeBaseTrackedItemObjective | Challenges/ChallengeObjectiveHarvestByTag.cs:6 | 178 | методы: Init, HandleOnCreated, HandleAddHooks, HandleRemoveHooks, HandleTrackingStarted |
| ChallengeObjectiveHold | class | BaseChallengeObjective | Challenges/ChallengeObjectiveHold.cs:6 | 79 | методы: Init, HandleAddHooks, HandleRemoveHooks, HandleCheckStatus, ParseElement |
| ChallengeObjectiveKill | class | BaseChallengeObjective | Challenges/ChallengeObjectiveKill.cs:6 | 118 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveKillByTag | class | BaseChallengeObjective | Challenges/ChallengeObjectiveKillByTag.cs:6 | 123 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveLootContainer | class | BaseChallengeObjective | Challenges/ChallengeObjectiveLootContainer.cs:5 | 44 | методы: Init, HandleAddHooks, HandleRemoveHooks, Clone |
| ChallengeObjectiveMeetTrader | class | BaseChallengeObjective | Challenges/ChallengeObjectiveMeetTrader.cs:6 | 65 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveQuestComplete | class | BaseChallengeObjective | Challenges/ChallengeObjectiveQuestComplete.cs:6 | 89 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveScrap | class | BaseChallengeObjective | Challenges/ChallengeObjectiveScrap.cs:6 | 67 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveSpendSkillPoint | class | BaseChallengeObjective | Challenges/ChallengeObjectiveSpendSkillPoint.cs:6 | 66 | методы: HandleOnCreated, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveSurvive | class | BaseChallengeObjective | Challenges/ChallengeObjectiveSurvive.cs:5 | 48 | методы: Init, HandleAddHooks, HandleRemoveHooks, Clone |
| ChallengeObjectiveTime | class | BaseChallengeObjective | Challenges/ChallengeObjectiveTime.cs:6 | 141 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Read |
| ChallengeObjectiveTrader | class | BaseChallengeObjective | Challenges/ChallengeObjectiveTrader.cs:6 | 109 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveTwitch | class | BaseChallengeObjective | Challenges/ChallengeObjectiveTwitch.cs:7 | 85 | методы: HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveType | enum | byte | Challenges/ChallengeObjectiveType.cs:3 | 31 | enum (28): Invalid, BlockPlace, BlockUpgrade, Bloodmoon, Craft, CureDebuff… |
| ChallengeObjectiveUseItem | class | BaseChallengeObjective | Challenges/ChallengeObjectiveUseItem.cs:6 | 94 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveWear | class | BaseChallengeObjective | Challenges/ChallengeObjectiveWear.cs:6 | 101 | методы: Init, HandleAddHooks, HandleRemoveHooks, ParseElement, Clone |
| ChallengeObjectiveWindowOpen | class | BaseChallengeObjective | Challenges/ChallengeObjectiveWindowOpen.cs:5 | 69 | методы: Init, HandleAddHooks, HandleRemoveHooks, Clone, CompleteObjective |
| ChallengeStateChanged | delegate |  | Challenges/ChallengeStateChanged.cs:3 | 1 | delegate: public delegate void ChallengeStateChanged(Challenge challenge) |
| ChallengeTrackingHandler | class |  | Challenges/ChallengeTrackingHandler.cs:6 | 90 | методы: Update, AddTrackingEntry, RemoveTrackingEntry |
| RequirementGroupPhase | class |  | Challenges/RequirementGroupPhase.cs:5 | 102 | методы: AddChallengeObjective, AddHooks, HandleCheckStatus, HandleRemoveHooks, ResetComplete |
| RequirementObjectiveGroupBlockUpgrade | class | BaseRequirementObjectiveGroup | Challenges/RequirementObjectiveGroupBlockUpgrade.cs:6 | 204 | методы: CreateRequirements, HasPrerequisiteCondition, Clone |
| RequirementObjectiveGroupCraft | class | BaseRequirementObjectiveGroup | Challenges/RequirementObjectiveGroupCraft.cs:6 | 67 | методы: CreateRequirements, HasPrerequisiteCondition, Clone |
| RequirementObjectiveGroupGatherIngredients | class | BaseRequirementObjectiveGroup | Challenges/RequirementObjectiveGroupGatherIngredients.cs:6 | 67 | методы: CreateRequirements, HasPrerequisiteCondition, Clone |
| RequirementObjectiveGroupHold | class | BaseRequirementObjectiveGroup | Challenges/RequirementObjectiveGroupHold.cs:6 | 45 | методы: CreateRequirements, HasPrerequisiteCondition, Clone |
| RequirementObjectiveGroupPlace | class | BaseRequirementObjectiveGroup | Challenges/RequirementObjectiveGroupPlace.cs:6 | 135 | методы: CreateRequirements, HasPrerequisiteCondition, Clone |
| RequirementObjectiveGroupWindowOpen | class | BaseRequirementObjectiveGroup | Challenges/RequirementObjectiveGroupWindowOpen.cs:6 | 43 | методы: CreateRequirements, HasPrerequisiteCondition, Clone |
| TrackingEntry | class |  | Challenges/TrackingEntry.cs:7 | 134 | методы: AddHooks, RemoveHooks, StartUpdate, HandleTrack, EndUpdate |
| TrackingEntry.TrackedBlock | class |  | Challenges/TrackingEntry.cs:10 | 15 |  |
| TwitchObjectiveTypes | enum |  | Challenges/TwitchObjectiveTypes.cs:3 | 13 | enum (10): Enabled, EnableExtras, HelperReward, ChannelPointRedeems, VoteComplete, PimpPot… |
