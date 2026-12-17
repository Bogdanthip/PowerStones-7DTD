# Домен QUESTS_TRADERS: Квесты, цели, награды, диалоги, торговцы

Типов (с вложенными): 205; верхнего уровня: 162; файлов: 162; строк кода ≈ 19498.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **Quest** (`Quest.cs:15`, 2045 LOC) — Экземпляр квеста игрока (состояние, цели, позиция)
- **QuestEventManager** (`QuestEventManager.cs:9`, 1395 LOC) — Рассылка игровых событий целям квестов (BlockPlaced, ItemAdded, CraftedItem…)
- **QuestJournal** (`QuestJournal.cs:5`, 1144 LOC) — Журнал квестов игрока
- **TraderInfo** (`TraderInfo.cs:5`, 885 LOC) — Торговец (traders.xml): наценки, время работы, стадии
- **QuestClass** (`QuestClass.cs:7`, 722 LOC) — Определение квеста (quests.xml): objectives/rewards/actions/requirements/criteria
- **BaseObjective** (`BaseObjective.cs:5`, 534 LOC) — База цели квеста (Objective*)
- **BaseReward** (`BaseReward.cs:1`, 254 LOC) — База награды квеста (Reward*)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BaseDialogAction | class |  | BaseDialogAction.cs:1 | 52 | методы: SetupAction, PerformAction, Clone |
| BaseDialogAction.ActionTypes | enum |  | BaseDialogAction.cs:3 | 9 | enum (6): AddBuff, AddItem, AddQuest, CompleteQuest, Trader, Voice |
| BaseDialogItem | class |  | BaseDialogItem.cs:1 | 15 |  |
| BaseDialogRequirement | class |  | BaseDialogRequirement.cs:3 | 86 | методы: GetRequirementIDTypes, GetRequiredDescription, SetupRequirement, CheckRequirement, Clone |
| BaseDialogRequirement.RequirementTypes | enum |  | BaseDialogRequirement.cs:5 | 15 | enum (12): Buff, QuestStatus, QuestsAvailable, QuestTier, QuestTierHighest, QuestEditorTag… |
| BaseDialogRequirement.RequirementVisibilityTypes | enum |  | BaseDialogRequirement.cs:21 | 5 | enum (2): AlternateText, Hide |
| BaseObjective | class |  | BaseObjective.cs:5 | 534 | База цели квеста (Objective*) |
| BaseObjective.ObjectiveStates | enum |  | BaseObjective.cs:7 | 8 | enum (5): NotStarted, InProgress, Warning, Complete, Failed |
| BaseObjective.ObjectiveTypes | enum |  | BaseObjective.cs:16 | 20 | enum (17): AnimalKill, Assemble, BlockPickup, BlockPlace, BlockUpgrade, Buff… |
| BaseObjective.ObjectiveValueTypes | enum |  | BaseObjective.cs:37 | 7 | enum (4): Boolean, Number, Time, Distance |
| BaseObjective.UpdateStates | enum |  | BaseObjective.cs:45 | 8 | enum (4): NeedSetup, WaitingForServer, Update, Completed |
| BaseObjectiveModifier | class |  | BaseObjectiveModifier.cs:1 | 40 | методы: HandleAddHooks, HandleRemoveHooks, AddHooks, RemoveHooks, Clone |
| BaseQuestAction | class |  | BaseQuestAction.cs:5 | 119 | методы: SetupAction, PerformAction, HandlePerformAction, HandleVariables, Clone |
| BaseQuestCriteria | class |  | BaseQuestCriteria.cs:3 | 31 | методы: HandleVariables, CheckForQuestGiver, CheckForPlayer |
| BaseQuestCriteria.CriteriaTypes | enum |  | BaseQuestCriteria.cs:6 | 5 | enum (2): QuestGiver, Player |
| BaseQuestData | class |  | BaseQuestData.cs:3 | 68 | методы: AddSharedQuester, RemoveSharedQuester, ContainsEntity, SetModifier, Remove |
| BaseRequirement | class |  | Quests.Requirements/BaseRequirement.cs:3 | 76 | методы: HandleVariables, SetupRequirement, CheckRequirement, Clone |
| BaseRequirement.RequirementTypes | enum |  | Quests.Requirements/BaseRequirement.cs:5 | 7 | enum (4): Buff, Holding, Level, Wearing |
| BaseResponseEntry | class |  | BaseResponseEntry.cs:3 | 19 |  |
| BaseResponseEntry.ResponseTypes | enum |  | BaseResponseEntry.cs:6 | 5 | enum (2): Response, QuestAdd |
| BaseReward | class |  | BaseReward.cs:1 | 254 | База награды квеста (Reward*) |
| BaseReward.ReceiveStages | enum |  | BaseReward.cs:15 | 6 | enum (3): QuestStart, QuestCompletion, AfterCompleteNotification |
| BaseReward.RewardTypes | enum |  | BaseReward.cs:3 | 11 | enum (8): Exp, Item, Level, Quest, Recipe, ShowTip… |
| Dialog | class |  | Dialog.cs:3 | 169 | методы: RestartDialog, SelectResponse, Cleanup, ReloadDialogs |
| DialogActionAddBuff | class | BaseDialogAction | DialogActionAddBuff.cs:3 | 34 | действие диалога `AddBuff` |
| DialogActionAddItem | class | BaseDialogAction | DialogActionAddItem.cs:5 | 47 | действие диалога `AddItem` |
| DialogActionAddQuest | class | BaseDialogAction | DialogActionAddQuest.cs:3 | 34 | действие диалога `AddQuest` |
| DialogActionCompleteQuest | class | BaseDialogAction | DialogActionCompleteQuest.cs:4 | 19 | действие диалога `CompleteQuest` |
| DialogActionTrader | class | BaseDialogAction | DialogActionTrader.cs:3 | 121 | действие диалога `Trader` |
| DialogActionVoice | class | BaseDialogAction | DialogActionVoice.cs:3 | 13 | действие диалога `Voice` |
| DialogPhase | class | BaseDialogItem | DialogPhase.cs:3 | 27 | методы: ToString |
| DialogQuestResponseEntry | class | BaseResponseEntry | DialogQuestResponseEntry.cs:3 | 21 |  |
| DialogRequirementAdmin | class | BaseDialogRequirement | DialogRequirementAdmin.cs:3 | 19 | требование диалога `Admin` |
| DialogRequirementBuff | class | BaseDialogRequirement | DialogRequirementBuff.cs:3 | 19 | требование диалога `Buff` |
| DialogRequirementCanTrade | class | BaseDialogRequirement | DialogRequirementCanTrade.cs:4 | 10 | требование диалога `CanTrade` |
| DialogRequirementCheckCVar | class | BaseDialogRequirement | DialogRequirementCheckCVar.cs:3 | 12 | требование диалога `CheckCVar` |
| DialogRequirementDroneState | class | BaseDialogRequirement | DialogRequirementDroneState.cs:4 | 38 | требование диалога `DroneState` |
| DialogRequirementQuestsAvailable | class | BaseDialogRequirement | DialogRequirementQuestsAvailable.cs:4 | 37 | требование диалога `QuestsAvailable` |
| DialogRequirementQuestStatus | class | BaseDialogRequirement | DialogRequirementQuestStatus.cs:3 | 135 | требование диалога `QuestStatus` |
| DialogRequirementQuestStatus.QuestStatuses | enum |  | DialogRequirementQuestStatus.cs:6 | 10 | enum (6): NotStarted, InProgress, TurnInReady, Completed, CanReceive, CannotReceive |
| DialogRequirementQuestTier | class | BaseDialogRequirement | DialogRequirementQuestTier.cs:3 | 32 | требование диалога `QuestTier` |
| DialogRequirementQuestTierHighest | class | BaseDialogRequirement | DialogRequirementQuestTierHighest.cs:4 | 47 | требование диалога `QuestTierHighest` |
| DialogRequirementSkill | class | BaseDialogRequirement | DialogRequirementSkill.cs:4 | 16 | требование диалога `Skill` |
| DialogResponse | class | BaseStatement | DialogResponse.cs:3 | 38 | методы: GetRequiredDescription |
| DialogResponseEntry | class | BaseResponseEntry | DialogResponseEntry.cs:3 | 9 |  |
| DialogResponseQuest | class | DialogResponse | DialogResponseQuest.cs:3 | 123 |  |
| DialogStatement | class | BaseStatement | DialogStatement.cs:3 | 46 | методы: GetResponses |
| eSetBlockResponse | enum |  | eSetBlockResponse.cs:1 | 6 | enum (3): Success, PowerBlockLimitExceeded, StorageBlockLimitExceeded |
| ISharedChunkObserver | interface | IDisposable | ISharedChunkObserver.cs:3 | 8 | интерфейс: Reference |
| ITrader | interface |  | ITrader.cs:1 | 4 | интерфейс |
| ObjectiveAssemble | class | BaseObjective | ObjectiveAssemble.cs:4 | 71 | цель квеста type="Assemble" |
| ObjectiveBaseFetchContainer | class | BaseObjective | ObjectiveBaseFetchContainer.cs:4 | 165 | цель квеста type="BaseFetchContainer" |
| ObjectiveBlockActivate | class | BaseObjective | ObjectiveBlockActivate.cs:4 | 59 | цель квеста type="BlockActivate" |
| ObjectiveBlockPickup | class | BaseObjective | ObjectiveBlockPickup.cs:5 | 91 | цель квеста type="BlockPickup" |
| ObjectiveBlockPlace | class | BaseObjective | ObjectiveBlockPlace.cs:5 | 92 | цель квеста type="BlockPlace" |
| ObjectiveBlockUpgrade | class | BaseObjective | ObjectiveBlockUpgrade.cs:5 | 103 | цель квеста type="BlockUpgrade" |
| ObjectiveBuff | class | BaseObjective | ObjectiveBuff.cs:4 | 63 | цель квеста type="Buff" |
| ObjectiveClearSleepers | class | BaseObjective | ObjectiveClearSleepers.cs:5 | 201 | цель квеста type="ClearSleepers" |
| ObjectiveClearSleepers.GotoStates | enum |  | ObjectiveClearSleepers.cs:8 | 8 | enum (4): NoPosition, TryRefresh, TryComplete, Completed |
| ObjectiveClosestPOIGoto | class | ObjectiveGoto | ObjectiveClosestPOIGoto.cs:5 | 96 | цель квеста type="ClosestPOIGoto" |
| ObjectiveCraft | class | BaseObjective | ObjectiveCraft.cs:5 | 98 | цель квеста type="Craft" |
| ObjectiveEntityKill | class | BaseObjective | ObjectiveEntityKill.cs:5 | 177 | цель квеста type="EntityKill" |
| ObjectiveExchangeItemFrom | class | BaseObjective | ObjectiveExchangeItemFrom.cs:5 | 74 | цель квеста type="ExchangeItemFrom" |
| ObjectiveFetch | class | BaseObjective | ObjectiveFetch.cs:5 | 169 | цель квеста type="Fetch" |
| ObjectiveFetchAnyContainer | class | ObjectiveBaseFetchContainer | ObjectiveFetchAnyContainer.cs:4 | 136 | цель квеста type="FetchAnyContainer" |
| ObjectiveFetchFromContainer | class | ObjectiveBaseFetchContainer | ObjectiveFetchFromContainer.cs:4 | 297 | цель квеста type="FetchFromContainer" |
| ObjectiveFetchFromContainer.FetchModeTypes | enum |  | ObjectiveFetchFromContainer.cs:7 | 5 | enum (2): Standard, Hidden |
| ObjectiveFetchFromTreasure | class | BaseObjective | ObjectiveFetchFromTreasure.cs:5 | 297 | цель квеста type="FetchFromTreasure" |
| ObjectiveFetchKeep | class | ObjectiveFetch | ObjectiveFetchKeep.cs:3 | 16 | цель квеста type="FetchKeep" |
| ObjectiveGameEvent | class | BaseObjective | ObjectiveGameEvent.cs:4 | 126 | цель квеста type="GameEvent" |
| ObjectiveGameEvent.GameEventStates | enum |  | ObjectiveGameEvent.cs:7 | 7 | enum (3): Start, Waiting, Complete |
| ObjectiveGoto | class | BaseObjective | ObjectiveGoto.cs:5 | 438 | цель квеста type="Goto" |
| ObjectiveInteractWithNPC | class | BaseObjective | ObjectiveInteractWithNPC.cs:5 | 101 | цель квеста type="InteractWithNPC" |
| ObjectiveModifierSupplyBox | class | BaseObjectiveModifier | ObjectiveModifierSupplyBox.cs:3 | 149 | цель квеста type="ModifierSupplyBox" |
| ObjectiveModifierTrackBlocks | class | BaseObjectiveModifier | ObjectiveModifierTrackBlocks.cs:5 | 159 | цель квеста type="ModifierTrackBlocks" |
| ObjectiveModifierTrackBlocks.TrackedBlock | class |  | ObjectiveModifierTrackBlocks.cs:8 | 15 |  |
| ObjectiveOpenWindow | class | BaseObjective | ObjectiveOpenWindow.cs:4 | 62 | цель квеста type="OpenWindow" |
| ObjectivePOIBlockActivate | class | BaseObjective | ObjectivePOIBlockActivate.cs:5 | 233 | цель квеста type="POIBlockActivate" |
| ObjectivePOIBlockUpgrade | class | BaseObjective | ObjectivePOIBlockUpgrade.cs:5 | 163 | цель квеста type="POIBlockUpgrade" |
| ObjectivePOIStayWithin | class | BaseObjective | ObjectivePOIStayWithin.cs:5 | 192 | цель квеста type="POIStayWithin" |
| ObjectiveRallyPoint | class | BaseObjective | ObjectiveRallyPoint.cs:7 | 739 | цель квеста type="RallyPoint" |
| ObjectiveRallyPoint.PositionSetTypes | enum |  | ObjectiveRallyPoint.cs:16 | 7 | enum (3): None, POIPosition, RallyMarkerPosition |
| ObjectiveRallyPoint.RallyStartTypes | enum |  | ObjectiveRallyPoint.cs:10 | 5 | enum (2): Find, Create |
| ObjectiveRallyPointData | class | MonoBehaviour | ObjectiveRallyPointData.cs:5 | 189 | цель квеста type="RallyPointData" |
| ObjectiveRandomGoto | class | BaseObjective | ObjectiveRandomGoto.cs:5 | 373 | цель квеста type="RandomGoto" |
| ObjectiveRandomGoto.GotoStates | enum |  | ObjectiveRandomGoto.cs:8 | 8 | enum (4): NoPosition, WaitingForPoint, TryComplete, Completed |
| ObjectiveRandomGotoNPC | class | ObjectiveRandomGoto | ObjectiveRandomGotoNPC.cs:5 | 79 | цель квеста type="RandomGotoNPC" |
| ObjectiveRandomPOIGoto | class | ObjectiveGoto | ObjectiveRandomPOIGoto.cs:5 | 208 | цель квеста type="RandomPOIGoto" |
| ObjectiveRepair | class | BaseObjective | ObjectiveRepair.cs:5 | 74 | цель квеста type="Repair" |
| ObjectiveReturnToNPC | class | ObjectiveRandomGoto | ObjectiveReturnToNPC.cs:4 | 54 | цель квеста type="ReturnToNPC" |
| ObjectiveScrap | class | BaseObjective | ObjectiveScrap.cs:5 | 74 | цель квеста type="Scrap" |
| ObjectiveSpendSkillPoints | class | BaseObjective | ObjectiveSpendSkillPoints.cs:5 | 73 | цель квеста type="SpendSkillPoints" |
| ObjectiveStatAwarded | class | BaseObjective | ObjectiveStatAwarded.cs:5 | 119 | цель квеста type="StatAwarded" |
| ObjectiveStayWithin | class | BaseObjective | ObjectiveStayWithin.cs:5 | 158 | цель квеста type="StayWithin" |
| ObjectiveTime | class | BaseObjective | ObjectiveTime.cs:5 | 171 | цель квеста type="Time" |
| ObjectiveTime.OverrideTypes | enum |  | ObjectiveTime.cs:8 | 6 | enum (2): None, VoteTime |
| ObjectiveTreasureChest | class | BaseObjective | ObjectiveTreasureChest.cs:6 | 987 | цель квеста type="TreasureChest" |
| ObjectiveTreasureChest.ContainerTypes | enum |  | ObjectiveTreasureChest.cs:9 | 6 | enum (2): TreasureChest, Supplies |
| ObjectiveTreasureChest.TreasureChestStates | enum |  | ObjectiveTreasureChest.cs:16 | 10 | enum (6): NoPosition, WaitingForPoint, TryCreate, ValidateCreation, Created, Completed |
| ObjectiveTwitchVote | class | BaseObjective | ObjectiveTwitchVote.cs:6 | 114 | цель квеста type="TwitchVote" |
| ObjectiveTwitchVote.TwitchVoteStates | enum |  | ObjectiveTwitchVote.cs:9 | 7 | enum (3): Start, Waiting, Complete |
| ObjectiveValueChanged | delegate |  | ObjectiveValueChanged.cs:1 | 1 | delegate: public delegate void ObjectiveValueChanged() |
| ObjectiveWear | class | BaseObjective | ObjectiveWear.cs:4 | 76 | цель квеста type="Wear" |
| POIBoundsHelper | class | MonoBehaviour | POIBoundsHelper.cs:5 | 131 | методы: SetSidesVisible, SetPosition, AddSideEntered, RemoveSideEntered |
| POIBoundsHelper.WallVisibilityStates | enum |  | POIBoundsHelper.cs:7 | 8 | enum (5): None, Showing, Visible, ReadyToHide, Hiding |
| POIBoundsSideHelper | class | MonoBehaviour | POIBoundsSideHelper.cs:3 | 67 | методы: Setup, SetSize |
| POIBoundsSideHelper.SideTypes | enum |  | POIBoundsSideHelper.cs:5 | 7 | enum (4): PositiveX, NegativeX, PositiveZ, NegativeZ |
| POIMarkerToolManager | class |  | POIMarkerToolManager.cs:8 | 277 | методы: CleanUp, RegisterPoiMarker, UnRegisterPoiMarker, SelectionChanged, UpdateAllColors |
| POIWaypoint | class | Waypoint | POIWaypoint.cs:4 | 102 | методы: TrySet, Remove, Remove, ClearAll |
| Quest | class |  | Quest.cs:15 | 2045 | Экземпляр квеста игрока (состояние, цели, позиция) |
| Quest.PositionDataTypes | enum |  | Quest.cs:38 | 13 | enum (10): QuestGiver, Location, POIPosition, POISize, TreasurePoint, FetchContainer… |
| Quest.QuestSource | enum |  | Quest.cs:17 | 10 | enum (7): Debug, ChallengeSystem, QuestSystem, TreasureMap, Trader, PartyShare… |
| Quest.QuestState | enum |  | Quest.cs:28 | 9 | enum (6): NotStarted, InProgress, ReadyForTurnIn, Completed, Failed, Cancelled |
| QuestActionGameEvent | class | BaseQuestAction | QuestActionGameEvent.cs:3 | 28 | методы: SetupAction, PerformAction, Clone, ParseProperties |
| QuestActionSetCVar | class | BaseQuestAction | QuestActionSetCVar.cs:3 | 28 | методы: SetupAction, PerformAction, Clone, ParseProperties |
| QuestActionShowMessageWindow | class | BaseQuestAction | QuestActionShowMessageWindow.cs:3 | 40 | методы: SetupAction, PerformAction, Clone, ParseProperties |
| QuestActionSpawnEnemy | class | BaseQuestAction | QuestActionSpawnEnemy.cs:7 | 98 | методы: SetupAction, PerformAction, HandleSpawnEnemies, SpawnQuestEntity, Clone |
| QuestActionSpawnGSEnemy | class | BaseQuestAction | QuestActionSpawnGSEnemy.cs:6 | 101 | методы: PerformAction, HandleSpawnEnemies, SpawnQuestEntity, Clone, ParseProperties |
| QuestActionTrackChallenge | class | BaseQuestAction | QuestActionTrackChallenge.cs:4 | 37 | методы: SetupAction, PerformAction, Clone, ParseProperties |
| QuestActionTrackQuest | class | BaseQuestAction | QuestActionTrackQuest.cs:3 | 20 | методы: SetupAction, PerformAction, Clone |
| QuestActionTreasureChest | class | BaseQuestAction | QuestActionTreasureChest.cs:4 | 35 | методы: SetupAction, PerformAction, Clone |
| QuestActionUnlockPOI | class | BaseQuestAction | QuestActionUnlockPOI.cs:3 | 19 | методы: SetupAction, PerformAction, Clone |
| QuestClass | class |  | QuestClass.cs:7 | 722 | Определение квеста (quests.xml): objectives/rewards/actions/requirements/criteria |
| QuestClass.CompletionTypes | enum |  | QuestClass.cs:9 | 5 | enum (2): AutoComplete, TurnIn |
| QuestCriteriaLevel | class | BaseQuestCriteria | QuestCriteriaLevel.cs:1 | 12 | методы: CheckForPlayer |
| QuestCriteriaPOIWithinDistance | class | BaseQuestCriteria | QuestCriteriaPOIWithinDistance.cs:1 | 9 | методы: CheckForQuestGiver |
| QuestEntry | class |  | QuestEntry.cs:3 | 56 | методы: CheckRequirement |
| QuestEvent | class |  | QuestEvent.cs:4 | 65 | методы: HandleEvent, ParseProperties, Clone |
| QuestEvent_BiomeEvent | delegate |  | QuestEvent_BiomeEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_BiomeEvent(BiomeDefinition biomeDef) |
| QuestEvent_BlockChangedEvent | delegate |  | QuestEvent_BlockChangedEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_BlockChangedEvent(Block blockOld, Block blockNew, Vector3i |
| QuestEvent_BlockDestroyEvent | delegate |  | QuestEvent_BlockDestroyEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_BlockDestroyEvent(Block block, Vector3i blockPos) |
| QuestEvent_BlockEvent | delegate |  | QuestEvent_BlockEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_BlockEvent(string blockName, Vector3i blockPos) |
| QuestEvent_ChallengeAwardCredit | delegate |  | QuestEvent_ChallengeAwardCredit.cs:1 | 1 | delegate: public delegate void QuestEvent_ChallengeAwardCredit(string challengeStat, int awardCount) |
| QuestEvent_ChallengeCompleteEvent | delegate |  | QuestEvent_ChallengeCompleteEvent.cs:3 | 1 | delegate: public delegate void QuestEvent_ChallengeCompleteEvent(ChallengeClass challenge, bool isRe |
| QuestEvent_ContainerOpened | delegate |  | QuestEvent_ContainerOpened.cs:1 | 1 | delegate: public delegate void QuestEvent_ContainerOpened(Vector3i containerLocation, TEFeatureStora |
| QuestEvent_EntityKillEvent | delegate |  | QuestEvent_EntityKillEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_EntityKillEvent(EntityAlive killedBy, EntityAlive killedEn |
| QuestEvent_Event | delegate |  | QuestEvent_Event.cs:1 | 1 | delegate: public delegate void QuestEvent_Event() |
| QuestEvent_Explosion | delegate |  | QuestEvent_Explosion.cs:3 | 1 | delegate: public delegate void QuestEvent_Explosion(Vector3 pos, int entityID, float blockDamage) |
| QuestEvent_FloatEvent | delegate |  | QuestEvent_FloatEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_FloatEvent(float val) |
| QuestEvent_HarvestStackActionEvent | delegate |  | QuestEvent_HarvestStackActionEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_HarvestStackActionEvent(ItemValue held, ItemStack stack, B |
| QuestEvent_IntegerActionEvent | delegate |  | QuestEvent_IntegerActionEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_IntegerActionEvent(int value) |
| QuestEvent_ItemStackActionEvent | delegate |  | QuestEvent_ItemStackActionEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_ItemStackActionEvent(ItemStack stack) |
| QuestEvent_ItemValueActionEvent | delegate |  | QuestEvent_ItemValueActionEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_ItemValueActionEvent(ItemValue stack) |
| QuestEvent_NPCInteracted | delegate |  | QuestEvent_NPCInteracted.cs:1 | 1 | delegate: public delegate void QuestEvent_NPCInteracted(EntityNPC npc) |
| QuestEvent_NPCKilled | delegate |  | QuestEvent_NPCKilled.cs:1 | 1 | delegate: public delegate void QuestEvent_NPCKilled(string name) |
| QuestEvent_OpenContainer | delegate |  | QuestEvent_OpenContainer.cs:1 | 1 | delegate: public delegate void QuestEvent_OpenContainer(Vector3i containerLocation, TEFeatureStorage |
| QuestEvent_PurchaseEvent | delegate |  | QuestEvent_PurchaseEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_PurchaseEvent(string traderName, int value) |
| QuestEvent_QuestCompleteEvent | delegate |  | QuestEvent_QuestCompleteEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_QuestCompleteEvent(FastTags<TagGroup.Global> questTags, Qu |
| QuestEvent_SkillPointSpent | delegate |  | QuestEvent_SkillPointSpent.cs:1 | 1 | delegate: public delegate void QuestEvent_SkillPointSpent(string skillName) |
| QuestEvent_SleepersCleared | delegate |  | QuestEvent_SleepersCleared.cs:3 | 1 | delegate: public delegate void QuestEvent_SleepersCleared(Vector3 pos) |
| QuestEvent_SleeperVolumePositionChanged | delegate |  | QuestEvent_SleeperVolumePositionChanged.cs:3 | 1 | delegate: public delegate void QuestEvent_SleeperVolumePositionChanged(Vector3 position) |
| QuestEvent_StringEvent | delegate |  | QuestEvent_StringEvent.cs:1 | 1 | delegate: public delegate void QuestEvent_StringEvent(string val) |
| QuestEvent_TwitchEvent | delegate |  | QuestEvent_TwitchEvent.cs:3 | 1 | delegate: public delegate void QuestEvent_TwitchEvent(TwitchObjectiveTypes action, string param) |
| QuestEvent_WindowChanged | delegate |  | QuestEvent_WindowChanged.cs:1 | 1 | delegate: public delegate void QuestEvent_WindowChanged(string windowName) |
| QuestEventManager | class |  | QuestEventManager.cs:9 | 1395 | Рассылка игровых событий целям квестов (BlockPlaced, ItemAdded, CraftedItem…) |
| QuestEventManager.POILockoutReasonTypes | enum |  | QuestEventManager.cs:11 | 8 | enum (5): None, PlayerInside, Bedroll, LandClaim, QuestLock |
| QuestEventManager.PrefabListData | class |  | QuestEventManager.cs:20 | 22 | методы: AddPOI, ShuffleDifficulty |
| QuestGeneratorController | class | MonoBehaviour | QuestGeneratorController.cs:4 | 91 | методы: SetGeneratorState |
| QuestGeneratorController.GeneratorStates | enum |  | QuestGeneratorController.cs:6 | 8 | enum (5): OnNoQuest, Off, RebootState, EnteringOnState, On |
| QuestJournal | class |  | QuestJournal.cs:5 | 1144 | Журнал квестов игрока |
| QuestJournal_QuestEvent | delegate |  | QuestJournal_QuestEvent.cs:1 | 1 | delegate: public delegate void QuestJournal_QuestEvent(Quest q) |
| QuestJournal_QuestSharedEvent | delegate |  | QuestJournal_QuestSharedEvent.cs:1 | 1 | delegate: public delegate void QuestJournal_QuestSharedEvent(SharedQuestEntry entry) |
| QuestList | class |  | QuestList.cs:3 | 41 | методы: NewList |
| QuestLockInstance | class |  | QuestLockInstance.cs:3 | 67 | методы: AddQuester, AddQuesters, RemoveQuester, SetUnlocked, CheckQuestLock |
| QuestPositionData | class |  | QuestPositionData.cs:1 | 36 | методы: Read, Write |
| QuestTierReward | class |  | QuestTierReward.cs:3 | 14 | методы: GiveRewards |
| QuestTraderData | class |  | QuestTraderData.cs:4 | 142 | методы: AddPOI, ClearTier, CheckReset, GetTierPOIs, Read |
| RequirementBuff | class | BaseRequirement | Quests.Requirements/RequirementBuff.cs:5 | 35 | методы: SetupRequirement, CheckRequirement, Clone |
| RequirementHolding | class | BaseRequirement | Quests.Requirements/RequirementHolding.cs:5 | 44 | методы: SetupRequirement, CheckRequirement, Clone |
| RequirementLevel | class | BaseRequirement | Quests.Requirements/RequirementLevel.cs:6 | 32 | методы: SetupRequirement, CheckRequirement, Clone |
| RequirementWearing | class | BaseRequirement | Quests.Requirements/RequirementWearing.cs:5 | 36 | методы: SetupRequirement, CheckRequirement, Clone |
| RestorePowerQuestData | class | BaseQuestData | RestorePowerQuestData.cs:3 | 41 | методы: UpdatePosition |
| Reward | class |  | Reward.cs:3 | 14 | награда квеста `` |
| RewardExp | class | BaseReward | RewardExp.cs:4 | 48 | награда квеста `Exp` |
| RewardItem | class | BaseReward | RewardItem.cs:5 | 162 | награда квеста `Item` |
| RewardLevel | class | BaseReward | RewardLevel.cs:4 | 28 | награда квеста `Level` |
| RewardLootItem | class | BaseReward | RewardLootItem.cs:4 | 185 | награда квеста `LootItem` |
| RewardQuest | class | BaseReward | RewardQuest.cs:4 | 47 | награда квеста `Quest` |
| RewardRecipe | class | BaseReward | RewardRecipe.cs:3 | 31 | награда квеста `Recipe` |
| RewardShowMessageWindow | class | BaseReward | RewardShowMessageWindow.cs:3 | 46 | награда квеста `ShowMessageWindow` |
| RewardSkill | class | BaseReward | RewardSkill.cs:4 | 44 | награда квеста `Skill` |
| RewardSkillPoints | class | BaseReward | RewardSkillPoints.cs:3 | 28 | награда квеста `SkillPoints` |
| RewardTreasureItem | class | BaseReward | RewardTreasureItem.cs:4 | 69 | награда квеста `TreasureItem` |
| SharedChunkObserverCache | class |  | SharedChunkObserverCache.cs:5 | 104 | методы: GetSharedObserverForChunk |
| SharedChunkObserverCache.SharedChunkObserver | class | ISharedChunkObserver, IDisposable | SharedChunkObserverCache.cs:7 | 46 | методы: Reference, Dispose |
| SharedChunkObserverCache.SharedChunkObserver.RemoveObserver | delegate |  | SharedChunkObserverCache.cs:10 | 1 | delegate: public delegate void RemoveObserver(SharedChunkObserver observer) |
| SharedQuestEntry | class |  | SharedQuestEntry.cs:3 | 52 | методы: Clone |
| TrackingHandler | class |  | Quests/TrackingHandler.cs:6 | 80 | методы: Update, AddTrackingEntry, RemoveTrackingEntry |
| TraderArea | class | IDesignatedArea | TraderArea.cs:5 | 282 | методы: GetProtectPadding, IsWithinProtectArea, IsWithinTeleportArea, SetClosed, HandleWarning |
| TraderAreaStates | enum |  | TraderAreaStates.cs:1 | 6 | enum (3): Default, Claimable, NotClaimable |
| TraderData | class |  | TraderData.cs:4 | 267 | методы: Clone, CopyFrom, SetModified, PrimaryInventoryAdd, AddToPrimaryInventory |
| TraderData.Entry | class |  | TraderData.cs:6 | 54 | методы: Clone, IncreaseMarkup, DecreaseMarkup, Read, Write |
| TraderDoorController | class | MonoBehaviour | TraderDoorController.cs:5 | 173 | методы: AddTraderDoorController, GetTraderDoorController, RemoveTraderDoorController, OnWorldUnloaded, CanActivate |
| TraderInfo | class |  | TraderInfo.cs:5 | 885 | Торговец (traders.xml): наценки, время работы, стадии |
| TraderInfo.TierItemGroup | class |  | TraderInfo.cs:79 | 12 |  |
| TraderInfo.TraderDaysPresets | enum |  | TraderInfo.cs:18 | 9 | enum (6): Default, Everyday, EveryOtherDay, EveryThreeDays, EveryFourDays, EveryFiveDays |
| TraderInfo.TraderDisplayInfo | class |  | TraderInfo.cs:92 | 69 | методы: Refresh, GetTimeTitle, GetTimeText |
| TraderInfo.TraderHourPresets | enum |  | TraderInfo.cs:7 | 10 | enum (7): Default, MorningOnly, MidDayOnly, EveningOnly, NightOnly, OnlyClosedOnBM… |
| TraderInfo.TraderItem | class |  | TraderInfo.cs:28 | 4 |  |
| TraderInfo.TraderItemEntry | class |  | TraderInfo.cs:54 | 24 |  |
| TraderInfo.TraderItemGroup | class |  | TraderInfo.cs:33 | 20 |  |
| TraderManager | class |  | TraderManager.cs:4 | 92 | методы: TraderInventoryRequested |
| TraderStageTemplate | class |  | TraderStageTemplate.cs:1 | 21 | методы: IsWithin |
| TraderStageTemplateGroup | class |  | TraderStageTemplateGroup.cs:3 | 18 | методы: IsWithin |
| TreasureQuestData | class | BaseQuestData | TreasureQuestData.cs:4 | 83 | методы: AddSharedQuester, SendBlocksPerReductionUpdate, UpdatePosition |
