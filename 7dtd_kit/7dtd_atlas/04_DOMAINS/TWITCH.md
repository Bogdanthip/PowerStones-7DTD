# Домен TWITCH: Интеграция Twitch

Типов (с вложенными): 173; верхнего уровня: 119; файлов: 119; строк кода ≈ 15914.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **TwitchManager** (`Twitch/TwitchManager.cs:16`, 5012 LOC) — Менеджер интеграции Twitch (5000 строк)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BasePubSubMessage | class |  | Twitch.PubSub/BasePubSubMessage.cs:5 | 17 | методы: ReceiveData |
| BaseTwitchCommand | class |  | Twitch/BaseTwitchCommand.cs:5 | 98 | методы: ClearCommandPermissionOverrides, AddCommandPermissionOverride, GetPermission, CheckAllowed, Execute |
| BaseTwitchCommand.PermissionLevels | enum |  | Twitch/BaseTwitchCommand.cs:7 | 8 | enum (5): Everyone, VIP, Sub, Mod, Broadcaster |
| BaseTwitchEventEntry | class |  | Twitch/BaseTwitchEventEntry.cs:3 | 120 | методы: IsValid, Description, HandleInstant, HandleEvent |
| BaseTwitchEventEntry.EventTypes | enum |  | Twitch/BaseTwitchEventEntry.cs:5 | 11 | enum (8): Bits, Subs, GiftSubs, Raid, Charity, ChannelPoints… |
| BaseTwitchOperationRequirement | class | BaseTwitchRequirement | Twitch/BaseTwitchOperationRequirement.cs:6 | 153 | методы: CanPerform, ParseProperties |
| BaseTwitchOperationRequirement.OperationTypes | enum |  | Twitch/BaseTwitchOperationRequirement.cs:9 | 23 | enum (19): None, Equals, EQ, E, NotEquals, NEQ… |
| BaseTwitchRequirement | class |  | Twitch/BaseTwitchRequirement.cs:5 | 50 | методы: Init, CanPerform, ParseProperties |
| BaseTwitchRequirement.OwnerTypes | enum |  | Twitch/BaseTwitchRequirement.cs:8 | 6 | enum (3): Action, Vote, Event |
| BaseTwitchVoteOperationRequirement | class | BaseTwitchVoteRequirement | Twitch/BaseTwitchVoteOperationRequirement.cs:3 | 90 | методы: CanPerform, ParseProperties |
| BaseTwitchVoteOperationRequirement.OperationTypes | enum |  | Twitch/BaseTwitchVoteOperationRequirement.cs:5 | 23 | enum (19): None, Equals, EQ, E, NotEquals, NEQ… |
| BaseTwitchVoteRequirement | class |  | Twitch/BaseTwitchVoteRequirement.cs:3 | 31 | методы: Init, CanPerform, ParseProperties |
| ConfigContent | class |  | Twitch/ConfigContent.cs:5 | 13 |  |
| CooldownPreset | class |  | Twitch/CooldownPreset.cs:6 | 145 | методы: AddCooldownMaxEntry, SetupCooldownInfo, ParseProperties |
| CooldownPreset.CooldownTypes | enum |  | Twitch/CooldownPreset.cs:8 | 6 | enum (3): Always, Fill, None |
| Entitlement | class |  | Twitch/Entitlement.cs:5 | 9 |  |
| EntitlementListWrapper | class |  | Twitch/EntitlementListWrapper.cs:6 | 5 |  |
| ExtensionAction | class |  | Twitch/ExtensionAction.cs:5 | 9 |  |
| ExtensionActionResponse | class |  | Twitch/ExtensionActionResponse.cs:6 | 7 |  |
| ExtensionBitAction | class | ExtensionAction | Twitch/ExtensionBitAction.cs:5 | 9 |  |
| ExtensionCommandPoller | class |  | Twitch/ExtensionCommandPoller.cs:12 | 206 | методы: Init, Cleanup, Update, HasCommand, GetCommand |
| ExtensionConfigManager | class |  | Twitch/ExtensionConfigManager.cs:12 | 283 | методы: Init, UpdatedConfig, Cleanup, OnPartyChanged, CanUseBitCommands |
| ExtensionConfigManager.CommandModel | class |  | Twitch/ExtensionConfigManager.cs:77 | 22 |  |
| ExtensionConfigManager.ConfigModel | class |  | Twitch/ExtensionConfigManager.cs:14 | 62 |  |
| ExtensionDeleteBitActionsRequestData | class |  | Twitch/ExtensionDeleteBitActionsRequestData.cs:6 | 5 |  |
| ExtensionListener | class |  | Twitch/ExtensionListener.cs:14 | 474 | методы: StopListener, RunListener, OnPartyChanged, HasCommand, GetCommand |
| ExtensionListener.BitCmdVerifyResponse | class |  | Twitch/ExtensionListener.cs:16 | 9 |  |
| ExtensionListener.InBetaResponse | class |  | Twitch/ExtensionListener.cs:26 | 5 |  |
| ExtensionManager | class |  | Twitch/ExtensionManager.cs:8 | 134 | методы: Init, OnPartyChanged, TwitchEnabledChanged, PushUserBalance, PushViewerChatState |
| ExtensionPubSubManager | class |  | Twitch/ExtensionPubSubManager.cs:11 | 163 | методы: SetJWT, Update, PushUserBalance, PushViewerChatState |
| ExtensionStateManager | class |  | Twitch/ExtensionStateManager.cs:9 | 123 | методы: Init, OnPartyChanged, PushUserBalance, PushViewerChatState, CanUseBitCommands |
| FulfillmentPayload | class |  | Twitch/FulfillmentPayload.cs:5 | 6 |  |
| GiftSubEntry | class |  | Twitch/GiftSubEntry.cs:3 | 33 | методы: AddSub, Update |
| OnCommandsChanged | delegate |  | Twitch/OnCommandsChanged.cs:3 | 1 | delegate: public delegate void OnCommandsChanged() |
| OnGameEventVoteAction | delegate |  | Twitch/OnGameEventVoteAction.cs:3 | 1 | delegate: public delegate void OnGameEventVoteAction() |
| OnHistoryAdded | delegate |  | Twitch/OnHistoryAdded.cs:3 | 1 | delegate: public delegate void OnHistoryAdded() |
| OnLeaderboardStatsChanged | delegate |  | Twitch/OnLeaderboardStatsChanged.cs:3 | 1 | delegate: public delegate void OnLeaderboardStatsChanged() |
| OnTwitchConnectionStateChange | delegate |  | Twitch/OnTwitchConnectionStateChange.cs:3 | 1 | delegate: public delegate void OnTwitchConnectionStateChange(TwitchManager.InitStates oldState, Twit |
| PubSubBitRedemptionMessage | class | BasePubSubMessage | Twitch.PubSub/PubSubBitRedemptionMessage.cs:6 | 36 | методы: Deserialize |
| PubSubBitRedemptionMessage.BitRedemptionData | class | EventArgs | Twitch.PubSub/PubSubBitRedemptionMessage.cs:8 | 26 |  |
| PubSubChannelPointMessage | class | BasePubSubMessage | Twitch.PubSub/PubSubChannelPointMessage.cs:6 | 39 | методы: Deserialize |
| PubSubChannelPointMessage.ChannelRedemptionData | class | EventArgs | Twitch.PubSub/PubSubChannelPointMessage.cs:8 | 5 |  |
| PubSubChannelPointMessage.Redemption | class |  | Twitch.PubSub/PubSubChannelPointMessage.cs:14 | 8 |  |
| PubSubChannelPointMessage.Reward | class |  | Twitch.PubSub/PubSubChannelPointMessage.cs:32 | 5 | награда квеста `` |
| PubSubChannelPointMessage.User | class |  | Twitch.PubSub/PubSubChannelPointMessage.cs:23 | 8 |  |
| PubSubGoalMessage | class | BasePubSubMessage | Twitch.PubSub/PubSubGoalMessage.cs:5 | 36 | методы: Deserialize |
| PubSubGoalMessage.Goal | class |  | Twitch.PubSub/PubSubGoalMessage.cs:13 | 14 |  |
| PubSubGoalMessage.GoalData | class |  | Twitch.PubSub/PubSubGoalMessage.cs:7 | 5 |  |
| PubSubHypeTrainMessage | class | BasePubSubMessage | Twitch.PubSub/PubSubHypeTrainMessage.cs:6 | 16 | методы: Deserialize |
| PubSubHypeTrainMessage.HypeTrainData | class | EventArgs | Twitch.PubSub/PubSubHypeTrainMessage.cs:8 | 5 |  |
| PubSubListenMessage | class | BasePubSubMessage | Twitch.PubSub/PubSubListenMessage.cs:3 | 18 |  |
| PubSubListenMessage.PubSubListenData | class |  | Twitch.PubSub/PubSubListenMessage.cs:5 | 8 |  |
| PubSubStatusMessage | class |  | Twitch/PubSubStatusMessage.cs:6 | 17 |  |
| PubSubStatusRequestData | class |  | Twitch/PubSubStatusRequestData.cs:5 | 8 |  |
| PubSubSubscriptionRedemptionMessage | class | BasePubSubMessage | Twitch.PubSub/PubSubSubscriptionRedemptionMessage.cs:5 | 43 | методы: Deserialize |
| SetConfigRequestData | class |  | Twitch/SetConfigRequestData.cs:5 | 13 |  |
| SetDevConfigRequestData | class |  | Twitch/SetDevConfigRequestData.cs:6 | 7 |  |
| TwitchAction | class |  | Twitch/TwitchAction.cs:8 | 877 | Twitch |
| TwitchAction.OnlyUsableTypes | enum |  | Twitch/TwitchAction.cs:36 | 9 | enum (6): Everyone, Broadcaster, Mods, VIPs, Subs, Name |
| TwitchAction.PointTypes | enum |  | Twitch/TwitchAction.cs:46 | 6 | enum (3): PP, SP, Bits |
| TwitchAction.RespawnCountTypes | enum |  | Twitch/TwitchAction.cs:53 | 7 | enum (4): None, Both, BlocksOnly, SpawnsOnly |
| TwitchAction.SpecialRequirements | enum |  | Twitch/TwitchAction.cs:10 | 25 | enum (22): None, HasSpawnedEntities, NoSpawnedEntities, Bloodmoon, NotBloodmoon, NotBloodmoonDay… |
| TwitchActionCooldownAddition | class |  | Twitch/TwitchActionCooldownAddition.cs:3 | 8 | Twitch |
| TwitchActionCooldownModifier | class |  | Twitch/TwitchActionCooldownModifier.cs:3 | 10 | Twitch |
| TwitchActionEntry | class |  | Twitch/TwitchActionEntry.cs:3 | 47 | Twitch |
| TwitchActionGroup | class |  | TwitchActionGroup.cs:4 | 10 | Twitch |
| TwitchActionHistoryEntry | class |  | Twitch/TwitchActionHistoryEntry.cs:3 | 244 | Twitch |
| TwitchActionHistoryEntry.EntryStates | enum |  | Twitch/TwitchActionHistoryEntry.cs:5 | 8 | enum (5): Waiting, Completed, Reimbursed, Despawned, Refunded |
| TwitchActionManager | class |  | Twitch/TwitchActionManager.cs:5 | 97 | Twitch |
| TwitchActionManager.ActionCategory | class |  | Twitch/TwitchActionManager.cs:7 | 12 |  |
| TwitchActionPreset | class |  | Twitch/TwitchActionPreset.cs:5 | 75 | Twitch |
| TwitchAuth_QRCodeGenerated | delegate |  | Twitch/TwitchAuth_QRCodeGenerated.cs:5 | 1 | delegate: public delegate void TwitchAuth_QRCodeGenerated(Texture2D qrCodeTex, string userCode, stri |
| TwitchAuthentication | class |  | Twitch/TwitchAuthentication.cs:18 | 526 | Twitch |
| TwitchAuthentication.AuthenticationValues | class |  | Twitch/TwitchAuthentication.cs:20 | 6 |  |
| TwitchAuthentication.DeviceAuthIntitationData | class |  | Twitch/TwitchAuthentication.cs:36 | 14 |  |
| TwitchAuthentication.PollingIncompleteResponse | class |  | Twitch/TwitchAuthentication.cs:51 | 6 |  |
| TwitchAuthentication.PollingSuccessResponse | class |  | Twitch/TwitchAuthentication.cs:58 | 10 |  |
| TwitchAuthentication.ValidationResponseData | class |  | Twitch/TwitchAuthentication.cs:27 | 8 |  |
| TwitchChannelPointEventEntry | class | BaseTwitchEventEntry | Twitch/TwitchChannelPointEventEntry.cs:10 | 148 | Twitch |
| TwitchChannelPointEventEntry.CreateCustomReward | class |  | Twitch/TwitchChannelPointEventEntry.cs:18 | 23 |  |
| TwitchChannelPointEventEntry.CreateCustomRewardResponse | class |  | Twitch/TwitchChannelPointEventEntry.cs:48 | 7 |  |
| TwitchChannelPointEventEntry.CreateCustomRewardResponses | class |  | Twitch/TwitchChannelPointEventEntry.cs:42 | 5 |  |
| TwitchChannelPointEventEntry.CreateCustomRewards | class |  | Twitch/TwitchChannelPointEventEntry.cs:12 | 5 |  |
| TwitchChannelPointEventEntry.ErrorResponse | class |  | Twitch/TwitchChannelPointEventEntry.cs:56 | 7 |  |
| TwitchCommandAddBitCredit | class | BaseTwitchCommand | Twitch/TwitchCommandAddBitCredit.cs:5 | 33 | Twitch |
| TwitchCommandAddPoints | class | BaseTwitchCommand | Twitch/TwitchCommandAddPoints.cs:5 | 49 | Twitch |
| TwitchCommandAddSpecialPoints | class | BaseTwitchCommand | Twitch/TwitchCommandAddSpecialPoints.cs:5 | 49 | Twitch |
| TwitchCommandCheckCredit | class | BaseTwitchCommand | Twitch/TwitchCommandCheckCredit.cs:5 | 54 | Twitch |
| TwitchCommandCheckPoints | class | BaseTwitchCommand | Twitch/TwitchCommandCheckPoints.cs:5 | 58 | Twitch |
| TwitchCommandCommands | class | BaseTwitchCommand | Twitch/TwitchCommandCommands.cs:5 | 18 | Twitch |
| TwitchCommandDebug | class | BaseTwitchCommand | Twitch/TwitchCommandDebug.cs:6 | 23 | Twitch |
| TwitchCommandDisableCommand | class | BaseTwitchCommand | Twitch/TwitchCommandDisableCommand.cs:5 | 57 | Twitch |
| TwitchCommandEnableCommand | class | BaseTwitchCommand | Twitch/TwitchCommandEnableCommand.cs:5 | 57 | Twitch |
| TwitchCommandGamestage | class | BaseTwitchCommand | Twitch/TwitchCommandGamestage.cs:5 | 20 | Twitch |
| TwitchCommandPauseCommand | class | BaseTwitchCommand | Twitch/TwitchCommandPauseCommand.cs:5 | 24 | Twitch |
| TwitchCommandRedeemBits | class | BaseTwitchCommand | Twitch/TwitchCommandRedeemBits.cs:5 | 53 | Twitch |
| TwitchCommandRedeemCharity | class | BaseTwitchCommand | Twitch/TwitchCommandRedeemCharity.cs:5 | 53 | Twitch |
| TwitchCommandRedeemCreatorGoal | class | BaseTwitchCommand | Twitch/TwitchCommandRedeemCreatorGoal.cs:5 | 25 | Twitch |
| TwitchCommandRedeemGiftSub | class | BaseTwitchCommand | Twitch/TwitchCommandRedeemGiftSub.cs:5 | 77 | Twitch |
| TwitchCommandRedeemHypeTrain | class | BaseTwitchCommand | Twitch/TwitchCommandRedeemHypeTrain.cs:5 | 33 | Twitch |
| TwitchCommandRedeemRaid | class | BaseTwitchCommand | Twitch/TwitchCommandRedeemRaid.cs:5 | 37 | Twitch |
| TwitchCommandRedeemSub | class | BaseTwitchCommand | Twitch/TwitchCommandRedeemSub.cs:5 | 111 | Twitch |
| TwitchCommandRemoveViewer | class | BaseTwitchCommand | Twitch/TwitchCommandRemoveViewer.cs:5 | 25 | Twitch |
| TwitchCommandResetCooldowns | class | BaseTwitchCommand | Twitch/TwitchCommandResetCooldowns.cs:5 | 36 | Twitch |
| TwitchCommandSetBitPot | class | BaseTwitchCommand | Twitch/TwitchCommandSetBitPot.cs:5 | 33 | Twitch |
| TwitchCommandSetCooldown | class | BaseTwitchCommand | Twitch/TwitchCommandSetCooldown.cs:5 | 43 | Twitch |
| TwitchCommandSetPot | class | BaseTwitchCommand | Twitch/TwitchCommandSetPot.cs:5 | 33 | Twitch |
| TwitchCommandTeleportBackpack | class | BaseTwitchCommand | Twitch/TwitchCommandTeleportBackpack.cs:5 | 49 | Twitch |
| TwitchCommandUnpauseCommand | class | BaseTwitchCommand | Twitch/TwitchCommandUnpauseCommand.cs:5 | 24 | Twitch |
| TwitchCommandUseProgression | class | BaseTwitchCommand | Twitch/TwitchCommandUseProgression.cs:5 | 35 | Twitch |
| TwitchCooldownEntry | class |  | Twitch/TwitchCooldownEntry.cs:3 | 10 | Twitch |
| TwitchCreatorGoalEventEntry | class | BaseTwitchEventEntry | Twitch/TwitchCreatorGoalEventEntry.cs:3 | 13 | Twitch |
| TwitchDropAvailabilityManager | class |  | TwitchDropAvailabilityManager.cs:12 | 405 | Twitch |
| TwitchDropAvailabilityManager.DropSource | class |  | TwitchDropAvailabilityManager.cs:72 | 79 | методы: RequestData, GetData, FromUri |
| TwitchDropAvailabilityManager.DropSourceRfs | class | DropSource | TwitchDropAvailabilityManager.cs:152 | 60 |  |
| TwitchDropAvailabilityManager.DropSourceWww | class | DropSource | TwitchDropAvailabilityManager.cs:213 | 41 |  |
| TwitchDropAvailabilityManager.TwitchDropEntry | class | IEquatable<TwitchDropEntry> | TwitchDropAvailabilityManager.cs:14 | 57 | Twitch |
| TwitchEntitlementManager | class | IEntitlementValidator | Twitch/TwitchEntitlementManager.cs:12 | 245 | Twitch |
| TwitchEventActionEntry | class |  | Twitch/TwitchEventActionEntry.cs:3 | 28 | Twitch |
| TwitchEventEntry | class | BaseTwitchEventEntry | Twitch/TwitchEventEntry.cs:3 | 19 | Twitch |
| TwitchEventPreset | class |  | Twitch/TwitchEventPreset.cs:7 | 253 | Twitch |
| TwitchExtensionCommand | class |  | Twitch/TwitchExtensionCommand.cs:5 | 19 | Twitch |
| TwitchHypeTrainEventEntry | class | TwitchEventEntry | Twitch/TwitchHypeTrainEventEntry.cs:3 | 6 | Twitch |
| TwitchIRCClient | class |  | Twitch/TwitchIRCClient.cs:8 | 372 | Twitch |
| TwitchIRCClient.TwitchChatMessage | class |  | Twitch/TwitchIRCClient.cs:10 | 171 | Twitch |
| TwitchIRCClient.TwitchChatMessage.MessageTypes | enum |  | Twitch/TwitchIRCClient.cs:12 | 9 | enum (6): Invalid, Message, Output, Authenticated, Raid, Charity |
| TwitchLeaderboardEntry | class |  | Twitch/TwitchLeaderboardEntry.cs:3 | 15 | Twitch |
| TwitchLeaderboardStats | class |  | Twitch/TwitchLeaderboardStats.cs:7 | 289 | Twitch |
| TwitchLeaderboardStats.StatEntry | class |  | Twitch/TwitchLeaderboardStats.cs:9 | 18 |  |
| TwitchManager | class |  | Twitch/TwitchManager.cs:16 | 5012 | Менеджер интеграции Twitch (5000 строк) |
| TwitchManager.CooldownTypes | enum |  | Twitch/TwitchManager.cs:31 | 14 | enum (11): None, Startup, Time, MaxReached, MaxReachedWaiting, BloodMoonDisabled… |
| TwitchManager.InitStates | enum |  | Twitch/TwitchManager.cs:46 | 14 | enum (11): Setup, None, WaitingForPermission, PermissionDenied, WaitingForOAuth, Authenticating… |
| TwitchManager.IntegrationSettings | enum |  | Twitch/TwitchManager.cs:25 | 5 | enum (2): ExtensionOnly, Both |
| TwitchManager.PimpPotSettings | enum |  | Twitch/TwitchManager.cs:18 | 6 | enum (3): Disabled, EnabledSP, EnabledPP |
| TwitchManager.TwitchPartyMemberInfo | class |  | Twitch/TwitchManager.cs:61 | 10 | Twitch |
| TwitchMessageEntry | class |  | Twitch/TwitchMessageEntry.cs:3 | 12 | Twitch |
| TwitchPubSub | class |  | Twitch.PubSub/TwitchPubSub.cs:15 | 368 | Twitch |
| TwitchPubSub.MessageTypes | enum |  | Twitch.PubSub/TwitchPubSub.cs:17 | 6 | enum (2): Standard, HypeStart |
| TwitchRandomActionGroup | class |  | Twitch/TwitchRandomActionGroup.cs:3 | 6 | Twitch |
| TwitchRecentlyRemovedEntityEntry | class |  | Twitch/TwitchRecentlyRemovedEntityEntry.cs:3 | 24 | Twitch |
| TwitchRequirementHasBuff | class | BaseTwitchRequirement | Twitch/TwitchRequirementHasBuff.cs:5 | 50 | Twitch |
| TwitchRequirementHasProgression | class | BaseTwitchOperationRequirement | Twitch/TwitchRequirementHasProgression.cs:5 | 53 | Twitch |
| TwitchRequirementIsNight | class | BaseTwitchRequirement | Twitch/TwitchRequirementIsNight.cs:5 | 12 | Twitch |
| TwitchRequirementSandboxBool | class | BaseTwitchOperationRequirement | Twitch/TwitchRequirementSandboxBool.cs:7 | 26 | Twitch |
| TwitchRequirementSandboxFloat | class | BaseTwitchOperationRequirement | Twitch/TwitchRequirementSandboxFloat.cs:7 | 36 | Twitch |
| TwitchRequirementSandboxInt | class | BaseTwitchOperationRequirement | Twitch/TwitchRequirementSandboxInt.cs:7 | 36 | Twitch |
| TwitchRespawnEntry | class |  | Twitch/TwitchRespawnEntry.cs:5 | 128 | Twitch |
| TwitchSpawnedBlocksEntry | class |  | Twitch/TwitchSpawnedBlocksEntry.cs:5 | 75 | Twitch |
| TwitchSpawnedEntityEntry | class |  | Twitch/TwitchSpawnedEntityEntry.cs:3 | 14 | Twitch |
| TwitchSubEventEntry | class | TwitchEventEntry | Twitch/TwitchSubEventEntry.cs:3 | 47 | Twitch |
| TwitchSubEventEntry.SubTierTypes | enum |  | Twitch/TwitchSubEventEntry.cs:5 | 8 | enum (5): Any, Prime, Tier1, Tier2, Tier3 |
| TwitchTopic | class |  | Twitch.PubSub/TwitchTopic.cs:3 | 50 | Twitch |
| TwitchUserData | class |  | Twitch/TwitchUserData.cs:5 | 7 | Twitch |
| TwitchUserDataContainer | class |  | Twitch/TwitchUserDataContainer.cs:5 | 5 | Twitch |
| TwitchViewerData | class |  | Twitch/TwitchViewerData.cs:8 | 778 | Twitch |
| TwitchVote | class |  | Twitch/TwitchVote.cs:6 | 329 | Twitch |
| TwitchVote.VoteDisplayTypes | enum |  | Twitch/TwitchVote.cs:8 | 7 | enum (4): Single, GoodBad, Special, HordeBuffed |
| TwitchVoteEntry | class |  | Twitch/TwitchVoteEntry.cs:5 | 26 | Twitch |
| TwitchVoteGroup | class |  | Twitch/TwitchVoteGroup.cs:6 | 41 | Twitch |
| TwitchVoteLockTypes | enum |  | Twitch/TwitchVoteLockTypes.cs:3 | 6 | enum (3): None, VoteLocked, ActionsLocked |
| TwitchVotePreset | class |  | Twitch/TwitchVotePreset.cs:3 | 14 | Twitch |
| TwitchVoteRequirementHasBuff | class | BaseTwitchVoteRequirement | Twitch/TwitchVoteRequirementHasBuff.cs:5 | 46 | Twitch |
| TwitchVoteRequirementHasProgression | class | BaseTwitchVoteOperationRequirement | Twitch/TwitchVoteRequirementHasProgression.cs:3 | 48 | Twitch |
| TwitchVoteRequirementIsNight | class | BaseTwitchVoteRequirement | Twitch/TwitchVoteRequirementIsNight.cs:3 | 11 | Twitch |
| TwitchVoteScheduler | class |  | Twitch/TwitchVoteScheduler.cs:5 | 78 | Twitch |
| TwitchVoteType | class |  | Twitch/TwitchVoteType.cs:5 | 139 | Twitch |
| TwitchVotingManager | class |  | Twitch/TwitchVotingManager.cs:9 | 1023 | Twitch |
| TwitchVotingManager.BossVoteSettings | enum |  | Twitch/TwitchVotingManager.cs:24 | 6 | enum (3): Disabled, Standard, Daily |
| TwitchVotingManager.DailyVoteEntry | class |  | Twitch/TwitchVotingManager.cs:31 | 10 |  |
| TwitchVotingManager.VoteDayTimeRange | class |  | Twitch/TwitchVotingManager.cs:42 | 8 |  |
| TwitchVotingManager.VoteStateTypes | enum |  | Twitch/TwitchVotingManager.cs:11 | 12 | enum (9): Init, WaitingForNextVote, ReadyForVoteStart, RequestedVoteStart, VoteReady, VoteStarted… |
| UpdateMessage | class |  | Twitch/UpdateMessage.cs:5 | 106 |  |
| ViewerEntry | class |  | Twitch/ViewerEntry.cs:5 | 61 | методы: RemovePoints |
