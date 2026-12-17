# Домен PLATFORM_SERVICES: Платформы (Steam/EOS/Xbox/…), сервисы, облако, античит, Webserver

Типов (с вложенными): 573; верхнего уровня: 415; файлов: 413; строк кода ≈ 47927.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AbsPlatform | class | IPlatform | Platform/AbsPlatform.cs:7 | 476 | методы: Init, HasNetworkingEnabled, GetNetworkingServer, GetNetworkingClient, UserAdded |
| AbsUserIdentifierFactory | class |  | Platform/AbsUserIdentifierFactory.cs:3 | 9 | методы: FromId |
| AchievementConstants | class |  | Platform/AchievementConstants.cs:3 | 18 |  |
| AchievementData | class | Serializable | Platform/AchievementData.cs:7 | 528 | методы: GetStatType, GetUpdateType, GetAchievementInfos, GetStat, UpdateAchievement |
| AchievementData.AchievementInfo | struct |  | Platform/AchievementData.cs:28 | 8 |  |
| AchievementData.AchievementStatDecl | struct |  | Platform/AchievementData.cs:16 | 11 |  |
| AchievementData.EnumUpdateType | enum |  | Platform/AchievementData.cs:9 | 6 | enum (3): Sum, Replace, Max |
| AchievementManager | class | IAchievementManager | Platform.Steam/AchievementManager.cs:7 | 322 | методы: Init, ShowAchievementsUi, IsAchievementStatSupported, SetAchievementStat, SetAchievementStat |
| AchievementManager | class | IAchievementManager | Platform.XBL/AchievementManager.cs:8 | 182 | методы: Init, ShowAchievementsUi, IsAchievementStatSupported, SetAchievementStat, SetAchievementStat |
| AchievementManager.AchievementCacheEntry | struct |  | Platform.Steam/AchievementManager.cs:19 | 7 |  |
| AchievementManager.EDebugLevel | enum |  | Platform.XBL/AchievementManager.cs:10 | 7 | enum (3): Off, Normal, Verbose |
| AchievementManager.StatCacheEntry | struct |  | Platform.Steam/AchievementManager.cs:9 | 9 |  |
| AchievementManager.StatCacheEntry | struct |  | Platform.XBL/AchievementManager.cs:18 | 9 |  |
| AchievementUtils | class |  | Platform/AchievementUtils.cs:3 | 11 | методы: IsCreativeModeActive |
| AdminCommands | class | AdminSectionAbs, (_parent, "commands") | AdminCommands.cs:4 | 147 | методы: Clear, Save, AddCommand, RemoveCommand, IsPermissionDefined |
| AdminCommands.CommandPermission | struct |  | AdminCommands.cs:6 | 36 | методы: ToXml, TryParse |
| AdminTools | class |  | AdminTools.cs:11 | 288 | методы: CommandAllowedFor, DestroyFileWatcher, ParseUserIdentifier, Save |
| AdminWhitelist | class | AdminSectionAbs, (_parent, "whitelist") | AdminWhitelist.cs:4 | 208 | методы: Clear, Save, AddUser, RemoveUser, GetUsers |
| AdminWhitelist.WhitelistGroup | struct |  | AdminWhitelist.cs:40 | 34 | методы: ToXml, TryParse |
| AdminWhitelist.WhitelistUser | struct |  | AdminWhitelist.cs:6 | 33 | методы: ToXml, TryParse |
| AntiCheatClientCS | class |  | Platform.EOS/AntiCheatClientCS.cs:8 | 181 | методы: Activate, Deactivate, ConnectToServer, HandleMessageFromServer, DisconnectFromServer |
| AntiCheatClientManager | class | IAntiCheatClient, IAntiCheatEncryption | Platform.EOS/AntiCheatClientManager.cs:8 | 233 | методы: Init, GetUnhandledViolationMessage, ClientAntiCheatEnabled, WaitForRemoteAuth, ConnectToServer |
| AntiCheatClientManager.AntiCheatClientMode | enum |  | Platform.EOS/AntiCheatClientManager.cs:10 | 7 | enum (3): ClientServer, PeerToPeer, Unknown |
| AntiCheatClientP2P | class |  | Platform.EOS/AntiCheatClientP2P.cs:10 | 353 | методы: Activate, Deactivate, ConnectToServer, IsServerAntiCheatProtected, HandleMessageFromPeer |
| AntiCheatCommon | class |  | Platform.EOS/AntiCheatCommon.cs:5 | 38 | методы: Init, IntPtrToClientInfo, ClientInfoToIntPtr |
| AntiCheatEncryptionAgreementAuthorizer | class | AuthorizerAbs | AntiCheatEncryptionAgreementAuthorizer.cs:4 | 60 | методы: ServerStart, Authorize, ServerStop |
| AntiCheatEncryptionAuthClient | class |  | AntiCheatEncryptionAuthClient.cs:5 | 56 | методы: StartKeyExchange, CompleteKeyExchange |
| AntiCheatEncryptionAuthServer | class |  | AntiCheatEncryptionAuthServer.cs:4 | 117 | методы: Start, TryStartKeyExchange, SendSharedKey, CompleteKeyExchange, CancelKeyExchange |
| AntiCheatEncryptionAuthServer.KeyExchangeCompleteDelegate | delegate |  | AntiCheatEncryptionAuthServer.cs:6 | 1 | delegate: public delegate void KeyExchangeCompleteDelegate(ClientInfo clientInfo, IEncryptionModule  |
| AntiCheatEncryptionAuthServer.KeyExchangeFailedDelegate | delegate |  | AntiCheatEncryptionAuthServer.cs:8 | 1 | delegate: public delegate void KeyExchangeFailedDelegate(ClientInfo clientInfo, GameUtils.KickPlayer |
| AntiCheatServer | class | IAntiCheatServer, IAntiCheatEncryption | Platform.EOS/AntiCheatServer.cs:9 | 399 | методы: Init, Update, GetHostUserIdAndToken, StartServer, RegisterUser |
| AntiCheatServerP2P | class | IAntiCheatServer, IAntiCheatEncryption | Platform.EOS/AntiCheatServerP2P.cs:9 | 329 | методы: Init, GetHostUserIdAndToken, Update, StartServer, RegisterUser |
| Api | class | IPlatformApi | Platform.Steam/Api.cs:7 | 125 | методы: Init, InitClientApis, InitServerApis, ServerApiLoaded, Update |
| Api | class | XblPlatformApi | Platform.XBL/Api.cs:3 | 21 | методы: Init, InitServerApis, ServerApiLoaded |
| Api | class | XblPlatformApi | Platform.GameCore/Api.cs:5 | 21 | методы: Init, InitServerApis, ServerApiLoaded |
| Api | class | IPlatformApi | Platform.EOS/Api.cs:12 | 349 | методы: Init, InitClientApis, InitServerApis, ServerApiLoaded, Update |
| Api | class | IPlatformApi | Platform.Kraken/Api.cs:8 | 65 | методы: Init, InitClientApis, InitServerApis, ServerApiLoaded, Update |
| Api | class | IPlatformApi | Platform.Local/Api.cs:5 | 50 | методы: Init, InitClientApis, InitServerApis, ServerApiLoaded, Update |
| Api.EDebugLevel | enum |  | Platform.EOS/Api.cs:14 | 6 | enum (3): Off, Normal, Verbose |
| ApplicationState | enum |  | Platform/ApplicationState.cs:3 | 7 | enum (4): Foreground, ConstrainedBackground, UnconstrainedBackground, Suspended |
| ApplicationStateController | class | IApplicationStateController | Platform.XBL/ApplicationStateController.cs:3 | 22 | методы: Init, Destroy, Update |
| AuthClient | class | IAuthenticationClient | Platform.EOS/AuthClient.cs:6 | 147 | методы: Init, GetAuthTicket, AuthenticateServer, Destroy |
| AuthenticationClient | class | IAuthenticationClient | Platform.Steam/AuthenticationClient.cs:6 | 58 | методы: Init, GetAuthTicket, AuthenticateServer, Destroy |
| AuthenticationServer | class | IAuthenticationServer | Platform.Steam/AuthenticationServer.cs:5 | 159 | методы: Init, AuthenticateUser, RemoveUser, StartServer, StartServerSteamGroups |
| AuthenticationSuccessfulCallbackDelegate | delegate |  | Platform/AuthenticationSuccessfulCallbackDelegate.cs:3 | 1 | delegate: public delegate void AuthenticationSuccessfulCallbackDelegate(ClientInfo _cInfo) |
| AuthFinalizer | class | AuthorizerAbs | AuthFinalizer.cs:3 | 27 | методы: Authorize, ReplyReceived |
| AuthoredText | class |  | AuthoredText.cs:3 | 71 | методы: Update, FromStream, ToStream, Clone |
| AuthorizationManager | class | IAuthorizationResponses | AuthorizationManager.cs:5 | 225 | методы: Init, Cleanup, ServerStart, ServerStop, Authorize |
| AuthorizationManager.AuthorizerComparer | class | IComparer<IAuthorizer> | AuthorizationManager.cs:7 | 8 | методы: Compare |
| AuthorizerAbs | class | IAuthorizer | AuthorizerAbs.cs:3 | 43 | методы: Init, Cleanup, ServerStart, ServerStop, Authorize |
| AuthServer | class | IAuthenticationServer | Platform.EOS/AuthServer.cs:8 | 178 | методы: Init, AuthenticateUser, RemoveUser, StartServer, StartServerSteamGroups |
| BansAndWhitelistAuthorizer | class | AuthorizerAbs | BansAndWhitelistAuthorizer.cs:3 | 29 | методы: Authorize |
| BaseEventData | class | IAnalyticsEventData | Services.Analytics.Events/BaseEventData.cs:10 | 50 |  |
| BaseEventData | class | IGameLogEventData | Services.Analytics.GameLog/BaseEventData.cs:7 | 28 | методы: SetSessionID |
| BlobCache | class |  | Platform.XBL.Save/BlobCache.cs:13 | 310 | методы: LogTrace, Contains, TryGet, Set, Invalidate |
| BlobCache.FileScope | struct | IDisposable | Platform.XBL.Save/BlobCache.cs:15 | 27 | методы: Dispose |
| BlobRef | class | IEquatable<BlobRef>, IMigratable | Platform.XBL.Save.MasterFileTable.V05/BlobRef.cs:8 | 199 | методы: Write, Read, ToString, GetHashAlgorithm, CalculateHash |
| BlobRef | class | IEquatable<BlobRef> | Platform.XBL.Save.MasterFileTable.V04/BlobRef.cs:7 | 159 | методы: Write, Read, ToString, GetHashAlgorithm, Equals |
| BlobRef | class | IEquatable<BlobRef>, IMigratable | Platform.XBL.Save.MasterFileTable.Latest/BlobRef.cs:8 | 199 | методы: Write, Read, ToString, GetHashAlgorithm, CalculateHash |
| BlockedPlayerList | class | IRemotePlayerStorageObject | Platform/BlockedPlayerList.cs:8 | 430 | методы: Update, UpdatePlayersSeenInWorld, EntryCount, GetEntriesOrdered, GetPlayerStateInfo |
| BlockedPlayerList.ListEntry | class |  | Platform/BlockedPlayerList.cs:10 | 72 | методы: Read, Write, SetResolvedOnce, SetBlockState |
| CallbackMetric | class | IMetric | CallbackMetric.cs:3 | 18 | методы: AppendLastValue, Cleanup |
| CallbackMetric.GetLastValue | delegate |  | CallbackMetric.cs:5 | 1 | delegate: public delegate string GetLastValue() |
| CameraToggleEventData | class | BaseEventData | Services.Analytics.Events/CameraToggleEventData.cs:7 | 51 |  |
| CensoredTextRequest | struct |  | Platform/CensoredTextRequest.cs:5 | 18 |  |
| CensoredTextResult | struct |  | Platform/CensoredTextResult.cs:3 | 18 |  |
| ChallengeClaimedEventData | class | BaseEventData | Services.Analytics.Events/ChallengeClaimedEventData.cs:7 | 66 |  |
| ChallengeCompletedEventData | class | BaseEventData | Services.Analytics.Events/ChallengeCompletedEventData.cs:7 | 61 |  |
| ClientAuthenticateServerContext | class |  | Platform/ClientAuthenticateServerContext.cs:3 | 42 | методы: Success, DisconnectNoCrossplay, DisconnectNoCrossplay |
| ClientAuthenticateServerDisconnectDelegate | delegate |  | Platform/ClientAuthenticateServerDisconnectDelegate.cs:3 | 1 | delegate: public delegate void ClientAuthenticateServerDisconnectDelegate(string _reason) |
| ClientAuthenticateServerSuccessDelegate | delegate |  | Platform/ClientAuthenticateServerSuccessDelegate.cs:3 | 1 | delegate: public delegate void ClientAuthenticateServerSuccessDelegate() |
| ClientLobbyManager | class |  | Platform/ClientLobbyManager.cs:5 | 128 | методы: TryGetLobbyId, RegisterLobbyClient |
| ClientLobbyManager.Lobby | class |  | Platform/ClientLobbyManager.cs:7 | 43 | методы: AddClient, RemoveClient |
| Constants | class |  | Platform.Steam/Constants.cs:3 | 6 |  |
| ConstantValueMetric | class | IMetric | ConstantValueMetric.cs:3 | 16 | методы: AppendLastValue, Cleanup |
| ContainerData | class | IDisposable, IMigratable | Platform.XBL.Save.MasterFileTable.V05/ContainerData.cs:6 | 69 | методы: Write, Read, Dispose |
| ContainerData | class | IDisposable, IMigratable | Platform.XBL.Save.MasterFileTable.V02/ContainerData.cs:5 | 32 | методы: Write, Read, Dispose |
| ContainerData | class | IDisposable, IMigratable | Platform.XBL.Save.MasterFileTable.V04/ContainerData.cs:5 | 37 | методы: Write, Read, Dispose |
| ContainerData | class | IDisposable, IMigratable | Platform.XBL.Save.MasterFileTable.V01/ContainerData.cs:5 | 32 | методы: Write, Read, Dispose |
| ContainerData | class | IDisposable, IMigratable | Platform.XBL.Save.MasterFileTable.Latest/ContainerData.cs:6 | 69 | методы: Write, Read, Dispose |
| ContainerData | class | IDisposable, IMigratable | Platform.XBL.Save.MasterFileTable.V03/ContainerData.cs:5 | 37 | методы: Write, Read, Dispose |
| CosmeticUsageEventData | class | BaseEventData | Services.Analytics.Events/CosmeticUsageEventData.cs:7 | 46 |  |
| CrossplatformAuthorizer | class | AuthorizerAbs | CrossplatformAuthorizer.cs:5 | 86 | методы: ServerStart, ServerStop, Authorize, Disconnect |
| CrossplayAuthorizer | class | AuthorizerAbs | CrossplayAuthorizer.cs:4 | 24 | методы: Authorize |
| DeviceCapabilities | class |  | Platform/DeviceCapabilities.cs:3 | 11 | методы: CanUserAccessFilesystem |
| DeviceFlag | enum |  | Platform/DeviceFlag.cs:5 | 11 | enum (7): None, StandaloneWindows, StandaloneLinux, StandaloneOSX, XBoxSeriesS, XBoxSeriesX… |
| DeviceFlags | class |  | Platform/DeviceFlags.cs:5 | 22 | методы: IsCurrent |
| DeviceGamePrefs | class |  | Platform/DeviceGamePrefs.cs:5 | 69 | методы: Apply, ConfigFilename |
| DeviceName | class |  | Platform/DeviceName.cs:3 | 36 | методы: GetDeviceName |
| DiscordInviteListener | class | IJoinSessionGameInviteListener | DiscordInviteListener.cs:5 | 40 | методы: Init, SetPendingInvite, TakePendingInvite, ConnectToInvite, GetListenerIdentifier |
| DiscordManager | class |  | DiscordManager.cs:16 | 4579 | методы: Init, GetLobby, JoinLobbyVoice, LeaveLobbyVoice, ReceivedLobbySecret |
| DiscordManager.ActivityInviteReceivedCallback | delegate |  | DiscordManager.cs:1087 | 1 | delegate: public delegate void ActivityInviteReceivedCallback(DiscordUser _user, bool _cleared, Acti |
| DiscordManager.ActivityJoiningCallback | delegate |  | DiscordManager.cs:1089 | 1 | delegate: public delegate void ActivityJoiningCallback() |
| DiscordManager.AudioDeviceConfig | class |  | DiscordManager.cs:1103 | 132 | методы: UpdateAudioDeviceList, ApplyDevicesFound |
| DiscordManager.AudioDevicesChangedCallback | delegate |  | DiscordManager.cs:1093 | 1 | delegate: public delegate void AudioDevicesChangedCallback(AudioDeviceConfig _inOutConfig) |
| DiscordManager.AuthAndLoginManager | class |  | DiscordManager.cs:18 | 642 | методы: RegisterGameEventHandlers, RegisterDiscordCallbacks, LoginWithPlatformDefaultAccountType, AutoLogin, AbortAuth |
| DiscordManager.CallChangedCallback | delegate |  | DiscordManager.cs:1073 | 1 | delegate: public delegate void CallChangedCallback(CallInfo _newCall) |
| DiscordManager.CallInfo | class |  | DiscordManager.cs:661 | 348 | методы: LoadSounds, Join, Leave, SetPushToTalkMode, SetPushToTalkActive |
| DiscordManager.CallInfo.MemberState | struct |  | DiscordManager.cs:663 | 8 |  |
| DiscordManager.CallMembersChangedCallback | delegate |  | DiscordManager.cs:1077 | 1 | delegate: public delegate void CallMembersChangedCallback(CallInfo _call) |
| DiscordManager.CallStatusChangedCallback | delegate |  | DiscordManager.cs:1075 | 1 | delegate: public delegate void CallStatusChangedCallback(CallInfo _call, Call.Status _callStatus) |
| DiscordManager.DiscordAudioDevice | class | IPartyVoice.VoiceAudioDevice | DiscordManager.cs:1236 | 26 | методы: ToString |
| DiscordManager.DiscordSettings | class |  | DiscordManager.cs:1263 | 366 | методы: Load, Save |
| DiscordManager.DiscordSettings.LegacySettings | class |  | DiscordManager.cs:1265 | 115 |  |
| DiscordManager.DiscordUser | class | IDisposable, IEquatable<DiscordUser> | DiscordManager.cs:1630 | 703 | методы: TryUpdateDiscordHandle, RequestAvatar, UpdatePlayerName, UpdateRelationship, SendFriendRequest |
| DiscordManager.DiscordUserMappingManager | class |  | DiscordManager.cs:2334 | 71 | методы: UpdateMapping, TryGetDiscordId, TryGetEntityId, SendMappingsToClient, Clear |
| DiscordManager.DiscordUserSettingsManager | class |  | DiscordManager.cs:2406 | 80 | методы: GetUserVolume, SetUserVolume, Load, Save |
| DiscordManager.EAutoJoinVoiceMode | enum |  | DiscordManager.cs:1058 | 6 | enum (3): None, Global, Party |
| DiscordManager.EDiscordAccountType | enum |  | DiscordManager.cs:1025 | 6 | enum (3): None, Regular, Provisional |
| DiscordManager.EDiscordStatus | enum |  | DiscordManager.cs:1010 | 8 | enum (5): NotInitialized, Disconnected, Ready, Connecting, Disconnecting |
| DiscordManager.EFullAccountLoginResult | enum |  | DiscordManager.cs:1032 | 14 | enum (11): None, Success, RequestingAuth, AuthAccepted, AuthCancelled, AuthFailed… |
| DiscordManager.ELobbyType | enum | byte | DiscordManager.cs:1019 | 5 | enum (2): Global, Party |
| DiscordManager.EProvisionalAccountLoginResult | enum |  | DiscordManager.cs:1047 | 10 | enum (7): None, Success, NotSupported, PlatformIdLinkedToDiscordAccount, TokenExchangeFailed, ConnectionFailed… |
| DiscordManager.FriendsListChangedCallback | delegate |  | DiscordManager.cs:1083 | 1 | delegate: public delegate void FriendsListChangedCallback() |
| DiscordManager.FriendsServerList | class | IServerListInterface | DiscordManager.cs:2487 | 111 | методы: Init, RegisterGameServerFoundCallback, StartSearch, StopSearch, Disconnect |
| DiscordManager.LobbyInfo | class |  | DiscordManager.cs:2599 | 159 | методы: Join, Leave, UpdateMembers, HasMember |
| DiscordManager.LobbyMemberActionType | enum |  | DiscordManager.cs:1095 | 7 | enum (3): Add, Remove, Update |
| DiscordManager.LobbyMembersChangedCallback | delegate |  | DiscordManager.cs:1071 | 1 | delegate: public delegate void LobbyMembersChangedCallback(LobbyInfo _lobby) |
| DiscordManager.LobbyStateChangedCallback | delegate |  | DiscordManager.cs:1069 | 1 | delegate: public delegate void LobbyStateChangedCallback(LobbyInfo _lobby, bool _isReady, bool _isJo |
| DiscordManager.LocalUserChangedCallback | delegate |  | DiscordManager.cs:1067 | 1 | delegate: public delegate void LocalUserChangedCallback(bool _loggedIn) |
| DiscordManager.PendingActionsUpdateCallback | delegate |  | DiscordManager.cs:1091 | 1 | delegate: public delegate void PendingActionsUpdateCallback(int _pendingActionsCount) |
| DiscordManager.PresenceManager | class |  | DiscordManager.cs:2759 | 481 | методы: RegisterDiscordCallbacks, SetRichPresenceState |
| DiscordManager.PresenceManager.ActivitySecret | class |  | DiscordManager.cs:2761 | 31 |  |
| DiscordManager.RelationshipChangedCallback | delegate |  | DiscordManager.cs:1085 | 1 | delegate: public delegate void RelationshipChangedCallback(DiscordUser _user) |
| DiscordManager.SelfMuteStateChangedCallback | delegate |  | DiscordManager.cs:1081 | 1 | delegate: public delegate void SelfMuteStateChangedCallback(bool _selfMute, bool _selfDeaf) |
| DiscordManager.UserAuthorizationResultCallback | delegate |  | DiscordManager.cs:1065 | 1 | delegate: public delegate void UserAuthorizationResultCallback(bool _isDone, EFullAccountLoginResult |
| DiscordManager.VoiceStateChangedCallback | delegate |  | DiscordManager.cs:1079 | 1 | delegate: public delegate void VoiceStateChangedCallback(bool _self, ulong _userId) |
| DLCEnvironmentFlags | enum |  | Platform/DLCEnvironmentFlags.cs:5 | 8 | enum (4): None, Dev, Cert, Retail |
| DlcOwnershipEventData | class | BaseEventData | Services.Analytics.Events/DlcOwnershipEventData.cs:8 | 25 |  |
| DlcOwnershipEventData.EntitlementData | struct |  | Services.Analytics.Events/DlcOwnershipEventData.cs:11 | 9 |  |
| DLCTitleStorageManager | class |  | Platform/DLCTitleStorageManager.cs:10 | 217 | методы: IsDLCPurchasable, FetchFromSource |
| DLCTitleStorageManager.CatalogEntry | struct |  | Platform/DLCTitleStorageManager.cs:12 | 6 |  |
| DownloadableContentValidator | class | IEntitlementValidator | Platform.Steam/DownloadableContentValidator.cs:9 | 225 | методы: Init, IsAvailableOnPlatform, IsEntitlementPurchasable, GetEntitlementSetId, GetAcquiredDate |
| DownloadableContentValidator | class | IEntitlementValidator | Platform.XBL/DownloadableContentValidator.cs:8 | 288 | методы: Init, IsAvailableOnPlatform, IsEntitlementPurchasable, GetEntitlementSetId, GetAcquiredDate |
| DownloadableContentValidator | class | IEntitlementValidator | Platform.Local/DownloadableContentValidator.cs:5 | 41 | методы: Init, IsAvailableOnPlatform, HasEntitlement, IsEntitlementPurchasable, GetEntitlementSetId |
| DuplicateServerSessionEventData | class | BaseEventData | Services.Analytics.GameLog/DuplicateServerSessionEventData.cs:5 | 36 |  |
| DuplicateUserIdAuthorizer | class | AuthorizerAbs | DuplicateUserIdAuthorizer.cs:4 | 33 | методы: Authorize |
| EacAuthorizer | class | AuthorizerAbs | EacAuthorizer.cs:4 | 47 | методы: ServerStart, ServerStop, Authorize, Disconnect |
| EApiStatus | enum |  | Platform/EApiStatus.cs:3 | 7 | enum (4): Ok, PermanentError, TemporaryError, Uninitialized |
| EApiStatusReason | enum |  | Platform/EApiStatusReason.cs:3 | 15 | enum (12): ApiNotLoadable, SteamNotRunning, NoLicense, NoFriendsName, NotLoggedOn, Other… |
| EAuthorizerSyncResult | enum |  | EAuthorizerSyncResult.cs:1 | 7 | enum (4): WaitAsync, SyncAllow, SyncDeny, SyncFinalAllow |
| EBeginUserAuthenticationResult | enum |  | Platform/EBeginUserAuthenticationResult.cs:3 | 9 | enum (6): Ok, InvalidTicket, DuplicateRequest, InvalidVersion, GameMismatch, ExpiredTicket |
| EBlockType | enum |  | Platform/EBlockType.cs:3 | 6 | enum (3): TextChat, VoiceChat, Play |
| EDeviceType | enum |  | Platform/EDeviceType.cs:3 | 6 | enum (3): Unknown, PC, Console |
| EMatchmakingGroup | enum |  | Platform/EMatchmakingGroup.cs:3 | 6 | enum (3): Dev, CertQA, Retail |
| EntitlementAddressablesMaps | class |  | EntitlementAddressablesMaps.cs:3 | 144 |  |
| EntitlementManager | class |  | EntitlementManager.cs:6 | 262 | методы: HasEntitlement, HasEntitlement, IsAvailableOnPlatform, IsAvailableOnPlatform, GetSetForAsset |
| EntitlementSetEnum | enum |  | EntitlementSetEnum.cs:1 | 46 | enum (43): None, MarauderCosmetic, HoarderCosmetic, DesertCosmetic, PirateCosmetic, HellreaverCosmetic… |
| EnumAchievementDataStat | enum |  | Platform/EnumAchievementDataStat.cs:3 | 23 | enum (20): StoneAxeCrafted, BedrollPlaced, BleedOutStopped, WoodFrameCrafted, LandClaimPlaced, ItemsCrafted… |
| EnumAchievementDataStatExtensions | class |  | Platform/EnumAchievementDataStatExtensions.cs:3 | 7 | методы: IsSupported |
| EnumAchievementManagerAchievement | enum |  | Platform/EnumAchievementManagerAchievement.cs:3 | 52 | enum (49): StoneAxe, Bedroll, BleedOut, WoodFrame, LandClaim, Items50… |
| EnumAchievementManagerAchievementExtensions | class |  | Platform/EnumAchievementManagerAchievementExtensions.cs:3 | 7 | методы: IsSupported |
| EnumReportCategory | enum |  | EnumReportCategory.cs:1 | 6 | enum (3): None, Cheating, VerbalAbuse |
| EnumServerVisibility | enum |  | EnumServerVisibility.cs:1 | 6 | enum (3): Private, FriendsOnly, Public |
| EnumStatEvent | enum |  | Platform/EnumStatEvent.cs:3 | 14 | enum (11): PlayerSessionStart, PlayerSessionPause, PlayerSessionResume, PlayerSessionEnd, MultiplayerRoundStart, MultiplayerRoundEnd… |
| EnumStatType | enum |  | Platform/EnumStatType.cs:3 | 6 | enum (3): Invalid, Int, Float |
| EosBindingsUnityEditor | class |  | Platform.EOS/EosBindingsUnityEditor.cs:3 | 10 | методы: Init, Shutdown |
| EosCreds | class |  | Platform.EOS/EosCreds.cs:3 | 45 |  |
| EosHelpers | class |  | Platform.EOS/EosHelpers.cs:10 | 158 | методы: TestEosConnection, AssertMainThread, GetDeviceTypeFromPlatform, RequiresAntiCheat |
| EosHelpers.EosConnectionTestInfo | class |  | Platform.EOS/EosHelpers.cs:12 | 7 |  |
| EOSSanction | struct |  | Platform.EOS/EOSSanction.cs:6 | 14 |  |
| EosUserIdMapper | class | IUserIdentifierMappingService | Platform.EOS/EosUserIdMapper.cs:9 | 491 | методы: CanQuery, QueryMappedAccountDetails, QueryMappedAccountsDetails, CanReverseQuery, ReverseQueryMappedAccountDetails |
| EPartyVoiceStatus | enum |  | Platform/EPartyVoiceStatus.cs:3 | 6 | enum (3): Ok, PermanentError, Uninitialized |
| EPlatformIdentifier | enum | byte | Platform/EPlatformIdentifier.cs:3 | 13 | enum (10): None, Local, EOS, Steam, XBL, PSN… |
| EPlatformIdentifierExtensions | class |  | Platform/EPlatformIdentifierExtensions.cs:5 | 101 | методы: IsNative, IsCross, IsBackend, IsServer, IsServerValid |
| EPlatformLoadSaveGameState | enum |  | Platform/EPlatformLoadSaveGameState.cs:3 | 11 | enum (8): Init, NewGameOpen, NewGameSelect, NewGamePlay, ContinueGameOpen, ContinueGameSelect… |
| EPlayGroup | enum |  | Platform/EPlayGroup.cs:3 | 7 | enum (4): Unknown, Standalone, XBS, PS5 |
| EPlayGroupExtensions | class |  | Platform/EPlayGroupExtensions.cs:6 | 77 | методы: IsCurrent, ToPlayGroup, ToPlayGroup, GetCurrentlyAllowedPlatformIds |
| EquipmentUsageEventData | class | BaseEventData | Services.Analytics.Events/EquipmentUsageEventData.cs:8 | 77 |  |
| EquipmentUsageEventData.ModificationData | struct |  | Services.Analytics.Events/EquipmentUsageEventData.cs:11 | 8 |  |
| ESaveGameProviderStatus | enum |  | Platform/ESaveGameProviderStatus.cs:3 | 7 | enum (4): Uninitialized, Ok, PermanentError, TemporaryError |
| ESaveGameProviderStatusExtensions | class |  | Platform/ESaveGameProviderStatusExtensions.cs:5 | 17 | методы: IsTerminal |
| EServerRelationType | enum |  | EServerRelationType.cs:1 | 9 | enum (6): Internet, LAN, Friends, Favorites, History, Spectator |
| EUserAccountState | enum |  | Platform/EUserAccountState.cs:3 | 6 | enum (3): ReturningUser, NewUser, Unknown |
| EUserAuthenticationResult | enum |  | Platform/EUserAuthenticationResult.cs:3 | 14 | enum (11): Ok, UserNotConnectedToPlatform, NoLicenseOrExpired, PlatformBanned, LoggedInElseWhere, PlatformBanCheckTimedOut… |
| EUserBlockState | enum |  | Platform/EUserBlockState.cs:3 | 6 | enum (3): NotBlocked, InGame, ByPlatform |
| EUserBlockStateExtensions | class |  | Platform/EUserBlockStateExtensions.cs:5 | 16 | методы: IsBlocked |
| EUserPerms | enum |  | Platform/EUserPerms.cs:5 | 9 | enum (5): Multiplayer, Communication, Crossplay, HostMultiplayer, All |
| EUserPermsExtensions | class |  | Platform/EUserPermsExtensions.cs:5 | 26 | методы: HasMultiplayer, HasCommunication, HasCrossplay, HasHostMultiplayer |
| EUserStatus | enum |  | Platform/EUserStatus.cs:3 | 8 | enum (5): LoggedIn, OfflineMode, TemporaryError, PermanentError, NotAttempted |
| EventTypes | class |  | Services.Analytics/EventTypes.cs:5 | 27 |  |
| Factory | class | AbsPlatform | Platform.Steam/Factory.cs:8 | 71 | методы: CreateInstances |
| Factory | class | AbsPlatform | Platform.XBL/Factory.cs:11 | 45 | методы: CreateInstances |
| Factory | class | IPlatform | Platform.MultiPlatform/Factory.cs:7 | 219 | методы: Init, HasNetworkingEnabled, GetNetworkingServer, GetNetworkingClient, UserAdded |
| Factory | class | AbsPlatform | Platform.LAN/Factory.cs:6 | 13 | методы: CreateInstances |
| Factory | class | AbsPlatform | Platform.EOS/Factory.cs:7 | 87 | методы: CreateInstances, HasNetworkingEnabled, Destroy |
| Factory | class | AbsPlatform | Platform.Kraken/Factory.cs:5 | 13 | методы: CreateInstances |
| Factory | class | AbsPlatform | Platform.Local/Factory.cs:8 | 28 | методы: CreateInstances |
| FactoryStubPSN | class | AbsPlatform | Platform.Stubs/FactoryStubPSN.cs:6 | 17 | методы: CreateInstances |
| FavoriteServers | class | IServerListInterface | Platform.Shared/FavoriteServers.cs:8 | 118 | методы: Init, RegisterGameServerFoundCallback, StartSearch, StopSearch, Disconnect |
| FriendsAuthorizer | class | AuthorizerAbs | FriendsAuthorizer.cs:4 | 35 | методы: Authorize |
| FriendsListXbl | class |  | Platform.XBL/FriendsListXbl.cs:6 | 58 | методы: IsFriend |
| GameCoreSaveHelpers | class |  | Platform.XBL.Save/GameCoreSaveHelpers.cs:5 | 13 | методы: TraceLogHR, NonTraceLogHR |
| GameServerDetailsCallback | delegate |  | Platform.Steam/GameServerDetailsCallback.cs:3 | 1 | delegate: public delegate void GameServerDetailsCallback(GameServerInfo _info, bool _success) |
| GameServerFoundCallback | delegate |  | Platform/GameServerFoundCallback.cs:3 | 1 | delegate: public delegate void GameServerFoundCallback(IPlatform _sourcePlatform, GameServerInfo _in |
| HardwareInfoEventData | class | BaseEventData | Services.Analytics.Events/HardwareInfoEventData.cs:8 | 73 |  |
| HardwareInfoEventData | class | BaseEventData | Services.Analytics.GameLog/HardwareInfoEventData.cs:8 | 81 |  |
| HeartbeatEventData | class | BaseEventData | Services.Analytics.Events/HeartbeatEventData.cs:7 | 46 |  |
| HeartbeatEventData.ContextDataType | struct |  | Services.Analytics.Events/HeartbeatEventData.cs:10 | 15 |  |
| Helper | class |  | Services.Analytics/Helper.cs:15 | 197 | методы: IsBuffEventValidOrNew, SetUseDateTimeForBuff, GetServerId, GetSaveId, GetServerPlayerCount |
| Helper.GenderType | enum |  | Services.Analytics/Helper.cs:17 | 5 | enum (2): Male, Female |
| HostMpAllowedAuthorizer | class | AuthorizerAbs | HostMpAllowedAuthorizer.cs:3 | 18 | методы: Authorize |
| HREx | class |  | Platform.XBL/HREx.cs:3 | 182 |  |
| IAchievementManager | interface |  | Platform/IAchievementManager.cs:3 | 18 | интерфейс: Init, ShowAchievementsUi, IsAchievementStatSupported, SetAchievementStat |
| IAntiCheatClient | interface | IAntiCheatEncryption, IEncryptionModule | Platform/IAntiCheatClient.cs:5 | 18 | интерфейс: Init, ClientAntiCheatEnabled, GetUnhandledViolationMessage, WaitForRemoteAuth |
| IAntiCheatEncryption | interface | IEncryptionModule | Platform/IAntiCheatEncryption.cs:3 | 4 | интерфейс: EncryptionAvailable |
| IAntiCheatServer | interface | IAntiCheatEncryption, IEncryptionModule | Platform/IAntiCheatServer.cs:3 | 24 | интерфейс: Init, Update, StartServer, RegisterUser |
| IApplicationStateController | interface |  | Platform/IApplicationStateController.cs:3 | 20 | интерфейс: Init, Destroy, Update |
| IApplicationStateController.ApplicationStateChanged | delegate |  | Platform/IApplicationStateController.cs:5 | 1 | delegate: public delegate void ApplicationStateChanged(ApplicationState newState) |
| IApplicationStateController.NetworkStateChanged | delegate |  | Platform/IApplicationStateController.cs:7 | 1 | delegate: public delegate void NetworkStateChanged(bool connectionState) |
| IAuthenticationClient | interface |  | Platform/IAuthenticationClient.cs:3 | 10 | интерфейс: Init, GetAuthTicket, AuthenticateServer, Destroy |
| IAuthenticationServer | interface |  | Platform/IAuthenticationServer.cs:3 | 16 | интерфейс: Init, AuthenticateUser, RemoveUser, StartServer |
| IAuthorizationResponses | interface |  | IAuthorizationResponses.cs:1 | 6 | интерфейс: AuthorizationDenied, AuthorizationAccepted |
| IAuthorizer | interface |  | IAuthorizer.cs:3 | 24 | интерфейс: Init, Cleanup, ServerStart, ServerStop |
| IdProviderGameCore | class |  | Platform.XBL/IdProviderGameCore.cs:6 | 63 | методы: LoadOfflineId |
| IEntitlementValidator | interface |  | Platform/IEntitlementValidator.cs:5 | 18 | интерфейс: Init, HasEntitlement, IsAvailableOnPlatform, IsEntitlementPurchasable |
| IGameplayNotifier | interface |  | Platform/IGameplayNotifier.cs:3 | 10 | интерфейс: Init, GameplayStart, EndOnlineMultiplayer, GameplayEnd |
| IJoinSessionGameInviteListener | interface |  | Platform/IJoinSessionGameInviteListener.cs:6 | 10 | интерфейс: Init, TakePendingInvite, ConnectToInvite, GetListenerIdentifier |
| IKrakenLoginTicketProvider | interface |  | Platform.Kraken.LoginTicketProviders/IKrakenLoginTicketProvider.cs:5 | 6 | интерфейс: RetrieveAuthTicket |
| IKrakenLoginTicketProvider.AuthTicketDelegate | delegate |  | Platform.Kraken.LoginTicketProviders/IKrakenLoginTicketProvider.cs:7 | 1 | delegate: public delegate void AuthTicketDelegate(bool bSuccess, KrakenAuthService.LoginData loginDa |
| ILobbyHost | interface |  | Platform/ILobbyHost.cs:5 | 28 | интерфейс: Init, UpdateLobby, JoinLobby, ExitLobby |
| IMasterServerAnnouncer | interface |  | Platform/IMasterServerAnnouncer.cs:5 | 14 | интерфейс: Init, Update, GetServerPorts, AdvertiseServer |
| IMetric | interface |  | IMetric.cs:3 | 8 | интерфейс: AppendLastValue, Cleanup |
| IMigratable | interface |  | Platform.XBL.Save.MasterFileTable/IMigratable.cs:3 | 8 | интерфейс: Write, Read |
| IMultiplayerInvitationDialog | interface |  | Platform/IMultiplayerInvitationDialog.cs:3 | 8 | интерфейс: Init, ShowInviteDialog |
| InviteManager | class |  | InviteManager.cs:7 | 409 | методы: Update, HasPendingInvite, IsConnectingToInvite, GetCommandLineArguments, HandleSessionIdInvite |
| IPackageDestinationFilter | interface |  | IPackageDestinationFilter.cs:1 | 4 | интерфейс: Exclude |
| IPartyVoice | interface |  | Platform/IPartyVoice.cs:6 | 103 | интерфейс: Init, Destroy, CreateLobby, JoinLobby |
| IPartyVoice.EVoiceChannelAction | enum |  | Platform/IPartyVoice.cs:16 | 5 | enum (2): Joined, Left |
| IPartyVoice.EVoiceMemberState | enum |  | Platform/IPartyVoice.cs:8 | 7 | enum (4): Disabled, Normal, Muted, VoiceActive |
| IPartyVoice.VoiceAudioDevice | class |  | Platform/IPartyVoice.cs:22 | 14 |  |
| IPartyVoice.VoiceAudioDeviceDefault | class | VoiceAudioDevice | Platform/IPartyVoice.cs:52 | 14 | методы: ToString |
| IPartyVoice.VoiceAudioDeviceNotFound | class | VoiceAudioDevice | Platform/IPartyVoice.cs:37 | 14 | методы: ToString |
| IPlatform | interface |  | Platform/IPlatform.cs:5 | 94 | интерфейс: CreateInstances, Init, HasNetworkingEnabled, GetNetworkingServer |
| IPlatformApi | interface |  | Platform/IPlatformApi.cs:5 | 20 | интерфейс: Init, InitClientApis, InitServerApis, ServerApiLoaded |
| IPlatformApplication | interface |  | Platform/IPlatformApplication.cs:9 | 81 | интерфейс: SetResolution, RestartProcess, Create, JoinAndEscapeArgv |
| IPlatformMemory | interface |  | Platform/IPlatformMemory.cs:3 | 4 | интерфейс: CreateSampler |
| IPlatformMemorySampler | interface |  | Platform/IPlatformMemorySampler.cs:6 | 138 | интерфейс: HasImportantChange, Sample, UpdateLast, RenderToTable |
| IPlatformMemoryStat | interface |  | Platform/IPlatformMemoryStat.cs:5 | 8 | интерфейс: RenderColumn, UpdateLast |
| IPlatformMemoryStat | interface | IPlatformMemoryStat | Platform/IPlatformMemoryStat.cs:13 | 14 | интерфейс: Set, TryGet, TryGetLast |
| IPlatformMemoryStatExtensions | class |  | Platform/IPlatformMemoryStatExtensions.cs:5 | 69 | методы: AddColumnSetHandler, WithUpdatePeak, WithUpdateMin, TryGetCurrentAndLast, HasColumnChanged |
| IPlatformNetworkClient | interface | INetworkClient | Platform/IPlatformNetworkClient.cs:3 | 3 | интерфейс |
| IPlatformNetworkServer | interface | INetworkServer | Platform/IPlatformNetworkServer.cs:3 | 3 | интерфейс |
| IPlatformSaveGameIOProvider | interface |  | Platform/IPlatformSaveGameIOProvider.cs:7 | 38 | интерфейс: ManagedFileRead, ManagedFileWrite, ManagedFileCopy, ManagedFileDelete |
| IPlatformSaveGameProvider | interface | IPlatformSaveGameIOProvider | Platform/IPlatformSaveGameProvider.cs:5 | 26 | интерфейс: Init, Destroy, ShouldBackup, ShouldCommit |
| IPlatformUser | interface |  | Platform/IPlatformUser.cs:3 | 6 | интерфейс |
| IPlatformUserBlockedData | interface |  | Platform/IPlatformUserBlockedData.cs:3 | 8 | интерфейс |
| IPlatformUserBlockedDataExtensions | class |  | Platform/IPlatformUserBlockedDataExtensions.cs:3 | 7 | методы: IsBlocked |
| IPlatformUserBlockedResults | interface |  | Platform/IPlatformUserBlockedResults.cs:3 | 16 | интерфейс: Block, BlockAll, Error |
| IPlatformUserData | interface | IPlatformUser | Platform/IPlatformUserData.cs:5 | 10 | интерфейс: MarkBlockedStateChanged, RequestUserDetailsUpdate |
| IPlayerInteractionsRecorder | interface |  | Platform/IPlayerInteractionsRecorder.cs:5 | 10 | интерфейс: Init, RecordPlayerInteraction, RecordPlayerInteractions, Destroy |
| IPlayerReporting | interface |  | Platform/IPlayerReporting.cs:6 | 20 | интерфейс: Init, ReportCategories, ReportPlayer, GetPlayerReportCategoryMapping |
| IPlayerReporting.PlayerReportCategory | class |  | Platform/IPlayerReporting.cs:8 | 9 | методы: ToString |
| IProtocolManagerProtocolInterface | interface |  | IProtocolManagerProtocolInterface.cs:1 | 12 | интерфейс: InvalidPasswordEv, ConnectionFailedEv, DisconnectedFromServerEv |
| IRemoteFileStorage | interface |  | Platform/IRemoteFileStorage.cs:3 | 24 | интерфейс: Init, GetFile, GetCachedFile, CancelGetFile |
| IRemoteFileStorage.EFileDownloadResult | enum |  | Platform/IRemoteFileStorage.cs:5 | 7 | enum (4): Ok, EmptyFilename, FileNotFound, Other |
| IRemoteFileStorage.FileDownloadCompleteCallback | delegate |  | Platform/IRemoteFileStorage.cs:13 | 1 | delegate: public delegate void FileDownloadCompleteCallback(EFileDownloadResult _result, string _err |
| IRemotePlayerFileStorage | interface |  | Platform/IRemotePlayerFileStorage.cs:5 | 194 | интерфейс: Init, ReadRemoteData, WriteRemoteData, ReadRemoteObject |
| IRemotePlayerFileStorage.CallbackResult | enum |  | Platform/IRemotePlayerFileStorage.cs:7 | 8 | enum (5): Success, FileNotFound, NoConnection, MalformedData, Other |
| IRemotePlayerFileStorage.FileReadCompleteCallback | delegate |  | Platform/IRemotePlayerFileStorage.cs:16 | 1 | delegate: public delegate void FileReadCompleteCallback(CallbackResult _result, byte[] _data) |
| IRemotePlayerFileStorage.FileReadObjectCompleteCallback | delegate |  | Platform/IRemotePlayerFileStorage.cs:18 | 1 | delegate: public delegate void FileReadObjectCompleteCallback<T>(CallbackResult _result, T _object)  |
| IRemotePlayerFileStorage.FileWriteCompleteCallback | delegate |  | Platform/IRemotePlayerFileStorage.cs:20 | 1 | delegate: public delegate void FileWriteCompleteCallback(CallbackResult _result) |
| IRemotePlayerStorageObject | interface |  | Platform/IRemotePlayerStorageObject.cs:3 | 6 | интерфейс: ReadInto, WriteFrom |
| IRichPresence | interface |  | Platform/IRichPresence.cs:3 | 14 | интерфейс: Init, UpdateRichPresence |
| IRichPresence.PresenceStates | enum |  | Platform/IRichPresence.cs:5 | 7 | enum (4): Menu, Loading, Connecting, InGame |
| ISaveStorageContainer | interface | IDisposable | Platform.XBL.Save.Storage/ISaveStorageContainer.cs:6 | 27 | интерфейс: Flush, TryEnumerateBlobInfos, GetBlobInfo, GetBlob |
| ISaveStorageProvider | interface | IDisposable | Platform.XBL.Save.Storage/ISaveStorageProvider.cs:5 | 10 | интерфейс: InitializeAsync, Flush |
| IServerBrowserFilterControl | interface |  | IServerBrowserFilterControl.cs:1 | 6 | интерфейс: Reset, GetFilter |
| IServerListInterface | interface |  | Platform/IServerListInterface.cs:5 | 56 | интерфейс: Init, RegisterGameServerFoundCallback, StartSearch, StopSearch |
| IServerListInterface.ServerFilter | class |  | Platform/IServerListInterface.cs:7 | 37 |  |
| IServerListInterface.ServerFilter.EServerFilterType | enum |  | Platform/IServerListInterface.cs:9 | 12 | enum (9): Any, BoolValue, IntValue, IntNotValue, IntMin, IntMax… |
| ITextCensor | interface |  | Platform/ITextCensor.cs:5 | 8 | интерфейс: Init, Update, CensorProfanity |
| IUserClient | interface |  | Platform/IUserClient.cs:7 | 52 | интерфейс: Init, Login, PlayOffline, GetMatchmakingGroup |
| IUserDataRoaming | interface |  | Platform/IUserDataRoaming.cs:3 | 16 | интерфейс: Init, ValidateRoamingMode |
| IUserDetailsService | interface |  | Platform/IUserDetailsService.cs:5 | 6 | интерфейс: Init, RequestUserDetailsUpdate |
| IUserIdentifierMappingService | interface |  | Platform/IUserIdentifierMappingService.cs:5 | 14 | интерфейс: CanQuery, QueryMappedAccountDetails, QueryMappedAccountsDetails, CanReverseQuery |
| IUtils | interface |  | Platform/IUtils.cs:5 | 24 | интерфейс: Init, OpenBrowser, ControllerDisconnected, GetPlatformLanguage |
| IVirtualKeyboard | interface |  | Platform/IVirtualKeyboard.cs:5 | 8 | интерфейс: Init, Open, Destroy |
| JoinSessionGameInviteListener | class | IJoinSessionGameInviteListener | Platform.Steam/JoinSessionGameInviteListener.cs:7 | 116 | методы: Init, TakePendingInvite, ConnectToInvite, GetListenerIdentifier, SetLobby |
| JoinSessionGameInviteListener | class | IJoinSessionGameInviteListener | Platform.XBL/JoinSessionGameInviteListener.cs:8 | 81 | методы: Init, TakePendingInvite, ConnectToInvite, GetListenerIdentifier |
| KickPlayerDelegate | delegate |  | Platform/KickPlayerDelegate.cs:3 | 1 | delegate: public delegate void KickPlayerDelegate(ClientInfo _cInfo, GameUtils.KickPlayerData _kickD |
| KrakenAuthEventData | class | BaseEventData | Services.Analytics.GameLog/KrakenAuthEventData.cs:5 | 12 |  |
| LANMasterServerAnnouncer | class | IMasterServerAnnouncer | Platform.LAN/LANMasterServerAnnouncer.cs:9 | 110 | методы: Init, GetServerPorts, AdvertiseServer, LANServerListReplyTask, Update |
| LANServerCacheControl | class |  | Platform.LAN/LANServerCacheControl.cs:6 | 98 | методы: IsUpdateRequired, SetUpdated, Clear |
| LANServerCacheControl.ServerKey | struct | IEquatable<ServerKey> | Platform.LAN/LANServerCacheControl.cs:8 | 21 | методы: GetHashCode, Equals |
| LANServerCacheControl.UpdateTimes | struct |  | Platform.LAN/LANServerCacheControl.cs:30 | 7 |  |
| LANServerList | class | IServerListInterface | Platform.LAN/LANServerList.cs:10 | 177 | методы: Init, RegisterGameServerFoundCallback, GetSingleServerDetails, StartSearch, StopSearch |
| LANServerSearchConfig | class |  | Platform.LAN/LANServerSearchConfig.cs:5 | 6 |  |
| LegacyModAuthorizer | class | AuthorizerAbs | LegacyModAuthorizer.cs:3 | 22 | методы: Authorize |
| LobbyHost | class | ILobbyHost | Platform.Steam/LobbyHost.cs:7 | 276 | методы: Init, JoinLobby, UpdateLobby, ExitLobby, UpdateGameTimePlayers |
| LobbyHostJoinResult | struct |  | Platform/LobbyHostJoinResult.cs:3 | 6 |  |
| LobbyListAbs | class | IServerListInterface | Platform.Steam/LobbyListAbs.cs:9 | 87 | методы: Init, RegisterGameServerFoundCallback, StartSearch, StopSearch, Disconnect |
| LobbyListFriends | class | LobbyListAbs | Platform.Steam/LobbyListFriends.cs:6 | 66 | методы: Init, StopSearch, StartSearch |
| LobbyListInternet | class | LobbyListAbs | Platform.Steam/LobbyListInternet.cs:6 | 54 | методы: Init, StopSearch, StartSearch |
| LocalServerDetect | class | IServerListInterface | Platform.Shared/LocalServerDetect.cs:8 | 103 | методы: Init, RegisterGameServerFoundCallback, StartSearch, StopSearch, Disconnect |
| LoggerEventData | class | BaseEventData | Services.Analytics.GameLog/LoggerEventData.cs:3 | 24 |  |
| LoginEventData | class | BaseEventData | Services.Analytics.Events/LoginEventData.cs:7 | 38 |  |
| LoginUserCallback | delegate |  | Platform/LoginUserCallback.cs:3 | 1 | delegate: public delegate void LoginUserCallback(IPlatform _platform, EApiStatusReason _statusReason |
| MappedAccountQueryCallback | delegate |  | Platform/MappedAccountQueryCallback.cs:3 | 1 | delegate: public delegate void MappedAccountQueryCallback(MappedAccountQueryResult _result, EPlatfor |
| MappedAccountQueryResult | enum |  | Platform/MappedAccountQueryResult.cs:3 | 7 | enum (4): QueryFailed, MappingNotFound, Success, NotReady |
| MappedAccountRequest | class |  | Platform/MappedAccountRequest.cs:3 | 18 |  |
| MappedAccountReverseQueryCallback | delegate |  | Platform/MappedAccountReverseQueryCallback.cs:3 | 1 | delegate: public delegate void MappedAccountReverseQueryCallback(MappedAccountQueryResult _result, P |
| MappedAccountReverseRequest | class |  | Platform/MappedAccountReverseRequest.cs:3 | 16 |  |
| MappedAccountsQueryCallback | delegate |  | Platform/MappedAccountsQueryCallback.cs:5 | 1 | delegate: public delegate void MappedAccountsQueryCallback(IReadOnlyList<MappedAccountRequest> _comp |
| MappedAccountsReverseQueryCallback | delegate |  | Platform/MappedAccountsReverseQueryCallback.cs:5 | 1 | delegate: public delegate void MappedAccountsReverseQueryCallback(IReadOnlyList<MappedAccountReverse |
| MasterServerAnnouncer | class | IMasterServerAnnouncer | Platform.Steam/MasterServerAnnouncer.cs:9 | 242 | методы: Init, Update, AdvertiseServer, StopServer, GetServerPorts |
| MasterServerList | class | IServerListInterface | Platform.Steam/MasterServerList.cs:9 | 161 | методы: Init, RegisterGameServerFoundCallback, StartSearch, StopSearch, Disconnect |
| MaxResultsReachedCallback | delegate |  | Platform/MaxResultsReachedCallback.cs:3 | 1 | delegate: public delegate void MaxResultsReachedCallback(IPlatform _sourcePlatform, bool _maxReached |
| MemoryStatColumn | enum |  | Platform/MemoryStatColumn.cs:3 | 7 | enum (4): Current, Peak, Min, Limit |
| MetricConversion | class |  | MetricConversion.cs:1 | 33 | методы: ToShortestBytesString |
| MetricHelpers | class |  | MetricHelpers.cs:3 | 32 |  |
| Migrator | class |  | Platform.XBL.Save.MasterFileTable/Migrator.cs:13 | 295 | методы: ReadMigrate |
| MultiplayerActivityQueryManager | class |  | Platform.XBL/MultiplayerActivityQueryManager.cs:9 | 178 | методы: GetActivityAsync |
| MultiplayerActivityQueryManager.OnGetActivityComplete | delegate |  | Platform.XBL/MultiplayerActivityQueryManager.cs:41 | 1 | delegate: public delegate void OnGetActivityComplete(ulong[] requestedXuids, List<XblMultiplayerActi |
| MultiplayerActivityQueryManager.Request | class |  | Platform.XBL/MultiplayerActivityQueryManager.cs:11 | 21 |  |
| MultiplayerActivityQueryManager.RequestBatch | struct |  | Platform.XBL/MultiplayerActivityQueryManager.cs:33 | 7 |  |
| MultiplayerInvitationDialogSteam | class | IMultiplayerInvitationDialog | Platform.Steam/MultiplayerInvitationDialogSteam.cs:5 | 46 | методы: Init, ShowInviteDialog |
| NativePlatformAuthorizer | class | AuthorizerAbs | NativePlatformAuthorizer.cs:5 | 74 | методы: ServerStart, ServerStop, Authorize, Disconnect |
| NetEntityDistribution | class |  | NetEntityDistribution.cs:5 | 279 | методы: OnUpdateEntities, SendPacketToTrackedPlayers, SendPacketToTrackedPlayersAndTrackedEntity, Add, Add |
| NetEntityDistribution.SEnts | struct |  | NetEntityDistribution.cs:7 | 11 |  |
| NetEntityDistributionEntry | class |  | NetEntityDistributionEntry.cs:5 | 310 | методы: Equals, GetHashCode, SendToPlayers, sendPacketToTrackedPlayersAndTrackedEntity, SendDestroyEntityToPlayers |
| NetEntityPackageQueue | class |  | NetEntityPackageQueue.cs:3 | 54 | методы: HasPackagesForEntity, EnqueueNetPackageForEntity, ProcessPackagesForEntity, Cleanup |
| NetworkClientEos | class | IPlatformNetworkClient, INetworkClient | Platform.EOS/NetworkClientEos.cs:10 | 458 | методы: Connect, Disconnect, SendData, Update, LateUpdate |
| NetworkClientSteam | class | IPlatformNetworkClient, INetworkClient | Platform.Steam/NetworkClientSteam.cs:10 | 376 | методы: Connect, Disconnect, SendData, Update, LateUpdate |
| NetworkCommonEos | class |  | Platform.EOS/NetworkCommonEos.cs:3 | 19 |  |
| NetworkCommonEos.ESteamNetChannels | enum | byte | Platform.EOS/NetworkCommonEos.cs:5 | 7 | enum (4): NetpackageChannel0, NetpackageChannel1, Authentication, Ping |
| NetworkCommonEos.SendInfo | struct |  | Platform.EOS/NetworkCommonEos.cs:13 | 6 |  |
| NetworkCommonSteam | class |  | Platform.Steam/NetworkCommonSteam.cs:5 | 17 |  |
| NetworkCommonSteam.ESteamNetChannels | enum | byte | Platform.Steam/NetworkCommonSteam.cs:7 | 7 | enum (4): NetpackageChannel0, NetpackageChannel1, Authentication, Ping |
| NetworkCommonSteam.SendInfo | struct |  | Platform.Steam/NetworkCommonSteam.cs:15 | 6 |  |
| NetworkServerEos | class | IPlatformNetworkServer, INetworkServer | Platform.EOS/NetworkServerEos.cs:12 | 614 | методы: StartServer, SetServerPassword, StopServer, DropClient, SendData |
| NetworkServerEos.ConnectionInformation | class |  | Platform.EOS/NetworkServerEos.cs:22 | 13 |  |
| NetworkServerEos.EConnectionState | enum |  | Platform.EOS/NetworkServerEos.cs:14 | 7 | enum (3): Disconnected, Authenticating, Connected |
| NetworkServerSteam | class | IPlatformNetworkServer, INetworkServer | Platform.Steam/NetworkServerSteam.cs:12 | 556 | методы: StartServer, SetServerPassword, StopServer, DropClient, SendData |
| NetworkServerSteam.ConnectionInformation | class |  | Platform.Steam/NetworkServerSteam.cs:22 | 15 |  |
| NetworkServerSteam.EConnectionState | enum |  | Platform.Steam/NetworkServerSteam.cs:14 | 7 | enum (3): Disconnected, Authenticating, Connected |
| NetworkUtils | class |  | Platform/NetworkUtils.cs:6 | 94 | методы: ToInt, ToAddr, BuildGameTags, ParseGameTags |
| NewsManager | class |  | NewsManager.cs:11 | 649 | методы: UpdateNews, RegisterNewsSource, GetNewsData |
| NewsManager.NewsEntry | class | IEquatable<NewsEntry> | NewsManager.cs:356 | 243 | методы: RequestImage, Equals, Equals, GetHashCode, FromXml |
| NewsManager.NewsSource | class |  | NewsManager.cs:13 | 102 | методы: RequestData, GetData, RequestImage, FromUri |
| NewsManager.NewsSourceRfs | class | NewsSource | NewsManager.cs:116 | 152 | методы: RequestImage |
| NewsManager.NewsSourceWww | class | NewsSource | NewsManager.cs:269 | 86 | методы: RequestImage |
| Node | class | IDisposable, IMigratable | Platform.XBL.Save.MasterFileTable.V05/Node.cs:8 | 329 | методы: SetBlobRefs, ToString, Write, Read, Dispose |
| Node | class | IDisposable | Platform.XBL.Save.MasterFileTable.V02/Node.cs:7 | 190 | методы: ToString, Write, Read, Dispose, IsDirectory |
| Node | class | IDisposable | Platform.XBL.Save.MasterFileTable.V04/Node.cs:7 | 289 | методы: SetBlobRefs, ToString, Write, Read, Dispose |
| Node | class | IDisposable | Platform.XBL.Save.MasterFileTable.V01/Node.cs:7 | 110 | методы: ToString, Write, Read, Dispose, IsDirectory |
| Node | class | IDisposable, IMigratable | Platform.XBL.Save.MasterFileTable.Latest/Node.cs:8 | 334 | методы: SetBlobRefs, ToString, Write, Read, Dispose |
| Node | class | IDisposable | Platform.XBL.Save.MasterFileTable.V03/Node.cs:7 | 290 | методы: SetBlobIds, ToString, Write, Read, Dispose |
| NodeAttributes | enum | uint | Platform.XBL.Save.MasterFileTable.V05/NodeAttributes.cs:5 | 6 | enum (2): None, Directory |
| NodeAttributes | enum | uint | Platform.XBL.Save.MasterFileTable.V04/NodeAttributes.cs:5 | 6 | enum (2): None, Directory |
| NodeAttributes | enum | uint | Platform.XBL.Save.MasterFileTable.Latest/NodeAttributes.cs:5 | 6 | enum (2): None, Directory |
| NodeAttributes | enum | uint | Platform.XBL.Save.MasterFileTable.V03/NodeAttributes.cs:5 | 6 | enum (2): None, Directory |
| OnGameSaveProviderStatusChanged | delegate |  | Platform.XBL.Save.Storage/OnGameSaveProviderStatusChanged.cs:3 | 1 | delegate: public delegate void OnGameSaveProviderStatusChanged(ESaveGameProviderStatus status) |
| PackageDestinationAllButEntityID | class | IPackageDestinationFilter | PackageDestinationAllButEntityID.cs:1 | 19 | методы: Exclude |
| PackageDestinationInRangeOf | class | IPackageDestinationFilter | PackageDestinationInRangeOf.cs:1 | 19 | методы: Exclude |
| PackageDestinationSingleEntityID | class | IPackageDestinationFilter | PackageDestinationSingleEntityID.cs:1 | 19 | методы: Exclude |
| PackagesSentInfoEntry | class |  | PackagesSentInfoEntry.cs:3 | 16 |  |
| PathEnumerationInfo | class |  | Platform.XBL.Save/PathEnumerationInfo.cs:7 | 30 | методы: ToString, UsedOnlyForAOTCodeGeneration |
| PerformanceProfiler | class |  | PerformanceProfiler.cs:10 | 936 | методы: BeginSession, AbortSession, StartCapture, StopCapture, GetLastRunSpikeEvents |
| PerformanceProfiler.AggregateMetrics | struct |  | PerformanceProfiler.cs:121 | 42 |  |
| PerformanceProfiler.FrameInfo | struct |  | PerformanceProfiler.cs:12 | 32 |  |
| PerformanceProfiler.FrameTimeCapture | class | MonoBehaviour | PerformanceProfiler.cs:164 | 26 |  |
| PerformanceProfiler.PerformanceMetrics | struct |  | PerformanceProfiler.cs:64 | 56 |  |
| PerformanceProfiler.SpikeEvent | struct |  | PerformanceProfiler.cs:45 | 18 |  |
| PermissionsManager | class |  | PermissionsManager.cs:6 | 198 | методы: GetPermissions, ResolvePermissions, GetPermissionDenyReason, IsAllowed, IsMultiplayerAllowed |
| PermissionsManager.PermissionSources | enum |  | PermissionsManager.cs:8 | 10 | enum (6): Platform, GamePrefs, LaunchPrefs, DebugMask, TitleStorage, All |
| PlatformApplicationManager | class |  | Platform/PlatformApplicationManager.cs:8 | 183 | методы: Init, SetRestartRequired, CheckRestartCoroutineReady, CheckRestartCoroutine |
| PlatformApplicationManager.LoadSaveGame | class |  | Platform/PlatformApplicationManager.cs:10 | 79 | методы: GetState, AdvanceStateFrom, SetFailed |
| PlatformApplicationStandalone | class | IPlatformApplication | Platform.Shared/PlatformApplicationStandalone.cs:7 | 109 | методы: SetResolution, RestartProcess |
| PlatformConfiguration | class |  | Platform/PlatformConfiguration.cs:7 | 228 | методы: ParsePlatform, WriteString, WriteFile, ReadString, ReadFile |
| PlatformFactoryAttribute | class | Attribute | Platform/PlatformFactoryAttribute.cs:5 | 10 |  |
| PlatformIdCache | class |  | Platform.Shared/PlatformIdCache.cs:5 | 52 | методы: TryGetCachedId, SetCachedId |
| PlatformLobbyId | class |  | Platform/PlatformLobbyId.cs:6 | 35 | методы: GetWriteLength, Write, Read |
| PlatformLoginResult | record |  | Services.Analytics.GameLog/PlatformLoginResult.cs:10 | 82 |  |
| PlatformLoginsEventData | class | BaseEventData | Services.Analytics.GameLog/PlatformLoginsEventData.cs:6 | 38 |  |
| PlatformManager | class |  | Platform/PlatformManager.cs:9 | 373 | методы: Init, Update, LateUpdate, Destroy, PlatformStringFromEnum |
| PlatformMemoryColumnChangedHandler | delegate |  | Platform/PlatformMemoryColumnChangedHandler.cs:3 | 1 | delegate: public delegate void PlatformMemoryColumnChangedHandler<in T>(MemoryStatColumn column, T v |
| PlatformMemoryRenderDelta | delegate |  | Platform/PlatformMemoryRenderDelta.cs:5 | 1 | delegate: public delegate void PlatformMemoryRenderDelta<in T>(StringBuilder builder, T current, T l |
| PlatformMemoryRenderValue | delegate |  | Platform/PlatformMemoryRenderValue.cs:5 | 1 | delegate: public delegate void PlatformMemoryRenderValue<in T>(StringBuilder builder, T value) |
| PlatformMemoryStat | class | IPlatformMemoryStat<T>, IPlatformMemoryStat | Platform/PlatformMemoryStat.cs:7 | 74 | методы: UpdateLast, RenderColumn, Set, TryGet, TryGetLast |
| PlatformMemoryStat | class |  | Platform/PlatformMemoryStat.cs:81 | 210 | методы: Create, CreateBytes, CreateInt32, CreateUInt32, CreateInt64 |
| PlatformMemoryStatHasChangedSignificantly | delegate |  | Platform/PlatformMemoryStatHasChangedSignificantly.cs:3 | 1 | delegate: public delegate bool PlatformMemoryStatHasChangedSignificantly<in T>(T current, T last) |
| PlatformOptimizations | class |  | PlatformOptimizations.cs:4 | 101 | методы: ConfigureGameObjectPoolForPlatform, Init |
| PlatformUserBlockedStateChangedHandler | delegate |  | Platform/PlatformUserBlockedStateChangedHandler.cs:3 | 1 | delegate: public delegate void PlatformUserBlockedStateChangedHandler(IPlatformUserData userData, EB |
| PlatformUserDetails | struct |  | Platform/PlatformUserDetails.cs:3 | 4 |  |
| PlatformUserDetailsUpdatedHandler | delegate |  | Platform/PlatformUserDetailsUpdatedHandler.cs:3 | 1 | delegate: public delegate void PlatformUserDetailsUpdatedHandler(IPlatformUserData userData, string  |
| PlatformUserIdentifierAbs | class | IEquatable<PlatformUserIdentifierAbs> | PlatformUserIdentifierAbs.cs:8 | 228 | методы: DecodeTicket, FromStream, FromStream, FieldsFromStream, ToXml |
| PlatformUserIdentifierExtensions | class |  | PlatformUserIdentifierExtensions.cs:4 | 48 | методы: ToStream, ToStream, GetToStreamLength |
| PlatformUserManager | class |  | Platform/PlatformUserManager.cs:11 | 981 | методы: LogTrace, Init, Destroy, Update, GetOrCreate |
| PlatformUserManager.PlatformUserBlockedData | class | IPlatformUserBlockedData | Platform/PlatformUserManager.cs:156 | 61 | методы: ToString, RefreshBlockedState |
| PlatformUserManager.PlatformUserBlockedResults | class | IPlatformUserBlockedResults | Platform/PlatformUserManager.cs:218 | 54 | методы: ToString, Block, Error |
| PlatformUserManager.PlatformUserData | class | IPlatformUserData, IPlatformUser | Platform/PlatformUserManager.cs:13 | 142 | методы: ToString, RequestUserDetailsUpdate, MarkBlockedStateChanged |
| PlatformUserManager.PlatformUserDetailsResult | class |  | Platform/PlatformUserManager.cs:273 | 12 |  |
| PlayerCraftingSkillEventData | class | BaseEventData | Services.Analytics.Events/PlayerCraftingSkillEventData.cs:7 | 56 |  |
| PlayerDeathEventData | class | BaseEventData | Services.Analytics.Events/PlayerDeathEventData.cs:7 | 203 |  |
| PlayerDeathEventData.ActiveConditionData | struct |  | Services.Analytics.Events/PlayerDeathEventData.cs:21 | 6 |  |
| PlayerDeathEventData.EngagedEnemyData | struct |  | Services.Analytics.Events/PlayerDeathEventData.cs:10 | 10 |  |
| PlayerDeathEventData.InventoryItemData | struct |  | Services.Analytics.Events/PlayerDeathEventData.cs:79 | 18 |  |
| PlayerDeathEventData.PlayerInventoryData | struct |  | Services.Analytics.Events/PlayerDeathEventData.cs:67 | 11 |  |
| PlayerDeathEventData.PlayerStateData | struct |  | Services.Analytics.Events/PlayerDeathEventData.cs:28 | 38 |  |
| PlayerInputManager | class |  | Platform/PlayerInputManager.cs:9 | 321 | методы: Update, ForceInputStyleChange, ResetInputStyleUsage, MostUsedInputStyle, GetActionSetForName |
| PlayerInputManager.ControllerIconStyle | enum |  | Platform/PlayerInputManager.cs:20 | 6 | enum (3): Automatic, Xbox, Playstation |
| PlayerInputManager.InputStyle | enum |  | Platform/PlayerInputManager.cs:11 | 8 | enum (5): Undefined, Keyboard, PS4, XB1, Count |
| PlayerInteraction | struct |  | Platform/PlayerInteraction.cs:3 | 6 |  |
| PlayerInteractionsRecorderMulti | class | IPlayerInteractionsRecorder | Platform.MultiPlatform/PlayerInteractionsRecorderMulti.cs:5 | 22 | методы: Init, RecordPlayerInteraction, RecordPlayerInteractions, Destroy |
| PlayerInteractionType | enum |  | Platform/PlayerInteractionType.cs:3 | 6 | enum (3): Login, Disconnect, FirstSpawn |
| PlayerJoinServerEventData | class | BaseEventData | Services.Analytics.Events/PlayerJoinServerEventData.cs:7 | 90 |  |
| PlayerPerkProgressionEventData | class | BaseEventData | Services.Analytics.Events/PlayerPerkProgressionEventData.cs:7 | 71 |  |
| PlayerPerkProgressionEventData.changeTypes | enum |  | Services.Analytics.Events/PlayerPerkProgressionEventData.cs:10 | 5 | enum (2): Learn, Unlearn |
| PlayerReporting | class | IPlayerReporting | Platform.EOS/PlayerReporting.cs:8 | 114 | методы: Init, ReportCategories, ReportPlayer, GetPlayerReportCategoryMapping |
| PlayerReporting.PlayerReportCategoryEos | class | IPlayerReporting.PlayerReportCategory | Platform.EOS/PlayerReporting.cs:10 | 19 | методы: ToString |
| PlayerSkillPointEventData | class | BaseEventData | Services.Analytics.Events/PlayerSkillPointEventData.cs:7 | 80 |  |
| PlayerStateEventData | class | BaseEventData | Services.Analytics.Events/PlayerStateEventData.cs:8 | 61 |  |
| PlayerStateEventData.ActiveConditionData | struct |  | Services.Analytics.Events/PlayerStateEventData.cs:20 | 7 |  |
| PlayerStateEventData.triggerReasons | enum |  | Services.Analytics.Events/PlayerStateEventData.cs:11 | 8 | enum (5): ServerStartState, ConditionAquired, ConditionRemoved, ConditionReset, PlayerDeath |
| PrefVersionStore | class |  | PrefVersionStore.cs:5 | 200 | методы: AddPref, Save, Apply, HasKey, TryGetFloat |
| PrivilegeState | class |  | Platform.XBL/PrivilegeState.cs:7 | 72 | методы: ResolveSilent, ResolveWithPrompt |
| PrivilegeStateArrayExtensions | class |  | Platform.XBL/PrivilegeStateArrayExtensions.cs:5 | 34 | методы: Has, ResolveSilent, ResolveWithPrompt |
| ProfilerExt | class |  | ProfilerExt.cs:3 | 14 | методы: BeginSampleThreadSafe, EndSampleThreadSafe |
| ProfilerPlatformCorrections | class |  | ProfilerPlatformCorrections.cs:4 | 92 | методы: Graphics, Native, TotalTracked |
| ProfilerPlatformCorrections.NativeDefault | class | IMetric | ProfilerPlatformCorrections.cs:6 | 35 | методы: AppendLastValue, Cleanup |
| ProfilerPlatformCorrections.TotalTrackedPS5 | class | IMetric | ProfilerPlatformCorrections.cs:42 | 30 | методы: AppendLastValue, Cleanup |
| ProfilerRecorderMetric | class | IMetric | ProfilerRecorderMetric.cs:4 | 17 | методы: AppendLastValue, Cleanup |
| ProfilerScope | struct | IDisposable | ProfilerScope.cs:4 | 11 | методы: Dispose |
| ProfileSDF | class |  | ProfileSDF.cs:7 | 361 | методы: InitializeStatics, CurrentProfileName, Save, ProfileExists, DeleteProfile |
| ProfilingMetricCapture | class |  | ProfilingMetricCapture.cs:5 | 96 | методы: AddDummy, Add, Add, Add, Cleanup |
| ProtocolManager | class | IProtocolManagerProtocolInterface | ProtocolManager.cs:6 | 389 | методы: GetGamePortsString, Update, LateUpdate, StartOfflineServer, StartServers |
| ProtocolManager.NetworkType | enum |  | ProtocolManager.cs:8 | 7 | enum (4): None, Client, Server, OfflineServer |
| PsnLoginTicketProvider | class | IKrakenLoginTicketProvider | Platform.Kraken.LoginTicketProviders/PsnLoginTicketProvider.cs:5 | 10 | методы: RetrieveAuthTicket |
| QuestAddedEventData | class | BaseEventData | Services.Analytics.Events/QuestAddedEventData.cs:9 | 147 | методы: QuestSourceToString |
| QuestAddedEventData.OfferedQuest | struct |  | Services.Analytics.Events/QuestAddedEventData.cs:12 | 8 |  |
| QuestProgressionEventData | class | BaseEventData | Services.Analytics.Events/QuestProgressionEventData.cs:9 | 94 |  |
| QuestRemovedEventData | class | BaseEventData | Services.Analytics.Events/QuestRemovedEventData.cs:7 | 62 |  |
| QuestRewardEventData | class | BaseEventData | Services.Analytics.Events/QuestRewardEventData.cs:8 | 144 | методы: BaseRewardToRewardData |
| QuestRewardEventData.RewardData | struct |  | Services.Analytics.Events/QuestRewardEventData.cs:11 | 9 | награда квеста `Data` |
| RemoteFileStorage | class | IRemoteFileStorage | Platform.EOS/RemoteFileStorage.cs:9 | 403 | методы: Init, GetFile, CancelGetFile, GetCachedFile |
| RemoteFileStorage | class | IRemoteFileStorage | Platform.Local/RemoteFileStorage.cs:6 | 49 | методы: Init, GetFile, GetCachedFile, CancelGetFile |
| RemoteFileStorage.RequestDetails | class |  | Platform.EOS/RemoteFileStorage.cs:11 | 27 | методы: ExecuteCallback |
| RemotePlayerFileStorage | class | IRemotePlayerFileStorage | Platform.EOS/RemotePlayerFileStorage.cs:8 | 367 | методы: Init, ReadRemoteData, WriteRemoteData, ProcessWriteOperation |
| RemotePlayerFileStorage.ReadRequestDetails | class |  | Platform.EOS/RemotePlayerFileStorage.cs:46 | 16 |  |
| RemotePlayerFileStorage.StorageOperation | struct |  | Platform.EOS/RemotePlayerFileStorage.cs:10 | 35 |  |
| RemotePlayerFileStorage.WriteRequestDetails | class |  | Platform.EOS/RemotePlayerFileStorage.cs:63 | 37 | методы: GetNextChunk, HasNextChunk |
| RemoteWorldInfo | struct |  | RemoteWorldInfo.cs:6 | 100 | методы: TryRead, Write |
| RichPresence | class | IRichPresence | Platform.Steam/RichPresence.cs:5 | 228 | методы: Init, UpdateRichPresence |
| RichPresence | class | IRichPresence | Platform.MultiPlatform/RichPresence.cs:3 | 12 | методы: Init, UpdateRichPresence |
| SanctionsCheck | class |  | Platform.EOS/SanctionsCheck.cs:11 | 151 |  |
| SanctionsCheckResult | struct |  | Platform.EOS/SanctionsCheckResult.cs:6 | 104 |  |
| SaveContainer | class | IDisposable | Platform.XBL.Save/SaveContainer.cs:19 | 997 | методы: LogTrace, Dispose, FileExists, FileRead, FileWrite |
| SaveGameIOProvider | class | IPlatformSaveGameIOProvider | Platform.Shared/SaveGameIOProvider.cs:7 | 139 | методы: ManagedFileRead, ManagedFileWrite, ManagedFileCopy, ManagedFileDelete, ManagedFileExists |
| SaveGameIOProviderFixedRoot | class | SaveGameIOProvider | Platform.Shared/SaveGameIOProviderFixedRoot.cs:5 | 21 |  |
| SaveGameProvider | class | SaveGameIOProviderFixedRoot, IPlatformSaveGameProvider | Platform.Shared/SaveGameProvider.cs:6 | 91 | методы: Init, Destroy, ShouldBackup, ShouldCommit, GetCommitProgress |
| SaveGameProviderGameCore | class | IPlatformSaveGameProvider, IPlatformSaveGameIOProvider | Platform.XBL/SaveGameProviderGameCore.cs:14 | 539 | методы: LogTrace, Init, Destroy, ShouldBackup, ShouldCommit |
| SaveGameProviderGameCore.OperationScope | struct | IDisposable | Platform.XBL/SaveGameProviderGameCore.cs:16 | 17 | методы: Dispose |
| SaveGameProviderHelper | class |  | Platform.Shared/SaveGameProviderHelper.cs:6 | 16 | методы: GetManagedPathsFromBaseAndSubPaths, GetManagedPathFromBaseAndSubPath |
| SaveRoamingMode | enum |  | Platform/SaveRoamingMode.cs:3 | 6 | enum (3): None, Optional, Forced |
| SaveStorageProvider | enum |  | Platform.XBL.Save.Storage/SaveStorageProvider.cs:3 | 5 | enum (2): Blobs, Files |
| SaveStorageProviderExtensions | class |  | Platform.XBL.Save.Storage/SaveStorageProviderExtensions.cs:7 | 12 | методы: Create |
| SaveStorageStorageContainerBlobs | class | ISaveStorageContainer, IDisposable | Platform.XBL.Save.Storage.Blobs/SaveStorageStorageContainerBlobs.cs:14 | 642 | методы: LogTrace, Dispose, Flush, TryEnumerateBlobInfos, GetBlobInfo |
| SaveStorageStorageContainerBlobs.BlobOperation | class | IDisposable | Platform.XBL.Save.Storage.Blobs/SaveStorageStorageContainerBlobs.cs:16 | 65 | методы: Dispose, CreateRef |
| SaveStorageStorageContainerFiles | class | ISaveStorageContainer, IDisposable | Platform.XBL.Save.Storage.Files/SaveStorageStorageContainerFiles.cs:9 | 181 | методы: LogTrace, Dispose, Flush, TryEnumerateBlobInfos, GetBlobInfo |
| SaveStorageStorageProviderBlobs | class | ISaveStorageProvider, IDisposable | Platform.XBL.Save.Storage.Blobs/SaveStorageStorageProviderBlobs.cs:7 | 150 | методы: Dispose, InitializeAsync, Flush |
| SaveStorageStorageProviderFiles | class | ISaveStorageProvider, IDisposable | Platform.XBL.Save.Storage.Files/SaveStorageStorageProviderFiles.cs:8 | 123 | методы: Dispose, InitializeAsync, Flush |
| ServerDateTimeRequest | class |  | ServerDateTimeRequest.cs:5 | 70 | методы: GetNtpTimeAsync |
| ServerDateTimeResult | struct |  | ServerDateTimeResult.cs:1 | 33 |  |
| ServerHelper | class |  | ServerHelper.cs:3 | 12 | методы: SetupForServer |
| ServerInfoCache | class |  | ServerInfoCache.cs:5 | 375 | методы: SavePassword, GetPassword, AddHistory, IsHistory, ToggleFavorite |
| ServerInfoCache.FavoritesHistoryKey | class | IEquatable<FavoritesHistoryKey> | ServerInfoCache.cs:7 | 72 | методы: ToString, FromString, Equals, Equals, GetHashCode |
| ServerInfoCache.FavoritesHistoryValue | class |  | ServerInfoCache.cs:80 | 27 | методы: ToString, FromString |
| ServerInformationTcpClient | class |  | ServerInformationTcpClient.cs:7 | 187 | методы: RequestRules |
| ServerInformationTcpClient.EGameServerInfoReadState | enum |  | ServerInformationTcpClient.cs:9 | 14 | enum (10): Size1, Size2, Size3, Size4, Size5, Break1… |
| ServerInformationTcpClient.RulesRequestDone | delegate |  | ServerInformationTcpClient.cs:24 | 1 | delegate: public delegate void RulesRequestDone(bool _success, string _message, GameServerInfo _gsi) |
| ServerInformationTcpProvider | class |  | ServerInformationTcpProvider.cs:6 | 159 | методы: StartServer, StopServer, GetServerPorts |
| ServerListAnnouncer | class | IMasterServerAnnouncer | Platform.MultiPlatform/ServerListAnnouncer.cs:7 | 123 | методы: Init, Update, GetServerPorts, AdvertiseServer, StopServer |
| ServerListFriendsMultiplayerActivity | class | IServerListInterface | Platform.XBL/ServerListFriendsMultiplayerActivity.cs:8 | 143 | методы: Init, RegisterGameServerFoundCallback, StartSearch, OnServerFound, StopSearch |
| ServerListManager | class |  | ServerListManager.cs:5 | 96 | методы: StartSearch, StopSearch, RegisterAdditionalServerList, Disconnect, RegisterGameServerFoundCallback |
| ServerSearchErrorCallback | delegate |  | Platform/ServerSearchErrorCallback.cs:3 | 1 | delegate: public delegate void ServerSearchErrorCallback(string _message) |
| ServerStartEventData | class | BaseEventData | Services.Analytics.Events/ServerStartEventData.cs:8 | 60 |  |
| ServerStateAuthorizer | class | AuthorizerAbs | ServerStateAuthorizer.cs:4 | 23 | методы: Authorize |
| ServiceProvider | class |  | Services/ServiceProvider.cs:6 | 40 | методы: Init, Register, Get |
| SessionsClient | class | IServerListInterface | Platform.EOS/SessionsClient.cs:14 | 1021 | методы: Init, RegisterGameServerFoundCallback, StartSearch, StopSearch, Disconnect |
| SessionsClient.ESessionSearchType | enum |  | Platform.EOS/SessionsClient.cs:16 | 7 | enum (3): Single, NoCrossplatform, OnlyCrossplatform |
| SessionsClient.SessionGrouping | struct | IEquatable<SessionGrouping> | Platform.EOS/SessionsClient.cs:78 | 30 | методы: Equals, Equals, GetHashCode |
| SessionsClient.SessionSearchArgs | class |  | Platform.EOS/SessionsClient.cs:24 | 31 |  |
| SessionsClient.SessionsGroup | class |  | Platform.EOS/SessionsClient.cs:109 | 27 | методы: AddSession |
| SessionsClient.SessionsResult | class |  | Platform.EOS/SessionsClient.cs:56 | 21 | методы: AddSession, Clear |
| SessionsHost | class | IMasterServerAnnouncer | Platform.EOS/SessionsHost.cs:10 | 630 | методы: GetMatchmakingGroupTag, Init, Update, GetServerPorts, AdvertiseServer |
| SessionsHost.SessionModificationCallbackArgs | class |  | Platform.EOS/SessionsHost.cs:12 | 16 |  |
| SizeTracker | class | IDisposable | Platform.XBL.Save/SizeTracker.cs:8 | 139 | методы: LogTrace, Dispose, UpdateUsedEstimate, RefreshSync, RefreshAsync |
| SizeTrackerGetRemainingQuotaAsync | delegate |  | Platform.XBL.Save/SizeTrackerGetRemainingQuotaAsync.cs:3 | 1 | delegate: public delegate void SizeTrackerGetRemainingQuotaAsync(SizeTrackerGetRemainingQuotaComplet |
| SizeTrackerGetRemainingQuotaCompleted | delegate |  | Platform.XBL.Save/SizeTrackerGetRemainingQuotaCompleted.cs:3 | 1 | delegate: public delegate void SizeTrackerGetRemainingQuotaCompleted(int hresult, long remainingQuot |
| SNetPackageInfo | struct |  | SNetPackageInfo.cs:1 | 8 |  |
| SocialManagerXbl | class |  | Platform.XBL/SocialManagerXbl.cs:11 | 173 | методы: TryCreateUserGroup, DestroyUserGroup |
| SocialManagerXbl.UserGroup | class |  | Platform.XBL/SocialManagerXbl.cs:15 | 43 | методы: NotifyChanged |
| SocialManagerXbl.UserGroupMembersChanged | delegate |  | Platform.XBL/SocialManagerXbl.cs:13 | 1 | delegate: public delegate void UserGroupMembersChanged(ulong[] members) |
| SteamGroupsAuthorizer | class | AuthorizerAbs | Platform.Steam/SteamGroupsAuthorizer.cs:8 | 76 | методы: ServerStart, Authorize |
| SteamGroupStatusResponse | delegate |  | Platform/SteamGroupStatusResponse.cs:3 | 1 | delegate: public delegate void SteamGroupStatusResponse(ClientInfo _cInfo, ulong _groupId, bool _mem |
| SteamLoginTicketProvider | class | IKrakenLoginTicketProvider | Platform.Kraken.LoginTicketProviders/SteamLoginTicketProvider.cs:5 | 13 | методы: RetrieveAuthTicket |
| SteamOwnerAuthorizer | class | AuthorizerAbs | Platform.Steam/SteamOwnerAuthorizer.cs:5 | 22 | методы: Authorize |
| SteamQueryPortReader | class |  | Platform.Steam/SteamQueryPortReader.cs:8 | 154 | методы: Init, Disconnect, RegisterGameServerCallbacks, GetGameServerInfo |
| SteamQueryPortReader.RulesRequest | class |  | Platform.Steam/SteamQueryPortReader.cs:10 | 13 |  |
| Submission | class |  | Submission.cs:1 | 29 |  |
| SubscriptionEvent | class | SubscriptionEventBase | SubscriptionEvent.cs:3 | 6 |  |
| SubscriptionEventBase | class |  | SubscriptionEventBase.cs:3 | 18 |  |
| SubscriptionGiftEvent | class | SubscriptionEventBase | SubscriptionGiftEvent.cs:3 | 10 |  |
| SubscriptionMessageEvent | class | SubscriptionEventBase | SubscriptionMessageEvent.cs:3 | 14 |  |
| TextCensor | class | ITextCensor | Platform.XBL/TextCensor.cs:11 | 114 | методы: Init, Update, CensorProfanity |
| ToolBeltUsageEventData | class | BaseEventData | Services.Analytics.Events/ToolBeltUsageEventData.cs:8 | 116 |  |
| ToolBeltUsageEventData.ChangeTypes | enum |  | Services.Analytics.Events/ToolBeltUsageEventData.cs:11 | 15 | enum (12): RemovedCrafting, AddedCrafting, RemovedConsumedStack, RemovedDropped, AddedInventory, RemovedInventory… |
| ToolBeltUsageEventData.ModificationData | struct |  | Services.Analytics.Events/ToolBeltUsageEventData.cs:27 | 8 |  |
| ToolBeltUsageEventData.StatsData | struct |  | Services.Analytics.Events/ToolBeltUsageEventData.cs:36 | 6 |  |
| TooManyPlayerSlotsAuthorizer | class | AuthorizerAbs | TooManyPlayerSlotsAuthorizer.cs:4 | 26 | методы: Authorize |
| TruncateStringSerializerConverter | class | JsonConverter<string> | Services.Analytics/TruncateStringSerializerConverter.cs:6 | 35 | методы: WriteJson, ReadJson |
| UdpClientReceiveHandler | class |  | Platform.LAN/UdpClientReceiveHandler.cs:7 | 72 | методы: BeginReceive |
| UdpClientSendHandler | class |  | Platform.LAN/UdpClientSendHandler.cs:7 | 58 | методы: BeginSend |
| UnityMemoryProfilerLabel | class | MonoBehaviour | UnityMemoryProfilerLabel.cs:6 | 245 |  |
| UnityMemoryProfilerLabel.SiSizeUnits | enum |  | UnityMemoryProfilerLabel.cs:8 | 13 | enum (9): Byte, KiB, MiB, GiB, TiB, PiB… |
| User | class | IUserClient | Platform.Steam/User.cs:11 | 322 | методы: Init, Login, PlayOffline, StartAdvertisePlaying, StopAdvertisePlaying |
| User | class | IUserClient | Platform.XBL/User.cs:11 | 901 | методы: Init, Destroy, Login, PlayOffline, IsConnectToServerFromCommandline |
| User | class | IUserClient | Platform.MultiPlatform/User.cs:7 | 263 | методы: Init, Login, PlayOffline, StartAdvertisePlaying, StopAdvertisePlaying |
| User | class | UserBase | Platform.EOS/User.cs:11 | 611 | методы: Init, Destroy, Login, PlayOffline, GetPermissionDenyReason |
| User | class | IUserClient | Platform.Kraken/User.cs:14 | 289 | методы: Init, Login, PlayOffline, StartAdvertisePlaying, StopAdvertisePlaying |
| User | class | IUserClient | Platform.Local/User.cs:8 | 119 | методы: Init, Login, PlayOffline, StartAdvertisePlaying, StopAdvertisePlaying |
| UserBase | class | IUserClient | Platform.EOS/UserBase.cs:10 | 298 | методы: Init, Login, PlayOffline, StartAdvertisePlaying, StopAdvertisePlaying |
| UserBlocksChangedCallback | delegate |  | Platform/UserBlocksChangedCallback.cs:5 | 1 | delegate: public delegate void UserBlocksChangedCallback(IReadOnlyCollection<PlatformUserIdentifierA |
| UserDataManagement | class |  | UserDataManagement.cs:6 | 325 | методы: GetSavePathTarget, SetSaveArchived, SetSaveDataLimit |
| UserDataManagement.GameSaveCopy | struct |  | UserDataManagement.cs:151 | 51 | методы: PerformCopy |
| UserDataManagement.GameSaveMove | struct |  | UserDataManagement.cs:94 | 56 | методы: PerformMove |
| UserDataManagement.Result | enum |  | UserDataManagement.cs:8 | 7 | enum (4): Success, TargetAlreadyExists, Exception, FailedToMoveSaves |
| UserDataManagement.SaveCopyResultInfo | struct |  | UserDataManagement.cs:23 | 6 |  |
| UserDataManagement.SaveMoveResultInfo | struct |  | UserDataManagement.cs:16 | 6 |  |
| UserDataManagement.WorldMove | struct |  | UserDataManagement.cs:30 | 63 | методы: PerformMove |
| UserDataRoaming | class | UserDataRoamingAbs | Platform.Shared/UserDataRoaming.cs:3 | 25 |  |
| UserDataRoamingAbs | class | IUserDataRoaming | Platform/UserDataRoamingAbs.cs:3 | 66 | методы: Init, ValidateRoamingMode |
| UserDataRoamingGameCore | class | UserDataRoamingAbs | Platform.GameCore/UserDataRoamingGameCore.cs:3 | 6 |  |
| UserDataRoamingMultiPlatform | class | UserDataRoamingAbs | Platform/UserDataRoamingMultiPlatform.cs:3 | 26 |  |
| UserDataRoamingPS5 | class | UserDataRoamingAbs | Platform.PS5/UserDataRoamingPS5.cs:3 | 6 |  |
| UserDataStorageType | enum |  | Platform/UserDataStorageType.cs:3 | 5 | enum (2): DeviceLocal, Roaming |
| UserDataStorageTypeExtensions | class |  | Platform/UserDataStorageTypeExtensions.cs:3 | 12 | методы: UsesDataLimit, LocalizedName |
| UserDetailsRequest | class |  | Platform/UserDetailsRequest.cs:3 | 22 |  |
| UserDetailsRequestCompleteHandler | delegate |  | Platform/UserDetailsRequestCompleteHandler.cs:5 | 1 | delegate: public delegate void UserDetailsRequestCompleteHandler(IReadOnlyList<UserDetailsRequest> r |
| UserDetailsServiceEos | class | IUserDetailsService | Platform.EOS/UserDetailsServiceEos.cs:5 | 72 | методы: Init, RequestUserDetailsUpdate |
| UserDetailsUpdatedEvent | delegate |  | Platform/UserDetailsUpdatedEvent.cs:3 | 1 | delegate: public delegate void UserDetailsUpdatedEvent(PlatformUserIdentifierAbs id, PlatformUserDet |
| UserIdentifierEos | class | PlatformUserIdentifierAbs | Platform.EOS/UserIdentifierEos.cs:9 | 141 | методы: CreateCombinedString, CreateCombinedString, CreateStringFromPuid, CreatePuidFromString, DecodeTicket |
| UserIdentifierFactory | class | AbsUserIdentifierFactory | Platform.Steam/UserIdentifierFactory.cs:5 | 9 | методы: FromId |
| UserIdentifierFactory | class | AbsUserIdentifierFactory | Platform.XBL/UserIdentifierFactory.cs:5 | 9 | методы: FromId |
| UserIdentifierFactory | class | AbsUserIdentifierFactory | Platform.PSN/UserIdentifierFactory.cs:5 | 15 | методы: FromId |
| UserIdentifierFactory | class | AbsUserIdentifierFactory | Platform.EOS/UserIdentifierFactory.cs:5 | 9 | методы: FromId |
| UserIdentifierFactory | class | AbsUserIdentifierFactory | Platform.Local/UserIdentifierFactory.cs:5 | 9 | методы: FromId |
| UserIdentifierFactoryAttribute | class | Attribute | Platform/UserIdentifierFactoryAttribute.cs:5 | 10 |  |
| UserIdentifierKraken | class | PlatformUserIdentifierAbs | Platform.Kraken/UserIdentifierKraken.cs:6 | 44 | методы: DecodeTicket, Equals |
| UserIdentifierLocal | class | PlatformUserIdentifierAbs | Platform.Local/UserIdentifierLocal.cs:6 | 60 | методы: DecodeTicket, Equals, GetHashCode |
| UserIdentifierPSN | class | PlatformUserIdentifierAbs | Platform.PSN/UserIdentifierPSN.cs:6 | 58 | методы: DecodeTicket, Equals, GetHashCode |
| UserIdentifierSteam | class | PlatformUserIdentifierAbs | Platform.Steam/UserIdentifierSteam.cs:7 | 114 | методы: DecodeTicket, Equals, GetHashCode |
| UserIdentifierXbl | class | PlatformUserIdentifierAbs | Platform.XBL/UserIdentifierXbl.cs:6 | 59 | методы: DecodeTicket, Equals, GetHashCode |
| UserPrivilegeHelper | class |  | Platform.XBL/UserPrivilegeHelper.cs:7 | 68 | методы: ResolvePermissions |
| UserServer | class | UserBase | Platform.EOS/UserServer.cs:7 | 69 | методы: Login |
| Utils | class | IUtils | Platform.Steam/Utils.cs:7 | 155 | методы: Init, OpenBrowser, GetPlatformLanguage, GetAppLanguage, GetCountry |
| Utils | class | IUtils | Platform.Shared/Utils.cs:10 | 155 | методы: Init, OpenBrowser, ControllerDisconnected, GetPlatformLanguage, GetAppLanguage |
| Utils | class | Platform.Shared.Utils | Platform.XBL/Utils.cs:5 | 28 | методы: GetCrossplayPlayerIcon |
| Utils | class |  | Services.Analytics.GameLog/Utils.cs:8 | 101 | методы: EnableGameLogs, DisableGameLogs, UpdateConfig |
| VirtualKeyboard | class | IVirtualKeyboard | Platform.Steam/VirtualKeyboard.cs:7 | 81 | методы: Init, Open, Destroy |
| Voice | class | IPartyVoice | Platform.EOS/Voice.cs:13 | 1238 | методы: Init, Destroy, CreateLobby, JoinLobby, LeaveLobby |
| Voice.EosAudioDevice | class | IPartyVoice.VoiceAudioDevice | Platform.EOS/Voice.cs:15 | 42 | методы: ToString |
| XblHelpers | class |  | Platform.XBL/XblHelpers.cs:10 | 78 | методы: Succeeded, GetHRName, LogHR |
| XblHelpers.ErrorDelegate | delegate |  | Platform.XBL/XblHelpers.cs:12 | 1 | delegate: public delegate void ErrorDelegate(int _hresult, string _operationFriendlyName, string _er |
| XblLoginTicketProvider | class | IKrakenLoginTicketProvider | Platform.Kraken.LoginTicketProviders/XblLoginTicketProvider.cs:6 | 25 | методы: RetrieveAuthTicket |
| XblPlatformApi | class | IPlatformApi | Platform.XBL/XblPlatformApi.cs:11 | 157 | методы: Init, InitClientApis, InitServerApis, ServerApiLoaded, Update |
| XblSandboxHelper | class |  | Platform.XBL/XblSandboxHelper.cs:6 | 64 | методы: RefreshSandboxId, SandboxIdToMatchmakingGroup, SandboxIdToDLCEnvironment |
| XblXuidMapper | class |  | Platform.XBL/XblXuidMapper.cs:8 | 535 | методы: Enable, GetXuid, SetXuid, ResolveUserIdentifiers, ResolveXuids |
| XblXuidMapper.UserIdentifierMappedHandler | delegate |  | Platform.XBL/XblXuidMapper.cs:12 | 1 | delegate: public delegate void UserIdentifierMappedHandler(ulong xuid, PlatformUserIdentifierAbs use |
| XblXuidMapper.XuidMappedHandler | delegate |  | Platform.XBL/XblXuidMapper.cs:10 | 1 | delegate: public delegate void XuidMappedHandler(IReadOnlyCollection<PlatformUserIdentifierAbs> user |
| XblXuidMapper.XuidState | class |  | Platform.XBL/XblXuidMapper.cs:14 | 7 |  |
| XuidResolveRequest | class |  | Platform.XBL/XuidResolveRequest.cs:3 | 13 |  |
