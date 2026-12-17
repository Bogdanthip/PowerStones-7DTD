# 07. КОНСОЛЬНЫЕ КОМАНДЫ (191 класс, из `console_commands.csv` + привязка к файлам)

Команды регистрируются рефлексией (`SdtdConsole.RegisterCommands`): любой класс, реализующий `IConsoleCommand` (в т.ч. из DLL мода), становится командой; конфликт алиасов → warning, второй не регистрируется. База — `ConsoleCmdAbstract` (`getCommands`, `getDescription`, `Execute(List<string>, CommandSenderInfo)`, `DefaultPermissionLevel`, `IsExecuteOnClient`, `AllowedInMainMenu`).

| Класс | Команда(ы) | Описание из кода | Файл:строка |
|---|---|---|---|
| AdminSpeedConsoleCmd | `as` |  | AdminSpeedConsoleCmd.cs:5 |
| ConsoleCmdAI | `ai` | AI commands | ConsoleCmdAI.cs:5 |
| ConsoleCmdAIDirectorDebug | `aiddebug` | Toggles AIDirector debug output. | ConsoleCmdAIDirectorDebug.cs:5 |
| ConsoleCmdAIDirectorShowNextWanderingHordeTime | `shownexthordetime` | Displays the wandering horde time | ConsoleCmdAIDirectorShowNextWanderingHordeTime.cs:4 |
| ConsoleCmdAIDirectorSpawnAirDrop | `spawnairdrop` | Spawns an air drop | ConsoleCmdAIDirectorSpawnAirDrop.cs:4 |
| ConsoleCmdAIDirectorSpawnHorde | `spawnwandering | spawnw` | Spawn wandering entities | ConsoleCmdAIDirectorSpawnHorde.cs:4 |
| ConsoleCmdAIDirectorSpawnScouts | `spawnscouts` | Spawns zombie scouts | ConsoleCmdAIDirectorSpawnScouts.cs:5 |
| ConsoleCmdAIDirectorSpawnSupplyCrate | `spawnsupplycrate` | Spawns a supply crate where the player is | ConsoleCmdAIDirectorSpawnSupplyCrate.cs:5 |
| ConsoleCmdAccDecay | `AccDecay | SetAccDecay | SetAccuracyDecay | sad` | Accuracy Decay for guns, show/hide/reset/<Decimal value> | ConsoleCmdAccDecay.cs:4 |
| ConsoleCmdAdmin | `admin` | Manage user permission levels | ConsoleCmdAdmin.cs:5 |
| ConsoleCmdAudioManager | `audio` | Watch audio stats | ConsoleCmdAudioManager.cs:5 |
| ConsoleCmdAutoMove | `automove` | Player auto movement | ConsoleCmdAutoMove.cs:6 |
| ConsoleCmdAutomation | `automation | auto` | Automation Script Runner | ConsoleCmdAutomation.cs:6 |
| ConsoleCmdBan | `ban` | Manage ban entries | ConsoleCmdBan.cs:7 |
| ConsoleCmdBents | `bents` | Switches block entities on/off or counts them | ConsoleCmdBents.cs:5 |
| ConsoleCmdBuff | `buff` | Applies a buff to the local player | ConsoleCmdBuff.cs:6 |
| ConsoleCmdBuffPlayer | `buffplayer` | Apply a buff to a player | ConsoleCmdBuffPlayer.cs:4 |
| ConsoleCmdBugReportOcclusionManager | `testoccreport | toccr` | Test the occlusion manager self reporting to backtrace, requires Backtrace to be enabled at build creation | ConsoleCmdBugReportOcclusionManager.cs:4 |
| ConsoleCmdCCPhysics | `ccphysics` | Enables or disables changes to CCPhysics layer interactions. Reloading the game session may be necessary to fully apply if changed. | ConsoleCmdCCPhysics.cs:6 |
| ConsoleCmdCVar | `cvar` | Commands to set, get, track or list CVars. | ConsoleCmdCVar.cs:4 |
| ConsoleCmdCamera | `camera | cam` | Lock/unlock camera movement or load/save a specific camera position | ConsoleCmdCamera.cs:4 |
| ConsoleCmdCensor | `testCensor | tcc` | Censorship testing toggle. | ConsoleCmdCensor.cs:4 |
| ConsoleCmdChallenges | `challenges` | Complete certain challenges | ConsoleCmdChallenges.cs:7 |
| ConsoleCmdChunkCache | `chunkcache | cc` | shows all loaded chunks in cache | ConsoleCmdChunkCache.cs:4 |
| ConsoleCmdChunkReset | `chunkreset | cr` | resets the specified chunks | ConsoleCmdChunkReset.cs:6 |
| ConsoleCmdCommandPermissions | `commandpermission | cp` | Manage command permission levels | ConsoleCmdCommandPermissions.cs:5 |
| ConsoleCmdConfig | `config` | Import/export config data from/to external file | ConsoleCmdConfig.cs:5 |
| ConsoleCmdCreateWebUser | `createwebuser` | Create a web dashboard user account | ConsoleCmdCreateWebUser.cs:8 |
| ConsoleCmdCreativeMenu | `creativemenu | cm` | enables/disables the creativemenu | ConsoleCmdCreativeMenu.cs:5 |
| ConsoleCmdDMS | `dms` | Gives control over Dynamic Music functionality. | ConsoleCmdDMS.cs:5 |
| ConsoleCmdDamageReset | `damagereset` | Reset damage on all blocks in the currently loaded POI | ConsoleCmdDamageReset.cs:4 |
| ConsoleCmdDebuff | `debuff` | Removes a buff from the local player | ConsoleCmdDebuff.cs:5 |
| ConsoleCmdDebuffPlayer | `debuffplayer` | Remove a buff from a player | ConsoleCmdDebuffPlayer.cs:4 |
| ConsoleCmdDebugGameStats | `debuggamestats` | GameStats commands | ConsoleCmdDebugGameStats.cs:7 |
| ConsoleCmdDebugJiggle | `debugjiggle | dgj` |  | ConsoleCmdDebugJiggle.cs:4 |
| ConsoleCmdDebugMenu | `debugmenu | dm` | enables/disables the debugmenu  | ConsoleCmdDebugMenu.cs:4 |
| ConsoleCmdDebugPanels | `debugpanels` | allows usage of debug display panels (F3 menu) via command console | ConsoleCmdDebugPanels.cs:5 |
| ConsoleCmdDebugShot | `debugshot | dbs` | Creates a screenshot with some debug information | ConsoleCmdDebugShot.cs:5 |
| ConsoleCmdDebugWeather | `debugweather` | Dumps internal weather state to the console. | ConsoleCmdDebugWeather.cs:5 |
| ConsoleCmdDecoMgr | `decomgr` | \"decomgr\": Saves a debug texture visualising the DecoOccupiedMap.\n\"decomgr state\": Saves a debug texture visualising the location/state of all of the DecoObjects saved in decorations.7dtd. | ConsoleCmdDecoMgr.cs:5 |
| ConsoleCmdDiscord | `discord | dc` | Toggle Discord debug window | ConsoleCmdDiscord.cs:5 |
| ConsoleCmdDismemberment | `testDismemberment | tds` | Dismemberment testing toggle. | ConsoleCmdDismemberment.cs:5 |
| ConsoleCmdDynamicProperties | `dynamicproperties | dprop` | Dynamic Properties debugging | ConsoleCmdDynamicProperties.cs:5 |
| ConsoleCmdExhausted | `exhausted` | Makes the player exhausted. | ConsoleCmdExhausted.cs:4 |
| ConsoleCmdExportCurrentConfigs | `exportcurrentconfigs` | Exports the current game config XMLs | ConsoleCmdExportCurrentConfigs.cs:6 |
| ConsoleCmdExportPrefab | `exportprefab` | Exports a prefab from a world area | ConsoleCmdExportPrefab.cs:4 |
| ConsoleCmdFallingBlocks | `fallingblocks | fb` | FallingBlocks WIP Settings | ConsoleCmdFallingBlocks.cs:5 |
| ConsoleCmdFloatingOrigin | `floatingorigin | fo` |  | ConsoleCmdFloatingOrigin.cs:5 |
| ConsoleCmdForceEventDate | `ForceEventDate` | Specify date for testing event dates | ConsoleCmdForceEventDate.cs:5 |
| ConsoleCmdFov | `fov` | Camera field of view | ConsoleCmdFov.cs:4 |
| ConsoleCmdGameStage | `gamestage` | Shows the gamestage of the local player | ConsoleCmdGameStage.cs:5 |
| ConsoleCmdGetGamePrefs | `getgamepref | gg` | Gets game preferences | ConsoleCmdGetGamePrefs.cs:5 |
| ConsoleCmdGetGameStats | `getgamestat | ggs` | Gets game stats | ConsoleCmdGetGameStats.cs:5 |
| ConsoleCmdGetLogfilePath | `getlogpath | glp` | Get the path of the logfile the game currently writes to | ConsoleCmdGetLogfilePath.cs:5 |
| ConsoleCmdGetOptions | `getoptions` | Gets game options | ConsoleCmdGetOptions.cs:6 |
| ConsoleCmdGetSandboxOptions | `getsandboxoptions | gso` | Gets the current game's Sandbox Options | ConsoleCmdGetSandboxOptions.cs:6 |
| ConsoleCmdGetTime | `gettime | gt` | Get the current game time | ConsoleCmdGetTime.cs:5 |
| ConsoleCmdGfx | `gfx` | Graphics commands | ConsoleCmdGfx.cs:12 |
| ConsoleCmdGive | `give` | give an item to a player (entity id or name) | ConsoleCmdGive.cs:5 |
| ConsoleCmdGiveQualityItem | `giveself` | usage: giveself itemName [qualityLevel= ] [count=1] [putInInventory=false] [spawnWithMods=true] | ConsoleCmdGiveQualityItem.cs:6 |
| ConsoleCmdGiveQuest | `givequest` | Gives a quest to the player or add to quest tier | ConsoleCmdGiveQuest.cs:5 |
| ConsoleCmdGiveXp | `givexp` | Give XP to a player | ConsoleCmdGiveXp.cs:5 |
| ConsoleCmdGraph | `graph` | Draws graphs on screen | ConsoleCmdGraph.cs:6 |
| ConsoleCmdHelp | `help` | Help on console and specific commands | ConsoleCmdHelp.cs:7 |
| ConsoleCmdJunkDrone | `junkDrone | jd` | Local player junk drone commands. | ConsoleCmdJunkDrone.cs:5 |
| ConsoleCmdKick | `kick` | Kicks user with optional reason. \"kick playername reason\" | ConsoleCmdKick.cs:5 |
| ConsoleCmdKickAll | `kickall` | Kicks all users with optional reason. \"kickall reason\" | ConsoleCmdKickAll.cs:6 |
| ConsoleCmdKill | `kill` | Kill a given entity | ConsoleCmdKill.cs:4 |
| ConsoleCmdKillAll | `killall` | Kill all entities | ConsoleCmdKillAll.cs:4 |
| ConsoleCmdLights | `lights` | Light debugging | ConsoleCmdLights.cs:6 |
| ConsoleCmdListDLC | `listdlc | dlcs` | List the available DLC and their current entitlement status. | ConsoleCmdListDLC.cs:6 |
| ConsoleCmdListEntities | `listents | le` | lists all entities | ConsoleCmdListEntities.cs:5 |
| ConsoleCmdListGameObjects | `lgo | listgameobjects` | List all active game objects | ConsoleCmdListGameObjects.cs:5 |
| ConsoleCmdListItems | `listitems | li` | lists all items that contain the given substring | ConsoleCmdListItems.cs:5 |
| ConsoleCmdListPlayerIds | `listplayerids | lpi` | Lists all players with their IDs for ingame commands | ConsoleCmdListPlayerIds.cs:5 |
| ConsoleCmdListPlayers | `listplayers | lp` | lists all players | ConsoleCmdListPlayers.cs:5 |
| ConsoleCmdListThreads | `listthreads | lt` | lists all threads | ConsoleCmdListThreads.cs:4 |
| ConsoleCmdLogChunkGenerationDebugInfo | `lcg | logChunkGenerationState` | Log the chunk generation debug information for testing purposes. | ConsoleCmdLogChunkGenerationDebugInfo.cs:4 |
| ConsoleCmdLogEnvironment | `logenv` | Log the process environment variables | ConsoleCmdLogEnvironment.cs:6 |
| ConsoleCmdLogGameState | `loggamestate | lgs` | Log the current state of the game | ConsoleCmdLogGameState.cs:6 |
| ConsoleCmdLogLevel | `loglevel` | Telnet/Web only: Select which types of log messages are shown | ConsoleCmdLogLevel.cs:6 |
| ConsoleCmdLogOwnedEntities | `playerOwnedEntities | poe` | Lists player owned entities. | ConsoleCmdLogOwnedEntities.cs:6 |
| ConsoleCmdLoot | `loot` | Loot commands | ConsoleCmdLoot.cs:4 |
| ConsoleCmdMapData | `mapdata` | Writes some map data to an image | ConsoleCmdMapData.cs:5 |
| ConsoleCmdMem | `mem` | Prints memory information and unloads resources or changes garbage collector | ConsoleCmdMem.cs:8 |
| ConsoleCmdMemCl | `memcl` | Prints memory information on client and calls garbage collector | ConsoleCmdMemCl.cs:3 |
| ConsoleCmdMemoryProfiler | `memprofile | mprof` | Toggles screen Memory Profiler UI | ConsoleCmdMemoryProfiler.cs:5 |
| ConsoleCmdMeshDataManager | `meshdatamanager | mdm` | Toggle the MeshDataManager | ConsoleCmdMeshDataManager.cs:5 |
| ConsoleCmdMumblePositionalAudio | `mumblepositionalaudio | mpa` | Mumble Positional Audio related tools | ConsoleCmdMumblePositionalAudio.cs:4 |
| ConsoleCmdNetworkClient | `networkclient | netc` | Client side network commands | ConsoleCmdNetworkClient.cs:3 |
| ConsoleCmdNetworkServer | `networkserver | nets` | Server side network commands | ConsoleCmdNetworkServer.cs:4 |
| ConsoleCmdNewAvatarTest | `na` | Test new HD stuff. | ConsoleCmdNewAvatarTest.cs:4 |
| ConsoleCmdNewWeatherSurvival | `newweathersurvival` | Enables/disables new weather survival | ConsoleCmdNewWeatherSurvival.cs:4 |
| ConsoleCmdOcclusion | `occlusion` | Control OcclusionManager | ConsoleCmdOcclusion.cs:4 |
| ConsoleCmdOverlapRecovery | `overlap` | Toggle LocalPlayer's Character Controller Overlap Recovery | ConsoleCmdOverlapRecovery.cs:4 |
| ConsoleCmdOverrideServerMaxPlayerCount | `overridemaxplayercount` | Override Max Server Player Count | ConsoleCmdOverrideServerMaxPlayerCount.cs:4 |
| ConsoleCmdPIRS | `pirs` | tbd | ConsoleCmdPIRS.cs:7 |
| ConsoleCmdPOIWaypoints | `poiwaypoints | pwp` | Adds waypoints for specified POIs. | ConsoleCmdPOIWaypoints.cs:5 |
| ConsoleCmdPPList | `pplist` | Lists all PersistentPlayer data | ConsoleCmdPPList.cs:4 |
| ConsoleCmdPathTest | `pathtest` | enable a path testing utility mode | ConsoleCmdPathTest.cs:12 |
| ConsoleCmdPerformanceProfiler | `performanceprofiler | pp` | Performance Profiling Utility | ConsoleCmdPerformanceProfiler.cs:5 |
| ConsoleCmdPermissionsAllowed | `permissionsallowed | pallowed | pa` | Apply a mask to permissions for testing purposes (respects the existing conditions though). | ConsoleCmdPermissionsAllowed.cs:9 |
| ConsoleCmdPlaceBlockRotations | `placeblockrotations | pbr` | Places all rotations of the currently held block | ConsoleCmdPlaceBlockRotations.cs:6 |
| ConsoleCmdPlaceBlockShapes | `placeblockshapes | pbs` | Places all shapes of the currently held variant helper block | ConsoleCmdPlaceBlockShapes.cs:5 |
| ConsoleCmdPlaceObserver | `chunkobserver | co` | Place a chunk observer on a given position. | ConsoleCmdPlaceObserver.cs:5 |
| ConsoleCmdPlayerVisitMap | `playervisitmap | pvm` | Teleports the player through a rectangular area with optional memory logging | ConsoleCmdPlayerVisitMap.cs:9 |
| ConsoleCmdPois | `pois` | Switches distant POIs on/off | ConsoleCmdPois.cs:5 |
| ConsoleCmdPrefab | `prefab` | Prefab commands | ConsoleCmdPrefab.cs:7 |
| ConsoleCmdPrefabEditor | `prefabeditor | prefabedit | predit` | Open the Prefab Editor | ConsoleCmdPrefabEditor.cs:4 |
| ConsoleCmdPrefabUpdater | `prefabupdater` |  | ConsoleCmdPrefabUpdater.cs:6 |
| ConsoleCmdPrintChunkExpiryInfo | `expiryinfo` | Prints location and expiry day/time for the next [x] chunks set to expire. | ConsoleCmdPrintChunkExpiryInfo.cs:6 |
| ConsoleCmdProfileNetwork | `profilenetwork` | Writes network profiling information | ConsoleCmdProfileNetwork.cs:9 |
| ConsoleCmdProfiler | `profiler` | Utilities for collection profiling data from a variety of sources | ConsoleCmdProfiler.cs:6 |
| ConsoleCmdProfiling | `profiling` | Enable Unity profiling for 300 frames | ConsoleCmdProfiling.cs:7 |
| ConsoleCmdRegionReset | `regionreset | rr` | Resets chunks within a target region, or for the entire map. | ConsoleCmdRegionReset.cs:4 |
| ConsoleCmdReloadEntityClasses | `reloadentityclasses | rec` | reloads entityclasses xml data. | ConsoleCmdReloadEntityClasses.cs:4 |
| ConsoleCmdRemoveQuest | `removequest` | usage: removequest questname | ConsoleCmdRemoveQuest.cs:5 |
| ConsoleCmdRepairChunkDensity | `repairchunkdensity | rcd` | check and optionally fix densities of a chunk | ConsoleCmdRepairChunkDensity.cs:5 |
| ConsoleCmdResetAchievementStats | `resetallstats` | Resets all achievement stats (and achievements when parameter is true) | ConsoleCmdResetAchievementStats.cs:5 |
| ConsoleCmdSDCS | `sdcs` | Control entity sex, race, and variant | ConsoleCmdSDCS.cs:5 |
| ConsoleCmdSaveChunkAgeMap | `agemap` | Output debug map for chunk age/protection/save status. | ConsoleCmdSaveChunkAgeMap.cs:5 |
| ConsoleCmdSaveDataManagerInfo | `sdminfo` | SaveDataManager Information | ConsoleCmdSaveDataManagerInfo.cs:6 |
| ConsoleCmdSaveWorld | `saveworld | sa` | Saves the world manually. | ConsoleCmdSaveWorld.cs:5 |
| ConsoleCmdScreenEffect | `ScreenEffect` | Sets a screen effect | ConsoleCmdScreenEffect.cs:4 |
| ConsoleCmdSelfExp | `giveselfxp` | usage: giveselfxp 10000 | ConsoleCmdSelfExp.cs:6 |
| ConsoleCmdServerJunkDrone | `jds` | Server junk drone commands. | ConsoleCmdServerJunkDrone.cs:6 |
| ConsoleCmdServerMessage | `say` | Sends a message to all connected clients | ConsoleCmdServerMessage.cs:5 |
| ConsoleCmdSetGamePref | `setgamepref | sg` | sets a game pref | ConsoleCmdSetGamePref.cs:5 |
| ConsoleCmdSetGameStat | `setgamestat | sgs` | sets a game stat | ConsoleCmdSetGameStat.cs:5 |
| ConsoleCmdSetTargetFps | `settargetfps` | Set the target FPS the game should run at (upper limit) | ConsoleCmdSetTargetFps.cs:5 |
| ConsoleCmdSetTempUnit | `settempunit | stu` | Set the current temperature units. | ConsoleCmdSetTempUnit.cs:4 |
| ConsoleCmdSetTime | `settime | st` | Set the current game time | ConsoleCmdSetTime.cs:4 |
| ConsoleCmdSetTriggerEffect | `sette` | Sets the UseTriggerEffects flag, if true controller trigger effects are to be used | ConsoleCmdSetTriggerEffect.cs:4 |
| ConsoleCmdSetWaterValue | `setwatervalue | swv` | Sets the water value for all flow-permitting blocks within the current selection area, specified in the range of 0 (empty) to 1 (full). | ConsoleCmdSetWaterValue.cs:4 |
| ConsoleCmdShow | `show` | Shows custom layers of rendering. | ConsoleCmdShow.cs:5 |
| ConsoleCmdShowAlbedo | `showalbedo | albedo` | enables/disables display of albedo in gBuffer | ConsoleCmdShowAlbedo.cs:4 |
| ConsoleCmdShowChunkData | `showchunkdata | sc` | shows some date of the current chunk | ConsoleCmdShowChunkData.cs:5 |
| ConsoleCmdShowClouds | `showClouds` | Artist command to show one layer of clouds. | ConsoleCmdShowClouds.cs:5 |
| ConsoleCmdShowHits | `showhits` | Show hit entity info | ConsoleCmdShowHits.cs:4 |
| ConsoleCmdShowNormals | `shownormals | norms` | enables/disables display of normal maps in gBuffer | ConsoleCmdShowNormals.cs:4 |
| ConsoleCmdShowSpecular | `showspecular | spec` | enables/disables display of specular values in gBuffer | ConsoleCmdShowSpecular.cs:4 |
| ConsoleCmdShowSwings | `showswings` | Show melee swing arc rays | ConsoleCmdShowSwings.cs:5 |
| ConsoleCmdShowTriggers | `showtriggers` | Sets the visibility of the block triggers. | ConsoleCmdShowTriggers.cs:4 |
| ConsoleCmdShutdown | `shutdown` | shuts down the game | ConsoleCmdShutdown.cs:5 |
| ConsoleCmdSignEditorDebug | `signeditordebug | sed` | Toggles visibility of the Sign Editor debug panel.  | ConsoleCmdSignEditorDebug.cs:4 |
| ConsoleCmdSignTextureManager | `signtexman | stm` | Allows enabling/disabling the Sign Texture Manager and configuring various baking settings. | ConsoleCmdSignTextureManager.cs:5 |
| ConsoleCmdSleep | `sleep` | Makes the main thread sleep for the given number of seconds (allows decimals) | ConsoleCmdSleep.cs:5 |
| ConsoleCmdSleeper | `sleeper` | Drawn or list sleeper info | ConsoleCmdSleeper.cs:6 |
| ConsoleCmdSmoothPOI | `smoothpoi` | Smoothens the POI | ConsoleCmdSmoothPOI.cs:5 |
| ConsoleCmdSmoothWorldAll | `smoothworldall | swa` | Applies some batched smoothing commands. | ConsoleCmdSmoothWorldAll.cs:6 |
| ConsoleCmdSpawnEntity | `spawnentity | se` | spawns an entity | ConsoleCmdSpawnEntity.cs:5 |
| ConsoleCmdSpawnEntityAt | `spawnentityat | sea` | Spawns an entity at a give position | ConsoleCmdSpawnEntityAt.cs:6 |
| ConsoleCmdSpawnScreen | `SpawnScreen` | Display SpawnScreen | ConsoleCmdSpawnScreen.cs:5 |
| ConsoleCmdSpectatorMode | `spectator | spectatormode | sm` | enables/disables spectator mode | ConsoleCmdSpectatorMode.cs:4 |
| ConsoleCmdSpectrum | `spectrum` | Force a particular lighting spectrum. | ConsoleCmdSpectrum.cs:4 |
| ConsoleCmdSquareSpiral | `squarespiral | sqs` | Move the player chunk by chunk in a square spiral. Will start off paused and required un-pausing. Also gives god mode and flying at the start. | ConsoleCmdSquareSpiral.cs:7 |
| ConsoleCmdStab | `stab` | stability | ConsoleCmdStab.cs:4 |
| ConsoleCmdStarve | `starve | hungry | food` | Makes the player starve (optionally specify the amount of food you want to have in percent). | ConsoleCmdStarve.cs:5 |
| ConsoleCmdSwitchView | `switchview | sv` | Switch between fpv and tpv | ConsoleCmdSwitchView.cs:4 |
| ConsoleCmdSystemInfo | `SystemInfo` | List SystemInfo | ConsoleCmdSystemInfo.cs:5 |
| ConsoleCmdTeleport | `teleport | tp` | Teleport the local player | ConsoleCmdTeleport.cs:6 |
| ConsoleCmdTeleportPlayer | `teleportplayer | tele` | Teleport a given player | ConsoleCmdTeleportPlayer.cs:6 |
| ConsoleCmdTeleportPoi | `tppoi` | Open POI Teleporter window | ConsoleCmdTeleportPoi.cs:4 |
| ConsoleCmdTeleportPoiRelative | `teleportpoirelative | tppr` | Teleport the local player within the current POI | ConsoleCmdTeleportPoiRelative.cs:5 |
| ConsoleCmdTestLoop | `testloop` | Test code in a loop | ConsoleCmdTestLoop.cs:5 |
| ConsoleCmdThirsty | `thirsty` | Makes the player thirsty (optionally specify the amount of water you want to have in percent). | ConsoleCmdThirsty.cs:5 |
| ConsoleCmdTraderArea | `traderarea` | ... | ConsoleCmdTraderArea.cs:4 |
| ConsoleCmdTransformDebug | `transformdebug | tdbg` | Transform Debugging | ConsoleCmdTransformDebug.cs:4 |
| ConsoleCmdTrees | `trees` | Switches trees on/off | ConsoleCmdTrees.cs:4 |
| ConsoleCmdTwitchAdminCommand | `twitchadmin` | Twitch Admin Commands | ConsoleCmdTwitchAdminCommand.cs:7 |
| ConsoleCmdTwitchCommand | `twitch` | usage: twitch <command> <params> | ConsoleCmdTwitchCommand.cs:6 |
| ConsoleCmdUIOptions | `uioptions | uio` | Allows overriding of some options that control the presentation of the UI | ConsoleCmdUIOptions.cs:4 |
| ConsoleCmdVersion | `version` | Get the currently running version of the game and loaded mods | ConsoleCmdVersion.cs:5 |
| ConsoleCmdVersionUi | `versionui` | Toggle version number display | ConsoleCmdVersionUi.cs:5 |
| ConsoleCmdVisitMap | `visitmap` | Visit an given area of the map. Optionally run the density check on each visited chunk. | ConsoleCmdVisitMap.cs:6 |
| ConsoleCmdVisitPois | `vpois | visitpois` |  | ConsoleCmdVisitPois.cs:6 |
| ConsoleCmdWeather | `weather` | Control weather settings | ConsoleCmdWeather.cs:5 |
| ConsoleCmdWeatherSurvival | `weathersurvival` | Enables/disables weather survival | ConsoleCmdWeatherSurvival.cs:4 |
| ConsoleCmdWhitelist | `whitelist` | Manage whitelist entries | ConsoleCmdWhitelist.cs:5 |
| ConsoleCmdWorkstationMaterials | `wsmats | workstationmaterials` | Set material counts on workstations. | ConsoleCmdWorkstationMaterials.cs:5 |
| ConsoleCmdWorldChunkReset | `worldchunkreset | wcr` | Resets all unprotected chunks across the world. | ConsoleCmdWorldChunkReset.cs:4 |
| ConsoleCmdXui | `xui` | Execute XUi operations | ConsoleCmdXui.cs:6 |
| ConsoleCommandUnlockInventories | `unlock` | Force unlock inventories for everyone or a specific player. | ConsoleCommandUnlockInventories.cs:5 |
| DynamicMeshConsoleCmd | `zz` |  | DynamicMeshConsoleCmd.cs:13 |
| DynamicMeshDebugConsoleCmd | `zd` |  | DynamicMeshDebugConsoleCmd.cs:7 |
| MapRendering.Commands.EnableRendering | `enablerendering` | Disable live map rendering |  |
| MapRendering.Commands.RenderMap | `rendermap` | render the current map to a file |  |
| Webserver.Commands.EnableOpenIDDebug | `openiddebug` | enable/disable OpenID debugging |  |
| Webserver.Commands.WebPermissionsCmd | `webpermission` | Manage web permission levels |  |
| Webserver.Commands.WebTokens | `webtokens` | Manage web tokens |  |
| Webserver.FileCache.InvalidateCachesCmd | `invalidatecaches` | Invalidate contents of web file caches |  |
