# Домен WEBSERVER: Встроенный веб-сервер/REST API/карта

Типов (с вложенными): 91; верхнего уровня: 80; файлов: 80; строк кода ≈ 8555.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AbsEvent | class |  | Webserver.SSE/AbsEvent.cs:8 | 123 | методы: AddListener, ProcessSendQueue, DefaultPermissionLevel, ClientClosed |
| AbsHandler | class |  | Webserver.UrlHandlers/AbsHandler.cs:5 | 41 | методы: HandleRequest, IsAuthorizedForHandler, Shutdown, SetBasePathAndParent |
| AbsRestApi | class | AbsWebAPI | Webserver.WebAPI/AbsRestApi.cs:11 | 196 | методы: HandleRequest, Authorized, DefaultMethodPermissionLevels |
| AbstractCache | class |  | Webserver.FileCache/AbstractCache.cs:5 | 30 | методы: GetFileContent, Invalidate, InvalidateAllCaches |
| AbsWebAPI | class |  | Webserver.WebAPI/AbsWebAPI.cs:5 | 43 | методы: HandleRequest, Authorized, DefaultPermissionLevel |
| AdminApiTokens | class | AdminSectionAbs | Webserver.Permissions/AdminApiTokens.cs:6 | 155 | методы: Clear, Save, AddToken, RemoveToken, GetTokens |
| AdminApiTokens.ApiToken | struct |  | Webserver.Permissions/AdminApiTokens.cs:8 | 42 | методы: ToXml, TryParse |
| AdminWebModules | class | AdminSectionAbs | Webserver.Permissions/AdminWebModules.cs:9 | 343 | методы: Clear, Save, AddModule, RemoveModule, GetModules |
| AdminWebModules.WebModule | struct |  | Webserver.Permissions/AdminWebModules.cs:11 | 188 | методы: ToXml, TryParse, SetLevelGlobal, SetLevelForMethod, FixPermissionLevelsFromKnownModule |
| AdminWebUsers | class | AdminSectionAbs | Webserver.Permissions/AdminWebUsers.cs:9 | 168 | методы: Clear, Save, AddUser, RemoveUser, GetUsers |
| AdminWebUsers.WebUser | struct |  | Webserver.Permissions/AdminWebUsers.cs:11 | 64 | методы: ToXml, TryParse, ValidatePassword |
| Animal | class | AbsRestApi | Webserver.WebAPI.APIs.WorldState/Animal.cs:8 | 45 |  |
| Animals | class | EntityFilterList<EntityAnimal> | Webserver.LiveData/Animals.cs:3 | 14 |  |
| ApiHandler | class | AbsHandler | Webserver.UrlHandlers/ApiHandler.cs:9 | 123 | методы: SetBasePathAndParent, HandleRequest |
| Blacklist | class | AbsRestApi | Webserver.WebAPI.APIs.Permissions/Blacklist.cs:8 | 137 | методы: DefaultMethodPermissionLevels |
| Bloodmoon | class | AbsRestApi | Webserver.WebAPI.APIs.WorldState/Bloodmoon.cs:6 | 38 |  |
| Command | class | AbsRestApi | Webserver.WebAPI.APIs/Command.cs:8 | 142 | методы: DefaultPermissionLevel, DefaultMethodPermissionLevels |
| CommandPermissions | class | AbsRestApi | Webserver.WebAPI.APIs.Permissions/CommandPermissions.cs:8 | 128 | методы: DefaultMethodPermissionLevels |
| ConnectionHandler | class |  | Webserver/ConnectionHandler.cs:7 | 36 | методы: IsLoggedIn, LogOut, LogIn, SendLine |
| Constants | class |  | MapRendering/Constants.cs:5 | 18 |  |
| DirectAccess | class | AbstractCache | Webserver.FileCache/DirectAccess.cs:6 | 20 | методы: GetFileContent, Invalidate |
| EApiErrorCode | enum |  | Webserver.WebAPI/EApiErrorCode.cs:3 | 36 | enum (33): NO_PERMISSION, NO_USER, INVALID_USER, NO_OR_INVALID_BANNED_UNTIL, NO_COMMAND, UNKNOWN_COMMAND… |
| EnableOpenIDDebug | class | ConsoleCmdAbstract | Webserver.Commands/EnableOpenIDDebug.cs:6 | 26 | методы: Execute |
| EnableRendering | class | ConsoleCmdAbstract | MapRendering.Commands/EnableRendering.cs:6 | 32 | методы: Execute |
| EntityClass | class | AbsRestApi | Webserver.WebAPI.APIs.GameData/EntityClass.cs:7 | 65 | сущность (база AbsRestApi) |
| EntityFilterList | class |  | Webserver.LiveData/EntityFilterList.cs:6 | 54 | методы: Get, GetCount |
| ERequestMethod | enum |  | Webserver/ERequestMethod.cs:3 | 11 | enum (8): Other, GET, POST, PUT, DELETE, HEAD… |
| ESseClientWriteResult | enum |  | Webserver.SSE/ESseClientWriteResult.cs:3 | 6 | enum (3): Ok, Closed, Error |
| EventLog | class | AbsEvent | Webserver.SSE/EventLog.cs:8 | 17 |  |
| GamePrefs | class | KeyValueListAbs | Webserver.WebAPI.APIs.ServerState/GamePrefs.cs:7 | 49 |  |
| GameStats | class | KeyValueListAbs | Webserver.WebAPI.APIs.ServerState/GameStats.cs:6 | 32 |  |
| Hostile | class | AbsRestApi | Webserver.WebAPI.APIs.WorldState/Hostile.cs:8 | 45 |  |
| Hostiles | class | EntityFilterList<EntityEnemy> | Webserver.LiveData/Hostiles.cs:3 | 14 |  |
| InvalidateCachesCmd | class | ConsoleCmdAbstract | Webserver.FileCache/InvalidateCachesCmd.cs:6 | 27 | методы: Execute |
| Item | class | AbsRestApi | Webserver.WebAPI.APIs.GameData/Item.cs:6 | 60 | методы: DefaultPermissionLevel |
| ItemIconHandler | class | AbsHandler | Webserver.UrlHandlers/ItemIconHandler.cs:10 | 258 | методы: HandleRequest, LoadIcons |
| ItemIconHandler.LoadingStats | class |  | Webserver.UrlHandlers/ItemIconHandler.cs:12 | 15 |  |
| JsonCommons | class |  | Webserver.WebAPI/JsonCommons.cs:9 | 223 | методы: WriteVector3I, WriteVector3, WriteVector2I, WriteVector2, WriteGameTimeObject |
| KeyValueListAbs | class | AbsRestApi | Webserver.WebAPI.APIs.ServerState/KeyValueListAbs.cs:6 | 177 |  |
| LogApi | class | AbsRestApi | Webserver.WebAPI.APIs/LogApi.cs:7 | 101 | методы: WriteLogMessageObject |
| LogBuffer | class |  | Webserver/LogBuffer.cs:7 | 175 | методы: Init, GetRange |
| LogBuffer.LogEntry | class |  | Webserver/LogBuffer.cs:9 | 27 |  |
| Map | class | AbsRestApi | MapRendering.Api/Map.cs:9 | 52 | методы: DefaultMethodPermissionLevels |
| MapRenderBlockBuffer | class |  | MapRendering/MapRenderBlockBuffer.cs:8 | 197 | методы: ResetBlock, SaveBlock, LoadBlock, SetPart, GetHalfScaled |
| MapRenderer | class |  | MapRendering/MapRenderer.cs:13 | 411 | методы: GetTileCache, Shutdown, RenderSingleChunk, RenderFullMap |
| MapRendering | class |  | MapRendering/MapRendering.cs:6 | 41 | методы: Init |
| MapTileCache | class | AbstractCache | MapRendering/MapTileCache.cs:8 | 156 | методы: SetZoomCount, LoadTile, SaveTile, ResetTile, GetFileContent |
| MapTileCache.CurrentZoomFile | class |  | MapRendering/MapTileCache.cs:10 | 7 |  |
| MimeType | class |  | Webserver/MimeType.cs:6 | 584 | методы: GetMimeType |
| Mods | class | AbsRestApi | Webserver.WebAPI.APIs.GameData/Mods.cs:6 | 89 | методы: DefaultPermissionLevel |
| Null | class | AbsWebAPI | Webserver.WebAPI/Null.cs:7 | 16 | методы: HandleRequest |
| OpenAPI | class | AbsRestApi | Webserver.WebAPI.APIs/OpenAPI.cs:6 | 27 | методы: DefaultPermissionLevel |
| OpenApiHelpers | class |  | Webserver.WebAPI/OpenApiHelpers.cs:12 | 295 | методы: LoadOpenApiSpec, LoadOpenApiSpec, RegisterCustomSpec, TryGetOpenApiSpec |
| OpenApiHelpers.OpenApiSpec | struct |  | Webserver.WebAPI/OpenApiHelpers.cs:14 | 7 |  |
| OpenID | class |  | Webserver/OpenID.cs:14 | 237 | методы: GetOpenIdLoginUrl, Validate |
| PermissionsApiHelpers | class |  | Webserver.WebAPI.APIs.Permissions/PermissionsApiHelpers.cs:6 | 35 | методы: TryParseId |
| PermissionUtils | class |  | Webserver.Permissions/PermissionUtils.cs:3 | 12 | методы: CanViewAllPlayers, CanViewAllClaims |
| Player | class | AbsRestApi | Webserver.WebAPI.APIs.WorldState/Player.cs:8 | 225 | методы: DefaultPermissionLevel |
| RegisterUser | class | AbsRestApi | Webserver.WebAPI.APIs.Permissions/RegisterUser.cs:13 | 102 | методы: DefaultPermissionLevel |
| RenderMap | class | ConsoleCmdAbstract | MapRendering.Commands/RenderMap.cs:6 | 26 | методы: Execute |
| RequestContext | class |  | Webserver/RequestContext.cs:6 | 38 |  |
| ResourceHelpers | class |  | Webserver/ResourceHelpers.cs:7 | 26 | методы: OpenManifestResource, GetManifestResourceText |
| RewriteHandler | class | AbsHandler | Webserver.UrlHandlers/RewriteHandler.cs:3 | 21 | методы: HandleRequest |
| SandboxSettings | class | AbsRestApi | Webserver.WebAPI.APIs.ServerState/SandboxSettings.cs:10 | 178 |  |
| SandboxSettings.SandboxOptionInfo | struct |  | Webserver.WebAPI.APIs.ServerState/SandboxSettings.cs:13 | 15 |  |
| SandboxSettings.SandboxOptionValue | struct |  | Webserver.WebAPI.APIs.ServerState/SandboxSettings.cs:29 | 12 |  |
| ServerInfo | class | KeyValueListAbs | Webserver.WebAPI.APIs.ServerState/ServerInfo.cs:7 | 37 | методы: DefaultPermissionLevel |
| ServerStats | class | AbsRestApi | Webserver.WebAPI.APIs.ServerState/ServerStats.cs:7 | 37 | методы: DefaultPermissionLevel |
| SessionHandler | class | AbsHandler | Webserver.UrlHandlers/SessionHandler.cs:11 | 190 | методы: HandleRequest, HandleUserPassLogin, HandleSteamLogin, HandleLogout, HandleSteamVerification |
| SimpleCache | class | AbstractCache | Webserver.FileCache/SimpleCache.cs:7 | 46 | методы: GetFileContent, Invalidate |
| SimpleRedirectHandler | class | AbsHandler | Webserver.UrlHandlers/SimpleRedirectHandler.cs:3 | 16 | методы: HandleRequest |
| SseClient | class |  | Webserver.SSE/SseClient.cs:11 | 79 | методы: Write, HandleKeepAlive |
| SseHandler | class | AbsHandler | Webserver.UrlHandlers/SseHandler.cs:10 | 175 | методы: SetBasePathAndParent, Shutdown, AddEvent, HandleRequest, SignalSendQueue |
| StaticHandler | class | AbsHandler | Webserver.UrlHandlers/StaticHandler.cs:6 | 37 | методы: HandleRequest |
| UserPermissions | class | AbsRestApi | Webserver.WebAPI.APIs.Permissions/UserPermissions.cs:8 | 182 | методы: DefaultMethodPermissionLevels |
| UserRegistrationTokens | class |  | Webserver/UserRegistrationTokens.cs:6 | 46 | методы: TryValidate, CreateToken |
| UserRegistrationTokens.RegistrationData | class |  | Webserver/UserRegistrationTokens.cs:8 | 18 |  |
| UserStatusHandler | class | AbsHandler | Webserver.UrlHandlers/UserStatusHandler.cs:7 | 103 | методы: HandleRequest |
| Web | class | IConsoleServer | Webserver/Web.cs:17 | 320 | методы: RegisterPathHandler, Disconnect, SendLine, SendLog, ApplyPathHandler |
| WebApiTokens | class | AbsRestApi | Webserver.WebAPI.APIs.Permissions/WebApiTokens.cs:9 | 115 | методы: DefaultMethodPermissionLevels |
| WebCommandResult | class | IConsoleConnection | Webserver/WebCommandResult.cs:11 | 123 | методы: SendLines, SendLine, SendLog, EnableLogLevel, GetDescription |
| WebCommandResult.ResultType | enum |  | Webserver/WebCommandResult.cs:13 | 6 | enum (3): Full, ResultOnly, Raw |
| WebConnection | class | ConsoleConnectionAbstract | Webserver/WebConnection.cs:8 | 62 | методы: UpdateUsage, GetDescription, SendLine, SendLines, SendLog |
| WebMod | class |  | Webserver/WebMod.cs:7 | 37 |  |
| WebModules | class | AbsRestApi | Webserver.WebAPI.APIs.Permissions/WebModules.cs:10 | 221 | методы: DefaultMethodPermissionLevels |
| WebPermissionsCmd | class | ConsoleCmdAbstract | Webserver.Commands/WebPermissionsCmd.cs:7 | 160 | методы: Execute |
| WebServer | class |  | Webserver/WebServer.cs:5 | 31 | методы: Init |
| WebTokens | class | ConsoleCmdAbstract | Webserver.Commands/WebTokens.cs:8 | 121 | методы: Execute |
| WebUsers | class | AbsRestApi | Webserver.WebAPI.APIs.Permissions/WebUsers.cs:9 | 143 | методы: DefaultMethodPermissionLevels |
| WebUtils | class |  | Webserver/WebUtils.cs:12 | 157 | методы: WriteText, IsSslRedirected, GenerateGuid, WriteJsonData, PrepareEnvelopedResult |
| Whitelist | class | AbsRestApi | Webserver.WebAPI.APIs.Permissions/Whitelist.cs:8 | 141 | методы: DefaultMethodPermissionLevels |
