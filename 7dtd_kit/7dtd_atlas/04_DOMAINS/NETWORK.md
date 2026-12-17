# Домен NETWORK: Сетевые пакеты и соединения

Типов (с вложенными): 252; верхнего уровня: 211; файлов: 211; строк кода ≈ 19741.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **ConnectionManager** (`ConnectionManager.cs:11`, 933 LOC) — Подключения клиент/сервер (IsServer/IsClient), SendToServer, SendPackage
- **NetPackageManager** (`NetPackageManager.cs:6`, 324 LOC) — Реестр пакетов: все подклассы NetPackage находятся рефлексией (в т.ч. из DLL модов), сервер присылает клиенту таблицу id↔имя (NetPackagePackageIds)
- **ClientInfo** (`ClientInfo.cs:6`, 117 LOC) — Клиент на сервере: id, ip, SendPackage
- **NetPackage** (`NetPackage.cs:4`, 106 LOC) — База сетевых пакетов: read/write/ProcessPackage(World,GameManager), Channel, Compress, AllowedBeforeAuth

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| ClientInfo | class | IEquatable<ClientInfo> | ClientInfo.cs:6 | 117 | Клиент на сервере: id, ip, SendPackage |
| ClientInfo.EDeviceType | enum |  | ClientInfo.cs:8 | 9 | enum (6): Linux, Mac, Windows, PlayStation, Xbox, Unknown |
| ClientInfoCollection | class |  | ClientInfoCollection.cs:5 | 176 | методы: Add, Clear, Contains, Remove, ForClientNumber |
| ConnectionManager | class | SingletonMonoBehaviour<ConnectionManager> | ConnectionManager.cs:11 | 933 | Подключения клиент/сервер (IsServer/IsClient), SendToServer, SendPackage |
| ConnectionManager.ClientConnectionAction | delegate |  | ConnectionManager.cs:13 | 1 | delegate: public delegate void ClientConnectionAction(ClientInfo _clientInfo) |
| DynamicMeshServerData | class | NetPackage | DynamicMeshServerData.cs:1 | 13 | методы: Prechecks |
| INetConnection | interface |  | INetConnection.cs:3 | 22 | интерфейс: Disconnect, IsDisconnected, GetPackages, AddToSendQueue |
| INetworkClient | interface |  | INetworkClient.cs:3 | 24 | интерфейс: Update, LateUpdate, Connect, Disconnect |
| INetworkServer | interface |  | INetworkServer.cs:3 | 38 | интерфейс: Update, LateUpdate, StartServer, SetServerPassword |
| LockManager | class |  | LockManager.cs:5 | 752 | методы: Init, Update, IsLockedByLocalPlayer, IsLockedServer, LockRequestLocal |
| LockManager.LockEntry | struct | IEquatable<LockEntry> | LockManager.cs:7 | 40 | методы: Equals, GetHashCode, Equals |
| NetConnectionAbs | class | INetConnection | NetConnectionAbs.cs:7 | 242 | методы: SetEncryptionModule, Disconnect, IsDisconnected, GetPackages, AddToSendQueue |
| NetConnectionSimple | class | NetConnectionAbs | NetConnectionSimple.cs:8 | 648 | методы: Disconnect, AddToSendQueue, FlushSendQueue, AppendToReaderStream |
| NetConnectionSimple.RecvBuffer | struct |  | NetConnectionSimple.cs:10 | 7 |  |
| NetConnectionStatistics | class |  | NetConnectionStatistics.cs:4 | 120 | методы: RegisterReceivedPackage, RegisterReceivedData, RegisterSentData, RegisterSentPackage, GetPackageTypes |
| NetConnectionSteam | class | NetConnectionAbs | NetConnectionSteam.cs:7 | 269 | методы: Disconnect, AddToSendQueue, AppendToReaderStream |
| NetPackage | class |  | NetPackage.cs:4 | 106 | База сетевых пакетов: read/write/ProcessPackage(World,GameManager), Channel, Compress, AllowedBeforeAuth |
| NetPackageAddRemoveBuff | class | NetPackage | NetPackageAddRemoveBuff.cs:3 | 83 | сетевой пакет AddRemoveBuff |
| NetPackageAllyRequest | class | NetPackage | NetPackageAllyRequest.cs:3 | 42 | сетевой пакет AllyRequest |
| NetPackageAllyResponse | class | NetPackage | NetPackageAllyResponse.cs:3 | 54 | сетевой пакет AllyResponse |
| NetPackageAnimateBlock | class | NetPackage | NetPackageAnimateBlock.cs:5 | 133 | сетевой пакет AnimateBlock |
| NetPackageAudioPlayInHead | class | NetPackage | NetPackageAudioPlayInHead.cs:4 | 39 | сетевой пакет AudioPlayInHead |
| NetPackageAuthConfirmation | class | NetPackage | NetPackageAuthConfirmation.cs:3 | 33 | сетевой пакет AuthConfirmation |
| NetPackageAuthState | class | NetPackage | NetPackageAuthState.cs:4 | 43 | сетевой пакет AuthState |
| NetPackageBag | class | NetPackage | NetPackageBag.cs:3 | 62 | сетевой пакет Bag |
| NetPackageBiomeIntensity | class | NetPackage | NetPackageBiomeIntensity.cs:3 | 32 | сетевой пакет BiomeIntensity |
| NetPackageBlockLimitTracking | class | NetPackage | NetPackageBlockLimitTracking.cs:4 | 48 | сетевой пакет BlockLimitTracking |
| NetPackageBlockTrigger | class | NetPackage | NetPackageBlockTrigger.cs:3 | 40 | сетевой пакет BlockTrigger |
| NetPackageBloodmoonMusic | class | NetPackage | NetPackageBloodmoonMusic.cs:3 | 33 | сетевой пакет BloodmoonMusic |
| NetPackageBossEvent | class | NetPackage | NetPackageBossEvent.cs:4 | 131 | сетевой пакет BossEvent |
| NetPackageBossEvent.BossEventTypes | enum |  | NetPackageBossEvent.cs:7 | 9 | enum (6): RequestGroups, AddGroup, UpdateGroupType, RemoveGroup, RemoveMinion, RequestStats |
| NetPackageChat | class | NetPackage | NetPackageChat.cs:4 | 83 | сетевой пакет Chat |
| NetPackageChunk | class | NetPackage | NetPackageChunk.cs:5 | 145 | сетевой пакет Chunk |
| NetPackageChunkClusterInfo | class | NetPackage | NetPackageChunkClusterInfo.cs:4 | 56 | сетевой пакет ChunkClusterInfo |
| NetPackageChunkRemove | class | NetPackage | NetPackageChunkRemove.cs:3 | 35 | сетевой пакет ChunkRemove |
| NetPackageChunkRemoveAll | class | NetPackage | NetPackageChunkRemoveAll.cs:3 | 24 | сетевой пакет ChunkRemoveAll |
| NetPackageClientInfo | class | NetPackage | NetPackageClientInfo.cs:4 | 99 | сетевой пакет ClientInfo |
| NetPackageCloseAllWindows | class | NetPackage | NetPackageCloseAllWindows.cs:3 | 37 | сетевой пакет CloseAllWindows |
| NetPackageConfigFile | class | NetPackage | NetPackageConfigFile.cs:3 | 47 | сетевой пакет ConfigFile |
| NetPackageConfirmSpawnEntity | class | NetPackage | NetPackageConfirmSpawnEntity.cs:4 | 50 | сетевой пакет ConfirmSpawnEntity |
| NetPackageConsoleCmdClient | class | NetPackage | NetPackageConsoleCmdClient.cs:4 | 62 | сетевой пакет ConsoleCmdClient |
| NetPackageConsoleCmdServer | class | NetPackage | NetPackageConsoleCmdServer.cs:3 | 33 | сетевой пакет ConsoleCmdServer |
| NetPackageDamageEntity | class | NetPackage | NetPackageDamageEntity.cs:4 | 283 | сетевой пакет DamageEntity |
| NetPackageDebug | class | NetPackage | NetPackageDebug.cs:3 | 78 | сетевой пакет Debug |
| NetPackageDebug.Type | enum |  | NetPackageDebug.cs:6 | 8 | enum (5): AILatency, AILatencyClientOff, AINameInfo, AINameInfoClientOff, AINameInfoServerToggle |
| NetPackageDecoResetWorldChunk | class | NetPackage | NetPackageDecoResetWorldChunk.cs:3 | 47 | сетевой пакет DecoResetWorldChunk |
| NetPackageDecoResetWorldRect | class | NetPackage | NetPackageDecoResetWorldRect.cs:4 | 54 | сетевой пакет DecoResetWorldRect |
| NetPackageDecoUpdate | class | NetPackage | NetPackageDecoUpdate.cs:5 | 67 | сетевой пакет DecoUpdate |
| NetPackageDeleteChunkData | class | NetPackage | NetPackageDeleteChunkData.cs:4 | 48 | сетевой пакет DeleteChunkData |
| NetPackageDirection | enum |  | NetPackageDirection.cs:1 | 6 | enum (3): Both, ToServer, ToClient |
| NetPackageDiscordIdMappings | class | NetPackage | NetPackageDiscordIdMappings.cs:4 | 116 | сетевой пакет DiscordIdMappings |
| NetPackageDiscordLobbySecret | class | NetPackage | NetPackageDiscordLobbySecret.cs:3 | 36 | сетевой пакет DiscordLobbySecret |
| NetPackageDroneRecoveryRequest | class | NetPackage | NetPackageDroneRecoveryRequest.cs:3 | 45 | сетевой пакет DroneRecoveryRequest |
| NetPackageDroneRecoveryResponse | class | NetPackage | NetPackageDroneRecoveryResponse.cs:3 | 48 | сетевой пакет DroneRecoveryResponse |
| NetPackageDropItemsContainer | class | NetPackage | NetPackageDropItemsContainer.cs:4 | 52 | сетевой пакет DropItemsContainer |
| NetPackageDynamicClientArrive | class | NetPackage | NetPackageDynamicClientArrive.cs:4 | 59 | сетевой пакет DynamicClientArrive |
| NetPackageDynamicMesh | class | DynamicMeshServerData, IMemoryPoolableObject | NetPackageDynamicMesh.cs:5 | 186 | сетевой пакет DynamicMesh |
| NetPackageEAC | class | NetPackage | NetPackageEAC.cs:5 | 47 | сетевой пакет EAC |
| NetPackageEditorAddVolumeFromClient | class | NetPackage | NetPackageEditorAddVolumeFromClient.cs:4 | 81 | сетевой пакет EditorAddVolumeFromClient |
| NetPackageEditorAddVolumeFromClient.EAddType | enum |  | NetPackageEditorAddVolumeFromClient.cs:7 | 5 | enum (2): New, Clone |
| NetPackageEditorPrefabInstance | class | NetPackage | NetPackageEditorPrefabInstance.cs:4 | 101 | сетевой пакет EditorPrefabInstance |
| NetPackageEditorPrefabInstance.EChangeType | enum |  | NetPackageEditorPrefabInstance.cs:7 | 6 | enum (3): Added, Changed, Removed |
| NetPackageEditorUpdateVolume | class | NetPackage | NetPackageEditorUpdateVolume.cs:5 | 76 | сетевой пакет EditorUpdateVolume |
| NetPackageEditorUpdateVolume.EChangeType | enum |  | NetPackageEditorUpdateVolume.cs:8 | 5 | enum (2): Added, Changed |
| NetPackageEmitSmell | class | NetPackage | NetPackageEmitSmell.cs:3 | 35 | сетевой пакет EmitSmell |
| NetPackageEncryptionPublicKey | class | NetPackage | NetPackageEncryptionPublicKey.cs:3 | 46 | сетевой пакет EncryptionPublicKey |
| NetPackageEncryptionRequest | class | NetPackage | NetPackageEncryptionRequest.cs:3 | 19 | сетевой пакет EncryptionRequest |
| NetPackageEncryptionSharedKey | class | NetPackage | NetPackageEncryptionSharedKey.cs:3 | 40 | сетевой пакет EncryptionSharedKey |
| NetPackageEntityAddExpClient | class | NetPackage | NetPackageEntityAddExpClient.cs:3 | 73 | сетевой пакет EntityAddExpClient |
| NetPackageEntityAddExpServer | class | NetPackageEntityAddExpClient | NetPackageEntityAddExpServer.cs:3 | 23 | сетевой пакет EntityAddExpServer |
| NetPackageEntityAddScoreClient | class | NetPackage | NetPackageEntityAddScoreClient.cs:3 | 61 | сетевой пакет EntityAddScoreClient |
| NetPackageEntityAddScoreServer | class | NetPackageEntityAddScoreClient | NetPackageEntityAddScoreServer.cs:3 | 16 | сетевой пакет EntityAddScoreServer |
| NetPackageEntityAddVelocity | class | NetPackage | NetPackageEntityAddVelocity.cs:4 | 34 | сетевой пакет EntityAddVelocity |
| NetPackageEntityAliveFlags | class | NetPackageEntityTargeted | NetPackageEntityAliveFlags.cs:3 | 106 | сетевой пакет EntityAliveFlags |
| NetPackageEntityAnimationData | class | NetPackageEntityTargeted, IMemoryPoolableObject | NetPackageEntityAnimationData.cs:5 | 81 | сетевой пакет EntityAnimationData |
| NetPackageEntityAttach | class | NetPackage | NetPackageEntityAttach.cs:3 | 93 | сетевой пакет EntityAttach |
| NetPackageEntityAttach.AttachType | enum | byte | NetPackageEntityAttach.cs:6 | 7 | enum (4): AttachServer, AttachClient, DetachServer, DetachClient |
| NetPackageEntityAwardKillServer | class | NetPackage | NetPackageEntityAwardKillServer.cs:3 | 37 | сетевой пакет EntityAwardKillServer |
| NetPackageEntityCollect | class | NetPackage | NetPackageEntityCollect.cs:3 | 50 | сетевой пакет EntityCollect |
| NetPackageEntityLookAt | class | NetPackageEntityTargeted | NetPackageEntityLookAt.cs:4 | 40 | сетевой пакет EntityLookAt |
| NetPackageEntityMapMarkerRemove | class | NetPackage | NetPackageEntityMapMarkerRemove.cs:4 | 84 | сетевой пакет EntityMapMarkerRemove |
| NetPackageEntityMapMarkerRemove.RemoveByTypes | enum |  | NetPackageEntityMapMarkerRemove.cs:7 | 6 | enum (2): EntityID, Position |
| NetPackageEntityPhysics | class | NetPackage | NetPackageEntityPhysics.cs:4 | 136 | сетевой пакет EntityPhysics |
| NetPackageEntityPosAndRot | class | NetPackageEntityTargeted | NetPackageEntityPosAndRot.cs:4 | 97 | сетевой пакет EntityPosAndRot |
| NetPackageEntityPrimeDetonator | class | NetPackage | NetPackageEntityPrimeDetonator.cs:3 | 41 | сетевой пакет EntityPrimeDetonator |
| NetPackageEntityRagdoll | class | NetPackage | NetPackageEntityRagdoll.cs:4 | 133 | сетевой пакет EntityRagdoll |
| NetPackageEntityRelPosAndRot | class | NetPackageEntityRotation | NetPackageEntityRelPosAndRot.cs:4 | 70 | сетевой пакет EntityRelPosAndRot |
| NetPackageEntityRemove | class | NetPackageEntityTargeted | NetPackageEntityRemove.cs:3 | 39 | сетевой пакет EntityRemove |
| NetPackageEntityRotation | class | NetPackageEntityTargeted | NetPackageEntityRotation.cs:4 | 80 | сетевой пакет EntityRotation |
| NetPackageEntitySetPartActive | class | NetPackage | NetPackageEntitySetPartActive.cs:3 | 55 | сетевой пакет EntitySetPartActive |
| NetPackageEntitySetSkillLevelClient | class | NetPackage | NetPackageEntitySetSkillLevelClient.cs:3 | 49 | сетевой пакет EntitySetSkillLevelClient |
| NetPackageEntitySetSkillLevelServer | class | NetPackageEntitySetSkillLevelClient | NetPackageEntitySetSkillLevelServer.cs:3 | 23 | сетевой пакет EntitySetSkillLevelServer |
| NetPackageEntitySpawn | class | NetPackageEntityTargeted | NetPackageEntitySpawn.cs:4 | 51 | сетевой пакет EntitySpawn |
| NetPackageEntitySpawnResponse | class | NetPackage | NetPackageEntitySpawnResponse.cs:3 | 69 | сетевой пакет EntitySpawnResponse |
| NetPackageEntitySpeeds | class | NetPackageEntityTargeted | NetPackageEntitySpeeds.cs:3 | 58 | сетевой пакет EntitySpeeds |
| NetPackageEntityStatChanged | class | NetPackageEntityTargeted | NetPackageEntityStatChanged.cs:3 | 102 | сетевой пакет EntityStatChanged |
| NetPackageEntityStatChanged.EnumStat | enum |  | NetPackageEntityStatChanged.cs:6 | 12 | enum (9): Health, Stamina, Sickness, Gassiness, SpeedModifier, Wellness… |
| NetPackageEntityStatsBuff | class | NetPackage | NetPackageEntityStatsBuff.cs:3 | 69 | сетевой пакет EntityStatsBuff |
| NetPackageEntityStealth | class | NetPackage | NetPackageEntityStealth.cs:3 | 105 | сетевой пакет EntityStealth |
| NetPackageEntityTargeted | class | NetPackage | NetPackageEntityTargeted.cs:3 | 50 | сетевой пакет EntityTargeted |
| NetPackageEntityTeleport | class | NetPackageEntityPosAndRot | NetPackageEntityTeleport.cs:3 | 30 | сетевой пакет EntityTeleport |
| NetPackageEntityVelocity | class | NetPackageEntityTargeted | NetPackageEntityVelocity.cs:4 | 86 | сетевой пакет EntityVelocity |
| NetPackageEntityWaypointList | class | NetPackage | NetPackageEntityWaypointList.cs:5 | 55 | сетевой пакет EntityWaypointList |
| NetPackageEntry | class |  | NetPackageEntry.cs:3 | 9 | сетевой пакет Entry |
| NetPackageEventPrefab | class | NetPackage | NetPackageEventPrefab.cs:3 | 57 | сетевой пакет EventPrefab |
| NetPackageEventPrefab.Operation | enum |  | NetPackageEventPrefab.cs:6 | 5 | enum (2): Add, Remove |
| NetPackageExplosionClient | class | NetPackage | NetPackageExplosionClient.cs:5 | 84 | сетевой пакет ExplosionClient |
| NetPackageExplosionInitiate | class | NetPackage | NetPackageExplosionInitiate.cs:4 | 83 | сетевой пакет ExplosionInitiate |
| NetPackageGameEventRequest | class | NetPackage | NetPackageGameEventRequest.cs:5 | 144 | сетевой пакет GameEventRequest |
| NetPackageGameEventResponse | class | NetPackage | NetPackageGameEventResponse.cs:4 | 231 | сетевой пакет GameEventResponse |
| NetPackageGameEventResponse.ResponseTypes | enum |  | NetPackageGameEventResponse.cs:7 | 17 | enum (14): Denied, Approved, TwitchPartyActionApproved, TwitchRefundNeeded, TwitchSetOwner, EntitySpawned… |
| NetPackageGameMessage | class | NetPackage | NetPackageGameMessage.cs:3 | 50 | сетевой пакет GameMessage |
| NetPackageGameStats | class | NetPackage | NetPackageGameStats.cs:4 | 63 | сетевой пакет GameStats |
| NetPackageHoldingItem | class | NetPackage | NetPackageHoldingItem.cs:3 | 52 | сетевой пакет HoldingItem |
| NetPackageHordeEvent | class | NetPackage | NetPackageHordeEvent.cs:4 | 52 | сетевой пакет HordeEvent |
| NetPackageIdMapping | class | NetPackage | NetPackageIdMapping.cs:3 | 40 | сетевой пакет IdMapping |
| NetPackageInfo | class |  | NetPackageInfo.cs:3 | 7 | сетевой пакет Info |
| NetPackageInventoryKeepOpen | class | NetPackage | NetPackageInventoryKeepOpen.cs:3 | 19 | сетевой пакет InventoryKeepOpen |
| NetPackageItemActionEffects | class | NetPackage | NetPackageItemActionEffects.cs:4 | 87 | сетевой пакет ItemActionEffects |
| NetPackageItemDrop | class | NetPackage | NetPackageItemDrop.cs:4 | 73 | сетевой пакет ItemDrop |
| NetPackageItemReload | class | NetPackage | NetPackageItemReload.cs:3 | 38 | сетевой пакет ItemReload |
| NetPackageKeyExchangeComplete | class | NetPackage | NetPackageKeyExchangeComplete.cs:3 | 30 | сетевой пакет KeyExchangeComplete |
| NetPackageLandClaimRepair | class | NetPackage | NetPackageLandClaimRepair.cs:4 | 54 | сетевой пакет LandClaimRepair |
| NetPackageLobbyJoin | class | NetPackage | NetPackageLobbyJoin.cs:4 | 53 | сетевой пакет LobbyJoin |
| NetPackageLobbyRegisterClient | class | NetPackage | NetPackageLobbyRegisterClient.cs:4 | 46 | сетевой пакет LobbyRegisterClient |
| NetPackageLocalization | class | NetPackage | NetPackageLocalization.cs:9 | 170 | сетевой пакет Localization |
| NetPackageLockTarget | class | NetPackage, IMemoryPoolableObject | NetPackageLockTarget.cs:3 | 59 | сетевой пакет LockTarget |
| NetPackageLogger | class |  | NetPackageLogger.cs:5 | 66 | сетевой пакет Logger |
| NetPackageManager | class |  | NetPackageManager.cs:6 | 324 | Реестр пакетов: все подклассы NetPackage находятся рефлексией (в т.ч. из DLL модов), сервер присылает клиенту таблицу id↔имя (NetPackagePackageIds) |
| NetPackageManager.IPackageInformation | interface |  | NetPackageManager.cs:8 | 9 | интерфейс: GetRawPackage, FreePackage, GetStats |
| NetPackageManager.NetPackageInformation | class | IPackageInformation | NetPackageManager.cs:18 | 151 | сетевой пакет Information |
| NetPackageManager.UnknownNetPackageException | class | Exception | NetPackageManager.cs:170 | 7 |  |
| NetPackageMapChunks | class | NetPackage | NetPackageMapChunks.cs:4 | 91 | сетевой пакет MapChunks |
| NetPackageMapPosition | class | NetPackage | NetPackageMapPosition.cs:3 | 43 | сетевой пакет MapPosition |
| NetPackageMeasure | class |  | NetPackageMeasure.cs:5 | 43 | сетевой пакет Measure |
| NetPackageMeasure.Sample | struct |  | NetPackageMeasure.cs:7 | 6 |  |
| NetPackageMetrics | class |  | NetPackageMetrics.cs:5 | 341 | сетевой пакет Metrics |
| NetPackageMinEventFire | class | NetPackage | NetPackageMinEventFire.cs:3 | 97 | сетевой пакет MinEventFire |
| NetPackageMinEventFire.EventPackageTypes | enum |  | NetPackageMinEventFire.cs:6 | 5 | enum (2): ItemEvent, BlockEvent |
| NetPackageModifyCVar | class | NetPackage | NetPackageModifyCVar.cs:3 | 53 | сетевой пакет ModifyCVar |
| NetPackageNavObject | class | NetPackage | NetPackageNavObject.cs:4 | 120 | сетевой пакет NavObject |
| NetPackageNetMetrics | class | NetPackage | NetPackageNetMetrics.cs:3 | 80 | сетевой пакет NetMetrics |
| NetPackageNPCQuestList | class | NetPackage | NetPackageNPCQuestList.cs:6 | 279 | сетевой пакет NPCQuestList |
| NetPackageNPCQuestList.NPCQuestEventTypes | enum |  | NetPackageNPCQuestList.cs:9 | 9 | enum (5): FetchList, RemoveQuest, ResetQuests, AddUsedPOI, ClearUsedPOI |
| NetPackageNPCQuestList.QuestPacketEntry | struct |  | NetPackageNPCQuestList.cs:19 | 30 | методы: read, write |
| NetPackageOwnedEntitySync | class | NetPackage | NetPackageOwnedEntitySync.cs:3 | 66 | сетевой пакет OwnedEntitySync |
| NetPackageOwnedEntitySync.SyncType | enum | byte | NetPackageOwnedEntitySync.cs:6 | 5 | enum (2): Remove, Add |
| NetPackagePackageIds | class | NetPackage | NetPackagePackageIds.cs:5 | 122 | сетевой пакет PackageIds |
| NetPackageParticleEffect | class | NetPackage | NetPackageParticleEffect.cs:3 | 57 | сетевой пакет ParticleEffect |
| NetPackagePartyActions | class | NetPackage | NetPackagePartyActions.cs:3 | 148 | сетевой пакет PartyActions |
| NetPackagePartyActions.PartyActions | enum |  | NetPackagePartyActions.cs:6 | 11 | enum (8): SendInvite, AcceptInvite, ChangeLead, LeaveParty, KickFromParty, Disconnected… |
| NetPackagePartyData | class | NetPackage | NetPackagePartyData.cs:4 | 179 | сетевой пакет PartyData |
| NetPackagePartyData.PartyActions | enum |  | NetPackagePartyData.cs:7 | 11 | enum (8): SendInvite, AcceptInvite, ChangeLead, LeaveParty, KickFromParty, Disconnected… |
| NetPackagePartyQuestChange | class | NetPackage | NetPackagePartyQuestChange.cs:4 | 113 | сетевой пакет PartyQuestChange |
| NetPackagePersistentPlayerPositions | class | NetPackage | NetPackagePersistentPlayerPositions.cs:4 | 63 | сетевой пакет PersistentPlayerPositions |
| NetPackagePersistentPlayerState | class | NetPackage | NetPackagePersistentPlayerState.cs:3 | 36 | сетевой пакет PersistentPlayerState |
| NetPackagePickupBlock | class | NetPackage | NetPackagePickupBlock.cs:3 | 56 | сетевой пакет PickupBlock |
| NetPackagePlayerData | class | NetPackage | NetPackagePlayerData.cs:3 | 38 | сетевой пакет PlayerData |
| NetPackagePlayerDenied | class | NetPackage | NetPackagePlayerDenied.cs:4 | 54 | сетевой пакет PlayerDenied |
| NetPackagePlayerDisconnect | class | NetPackagePlayerData | NetPackagePlayerDisconnect.cs:3 | 17 | сетевой пакет PlayerDisconnect |
| NetPackagePlayerEquipment | class | NetPackageEntityTargeted | NetPackagePlayerEquipment.cs:4 | 51 | сетевой пакет PlayerEquipment |
| NetPackagePlayerId | class | NetPackage | NetPackagePlayerId.cs:3 | 49 | сетевой пакет PlayerId |
| NetPackagePlayerInventory | class | NetPackage | NetPackagePlayerInventory.cs:4 | 118 | сетевой пакет PlayerInventory |
| NetPackagePlayerInventoryForAI | class | NetPackage | NetPackagePlayerInventoryForAI.cs:4 | 74 | сетевой пакет PlayerInventoryForAI |
| NetPackagePlayerLaserSight | class | NetPackage | NetPackagePlayerLaserSight.cs:4 | 56 | сетевой пакет PlayerLaserSight |
| NetPackagePlayerLogin | class | NetPackage | NetPackagePlayerLogin.cs:3 | 66 | сетевой пакет PlayerLogin |
| NetPackagePlayerLoginAnswer | class | NetPackage | NetPackagePlayerLoginAnswer.cs:5 | 77 | сетевой пакет PlayerLoginAnswer |
| NetPackagePlayerQuestPositions | class | NetPackage | NetPackagePlayerQuestPositions.cs:4 | 53 | сетевой пакет PlayerQuestPositions |
| NetPackagePlayerSetBackpackPosition | class | NetPackage | NetPackagePlayerSetBackpackPosition.cs:4 | 60 | сетевой пакет PlayerSetBackpackPosition |
| NetPackagePlayerSpawnedInWorld | class | NetPackage | NetPackagePlayerSpawnedInWorld.cs:3 | 49 | сетевой пакет PlayerSpawnedInWorld |
| NetPackagePlayerStats | class | NetPackageEntityTargeted | NetPackagePlayerStats.cs:3 | 56 | сетевой пакет PlayerStats |
| NetPackagePlayerTwitchStats | class | NetPackageEntityTargeted | NetPackagePlayerTwitchStats.cs:4 | 73 | сетевой пакет PlayerTwitchStats |
| NetPackagePlayerVendingMachine | class | NetPackage | NetPackagePlayerVendingMachine.cs:3 | 50 | сетевой пакет PlayerVendingMachine |
| NetPackagePOIMetadataRequest | class | NetPackage | NetPackagePOIMetadataRequest.cs:3 | 24 | сетевой пакет POIMetadataRequest |
| NetPackagePOIMetadataResponse | class | NetPackage | NetPackagePOIMetadataResponse.cs:4 | 51 | сетевой пакет POIMetadataResponse |
| NetPackagePOIWaypoint | class | NetPackage | NetPackagePOIWaypoint.cs:3 | 92 | сетевой пакет POIWaypoint |
| NetPackagePOIWaypoint.OperationType | enum | byte | NetPackagePOIWaypoint.cs:6 | 6 | enum (3): TrySet, Remove, ClearAll |
| NetPackageQuestEntitySpawn | class | NetPackage | NetPackageQuestEntitySpawn.cs:3 | 61 | сетевой пакет QuestEntitySpawn |
| NetPackageQuestEvent | class | NetPackage | NetPackageQuestEvent.cs:5 | 498 | сетевой пакет QuestEvent |
| NetPackageQuestEvent.QuestEventTypes | enum |  | NetPackageQuestEvent.cs:8 | 20 | enum (17): TryRallyMarker, ConfirmRallyMarker, RallyMarkerActivated, RallyMarkerLocked, RallyMarker_PlayerLocked, RallyMarker_BedrollLocked… |
| NetPackageQuestGotoPoint | class | NetPackage | NetPackageQuestGotoPoint.cs:4 | 142 | сетевой пакет QuestGotoPoint |
| NetPackageQuestGotoPoint.QuestGotoTypes | enum |  | NetPackageQuestGotoPoint.cs:7 | 6 | enum (3): Trader, Closest, RandomPOI |
| NetPackageQuestObjectiveUpdate | class | NetPackage | NetPackageQuestObjectiveUpdate.cs:3 | 177 | сетевой пакет QuestObjectiveUpdate |
| NetPackageQuestObjectiveUpdate.QuestObjectiveEventTypes | enum |  | NetPackageQuestObjectiveUpdate.cs:6 | 6 | enum (3): TreasureRadiusBreak, TreasureComplete, BlockActivated |
| NetPackageQuestTreasurePoint | class | NetPackage | NetPackageQuestTreasurePoint.cs:4 | 197 | сетевой пакет QuestTreasurePoint |
| NetPackageQuestTreasurePoint.QuestPointActions | enum |  | NetPackageQuestTreasurePoint.cs:7 | 8 | enum (4): GetGotoPoint, GetTreasurePoint, UpdateTreasurePoint, UpdateBlocksPerReduction |
| NetPackageRangeCheckDamageEntity | class | NetPackage | NetPackageRangeCheckDamageEntity.cs:5 | 224 | сетевой пакет RangeCheckDamageEntity |
| NetPackageRegionMetaData | class | DynamicMeshServerData | NetPackageRegionMetaData.cs:4 | 68 | сетевой пакет RegionMetaData |
| NetPackageRequestToEnterGame | class | NetPackage | NetPackageRequestToEnterGame.cs:3 | 19 | сетевой пакет RequestToEnterGame |
| NetPackageRequestToSpawnEntity | class | NetPackage | NetPackageRequestToSpawnEntity.cs:3 | 31 | сетевой пакет RequestToSpawnEntity |
| NetPackageRequestToSpawnPlayer | class | NetPackage | NetPackageRequestToSpawnPlayer.cs:3 | 42 | сетевой пакет RequestToSpawnPlayer |
| NetPackageSetAttackTarget | class | NetPackageEntityTargeted | NetPackageSetAttackTarget.cs:3 | 38 | сетевой пакет SetAttackTarget |
| NetPackageSetBlock | class | NetPackage | NetPackageSetBlock.cs:4 | 62 | сетевой пакет SetBlock |
| NetPackageSetBlockResponse | class | NetPackage | NetPackageSetBlockResponse.cs:3 | 35 | сетевой пакет SetBlockResponse |
| NetPackageSetBlockTexture | class | NetPackage, IMemoryPoolableObject | NetPackageSetBlockTexture.cs:3 | 73 | сетевой пакет SetBlockTexture |
| NetPackageSetProp | class | NetPackage | NetPackageSetProp.cs:4 | 60 | сетевой пакет SetProp |
| NetPackageSharedPartyKill | class | NetPackage | NetPackageSharedPartyKill.cs:3 | 60 | сетевой пакет SharedPartyKill |
| NetPackageSharedQuest | class | NetPackage | NetPackageSharedQuest.cs:5 | 315 | сетевой пакет SharedQuest |
| NetPackageSharedQuest.SharedQuestData | class |  | NetPackageSharedQuest.cs:8 | 118 | методы: read, write |
| NetPackageSharedQuest.SharedQuestData.SharedQuestEvents | enum |  | NetPackageSharedQuest.cs:10 | 7 | enum (4): ShareQuest, RemoveQuest, AddSharedMember, RemoveSharedMember |
| NetPackageShowToolbeltMessage | class | NetPackage | NetPackageShowToolbeltMessage.cs:3 | 39 | сетевой пакет ShowToolbeltMessage |
| NetPackageSignDataRequest | class | NetPackage | NetPackageSignDataRequest.cs:3 | 19 | сетевой пакет SignDataRequest |
| NetPackageSignDataResponse | class | NetPackage | NetPackageSignDataResponse.cs:3 | 52 | сетевой пакет SignDataResponse |
| NetPackageSignDelete | class | NetPackage | NetPackageSignDelete.cs:3 | 63 | сетевой пакет SignDelete |
| NetPackageSimpleChat | class | NetPackage | NetPackageSimpleChat.cs:4 | 92 | сетевой пакет SimpleChat |
| NetPackageSimpleRPC | class | NetPackage | NetPackageSimpleRPC.cs:3 | 35 | сетевой пакет SimpleRPC |
| NetPackageSingleSignData | class | NetPackage | NetPackageSingleSignData.cs:3 | 57 | сетевой пакет SingleSignData |
| NetPackageSleeperPassiveChange | class | NetPackageEntityTargeted | NetPackageSleeperPassiveChange.cs:3 | 23 | сетевой пакет SleeperPassiveChange |
| NetPackageSleeperPose | class | NetPackage | NetPackageSleeperPose.cs:3 | 41 | сетевой пакет SleeperPose |
| NetPackageSleeperWakeup | class | NetPackage | NetPackageSleeperWakeup.cs:3 | 37 | сетевой пакет SleeperWakeup |
| NetPackageSoundAtPosition | class | NetPackage | NetPackageSoundAtPosition.cs:4 | 66 | сетевой пакет SoundAtPosition |
| NetPackageTeleportPlayer | class | NetPackage | NetPackageTeleportPlayer.cs:4 | 66 | сетевой пакет TeleportPlayer |
| NetPackageTileEntity | class | NetPackage | NetPackageTileEntity.cs:4 | 104 | сетевой пакет TileEntity |
| NetPackageTraderData | class | NetPackage | NetPackageTraderData.cs:3 | 114 | сетевой пакет TraderData |
| NetPackageTurretSpawn | class | NetPackage | NetPackageTurretSpawn.cs:4 | 104 | сетевой пакет TurretSpawn |
| NetPackageTurretSync | class | NetPackage | NetPackageTurretSync.cs:3 | 54 | сетевой пакет TurretSync |
| NetPackageTwitchAccess | class | NetPackage | NetPackageTwitchAccess.cs:5 | 49 | сетевой пакет TwitchAccess |
| NetPackageTwitchVoteScheduling | class | NetPackage | NetPackageTwitchVoteScheduling.cs:4 | 32 | сетевой пакет TwitchVoteScheduling |
| NetPackageVehicleCount | class | NetPackage | NetPackageVehicleCount.cs:3 | 39 | сетевой пакет VehicleCount |
| NetPackageVehicleDataSync | class | NetPackage | NetPackageVehicleDataSync.cs:4 | 89 | сетевой пакет VehicleDataSync |
| NetPackageVehiclePositions | class | NetPackage | NetPackageVehiclePositions.cs:5 | 42 | сетевой пакет VehiclePositions |
| NetPackageVehicleSpawn | class | NetPackage | NetPackageVehicleSpawn.cs:4 | 70 | сетевой пакет VehicleSpawn |
| NetPackageWallVolume | class | NetPackage | NetPackageWallVolume.cs:3 | 39 | сетевой пакет WallVolume |
| NetPackageWallVolumeRemove | class | NetPackage | NetPackageWallVolumeRemove.cs:3 | 33 | сетевой пакет WallVolumeRemove |
| NetPackageWaterSet | class | NetPackage | NetPackageWaterSet.cs:4 | 115 | сетевой пакет WaterSet |
| NetPackageWaterSet.WaterSetInfo | struct |  | NetPackageWaterSet.cs:7 | 24 | методы: Read, Write, GetLength |
| NetPackageWaterSimChunkUpdate | class | NetPackage, IMemoryPoolableObject | NetPackageWaterSimChunkUpdate.cs:3 | 127 | сетевой пакет WaterSimChunkUpdate |
| NetPackageWaypoint | class | NetPackage | NetPackageWaypoint.cs:3 | 52 | сетевой пакет Waypoint |
| NetPackageWeather | class | NetPackage | NetPackageWeather.cs:3 | 75 | сетевой пакет Weather |
| NetPackageWireActions | class | NetPackage | NetPackageWireActions.cs:4 | 165 | сетевой пакет WireActions |
| NetPackageWireActions.WireActions | enum |  | NetPackageWireActions.cs:7 | 6 | enum (3): SetParent, RemoveParent, SendWires |
| NetPackageWireToolActions | class | NetPackage | NetPackageWireToolActions.cs:4 | 114 | сетевой пакет WireToolActions |
| NetPackageWireToolActions.WireActions | enum |  | NetPackageWireToolActions.cs:7 | 5 | enum (2): AddWire, RemoveWire |
| NetPackageWorldAreas | class | NetPackage | NetPackageWorldAreas.cs:4 | 45 | сетевой пакет WorldAreas |
| NetPackageWorldFolder | class | NetPackage | NetPackageWorldFolder.cs:9 | 449 | сетевой пакет WorldFolder |
| NetPackageWorldInfo | class | NetPackage | NetPackageWorldInfo.cs:5 | 122 | сетевой пакет WorldInfo |
| NetPackageWorldInitInfo | class | NetPackage | NetPackageWorldInitInfo.cs:4 | 89 | сетевой пакет WorldInitInfo |
| NetPackageWorldInitInfoRequest | class | NetPackage | NetPackageWorldInitInfoRequest.cs:4 | 41 | сетевой пакет WorldInitInfoRequest |
| NetPackageWorldSpawnPoints | class | NetPackage | NetPackageWorldSpawnPoints.cs:3 | 31 | сетевой пакет WorldSpawnPoints |
| NetPackageWorldTime | class | NetPackage | NetPackageWorldTime.cs:3 | 34 | сетевой пакет WorldTime |
| NetworkClientLiteNetLib | class | INetworkClient | NetworkClientLiteNetLib.cs:7 | 284 | методы: Update, LateUpdate, Connect, Disconnect, SendData |
| NetworkClientLiteNetLib.LiteNetLibAuthWrapperClient | class |  | NetworkClientLiteNetLib.cs:9 | 42 | методы: OnPeerConnectedEvent, OnPeerDisconnectedEvent, OnNetworkReceiveEvent |
| NetworkCommonLiteNetLib | class |  | NetworkCommonLiteNetLib.cs:4 | 46 | методы: InitConfig, CreateRejectMessage |
| NetworkCommonLiteNetLib.EAdditionalDisconnectCause | enum | byte | NetworkCommonLiteNetLib.cs:6 | 9 | enum (6): InvalidPassword, RateLimit, PendingConnection, ServerShutdown, ClientSideDisconnect, Other |
| NetworkConnectionError | enum |  | NetworkConnectionError.cs:1 | 20 | enum (17): InternalDirectConnectFailed, EmptyConnectTarget, IncorrectParameters, CreateSocketOrThreadFailure, AlreadyConnectedToAnotherServer, NoError… |
| NetworkMonitor | class |  | NetworkMonitor.cs:7 | 367 | методы: Cleanup, ResetAllNumbers, Update |
| NetworkMonitor.SIdCnt | struct |  | NetworkMonitor.cs:9 | 9 |  |
| NetworkMonitor.SIdCntSorter | class | IComparer<SIdCnt> | NetworkMonitor.cs:19 | 8 | методы: Compare |
| NetworkServerLiteNetLib | class | INetworkServer | NetworkServerLiteNetLib.cs:8 | 548 | методы: Update, LateUpdate, StartServer, SetServerPassword, StopServer |
| NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer | class |  | NetworkServerLiteNetLib.cs:10 | 211 | методы: Update, ConnectionRequestCheck, OnPeerConnectedEvent, OnPeerDisconnectedEvent, OnNetworkReceiveEvent |
| NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState | class |  | NetworkServerLiteNetLib.cs:13 | 17 |  |
| NetworkServerLiteNetLib.LiteNetLibAuthWrapperServer.LNLAuthConnectionState.EState | enum |  | NetworkServerLiteNetLib.cs:16 | 5 | enum (2): Authenticating, Connected |
