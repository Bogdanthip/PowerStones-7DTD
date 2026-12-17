# Домен CONSOLE: Консольные команды

Типов (с вложенными): 211; верхнего уровня: 196; файлов: 196; строк кода ≈ 18545.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **SdtdConsole** (`SdtdConsole.cs:7`, 373 LOC) — Консоль: RegisterCommands (рефлексия по IConsoleCommand), ExecuteSync, серверы (telnet, web)
- **ConsoleCmdAbstract** (`ConsoleCmdAbstract.cs:4`, 59 LOC) — База консольной команды: abstract getCommands()/getDescription()/Execute(List<string>, CommandSenderInfo); virtual getHelp, IsExecuteOnClient, DefaultPermissionLevel, AllowedInMainMenu, AllowedDeviceTypes
- **IConsoleCommand** (`IConsoleCommand.cs:5`, 39 LOC) — Интерфейс консольной команды

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AdminSpeedConsoleCmd | class | ConsoleCmdAbstract | AdminSpeedConsoleCmd.cs:5 | 69 | консоль: `as` |
| CommandSenderInfo | struct |  | CommandSenderInfo.cs:1 | 8 |  |
| ConsoleCmdAbstract | class | IConsoleCommand | ConsoleCmdAbstract.cs:4 | 59 | База консольной команды: abstract getCommands()/getDescription()/Execute(List<string>, CommandSenderInfo); virtual getHelp, IsExecuteOnClient, DefaultPermissionLevel, All |
| ConsoleCmdAccDecay | class | ConsoleCmdAbstract | ConsoleCmdAccDecay.cs:4 | 49 | консоль: `AccDecay / SetAccDecay / SetAccuracyDecay / sad` — Accuracy Decay for guns, show/hide/reset/<Decimal value> |
| ConsoleCmdAdmin | class | ConsoleCmdAbstract | ConsoleCmdAdmin.cs:5 | 195 | консоль: `admin` — Manage user permission levels |
| ConsoleCmdAI | class | ConsoleCmdAbstract | ConsoleCmdAI.cs:5 | 186 | консоль: `ai` — AI commands |
| ConsoleCmdAIDirectorDebug | class | ConsoleCmdAbstract | ConsoleCmdAIDirectorDebug.cs:5 | 32 | консоль: `aiddebug` — Toggles AIDirector debug output. |
| ConsoleCmdAIDirectorShowNextWanderingHordeTime | class | ConsoleCmdAbstract | ConsoleCmdAIDirectorShowNextWanderingHordeTime.cs:4 | 23 | консоль: `shownexthordetime` — Displays the wandering horde time |
| ConsoleCmdAIDirectorSpawnAirDrop | class | ConsoleCmdAbstract | ConsoleCmdAIDirectorSpawnAirDrop.cs:4 | 20 | консоль: `spawnairdrop` — Spawns an air drop |
| ConsoleCmdAIDirectorSpawnHorde | class | ConsoleCmdAbstract | ConsoleCmdAIDirectorSpawnHorde.cs:4 | 46 | консоль: `spawnwandering / spawnw` — Spawn wandering entities |
| ConsoleCmdAIDirectorSpawnScouts | class | ConsoleCmdAbstract | ConsoleCmdAIDirectorSpawnScouts.cs:5 | 72 | консоль: `spawnscouts` — Spawns zombie scouts |
| ConsoleCmdAIDirectorSpawnSupplyCrate | class | ConsoleCmdAbstract | ConsoleCmdAIDirectorSpawnSupplyCrate.cs:5 | 38 | консоль: `spawnsupplycrate` — Spawns a supply crate where the player is |
| ConsoleCmdAudioManager | class | ConsoleCmdAbstract | ConsoleCmdAudioManager.cs:5 | 81 | консоль: `audio` — Watch audio stats |
| ConsoleCmdAutomation | class | ConsoleCmdAbstract | ConsoleCmdAutomation.cs:6 | 491 | консоль: `automation / auto` — Automation Script Runner |
| ConsoleCmdAutoMove | class | ConsoleCmdAbstract | ConsoleCmdAutoMove.cs:6 | 178 | консоль: `automove` — Player auto movement |
| ConsoleCmdBan | class | ConsoleCmdAbstract | ConsoleCmdBan.cs:7 | 171 | консоль: `ban` — Manage ban entries |
| ConsoleCmdBents | class | ConsoleCmdAbstract | ConsoleCmdBents.cs:5 | 133 | консоль: `bents` — Switches block entities on/off or counts them |
| ConsoleCmdBuff | class | ConsoleCmdAbstract | ConsoleCmdBuff.cs:6 | 73 | консоль: `buff` — Applies a buff to the local player |
| ConsoleCmdBuffPlayer | class | ConsoleCmdAbstract | ConsoleCmdBuffPlayer.cs:4 | 45 | консоль: `buffplayer` — Apply a buff to a player |
| ConsoleCmdBugReportOcclusionManager | class | ConsoleCmdAbstract | ConsoleCmdBugReportOcclusionManager.cs:4 | 29 | консоль: `testoccreport / toccr` — Test the occlusion manager self reporting to backtrace, requires Backtrace to be enabled at build creation |
| ConsoleCmdCamera | class | ConsoleCmdAbstract | ConsoleCmdCamera.cs:4 | 126 | консоль: `camera / cam` — Lock/unlock camera movement or load/save a specific camera position |
| ConsoleCmdCCPhysics | class | ConsoleCmdAbstract | ConsoleCmdCCPhysics.cs:6 | 62 | консоль: `ccphysics` — Enables or disables changes to CCPhysics layer interactions. Reloading the game session may be necessary to fully apply if changed. |
| ConsoleCmdCensor | class | ConsoleCmdAbstract | ConsoleCmdCensor.cs:4 | 28 | консоль: `testCensor / tcc` — Censorship testing toggle. |
| ConsoleCmdChallenges | class | ConsoleCmdAbstract | ConsoleCmdChallenges.cs:7 | 193 | консоль: `challenges` — Complete certain challenges |
| ConsoleCmdChunkCache | class | ConsoleCmdAbstract | ConsoleCmdChunkCache.cs:4 | 55 | консоль: `chunkcache / cc` — shows all loaded chunks in cache |
| ConsoleCmdChunkReset | class | ConsoleCmdAbstract | ConsoleCmdChunkReset.cs:6 | 271 | консоль: `chunkreset / cr` — resets the specified chunks |
| ConsoleCmdCommandPermissions | class | ConsoleCmdAbstract | ConsoleCmdCommandPermissions.cs:5 | 108 | консоль: `commandpermission / cp` — Manage command permission levels |
| ConsoleCmdConfig | class | ConsoleCmdAbstract | ConsoleCmdConfig.cs:5 | 54 | консоль: `config` — Import/export config data from/to external file |
| ConsoleCmdCreateWebUser | class | ConsoleCmdAbstract | ConsoleCmdCreateWebUser.cs:8 | 97 | консоль: `createwebuser` — Create a web dashboard user account |
| ConsoleCmdCreativeMenu | class | ConsoleCmdAbstract | ConsoleCmdCreativeMenu.cs:5 | 25 | консоль: `creativemenu / cm` — enables/disables the creativemenu |
| ConsoleCmdCVar | class | ConsoleCmdAbstract | ConsoleCmdCVar.cs:4 | 202 | консоль: `cvar` — Commands to set, get, track or list CVars. |
| ConsoleCmdDamageReset | class | ConsoleCmdAbstract | ConsoleCmdDamageReset.cs:4 | 65 | консоль: `damagereset` — Reset damage on all blocks in the currently loaded POI |
| ConsoleCmdDebuff | class | ConsoleCmdAbstract | ConsoleCmdDebuff.cs:5 | 71 | консоль: `debuff` — Removes a buff from the local player |
| ConsoleCmdDebuffPlayer | class | ConsoleCmdAbstract | ConsoleCmdDebuffPlayer.cs:4 | 45 | консоль: `debuffplayer` — Remove a buff from a player |
| ConsoleCmdDebugGameStats | class | ConsoleCmdAbstract | ConsoleCmdDebugGameStats.cs:7 | 73 | консоль: `debuggamestats` — GameStats commands |
| ConsoleCmdDebugJiggle | class | ConsoleCmdAbstract | ConsoleCmdDebugJiggle.cs:4 | 64 | консоль: `debugjiggle / dgj` |
| ConsoleCmdDebugMenu | class | ConsoleCmdAbstract | ConsoleCmdDebugMenu.cs:4 | 23 | консоль: `debugmenu / dm` — enables/disables the debugmenu |
| ConsoleCmdDebugPanels | class | ConsoleCmdAbstract | ConsoleCmdDebugPanels.cs:5 | 41 | консоль: `debugpanels` — allows usage of debug display panels (F3 menu) via command console |
| ConsoleCmdDebugShot | class | ConsoleCmdAbstract | ConsoleCmdDebugShot.cs:5 | 41 | консоль: `debugshot / dbs` — Creates a screenshot with some debug information |
| ConsoleCmdDebugWeather | class | ConsoleCmdAbstract | ConsoleCmdDebugWeather.cs:5 | 37 | консоль: `debugweather` — Dumps internal weather state to the console. |
| ConsoleCmdDecoMgr | class | ConsoleCmdAbstract | ConsoleCmdDecoMgr.cs:5 | 33 | консоль: `decomgr` — \"decomgr\": Saves a debug texture visualising the DecoOccupiedMap.\n\"decomgr state\": Saves a debug texture visualising the location/state of all o |
| ConsoleCmdDiscord | class | ConsoleCmdAbstract | ConsoleCmdDiscord.cs:5 | 26 | консоль: `discord / dc` — Toggle Discord debug window |
| ConsoleCmdDismemberment | class | ConsoleCmdAbstract | ConsoleCmdDismemberment.cs:5 | 96 | консоль: `testDismemberment / tds` — Dismemberment testing toggle. |
| ConsoleCmdDMS | class | ConsoleCmdAbstract | ConsoleCmdDMS.cs:5 | 52 | консоль: `dms` — Gives control over Dynamic Music functionality. |
| ConsoleCmdDynamicProperties | class | ConsoleCmdAbstract | ConsoleCmdDynamicProperties.cs:5 | 34 | консоль: `dynamicproperties / dprop` — Dynamic Properties debugging |
| ConsoleCmdExhausted | class | ConsoleCmdAbstract | ConsoleCmdExhausted.cs:4 | 31 | консоль: `exhausted` — Makes the player exhausted. |
| ConsoleCmdExportCurrentConfigs | class | ConsoleCmdAbstract | ConsoleCmdExportCurrentConfigs.cs:6 | 97 | консоль: `exportcurrentconfigs` — Exports the current game config XMLs |
| ConsoleCmdExportPrefab | class | ConsoleCmdAbstract | ConsoleCmdExportPrefab.cs:4 | 94 | консоль: `exportprefab` — Exports a prefab from a world area |
| ConsoleCmdFallingBlocks | class | ConsoleCmdAbstract | ConsoleCmdFallingBlocks.cs:5 | 42 | консоль: `fallingblocks / fb` — FallingBlocks WIP Settings |
| ConsoleCmdFloatingOrigin | class | ConsoleCmdAbstract | ConsoleCmdFloatingOrigin.cs:5 | 57 | консоль: `floatingorigin / fo` |
| ConsoleCmdForceEventDate | class | ConsoleCmdAbstract | ConsoleCmdForceEventDate.cs:5 | 45 | консоль: `ForceEventDate` — Specify date for testing event dates |
| ConsoleCmdFov | class | ConsoleCmdAbstract | ConsoleCmdFov.cs:4 | 32 | консоль: `fov` — Camera field of view |
| ConsoleCmdGameStage | class | ConsoleCmdAbstract | ConsoleCmdGameStage.cs:5 | 43 | консоль: `gamestage` — Shows the gamestage of the local player |
| ConsoleCmdGetGamePrefs | class | ConsoleCmdAbstract | ConsoleCmdGetGamePrefs.cs:5 | 64 | консоль: `getgamepref / gg` — Gets game preferences |
| ConsoleCmdGetGameStats | class | ConsoleCmdAbstract | ConsoleCmdGetGameStats.cs:5 | 64 | консоль: `getgamestat / ggs` — Gets game stats |
| ConsoleCmdGetLogfilePath | class | ConsoleCmdAbstract | ConsoleCmdGetLogfilePath.cs:5 | 26 | консоль: `getlogpath / glp` — Get the path of the logfile the game currently writes to |
| ConsoleCmdGetOptions | class | ConsoleCmdAbstract | ConsoleCmdGetOptions.cs:6 | 52 | консоль: `getoptions` — Gets game options |
| ConsoleCmdGetSandboxOptions | class | ConsoleCmdAbstract | ConsoleCmdGetSandboxOptions.cs:6 | 95 | консоль: `getsandboxoptions / gso` — Gets the current game's Sandbox Options |
| ConsoleCmdGetSandboxOptions.ELogType | enum |  | ConsoleCmdGetSandboxOptions.cs:9 | 6 | enum (3): LogOnly, Console, RemoteConsole |
| ConsoleCmdGetTime | class | ConsoleCmdAbstract | ConsoleCmdGetTime.cs:5 | 24 | консоль: `gettime / gt` — Get the current game time |
| ConsoleCmdGfx | class | ConsoleCmdAbstract | ConsoleCmdGfx.cs:12 | 549 | консоль: `gfx` — Graphics commands |
| ConsoleCmdGive | class | ConsoleCmdAbstract | ConsoleCmdGive.cs:5 | 75 | консоль: `give` — give an item to a player (entity id or name) |
| ConsoleCmdGiveQualityItem | class | ConsoleCmdAbstract | ConsoleCmdGiveQualityItem.cs:6 | 72 | консоль: `giveself` — usage: giveself itemName [qualityLevel= ] [count=1] [putInInventory=false] [spawnWithMods=true] |
| ConsoleCmdGiveQuest | class | ConsoleCmdAbstract | ConsoleCmdGiveQuest.cs:5 | 106 | консоль: `givequest` — Gives a quest to the player or add to quest tier |
| ConsoleCmdGiveXp | class | ConsoleCmdAbstract | ConsoleCmdGiveXp.cs:5 | 66 | консоль: `givexp` — Give XP to a player |
| ConsoleCmdGraph | class | ConsoleCmdAbstract | ConsoleCmdGraph.cs:6 | 232 | консоль: `graph` — Draws graphs on screen |
| ConsoleCmdHelp | class | ConsoleCmdAbstract | ConsoleCmdHelp.cs:7 | 252 | консоль: `help` — Help on console and specific commands |
| ConsoleCmdHelp.HelpTopic | struct |  | ConsoleCmdHelp.cs:10 | 9 |  |
| ConsoleCmdJunkDrone | class | ConsoleCmdAbstract | ConsoleCmdJunkDrone.cs:5 | 221 | консоль: `junkDrone / jd` — Local player junk drone commands. |
| ConsoleCmdKick | class | ConsoleCmdAbstract | ConsoleCmdKick.cs:5 | 39 | консоль: `kick` — Kicks user with optional reason. \"kick playername reason\" |
| ConsoleCmdKickAll | class | ConsoleCmdAbstract | ConsoleCmdKickAll.cs:6 | 34 | консоль: `kickall` — Kicks all users with optional reason. \"kickall reason\" |
| ConsoleCmdKill | class | ConsoleCmdAbstract | ConsoleCmdKill.cs:4 | 48 | консоль: `kill` — Kill a given entity |
| ConsoleCmdKillAll | class | ConsoleCmdAbstract | ConsoleCmdKillAll.cs:4 | 37 | консоль: `killall` — Kill all entities |
| ConsoleCmdLights | class | ConsoleCmdAbstract | ConsoleCmdLights.cs:6 | 218 | консоль: `lights` — Light debugging |
| ConsoleCmdListDLC | class | ConsoleCmdAbstract | ConsoleCmdListDLC.cs:6 | 48 | консоль: `listdlc / dlcs` — List the available DLC and their current entitlement status. |
| ConsoleCmdListEntities | class | ConsoleCmdAbstract | ConsoleCmdListEntities.cs:5 | 37 | консоль: `listents / le` — lists all entities |
| ConsoleCmdListGameObjects | class | ConsoleCmdAbstract | ConsoleCmdListGameObjects.cs:5 | 26 | консоль: `lgo / listgameobjects` — List all active game objects |
| ConsoleCmdListItems | class | ConsoleCmdAbstract | ConsoleCmdListItems.cs:5 | 43 | консоль: `listitems / li` — lists all items that contain the given substring |
| ConsoleCmdListPlayerIds | class | ConsoleCmdAbstract | ConsoleCmdListPlayerIds.cs:5 | 30 | консоль: `listplayerids / lpi` — Lists all players with their IDs for ingame commands |
| ConsoleCmdListPlayers | class | ConsoleCmdAbstract | ConsoleCmdListPlayers.cs:5 | 60 | консоль: `listplayers / lp` — lists all players |
| ConsoleCmdListThreads | class | ConsoleCmdAbstract | ConsoleCmdListThreads.cs:4 | 29 | консоль: `listthreads / lt` — lists all threads |
| ConsoleCmdLogChunkGenerationDebugInfo | class | ConsoleCmdAbstract | ConsoleCmdLogChunkGenerationDebugInfo.cs:4 | 53 | консоль: `lcg / logChunkGenerationState` — Log the chunk generation debug information for testing purposes. |
| ConsoleCmdLogEnvironment | class | ConsoleCmdAbstract | ConsoleCmdLogEnvironment.cs:6 | 36 | консоль: `logenv` — Log the process environment variables |
| ConsoleCmdLogGameState | class | ConsoleCmdAbstract | ConsoleCmdLogGameState.cs:6 | 300 | консоль: `loggamestate / lgs` — Log the current state of the game |
| ConsoleCmdLogGameState.HierarchyElement | class |  | ConsoleCmdLogGameState.cs:9 | 17 |  |
| ConsoleCmdLogLevel | class | ConsoleCmdAbstract | ConsoleCmdLogLevel.cs:6 | 88 | консоль: `loglevel` — Telnet/Web only: Select which types of log messages are shown |
| ConsoleCmdLogOwnedEntities | class | ConsoleCmdAbstract | ConsoleCmdLogOwnedEntities.cs:6 | 104 | консоль: `playerOwnedEntities / poe` — Lists player owned entities. |
| ConsoleCmdLoot | class | ConsoleCmdAbstract | ConsoleCmdLoot.cs:4 | 142 | консоль: `loot` — Loot commands |
| ConsoleCmdMapData | class | ConsoleCmdAbstract | ConsoleCmdMapData.cs:5 | 134 | консоль: `mapdata` — Writes some map data to an image |
| ConsoleCmdMapData.EColorChannel | enum |  | ConsoleCmdMapData.cs:15 | 7 | enum (3): Red, Green, Blue |
| ConsoleCmdMapData.EMode | enum |  | ConsoleCmdMapData.cs:8 | 6 | enum (2): Prefabs, StartPoints |
| ConsoleCmdMem | class | ConsoleCmdAbstract | ConsoleCmdMem.cs:8 | 187 | консоль: `mem` — Prints memory information and unloads resources or changes garbage collector |
| ConsoleCmdMemCl | class | ConsoleCmdMem | ConsoleCmdMemCl.cs:3 | 19 | консоль: `memcl` — Prints memory information on client and calls garbage collector |
| ConsoleCmdMemoryProfiler | class | ConsoleCmdAbstract | ConsoleCmdMemoryProfiler.cs:5 | 59 | консоль: `memprofile / mprof` — Toggles screen Memory Profiler UI |
| ConsoleCmdMeshDataManager | class | ConsoleCmdAbstract | ConsoleCmdMeshDataManager.cs:5 | 37 | консоль: `meshdatamanager / mdm` — Toggle the MeshDataManager |
| ConsoleCmdMumblePositionalAudio | class | ConsoleCmdAbstract | ConsoleCmdMumblePositionalAudio.cs:4 | 79 | консоль: `mumblepositionalaudio / mpa` — Mumble Positional Audio related tools |
| ConsoleCmdNetworkClient | class | ConsoleCmdNetworkServer | ConsoleCmdNetworkClient.cs:3 | 17 | консоль: `networkclient / netc` — Client side network commands |
| ConsoleCmdNetworkServer | class | ConsoleCmdAbstract | ConsoleCmdNetworkServer.cs:4 | 70 | консоль: `networkserver / nets` — Server side network commands |
| ConsoleCmdNewAvatarTest | class | ConsoleCmdAbstract | ConsoleCmdNewAvatarTest.cs:4 | 26 | консоль: `na` — Test new HD stuff. |
| ConsoleCmdNewWeatherSurvival | class | ConsoleCmdAbstract | ConsoleCmdNewWeatherSurvival.cs:4 | 29 | консоль: `newweathersurvival` — Enables/disables new weather survival |
| ConsoleCmdOcclusion | class | ConsoleCmdAbstract | ConsoleCmdOcclusion.cs:4 | 84 | консоль: `occlusion` — Control OcclusionManager |
| ConsoleCmdOverlapRecovery | class | ConsoleCmdAbstract | ConsoleCmdOverlapRecovery.cs:4 | 32 | консоль: `overlap` — Toggle LocalPlayer's Character Controller Overlap Recovery |
| ConsoleCmdOverrideServerMaxPlayerCount | class | ConsoleCmdAbstract | ConsoleCmdOverrideServerMaxPlayerCount.cs:4 | 30 | консоль: `overridemaxplayercount` — Override Max Server Player Count |
| ConsoleCmdPathTest | class | ConsoleCmdAbstract | ConsoleCmdPathTest.cs:12 | 190 | консоль: `pathtest` — enable a path testing utility mode |
| ConsoleCmdPerformanceProfiler | class | ConsoleCmdAbstract | ConsoleCmdPerformanceProfiler.cs:5 | 92 | консоль: `performanceprofiler / pp` — Performance Profiling Utility |
| ConsoleCmdPermissionsAllowed | class | ConsoleCmdAbstract | ConsoleCmdPermissionsAllowed.cs:9 | 234 | консоль: `permissionsallowed / pallowed / pa` — Apply a mask to permissions for testing purposes (respects the existing conditions though). |
| ConsoleCmdPermissionsAllowed.ExecuteSubCommand | delegate |  | ConsoleCmdPermissionsAllowed.cs:12 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate bool ExecuteSubCommand(ReadOnlyS |
| ConsoleCmdPermissionsAllowed.MaskModifier | delegate |  | ConsoleCmdPermissionsAllowed.cs:15 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate EUserPerms MaskModifier(EUserPer |
| ConsoleCmdPIRS | class | ConsoleCmdAbstract | ConsoleCmdPIRS.cs:7 | 152 | консоль: `pirs` — tbd |
| ConsoleCmdPlaceBlockRotations | class | ConsoleCmdAbstract | ConsoleCmdPlaceBlockRotations.cs:6 | 101 | консоль: `placeblockrotations / pbr` — Places all rotations of the currently held block |
| ConsoleCmdPlaceBlockShapes | class | ConsoleCmdAbstract | ConsoleCmdPlaceBlockShapes.cs:5 | 115 | консоль: `placeblockshapes / pbs` — Places all shapes of the currently held variant helper block |
| ConsoleCmdPlaceObserver | class | ConsoleCmdAbstract | ConsoleCmdPlaceObserver.cs:5 | 123 | консоль: `chunkobserver / co` — Place a chunk observer on a given position. |
| ConsoleCmdPlayerVisitMap | class | ConsoleCmdAbstract | ConsoleCmdPlayerVisitMap.cs:9 | 259 | консоль: `playervisitmap / pvm` — Teleports the player through a rectangular area with optional memory logging |
| ConsoleCmdPois | class | ConsoleCmdAbstract | ConsoleCmdPois.cs:5 | 64 | консоль: `pois` — Switches distant POIs on/off |
| ConsoleCmdPOIWaypoints | class | ConsoleCmdAbstract | ConsoleCmdPOIWaypoints.cs:5 | 106 | консоль: `poiwaypoints / pwp` — Adds waypoints for specified POIs. |
| ConsoleCmdPPList | class | ConsoleCmdAbstract | ConsoleCmdPPList.cs:4 | 27 | консоль: `pplist` — Lists all PersistentPlayer data |
| ConsoleCmdPrefab | class | ConsoleCmdAbstract | ConsoleCmdPrefab.cs:7 | 335 | консоль: `prefab` — Prefab commands |
| ConsoleCmdPrefabEditor | class | ConsoleCmdAbstract | ConsoleCmdPrefabEditor.cs:4 | 42 | консоль: `prefabeditor / prefabedit / predit` — Open the Prefab Editor |
| ConsoleCmdPrefabUpdater | class | ConsoleCmdAbstract | ConsoleCmdPrefabUpdater.cs:6 | 241 | консоль: `prefabupdater` |
| ConsoleCmdPrintChunkExpiryInfo | class | ConsoleCmdAbstract | ConsoleCmdPrintChunkExpiryInfo.cs:6 | 64 | консоль: `expiryinfo` — Prints location and expiry day/time for the next [x] chunks set to expire. |
| ConsoleCmdProfileNetwork | class | ConsoleCmdAbstract | ConsoleCmdProfileNetwork.cs:9 | 219 | консоль: `profilenetwork` — Writes network profiling information |
| ConsoleCmdProfiler | class | ConsoleCmdAbstract | ConsoleCmdProfiler.cs:6 | 118 | консоль: `profiler` — Utilities for collection profiling data from a variety of sources |
| ConsoleCmdProfiling | class | ConsoleCmdAbstract | ConsoleCmdProfiling.cs:7 | 110 | консоль: `profiling` — Enable Unity profiling for 300 frames |
| ConsoleCmdRegionReset | class | ConsoleCmdAbstract | ConsoleCmdRegionReset.cs:4 | 31 | консоль: `regionreset / rr` — Resets chunks within a target region, or for the entire map. |
| ConsoleCmdReloadEntityClasses | class | ConsoleCmdAbstract | ConsoleCmdReloadEntityClasses.cs:4 | 23 | консоль: `reloadentityclasses / rec` — reloads entityclasses xml data. |
| ConsoleCmdRemoveQuest | class | ConsoleCmdAbstract | ConsoleCmdRemoveQuest.cs:5 | 51 | консоль: `removequest` — usage: removequest questname |
| ConsoleCmdRepairChunkDensity | class | ConsoleCmdAbstract | ConsoleCmdRepairChunkDensity.cs:5 | 69 | консоль: `repairchunkdensity / rcd` — check and optionally fix densities of a chunk |
| ConsoleCmdResetAchievementStats | class | ConsoleCmdAbstract | ConsoleCmdResetAchievementStats.cs:5 | 31 | консоль: `resetallstats` — Resets all achievement stats (and achievements when parameter is true) |
| ConsoleCmdSaveChunkAgeMap | class | ConsoleCmdAbstract | ConsoleCmdSaveChunkAgeMap.cs:5 | 48 | консоль: `agemap` — Output debug map for chunk age/protection/save status. |
| ConsoleCmdSaveDataManagerInfo | class | ConsoleCmdAbstract | ConsoleCmdSaveDataManagerInfo.cs:6 | 75 | консоль: `sdminfo` — SaveDataManager Information |
| ConsoleCmdSaveWorld | class | ConsoleCmdAbstract | ConsoleCmdSaveWorld.cs:5 | 27 | консоль: `saveworld / sa` — Saves the world manually. |
| ConsoleCmdScreenEffect | class | ConsoleCmdAbstract | ConsoleCmdScreenEffect.cs:4 | 61 | консоль: `ScreenEffect` — Sets a screen effect |
| ConsoleCmdSDCS | class | ConsoleCmdAbstract | ConsoleCmdSDCS.cs:5 | 118 | консоль: `sdcs` — Control entity sex, race, and variant |
| ConsoleCmdSDCS.cTypes | enum |  | ConsoleCmdSDCS.cs:8 | 7 | enum (3): Sex, Race, Variant |
| ConsoleCmdSDCS.rTypes | enum |  | ConsoleCmdSDCS.cs:16 | 8 | enum (4): White, Black, Asian, Native |
| ConsoleCmdSDCS.sTypes | enum |  | ConsoleCmdSDCS.cs:25 | 6 | enum (2): Male, Female |
| ConsoleCmdSelfExp | class | ConsoleCmdAbstract | ConsoleCmdSelfExp.cs:6 | 51 | консоль: `giveselfxp` — usage: giveselfxp 10000 |
| ConsoleCmdServerJunkDrone | class | ConsoleCmdAbstract | ConsoleCmdServerJunkDrone.cs:6 | 297 | консоль: `jds` — Server junk drone commands. |
| ConsoleCmdServerMessage | class | ConsoleCmdAbstract | ConsoleCmdServerMessage.cs:5 | 28 | консоль: `say` — Sends a message to all connected clients |
| ConsoleCmdSetGamePref | class | ConsoleCmdAbstract | ConsoleCmdSetGamePref.cs:5 | 48 | консоль: `setgamepref / sg` — sets a game pref |
| ConsoleCmdSetGameStat | class | ConsoleCmdAbstract | ConsoleCmdSetGameStat.cs:5 | 48 | консоль: `setgamestat / sgs` — sets a game stat |
| ConsoleCmdSetTargetFps | class | ConsoleCmdAbstract | ConsoleCmdSetTargetFps.cs:5 | 52 | консоль: `settargetfps` — Set the target FPS the game should run at (upper limit) |
| ConsoleCmdSetTempUnit | class | ConsoleCmdAbstract | ConsoleCmdSetTempUnit.cs:4 | 54 | консоль: `settempunit / stu` — Set the current temperature units. |
| ConsoleCmdSetTime | class | ConsoleCmdAbstract | ConsoleCmdSetTime.cs:4 | 83 | консоль: `settime / st` — Set the current game time |
| ConsoleCmdSetTriggerEffect | class | ConsoleCmdAbstract | ConsoleCmdSetTriggerEffect.cs:4 | 58 | консоль: `sette` — Sets the UseTriggerEffects flag, if true controller trigger effects are to be used |
| ConsoleCmdSetWaterValue | class | ConsoleCmdAbstract | ConsoleCmdSetWaterValue.cs:4 | 41 | консоль: `setwatervalue / swv` — Sets the water value for all flow-permitting blocks within the current selection area, specified in the range of 0 (empty) to 1 (full). |
| ConsoleCmdShow | class | ConsoleCmdAbstract | ConsoleCmdShow.cs:5 | 180 | консоль: `show` — Shows custom layers of rendering. |
| ConsoleCmdShow.DebugView | class |  | ConsoleCmdShow.cs:8 | 21 |  |
| ConsoleCmdShowAlbedo | class | ConsoleCmdAbstract | ConsoleCmdShowAlbedo.cs:4 | 25 | консоль: `showalbedo / albedo` — enables/disables display of albedo in gBuffer |
| ConsoleCmdShowChunkData | class | ConsoleCmdAbstract | ConsoleCmdShowChunkData.cs:5 | 54 | консоль: `showchunkdata / sc` — shows some date of the current chunk |
| ConsoleCmdShowClouds | class | ConsoleCmdAbstract | ConsoleCmdShowClouds.cs:5 | 29 | консоль: `showClouds` — Artist command to show one layer of clouds. |
| ConsoleCmdShowHits | class | ConsoleCmdAbstract | ConsoleCmdShowHits.cs:4 | 59 | консоль: `showhits` — Show hit entity info |
| ConsoleCmdShowNormals | class | ConsoleCmdAbstract | ConsoleCmdShowNormals.cs:4 | 23 | консоль: `shownormals / norms` — enables/disables display of normal maps in gBuffer |
| ConsoleCmdShowSpecular | class | ConsoleCmdAbstract | ConsoleCmdShowSpecular.cs:4 | 23 | консоль: `showspecular / spec` — enables/disables display of specular values in gBuffer |
| ConsoleCmdShowSwings | class | ConsoleCmdAbstract | ConsoleCmdShowSwings.cs:5 | 34 | консоль: `showswings` — Show melee swing arc rays |
| ConsoleCmdShowTriggers | class | ConsoleCmdAbstract | ConsoleCmdShowTriggers.cs:4 | 25 | консоль: `showtriggers` — Sets the visibility of the block triggers. |
| ConsoleCmdShutdown | class | ConsoleCmdAbstract | ConsoleCmdShutdown.cs:5 | 23 | консоль: `shutdown` — shuts down the game |
| ConsoleCmdSignEditorDebug | class | ConsoleCmdAbstract | ConsoleCmdSignEditorDebug.cs:4 | 31 | консоль: `signeditordebug / sed` — Toggles visibility of the Sign Editor debug panel. |
| ConsoleCmdSignTextureManager | class | ConsoleCmdAbstract | ConsoleCmdSignTextureManager.cs:5 | 88 | консоль: `signtexman / stm` — Allows enabling/disabling the Sign Texture Manager and configuring various baking settings. |
| ConsoleCmdSleep | class | ConsoleCmdAbstract | ConsoleCmdSleep.cs:5 | 27 | консоль: `sleep` — Makes the main thread sleep for the given number of seconds (allows decimals) |
| ConsoleCmdSleeper | class | ConsoleCmdAbstract | ConsoleCmdSleeper.cs:6 | 138 | консоль: `sleeper` — Drawn or list sleeper info |
| ConsoleCmdSmoothPOI | class | ConsoleCmdAbstract | ConsoleCmdSmoothPOI.cs:5 | 53 | консоль: `smoothpoi` — Smoothens the POI |
| ConsoleCmdSmoothWorldAll | class | ConsoleCmdAbstract | ConsoleCmdSmoothWorldAll.cs:6 | 171 | консоль: `smoothworldall / swa` — Applies some batched smoothing commands. |
| ConsoleCmdSpawnEntity | class | ConsoleCmdAbstract | ConsoleCmdSpawnEntity.cs:5 | 116 | консоль: `spawnentity / se` — spawns an entity |
| ConsoleCmdSpawnEntityAt | class | ConsoleCmdAbstract | ConsoleCmdSpawnEntityAt.cs:6 | 142 | консоль: `spawnentityat / sea` — Spawns an entity at a give position |
| ConsoleCmdSpawnScreen | class | ConsoleCmdAbstract | ConsoleCmdSpawnScreen.cs:5 | 43 | консоль: `SpawnScreen` — Display SpawnScreen |
| ConsoleCmdSpectatorMode | class | ConsoleCmdAbstract | ConsoleCmdSpectatorMode.cs:4 | 37 | консоль: `spectator / spectatormode / sm` — enables/disables spectator mode |
| ConsoleCmdSpectrum | class | ConsoleCmdAbstract | ConsoleCmdSpectrum.cs:4 | 73 | консоль: `spectrum` — Force a particular lighting spectrum. |
| ConsoleCmdSquareSpiral | class | ConsoleCmdAbstract | ConsoleCmdSquareSpiral.cs:7 | 293 | консоль: `squarespiral / sqs` — Move the player chunk by chunk in a square spiral. Will start off paused and required un-pausing. Also gives god mode and flying at the st |
| ConsoleCmdSquareSpiral.SpiralSequenceState | enum |  | ConsoleCmdSquareSpiral.cs:18 | 8 | enum (4): Left, Down, Right, Up |
| ConsoleCmdSquareSpiral.WaitMode | enum |  | ConsoleCmdSquareSpiral.cs:10 | 7 | enum (3): SingleChunkDecorated, SurroundingMeshesCopied, SurroundingChunksDisplayed |
| ConsoleCmdStab | class | ConsoleCmdAbstract | ConsoleCmdStab.cs:4 | 47 | консоль: `stab` — stability |
| ConsoleCmdStarve | class | ConsoleCmdAbstract | ConsoleCmdStarve.cs:5 | 31 | консоль: `starve / hungry / food` — Makes the player starve (optionally specify the amount of food you want to have in percent). |
| ConsoleCmdSwitchView | class | ConsoleCmdAbstract | ConsoleCmdSwitchView.cs:4 | 24 | консоль: `switchview / sv` — Switch between fpv and tpv |
| ConsoleCmdSystemInfo | class | ConsoleCmdAbstract | ConsoleCmdSystemInfo.cs:5 | 59 | консоль: `SystemInfo` — List SystemInfo |
| ConsoleCmdTeleport | class | ConsoleCmdTeleportsAbs | ConsoleCmdTeleport.cs:6 | 66 | консоль: `teleport / tp` — Teleport the local player |
| ConsoleCmdTeleportPlayer | class | ConsoleCmdTeleportsAbs | ConsoleCmdTeleportPlayer.cs:6 | 54 | консоль: `teleportplayer / tele` — Teleport a given player |
| ConsoleCmdTeleportPoi | class | ConsoleCmdAbstract | ConsoleCmdTeleportPoi.cs:4 | 34 | консоль: `tppoi` — Open POI Teleporter window |
| ConsoleCmdTeleportPoiRelative | class | ConsoleCmdTeleportsAbs | ConsoleCmdTeleportPoiRelative.cs:5 | 46 | консоль: `teleportpoirelative / tppr` — Teleport the local player within the current POI |
| ConsoleCmdTeleportsAbs | class | ConsoleCmdAbstract | ConsoleCmdTeleportsAbs.cs:5 | 123 |  |
| ConsoleCmdTestLoop | class | ConsoleCmdAbstract | ConsoleCmdTestLoop.cs:5 | 189 | консоль: `testloop` — Test code in a loop |
| ConsoleCmdTestSystemAbs | class | ConsoleCmdAbstract | ConsoleCmdTestSystemAbs.cs:3 | 67 | методы: AssertAreApproximatelyEqual, AssertArraysAreEqual, AssertException, ExecutesWithoutExceptions, ExecutesWithoutException |
| ConsoleCmdThirsty | class | ConsoleCmdAbstract | ConsoleCmdThirsty.cs:5 | 31 | консоль: `thirsty` — Makes the player thirsty (optionally specify the amount of water you want to have in percent). |
| ConsoleCmdTraderArea | class | ConsoleCmdAbstract | ConsoleCmdTraderArea.cs:4 | 35 | консоль: `traderarea` — ... |
| ConsoleCmdTransformDebug | class | ConsoleCmdAbstract | ConsoleCmdTransformDebug.cs:4 | 37 | консоль: `transformdebug / tdbg` — Transform Debugging |
| ConsoleCmdTrees | class | ConsoleCmdAbstract | ConsoleCmdTrees.cs:4 | 54 | консоль: `trees` — Switches trees on/off |
| ConsoleCmdTwitchAdminCommand | class | ConsoleCmdAbstract | ConsoleCmdTwitchAdminCommand.cs:7 | 111 | консоль: `twitchadmin` — Twitch Admin Commands |
| ConsoleCmdTwitchCommand | class | ConsoleCmdAbstract | ConsoleCmdTwitchCommand.cs:6 | 45 | консоль: `twitch` — usage: twitch <command> <params> |
| ConsoleCmdUIOptions | class | ConsoleCmdAbstract | ConsoleCmdUIOptions.cs:4 | 60 | консоль: `uioptions / uio` — Allows overriding of some options that control the presentation of the UI |
| ConsoleCmdVersion | class | ConsoleCmdAbstract | ConsoleCmdVersion.cs:5 | 29 | консоль: `version` — Get the currently running version of the game and loaded mods |
| ConsoleCmdVersionUi | class | ConsoleCmdAbstract | ConsoleCmdVersionUi.cs:5 | 25 | консоль: `versionui` — Toggle version number display |
| ConsoleCmdVisitMap | class | ConsoleCmdAbstract | ConsoleCmdVisitMap.cs:6 | 198 | консоль: `visitmap` — Visit an given area of the map. Optionally run the density check on each visited chunk. |
| ConsoleCmdVisitPois | class | ConsoleCmdAbstract | ConsoleCmdVisitPois.cs:6 | 165 | консоль: `vpois / visitpois` |
| ConsoleCmdWeather | class | ConsoleCmdAbstract | ConsoleCmdWeather.cs:5 | 191 | консоль: `weather` — Control weather settings |
| ConsoleCmdWeatherSurvival | class | ConsoleCmdAbstract | ConsoleCmdWeatherSurvival.cs:4 | 29 | консоль: `weathersurvival` — Enables/disables weather survival |
| ConsoleCmdWhitelist | class | ConsoleCmdAbstract | ConsoleCmdWhitelist.cs:5 | 220 | консоль: `whitelist` — Manage whitelist entries |
| ConsoleCmdWorkstationMaterials | class | ConsoleCmdAbstract | ConsoleCmdWorkstationMaterials.cs:5 | 126 | консоль: `wsmats / workstationmaterials` — Set material counts on workstations. |
| ConsoleCmdWorldChunkReset | class | ConsoleCmdAbstract | ConsoleCmdWorldChunkReset.cs:4 | 30 | консоль: `worldchunkreset / wcr` — Resets all unprotected chunks across the world. |
| ConsoleCmdXui | class | ConsoleCmdAbstract | ConsoleCmdXui.cs:6 | 251 | консоль: `xui` — Execute XUi operations |
| ConsoleCommandUnlockInventories | class | ConsoleCmdAbstract | ConsoleCommandUnlockInventories.cs:5 | 42 | консоль: `unlock` — Force unlock inventories for everyone or a specific player. |
| ConsoleConnectionAbstract | class | IConsoleConnection | ConsoleConnectionAbstract.cs:5 | 42 | методы: SendLines, SendLine, SendLog, GetDescription, EnableLogLevel |
| ConsoleHelper | class |  | ConsoleHelper.cs:5 | 155 | методы: ParseParamBool, ParseParamEntityIdToEntity, ParseParamEntityIdToClientInfo, ParseParamSteamGroupIdValid, ParamIsLocalPlayer |
| DynamicMeshConsoleCmd | class | ConsoleCmdAbstract | DynamicMeshConsoleCmd.cs:13 | 1153 | консоль: `zz` |
| DynamicMeshDebugConsoleCmd | class | ConsoleCmdAbstract | DynamicMeshDebugConsoleCmd.cs:7 | 162 | консоль: `zd` |
| IConsoleCommand | interface |  | IConsoleCommand.cs:5 | 39 | Интерфейс консольной команды |
| IConsoleConnection | interface |  | IConsoleConnection.cs:5 | 12 | интерфейс: SendLines, SendLine, SendLog, EnableLogLevel |
| IConsoleServer | interface |  | IConsoleServer.cs:4 | 8 | интерфейс: Disconnect, SendLine, SendLog |
| SdtdConsole | class | SingletonMonoBehaviour<SdtdConsole> | SdtdConsole.cs:7 | 373 | Консоль: RegisterCommands (рефлексия по IConsoleCommand), ExecuteSync, серверы (telnet, web) |
| SdtdConsole.CommandInstance | class |  | SdtdConsole.cs:9 | 13 |  |
| TelnetConsole | class | IConsoleServer | TelnetConsole.cs:7 | 175 | методы: RegisterFailedLogin, ConnectionClosed, Disconnect, SendLine, SendLog |
| TelnetConsole.LoginAttempts | class |  | TelnetConsole.cs:9 | 25 | методы: LogAttempt, IsBanned |
