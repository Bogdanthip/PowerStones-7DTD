# Домен UI_XUI: Пользовательский интерфейс XUi (контроллеры, виды, модели, байндинги)

Типов (с вложенными): 906; верхнего уровня: 662; файлов: 662; строк кода ≈ 140210.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **XUiC_ItemStack** (`XUiC_ItemStack.cs:7`, 2055 LOC) — Контроллер ячейки предмета (слот): иконка, тинт (GetIconTint), качество, перетаскивание
- **XUiView** (`XUiView.cs:9`, 1772 LOC) — База визуальных элементов (rect/label/sprite/…), позиция, события
- **XUi** (`XUi.cs:9`, 1589 LOC) — Корень UI (MonoBehaviour): загрузка XUi XML (PatchAndLoadXuiXml), окна/группы окон, ссылки на текущие слоты, масштаб
- **LocalPlayerUI** (`LocalPlayerUI.cs:7`, 968 LOC) — UI локального игрока: xui, камера, windowManager, курсор
- **XUiController** (`XUiController.cs:8`, 945 LOC) — База контроллеров UI: Parent/Children, Init/OnOpen/Update, GetBindingValueInternal (значения {binding}), ParseAttribute
- **XUiC_ItemInfoWindow** (`XUiC_ItemInfoWindow.cs:6`, 837 LOC) — Окно информации о предмете (описание/статы/моды)
- **XUiM_ItemStack** (`XUiM_ItemStack.cs:6`, 776 LOC) — Модель отображения статов предмета в тултипе (цветные значения, сравнение)
- **XUiM_PlayerInventory** (`XUiM_PlayerInventory.cs:8`, 625 LOC) — Модель инвентаря игрока для UI (рюкзак/панель, добавление/удаление предметов)
- **BindingInfo** (`BindingInfo.cs:5`, 262 LOC) — Привязка {выражение} в XUi XML → вызовы GetBindingValue контроллеров
- **XUiM_Player** (`XUiM_Player.cs:3`, 193 LOC) — Модель статов игрока для UI биндингов
- **XUiWindowGroup** (`XUiWindowGroup.cs:4`, 193 LOC) — Группа окон (экран UI): Init/OnOpen/OnClose
- **UIDisplayInfoManager** (`UIDisplayInfoManager.cs:3`, 160 LOC) — Хранит ui_display.xml: какие статы показывать в тултипе по display_type

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BindingExpressionCache | class |  | BindingExpressionCache.cs:6 | 33 | методы: GetExpression |
| BindingInfo | class | IBindingInstance | BindingInfo.cs:5 | 262 | Привязка {выражение} в XUi XML → вызовы GetBindingValue контроллеров |
| BindingInfoNcalc | class | IBindingInstance, IBindingNcalc | BindingInfoNcalc.cs:7 | 726 | методы: IsFullNcalcBinding, RefreshValue, FindParameter, SetIndeterministic, RegisterVariable |
| BindingInfoNcalc.VariableStateAbs | class |  | BindingInfoNcalc.cs:9 | 11 | методы: RefreshValue |
| BindingInfoNcalc.VariableStateBinding | class | VariableStateAbs | BindingInfoNcalc.cs:21 | 19 |  |
| BindingInfoNcalc.VariableStateCVar | class | VariableStateAbs | BindingInfoNcalc.cs:119 | 42 | методы: RefreshValue, ToString |
| BindingInfoNcalc.VariableStateGameInfoBool | class | VariableStateSimpleLookupAbs | BindingInfoNcalc.cs:319 | 35 |  |
| BindingInfoNcalc.VariableStateGameInfoInt | class | VariableStateSimpleLookupAbs | BindingInfoNcalc.cs:283 | 35 |  |
| BindingInfoNcalc.VariableStateGameInfoString | class | VariableStateSimpleLookupAbs | BindingInfoNcalc.cs:355 | 35 |  |
| BindingInfoNcalc.VariableStateGamePref | class | VariableStateSimpleLookupAbs | BindingInfoNcalc.cs:211 | 35 |  |
| BindingInfoNcalc.VariableStateGameStat | class | VariableStateSimpleLookupAbs | BindingInfoNcalc.cs:247 | 35 |  |
| BindingInfoNcalc.VariableStateLegacyBinding | class | VariableStateBinding | BindingInfoNcalc.cs:82 | 36 | методы: RefreshValue, ToString |
| BindingInfoNcalc.VariableStateParamBinding | class | VariableStateBinding | BindingInfoNcalc.cs:41 | 40 | методы: RefreshValue, ToString |
| BindingInfoNcalc.VariableStateSimpleLookupAbs | class | VariableStateAbs | BindingInfoNcalc.cs:162 | 48 | методы: RefreshValue, ToString |
| BindingItem | class |  | BindingItem.cs:1 | 22 | методы: GetValue, TryGetTypedValue |
| BindingItemCvar | class | BindingItem | BindingItemCvar.cs:1 | 30 | методы: GetValue |
| BindingItemNcalc | class | BindingItem, IBindingNcalc | BindingItemNcalc.cs:6 | 239 | методы: GetValue, FindParameter, SetIndeterministic, RegisterVariable |
| BindingItemNcalc.BindingState | class |  | BindingItemNcalc.cs:8 | 56 | методы: RefreshValue, ToString |
| BindingItemStandard | class | BindingItem | BindingItemStandard.cs:1 | 81 | методы: GetValue, TryGetTypedValue |
| BindingMethodCache | class |  | BindingMethodCache.cs:7 | 297 | методы: RegisterCustomBindingMethod, TryGetBindingDelegate, TryGetBindingData, LogInitTotal |
| BindingMethodCache.BindingMethodData | class |  | BindingMethodCache.cs:9 | 18 |  |
| BindingMethodCache.BindingMethodTypeCache | class |  | BindingMethodCache.cs:28 | 87 | методы: TryGetBindingDelegate, TryGetBindingData |
| BindingNcalcFunctions | class |  | BindingNcalcFunctions.cs:10 | 751 | методы: localization, cvar, gamepref, gamestat, serverinfoint |
| BindingNcalcFunctions.CustomNcalcFunctionDelegate | delegate |  | BindingNcalcFunctions.cs:14 | 1 | delegate: public delegate void CustomNcalcFunctionDelegate(IBindingNcalc _bindingInstance, FunctionA |
| BindingNcalcFunctions.FunctionDefinition | class |  | BindingNcalcFunctions.cs:16 | 16 |  |
| BindingsManager | class |  | BindingsManager.cs:5 | 74 | методы: RefreshBindings, AddBinding, CreateBinding, ReplaceCVars |
| ChatInput | class | MonoBehaviour | ChatInput.cs:4 | 40 | методы: OnSubmit |
| CursorControllerAbs | class | MonoBehaviour, IGamePrefsChangedListener | CursorControllerAbs.cs:7 | 473 | методы: GetScreenPosition, GetLocalScreenPosition, SetScreenPosition, SetScreenPosition, SetNavigationTarget |
| CursorControllerAbs.ECursorType | enum |  | CursorControllerAbs.cs:16 | 7 | enum (4): None, Default, Map, Count |
| CursorControllerAbs.InputType | enum |  | CursorControllerAbs.cs:9 | 6 | enum (3): Controller, Mouse, Both |
| DownloadTexture | class | MonoBehaviour | DownloadTexture.cs:6 | 38 |  |
| EChatDirection | enum |  | EChatDirection.cs:1 | 6 | enum (3): None, Inbound, Outbound |
| EChatType | enum |  | EChatType.cs:1 | 8 | enum (5): Global, Friends, Party, Whisper, Discord |
| EnumMapObjectType | enum |  | EnumMapObjectType.cs:1 | 21 | enum (18): Entity, SleepingBag, StartPoint, Backpack, Prefab, EntitySpawner… |
| EnumNGUIWindow | enum |  | EnumNGUIWindow.cs:1 | 9 | enum (6): InGameHUD, MainMenuBackground, PowerInfo, CriticalHitText, Version, Loading |
| EXUiControllerInteractionType | enum |  | EXUiControllerInteractionType.cs:1 | 16 | enum (13): LeftClick, RightClick, DoubleClick, Hover, Drag, Held… |
| FocusPriority | enum |  | FocusPriority.cs:1 | 7 | enum (4): Highest, Gameplay, Move, Default |
| GeneratedTextManager | class |  | GeneratedTextManager.cs:7 | 454 | методы: GetDisplayTextImmediately, GetDisplayText, GetDisplayText, PrefilterText, IsFiltered |
| GeneratedTextManager.AuthoredTextDetails | class |  | GeneratedTextManager.cs:24 | 87 | методы: IsFiltered, SetText, SetFilteredText, GetDisplayText |
| GeneratedTextManager.BbCodeSupportMode | enum |  | GeneratedTextManager.cs:17 | 6 | enum (3): NotSupported, Supported, SupportedAndAddEscapes |
| GeneratedTextManager.TextFilteringMode | enum |  | GeneratedTextManager.cs:9 | 7 | enum (4): None, Filter, FilterOtherPlatforms, FilterWithSafeString |
| GUIBlinker | class |  | GUIBlinker.cs:1 | 26 | методы: Draw |
| GUIButtonPrompt | class | MonoBehaviour | GUIButtonPrompt.cs:6 | 32 | методы: RefreshIcon |
| GUIFPS | class | MonoBehaviour | GUIFPS.cs:4 | 256 |  |
| GUIHUDEntityName | class | MonoBehaviour | GUIHUDEntityName.cs:5 | 284 |  |
| GUILocalizedLabel | class | MonoBehaviour | GUILocalizedLabel.cs:4 | 16 |  |
| GUIUtils | class |  | GUIUtils.cs:3 | 334 | методы: DrawFilledRect, DrawFilledRect, DrawRect, DrawArrow, DrawTriangle |
| GUIUtils.IntRect | class |  | GUIUtils.cs:5 | 26 |  |
| GUIWindow | class |  | GUIWindow.cs:4 | 86 | методы: OnGUI, Update, OnOpen, OnClose, GetActionSet |
| GUIWindowConsole | class | GUIWindowUGUI | GUIWindowConsole.cs:9 | 503 | методы: Update, Clear, OnOpen, OnClose, GetNewInstance |
| GUIWindowConsole.ConsoleLine | struct |  | GUIWindowConsole.cs:11 | 26 | методы: GetLogColor |
| GUIWindowConsoleComponents | class | MonoBehaviour | GUIWindowConsoleComponents.cs:6 | 34 | методы: RefreshButtonPrompts |
| GUIWindowManager | class | MonoBehaviour | GUIWindowManager.cs:10 | 598 | методы: IsInputActive, IsKeyShortcutsAllowed, Add, Remove, GetWindow |
| GUIWindowManager.HudEnabledStates | enum |  | GUIWindowManager.cs:12 | 6 | enum (3): Enabled, PartialHide, FullHide |
| GUIWindowNGUI | class | GUIWindow | GUIWindowNGUI.cs:1 | 22 | методы: OnOpen, OnClose |
| GUIWindowScreenshotText | class | GUIWindow | GUIWindowScreenshotText.cs:8 | 363 | методы: OnGUI, OnOpen, OnClose, Open |
| GUIWindowUGUI | class | GUIWindow | GUIWindowUGUI.cs:3 | 55 | методы: OnOpen, Update, OnClose, Cleanup |
| HUDStatGroups | enum |  | HUDStatGroups.cs:1 | 5 | enum (2): Player, Vehicle |
| HUDStatTypes | enum |  | HUDStatTypes.cs:1 | 12 | enum (9): Health, Stamina, Water, Food, Stealth, ActiveItem… |
| IBindingInstance | interface |  | IBindingInstance.cs:1 | 6 | интерфейс: RefreshValue |
| IBindingNcalc | interface |  | IBindingNcalc.cs:1 | 14 | интерфейс: SetIndeterministic, FindParameter, RegisterVariable |
| IMapChunkDatabase | interface |  | IMapChunkDatabase.cs:6 | 106 | интерфейс: Clear, GetMapColors, Add, Add |
| IMapChunkDatabase.DirectoryPlayerId | class |  | IMapChunkDatabase.cs:8 | 12 |  |
| INGuiButtonOnClick | interface |  | INGuiButtonOnClick.cs:3 | 4 | интерфейс: NGuiButtonOnClick |
| INGuiButtonOnDoubleClick | interface |  | INGuiButtonOnDoubleClick.cs:3 | 4 | интерфейс: NGuiButtonOnDoubleClick |
| INGuiButtonOnHover | interface |  | INGuiButtonOnHover.cs:3 | 4 | интерфейс: NGuiButtonOnHover |
| INGuiButtonOnIsHeld | interface |  | INGuiButtonOnIsHeld.cs:3 | 4 | интерфейс: NGuiButtonOnIsHeld |
| InputAxisHelper | class |  | InputAxisHelper.cs:1 | 3 |  |
| InputUtils | class |  | InputUtils.cs:6 | 115 | методы: EnableAllPlayerActions |
| ISelectionCategoryCallback | interface |  | ISelectionCategoryCallback.cs:1 | 10 | интерфейс: OnSelectionCategoryVisibilityChanged, OnSelectionCategoryBoxAdded, OnSelectionCategoryBoxRemoved, OnSelectionCategoryCleared |
| IXUiElement | interface |  | IXUiElement.cs:1 | 6 | интерфейс: GetXuiHierarchy |
| IXUiWindowConditionalClosing | interface |  | IXUiWindowConditionalClosing.cs:3 | 4 | интерфейс: TryClose |
| LocalPlayerUI | class | MonoBehaviour | LocalPlayerUI.cs:7 | 968 | UI локального игрока: xui, камера, windowManager, курсор |
| MapChunkDatabase | class | DatabaseWithFixedDS<int, ushort[]>, IMapChunkDatabase | MapChunkDatabase.cs:5 | 171 | методы: Add, Clear, GetMapColors, Add, Contains |
| MapChunkDatabaseByRegion | class | IMapChunkDatabase | MapChunkDatabaseByRegion.cs:7 | 487 | методы: Clear, GetMapColors, Add, Add, Contains |
| MapChunkDatabaseByRegion.RegionData | class |  | MapChunkDatabaseByRegion.cs:9 | 109 | методы: GetChunkData, SetChunkData, Load, Save |
| MapChunkDatabaseType | enum |  | MapChunkDatabaseType.cs:1 | 5 | enum (2): Fixed, Region |
| MapObject | class |  | MapObject.cs:4 | 254 | методы: GetPosition, SetPosition, GetRotation, IsTracked, IsMapIconEnabled |
| MapObjectAnimal | class | MapObject | MapObjectAnimal.cs:3 | 92 | методы: RefreshData, IsOnCompass, GetMapIcon, GetCompassIcon, NearbyCompassBlink |
| MapObjectBackpack | class | MapObject | MapObjectBackpack.cs:3 | 83 | методы: GetMapIcon, GetCompassIcon, GetMapIconColor, IsOnCompass, GetLayerForMapIcon |
| MapObjectFetchItem | class | MapObject | MapObjectFetchItem.cs:3 | 71 | методы: GetMapIcon, GetCompassIcon, GetCompassDownIcon, GetCompassUpIcon, UseUpDownCompassIcons |
| MapObjectHiddenCache | class | MapObject | MapObjectHiddenCache.cs:3 | 66 | методы: GetMapIcon, GetCompassIcon, GetCompassDownIcon, GetCompassUpIcon, UseUpDownCompassIcons |
| MapObjectLandClaim | class | MapObject | MapObjectLandClaim.cs:3 | 44 | методы: GetMapIcon, GetCompassIcon, IsOnCompass, GetLayerForMapIcon, IsMapIconEnabled |
| MapObjectManager | class |  | MapObjectManager.cs:4 | 108 | методы: Reset, ClearEntityList, Add, Remove, RemoveByPosition |
| MapObjectManager.MapObjectListChangedDelegate | delegate |  | MapObjectManager.cs:6 | 1 | delegate: public delegate void MapObjectListChangedDelegate(EnumMapObjectType _type, MapObject _mapO |
| MapObjectMarker | class | MapObject | MapObjectMarker.cs:3 | 47 | методы: GetMapIcon, GetCompassIcon, GetMapIconColor, IsOnCompass, GetLayerForMapIcon |
| MapObjectQuest | class | MapObject | MapObjectQuest.cs:3 | 60 | методы: GetMapIcon, GetCompassIcon, IsOnCompass, IsCompassIconClamped, NearbyCompassBlink |
| MapObjectRestorePower | class | MapObject | MapObjectRestorePower.cs:3 | 71 | методы: GetMapIcon, GetCompassIcon, GetCompassDownIcon, GetCompassUpIcon, UseUpDownCompassIcons |
| MapObjectSleeperVolume | class | MapObject, (EnumMapObjectType.SleeperVolume, _position, ++ne | MapObjectSleeperVolume.cs:3 | 67 | методы: GetMapIcon, GetCompassIcon, GetCompassDownIcon, GetCompassUpIcon, UseUpDownCompassIcons |
| MapObjectSleepingBag | class | MapObject | MapObjectSleepingBag.cs:3 | 54 | методы: GetMapIcon, GetCompassIcon, IsOnCompass, GetLayerForMapIcon, IsMapIconEnabled |
| MapObjectSupplyDrop | class | MapObject | MapObjectSupplyDrop.cs:3 | 47 | методы: GetMapIcon, GetCompassIcon, IsOnCompass, GetLayerForMapIcon, IsMapIconEnabled |
| MapObjectTreasureChest | class | MapObject | MapObjectTreasureChest.cs:3 | 51 | методы: GetMapIcon, GetCompassIcon, IsOnCompass, IsCompassIconClamped, GetLayerForMapIcon |
| MapObjectVehicle | class | MapObject | MapObjectVehicle.cs:3 | 31 | методы: IsOnCompass, GetCompassIcon, GetRotation |
| MapObjectVendingMachine | class | MapObject | MapObjectVendingMachine.cs:3 | 37 | методы: GetMapIcon, GetCompassIcon, IsOnCompass, GetLayerForMapIcon, IsMapIconEnabled |
| MapObjectWaypoint | class | MapObject | MapObjectWaypoint.cs:3 | 87 | методы: GetMapIcon, GetCompassIcon, IsOnCompass, IsTracked, GetMaxCompassDistance |
| MapObjectZombie | class | MapObject | MapObjectZombie.cs:3 | 105 | методы: RefreshData, IsOnCompass, GetMapIcon, GetCompassIcon, UseUpDownCompassIcons |
| MapObjectZombie.TrackingTypes | enum |  | MapObjectZombie.cs:5 | 7 | enum (3): None, Tracking, Quest |
| MapVisitor | class |  | MapVisitor.cs:5 | 143 | методы: Start, Stop, IsRunning, HasBeenStarted |
| MapVisitor.VisitChunkDelegate | delegate |  | MapVisitor.cs:7 | 1 | delegate: public delegate void VisitChunkDelegate(Chunk _chunk, int _chunksVisited, int _chunksTotal |
| MapVisitor.VisitMapDoneDelegate | delegate |  | MapVisitor.cs:9 | 1 | delegate: public delegate void VisitMapDoneDelegate(int _chunks, float _elapsedSeconds) |
| NGuiAction | class |  | NGuiAction.cs:4 | 300 | методы: OnClick, OnRelease, OnDoubleClick, OnSelect, IsActive |
| NGuiAction.EnumKeyMode | enum |  | NGuiAction.cs:6 | 8 | enum (4): None, FireOnPress, FireOnRelease, FireOnRepeat |
| NGuiAction.IsCheckedDelegate | delegate |  | NGuiAction.cs:27 | 1 | delegate: public delegate bool IsCheckedDelegate() |
| NGuiAction.IsEnabledDelegate | delegate |  | NGuiAction.cs:23 | 1 | delegate: public delegate bool IsEnabledDelegate() |
| NGuiAction.IsVisibleDelegate | delegate |  | NGuiAction.cs:25 | 1 | delegate: public delegate bool IsVisibleDelegate() |
| NGuiAction.OnClickActionDelegate | delegate |  | NGuiAction.cs:15 | 1 | delegate: public delegate void OnClickActionDelegate() |
| NGuiAction.OnDoubleClickActionDelegate | delegate |  | NGuiAction.cs:19 | 1 | delegate: public delegate void OnDoubleClickActionDelegate() |
| NGuiAction.OnReleaseActionDelegate | delegate |  | NGuiAction.cs:17 | 1 | delegate: public delegate void OnReleaseActionDelegate() |
| NGuiAction.OnSelectActionDelegate | delegate |  | NGuiAction.cs:21 | 1 | delegate: public delegate void OnSelectActionDelegate(bool _bSelected) |
| NGuiButtonOnClickHandler | class | MonoBehaviour | NGuiButtonOnClickHandler.cs:3 | 42 | методы: OnClick, OnDoubleClick, OnHover, OnIsHeld |
| NGuiHUDRoot | class | MonoBehaviour | NGuiHUDRoot.cs:3 | 10 |  |
| NGuiHUDText | class | MonoBehaviour | NGuiHUDText.cs:5 | 377 | методы: Add, SetEntry, SetEntrySize, SetEntryOffset, SetEntryColor |
| NGuiHUDText.Entry | class |  | NGuiHUDText.cs:7 | 21 |  |
| NGuiMapData | class |  | NGuiMapData.cs:1 | 10 |  |
| NGuiWdwInGameHUD | class | MonoBehaviour | NGuiWdwInGameHUD.cs:4 | 142 |  |
| NguiWdwTerrainEditor | class | MonoBehaviour, INGuiButtonOnClick | NguiWdwTerrainEditor.cs:5 | 234 | методы: InGameMenuOpen, OnSizeChange, OnFalloffChange, OnStrengthChange, HideWindow |
| NGUIWindowManager | class | MonoBehaviour | NGUIWindowManager.cs:5 | 240 | методы: ParseWindows, ShowAll, IsShowing, Show, SetLabelText |
| PlayerActionData | class |  | PlayerActionData.cs:3 | 175 |  |
| PlayerActionData.ActionGroup | class | IComparable<ActionGroup> | PlayerActionData.cs:45 | 40 | методы: CompareTo |
| PlayerActionData.ActionSetUserData | class |  | PlayerActionData.cs:13 | 9 |  |
| PlayerActionData.ActionTab | class | IComparable<ActionTab> | PlayerActionData.cs:23 | 21 | методы: CompareTo |
| PlayerActionData.ActionUserData | class |  | PlayerActionData.cs:86 | 49 |  |
| PlayerActionData.EAppliesToInputType | enum |  | PlayerActionData.cs:5 | 7 | enum (4): None, KbdMouseOnly, ControllerOnly, Both |
| PlayerActionsBase | class | PlayerActionSet | PlayerActionsBase.cs:7 | 92 | методы: ResetControllerBindings |
| PlayerActionsGlobal | class | PlayerActionsBase | PlayerActionsGlobal.cs:3 | 88 | методы: Init |
| PlayerActionsGUI | class | PlayerActionsBase | PlayerActionsGUI.cs:3 | 263 |  |
| PlayerActionsLocal | class | PlayerActionsBase | PlayerActionsLocal.cs:4 | 610 | методы: SetDeadzones, UpdateDeadzones, SetJoyStickLayout, AnyGUIActionPressed |
| PlayerActionsPermanent | class | PlayerActionsBase | PlayerActionsPermanent.cs:3 | 156 |  |
| PlayerActionsVehicle | class | PlayerActionsBase | PlayerActionsVehicle.cs:3 | 189 |  |
| RotatingText | class | MonoBehaviour | RotatingText.cs:3 | 12 |  |
| SandboxPresetSelectionChangedDelegate | delegate |  | SandboxPresetSelectionChangedDelegate.cs:1 | 1 | delegate: public delegate void SandboxPresetSelectionChangedDelegate(SandboxPresetInfo _oldPreset, S |
| SelectionCategory | class |  | SelectionCategory.cs:5 | 153 | методы: SetCallback, IsVisible, SetVisible, SetCaptionVisibility, Clear |
| SkinTextureOverride | class | MonoBehaviour | SkinTextureOverride.cs:4 | 32 | методы: ApplyOverrides |
| ToolTipEvent | class |  | ToolTipEvent.cs:1 | 12 | методы: HandleEvent |
| ToolTipEventHandler | delegate |  | ToolTipEventHandler.cs:1 | 1 | delegate: public delegate void ToolTipEventHandler(object _obj) |
| UICursor | class | MonoBehaviour | UICursor.cs:4 | 102 | методы: Clear, Set |
| UIDisplayInfoManager | class |  | UIDisplayInfoManager.cs:3 | 160 | Хранит ui_display.xml: какие статы показывать в тултипе по display_type |
| UIEquipmentSlot | class | UIItemSlot | UIEquipmentSlot.cs:3 | 30 |  |
| UIItemSlot | class | MonoBehaviour | UIItemSlot.cs:5 | 180 |  |
| UIItemStorage | class | MonoBehaviour | UIItemStorage.cs:5 | 91 | методы: GetItem, Replace |
| UIOptions | class |  | UIOptions.cs:4 | 25 | методы: Init |
| UISliderColors | class | MonoBehaviour | UISliderColors.cs:4 | 55 |  |
| UIStorageSlot | class | UIItemSlot | UIStorageSlot.cs:3 | 30 |  |
| UIUtils | class |  | GUI_2/UIUtils.cs:8 | 504 | методы: GetSpriteName, GetButtonIconForAction, LoadAtlas |
| UIUtils.ButtonIcon | enum |  | GUI_2/UIUtils.cs:10 | 37 | enum (34): FaceButtonSouth, FaceButtonNorth, FaceButtonEast, FaceButtonWest, ConfirmButton, CancelButton… |
| ValueDisplayFormatters | class |  | ValueDisplayFormatters.cs:5 | 279 | методы: RoundToSignificantDigits, FormatNumberWithMetricPrefix, WorldPos, WorldPosLatitude, WorldPosLongitude |
| WindowAutoYaw | class | MonoBehaviour | WindowAutoYaw.cs:4 | 39 |  |
| WindowDragTilt | class | MonoBehaviour | WindowDragTilt.cs:4 | 36 |  |
| XUi | class | MonoBehaviour | XUi.cs:9 | 1589 | Корень UI (MonoBehaviour): загрузка XUi XML (PatchAndLoadXuiXml), окна/группы окон, ссылки на текущие слоты, масштаб |
| XUi.EStackPanelPos | enum |  | XUi.cs:11 | 6 | enum (3): Left, Center, Right |
| XUi.StackPanel | class |  | XUi.cs:18 | 19 |  |
| XUi.UISoundType | enum |  | XUi.cs:38 | 9 | enum (6): ClickSound, ScrollSound, ConfirmSound, BackSound, SliderSound, None |
| XUi_FallThrough | class | MonoBehaviour | XUi_FallThrough.cs:6 | 92 | методы: SetXUi |
| XUiBindingHelper | class |  | XUiBindingHelper.cs:4 | 96 | методы: GetItemTypeIconValue, GetHasItemTypeIconValue, GetItemTypeIconTintValue, GetItemTypeIconTintColor |
| XUiC_ActiveBuffEntry | class | XUiC_SelectableEntry | XUiC_ActiveBuffEntry.cs:4 | 140 | XUi-контроллер `ActiveBuffEntry` (в XUi XML: controller="ActiveBuffEntry"); база XUiC_SelectableEntry |
| XUiC_ActiveBuffList | class | XUiController, IEntityUINotificationChanged | XUiC_ActiveBuffList.cs:5 | 240 | XUi-контроллер `ActiveBuffList` (в XUi XML: controller="ActiveBuffList"); база XUiController |
| XUiC_AddWarpSettings | class | XUiC_SignLayerSettings | XUiC_AddWarpSettings.cs:4 | 110 | XUi-контроллер `AddWarpSettings` (в XUi XML: controller="AddWarpSettings"); база XUiC_SignLayerSettings |
| XUiC_AdvancedColorPicker | class | XUiController | XUiC_AdvancedColorPicker.cs:7 | 498 | XUi-контроллер `AdvancedColorPicker` (в XUi XML: controller="AdvancedColorPicker"); база XUiController |
| XUiC_ArcWarpSettings | class | XUiC_SignWarpSettings | XUiC_ArcWarpSettings.cs:3 | 78 | XUi-контроллер `ArcWarpSettings` (в XUi XML: controller="ArcWarpSettings"); база XUiC_SignWarpSettings |
| XUiC_AssembleDroneWindow | class | XUiC_AssembleWindow | XUiC_AssembleDroneWindow.cs:3 | 72 | XUi-контроллер `AssembleDroneWindow` (в XUi XML: controller="AssembleDroneWindow"); база XUiC_AssembleWindow |
| XUiC_AssembleWindow | class | XUiController | XUiC_AssembleWindow.cs:4 | 198 | XUi-контроллер `AssembleWindow` (в XUi XML: controller="AssembleWindow"); база XUiController |
| XUiC_AssembleWindowGroup | class | XUiController | XUiC_AssembleWindowGroup.cs:5 | 99 | XUi-контроллер `AssembleWindowGroup` (в XUi XML: controller="AssembleWindowGroup"); база XUiController |
| XUiC_Backpack | class | XUiC_ItemStackGrid | XUiC_Backpack.cs:4 | 183 | XUi-контроллер `Backpack` (в XUi XML: controller="Backpack"); база XUiC_ItemStackGrid |
| XUiC_BackpackWindow | class | XUiController | XUiC_BackpackWindow.cs:3 | 196 | XUi-контроллер `BackpackWindow` (в XUi XML: controller="BackpackWindow"); база XUiController |
| XUiC_BagContainer | class | XUiC_ItemStackGrid | XUiC_BagContainer.cs:8 | 393 | XUi-контроллер `BagContainer` (в XUi XML: controller="BagContainer"); база XUiC_ItemStackGrid |
| XUiC_BagStorageWindowGroup | class | XUiController | XUiC_BagStorageWindowGroup.cs:5 | 182 | XUi-контроллер `BagStorageWindowGroup` (в XUi XML: controller="BagStorageWindowGroup"); база XUiController |
| XUiC_BasePartStack | class | XUiC_SelectableEntry | XUiC_BasePartStack.cs:6 | 565 | XUi-контроллер `BasePartStack` (в XUi XML: controller="BasePartStack"); база XUiC_SelectableEntry |
| XUiC_BlockedPlayersList | class | XUiController | XUiC_BlockedPlayersList.cs:4 | 182 | XUi-контроллер `BlockedPlayersList` (в XUi XML: controller="BlockedPlayersList"); база XUiController |
| XUiC_BuffInfoWindow | class | XUiC_InfoWindow | XUiC_BuffInfoWindow.cs:4 | 221 | XUi-контроллер `BuffInfoWindow` (в XUi XML: controller="BuffInfoWindow"); база XUiC_InfoWindow |
| XUiC_BuffPopoutList | class | XUiController, IEntityUINotificationChanged | XUiC_BuffPopoutList.cs:7 | 465 | XUi-контроллер `BuffPopoutList` (в XUi XML: controller="BuffPopoutList"); база XUiController |
| XUiC_BuffPopoutList.Data | class |  | XUiC_BuffPopoutList.cs:10 | 13 |  |
| XUiC_BugReportSaveSelect | class | XUiController | XUiC_BugReportSaveSelect.cs:3 | 23 | XUi-контроллер `BugReportSaveSelect` (в XUi XML: controller="BugReportSaveSelect"); база XUiController |
| XUiC_BugReportSavesList | class | XUiC_List<XUiC_BugReportSavesList.ListEntry> | XUiC_BugReportSavesList.cs:6 | 121 | XUi-контроллер `BugReportSavesList` (в XUi XML: controller="BugReportSavesList"); база XUiC_List<XUiC_BugReportSavesList.ListEntry> |
| XUiC_BugReportSavesList.EntryController | class | XUiC_ListEntry | XUiC_BugReportSavesList.cs:49 | 62 | методы: bindingSaveName, bindingSaveUsesDataLimit, bindingWorldName, bindingWorldUsesDataLimit, bindingLastPlayed |
| XUiC_BugReportSavesList.ListEntry | class | XUiListEntry<ListEntry> | XUiC_BugReportSavesList.cs:9 | 39 | методы: CompareTo, MatchesSearch |
| XUiC_BugReportWindow | class | XUiController | XUiC_BugReportWindow.cs:8 | 292 | XUi-контроллер `BugReportWindow` (в XUi XML: controller="BugReportWindow"); база XUiController |
| XUiC_BulgeWarpSettings | class | XUiC_SignWarpSettings | XUiC_BulgeWarpSettings.cs:4 | 77 | XUi-контроллер `BulgeWarpSettings` (в XUi XML: controller="BulgeWarpSettings"); база XUiC_SignWarpSettings |
| XUiC_Button | class | XUiController | XUiC_Button.cs:5 | 162 | XUi-контроллер `Button` (в XUi XML: controller="Button"); база XUiController |
| XUiC_ButtonSelectable | class | XUiC_Button | XUiC_ButtonSelectable.cs:3 | 72 | XUi-контроллер `ButtonSelectable` (в XUi XML: controller="ButtonSelectable"); база XUiC_Button |
| XUiC_ButtonSelectable.ButtonSelectedDelegate | delegate |  | XUiC_ButtonSelectable.cs:6 | 1 | delegate: public delegate void ButtonSelectedDelegate(XUiC_ButtonSelectable _sender, bool _isSelecte |
| XUiC_CameraWindow | class | XUiController | XUiC_CameraWindow.cs:5 | 293 | XUi-контроллер `CameraWindow` (в XUi XML: controller="CameraWindow"); база XUiController |
| XUiC_CamPositionAdd | class | XUiController | XUiC_CamPositionAdd.cs:3 | 155 | XUi-контроллер `CamPositionAdd` (в XUi XML: controller="CamPositionAdd"); база XUiController |
| XUiC_CamPositionsList | class | XUiC_List<XUiC_CamPositionsList.CamPerspectiveEntry> | XUiC_CamPositionsList.cs:5 | 186 | XUi-контроллер `CamPositionsList` (в XUi XML: controller="CamPositionsList"); база XUiC_List<XUiC_CamPositionsList.CamPerspectiveEntry> |
| XUiC_CamPositionsList.CamPerspectiveEntry | class | XUiListEntry<CamPerspectiveEntry> | XUiC_CamPositionsList.cs:8 | 32 | методы: CompareTo, MatchesSearch |
| XUiC_CamPositionsList.CamPositionsListEntryController | class | XUiC_ListEntry | XUiC_CamPositionsList.cs:41 | 62 | методы: Init, bindingPosition, bindingDirection, bindingComment |
| XUiC_CaptionedTextBox | class | XUiController | XUiC_CaptionedTextBox.cs:3 | 147 | XUi-контроллер `CaptionedTextBox` (в XUi XML: controller="CaptionedTextBox"); база XUiController |
| XUiC_CategoryEntry | class | XUiController | XUiC_CategoryEntry.cs:3 | 163 | XUi-контроллер `CategoryEntry` (в XUi XML: controller="CategoryEntry"); база XUiController |
| XUiC_CategoryList | class | XUiController | XUiC_CategoryList.cs:6 | 471 | XUi-контроллер `CategoryList` (в XUi XML: controller="CategoryList"); база XUiController |
| XUiC_ChallengeEntry | class | XUiController | XUiC_ChallengeEntry.cs:5 | 289 | XUi-контроллер `ChallengeEntry` (в XUi XML: controller="ChallengeEntry"); база XUiController |
| XUiC_ChallengeEntryDescriptionWindow | class | XUiController | XUiC_ChallengeEntryDescriptionWindow.cs:6 | 492 | XUi-контроллер `ChallengeEntryDescriptionWindow` (в XUi XML: controller="ChallengeEntryDescriptionWindow"); база XUiController |
| XUiC_ChallengeEntryList | class | XUiController | XUiC_ChallengeEntryList.cs:6 | 229 | XUi-контроллер `ChallengeEntryList` (в XUi XML: controller="ChallengeEntryList"); база XUiController |
| XUiC_ChallengeEntryListWindow | class | XUiController | XUiC_ChallengeEntryListWindow.cs:6 | 133 | XUi-контроллер `ChallengeEntryListWindow` (в XUi XML: controller="ChallengeEntryListWindow"); база XUiController |
| XUiC_ChallengeGroupEntry | class | XUiController | XUiC_ChallengeGroupEntry.cs:6 | 128 | XUi-контроллер `ChallengeGroupEntry` (в XUi XML: controller="ChallengeGroupEntry"); база XUiController |
| XUiC_ChallengeGroupList | class | XUiController | XUiC_ChallengeGroupList.cs:5 | 135 | XUi-контроллер `ChallengeGroupList` (в XUi XML: controller="ChallengeGroupList"); база XUiController |
| XUiC_ChallengeWindowGroup | class | XUiController | XUiC_ChallengeWindowGroup.cs:4 | 50 | XUi-контроллер `ChallengeWindowGroup` (в XUi XML: controller="ChallengeWindowGroup"); база XUiController |
| XUiC_CharacterCosmeticEntry | class | XUiController | XUiC_CharacterCosmeticEntry.cs:4 | 390 | XUi-контроллер `CharacterCosmeticEntry` (в XUi XML: controller="CharacterCosmeticEntry"); база XUiController |
| XUiC_CharacterCosmeticEntry.EntryTypes | enum |  | XUiC_CharacterCosmeticEntry.cs:7 | 6 | enum (3): Item, Empty, Hide |
| XUiC_CharacterCosmeticList | class | XUiController | XUiC_CharacterCosmeticList.cs:5 | 179 | XUi-контроллер `CharacterCosmeticList` (в XUi XML: controller="CharacterCosmeticList"); база XUiController |
| XUiC_CharacterCosmeticsListWindow | class | XUiController | XUiC_CharacterCosmeticsListWindow.cs:10 | 267 | XUi-контроллер `CharacterCosmeticsListWindow` (в XUi XML: controller="CharacterCosmeticsListWindow"); база XUiController |
| XUiC_CharacterCosmeticWindow | class | XUiController | XUiC_CharacterCosmeticWindow.cs:5 | 393 | XUi-контроллер `CharacterCosmeticWindow` (в XUi XML: controller="CharacterCosmeticWindow"); база XUiController |
| XUiC_CharacterCosmeticWindowGroup | class | XUiController | XUiC_CharacterCosmeticWindowGroup.cs:3 | 71 | XUi-контроллер `CharacterCosmeticWindowGroup` (в XUi XML: controller="CharacterCosmeticWindowGroup"); база XUiController |
| XUiC_CharacterFrameWindow | class | XUiController | XUiC_CharacterFrameWindow.cs:7 | 669 | XUi-контроллер `CharacterFrameWindow` (в XUi XML: controller="CharacterFrameWindow"); база XUiController |
| XUiC_CharacterSheetWindowGroup | class | XUiController | XUiC_CharacterSheetWindowGroup.cs:3 | 37 | XUi-контроллер `CharacterSheetWindowGroup` (в XUi XML: controller="CharacterSheetWindowGroup"); база XUiController |
| XUiC_Chat | class | XUiController | XUiC_Chat.cs:7 | 431 | XUi-контроллер `Chat` (в XUi XML: controller="Chat"); база XUiController |
| XUiC_Chat.ChatMessagingHandler | class |  | XUiC_Chat.cs:99 | 16 |  |
| XUiC_Chat.ChatTarget | class | IComparable<ChatTarget> | XUiC_Chat.cs:10 | 82 | методы: ToString, Send, IsValid, CompareTo |
| XUiC_Chat.GetTargetDisplayName | delegate |  | XUiC_Chat.cs:95 | 1 | delegate: public delegate string GetTargetDisplayName(EChatType _chatType, string _targetId) |
| XUiC_Chat.IsValidTarget | delegate |  | XUiC_Chat.cs:93 | 1 | delegate: public delegate bool IsValidTarget(EChatType _chatType, string _targetId) |
| XUiC_Chat.SendMessage | delegate |  | XUiC_Chat.cs:97 | 1 | delegate: public delegate void SendMessage(EChatType _chatType, string _targetId, string _message) |
| XUiC_ChatOutput | class | XUiController | XUiC_ChatOutput.cs:6 | 184 | XUi-контроллер `ChatOutput` (в XUi XML: controller="ChatOutput"); база XUiController |
| XUiC_CollectedItem | class | XUiController | XUiC_CollectedItem.cs:4 | 102 | XUi-контроллер `CollectedItem` (в XUi XML: controller="CollectedItem"); база XUiController |
| XUiC_CollectedItemList | class | XUiController | XUiC_CollectedItemList.cs:6 | 475 | XUi-контроллер `CollectedItemList` (в XUi XML: controller="CollectedItemList"); база XUiController |
| XUiC_CollectedItemList.Data | class |  | XUiC_CollectedItemList.cs:9 | 19 |  |
| XUiC_CollectorFuelGrid | class | XUiC_VariableHeightGrid, ITileEntityChangedListener | XUiC_CollectorFuelGrid.cs:4 | 283 | XUi-контроллер `CollectorFuelGrid` (в XUi XML: controller="CollectorFuelGrid"); база XUiC_VariableHeightGrid |
| XUiC_CollectorFuelGrid.FuelBehavior | enum |  | XUiC_CollectorFuelGrid.cs:7 | 6 | enum (2): Fuel, Catalyst |
| XUiC_CollectorFuelWindow | class | XUiController | XUiC_CollectorFuelWindow.cs:3 | 44 | XUi-контроллер `CollectorFuelWindow` (в XUi XML: controller="CollectorFuelWindow"); база XUiController |
| XUiC_ColorPicker | class | XUiController | XUiC_ColorPicker.cs:7 | 268 | XUi-контроллер `ColorPicker` (в XUi XML: controller="ColorPicker"); база XUiController |
| XUiC_CombineGrid | class | XUiC_ItemStackGrid | XUiC_CombineGrid.cs:4 | 418 | XUi-контроллер `CombineGrid` (в XUi XML: controller="CombineGrid"); база XUiC_ItemStackGrid |
| XUiC_CombineWindowGroup | class | XUiController | XUiC_CombineWindowGroup.cs:3 | 99 | XUi-контроллер `CombineWindowGroup` (в XUi XML: controller="CombineWindowGroup"); база XUiController |
| XUiC_ComboBox | class | XUiC_ComboBoxBase | XUiC_ComboBox.cs:3 | 86 | XUi-контроллер `ComboBox` (в XUi XML: controller="ComboBox"); база XUiC_ComboBoxBase |
| XUiC_ComboBox.CustomValueFormatterDelegate | delegate |  | XUiC_ComboBox.cs:8 | 1 | delegate: public delegate string CustomValueFormatterDelegate(TValue _value) |
| XUiC_ComboBox.XUiEvent_ValueChanged | delegate |  | XUiC_ComboBox.cs:6 | 1 | delegate: public delegate void XUiEvent_ValueChanged(XUiController _sender, TValue _oldValue, TValue |
| XUiC_ComboBoxBase | class | XUiController | XUiC_ComboBoxBase.cs:6 | 790 | XUi-контроллер `ComboBoxBase` (в XUi XML: controller="ComboBoxBase"); база XUiController |
| XUiC_ComboBoxBase.XUiEvent_GenericValueChanged | delegate |  | XUiC_ComboBoxBase.cs:9 | 1 | delegate: public delegate void XUiEvent_GenericValueChanged(XUiController _sender) |
| XUiC_ComboBoxBase.XUiEvent_HoveredStateChanged | delegate |  | XUiC_ComboBoxBase.cs:11 | 1 | delegate: public delegate void XUiEvent_HoveredStateChanged(XUiController _sender, bool _isOverMainA |
| XUiC_ComboBoxBool | class | XUiC_ComboBox<bool> | XUiC_ComboBoxBool.cs:3 | 157 | XUi-контроллер `ComboBoxBool` (в XUi XML: controller="ComboBoxBool"); база XUiC_ComboBox<bool> |
| XUiC_ComboBoxEnum | class | XUiC_ComboBox<TEnum> | XUiC_ComboBoxEnum.cs:6 | 333 | XUi-контроллер `ComboBoxEnum` (в XUi XML: controller="ComboBoxEnum"); база XUiC_ComboBox<TEnum> |
| XUiC_ComboBoxFloat | class | XUiC_ComboBoxOrdinal<double> | XUiC_ComboBoxFloat.cs:3 | 103 | XUi-контроллер `ComboBoxFloat` (в XUi XML: controller="ComboBoxFloat"); база XUiC_ComboBoxOrdinal<double> |
| XUiC_ComboBoxInt | class | XUiC_ComboBoxOrdinal<long> | XUiC_ComboBoxInt.cs:3 | 138 | XUi-контроллер `ComboBoxInt` (в XUi XML: controller="ComboBoxInt"); база XUiC_ComboBoxOrdinal<long> |
| XUiC_ComboBoxList | class | XUiC_ComboBox<TElement> | XUiC_ComboBoxList.cs:7 | 470 | XUi-контроллер `ComboBoxList` (в XUi XML: controller="ComboBoxList"); база XUiC_ComboBox<TElement> |
| XUiC_ComboBoxOrdinal | class | XUiC_ComboBox<TValue> | XUiC_ComboBoxOrdinal.cs:4 | 129 | XUi-контроллер `ComboBoxOrdinal` (в XUi XML: controller="ComboBoxOrdinal"); база XUiC_ComboBox<TValue> |
| XUiC_CompanionEntry | class | XUiController | XUiC_CompanionEntry.cs:5 | 376 | XUi-контроллер `CompanionEntry` (в XUi XML: controller="CompanionEntry"); база XUiController |
| XUiC_CompanionEntryList | class | XUiController | XUiC_CompanionEntryList.cs:6 | 108 | XUi-контроллер `CompanionEntryList` (в XUi XML: controller="CompanionEntryList"); база XUiController |
| XUiC_CompassWindow | class | XUiController | XUiC_CompassWindow.cs:6 | 549 | XUi-контроллер `CompassWindow` (в XUi XML: controller="CompassWindow"); база XUiController |
| XUiC_ConfirmationPrompt | class | XUiController | XUiC_ConfirmationPrompt.cs:4 | 164 | XUi-контроллер `ConfirmationPrompt` (в XUi XML: controller="ConfirmationPrompt"); база XUiController |
| XUiC_ConfirmationPrompt.Result | enum |  | XUiC_ConfirmationPrompt.cs:7 | 5 | enum (2): Cancelled, Confirmed |
| XUiC_ContainerStandardControls | class | XUiController | XUiC_ContainerStandardControls.cs:4 | 433 | XUi-контроллер `ContainerStandardControls` (в XUi XML: controller="ContainerStandardControls"); база XUiController |
| XUiC_ContainerStandardControls.MatchesFiltersDelegate | delegate |  | XUiC_ContainerStandardControls.cs:7 | 1 | delegate: public delegate bool MatchesFiltersDelegate(ItemStack _stack) |
| XUiC_ContainerStandardControls.MoveAllowedDelegate | delegate |  | XUiC_ContainerStandardControls.cs:11 | 1 | delegate: public delegate bool MoveAllowedDelegate(out XUiController _parentWindow, out XUiC_ItemSta |
| XUiC_ContainerStandardControls.SearchFiltersChangedDelegate | delegate |  | XUiC_ContainerStandardControls.cs:9 | 1 | delegate: public delegate void SearchFiltersChangedDelegate(MatchesFiltersDelegate _newFiltersDelega |
| XUiC_ContinueGame | class | XUiC_NewContinueBase | XUiC_ContinueGame.cs:7 | 423 | XUi-контроллер `ContinueGame` (в XUi XML: controller="ContinueGame"); база XUiC_NewContinueBase |
| XUiC_Counter | class | XUiController | XUiC_Counter.cs:3 | 203 | XUi-контроллер `Counter` (в XUi XML: controller="Counter"); база XUiController |
| XUiC_CraftingInfoWindow | class | XUiC_InfoWindow | XUiC_CraftingInfoWindow.cs:4 | 629 | XUi-контроллер `CraftingInfoWindow` (в XUi XML: controller="CraftingInfoWindow"); база XUiC_InfoWindow |
| XUiC_CraftingInfoWindow.TabTypes | enum |  | XUiC_CraftingInfoWindow.cs:7 | 6 | enum (3): Ingredients, Description, UnlockedBy |
| XUiC_CraftingListInfo | class | XUiController | XUiC_CraftingListInfo.cs:3 | 115 | XUi-контроллер `CraftingListInfo` (в XUi XML: controller="CraftingListInfo"); база XUiController |
| XUiC_CraftingQueue | class | XUiController | XUiC_CraftingQueue.cs:3 | 179 | XUi-контроллер `CraftingQueue` (в XUi XML: controller="CraftingQueue"); база XUiController |
| XUiC_CraftingToolWindow | class |  | XUiC_CraftingToolWindow.cs:3 | 4 | XUi-контроллер `CraftingToolWindow` (в XUi XML: controller="CraftingToolWindow"); база  |
| XUiC_CraftingWindowGroup | class | XUiController | XUiC_CraftingWindowGroup.cs:3 | 104 | XUi-контроллер `CraftingWindowGroup` (в XUi XML: controller="CraftingWindowGroup"); база XUiController |
| XUiC_CreatePoi | class | XUiController | XUiC_CreatePoi.cs:7 | 482 | XUi-контроллер `CreatePoi` (в XUi XML: controller="CreatePoi"); база XUiController |
| XUiC_CreatePoi.PoiSizeInfo | class |  | XUiC_CreatePoi.cs:10 | 71 | методы: ToString |
| XUiC_Creative2Stack | class | XUiC_ItemStack | XUiC_Creative2Stack.cs:3 | 28 | XUi-контроллер `Creative2Stack` (в XUi XML: controller="Creative2Stack"); база XUiC_ItemStack |
| XUiC_Creative2StackGrid | class | XUiC_ItemStackGrid | XUiC_Creative2StackGrid.cs:3 | 98 | XUi-контроллер `Creative2StackGrid` (в XUi XML: controller="Creative2StackGrid"); база XUiC_ItemStackGrid |
| XUiC_Creative2Window | class | XUiController | XUiC_Creative2Window.cs:8 | 616 | XUi-контроллер `Creative2Window` (в XUi XML: controller="Creative2Window"); база XUiController |
| XUiC_Creative2WindowGroup | class | XUiController | XUiC_Creative2WindowGroup.cs:3 | 16 | XUi-контроллер `Creative2WindowGroup` (в XUi XML: controller="Creative2WindowGroup"); база XUiController |
| XUiC_Credits | class | XUiController | XUiC_Credits.cs:7 | 211 | XUi-контроллер `Credits` (в XUi XML: controller="Credits"); база XUiController |
| XUiC_CustomCharacterWindowGroup | class | XUiController | XUiC_CustomCharacterWindowGroup.cs:4 | 690 | XUi-контроллер `CustomCharacterWindowGroup` (в XUi XML: controller="CustomCharacterWindowGroup"); база XUiController |
| XUiC_CustomCharacterWindowGroup.NameData | struct |  | XUiC_CustomCharacterWindowGroup.cs:8 | 13 | методы: ToString |
| XUiC_DataManagement | class | XUiController | XUiC_DataManagement.cs:9 | 1070 | XUi-контроллер `DataManagement` (в XUi XML: controller="DataManagement"); база XUiController |
| XUiC_DataManagement.DeletionMode | enum |  | XUiC_DataManagement.cs:12 | 9 | enum (5): None, World, Save, Player, BlockedPlayers |
| XUiC_DataManagementBar | class | XUiController | XUiC_DataManagementBar.cs:6 | 454 | XUi-контроллер `DataManagementBar` (в XUi XML: controller="DataManagementBar"); база XUiController |
| XUiC_DataManagementBar.BarRegion | struct | IEquatable<BarRegion> | XUiC_DataManagementBar.cs:16 | 26 | методы: Equals |
| XUiC_DataManagementBar.DisplayMode | enum |  | XUiC_DataManagementBar.cs:43 | 5 | enum (2): Selection, Preview |
| XUiC_DataManagementBar.SelectionDepth | enum |  | XUiC_DataManagementBar.cs:9 | 6 | enum (3): Primary, Secondary, Tertiary |
| XUiC_DeathBar | class | XUiController | XUiC_DeathBar.cs:4 | 76 | XUi-контроллер `DeathBar` (в XUi XML: controller="DeathBar"); база XUiController |
| XUiC_DemoWindow | class | XUiController | XUiC_DemoWindow.cs:4 | 44 | XUi-контроллер `DemoWindow` (в XUi XML: controller="DemoWindow"); база XUiController |
| XUiC_DewCollectorContainer | class | XUiC_VariableHeightGrid, ITileEntityChangedListener | XUiC_DewCollectorContainer.cs:4 | 205 | XUi-контроллер `DewCollectorContainer` (в XUi XML: controller="DewCollectorContainer"); база XUiC_VariableHeightGrid |
| XUiC_DewCollectorModGrid | class | XUiC_ItemStackGrid | XUiC_DewCollectorModGrid.cs:3 | 86 | XUi-контроллер `DewCollectorModGrid` (в XUi XML: controller="DewCollectorModGrid"); база XUiC_ItemStackGrid |
| XUiC_DewCollectorStack | class | XUiC_RequiredItemStack | XUiC_DewCollectorStack.cs:4 | 190 | XUi-контроллер `DewCollectorStack` (в XUi XML: controller="DewCollectorStack"); база XUiC_RequiredItemStack |
| XUiC_DewCollectorWindow | class | XUiController | XUiC_DewCollectorWindow.cs:8 | 196 | XUi-контроллер `DewCollectorWindow` (в XUi XML: controller="DewCollectorWindow"); база XUiController |
| XUiC_DewCollectorWindowGroup | class | XUiController | XUiC_DewCollectorWindowGroup.cs:7 | 188 | XUi-контроллер `DewCollectorWindowGroup` (в XUi XML: controller="DewCollectorWindowGroup"); база XUiController |
| XUiC_DialogRespondentName | class | XUiController | XUiC_DialogRespondentName.cs:3 | 46 | XUi-контроллер `DialogRespondentName` (в XUi XML: controller="DialogRespondentName"); база XUiController |
| XUiC_DialogResponseEntry | class | XUiController | XUiC_DialogResponseEntry.cs:3 | 162 | XUi-контроллер `DialogResponseEntry` (в XUi XML: controller="DialogResponseEntry"); база XUiController |
| XUiC_DialogResponseList | class | XUiController | XUiC_DialogResponseList.cs:4 | 134 | XUi-контроллер `DialogResponseList` (в XUi XML: controller="DialogResponseList"); база XUiController |
| XUiC_DialogStatementWindow | class | XUiController | XUiC_DialogStatementWindow.cs:3 | 73 | XUi-контроллер `DialogStatementWindow` (в XUi XML: controller="DialogStatementWindow"); база XUiController |
| XUiC_DialogWindowGroup | class | XUiController | XUiC_DialogWindowGroup.cs:4 | 89 | XUi-контроллер `DialogWindowGroup` (в XUi XML: controller="DialogWindowGroup"); база XUiController |
| XUiC_DiscordBlockedUsers | class | XUiController | XUiC_DiscordBlockedUsers.cs:3 | 18 | XUi-контроллер `DiscordBlockedUsers` (в XUi XML: controller="DiscordBlockedUsers"); база XUiController |
| XUiC_DiscordBlockedUsersList | class | XUiC_List<XUiC_DiscordBlockedUsersList.Entry> | XUiC_DiscordBlockedUsersList.cs:5 | 149 | XUi-контроллер `DiscordBlockedUsersList` (в XUi XML: controller="DiscordBlockedUsersList"); база XUiC_List<XUiC_DiscordBlockedUsersList.Entry> |
| XUiC_DiscordBlockedUsersList.DiscordBlockedUsersListEntryController | class | XUiC_ListEntry | XUiC_DiscordBlockedUsersList.cs:45 | 56 | методы: Init, SetEntry, bindingDisplayName |
| XUiC_DiscordBlockedUsersList.Entry | class | XUiListEntry<Entry> | XUiC_DiscordBlockedUsersList.cs:8 | 36 | методы: CompareTo, MatchesSearch |
| XUiC_DiscordFriendsList | class | XUiC_List<XUiC_DiscordFriendsList.FriendEntry> | XUiC_DiscordFriendsList.cs:7 | 477 | XUi-контроллер `DiscordFriendsList` (в XUi XML: controller="DiscordFriendsList"); база XUiC_List<XUiC_DiscordFriendsList.FriendEntry> |
| XUiC_DiscordFriendsList.DiscordFriendsListEntryController | class | XUiC_ListEntry | XUiC_DiscordFriendsList.cs:145 | 193 | методы: Init, SetEntry, bindingDisplayName, bindingDiscordStateIcon, bindingStatusText |
| XUiC_DiscordFriendsList.FriendEntry | class | XUiListEntry<FriendEntry> | XUiC_DiscordFriendsList.cs:10 | 134 | методы: CompareTo, MatchesSearch |
| XUiC_DiscordFriendsList.FriendEntry.EEntryType | enum |  | XUiC_DiscordFriendsList.cs:13 | 5 | enum (2): SectionHeader, User |
| XUiC_DiscordFriendsList.FriendEntry.ESection | enum |  | XUiC_DiscordFriendsList.cs:19 | 8 | enum (5): InServer, OnlineInGame, Online, Offline, Count |
| XUiC_DiscordInfo | class | XUiController | XUiC_DiscordInfo.cs:4 | 99 | XUi-контроллер `DiscordInfo` (в XUi XML: controller="DiscordInfo"); база XUiController |
| XUiC_DiscordLobbyControl | class | XUiController | XUiC_DiscordLobbyControl.cs:4 | 105 | XUi-контроллер `DiscordLobbyControl` (в XUi XML: controller="DiscordLobbyControl"); база XUiController |
| XUiC_DiscordLobbyMemberList | class | XUiC_List<XUiC_DiscordLobbyMemberList.LobbyMember> | XUiC_DiscordLobbyMemberList.cs:5 | 143 | XUi-контроллер `DiscordLobbyMemberList` (в XUi XML: controller="DiscordLobbyMemberList"); база XUiC_List<XUiC_DiscordLobbyMemberList.LobbyMember> |
| XUiC_DiscordLobbyMemberList.EntryController | class | XUiC_ListEntry | XUiC_DiscordLobbyMemberList.cs:41 | 39 | методы: bindingIsSelf, bindingDisplayName, bindingIsSpeaking, bindingVoiceMuted, bindingOutputMuted |
| XUiC_DiscordLobbyMemberList.LobbyMember | class | XUiListEntry<LobbyMember> | XUiC_DiscordLobbyMemberList.cs:8 | 32 | методы: CompareTo, MatchesSearch |
| XUiC_DiscordLogin | class | XUiController | XUiC_DiscordLogin.cs:4 | 357 | XUi-контроллер `DiscordLogin` (в XUi XML: controller="DiscordLogin"); база XUiController |
| XUiC_DiscordMainMenuButton | class | XUiController | XUiC_DiscordMainMenuButton.cs:3 | 99 | XUi-контроллер `DiscordMainMenuButton` (в XUi XML: controller="DiscordMainMenuButton"); база XUiController |
| XUiC_DiscordMainMenuFriends | class | XUiController | XUiC_DiscordMainMenuFriends.cs:3 | 73 | XUi-контроллер `DiscordMainMenuFriends` (в XUi XML: controller="DiscordMainMenuFriends"); база XUiController |
| XUiC_DiscordPendingList | class | XUiC_List<XUiC_DiscordPendingList.PendingEntry> | XUiC_DiscordPendingList.cs:6 | 222 | XUi-контроллер `DiscordPendingList` (в XUi XML: controller="DiscordPendingList"); база XUiC_List<XUiC_DiscordPendingList.PendingEntry> |
| XUiC_DiscordPendingList.DiscordPendingListEntryController | class | XUiC_ListEntry | XUiC_DiscordPendingList.cs:54 | 86 | методы: Init, SetEntry, bindingDisplayName, bindingEntryType |
| XUiC_DiscordPendingList.PendingEntry | class | XUiListEntry<PendingEntry> | XUiC_DiscordPendingList.cs:9 | 44 | методы: CompareTo, MatchesSearch |
| XUiC_DiscordPendingList.PendingEntry.EEntryType | enum |  | XUiC_DiscordPendingList.cs:12 | 7 | enum (4): JoinRequest, Invite, FriendRequestGame, FriendRequestDiscord |
| XUiC_DiscordVoiceControls | class | XUiController | XUiC_DiscordVoiceControls.cs:4 | 96 | XUi-контроллер `DiscordVoiceControls` (в XUi XML: controller="DiscordVoiceControls"); база XUiController |
| XUiC_DiscordWindow | class | XUiController | XUiC_DiscordWindow.cs:3 | 90 | XUi-контроллер `DiscordWindow` (в XUi XML: controller="DiscordWindow"); база XUiController |
| XUiC_DlcList | class | XUiC_List<XUiC_DlcList.DlcEntry> | XUiC_DlcList.cs:6 | 160 | XUi-контроллер `DlcList` (в XUi XML: controller="DlcList"); база XUiC_List<XUiC_DlcList.DlcEntry> |
| XUiC_DlcList.DlcEntry | class | XUiListEntry<DlcEntry> | XUiC_DlcList.cs:9 | 25 | методы: CompareTo |
| XUiC_DlcList.DlcListEntryController | class | XUiC_ListEntry | XUiC_DlcList.cs:35 | 69 | методы: Init, bindingTextureUri |
| XUiC_DlcWindow | class | XUiController | XUiC_DlcWindow.cs:4 | 75 | XUi-контроллер `DlcWindow` (в XUi XML: controller="DlcWindow"); база XUiController |
| XUiC_DlcWindowNew | class | XUiController | XUiC_DlcWindowNew.cs:4 | 84 | XUi-контроллер `DlcWindowNew` (в XUi XML: controller="DlcWindowNew"); база XUiController |
| XUiC_DMBaseList | class | XUiC_List<T> | XUiC_DMBaseList.cs:1 | 53 | XUi-контроллер `DMBaseList` (в XUi XML: controller="DMBaseList"); база XUiC_List<T> |
| XUiC_DMBaseList.ListEntryHoveredDelegate | delegate |  | XUiC_DMBaseList.cs:3 | 1 | delegate: public delegate void ListEntryHoveredDelegate(T _entry, bool _isOver) |
| XUiC_DMPlayersList | class | XUiC_DMBaseList<XUiC_DMPlayersList.ListEntry> | XUiC_DMPlayersList.cs:6 | 263 | XUi-контроллер `DMPlayersList` (в XUi XML: controller="DMPlayersList"); база XUiC_DMBaseList<XUiC_DMPlayersList.ListEntry> |
| XUiC_DMPlayersList.EntryController | class | XUiC_ListEntry | XUiC_DMPlayersList.cs:70 | 89 | методы: bindingSaveName, bindingPlatform, bindingLastPlayed, bindingLastPlayedInfo, bindingDistance |
| XUiC_DMPlayersList.ListEntry | class | XUiListEntry<ListEntry> | XUiC_DMPlayersList.cs:9 | 60 | методы: CanShowProfile, CompareTo, MatchesSearch |
| XUiC_DMSavegamesList | class | XUiC_DMBaseList<XUiC_DMSavegamesList.ListEntry> | XUiC_DMSavegamesList.cs:5 | 329 | XUi-контроллер `DMSavegamesList` (в XUi XML: controller="DMSavegamesList"); база XUiC_DMBaseList<XUiC_DMSavegamesList.ListEntry> |
| XUiC_DMSavegamesList.EntryController | class | XUiC_ListEntry | XUiC_DMSavegamesList.cs:63 | 159 | методы: bindingSaveName, bindingWorldName, bindingVersion, bindingVersionTooltip, bindingLastPlayed |
| XUiC_DMSavegamesList.ListEntry | class | XUiListEntry<ListEntry> | XUiC_DMSavegamesList.cs:8 | 54 | методы: CompareTo, MatchesSearch |
| XUiC_DMWorldList | class | XUiC_DMBaseList<XUiC_DMWorldList.ListEntry> | XUiC_DMWorldList.cs:6 | 342 | XUi-контроллер `DMWorldList` (в XUi XML: controller="DMWorldList"); база XUiC_DMBaseList<XUiC_DMWorldList.ListEntry> |
| XUiC_DMWorldList.EntryController | class | XUiC_ListEntry | XUiC_DMWorldList.cs:88 | 170 | методы: bindingWorldDataSize, bindingSaveDataSize, bindingSaveDataCount, bindingIsRoamingOptional, bindingNameColor |
| XUiC_DMWorldList.ListEntry | class | XUiListEntry<ListEntry> | XUiC_DMWorldList.cs:9 | 78 | методы: CompareTo, MatchesSearch |
| XUiC_DragAndDropWindow | class | XUiController | XUiC_DragAndDropWindow.cs:5 | 179 | XUi-контроллер `DragAndDropWindow` (в XUi XML: controller="DragAndDropWindow"); база XUiController |
| XUiC_DroneWindowGroup | class | XUiController | XUiC_DroneWindowGroup.cs:3 | 93 | XUi-контроллер `DroneWindowGroup` (в XUi XML: controller="DroneWindowGroup"); база XUiController |
| XUiC_DropDown | class | XUiController | XUiC_DropDown.cs:7 | 545 | XUi-контроллер `DropDown` (в XUi XML: controller="DropDown"); база XUiController |
| XUiC_DropDown.Entry | class | XUiController | XUiC_DropDown.cs:10 | 76 | методы: OnOpen, OnPressed, Update |
| XUiC_DropDown.XUiEvent_InputOnChangedEventHandler | delegate |  | XUiC_DropDown.cs:87 | 1 | delegate: public delegate void XUiEvent_InputOnChangedEventHandler(XUiController _sender, string _te |
| XUiC_EditingTools | class | XUiController | XUiC_EditingTools.cs:3 | 48 | XUi-контроллер `EditingTools` (в XUi XML: controller="EditingTools"); база XUiController |
| XUiC_EditingToolsDialogBase | class | XUiController | XUiC_EditingToolsDialogBase.cs:3 | 59 | XUi-контроллер `EditingToolsDialogBase` (в XUi XML: controller="EditingToolsDialogBase"); база XUiController |
| XUiC_EditingToolsPoiEditor | class | XUiC_EditingToolsDialogBase | XUiC_EditingToolsPoiEditor.cs:3 | 32 | XUi-контроллер `EditingToolsPoiEditor` (в XUi XML: controller="EditingToolsPoiEditor"); база XUiC_EditingToolsDialogBase |
| XUiC_EditorPanelSelector | class | XUiController | XUiC_EditorPanelSelector.cs:3 | 95 | XUi-контроллер `EditorPanelSelector` (в XUi XML: controller="EditorPanelSelector"); база XUiController |
| XUiC_EditorStat | class | XUiController | XUiC_EditorStat.cs:5 | 301 | XUi-контроллер `EditorStat` (в XUi XML: controller="EditorStat"); база XUiController |
| XUiC_EmptyInfoWindow | class | XUiC_InfoWindow | XUiC_EmptyInfoWindow.cs:5 | 39 | XUi-контроллер `EmptyInfoWindow` (в XUi XML: controller="EmptyInfoWindow"); база XUiC_InfoWindow |
| XUiC_EnteringArea | class | XUiController | XUiC_EnteringArea.cs:5 | 350 | XUi-контроллер `EnteringArea` (в XUi XML: controller="EnteringArea"); база XUiController |
| XUiC_EquipmentStack | class | XUiC_SelectableEntry | XUiC_EquipmentStack.cs:6 | 571 | XUi-контроллер `EquipmentStack` (в XUi XML: controller="EquipmentStack"); база XUiC_SelectableEntry |
| XUiC_EquipmentStackGrid | class | XUiController | XUiC_EquipmentStackGrid.cs:5 | 150 | XUi-контроллер `EquipmentStackGrid` (в XUi XML: controller="EquipmentStackGrid"); база XUiController |
| XUiC_EulaWindow | class | XUiController | XUiC_EulaWindow.cs:9 | 323 | XUi-контроллер `EulaWindow` (в XUi XML: controller="EulaWindow"); база XUiController |
| XUiC_ExitingGame | class | XUiController | XUiC_ExitingGame.cs:3 | 17 | XUi-контроллер `ExitingGame` (в XUi XML: controller="ExitingGame"); база XUiController |
| XUiC_ExportPrefab | class | XUiController | XUiC_ExportPrefab.cs:3 | 97 | XUi-контроллер `ExportPrefab` (в XUi XML: controller="ExportPrefab"); база XUiController |
| XUiC_FocusedBlockHealth | class | XUiController | XUiC_FocusedBlockHealth.cs:3 | 106 | XUi-контроллер `FocusedBlockHealth` (в XUi XML: controller="FocusedBlockHealth"); база XUiController |
| XUiC_FullScreenCollider | class | XUiController | XUiC_FullScreenCollider.cs:4 | 35 | XUi-контроллер `FullScreenCollider` (в XUi XML: controller="FullScreenCollider"); база XUiController |
| XUiC_GameEventMenu | class | XUiController | XUiC_GameEventMenu.cs:4 | 99 | XUi-контроллер `GameEventMenu` (в XUi XML: controller="GameEventMenu"); база XUiController |
| XUiC_GameEventsList | class | XUiC_List<XUiC_GameEventsList.GameEventEntry> | XUiC_GameEventsList.cs:5 | 81 | XUi-контроллер `GameEventsList` (в XUi XML: controller="GameEventsList"); база XUiC_List<XUiC_GameEventsList.GameEventEntry> |
| XUiC_GameEventsList.EntryController | class | XUiC_ListEntry | XUiC_GameEventsList.cs:35 | 11 |  |
| XUiC_GameEventsList.GameEventEntry | class | XUiListEntry<GameEventEntry> | XUiC_GameEventsList.cs:8 | 26 | методы: CompareTo, MatchesSearch |
| XUiC_GamepadCalloutWindow | class | XUiController | XUiC_GamepadCalloutWindow.cs:8 | 538 | XUi-контроллер `GamepadCalloutWindow` (в XUi XML: controller="GamepadCalloutWindow"); база XUiController |
| XUiC_GamepadCalloutWindow.Callout | class | MonoBehaviour | XUiC_GamepadCalloutWindow.cs:43 | 91 | методы: Awake, SetupCallout, SetAtlas, FreeCallout, RefreshIcon |
| XUiC_GamepadCalloutWindow.CalloutType | enum |  | XUiC_GamepadCalloutWindow.cs:11 | 21 | enum (18): Menu, MenuLoot, MenuHoverItem, MenuHoverAir, SelectedOption, MenuCategory… |
| XUiC_GamepadCalloutWindow.VisibilityData | class |  | XUiC_GamepadCalloutWindow.cs:33 | 9 |  |
| XUiC_GamePrefSelector | class | XUiController | XUiC_GamePrefSelector.cs:6 | 676 | XUi-контроллер `GamePrefSelector` (в XUi XML: controller="GamePrefSelector"); база XUiController |
| XUiC_GamePrefSelector.EOptionValueType | enum |  | XUiC_GamePrefSelector.cs:9 | 8 | enum (5): Null, Custom, Any, Int, String |
| XUiC_GamePrefSelector.GameOptionValue | struct | IEquatable<GameOptionValue> | XUiC_GamePrefSelector.cs:18 | 74 | методы: ToString, Equals, Equals, GetHashCode |
| XUiC_GridWarpSettings | class | XUiC_SignWarpSettings | XUiC_GridWarpSettings.cs:4 | 150 | XUi-контроллер `GridWarpSettings` (в XUi XML: controller="GridWarpSettings"); база XUiC_SignWarpSettings |
| XUiC_HUDStatBar | class | XUiController | XUiC_HUDStatBar.cs:4 | 669 | XUi-контроллер `HUDStatBar` (в XUi XML: controller="HUDStatBar"); база XUiController |
| XUiC_InfoWindow | class | XUiController | XUiC_InfoWindow.cs:4 | 39 | XUi-контроллер `InfoWindow` (в XUi XML: controller="InfoWindow"); база XUiController |
| XUiC_InGameDebugMenu | class | XUiController | XUiC_InGameDebugMenu.cs:6 | 471 | XUi-контроллер `InGameDebugMenu` (в XUi XML: controller="InGameDebugMenu"); база XUiController |
| XUiC_InGameHUD | class | XUiController | XUiC_InGameHUD.cs:3 | 24 | XUi-контроллер `InGameHUD` (в XUi XML: controller="InGameHUD"); база XUiController |
| XUiC_InGameMenuWindow | class | XUiController | XUiC_InGameMenuWindow.cs:5 | 277 | XUi-контроллер `InGameMenuWindow` (в XUi XML: controller="InGameMenuWindow"); база XUiController |
| XUiC_InGameTimeControls | class | XUiController | XUiC_InGameTimeControls.cs:4 | 219 | XUi-контроллер `InGameTimeControls` (в XUi XML: controller="InGameTimeControls"); база XUiController |
| XUiC_IngredientEntry | class | XUiController | XUiC_IngredientEntry.cs:4 | 216 | XUi-контроллер `IngredientEntry` (в XUi XML: controller="IngredientEntry"); база XUiController |
| XUiC_IngredientList | class | XUiController | XUiC_IngredientList.cs:4 | 131 | XUi-контроллер `IngredientList` (в XUi XML: controller="IngredientList"); база XUiController |
| XUiC_InteractionPrompt | class | XUiController | XUiC_InteractionPrompt.cs:3 | 74 | XUi-контроллер `InteractionPrompt` (в XUi XML: controller="InteractionPrompt"); база XUiController |
| XUiC_ItemActionEntry | class | XUiController | XUiC_ItemActionEntry.cs:8 | 267 | XUi-контроллер `ItemActionEntry` (в XUi XML: controller="ItemActionEntry"); база XUiController |
| XUiC_ItemActionEntry.TimedAction | class | MonoBehaviour | XUiC_ItemActionEntry.cs:11 | 27 | методы: InitiateTimer |
| XUiC_ItemActionList | class | XUiController | XUiC_ItemActionList.cs:6 | 501 | XUi-контроллер `ItemActionList` (в XUi XML: controller="ItemActionList"); база XUiController |
| XUiC_ItemActionList.ItemActionListTypes | enum |  | XUiC_ItemActionList.cs:9 | 15 | enum (12): None, Buff, Crafting, Forge, Item, Loot… |
| XUiC_ItemCosmeticStack | class | XUiC_BasePartStack | XUiC_ItemCosmeticStack.cs:3 | 165 | XUi-контроллер `ItemCosmeticStack` (в XUi XML: controller="ItemCosmeticStack"); база XUiC_BasePartStack |
| XUiC_ItemCosmeticStackGrid | class | XUiController | XUiC_ItemCosmeticStackGrid.cs:3 | 143 | XUi-контроллер `ItemCosmeticStackGrid` (в XUi XML: controller="ItemCosmeticStackGrid"); база XUiController |
| XUiC_ItemDronePartStack | class | XUiC_ItemPartStack | XUiC_ItemDronePartStack.cs:3 | 38 | XUi-контроллер `ItemDronePartStack` (в XUi XML: controller="ItemDronePartStack"); база XUiC_ItemPartStack |
| XUiC_ItemDronePartStackGrid | class | XUiC_ItemPartStackGrid | XUiC_ItemDronePartStackGrid.cs:3 | 13 | XUi-контроллер `ItemDronePartStackGrid` (в XUi XML: controller="ItemDronePartStackGrid"); база XUiC_ItemPartStackGrid |
| XUiC_ItemInfoWindow | class | XUiC_InfoWindow | XUiC_ItemInfoWindow.cs:6 | 837 | Окно информации о предмете (описание/статы/моды) |
| XUiC_ItemPartStack | class | XUiC_BasePartStack | XUiC_ItemPartStack.cs:3 | 163 | XUi-контроллер `ItemPartStack` (в XUi XML: controller="ItemPartStack"); база XUiC_BasePartStack |
| XUiC_ItemPartStackGrid | class | XUiController | XUiC_ItemPartStackGrid.cs:3 | 135 | XUi-контроллер `ItemPartStackGrid` (в XUi XML: controller="ItemPartStackGrid"); база XUiController |
| XUiC_ItemStack | class | XUiC_SelectableEntry, IItemStackController | XUiC_ItemStack.cs:7 | 2055 | Контроллер ячейки предмета (слот): иконка, тинт (GetIconTint), качество, перетаскивание |
| XUiC_ItemStack.flashLockTypes | enum |  | XUiC_ItemStack.cs:10 | 7 | enum (3): None, Allowed, AlreadyEquipped |
| XUiC_ItemStack.LockTypes | enum |  | XUiC_ItemStack.cs:18 | 9 | enum (6): None, Shell, Crafting, Repairing, Scrapping, Burning |
| XUiC_ItemStack.StackLocationTypes | enum |  | XUiC_ItemStack.cs:37 | 17 | enum (14): None, Backpack, ToolBelt, LootContainer, Equipment, Creative… |
| XUiC_ItemStack.StackLockTypes | enum |  | XUiC_ItemStack.cs:28 | 8 | enum (5): None, Assemble, Quest, Tool, Hidden |
| XUiC_ItemStackGrid | class | XUiController | XUiC_ItemStackGrid.cs:4 | 294 | XUi-контроллер `ItemStackGrid` (в XUi XML: controller="ItemStackGrid"); база XUiController |
| XUiC_ItemStackSlot | class | XUiC_SelectableEntry, IItemStackController | XUiC_ItemStackSlot.cs:4 | 446 | XUi-контроллер `ItemStackSlot` (в XUi XML: controller="ItemStackSlot"); база XUiC_SelectableEntry |
| XUiC_ItemStackSlotGrid | class | XUiController | XUiC_ItemStackSlotGrid.cs:3 | 104 | XUi-контроллер `ItemStackSlotGrid` (в XUi XML: controller="ItemStackSlotGrid"); база XUiController |
| XUiC_KaleidoWarpSettings | class | XUiC_SignWarpSettings | XUiC_KaleidoWarpSettings.cs:4 | 101 | XUi-контроллер `KaleidoWarpSettings` (в XUi XML: controller="KaleidoWarpSettings"); база XUiC_SignWarpSettings |
| XUiC_KeypadWindow | class | XUiController | XUiC_KeypadWindow.cs:6 | 121 | XUi-контроллер `KeypadWindow` (в XUi XML: controller="KeypadWindow"); база XUiController |
| XUiC_LevelTools3Window | class | XUiController | XUiC_LevelTools3Window.cs:6 | 208 | XUi-контроллер `LevelTools3Window` (в XUi XML: controller="LevelTools3Window"); база XUiController |
| XUiC_LevelTools3Window.VolumeTypeDefinition | class |  | XUiC_LevelTools3Window.cs:9 | 13 |  |
| XUiC_LevelToolsGenericWindow | class | XUiController | XUiC_LevelToolsGenericWindow.cs:5 | 367 | XUi-контроллер `LevelToolsGenericWindow` (в XUi XML: controller="LevelToolsGenericWindow"); база XUiController |
| XUiC_LevelToolsHelpers | class |  | XUiC_LevelToolsHelpers.cs:6 | 823 | XUi-контроллер `LevelToolsHelpers` (в XUi XML: controller="LevelToolsHelpers"); база  |
| XUiC_LightEditor | class | XUiController | XUiC_LightEditor.cs:8 | 972 | XUi-контроллер `LightEditor` (в XUi XML: controller="LightEditor"); база XUiController |
| XUiC_LightEditor.LightValues | struct |  | XUiC_LightEditor.cs:11 | 39 | методы: IsEqual |
| XUiC_List | class | XUiController | XUiC_List.cs:7 | 920 | XUi-контроллер `List` (в XUi XML: controller="List"); база XUiController |
| XUiC_List.EPagingStepSize | enum |  | XUiC_List.cs:10 | 5 | enum (2): Page, SingleEntry |
| XUiC_List.XUiC_ListEntry | class | XUiController | XUiC_List.cs:16 | 163 | XUi-контроллер `ListEntry` (в XUi XML: controller="ListEntry"); база XUiController |
| XUiC_LoadingScreen | class | XUiController | XUiC_LoadingScreen.cs:9 | 249 | XUi-контроллер `LoadingScreen` (в XUi XML: controller="LoadingScreen"); база XUiController |
| XUiC_Location | class | XUiController | XUiC_Location.cs:4 | 311 | XUi-контроллер `Location` (в XUi XML: controller="Location"); база XUiController |
| XUiC_Location.ShowLocationInfoTypes | enum |  | XUiC_Location.cs:7 | 6 | enum (3): No, Yes, NameOnly |
| XUiC_LoginBase | class | XUiController | XUiC_LoginBase.cs:6 | 181 | XUi-контроллер `LoginBase` (в XUi XML: controller="LoginBase"); база XUiController |
| XUiC_LoginPS5 | class | XUiC_LoginBase | XUiC_LoginPS5.cs:3 | 12 | XUi-контроллер `LoginPS5` (в XUi XML: controller="LoginPS5"); база XUiC_LoginBase |
| XUiC_LootContainer | class | XUiC_ItemStackGrid, ITileEntityChangedListener | XUiC_LootContainer.cs:3 | 135 | XUi-контроллер `LootContainer` (в XUi XML: controller="LootContainer"); база XUiC_ItemStackGrid |
| XUiC_LootWindow | class | XUiController | XUiC_LootWindow.cs:8 | 320 | XUi-контроллер `LootWindow` (в XUi XML: controller="LootWindow"); база XUiController |
| XUiC_LootWindowGroup | class | XUiController | XUiC_LootWindowGroup.cs:5 | 126 | XUi-контроллер `LootWindowGroup` (в XUi XML: controller="LootWindowGroup"); база XUiController |
| XUiC_MainMenu | class | XUiController | XUiC_MainMenu.cs:6 | 203 | XUi-контроллер `MainMenu` (в XUi XML: controller="MainMenu"); база XUiController |
| XUiC_MainMenuButtons | class | XUiController | XUiC_MainMenuButtons.cs:5 | 227 | XUi-контроллер `MainMenuButtons` (в XUi XML: controller="MainMenuButtons"); база XUiController |
| XUiC_MainMenuPlayerName | class | XUiController | XUiC_MainMenuPlayerName.cs:3 | 6 | XUi-контроллер `MainMenuPlayerName` (в XUi XML: controller="MainMenuPlayerName"); база XUiController |
| XUiC_MapArea | class | XUiController | XUiC_MapArea.cs:11 | 1707 | XUi-контроллер `MapArea` (в XUi XML: controller="MapArea"); база XUiController |
| XUiC_MapArea.EStaticMapOverlay | enum |  | XUiC_MapArea.cs:14 | 6 | enum (3): None, Radiation, Biomes |
| XUiC_MapEnterWaypoint | class | XUiController | XUiC_MapEnterWaypoint.cs:3 | 41 | XUi-контроллер `MapEnterWaypoint` (в XUi XML: controller="MapEnterWaypoint"); база XUiController |
| XUiC_MapInvitesList | class | XUiController | XUiC_MapInvitesList.cs:7 | 187 | XUi-контроллер `MapInvitesList` (в XUi XML: controller="MapInvitesList"); база XUiController |
| XUiC_MapInvitesListEntry | class | XUiController | XUiC_MapInvitesListEntry.cs:5 | 134 | XUi-контроллер `MapInvitesListEntry` (в XUi XML: controller="MapInvitesListEntry"); база XUiController |
| XUiC_MapPopupEntry | class | XUiController | XUiC_MapPopupEntry.cs:4 | 15 | XUi-контроллер `MapPopupEntry` (в XUi XML: controller="MapPopupEntry"); база XUiController |
| XUiC_MapPopupList | class | XUiController | XUiC_MapPopupList.cs:3 | 36 | XUi-контроллер `MapPopupList` (в XUi XML: controller="MapPopupList"); база XUiController |
| XUiC_MapStats | class | XUiController | XUiC_MapStats.cs:5 | 92 | XUi-контроллер `MapStats` (в XUi XML: controller="MapStats"); база XUiController |
| XUiC_MapSubPopupEntry | class | XUiController | XUiC_MapSubPopupEntry.cs:4 | 74 | XUi-контроллер `MapSubPopupEntry` (в XUi XML: controller="MapSubPopupEntry"); база XUiController |
| XUiC_MapSubPopupList | class | XUiController | XUiC_MapSubPopupList.cs:3 | 39 | XUi-контроллер `MapSubPopupList` (в XUi XML: controller="MapSubPopupList"); база XUiController |
| XUiC_MapWaypoint | class | XUiController | XUiC_MapWaypoint.cs:4 | 17 | XUi-контроллер `MapWaypoint` (в XUi XML: controller="MapWaypoint"); база XUiController |
| XUiC_MapWaypointList | class | XUiController | XUiC_MapWaypointList.cs:6 | 424 | XUi-контроллер `MapWaypointList` (в XUi XML: controller="MapWaypointList"); база XUiController |
| XUiC_MapWaypointList.WaypointSorter | class | IComparer<Waypoint> | XUiC_MapWaypointList.cs:9 | 25 | методы: Compare |
| XUiC_MapWaypointListEntry | class | XUiController | XUiC_MapWaypointListEntry.cs:4 | 146 | XUi-контроллер `MapWaypointListEntry` (в XUi XML: controller="MapWaypointListEntry"); база XUiController |
| XUiC_MaterialInfoWindow | class | XUiController | XUiC_MaterialInfoWindow.cs:4 | 101 | XUi-контроллер `MaterialInfoWindow` (в XUi XML: controller="MaterialInfoWindow"); база XUiController |
| XUiC_MaterialStack | class | XUiC_SelectableEntry | XUiC_MaterialStack.cs:5 | 313 | XUi-контроллер `MaterialStack` (в XUi XML: controller="MaterialStack"); база XUiC_SelectableEntry |
| XUiC_MaterialStackGrid | class | XUiController | XUiC_MaterialStackGrid.cs:5 | 142 | XUi-контроллер `MaterialStackGrid` (в XUi XML: controller="MaterialStackGrid"); база XUiController |
| XUiC_MaterialWindow | class | XUiController | XUiC_MaterialWindow.cs:4 | 210 | XUi-контроллер `MaterialWindow` (в XUi XML: controller="MaterialWindow"); база XUiController |
| XUiC_MessageBoxWindowGroup | class | XUiController | XUiC_MessageBoxWindowGroup.cs:8 | 500 | XUi-контроллер `MessageBoxWindowGroup` (в XUi XML: controller="MessageBoxWindowGroup"); база XUiController |
| XUiC_MessageBoxWindowGroup.MessageButton | class | XUiController | XUiC_MessageBoxWindowGroup.cs:11 | 231 | методы: Clear, DefaultConfirm, DefaultCancel, Set, OnButtonPressed |
| XUiC_MultiplayerPrivilegeNotification | class | XUiController | XUiC_MultiplayerPrivilegeNotification.cs:7 | 254 | XUi-контроллер `MultiplayerPrivilegeNotification` (в XUi XML: controller="MultiplayerPrivilegeNotification"); база XUiController |
| XUiC_MultiplayerWindows | class | XUiController | XUiC_MultiplayerWindows.cs:4 | 42 | XUi-контроллер `MultiplayerWindows` (в XUi XML: controller="MultiplayerWindows"); база XUiController |
| XUiC_NewContinueBase | class | XUiC_PlayGameDialogBase | XUiC_NewContinueBase.cs:5 | 198 | XUi-контроллер `NewContinueBase` (в XUi XML: controller="NewContinueBase"); база XUiC_PlayGameDialogBase |
| XUiC_NewContinueGameSettings | class | XUiController | XUiC_NewContinueGameSettings.cs:8 | 440 | XUi-контроллер `NewContinueGameSettings` (в XUi XML: controller="NewContinueGameSettings"); база XUiController |
| XUiC_NewGame | class | XUiC_NewContinueBase | XUiC_NewGame.cs:10 | 894 | XUi-контроллер `NewGame` (в XUi XML: controller="NewGame"); база XUiC_NewContinueBase |
| XUiC_NewGame.EWorldType | enum |  | XUiC_NewGame.cs:13 | 6 | enum (3): Handmade, ExistingRandom, CreateRandom |
| XUiC_NewGame.GameWorldInfo | struct |  | XUiC_NewGame.cs:20 | 23 | методы: ToString |
| XUiC_NewsScreen | class | XUiController | XUiC_NewsScreen.cs:4 | 83 | XUi-контроллер `NewsScreen` (в XUi XML: controller="NewsScreen"); база XUiController |
| XUiC_NewsWindow | class | XUiController | XUiC_NewsWindow.cs:7 | 505 | XUi-контроллер `NewsWindow` (в XUi XML: controller="NewsWindow"); база XUiController |
| XUiC_NewsWindow.NewsEntryClickedDelegate | delegate |  | XUiC_NewsWindow.cs:10 | 1 | delegate: public delegate void NewsEntryClickedDelegate(NewsManager.NewsEntry _newsEntry) |
| XUiC_OnScreenIcons | class | XUiController | XUiC_OnScreenIcons.cs:5 | 490 | XUi-контроллер `OnScreenIcons` (в XUi XML: controller="OnScreenIcons"); база XUiController |
| XUiC_OnScreenIcons.OnScreenIcon | class |  | XUiC_OnScreenIcons.cs:8 | 339 | методы: Init, Update, CreateObjects, RemoveFillSprite, RemoveSubSprite |
| XUiC_OptionEntryAbs | class | XUiController | XUiC_OptionEntryAbs.cs:4 | 150 | XUi-контроллер `OptionEntryAbs` (в XUi XML: controller="OptionEntryAbs"); база XUiController |
| XUiC_OptionEntryComboAbs | class | XUiC_OptionEntryAbs | XUiC_OptionEntryComboAbs.cs:3 | 22 | XUi-контроллер `OptionEntryComboAbs` (в XUi XML: controller="OptionEntryComboAbs"); база XUiC_OptionEntryAbs |
| XUiC_OptionEntryCustom | class | XUiC_OptionEntryAbs | XUiC_OptionEntryCustom.cs:4 | 91 | XUi-контроллер `OptionEntryCustom` (в XUi XML: controller="OptionEntryCustom"); база XUiC_OptionEntryAbs |
| XUiC_OptionEntryCustom.ApplyChangesDelegate | delegate |  | XUiC_OptionEntryCustom.cs:7 | 1 | delegate: public delegate void ApplyChangesDelegate(bool _isImmediateApply) |
| XUiC_OptionEntryGamePrefAbs | class | XUiC_OptionEntryComboAbs | XUiC_OptionEntryGamePrefAbs.cs:4 | 76 | XUi-контроллер `OptionEntryGamePrefAbs` (в XUi XML: controller="OptionEntryGamePrefAbs"); база XUiC_OptionEntryComboAbs |
| XUiC_OptionEntryGamePrefBool | class | XUiC_OptionEntryGamePrefAbs | XUiC_OptionEntryGamePrefBool.cs:3 | 180 | XUi-контроллер `OptionEntryGamePrefBool` (в XUi XML: controller="OptionEntryGamePrefBool"); база XUiC_OptionEntryGamePrefAbs |
| XUiC_OptionEntryGamePrefBool.OverrideSettingValueDelegate | delegate |  | XUiC_OptionEntryGamePrefBool.cs:6 | 1 | delegate: public delegate bool OverrideSettingValueDelegate(bool _settingValue, out bool _overrideVa |
| XUiC_OptionEntryGamePrefFloat | class | XUiC_OptionEntryGamePrefAbs | XUiC_OptionEntryGamePrefFloat.cs:4 | 142 | XUi-контроллер `OptionEntryGamePrefFloat` (в XUi XML: controller="OptionEntryGamePrefFloat"); база XUiC_OptionEntryGamePrefAbs |
| XUiC_OptionEntryGamePrefInt | class | XUiC_OptionEntryGamePrefAbs | XUiC_OptionEntryGamePrefInt.cs:3 | 142 | XUi-контроллер `OptionEntryGamePrefInt` (в XUi XML: controller="OptionEntryGamePrefInt"); база XUiC_OptionEntryGamePrefAbs |
| XUiC_OptionEntryGamePrefIntIndex | class | XUiC_OptionEntryGamePrefAbs | XUiC_OptionEntryGamePrefIntIndex.cs:5 | 198 | XUi-контроллер `OptionEntryGamePrefIntIndex` (в XUi XML: controller="OptionEntryGamePrefIntIndex"); база XUiC_OptionEntryGamePrefAbs |
| XUiC_OptionEntryLegacy | class | XUiC_OptionEntryAbs | XUiC_OptionEntryLegacy.cs:3 | 24 | XUi-контроллер `OptionEntryLegacy` (в XUi XML: controller="OptionEntryLegacy"); база XUiC_OptionEntryAbs |
| XUiC_OptionsAudio | class | XUiC_OptionsDialogBase | XUiC_OptionsAudio.cs:7 | 455 | XUi-контроллер `OptionsAudio` (в XUi XML: controller="OptionsAudio"); база XUiC_OptionsDialogBase |
| XUiC_OptionsBlockedPlayersList | class | XUiC_OptionsDialogBase | XUiC_OptionsBlockedPlayersList.cs:4 | 30 | XUi-контроллер `OptionsBlockedPlayersList` (в XUi XML: controller="OptionsBlockedPlayersList"); база XUiC_OptionsDialogBase |
| XUiC_OptionsController | class | XUiC_OptionsControlsBase | XUiC_OptionsController.cs:6 | 392 | XUi-контроллер `OptionsController` (в XUi XML: controller="OptionsController"); база XUiC_OptionsControlsBase |
| XUiC_OptionsController.ControllerLabelMapping | struct |  | XUiC_OptionsController.cs:9 | 23 |  |
| XUiC_OptionsControls | class | XUiC_OptionsControlsBase | XUiC_OptionsControls.cs:5 | 75 | XUi-контроллер `OptionsControls` (в XUi XML: controller="OptionsControls"); база XUiC_OptionsControlsBase |
| XUiC_OptionsControlsBase | class | XUiC_OptionsDialogBase | XUiC_OptionsControlsBase.cs:9 | 236 | XUi-контроллер `OptionsControlsBase` (в XUi XML: controller="OptionsControlsBase"); база XUiC_OptionsDialogBase |
| XUiC_OptionsControlsBase.XUiC_BindingEntry | class | XUiController | XUiC_OptionsControlsBase.cs:12 | 161 | XUi-контроллер `BindingEntry` (в XUi XML: controller="BindingEntry"); база XUiController |
| XUiC_OptionsControlsNewBinding | class | XUiController | XUiC_OptionsControlsNewBinding.cs:7 | 325 | XUi-контроллер `OptionsControlsNewBinding` (в XUi XML: controller="OptionsControlsNewBinding"); база XUiController |
| XUiC_OptionsDialogBase | class | XUiController, IXUiWindowConditionalClosing | XUiC_OptionsDialogBase.cs:4 | 379 | XUi-контроллер `OptionsDialogBase` (в XUi XML: controller="OptionsDialogBase"); база XUiController |
| XUiC_OptionsGeneral | class | XUiC_OptionsDialogBase | XUiC_OptionsGeneral.cs:6 | 395 | XUi-контроллер `OptionsGeneral` (в XUi XML: controller="OptionsGeneral"); база XUiC_OptionsDialogBase |
| XUiC_OptionsGeneral.LanguageInfo | struct | IComparable<LanguageInfo>, IEquatable<LanguageInfo> | XUiC_OptionsGeneral.cs:9 | 73 | методы: ToString, Equals, Equals, GetHashCode, CompareTo |
| XUiC_OptionsMenuNew | class | XUiController | XUiC_OptionsMenuNew.cs:4 | 76 | XUi-контроллер `OptionsMenuNew` (в XUi XML: controller="OptionsMenuNew"); база XUiController |
| XUiC_OptionsSelector | class | XUiController | XUiC_OptionsSelector.cs:4 | 186 | XUi-контроллер `OptionsSelector` (в XUi XML: controller="OptionsSelector"); база XUiController |
| XUiC_OptionsSelector.BoundsHandlingTypes | enum |  | XUiC_OptionsSelector.cs:7 | 5 | enum (2): Clamp, Wrap |
| XUiC_OptionsTwitch | class | XUiC_OptionsDialogBase | XUiC_OptionsTwitch.cs:10 | 1418 | XUi-контроллер `OptionsTwitch` (в XUi XML: controller="OptionsTwitch"); база XUiC_OptionsDialogBase |
| XUiC_OptionsTwitch.BitAddOptions | enum |  | XUiC_OptionsTwitch.cs:28 | 6 | enum (3): Standard, Double, Triple |
| XUiC_OptionsTwitch.PointsGenerationOptions | enum |  | XUiC_OptionsTwitch.cs:20 | 7 | enum (4): Disabled, Standard, Double, Triple |
| XUiC_OptionsTwitch.TwitchBloodMoonOptions | enum |  | XUiC_OptionsTwitch.cs:13 | 6 | enum (3): Disabled, Standard, CooldownOnly |
| XUiC_OptionsUsername | class | XUiC_OptionsDialogBase | XUiC_OptionsUsername.cs:3 | 54 | XUi-контроллер `OptionsUsername` (в XUi XML: controller="OptionsUsername"); база XUiC_OptionsDialogBase |
| XUiC_OptionsVideo | class | XUiC_OptionsVideoBase | XUiC_OptionsVideo.cs:7 | 657 | XUi-контроллер `OptionsVideo` (в XUi XML: controller="OptionsVideo"); база XUiC_OptionsVideoBase |
| XUiC_OptionsVideo.GraphicsMode | enum |  | XUiC_OptionsVideo.cs:232 | 11 | enum (8): Lowest, Low, Medium, High, Ultra, Custom… |
| XUiC_OptionsVideo.ResolutionInfo | struct | IComparable<ResolutionInfo>, IEquatable<ResolutionInfo> | XUiC_OptionsVideo.cs:10 | 212 | методы: DimensionsToAspectRatio, CompareTo, Equals, ToString |
| XUiC_OptionsVideo.ResolutionInfo.EAspectRatio | enum |  | XUiC_OptionsVideo.cs:12 | 17 | enum (14): Aspect_32_9, Aspect_32_10, Aspect_24_10, Aspect_21_9, Aspect_17_9, Aspect_16_9… |
| XUiC_OptionsVideo.UpscalerMode | enum |  | XUiC_OptionsVideo.cs:223 | 8 | enum (5): Off, Dynamic, Scale, FSR3, DLSS |
| XUiC_OptionsVideoBase | class | XUiC_OptionsDialogBase | XUiC_OptionsVideoBase.cs:4 | 38 | XUi-контроллер `OptionsVideoBase` (в XUi XML: controller="OptionsVideoBase"); база XUiC_OptionsDialogBase |
| XUiC_OptionsVideoSimplified | class | XUiC_OptionsVideoBase | XUiC_OptionsVideoSimplified.cs:4 | 132 | XUi-контроллер `OptionsVideoSimplified` (в XUi XML: controller="OptionsVideoSimplified"); база XUiC_OptionsVideoBase |
| XUiC_OptionsVideoSimplified.GraphicsMode | enum |  | XUiC_OptionsVideoSimplified.cs:13 | 6 | enum (3): ConsolePerformance, ConsoleQuality, ConsoleCustom |
| XUiC_OptionsVideoSimplified.UpscalerMode | enum |  | XUiC_OptionsVideoSimplified.cs:7 | 5 | enum (2): FSR3, Scale |
| XUiC_Paging | class | XUiController | XUiC_Paging.cs:6 | 235 | XUi-контроллер `Paging` (в XUi XML: controller="Paging"); база XUiController |
| XUiC_PartList | class | XUiC_ItemStackGrid | XUiC_PartList.cs:3 | 68 | XUi-контроллер `PartList` (в XUi XML: controller="PartList"); база XUiC_ItemStackGrid |
| XUiC_PartyEntry | class | XUiController | XUiC_PartyEntry.cs:6 | 568 | XUi-контроллер `PartyEntry` (в XUi XML: controller="PartyEntry"); база XUiController |
| XUiC_PartyEntryList | class | XUiController | XUiC_PartyEntryList.cs:4 | 107 | XUi-контроллер `PartyEntryList` (в XUi XML: controller="PartyEntryList"); база XUiController |
| XUiC_PartyWindow | class | XUiController | XUiC_PartyWindow.cs:4 | 102 | XUi-контроллер `PartyWindow` (в XUi XML: controller="PartyWindow"); база XUiController |
| XUiC_PerspectiveWarpSettings | class | XUiC_SignWarpSettings | XUiC_PerspectiveWarpSettings.cs:4 | 88 | XUi-контроллер `PerspectiveWarpSettings` (в XUi XML: controller="PerspectiveWarpSettings"); база XUiC_SignWarpSettings |
| XUiC_PlayerName | class | XUiController | XUiC_PlayerName.cs:5 | 143 | XUi-контроллер `PlayerName` (в XUi XML: controller="PlayerName"); база XUiController |
| XUiC_PlayerProfile | class | XUiC_PlayGameDialogBase | XUiC_PlayerProfile.cs:5 | 216 | XUi-контроллер `PlayerProfile` (в XUi XML: controller="PlayerProfile"); база XUiC_PlayGameDialogBase |
| XUiC_PlayerProfileCreate | class | XUiController | XUiC_PlayerProfileCreate.cs:4 | 103 | XUi-контроллер `PlayerProfileCreate` (в XUi XML: controller="PlayerProfileCreate"); база XUiController |
| XUiC_PlayersBlockedListEntry | class | XUiC_PlayersBlockedListEntryBase | XUiC_PlayersBlockedListEntry.cs:4 | 22 | XUi-контроллер `PlayersBlockedListEntry` (в XUi XML: controller="PlayersBlockedListEntry"); база XUiC_PlayersBlockedListEntryBase |
| XUiC_PlayersBlockedListEntryBase | class | XUiController | XUiC_PlayersBlockedListEntryBase.cs:4 | 77 | XUi-контроллер `PlayersBlockedListEntryBase` (в XUi XML: controller="PlayersBlockedListEntryBase"); база XUiController |
| XUiC_PlayersList | class | XUiController | XUiC_PlayersList.cs:7 | 459 | XUi-контроллер `PlayersList` (в XUi XML: controller="PlayersList"); база XUiController |
| XUiC_PlayersListEntry | class | XUiController | XUiC_PlayersListEntry.cs:7 | 622 | XUi-контроллер `PlayersListEntry` (в XUi XML: controller="PlayersListEntry"); база XUiController |
| XUiC_PlayersListEntry.EnumPartyStatus | enum |  | XUiC_PlayersListEntry.cs:17 | 15 | enum (12): LocalPlayer_InParty, LocalPlayer_InPartyAsLead, LocalPlayer_NoParty, LocalPlayer_Received, OtherPlayer_InParty, OtherPlayer_InPartyIsLead… |
| XUiC_PlayersListEntry.EnumTrackStatus | enum |  | XUiC_PlayersListEntry.cs:10 | 6 | enum (3): Hidden, NotTracked, Tracked |
| XUiC_PlayersRecentListEntry | class | XUiC_PlayersBlockedListEntryBase | XUiC_PlayersRecentListEntry.cs:5 | 93 | XUi-контроллер `PlayersRecentListEntry` (в XUi XML: controller="PlayersRecentListEntry"); база XUiC_PlayersBlockedListEntryBase |
| XUiC_PlayGameDialogBase | class | XUiController | XUiC_PlayGameDialogBase.cs:3 | 59 | XUi-контроллер `PlayGameDialogBase` (в XUi XML: controller="PlayGameDialogBase"); база XUiController |
| XUiC_PlayGameMenu | class | XUiController | XUiC_PlayGameMenu.cs:4 | 123 | XUi-контроллер `PlayGameMenu` (в XUi XML: controller="PlayGameMenu"); база XUiController |
| XUiC_PoiList | class | XUiC_List<XUiC_PoiList.PoiListEntry> | XUiC_PoiList.cs:6 | 174 | XUi-контроллер `PoiList` (в XUi XML: controller="PoiList"); база XUiC_List<XUiC_PoiList.PoiListEntry> |
| XUiC_PoiList.EntryController | class | XUiC_ListEntry | XUiC_PoiList.cs:50 | 31 | методы: bindingLocalizedName, bindingCoords |
| XUiC_PoiList.PoiListEntry | class | XUiListEntry<PoiListEntry> | XUiC_PoiList.cs:9 | 40 | методы: CompareTo, MatchesSearch |
| XUiC_PoiTeleportMenu | class | XUiController | XUiC_PoiTeleportMenu.cs:3 | 58 | XUi-контроллер `PoiTeleportMenu` (в XUi XML: controller="PoiTeleportMenu"); база XUiController |
| XUiC_PopupMenu | class | XUiController | XUiC_PopupMenu.cs:5 | 222 | XUi-контроллер `PopupMenu` (в XUi XML: controller="PopupMenu"); база XUiController |
| XUiC_PopupMenuItem | class | XUiController | XUiC_PopupMenuItem.cs:3 | 208 | XUi-контроллер `PopupMenuItem` (в XUi XML: controller="PopupMenuItem"); база XUiController |
| XUiC_PopupMenuItem.EEntryType | enum |  | XUiC_PopupMenuItem.cs:6 | 5 | enum (2): Button, Slider |
| XUiC_PopupMenuItem.Entry | class |  | XUiC_PopupMenuItem.cs:12 | 61 | методы: HandleItemClicked, HandleValueChanged |
| XUiC_PopupMenuItem.Entry.MenuItemClickedDelegate | delegate |  | XUiC_PopupMenuItem.cs:14 | 1 | delegate: public delegate void MenuItemClickedDelegate(Entry _entry) |
| XUiC_PopupMenuItem.Entry.MenuItemValueChangedDelegate | delegate |  | XUiC_PopupMenuItem.cs:16 | 1 | delegate: public delegate void MenuItemValueChangedDelegate(Entry _entry, double _newValue) |
| XUiC_PopupToolTip | class | XUiController | XUiC_PopupToolTip.cs:7 | 375 | XUi-контроллер `PopupToolTip` (в XUi XML: controller="PopupToolTip"); база XUiController |
| XUiC_PopupToolTip.Tooltip | class | IEquatable<Tooltip> | XUiC_PopupToolTip.cs:10 | 69 | методы: Equals, Equals, GetHashCode |
| XUiC_PowerCameraWindowGroup | class | XUiController | XUiC_PowerCameraWindowGroup.cs:4 | 124 | XUi-контроллер `PowerCameraWindowGroup` (в XUi XML: controller="PowerCameraWindowGroup"); база XUiController |
| XUiC_PoweredGenericWindowGroup | class | XUiController | XUiC_PoweredGenericWindowGroup.cs:3 | 77 | XUi-контроллер `PoweredGenericWindowGroup` (в XUi XML: controller="PoweredGenericWindowGroup"); база XUiController |
| XUiC_PoweredSpotlightWindowGroup | class | XUiC_PoweredGenericWindowGroup | XUiC_PoweredSpotlightWindowGroup.cs:3 | 74 | XUi-контроллер `PoweredSpotlightWindowGroup` (в XUi XML: controller="PoweredSpotlightWindowGroup"); база XUiC_PoweredGenericWindowGroup |
| XUiC_PowerRangedAmmoSlots | class | XUiC_ItemStackGrid | XUiC_PowerRangedAmmoSlots.cs:7 | 257 | XUi-контроллер `PowerRangedAmmoSlots` (в XUi XML: controller="PowerRangedAmmoSlots"); база XUiC_ItemStackGrid |
| XUiC_PowerRangedTrapOptions | class | XUiController | XUiC_PowerRangedTrapOptions.cs:3 | 204 | XUi-контроллер `PowerRangedTrapOptions` (в XUi XML: controller="PowerRangedTrapOptions"); база XUiController |
| XUiC_PowerRangedTrapWindowGroup | class | XUiController | XUiC_PowerRangedTrapWindowGroup.cs:5 | 159 | XUi-контроллер `PowerRangedTrapWindowGroup` (в XUi XML: controller="PowerRangedTrapWindowGroup"); база XUiController |
| XUiC_PowerSourceSlots | class | XUiC_ItemStackGrid | XUiC_PowerSourceSlots.cs:3 | 138 | XUi-контроллер `PowerSourceSlots` (в XUi XML: controller="PowerSourceSlots"); база XUiC_ItemStackGrid |
| XUiC_PowerSourceStats | class | XUiController | XUiC_PowerSourceStats.cs:7 | 400 | XUi-контроллер `PowerSourceStats` (в XUi XML: controller="PowerSourceStats"); база XUiController |
| XUiC_PowerSourceWindowGroup | class | XUiController | XUiC_PowerSourceWindowGroup.cs:5 | 151 | XUi-контроллер `PowerSourceWindowGroup` (в XUi XML: controller="PowerSourceWindowGroup"); база XUiController |
| XUiC_PowerTriggerOptions | class | XUiController | XUiC_PowerTriggerOptions.cs:7 | 379 | XUi-контроллер `PowerTriggerOptions` (в XUi XML: controller="PowerTriggerOptions"); база XUiController |
| XUiC_PowerTriggerWindowGroup | class | XUiController | XUiC_PowerTriggerWindowGroup.cs:5 | 131 | XUi-контроллер `PowerTriggerWindowGroup` (в XUi XML: controller="PowerTriggerWindowGroup"); база XUiController |
| XUiC_PrefabEditorHelp | class | XUiController | XUiC_PrefabEditorHelp.cs:3 | 18 | XUi-контроллер `PrefabEditorHelp` (в XUi XML: controller="PrefabEditorHelp"); база XUiController |
| XUiC_PrefabFeatureEditorList | class | XUiC_List<XUiC_PrefabFeatureEditorList.FeatureEntry> | XUiC_PrefabFeatureEditorList.cs:5 | 180 | XUi-контроллер `PrefabFeatureEditorList` (в XUi XML: controller="PrefabFeatureEditorList"); база XUiC_List<XUiC_PrefabFeatureEditorList.FeatureEntry> |
| XUiC_PrefabFeatureEditorList.EntryController | class | XUiC_ListEntry | XUiC_PrefabFeatureEditorList.cs:39 | 35 | методы: Init, bindingSelected |
| XUiC_PrefabFeatureEditorList.FeatureChangedDelegate | delegate |  | XUiC_PrefabFeatureEditorList.cs:8 | 1 | delegate: public delegate void FeatureChangedDelegate(XUiC_PrefabFeatureEditorList _list, string _fe |
| XUiC_PrefabFeatureEditorList.FeatureEntry | class | XUiListEntry<FeatureEntry> | XUiC_PrefabFeatureEditorList.cs:10 | 28 | методы: CompareTo, MatchesSearch |
| XUiC_PrefabFileList | class | XUiC_List<XUiC_PrefabFileList.PrefabFileEntry> | XUiC_PrefabFileList.cs:4 | 118 | XUi-контроллер `PrefabFileList` (в XUi XML: controller="PrefabFileList"); база XUiC_List<XUiC_PrefabFileList.PrefabFileEntry> |
| XUiC_PrefabFileList.EntryController | class | XUiC_ListEntry | XUiC_PrefabFileList.cs:31 | 32 | методы: bindingLocalizedName |
| XUiC_PrefabFileList.PrefabFileEntry | class | XUiListEntry<PrefabFileEntry> | XUiC_PrefabFileList.cs:7 | 23 | методы: CompareTo, MatchesSearch |
| XUiC_PrefabFolderList | class | XUiC_List<XUiC_PrefabFolderList.PrefabFolderEntry> | XUiC_PrefabFolderList.cs:5 | 121 | XUi-контроллер `PrefabFolderList` (в XUi XML: controller="PrefabFolderList"); база XUiC_List<XUiC_PrefabFolderList.PrefabFolderEntry> |
| XUiC_PrefabFolderList.EntryController | class | XUiC_ListEntry | XUiC_PrefabFolderList.cs:34 | 11 |  |
| XUiC_PrefabFolderList.PrefabFolderEntry | class | XUiListEntry<PrefabFolderEntry> | XUiC_PrefabFolderList.cs:8 | 25 | методы: CompareTo, MatchesSearch |
| XUiC_PrefabGroupList | class | XUiC_List<XUiC_PrefabGroupList.PrefabGroupEntry> | XUiC_PrefabGroupList.cs:5 | 107 | XUi-контроллер `PrefabGroupList` (в XUi XML: controller="PrefabGroupList"); база XUiC_List<XUiC_PrefabGroupList.PrefabGroupEntry> |
| XUiC_PrefabGroupList.EntryController | class | XUiC_ListEntry | XUiC_PrefabGroupList.cs:36 | 11 |  |
| XUiC_PrefabGroupList.PrefabGroupEntry | class | XUiListEntry<PrefabGroupEntry> | XUiC_PrefabGroupList.cs:8 | 27 | методы: CompareTo, MatchesSearch |
| XUiC_PrefabGroupsEditorList | class | XUiC_PrefabFeatureEditorList | XUiC_PrefabGroupsEditorList.cs:3 | 34 | XUi-контроллер `PrefabGroupsEditorList` (в XUi XML: controller="PrefabGroupsEditorList"); база XUiC_PrefabFeatureEditorList |
| XUiC_PrefabList | class | XUiController | XUiC_PrefabList.cs:5 | 421 | XUi-контроллер `PrefabList` (в XUi XML: controller="PrefabList"); база XUiController |
| XUiC_PrefabMarkerList | class | XUiC_List<XUiC_PrefabMarkerList.PrefabMarkerEntry> | XUiC_PrefabMarkerList.cs:6 | 128 | XUi-контроллер `PrefabMarkerList` (в XUi XML: controller="PrefabMarkerList"); база XUiC_List<XUiC_PrefabMarkerList.PrefabMarkerEntry> |
| XUiC_PrefabMarkerList.EntryController | class | XUiC_ListEntry | XUiC_PrefabMarkerList.cs:48 | 47 | методы: bindingGroupName, bindingMarkerType, bindingGroupColor, bindingMarkerSize |
| XUiC_PrefabMarkerList.PrefabMarkerEntry | class | XUiListEntry<PrefabMarkerEntry> | XUiC_PrefabMarkerList.cs:9 | 38 | методы: CompareTo, MatchesSearch |
| XUiC_PrefabPropertiesEditor | class | XUiController | XUiC_PrefabPropertiesEditor.cs:6 | 247 | XUi-контроллер `PrefabPropertiesEditor` (в XUi XML: controller="PrefabPropertiesEditor"); база XUiController |
| XUiC_PrefabPropertiesEditor.EPropertiesFrom | enum |  | XUiC_PrefabPropertiesEditor.cs:9 | 5 | enum (2): LoadedPrefab, FileBrowserSelection |
| XUiC_PrefabQuestTags | class | XUiC_PrefabFeatureEditorList | XUiC_PrefabQuestTags.cs:3 | 28 | XUi-контроллер `PrefabQuestTags` (в XUi XML: controller="PrefabQuestTags"); база XUiC_PrefabFeatureEditorList |
| XUiC_PrefabTagList | class | XUiC_PrefabFeatureEditorList | XUiC_PrefabTagList.cs:3 | 36 | XUi-контроллер `PrefabTagList` (в XUi XML: controller="PrefabTagList"); база XUiC_PrefabFeatureEditorList |
| XUiC_PrefabThemeTagList | class | XUiC_PrefabFeatureEditorList | XUiC_PrefabThemeTagList.cs:3 | 36 | XUi-контроллер `PrefabThemeTagList` (в XUi XML: controller="PrefabThemeTagList"); база XUiC_PrefabFeatureEditorList |
| XUiC_PrefabTriggerEditorList | class | XUiC_List<XUiC_PrefabTriggerEditorList.PrefabTriggerEntry> | XUiC_PrefabTriggerEditorList.cs:5 | 85 | XUi-контроллер `PrefabTriggerEditorList` (в XUi XML: controller="PrefabTriggerEditorList"); база XUiC_List<XUiC_PrefabTriggerEditorList.PrefabTriggerEntry> |
| XUiC_PrefabTriggerEditorList.EntryController | class | XUiC_ListEntry | XUiC_PrefabTriggerEditorList.cs:46 | 18 | методы: bindingSelected |
| XUiC_PrefabTriggerEditorList.PrefabTriggerEntry | class | XUiListEntry<PrefabTriggerEntry> | XUiC_PrefabTriggerEditorList.cs:8 | 37 | методы: CompareTo, isSelected, MatchesSearch |
| XUiC_PrefabZonesEditorList | class | XUiC_PrefabFeatureEditorList | XUiC_PrefabZonesEditorList.cs:3 | 34 | XUi-контроллер `PrefabZonesEditorList` (в XUi XML: controller="PrefabZonesEditorList"); база XUiC_PrefabFeatureEditorList |
| XUiC_ProfilesList | class | XUiC_List<XUiC_ProfilesList.ListEntry> | XUiC_ProfilesList.cs:5 | 94 | XUi-контроллер `ProfilesList` (в XUi XML: controller="ProfilesList"); база XUiC_List<XUiC_ProfilesList.ListEntry> |
| XUiC_ProfilesList.EntryController | class | XUiC_ListEntry | XUiC_ProfilesList.cs:43 | 11 |  |
| XUiC_ProfilesList.ListEntry | class | XUiListEntry<ListEntry> | XUiC_ProfilesList.cs:8 | 34 | методы: CompareTo, MatchesSearch |
| XUiC_ProgressWindow | class | XUiController | XUiC_ProgressWindow.cs:4 | 121 | XUi-контроллер `ProgressWindow` (в XUi XML: controller="ProgressWindow"); база XUiController |
| XUiC_QuestDescriptionWindow | class | XUiController | XUiC_QuestDescriptionWindow.cs:3 | 94 | XUi-контроллер `QuestDescriptionWindow` (в XUi XML: controller="QuestDescriptionWindow"); база XUiController |
| XUiC_QuestEntry | class | XUiController | XUiC_QuestEntry.cs:4 | 333 | XUi-контроллер `QuestEntry` (в XUi XML: controller="QuestEntry"); база XUiController |
| XUiC_QuestList | class | XUiController | XUiC_QuestList.cs:4 | 249 | XUi-контроллер `QuestList` (в XUi XML: controller="QuestList"); база XUiController |
| XUiC_QuestListWindow | class | XUiController | XUiC_QuestListWindow.cs:6 | 217 | XUi-контроллер `QuestListWindow` (в XUi XML: controller="QuestListWindow"); база XUiController |
| XUiC_QuestListWindow.SearchTypes | enum |  | XUiC_QuestListWindow.cs:9 | 7 | enum (3): All, Active, Completed |
| XUiC_QuestObjectiveEntry | class | XUiController | XUiC_QuestObjectiveEntry.cs:4 | 265 | XUi-контроллер `QuestObjectiveEntry` (в XUi XML: controller="QuestObjectiveEntry"); база XUiController |
| XUiC_QuestObjectiveList | class | XUiController | XUiC_QuestObjectiveList.cs:4 | 121 | XUi-контроллер `QuestObjectiveList` (в XUi XML: controller="QuestObjectiveList"); база XUiController |
| XUiC_QuestObjectivesWindow | class | XUiController | XUiC_QuestObjectivesWindow.cs:3 | 164 | XUi-контроллер `QuestObjectivesWindow` (в XUi XML: controller="QuestObjectivesWindow"); база XUiController |
| XUiC_QuestOfferWindow | class | XUiController | XUiC_QuestOfferWindow.cs:6 | 299 | XUi-контроллер `QuestOfferWindow` (в XUi XML: controller="QuestOfferWindow"); база XUiController |
| XUiC_QuestOfferWindow.OfferTypes | enum |  | XUiC_QuestOfferWindow.cs:9 | 5 | enum (2): Item, Dialog |
| XUiC_QuestRewardEntry | class | XUiController | XUiC_QuestRewardEntry.cs:3 | 171 | XUi-контроллер `QuestRewardEntry` (в XUi XML: controller="QuestRewardEntry"); база XUiController |
| XUiC_QuestRewardList | class | XUiController | XUiC_QuestRewardList.cs:4 | 97 | XUi-контроллер `QuestRewardList` (в XUi XML: controller="QuestRewardList"); база XUiController |
| XUiC_QuestRewardsWindow | class | XUiController | XUiC_QuestRewardsWindow.cs:3 | 162 | XUi-контроллер `QuestRewardsWindow` (в XUi XML: controller="QuestRewardsWindow"); база XUiController |
| XUiC_QuestSharedEntry | class | XUiController | XUiC_QuestSharedEntry.cs:4 | 232 | XUi-контроллер `QuestSharedEntry` (в XUi XML: controller="QuestSharedEntry"); база XUiController |
| XUiC_QuestSharedList | class | XUiController | XUiC_QuestSharedList.cs:4 | 207 | XUi-контроллер `QuestSharedList` (в XUi XML: controller="QuestSharedList"); база XUiController |
| XUiC_QuestSharedListWindow | class | XUiController | XUiC_QuestSharedListWindow.cs:6 | 167 | XUi-контроллер `QuestSharedListWindow` (в XUi XML: controller="QuestSharedListWindow"); база XUiController |
| XUiC_QuestSharedListWindow.SearchTypes | enum |  | XUiC_QuestSharedListWindow.cs:9 | 7 | enum (3): All, Active, Completed |
| XUiC_QuestTrackerObjectiveEntry | class | XUiController | XUiC_QuestTrackerObjectiveEntry.cs:4 | 255 | XUi-контроллер `QuestTrackerObjectiveEntry` (в XUi XML: controller="QuestTrackerObjectiveEntry"); база XUiController |
| XUiC_QuestTrackerObjectiveList | class | XUiController | XUiC_QuestTrackerObjectiveList.cs:6 | 205 | XUi-контроллер `QuestTrackerObjectiveList` (в XUi XML: controller="QuestTrackerObjectiveList"); база XUiController |
| XUiC_QuestTrackerWindow | class | XUiController | XUiC_QuestTrackerWindow.cs:5 | 296 | XUi-контроллер `QuestTrackerWindow` (в XUi XML: controller="QuestTrackerWindow"); база XUiController |
| XUiC_QuestTurnInDetailsWindow | class | XUiController | XUiC_QuestTurnInDetailsWindow.cs:3 | 109 | XUi-контроллер `QuestTurnInDetailsWindow` (в XUi XML: controller="QuestTurnInDetailsWindow"); база XUiController |
| XUiC_QuestTurnInEntry | class | XUiC_SelectableEntry | XUiC_QuestTurnInEntry.cs:4 | 386 | XUi-контроллер `QuestTurnInEntry` (в XUi XML: controller="QuestTurnInEntry"); база XUiC_SelectableEntry |
| XUiC_QuestTurnInRewardsWindow | class | XUiController | XUiC_QuestTurnInRewardsWindow.cs:11 | 443 | XUi-контроллер `QuestTurnInRewardsWindow` (в XUi XML: controller="QuestTurnInRewardsWindow"); база XUiController |
| XUiC_QuestTurnInWindowGroup | class | XUiController | XUiC_QuestTurnInWindowGroup.cs:5 | 98 | XUi-контроллер `QuestTurnInWindowGroup` (в XUi XML: controller="QuestTurnInWindowGroup"); база XUiController |
| XUiC_QuestWindowGroup | class | XUiController | XUiC_QuestWindowGroup.cs:5 | 112 | XUi-контроллер `QuestWindowGroup` (в XUi XML: controller="QuestWindowGroup"); база XUiController |
| XUiC_Radial | class | XUiController | XUiC_Radial.cs:8 | 1151 | XUi-контроллер `Radial` (в XUi XML: controller="Radial"); база XUiController |
| XUiC_Radial.CommandHandlerDelegate | delegate |  | XUiC_Radial.cs:11 | 1 | delegate: public delegate void CommandHandlerDelegate(XUiC_Radial _xuiRadial, int _commandIndex, Rad |
| XUiC_Radial.eDefaultQuickAction | enum |  | XUiC_Radial.cs:70 | 5 | enum (2): CameraChange, ToggleAttachment |
| XUiC_Radial.RadialContextAbs | class |  | XUiC_Radial.cs:15 | 3 |  |
| XUiC_Radial.RadialContextBlock | class | RadialContextAbs | XUiC_Radial.cs:29 | 21 |  |
| XUiC_Radial.RadialContextEntity | class | RadialContextAbs | XUiC_Radial.cs:51 | 18 |  |
| XUiC_Radial.RadialContextHoldingSlotIndex | class | RadialContextAbs | XUiC_Radial.cs:19 | 9 |  |
| XUiC_Radial.RadialStillValidDelegate | delegate |  | XUiC_Radial.cs:13 | 1 | delegate: public delegate bool RadialStillValidDelegate(XUiC_Radial _xuiRadial, RadialContextAbs _co |
| XUiC_RadialEntry | class | XUiController | XUiC_RadialEntry.cs:4 | 89 | XUi-контроллер `RadialEntry` (в XUi XML: controller="RadialEntry"); база XUiController |
| XUiC_RecipeCraftCount | class | XUiC_Counter | XUiC_RecipeCraftCount.cs:4 | 186 | XUi-контроллер `RecipeCraftCount` (в XUi XML: controller="RecipeCraftCount"); база XUiC_Counter |
| XUiC_RecipeEntry | class | XUiC_SelectableEntry | XUiC_RecipeEntry.cs:4 | 344 | XUi-контроллер `RecipeEntry` (в XUi XML: controller="RecipeEntry"); база XUiC_SelectableEntry |
| XUiC_RecipeList | class | XUiController | XUiC_RecipeList.cs:7 | 758 | XUi-контроллер `RecipeList` (в XUi XML: controller="RecipeList"); база XUiController |
| XUiC_RecipeList.RecipeInfo | struct |  | XUiC_RecipeList.cs:10 | 11 |  |
| XUiC_RecipeStack | class | XUiController | XUiC_RecipeStack.cs:7 | 1002 | XUi-контроллер `RecipeStack` (в XUi XML: controller="RecipeStack"); база XUiController |
| XUiC_RecipeTrackerIngredientEntry | class | XUiController | XUiC_RecipeTrackerIngredientEntry.cs:4 | 115 | XUi-контроллер `RecipeTrackerIngredientEntry` (в XUi XML: controller="RecipeTrackerIngredientEntry"); база XUiController |
| XUiC_RecipeTrackerIngredientsList | class | XUiController | XUiC_RecipeTrackerIngredientsList.cs:5 | 237 | XUi-контроллер `RecipeTrackerIngredientsList` (в XUi XML: controller="RecipeTrackerIngredientsList"); база XUiController |
| XUiC_RecipeTrackerWindow | class | XUiController | XUiC_RecipeTrackerWindow.cs:3 | 133 | XUi-контроллер `RecipeTrackerWindow` (в XUi XML: controller="RecipeTrackerWindow"); база XUiController |
| XUiC_ReportPlayer | class | XUiController | XUiC_ReportPlayer.cs:6 | 236 | XUi-контроллер `ReportPlayer` (в XUi XML: controller="ReportPlayer"); база XUiController |
| XUiC_RequiredItemStack | class | XUiC_ItemStack | XUiC_RequiredItemStack.cs:6 | 240 | XUi-контроллер `RequiredItemStack` (в XUi XML: controller="RequiredItemStack"); база XUiC_ItemStack |
| XUiC_RequiredItemStack.RequiredTypes | enum |  | XUiC_RequiredItemStack.cs:9 | 7 | enum (4): ItemClass, IsPart, HasQuality, HasQualityNoParts |
| XUiC_RWGLSystem | class | XUiController | XUiC_RWGLSystem.cs:3 | 4 | XUi-контроллер `RWGLSystem` (в XUi XML: controller="RWGLSystem"); база XUiController |
| XUiC_SandBoxOptionEntry | class | XUiController | XUiC_SandBoxOptionEntry.cs:6 | 496 | XUi-контроллер `SandBoxOptionEntry` (в XUi XML: controller="SandBoxOptionEntry"); база XUiController |
| XUiC_SandBoxOptionEntry.EOptionValueType | enum |  | XUiC_SandBoxOptionEntry.cs:9 | 9 | enum (6): Null, Custom, Any, Int, Float, String |
| XUiC_SandBoxOptionEntry.SandboxOptionValue | struct | IEquatable<SandboxOptionValue> | XUiC_SandBoxOptionEntry.cs:19 | 85 | методы: ToString, Equals, Equals, GetHashCode |
| XUiC_SandboxOptions | class | XUiController | XUiC_SandboxOptions.cs:7 | 532 | XUi-контроллер `SandboxOptions` (в XUi XML: controller="SandboxOptions"); база XUiController |
| XUiC_SandboxOptions.TabChangeHelper | class |  | XUiC_SandboxOptions.cs:10 | 51 | методы: UpdateTab |
| XUiC_SandboxPresetSelector | class | XUiController | XUiC_SandboxPresetSelector.cs:4 | 174 | XUi-контроллер `SandboxPresetSelector` (в XUi XML: controller="SandboxPresetSelector"); база XUiController |
| XUiC_SandboxSettingsDisplay | class | XUiController | XUiC_SandboxSettingsDisplay.cs:7 | 280 | XUi-контроллер `SandboxSettingsDisplay` (в XUi XML: controller="SandboxSettingsDisplay"); база XUiController |
| XUiC_SandboxSettingsSaveAsPreset | class | XUiController | XUiC_SandboxSettingsSaveAsPreset.cs:5 | 187 | XUi-контроллер `SandboxSettingsSaveAsPreset` (в XUi XML: controller="SandboxSettingsSaveAsPreset"); база XUiController |
| XUiC_SaveDirtyPrefab | class | XUiController | XUiC_SaveDirtyPrefab.cs:6 | 188 | XUi-контроллер `SaveDirtyPrefab` (в XUi XML: controller="SaveDirtyPrefab"); база XUiController |
| XUiC_SaveDirtyPrefab.EMode | enum |  | XUiC_SaveDirtyPrefab.cs:9 | 5 | enum (2): AskSaveIfDirty, ForceSave |
| XUiC_SaveDirtyPrefab.ESelectedAction | enum |  | XUiC_SaveDirtyPrefab.cs:15 | 6 | enum (3): Save, Cancel, DontSave |
| XUiC_SavegamesList | class | XUiC_List<XUiC_SavegamesList.ListEntry> | XUiC_SavegamesList.cs:5 | 359 | XUi-контроллер `SavegamesList` (в XUi XML: controller="SavegamesList"); база XUiC_List<XUiC_SavegamesList.ListEntry> |
| XUiC_SavegamesList.EntryController | class | XUiC_ListEntry | XUiC_SavegamesList.cs:120 | 188 | методы: Init, bindingSaveName, bindingWorldName, bindingWorldTooltip, bindingVersion |
| XUiC_SavegamesList.ListEntry | class | XUiListEntry<ListEntry> | XUiC_SavegamesList.cs:8 | 111 | методы: GetSaveDir, CompareTo, MatchesSearch |
| XUiC_SavegamesList.ListEntry.ESaveCompatibility | enum |  | XUiC_SavegamesList.cs:11 | 8 | enum (5): SameVersion, NewerMinor, Compatible, FutureVersion, OldVersion |
| XUiC_SaveIndicator | class | XUiController | XUiC_SaveIndicator.cs:5 | 75 | XUi-контроллер `SaveIndicator` (в XUi XML: controller="SaveIndicator"); база XUiController |
| XUiC_SaveManagementPrompt | class | XUiController | XUiC_SaveManagementPrompt.cs:6 | 528 | XUi-контроллер `SaveManagementPrompt` (в XUi XML: controller="SaveManagementPrompt"); база XUiController |
| XUiC_SaveManagementPrompt.SaveManagementActionApply | delegate |  | XUiC_SaveManagementPrompt.cs:19 | 1 | delegate: public delegate void SaveManagementActionApply() |
| XUiC_SaveManagementPrompt.SaveManagementActionCopy | delegate |  | XUiC_SaveManagementPrompt.cs:15 | 1 | delegate: public delegate void SaveManagementActionCopy(UserDataManagement.Result _result, string _t |
| XUiC_SaveManagementPrompt.SaveManagementActionMove | delegate |  | XUiC_SaveManagementPrompt.cs:17 | 1 | delegate: public delegate void SaveManagementActionMove(UserDataManagement.Result _result, string _t |
| XUiC_SaveManagementPrompt.SaveManagementMode | enum |  | XUiC_SaveManagementPrompt.cs:9 | 5 | enum (2): Copy, Manage |
| XUiC_SaveSpaceNeeded | class | XUiController | XUiC_SaveSpaceNeeded.cs:6 | 394 | XUi-контроллер `SaveSpaceNeeded` (в XUi XML: controller="SaveSpaceNeeded"); база XUiController |
| XUiC_SaveSpaceNeeded.ConfirmationResult | enum |  | XUiC_SaveSpaceNeeded.cs:9 | 7 | enum (4): Pending, Cancelled, Discarded, Confirmed |
| XUiC_SDCSPreviewWindow | class | XUiController | XUiC_SDCSPreviewWindow.cs:7 | 435 | XUi-контроллер `SDCSPreviewWindow` (в XUi XML: controller="SDCSPreviewWindow"); база XUiController |
| XUiC_SDCSPreviewWindow.eGamepadRotationMode | enum |  | XUiC_SDCSPreviewWindow.cs:11 | 7 | enum (3): Bumper, Trigger, RightStick |
| XUiC_SDCSPreviewWindow.ZoomStates | enum |  | XUiC_SDCSPreviewWindow.cs:19 | 8 | enum (4): Eyes, Head, Chest, FullBody |
| XUiC_SelectableEntry | class | XUiController | XUiC_SelectableEntry.cs:1 | 41 | XUi-контроллер `SelectableEntry` (в XUi XML: controller="SelectableEntry"); база XUiController |
| XUiC_ServerBrowser | class | XUiC_PlayGameDialogBase | XUiC_ServerBrowser.cs:8 | 492 | XUi-контроллер `ServerBrowser` (в XUi XML: controller="ServerBrowser"); база XUiC_PlayGameDialogBase |
| XUiC_ServerBrowserDirectConnect | class | XUiController | XUiC_ServerBrowserDirectConnect.cs:8 | 248 | XUi-контроллер `ServerBrowserDirectConnect` (в XUi XML: controller="ServerBrowserDirectConnect"); база XUiController |
| XUiC_ServerBrowserGameOptionInputAdvanced | class | XUiController | XUiC_ServerBrowserGameOptionInputAdvanced.cs:7 | 131 | XUi-контроллер `ServerBrowserGameOptionInputAdvanced` (в XUi XML: controller="ServerBrowserGameOptionInputAdvanced"); база XUiController |
| XUiC_ServerBrowserGameOptionInputRange | class | XUiController | XUiC_ServerBrowserGameOptionInputRange.cs:5 | 65 | XUi-контроллер `ServerBrowserGameOptionInputRange` (в XUi XML: controller="ServerBrowserGameOptionInputRange"); база XUiController |
| XUiC_ServerBrowserGameOptionInputSimple | class | XUiController | XUiC_ServerBrowserGameOptionInputSimple.cs:5 | 106 | XUi-контроллер `ServerBrowserGameOptionInputSimple` (в XUi XML: controller="ServerBrowserGameOptionInputSimple"); база XUiController |
| XUiC_ServerBrowserGameOptionInputSimple.EComparisonType | enum |  | XUiC_ServerBrowserGameOptionInputSimple.cs:8 | 9 | enum (5): Smaller, SmallerEquals, Equals, LargerEquals, Larger |
| XUiC_ServerBrowserGamePrefInfo | class | XUiController | XUiC_ServerBrowserGamePrefInfo.cs:5 | 252 | XUi-контроллер `ServerBrowserGamePrefInfo` (в XUi XML: controller="ServerBrowserGamePrefInfo"); база XUiController |
| XUiC_ServerBrowserGamePrefInfo.GameOptionValue | struct |  | XUiC_ServerBrowserGamePrefInfo.cs:8 | 12 | методы: ToString |
| XUiC_ServerBrowserGamePrefSelector | class | XUiController | XUiC_ServerBrowserGamePrefSelector.cs:5 | 290 | XUi-контроллер `ServerBrowserGamePrefSelector` (в XUi XML: controller="ServerBrowserGamePrefSelector"); база XUiController |
| XUiC_ServerBrowserGamePrefSelector.GameOptionValue | struct |  | XUiC_ServerBrowserGamePrefSelector.cs:8 | 12 | методы: ToString |
| XUiC_ServerBrowserGamePrefSelectorCombo | class | XUiController, IServerBrowserFilterControl | XUiC_ServerBrowserGamePrefSelectorCombo.cs:6 | 826 | XUi-контроллер `ServerBrowserGamePrefSelectorCombo` (в XUi XML: controller="ServerBrowserGamePrefSelectorCombo"); база XUiController |
| XUiC_ServerBrowserGamePrefSelectorCombo.EOptionValueType | enum |  | XUiC_ServerBrowserGamePrefSelectorCombo.cs:9 | 8 | enum (5): Null, Custom, Any, Int, String |
| XUiC_ServerBrowserGamePrefSelectorCombo.GameOptionValue | struct | IEquatable<GameOptionValue> | XUiC_ServerBrowserGamePrefSelectorCombo.cs:18 | 74 | методы: ToString, Equals, Equals, GetHashCode |
| XUiC_ServerBrowserGamePrefSelectorComboSandboxOption | class | XUiC_ServerBrowserGamePrefSelectorCombo | XUiC_ServerBrowserGamePrefSelectorComboSandboxOption.cs:5 | 90 | XUi-контроллер `ServerBrowserGamePrefSelectorComboSandboxOption` (в XUi XML: controller="ServerBrowserGamePrefSelectorComboSandboxOption"); база XUiC_ServerBrowserGamePre |
| XUiC_ServerBrowserGamePrefString | class | XUiController, IServerBrowserFilterControl | XUiC_ServerBrowserGamePrefString.cs:5 | 62 | XUi-контроллер `ServerBrowserGamePrefString` (в XUi XML: controller="ServerBrowserGamePrefString"); база XUiController |
| XUiC_ServerFilters | class | XUiController | XUiC_ServerFilters.cs:6 | 351 | XUi-контроллер `ServerFilters` (в XUi XML: controller="ServerFilters"); база XUiController |
| XUiC_ServerInfo | class | XUiController | XUiC_ServerInfo.cs:5 | 234 | XUi-контроллер `ServerInfo` (в XUi XML: controller="ServerInfo"); база XUiController |
| XUiC_ServerInfo.DisplayMode | enum |  | XUiC_ServerInfo.cs:8 | 6 | enum (2): Dedicated, Peer |
| XUiC_ServerJoinRulesDialog | class | XUiController | XUiC_ServerJoinRulesDialog.cs:3 | 54 | XUi-контроллер `ServerJoinRulesDialog` (в XUi XML: controller="ServerJoinRulesDialog"); база XUiController |
| XUiC_ServerPasswordWindow | class | XUiController | XUiC_ServerPasswordWindow.cs:4 | 105 | XUi-контроллер `ServerPasswordWindow` (в XUi XML: controller="ServerPasswordWindow"); база XUiController |
| XUiC_ServersList | class | XUiC_List<XUiC_ServersList.ListEntry> | XUiC_ServersList.cs:8 | 698 | XUi-контроллер `ServersList` (в XUi XML: controller="ServersList"); база XUiC_List<XUiC_ServersList.ListEntry> |
| XUiC_ServersList.EntryController | class | XUiC_ListEntry | XUiC_ServersList.cs:36 | 198 | методы: Init, Update |
| XUiC_ServersList.EnumColumns | enum |  | XUiC_ServersList.cs:263 | 10 | enum (6): ServerName, World, Difficulty, Players, Ping, Count |
| XUiC_ServersList.EnumServerLists | enum |  | XUiC_ServersList.cs:249 | 13 | enum (9): None, Dedicated, Peer, Friends, History, LAN… |
| XUiC_ServersList.ListEntry | class | XUiListEntry<ListEntry> | XUiC_ServersList.cs:11 | 24 | методы: CompareTo, MatchesSearch |
| XUiC_ServersList.UiServerFilter | class | IServerListInterface.ServerFilter | XUiC_ServersList.cs:235 | 13 |  |
| XUiC_ServiceInfoWindow | class | XUiC_InfoWindow | XUiC_ServiceInfoWindow.cs:4 | 160 | XUi-контроллер `ServiceInfoWindow` (в XUi XML: controller="ServiceInfoWindow"); база XUiC_InfoWindow |
| XUiC_ShapeInfoWindow | class | XUiController | XUiC_ShapeInfoWindow.cs:4 | 131 | XUi-контроллер `ShapeInfoWindow` (в XUi XML: controller="ShapeInfoWindow"); база XUiController |
| XUiC_ShapeMaterialInfoWindow | class | XUiController | XUiC_ShapeMaterialInfoWindow.cs:3 | 131 | XUi-контроллер `ShapeMaterialInfoWindow` (в XUi XML: controller="ShapeMaterialInfoWindow"); база XUiController |
| XUiC_ShapeStack | class | XUiC_SelectableEntry | XUiC_ShapeStack.cs:6 | 328 | XUi-контроллер `ShapeStack` (в XUi XML: controller="ShapeStack"); база XUiC_SelectableEntry |
| XUiC_ShapeStackGrid | class | XUiController | XUiC_ShapeStackGrid.cs:4 | 149 | XUi-контроллер `ShapeStackGrid` (в XUi XML: controller="ShapeStackGrid"); база XUiController |
| XUiC_ShapeStackGrid.ShapeData | class |  | XUiC_ShapeStackGrid.cs:7 | 6 |  |
| XUiC_ShapesWindow | class | XUiController | XUiC_ShapesWindow.cs:7 | 331 | XUi-контроллер `ShapesWindow` (в XUi XML: controller="ShapesWindow"); база XUiController |
| XUiC_SignColorSettings | class | XUiC_SignLayerSettings | XUiC_SignColorSettings.cs:5 | 51 | XUi-контроллер `SignColorSettings` (в XUi XML: controller="SignColorSettings"); база XUiC_SignLayerSettings |
| XUiC_SignDebugPanel | class | XUiController | XUiC_SignDebugPanel.cs:3 | 94 | XUi-контроллер `SignDebugPanel` (в XUi XML: controller="SignDebugPanel"); база XUiController |
| XUiC_SignEditorControl | class | XUiController | XUiC_SignEditorControl.cs:3 | 83 | XUi-контроллер `SignEditorControl` (в XUi XML: controller="SignEditorControl"); база XUiController |
| XUiC_SignEditorWindow | class | XUiController | XUiC_SignEditorWindow.cs:8 | 2259 | XUi-контроллер `SignEditorWindow` (в XUi XML: controller="SignEditorWindow"); база XUiController |
| XUiC_SignEditorWindow.AffectMode | enum |  | XUiC_SignEditorWindow.cs:11 | 6 | enum (3): None, Children, Pivot |
| XUiC_SignEditorWindow.DragInfo | struct |  | XUiC_SignEditorWindow.cs:301 | 9 |  |
| XUiC_SignEditorWindow.HistoryStateManager | class |  | XUiC_SignEditorWindow.cs:18 | 282 | методы: Init, Reset, ProcessPendingChange, TryUndo, TryRedo |
| XUiC_SignEditorWindow.HistoryStateManager.HistoryState | class |  | XUiC_SignEditorWindow.cs:21 | 84 | методы: InitPending, Refresh, SetSnapshotData, SetSnapshotData, Clear |
| XUiC_SignGalleryWindow | class | XUiController | XUiC_SignGalleryWindow.cs:6 | 602 | XUi-контроллер `SignGalleryWindow` (в XUi XML: controller="SignGalleryWindow"); база XUiController |
| XUiC_SignGridEntry | class | XUiC_SelectableEntry | XUiC_SignGridEntry.cs:6 | 164 | XUi-контроллер `SignGridEntry` (в XUi XML: controller="SignGridEntry"); база XUiC_SelectableEntry |
| XUiC_SignGroupSettings | class | XUiC_SignLayerSettings | XUiC_SignGroupSettings.cs:6 | 205 | XUi-контроллер `SignGroupSettings` (в XUi XML: controller="SignGroupSettings"); база XUiC_SignLayerSettings |
| XUiC_SignInfoWindow | class | XUiController | XUiC_SignInfoWindow.cs:6 | 326 | XUi-контроллер `SignInfoWindow` (в XUi XML: controller="SignInfoWindow"); база XUiController |
| XUiC_SignInstanceWindow | class | XUiController, ISignRenderingDataUpdateListener | XUiC_SignInstanceWindow.cs:6 | 383 | XUi-контроллер `SignInstanceWindow` (в XUi XML: controller="SignInstanceWindow"); база XUiController |
| XUiC_SignLayer | class | XUiC_SignGridEntry | XUiC_SignLayer.cs:5 | 290 | XUi-контроллер `SignLayer` (в XUi XML: controller="SignLayer"); база XUiC_SignGridEntry |
| XUiC_SignLayerDragAndDropIcon | class | XUiController | XUiC_SignLayerDragAndDropIcon.cs:5 | 71 | XUi-контроллер `SignLayerDragAndDropIcon` (в XUi XML: controller="SignLayerDragAndDropIcon"); база XUiController |
| XUiC_SignLayerGrid | class | XUiController | XUiC_SignLayerGrid.cs:8 | 550 | XUi-контроллер `SignLayerGrid` (в XUi XML: controller="SignLayerGrid"); база XUiController |
| XUiC_SignLayerGrid.MultiSelectionDeselectCallback | delegate |  | XUiC_SignLayerGrid.cs:11 | 1 | delegate: public delegate void MultiSelectionDeselectCallback(bool wasPrimary) |
| XUiC_SignLayerSettings | class | XUiController | XUiC_SignLayerSettings.cs:4 | 23 | XUi-контроллер `SignLayerSettings` (в XUi XML: controller="SignLayerSettings"); база XUiController |
| XUiC_SignLayerType | class | XUiC_SignGridEntry | XUiC_SignLayerType.cs:3 | 27 | XUi-контроллер `SignLayerType` (в XUi XML: controller="SignLayerType"); база XUiC_SignGridEntry |
| XUiC_SignNewLayerPanel | class | XUiController | XUiC_SignNewLayerPanel.cs:4 | 49 | XUi-контроллер `SignNewLayerPanel` (в XUi XML: controller="SignNewLayerPanel"); база XUiController |
| XUiC_SignNoiseSettings | class | XUiC_SignLayerSettings | XUiC_SignNoiseSettings.cs:4 | 108 | XUi-контроллер `SignNoiseSettings` (в XUi XML: controller="SignNoiseSettings"); база XUiC_SignLayerSettings |
| XUiC_SignPolygonSettings | class | XUiC_SignLayerSettings | XUiC_SignPolygonSettings.cs:4 | 166 | XUi-контроллер `SignPolygonSettings` (в XUi XML: controller="SignPolygonSettings"); база XUiC_SignLayerSettings |
| XUiC_SignSharingPrompt | class | XUiController | XUiC_SignSharingPrompt.cs:4 | 119 | XUi-контроллер `SignSharingPrompt` (в XUi XML: controller="SignSharingPrompt"); база XUiController |
| XUiC_SignSharingPrompt.Result | enum |  | XUiC_SignSharingPrompt.cs:7 | 5 | enum (2): Cancelled, Saved |
| XUiC_SignStack | class | XUiC_SelectableEntry | XUiC_SignStack.cs:7 | 314 | XUi-контроллер `SignStack` (в XUi XML: controller="SignStack"); база XUiC_SelectableEntry |
| XUiC_SignStackGrid | class | XUiController | XUiC_SignStackGrid.cs:4 | 110 | XUi-контроллер `SignStackGrid` (в XUi XML: controller="SignStackGrid"); база XUiController |
| XUiC_SignTextSettings | class | XUiC_SignLayerSettings | XUiC_SignTextSettings.cs:3 | 142 | XUi-контроллер `SignTextSettings` (в XUi XML: controller="SignTextSettings"); база XUiC_SignLayerSettings |
| XUiC_SignTransformSettings | class | XUiC_SignLayerSettings | XUiC_SignTransformSettings.cs:3 | 100 | XUi-контроллер `SignTransformSettings` (в XUi XML: controller="SignTransformSettings"); база XUiC_SignLayerSettings |
| XUiC_SignWarpSettings | class | XUiC_SignLayerSettings | XUiC_SignWarpSettings.cs:4 | 61 | XUi-контроллер `SignWarpSettings` (в XUi XML: controller="SignWarpSettings"); база XUiC_SignLayerSettings |
| XUiC_SignWindow | class | XUiController | XUiC_SignWindow.cs:3 | 134 | XUi-контроллер `SignWindow` (в XUi XML: controller="SignWindow"); база XUiController |
| XUiC_SimpleButton | class | XUiController | XUiC_SimpleButton.cs:4 | 154 | XUi-контроллер `SimpleButton` (в XUi XML: controller="SimpleButton"); база XUiController |
| XUiC_SizeBar | class | XUiController | XUiC_SizeBar.cs:5 | 232 | XUi-контроллер `SizeBar` (в XUi XML: controller="SizeBar"); база XUiController |
| XUiC_SizeBar.BarRegionFloat | struct | IEquatable<BarRegionFloat> | XUiC_SizeBar.cs:8 | 26 | методы: Equals |
| XUiC_SkewWarpSettings | class | XUiC_SignWarpSettings | XUiC_SkewWarpSettings.cs:4 | 77 | XUi-контроллер `SkewWarpSettings` (в XUi XML: controller="SkewWarpSettings"); база XUiC_SignWarpSettings |
| XUiC_SkillAttributeInfoWindow | class | XUiC_InfoWindow | XUiC_SkillAttributeInfoWindow.cs:5 | 270 | XUi-контроллер `SkillAttributeInfoWindow` (в XUi XML: controller="SkillAttributeInfoWindow"); база XUiC_InfoWindow |
| XUiC_SkillAttributeLevel | class | XUiController | XUiC_SkillAttributeLevel.cs:11 | 399 | XUi-контроллер `SkillAttributeLevel` (в XUi XML: controller="SkillAttributeLevel"); база XUiController |
| XUiC_SkillBookInfoWindow | class | XUiC_InfoWindow | XUiC_SkillBookInfoWindow.cs:4 | 258 | XUi-контроллер `SkillBookInfoWindow` (в XUi XML: controller="SkillBookInfoWindow"); база XUiC_InfoWindow |
| XUiC_SkillBookLevel | class | XUiController | XUiC_SkillBookLevel.cs:4 | 344 | XUi-контроллер `SkillBookLevel` (в XUi XML: controller="SkillBookLevel"); база XUiController |
| XUiC_SkillCraftingInfoEntry | class | XUiController | XUiC_SkillCraftingInfoEntry.cs:5 | 271 | XUi-контроллер `SkillCraftingInfoEntry` (в XUi XML: controller="SkillCraftingInfoEntry"); база XUiController |
| XUiC_SkillCraftingInfoWindow | class | XUiC_InfoWindow | XUiC_SkillCraftingInfoWindow.cs:4 | 394 | XUi-контроллер `SkillCraftingInfoWindow` (в XUi XML: controller="SkillCraftingInfoWindow"); база XUiC_InfoWindow |
| XUiC_SkillEntry | class | XUiController | XUiC_SkillEntry.cs:4 | 462 | XUi-контроллер `SkillEntry` (в XUi XML: controller="SkillEntry"); база XUiController |
| XUiC_SkillList | class | XUiController | XUiC_SkillList.cs:5 | 420 | XUi-контроллер `SkillList` (в XUi XML: controller="SkillList"); база XUiController |
| XUiC_SkillListWindow | class | XUiController | XUiC_SkillListWindow.cs:4 | 153 | XUi-контроллер `SkillListWindow` (в XUi XML: controller="SkillListWindow"); база XUiController |
| XUiC_SkillPerkInfoWindow | class | XUiC_InfoWindow | XUiC_SkillPerkInfoWindow.cs:6 | 282 | XUi-контроллер `SkillPerkInfoWindow` (в XUi XML: controller="SkillPerkInfoWindow"); база XUiC_InfoWindow |
| XUiC_SkillPerkLevel | class | XUiController | XUiC_SkillPerkLevel.cs:12 | 424 | XUi-контроллер `SkillPerkLevel` (в XUi XML: controller="SkillPerkLevel"); база XUiController |
| XUiC_SkillSkillInfoWindow | class | XUiC_InfoWindow | XUiC_SkillSkillInfoWindow.cs:5 | 230 | XUi-контроллер `SkillSkillInfoWindow` (в XUi XML: controller="SkillSkillInfoWindow"); база XUiC_InfoWindow |
| XUiC_SkillSkillMilestone | class | XUiController | XUiC_SkillSkillMilestone.cs:5 | 231 | XUi-контроллер `SkillSkillMilestone` (в XUi XML: controller="SkillSkillMilestone"); база XUiController |
| XUiC_SkillWindowGroup | class | XUiController | XUiC_SkillWindowGroup.cs:4 | 170 | XUi-контроллер `SkillWindowGroup` (в XUi XML: controller="SkillWindowGroup"); база XUiController |
| XUiC_SlotPreview | class | XUiController | XUiC_SlotPreview.cs:3 | 49 | XUi-контроллер `SlotPreview` (в XUi XML: controller="SlotPreview"); база XUiController |
| XUiC_SpawnBlockEditor | class | XUiController | XUiC_SpawnBlockEditor.cs:3 | 68 | XUi-контроллер `SpawnBlockEditor` (в XUi XML: controller="SpawnBlockEditor"); база XUiController |
| XUiC_SpawnEntitiesList | class | XUiC_List<XUiC_SpawnEntitiesList.SpawnEntityEntry> | XUiC_SpawnEntitiesList.cs:5 | 69 | XUi-контроллер `SpawnEntitiesList` (в XUi XML: controller="SpawnEntitiesList"); база XUiC_List<XUiC_SpawnEntitiesList.SpawnEntityEntry> |
| XUiC_SpawnEntitiesList.EntryController | class | XUiC_ListEntry | XUiC_SpawnEntitiesList.cs:39 | 11 |  |
| XUiC_SpawnEntitiesList.SpawnEntityEntry | class | XUiListEntry<SpawnEntityEntry> | XUiC_SpawnEntitiesList.cs:8 | 30 | методы: CompareTo, MatchesSearch |
| XUiC_SpawnersList | class | XUiC_List<XUiC_SpawnersList.SpawnerEntry> | XUiC_SpawnersList.cs:5 | 55 | XUi-контроллер `SpawnersList` (в XUi XML: controller="SpawnersList"); база XUiC_List<XUiC_SpawnersList.SpawnerEntry> |
| XUiC_SpawnersList.EntryController | class | XUiC_ListEntry | XUiC_SpawnersList.cs:36 | 11 |  |
| XUiC_SpawnersList.SpawnerEntry | class | XUiListEntry<SpawnerEntry> | XUiC_SpawnersList.cs:8 | 27 | методы: CompareTo, MatchesSearch |
| XUiC_SpawnMenu | class | XUiController | XUiC_SpawnMenu.cs:5 | 220 | XUi-контроллер `SpawnMenu` (в XUi XML: controller="SpawnMenu"); база XUiController |
| XUiC_SpawnNearFriendsList | class | XUiC_List<XUiC_SpawnNearFriendsList.ListEntry> | XUiC_SpawnNearFriendsList.cs:7 | 408 | XUi-контроллер `SpawnNearFriendsList` (в XUi XML: controller="SpawnNearFriendsList"); база XUiC_List<XUiC_SpawnNearFriendsList.ListEntry> |
| XUiC_SpawnNearFriendsList.ListEntry | class | XUiListEntry<ListEntry> | XUiC_SpawnNearFriendsList.cs:10 | 165 | методы: UpdatePosition, CompareTo, MatchesSearch |
| XUiC_SpawnNearFriendsList.SpawnNearFriendsListEntryController | class | XUiC_ListEntry | XUiC_SpawnNearFriendsList.cs:176 | 106 | методы: Init, bindingPosition, bindingBiomeName, bindingLocationAllowed, bindingIsFriend |
| XUiC_SpawnSelectionWindow | class | XUiController | XUiC_SpawnSelectionWindow.cs:7 | 361 | XUi-контроллер `SpawnSelectionWindow` (в XUi XML: controller="SpawnSelectionWindow"); база XUiController |
| XUiC_StartPointEditor | class | XUiController | XUiC_StartPointEditor.cs:3 | 87 | XUi-контроллер `StartPointEditor` (в XUi XML: controller="StartPointEditor"); база XUiController |
| XUiC_StretchWarpSettings | class | XUiC_SignWarpSettings | XUiC_StretchWarpSettings.cs:4 | 113 | XUi-контроллер `StretchWarpSettings` (в XUi XML: controller="StretchWarpSettings"); база XUiC_SignWarpSettings |
| XUiC_StringList | class | XUiC_List<XUiC_StringList.Entry> | XUiC_StringList.cs:4 | 93 | XUi-контроллер `StringList` (в XUi XML: controller="StringList"); база XUiC_List<XUiC_StringList.Entry> |
| XUiC_StringList.Entry | class | XUiListEntry<Entry> | XUiC_StringList.cs:7 | 34 | методы: CompareTo, MatchesSearch |
| XUiC_StringList.EntryController | class | XUiC_ListEntry | XUiC_StringList.cs:42 | 11 |  |
| XUiC_SubtitlesDisplay | class | XUiController | XUiC_SubtitlesDisplay.cs:4 | 137 | XUi-контроллер `SubtitlesDisplay` (в XUi XML: controller="SubtitlesDisplay"); база XUiController |
| XUiC_TabSelector | class | XUiController | XUiC_TabSelector.cs:4 | 364 | XUi-контроллер `TabSelector` (в XUi XML: controller="TabSelector"); база XUiController |
| XUiC_TabSelector.TabChangedDelegate | delegate |  | XUiC_TabSelector.cs:7 | 1 | delegate: public delegate void TabChangedDelegate(int _tabIndex, XUiC_TabSelectorTab _tab) |
| XUiC_TabSelectorButton | class | XUiController | XUiC_TabSelectorButton.cs:4 | 148 | XUi-контроллер `TabSelectorButton` (в XUi XML: controller="TabSelectorButton"); база XUiController |
| XUiC_TabSelectorTab | class | XUiController | XUiC_TabSelectorTab.cs:3 | 162 | XUi-контроллер `TabSelectorTab` (в XUi XML: controller="TabSelectorTab"); база XUiController |
| XUiC_TargetBar | class | XUiController | XUiC_TargetBar.cs:6 | 276 | XUi-контроллер `TargetBar` (в XUi XML: controller="TargetBar"); база XUiController |
| XUiC_TargetBar.EVisibility | enum |  | XUiC_TargetBar.cs:9 | 7 | enum (4): Never, GodMode, Always, Boss |
| XUiC_TextInput | class | XUiController | XUiC_TextInput.cs:8 | 741 | XUi-контроллер `TextInput` (в XUi XML: controller="TextInput"); база XUiController |
| XUiC_ThrowPower | class | XUiController | XUiC_ThrowPower.cs:3 | 62 | XUi-контроллер `ThrowPower` (в XUi XML: controller="ThrowPower"); база XUiController |
| XUiC_Timer | class | XUiController | XUiC_Timer.cs:4 | 160 | XUi-контроллер `Timer` (в XUi XML: controller="Timer"); база XUiController |
| XUiC_TipWindow | class | XUiController | XUiC_TipWindow.cs:3 | 104 | XUi-контроллер `TipWindow` (в XUi XML: controller="TipWindow"); база XUiController |
| XUiC_ToggleButton | class | XUiController | XUiC_ToggleButton.cs:4 | 128 | XUi-контроллер `ToggleButton` (в XUi XML: controller="ToggleButton"); база XUiController |
| XUiC_Toolbelt | class | XUiC_ItemStackGrid | XUiC_Toolbelt.cs:4 | 355 | XUi-контроллер `Toolbelt` (в XUi XML: controller="Toolbelt"); база XUiC_ItemStackGrid |
| XUiC_ToolbeltWindow | class | XUiController | XUiC_ToolbeltWindow.cs:5 | 191 | XUi-контроллер `ToolbeltWindow` (в XUi XML: controller="ToolbeltWindow"); база XUiController |
| XUiC_ToolTip | class | XUiController | XUiC_ToolTip.cs:4 | 125 | XUi-контроллер `ToolTip` (в XUi XML: controller="ToolTip"); база XUiController |
| XUiC_TraderItemEntry | class | XUiC_SelectableEntry | XUiC_TraderItemEntry.cs:4 | 319 | XUi-контроллер `TraderItemEntry` (в XUi XML: controller="TraderItemEntry"); база XUiC_SelectableEntry |
| XUiC_TraderItemList | class | XUiController | XUiC_TraderItemList.cs:5 | 205 | XUi-контроллер `TraderItemList` (в XUi XML: controller="TraderItemList"); база XUiController |
| XUiC_TraderWindow | class | XUiController | XUiC_TraderWindow.cs:8 | 748 | XUi-контроллер `TraderWindow` (в XUi XML: controller="TraderWindow"); база XUiController |
| XUiC_TraderWindow.TraderActionTypes | enum |  | XUiC_TraderWindow.cs:11 | 6 | enum (3): Buy, Sell, BuyBack |
| XUiC_TraderWindowGroup | class | XUiController | XUiC_TraderWindowGroup.cs:3 | 119 | XUi-контроллер `TraderWindowGroup` (в XUi XML: controller="TraderWindowGroup"); база XUiController |
| XUiC_TriggerProperties | class | XUiController, ISelectionBoxCallback | XUiC_TriggerProperties.cs:6 | 414 | XUi-контроллер `TriggerProperties` (в XUi XML: controller="TriggerProperties"); база XUiController |
| XUiC_TriggerProperties.EOpenedFor | enum |  | XUiC_TriggerProperties.cs:9 | 6 | enum (2): Block, TriggerVolume |
| XUiC_TwirlWarpSettings | class | XUiC_SignWarpSettings | XUiC_TwirlWarpSettings.cs:4 | 89 | XUi-контроллер `TwirlWarpSettings` (в XUi XML: controller="TwirlWarpSettings"); база XUiC_SignWarpSettings |
| XUiC_TwitchActionEntry | class | XUiController | XUiC_TwitchActionEntry.cs:4 | 228 | XUi-контроллер `TwitchActionEntry` (в XUi XML: controller="TwitchActionEntry"); база XUiController |
| XUiC_TwitchActionEntryList | class | XUiController | XUiC_TwitchActionEntryList.cs:5 | 199 | XUi-контроллер `TwitchActionEntryList` (в XUi XML: controller="TwitchActionEntryList"); база XUiController |
| XUiC_TwitchActionHistoryEntry | class | XUiController | XUiC_TwitchActionHistoryEntry.cs:4 | 203 | XUi-контроллер `TwitchActionHistoryEntry` (в XUi XML: controller="TwitchActionHistoryEntry"); база XUiController |
| XUiC_TwitchActionHistoryEntryList | class | XUiController | XUiC_TwitchActionHistoryEntryList.cs:5 | 238 | XUi-контроллер `TwitchActionHistoryEntryList` (в XUi XML: controller="TwitchActionHistoryEntryList"); база XUiController |
| XUiC_TwitchCommandEntry | class | XUiController | XUiC_TwitchCommandEntry.cs:4 | 204 | XUi-контроллер `TwitchCommandEntry` (в XUi XML: controller="TwitchCommandEntry"); база XUiController |
| XUiC_TwitchCommandList | class | XUiController | XUiC_TwitchCommandList.cs:7 | 399 | XUi-контроллер `TwitchCommandList` (в XUi XML: controller="TwitchCommandList"); база XUiController |
| XUiC_TwitchEntryDescriptionWindow | class | XUiController | XUiC_TwitchEntryDescriptionWindow.cs:7 | 1028 | XUi-контроллер `TwitchEntryDescriptionWindow` (в XUi XML: controller="TwitchEntryDescriptionWindow"); база XUiController |
| XUiC_TwitchEntryListWindow | class | XUiController | XUiC_TwitchEntryListWindow.cs:6 | 588 | XUi-контроллер `TwitchEntryListWindow` (в XUi XML: controller="TwitchEntryListWindow"); база XUiController |
| XUiC_TwitchEntryListWindow.ListTypes | enum |  | XUiC_TwitchEntryListWindow.cs:9 | 7 | enum (4): Actions, Votes, ActionHistory, Leaderboard |
| XUiC_TwitchHowToWindow | class | XUiController | XUiC_TwitchHowToWindow.cs:5 | 72 | XUi-контроллер `TwitchHowToWindow` (в XUi XML: controller="TwitchHowToWindow"); база XUiController |
| XUiC_TwitchInfoWindowGroup | class | XUiController | XUiC_TwitchInfoWindowGroup.cs:5 | 58 | XUi-контроллер `TwitchInfoWindowGroup` (в XUi XML: controller="TwitchInfoWindowGroup"); база XUiController |
| XUiC_TwitchLeaderboardEntry | class | XUiController | XUiC_TwitchLeaderboardEntry.cs:4 | 115 | XUi-контроллер `TwitchLeaderboardEntry` (в XUi XML: controller="TwitchLeaderboardEntry"); база XUiController |
| XUiC_TwitchLeaderboardEntryList | class | XUiController | XUiC_TwitchLeaderboardEntryList.cs:5 | 184 | XUi-контроллер `TwitchLeaderboardEntryList` (в XUi XML: controller="TwitchLeaderboardEntryList"); база XUiController |
| XUiC_TwitchVoteEntry | class | XUiController | XUiC_TwitchVoteEntry.cs:4 | 259 | XUi-контроллер `TwitchVoteEntry` (в XUi XML: controller="TwitchVoteEntry"); база XUiController |
| XUiC_TwitchVoteInfoEntry | class | XUiController | XUiC_TwitchVoteInfoEntry.cs:4 | 178 | XUi-контроллер `TwitchVoteInfoEntry` (в XUi XML: controller="TwitchVoteInfoEntry"); база XUiController |
| XUiC_TwitchVoteInfoEntryList | class | XUiController | XUiC_TwitchVoteInfoEntryList.cs:5 | 196 | XUi-контроллер `TwitchVoteInfoEntryList` (в XUi XML: controller="TwitchVoteInfoEntryList"); база XUiController |
| XUiC_TwitchVoteList | class | XUiController | XUiC_TwitchVoteList.cs:6 | 197 | XUi-контроллер `TwitchVoteList` (в XUi XML: controller="TwitchVoteList"); база XUiController |
| XUiC_TwitchWindow | class | XUiController | XUiC_TwitchWindow.cs:6 | 590 | XUi-контроллер `TwitchWindow` (в XUi XML: controller="TwitchWindow"); база XUiController |
| XUiC_TwitchWindowSelector | class | XUiController | XUiC_TwitchWindowSelector.cs:5 | 232 | XUi-контроллер `TwitchWindowSelector` (в XUi XML: controller="TwitchWindowSelector"); база XUiController |
| XUiC_UiLimitsWindow | class | XUiController | XUiC_UiLimitsWindow.cs:4 | 93 | XUi-контроллер `UiLimitsWindow` (в XUi XML: controller="UiLimitsWindow"); база XUiController |
| XUiC_UnlockByEntry | class | XUiController | XUiC_UnlockByEntry.cs:4 | 115 | XUi-контроллер `UnlockByEntry` (в XUi XML: controller="UnlockByEntry"); база XUiController |
| XUiC_UnlockByList | class | XUiController | XUiC_UnlockByList.cs:4 | 84 | XUi-контроллер `UnlockByList` (в XUi XML: controller="UnlockByList"); база XUiController |
| XUiC_VariableHeightGrid | class | XUiC_ItemStackGrid | XUiC_VariableHeightGrid.cs:4 | 74 | XUi-контроллер `VariableHeightGrid` (в XUi XML: controller="VariableHeightGrid"); база XUiC_ItemStackGrid |
| XUiC_VehicleFrameWindow | class | XUiC_AssembleWindow | XUiC_VehicleFrameWindow.cs:5 | 244 | XUi-контроллер `VehicleFrameWindow` (в XUi XML: controller="VehicleFrameWindow"); база XUiC_AssembleWindow |
| XUiC_VehiclePartStack | class | XUiC_ItemPartStack | XUiC_VehiclePartStack.cs:3 | 4 | XUi-контроллер `VehiclePartStack` (в XUi XML: controller="VehiclePartStack"); база XUiC_ItemPartStack |
| XUiC_VehiclePartStackGrid | class | XUiC_ItemPartStackGrid | XUiC_VehiclePartStackGrid.cs:3 | 20 | XUi-контроллер `VehiclePartStackGrid` (в XUi XML: controller="VehiclePartStackGrid"); база XUiC_ItemPartStackGrid |
| XUiC_VehicleStats | class | XUiController | XUiC_VehicleStats.cs:3 | 169 | XUi-контроллер `VehicleStats` (в XUi XML: controller="VehicleStats"); база XUiController |
| XUiC_VehicleWindowGroup | class | XUiController | XUiC_VehicleWindowGroup.cs:3 | 127 | XUi-контроллер `VehicleWindowGroup` (в XUi XML: controller="VehicleWindowGroup"); база XUiController |
| XUiC_VideoPlayer | class | XUiController | XUiC_VideoPlayer.cs:6 | 155 | XUi-контроллер `VideoPlayer` (в XUi XML: controller="VideoPlayer"); база XUiController |
| XUiC_VideoPlayer.DelegateOnVideoFinished | delegate |  | XUiC_VideoPlayer.cs:9 | 1 | delegate: public delegate void DelegateOnVideoFinished(bool _skipped) |
| XUiC_WindowNonPagingHeader | class | XUiController | XUiC_WindowNonPagingHeader.cs:3 | 41 | XUi-контроллер `WindowNonPagingHeader` (в XUi XML: controller="WindowNonPagingHeader"); база XUiController |
| XUiC_WindowSelector | class | XUiController | XUiC_WindowSelector.cs:6 | 272 | XUi-контроллер `WindowSelector` (в XUi XML: controller="WindowSelector"); база XUiController |
| XUiC_WindowSelector.WindowSelectedDelegate | delegate |  | XUiC_WindowSelector.cs:9 | 1 | delegate: public delegate void WindowSelectedDelegate(XUiC_WindowSelector _sender, string _windowId) |
| XUiC_WoPropsPOIMarker | class | XUiController, ISelectionBoxCallback | XUiC_WoPropsPOIMarker.cs:7 | 613 | XUi-контроллер `WoPropsPOIMarker` (в XUi XML: controller="WoPropsPOIMarker"); база XUiController |
| XUiC_WoPropsSleeperVolume | class | XUiController, ISelectionBoxCallback | XUiC_WoPropsSleeperVolume.cs:7 | 564 | XUi-контроллер `WoPropsSleeperVolume` (в XUi XML: controller="WoPropsSleeperVolume"); база XUiController |
| XUiC_WoPropsSleeperVolume.CountPreset | struct |  | XUiC_WoPropsSleeperVolume.cs:39 | 14 | методы: ToString |
| XUiC_WoPropsSleeperVolume.VolumeStats | struct |  | XUiC_WoPropsSleeperVolume.cs:10 | 28 |  |
| XUiC_WorkstationFuelGrid | class | XUiC_WorkstationGrid | XUiC_WorkstationFuelGrid.cs:7 | 348 | XUi-контроллер `WorkstationFuelGrid` (в XUi XML: controller="WorkstationFuelGrid"); база XUiC_WorkstationGrid |
| XUiC_WorkstationGrid | class | XUiC_ItemStackGrid | XUiC_WorkstationGrid.cs:3 | 140 | XUi-контроллер `WorkstationGrid` (в XUi XML: controller="WorkstationGrid"); база XUiC_ItemStackGrid |
| XUiC_WorkstationInputGrid | class | XUiC_WorkstationGrid | XUiC_WorkstationInputGrid.cs:4 | 136 | XUi-контроллер `WorkstationInputGrid` (в XUi XML: controller="WorkstationInputGrid"); база XUiC_WorkstationGrid |
| XUiC_WorkstationMaterialInputGrid | class | XUiC_WorkstationInputGrid | XUiC_WorkstationMaterialInputGrid.cs:4 | 117 | XUi-контроллер `WorkstationMaterialInputGrid` (в XUi XML: controller="WorkstationMaterialInputGrid"); база XUiC_WorkstationInputGrid |
| XUiC_WorkstationMaterialInputWindow | class | XUiController | XUiC_WorkstationMaterialInputWindow.cs:4 | 225 | XUi-контроллер `WorkstationMaterialInputWindow` (в XUi XML: controller="WorkstationMaterialInputWindow"); база XUiController |
| XUiC_WorkstationOutputGrid | class | XUiC_WorkstationGrid | XUiC_WorkstationOutputGrid.cs:3 | 28 | XUi-контроллер `WorkstationOutputGrid` (в XUi XML: controller="WorkstationOutputGrid"); база XUiC_WorkstationGrid |
| XUiC_WorkstationOutputWindow | class | XUiController | XUiC_WorkstationOutputWindow.cs:5 | 49 | XUi-контроллер `WorkstationOutputWindow` (в XUi XML: controller="WorkstationOutputWindow"); база XUiController |
| XUiC_WorkstationToolGrid | class | XUiC_WorkstationGrid | XUiC_WorkstationToolGrid.cs:3 | 135 | XUi-контроллер `WorkstationToolGrid` (в XUi XML: controller="WorkstationToolGrid"); база XUiC_WorkstationGrid |
| XUiC_WorkstationWindowGroup | class | XUiC_CraftingWindowGroup | XUiC_WorkstationWindowGroup.cs:5 | 400 | XUi-контроллер `WorkstationWindowGroup` (в XUi XML: controller="WorkstationWindowGroup"); база XUiC_CraftingWindowGroup |
| XUiC_WorldEditor | class | XUiC_EditingToolsDialogBase | XUiC_WorldEditor.cs:4 | 164 | XUi-контроллер `WorldEditor` (в XUi XML: controller="WorldEditor"); база XUiC_EditingToolsDialogBase |
| XUiC_WorldEditorCreateWorld | class | XUiController | XUiC_WorldEditorCreateWorld.cs:4 | 241 | XUi-контроллер `WorldEditorCreateWorld` (в XUi XML: controller="WorldEditorCreateWorld"); база XUiController |
| XUiC_WorldGenerationPreview | class | XUiController | XUiC_WorldGenerationPreview.cs:8 | 348 | XUi-контроллер `WorldGenerationPreview` (в XUi XML: controller="WorldGenerationPreview"); база XUiController |
| XUiC_WorldGenerationPreview.PrefabNameHandler | class | MonoBehaviour | XUiC_WorldGenerationPreview.cs:19 | 21 |  |
| XUiC_WorldGenerationPreview.PreviewStep | enum |  | XUiC_WorldGenerationPreview.cs:11 | 7 | enum (4): Start, Biome, Terrain, Done |
| XUiC_WorldGenerationWindow | class | XUiController | XUiC_WorldGenerationWindow.cs:8 | 1209 | XUi-контроллер `WorldGenerationWindow` (в XUi XML: controller="WorldGenerationWindow"); база XUiController |
| XUiC_WorldGenerationWindow.PreviewQuality | enum |  | XUiC_WorldGenerationWindow.cs:11 | 9 | enum (6): NoPreview, Lowest, Low, Default, High, Highest |
| XUiC_WorldGenerationWindow.XUiC_RwgBiome | class | XUiController | XUiC_WorldGenerationWindow.cs:21 | 75 | XUi-контроллер `RwgBiome` (в XUi XML: controller="RwgBiome"); база XUiController |
| XUiC_WorldGenerationWindowGroup | class | XUiC_EditingToolsDialogBase | XUiC_WorldGenerationWindowGroup.cs:3 | 21 | XUi-контроллер `WorldGenerationWindowGroup` (в XUi XML: controller="WorldGenerationWindowGroup"); база XUiC_EditingToolsDialogBase |
| XUiC_WorldList | class | XUiC_List<XUiC_WorldList.WorldListEntry> | XUiC_WorldList.cs:6 | 230 | XUi-контроллер `WorldList` (в XUi XML: controller="WorldList"); база XUiC_List<XUiC_WorldList.WorldListEntry> |
| XUiC_WorldList.EntryController | class | XUiC_ListEntry | XUiC_WorldList.cs:43 | 93 | методы: bindingLocation, bindingVersion, bindingValidVersion, bindingWorldSize, bindingVersionState |
| XUiC_WorldList.WorldListEntry | class | XUiListEntry<WorldListEntry> | XUiC_WorldList.cs:9 | 33 | методы: CompareTo, MatchesSearch |
| XUiC_WorldSelectionList | class | XUiC_List<XUiC_WorldSelectionList.Entry> | XUiC_WorldSelectionList.cs:3 | 99 | XUi-контроллер `WorldSelectionList` (в XUi XML: controller="WorldSelectionList"); база XUiC_List<XUiC_WorldSelectionList.Entry> |
| XUiC_WorldSelectionList.Entry | class | XUiListEntry<Entry> | XUiC_WorldSelectionList.cs:6 | 27 | методы: CompareTo, MatchesSearch |
| XUiC_WorldSelectionList.EntryController | class | XUiC_ListEntry | XUiC_WorldSelectionList.cs:34 | 41 | методы: bindingLocation, bindingVersion |
| XUiC_WorldSelectionPopup | class | XUiController | XUiC_WorldSelectionPopup.cs:4 | 139 | XUi-контроллер `WorldSelectionPopup` (в XUi XML: controller="WorldSelectionPopup"); база XUiController |
| XUiC_WorldToolsWindow | class | XUiController | XUiC_WorldToolsWindow.cs:4 | 75 | XUi-контроллер `WorldToolsWindow` (в XUi XML: controller="WorldToolsWindow"); база XUiController |
| XUiController | class | IXUiElement | XUiController.cs:8 | 945 | База контроллеров UI: Parent/Children, Init/OnOpen/Update, GetBindingValueInternal (значения {binding}), ParseAttribute |
| XUiControllerComparerDepth | class | IComparer<XUiController> | XUiControllerComparerDepth.cs:3 | 25 | методы: Compare |
| XUiEvent_BackpackItemsChanged | delegate |  | XUiEvent_BackpackItemsChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_BackpackItemsChanged() |
| XUiEvent_BackpackItemsChangedInternal | delegate |  | XUiEvent_BackpackItemsChangedInternal.cs:1 | 1 | delegate: public delegate void XUiEvent_BackpackItemsChangedInternal() |
| XUiEvent_CategoryChangedEventHandler | delegate |  | XUiEvent_CategoryChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_CategoryChangedEventHandler(XUiC_CategoryEntry _categoryEntr |
| XUiEvent_CurrencyChanged | delegate |  | XUiEvent_CurrencyChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_CurrencyChanged() |
| XUiEvent_EquipmentSlotChanged | delegate |  | XUiEvent_EquipmentSlotChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_EquipmentSlotChanged(XUiM_PlayerEquipment _playerEquipment,  |
| XUiEvent_FuelStackChanged | delegate |  | XUiEvent_FuelStackChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_FuelStackChanged() |
| XUiEvent_InputOnAbortedEventHandler | delegate |  | XUiEvent_InputOnAbortedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_InputOnAbortedEventHandler(XUiController _sender) |
| XUiEvent_InputOnChangedEventHandler | delegate |  | XUiEvent_InputOnChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_InputOnChangedEventHandler(XUiController _sender, string _te |
| XUiEvent_InputOnErrorEventHandler | delegate |  | XUiEvent_InputOnErrorEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_InputOnErrorEventHandler(XUiController _sender, string _mess |
| XUiEvent_InputOnSelectedEventHandler | delegate |  | XUiEvent_InputOnSelectedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_InputOnSelectedEventHandler(XUiController _sender, bool _sel |
| XUiEvent_InputOnSubmitEventHandler | delegate |  | XUiEvent_InputOnSubmitEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_InputOnSubmitEventHandler(XUiController _sender, string _tex |
| XUiEvent_InputStackChanged | delegate |  | XUiEvent_InputStackChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_InputStackChanged() |
| XUiEvent_ListEntryClickedEventHandler | delegate |  | XUiEvent_ListEntryClickedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_ListEntryClickedEventHandler<T>(XUiC_List<T> _list, T _entry |
| XUiEvent_ListEntryDoubleClickedEventHandler | delegate |  | XUiEvent_ListEntryDoubleClickedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_ListEntryDoubleClickedEventHandler<T>(XUiC_List<T> _list, T  |
| XUiEvent_ListEntryHoveredEventHandler | delegate |  | XUiEvent_ListEntryHoveredEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_ListEntryHoveredEventHandler<T>(XUiC_List<T> _list, T _entry |
| XUiEvent_ListPageNumberChangedEventHandler | delegate |  | XUiEvent_ListPageNumberChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_ListPageNumberChangedEventHandler<T>(XUiC_List<T> _list, int |
| XUiEvent_ListSelectionChangedEventHandler | delegate |  | XUiEvent_ListSelectionChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_ListSelectionChangedEventHandler<T>(XUiC_List<T> _list, T _p |
| XUiEvent_LockChangeEventHandler | delegate |  | XUiEvent_LockChangeEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_LockChangeEventHandler(XUiC_ItemStack.LockTypes lockType, XU |
| XUiEvent_OnCountChanged | delegate |  | XUiEvent_OnCountChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_OnCountChanged(XUiController _sender, OnCountChangedEventArg |
| XUiEvent_OnDragEventHandler | delegate |  | XUiEvent_OnDragEventHandler.cs:3 | 1 | delegate: public delegate void XUiEvent_OnDragEventHandler(XUiController _sender, EDragType _dragTyp |
| XUiEvent_OnEnabledChanged | delegate |  | XUiEvent_OnEnabledChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_OnEnabledChanged(XUiController _sender, bool _enabled) |
| XUiEvent_OnHeldHandler | delegate |  | XUiEvent_OnHeldHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_OnHeldHandler(XUiController _sender, EHoldType _event, float |
| XUiEvent_OnHoverEventHandler | delegate |  | XUiEvent_OnHoverEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_OnHoverEventHandler(XUiController _sender, bool _isOver) |
| XUiEvent_OnInteraction | delegate |  | XUiEvent_OnInteraction.cs:1 | 1 | delegate: public delegate void XUiEvent_OnInteraction(XUiController _sender, EXUiControllerInteracti |
| XUiEvent_OnMouseUpDownEventHandler | delegate |  | XUiEvent_OnMouseUpDownEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_OnMouseUpDownEventHandler(XUiController _sender, bool _down) |
| XUiEvent_OnOptionSelectionChanged | delegate |  | XUiEvent_OnOptionSelectionChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_OnOptionSelectionChanged(XUiController _sender, int newSelec |
| XUiEvent_OnPressEventHandler | delegate |  | XUiEvent_OnPressEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_OnPressEventHandler(XUiController _sender, int _mouseButton) |
| XUiEvent_OnScrollEventHandler | delegate |  | XUiEvent_OnScrollEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_OnScrollEventHandler(XUiController _sender, float _delta) |
| XUiEvent_OnSelectEventHandler | delegate |  | XUiEvent_OnSelectEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_OnSelectEventHandler(XUiController _sender, bool _selected) |
| XUiEvent_OnVisibilityChanged | delegate |  | XUiEvent_OnVisibilityChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_OnVisibilityChanged(XUiController _sender, bool _visibleSelf |
| XUiEvent_PageChangedEventHandler | delegate |  | XUiEvent_PageChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_PageChangedEventHandler() |
| XUiEvent_PageContentsChangedEventHandler | delegate |  | XUiEvent_PageContentsChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_PageContentsChangedEventHandler<T>(XUiC_List<T> _list) where |
| XUiEvent_PageNumberChangedEventHandler | delegate |  | XUiEvent_PageNumberChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_PageNumberChangedEventHandler(int _pageNumber) |
| XUiEvent_RecipeChangedEventHandler | delegate |  | XUiEvent_RecipeChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_RecipeChangedEventHandler(Recipe _recipe, XUiC_RecipeEntry r |
| XUiEvent_RefreshEquipment | delegate |  | XUiEvent_RefreshEquipment.cs:1 | 1 | delegate: public delegate void XUiEvent_RefreshEquipment(XUiM_PlayerEquipment _playerEquipment) |
| XUiEvent_RequiredSlotFailedSwapEventHandler | delegate |  | XUiEvent_RequiredSlotFailedSwapEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_RequiredSlotFailedSwapEventHandler(ItemStack _stack) |
| XUiEvent_SelectedColorChanged | delegate |  | XUiEvent_SelectedColorChanged.cs:3 | 1 | delegate: public delegate void XUiEvent_SelectedColorChanged(Color _color) |
| XUiEvent_SlotChangedEventHandler | delegate |  | XUiEvent_SlotChangedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_SlotChangedEventHandler(int slotNumber, ItemStack stack) |
| XUiEvent_TileEntityDestroyed | delegate |  | XUiEvent_TileEntityDestroyed.cs:1 | 1 | delegate: public delegate void XUiEvent_TileEntityDestroyed(ITileEntity te) |
| XUiEvent_TimeIntervalElapsedEventHandler | delegate |  | XUiEvent_TimeIntervalElapsedEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_TimeIntervalElapsedEventHandler(float timeLeft, XUiC_ItemSta |
| XUiEvent_ToggleButtonValueChanged | delegate |  | XUiEvent_ToggleButtonValueChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_ToggleButtonValueChanged(XUiC_ToggleButton _sender, bool _ne |
| XUiEvent_ToolbeltItemsChanged | delegate |  | XUiEvent_ToolbeltItemsChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_ToolbeltItemsChanged() |
| XUiEvent_ToolbeltItemsChangedInternal | delegate |  | XUiEvent_ToolbeltItemsChangedInternal.cs:1 | 1 | delegate: public delegate void XUiEvent_ToolbeltItemsChangedInternal() |
| XUiEvent_ToolLockChangeEventHandler | delegate |  | XUiEvent_ToolLockChangeEventHandler.cs:1 | 1 | delegate: public delegate void XUiEvent_ToolLockChangeEventHandler(int slotNumber, ItemStack stack,  |
| XUiEvent_TrackedQuestChanged | delegate |  | XUiEvent_TrackedQuestChanged.cs:1 | 1 | delegate: public delegate void XUiEvent_TrackedQuestChanged() |
| XuiEvent_WorkstationItemsChanged | delegate |  | XuiEvent_WorkstationItemsChanged.cs:1 | 1 | delegate: public delegate void XuiEvent_WorkstationItemsChanged() |
| XUiListEntry | class | IComparable<T> | XUiListEntry.cs:3 | 17 | методы: CompareTo, MatchesSearch |
| XUiM_AssembleItem | class | XUiModel | XUiM_AssembleItem.cs:3 | 242 | XUi-модель данных (XUiModel) |
| XUiM_Dialog | class | XUiModel | XUiM_Dialog.cs:1 | 12 | XUi-модель данных (XUiModel) |
| XUiM_InGameService | class | XUiModel | XUiM_InGameService.cs:3 | 30 | XUi-модель данных (XUiModel) |
| XUiM_ItemStack | class | XUiModel | XUiM_ItemStack.cs:6 | 776 | Модель отображения статов предмета в тултипе (цветные значения, сравнение) |
| XUiM_LootContainer | class | XUiModel | XUiM_LootContainer.cs:3 | 100 | XUi-модель данных (XUiModel) |
| XUiM_LootContainer.EItemMoveKind | enum |  | XUiM_LootContainer.cs:5 | 7 | enum (4): All, FillOnly, FillAndCreate, FillOnlyFirstCreateSecond |
| XUiM_Player | class | XUiModel | XUiM_Player.cs:3 | 193 | Модель статов игрока для UI биндингов |
| XUiM_PlayerBuffs | class | XUiModel | XUiM_PlayerBuffs.cs:6 | 252 | XUi-модель данных (XUiModel) |
| XUiM_PlayerDefense | class | XUiModel | XUiM_PlayerDefense.cs:1 | 134 | XUi-модель данных (XUiModel) |
| XUiM_PlayerEquipment | class | XUiModel | XUiM_PlayerEquipment.cs:1 | 114 | XUi-модель данных (XUiModel) |
| XUiM_PlayerInventory | class | XUiModel, IInventory | XUiM_PlayerInventory.cs:8 | 625 | Модель инвентаря игрока для UI (рюкзак/панель, добавление/удаление предметов) |
| XUiM_Quest | class | XUiModel | XUiM_Quest.cs:5 | 230 | XUi-модель данных (XUiModel) |
| XUiM_Recipes | class | XUiModel | XUiM_Recipes.cs:6 | 519 | XUi-модель данных (XUiModel) |
| XUiM_Trader | class | XUiModel | XUiM_Trader.cs:4 | 160 | XUi-модель данных (XUiModel) |
| XUiM_Vehicle | class | XUiModel | XUiM_Vehicle.cs:3 | 162 | XUi-модель данных (XUiModel) |
| XUiM_Workstation | class | XUiModel | XUiM_Workstation.cs:1 | 131 | XUi-модель данных (XUiModel) |
| XUiModel | class |  | XUiModel.cs:1 | 3 |  |
| XUiSideSizes | struct |  | XUiSideSizes.cs:1 | 94 | методы: SetLeft, SetRight, SetTop, SetBottom, TryParse |
| XUiTweenAbs | class | IXUiElement | XUiTweenAbs.cs:4 | 238 | методы: AttributeCurve, AttributePlayForward, AttributePlayReverse, AttributeSetToStart, AttributeSetToEnd |
| XUiTweenAbs.ETweenType | enum |  | XUiTweenAbs.cs:6 | 11 | enum (8): Alpha, Color, Fill, Height, Position, Rotation… |
| XUiTweenAlpha | class | XUiTweenAbs | XUiTweenAlpha.cs:3 | 71 | методы: AttributePlayToEnd, CreateTween |
| XUiTweenColor | class | XUiTweenAbs | XUiTweenColor.cs:3 | 75 | методы: AttributePlayToEnd, CreateTween |
| XUiTweenFill | class | XUiTweenAbs | XUiTweenFill.cs:3 | 71 | методы: AttributePlayToEnd, CreateTween |
| XUiTweenHeight | class | XUiTweenAbs | XUiTweenHeight.cs:3 | 71 | методы: AttributePlayToEnd, CreateTween |
| XUiTweenPosition | class | XUiTweenAbs | XUiTweenPosition.cs:3 | 71 | методы: AttributePlayToEnd, CreateTween |
| XUiTweenRotation | class | XUiTweenAbs | XUiTweenRotation.cs:3 | 71 | методы: AttributePlayToEnd, CreateTween |
| XUiTweenScale | class | XUiTweenAbs | XUiTweenScale.cs:3 | 71 | методы: AttributePlayToEnd, CreateTween |
| XUiTweenWidth | class | XUiTweenAbs | XUiTweenWidth.cs:3 | 71 | методы: AttributePlayToEnd, CreateTween |
| XUiUpdateHelper | class | MonoBehaviour | XUiUpdateHelper.cs:3 | 9 |  |
| XUiUpdater | class |  | XUiUpdater.cs:4 | 30 | методы: Add, Remove, Update |
| XUiUtils | class |  | XUiUtils.cs:8 | 314 | методы: GetBindingXuiMarkupString, ParseActionsMarkup, GetXuiHierarchy, ToXuiColorString, FindHierarchyClosestView |
| XUiUtils.DisplayStyle | enum |  | XUiUtils.cs:18 | 7 | enum (4): Plain, KeyboardWithAngleBrackets, KeyboardWithParentheses, KeyboardWithBrackets |
| XUiUtils.EmptyBindingStyle | enum |  | XUiUtils.cs:10 | 7 | enum (4): EmptyString, NullString, LocalizedUnbound, LocalizedNone |
| XUiUtils.ForceLabelInputStyle | enum |  | XUiUtils.cs:26 | 6 | enum (3): Off, Keyboard, Controller |
| XUiV_Button | class | XUiV_ImageBased | XUiV_Button.cs:3 | 428 | XUi-вид (визуальный элемент) (XUiV_ImageBased) |
| XUiV_Empty | class | XUiView | XUiV_Empty.cs:3 | 20 | XUi-вид (визуальный элемент) (XUiView) |
| XUiV_FilledSprite | class | XUiV_Sprite | XUiV_FilledSprite.cs:4 | 204 | XUi-вид (визуальный элемент) (XUiV_Sprite) |
| XUiV_GamepadIcon | class | XUiV_Sprite, (_xui, _id) | XUiV_GamepadIcon.cs:6 | 163 | XUi-вид (визуальный элемент) (XUiV_Sprite) |
| XUiV_GamepadIcon.EActionSet | enum |  | XUiV_GamepadIcon.cs:8 | 8 | enum (5): Global, Local, Vehicle, Gui, Permanent |
| XUiV_Grid | class | XUiView_WidgetBased | XUiV_Grid.cs:4 | 189 | XUi-вид (визуальный элемент) (XUiView_WidgetBased) |
| XUiV_ImageBased | class | XUiView_WidgetBased | XUiV_ImageBased.cs:3 | 177 | XUi-вид (визуальный элемент) (XUiView_WidgetBased) |
| XUiV_Label | class | XUiV_LabelBase | XUiV_Label.cs:5 | 342 | XUi-вид (визуальный элемент) (XUiV_LabelBase) |
| XUiV_LabelBase | class | XUiView_WidgetBased | XUiV_LabelBase.cs:4 | 437 | XUi-вид (визуальный элемент) (XUiView_WidgetBased) |
| XUiV_Panel | class | XUiView | XUiV_Panel.cs:3 | 211 | XUi-вид (визуальный элемент) (XUiView) |
| XUiV_Rect | class | XUiView_WidgetBased | XUiV_Rect.cs:4 | 68 | XUi-вид (визуальный элемент) (XUiView_WidgetBased) |
| XUiV_ScrollBar | class | XUiView | XUiV_ScrollBar.cs:3 | 360 | XUi-вид (визуальный элемент) (XUiView) |
| XUiV_ScrollView | class | XUiV_Panel | XUiV_ScrollView.cs:4 | 421 | XUi-вид (визуальный элемент) (XUiV_Panel) |
| XUiV_Sprite | class | XUiV_ImageBased | XUiV_Sprite.cs:4 | 269 | XUi-вид (визуальный элемент) (XUiV_ImageBased) |
| XUiV_Table | class | XUiView | XUiV_Table.cs:3 | 147 | XUi-вид (визуальный элемент) (XUiView) |
| XUiV_TextList | class | XUiV_LabelBase | XUiV_TextList.cs:3 | 129 | XUi-вид (визуальный элемент) (XUiV_LabelBase) |
| XUiV_Texture | class | XUiV_TextureBased | XUiV_Texture.cs:6 | 192 | XUi-вид (визуальный элемент) (XUiV_TextureBased) |
| XUiV_TextureBased | class | XUiV_ImageBased | XUiV_TextureBased.cs:3 | 260 | XUi-вид (визуальный элемент) (XUiV_ImageBased) |
| XUiV_Video | class | XUiV_TextureBased | XUiV_Video.cs:7 | 369 | XUi-вид (визуальный элемент) (XUiV_TextureBased) |
| XUiV_Video.VideoErrorDelegate | delegate |  | XUiV_Video.cs:9 | 1 | delegate: public delegate void VideoErrorDelegate(XUiV_Video _sender) |
| XUiV_Video.VideoFinishedDelegate | delegate |  | XUiV_Video.cs:11 | 1 | delegate: public delegate void VideoFinishedDelegate(XUiV_Video _sender) |
| XUiV_Window | class | XUiView | XUiV_Window.cs:4 | 333 | XUi-вид (визуальный элемент) (XUiView) |
| XUiView | class | IXUiElement | XUiView.cs:9 | 1772 | База визуальных элементов (rect/label/sprite/…), позиция, события |
| XUiView_WidgetBased | class | XUiView | XUiView_WidgetBased.cs:4 | 186 | методы: InitView, SetDefaults, Update |
| XUiWindowGroup | class | GUIWindow | XUiWindowGroup.cs:4 | 193 | Группа окон (экран UI): Init/OnOpen/OnClose |
| XUiWindowGroup.EHasActionSetFor | enum |  | XUiWindowGroup.cs:6 | 7 | enum (4): Both, OnlyController, OnlyKeyboard, None |
