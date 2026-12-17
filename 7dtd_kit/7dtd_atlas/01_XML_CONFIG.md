# 01. XML-КОНФИГИ (`Config/`): что за файл, кто его грузит, какие в нём ключи

Здесь описан каждый XML из `Config/` (55 файлов). Для каждого: назначение, загрузчик (по таблице `WorldStaticData.xmlsToLoad`), флаги (startup — грузится при старте; send — рассылается клиентам с сервера; reload — разрешена горячая перезагрузка в игре), главные C#-классы с `файл:строка`, статистика тегов и **словарь свойств с частотой и классом, который их читает**.

Автогенерация: частоты посчитаны по `Config/*.xml` версии 3.50; колонка «читает» — `Class.PropConst`, если в коде есть константа `PropXxx = "Xxx"`, иначе классы, в чьём коде встречается такой строковый литерал (может быть неточно — проверяйте grep-ом).

**Общее для всех мод-патчей**: файл мода `Mods/<Мод>/Config/<имя>.xml` — это файл ПАТЧЕЙ (append/set/remove/…), а не замена. Операции: см. `00_ATLAS.md` §4.

## Сводная таблица

| Файл | Размер KB | Загрузчик (метод) | startup | → клиентам | hot-reload | Корень | Узлов |
|---|---|---|---|---|---|---|---|
| `Music.xml` | 18 | (не через xmlsToLoad) | | | | `root` | 238 |
| `XUi_Common/styles.xml` | 22 | `XUiFromXml.Load` |  | да |  | `styles` | 413 |
| `XUi_Common/templates.xml` | 78 | `XUiFromXml.Load` |  | да |  | `templates` | 383 |
| `XUi_InGame/styles.xml` | 1 | `XUiFromXml.Load` |  | да |  | `styles` | 2 |
| `XUi_InGame/templates.xml` | 107 | `XUiFromXml.Load` |  | да |  | `templates` | 708 |
| `XUi_InGame/windows.xml` | 466 | `XUiFromXml.Load` |  | да |  | `windows` | 3778 |
| `XUi_InGame/xui.xml` | 17 | `XUiFromXml.Load` |  | да |  | `xui` | 275 |
| `XUi_Menu/styles.xml` | 1 | (не через xmlsToLoad) | | | | `styles` | 6 |
| `XUi_Menu/templates.xml` | 74 | (не через xmlsToLoad) | | | | `templates` | 404 |
| `XUi_Menu/windows.xml` | 227 | (не через xmlsToLoad) | | | | `windows` | 1650 |
| `XUi_Menu/xui.xml` | 7 | (не через xmlsToLoad) | | | | `xui` | 133 |
| `archetypes.xml` | 17 | `LoadSDCSArchetypes` | да | да |  | `archetypes` | 131 |
| `biomes.xml` | 104 | `LoadBiomes` |  | да |  | `worldgeneration` | 1487 |
| `blockplaceholders.xml` | 168 | `BlockPlaceholdersFromXml.Load` |  | да |  | `blockplaceholders` | 2920 |
| `blocks.xml` | 3618 | `LoadBlocks` |  | да | да | `blocks` | 62215 |
| `buffs.xml` | 1013 | `BuffsFromXml.CreateBuffs` |  | да | да | `buffs` | 8972 |
| `challenges.xml` | 86 | `ChallengesFromXml.CreateChallenges` |  | да | да | `challenges` | 405 |
| `dialogs.xml` | 19 | `DialogFromXml.Load` |  | да |  | `dialogs` | 289 |
| `dmscontent.xml` | 8 | `DMSContentFromXml.Load` |  | да |  | `root` | 102 |
| `entityclasses.xml` | 406 | `EntityClassesFromXml.LoadMain` |  | да |  | `entity_classes` | 4901 |
| `entitygroups.xml` | 1035 | `EntityGroupsFromXml.LoadEntityGroups` |  | да |  | `entitygroups` | 28610 |
| `events.xml` | 2 | `EventsFromXml.Load` | да | да |  | `events` | 5 |
| `gameevents.xml` | 542 | `GameEventsFromXml.CreateGameEvents` |  | да | да | `gameevents` | 7791 |
| `gamestages.xml` | 301 | `GameStagesFromXml.Load` |  | нет |  | `gamestages` | 4640 |
| `item_modifiers.xml` | 158 | `LoadItemModifiers` |  | да | да | `item_modifiers` | 1887 |
| `items.xml` | 2124 | `LoadItems` |  | да | да | `items` | 28752 |
| `loadingscreen.xml` | 1 | `XUiC_LoadingScreen.LoadXml` | да | нет | да | `doc` | 47 |
| `loot.xml` | 502 | `LoadLoot` |  | да | да | `lootcontainers` | 7266 |
| `materials.xml` | 72 | `LoadMaterials` |  | да |  | `materials` | 1435 |
| `misc.xml` | 13 | `LoadMisc` |  | да | да | `iteminfo` | 109 |
| `nav_objects.xml` | 58 | `NavObjectClassesFromXml.Load` |  | да | да | `nav_object_classes` | 1042 |
| `npc.xml` | 3 | `LoadNpc` |  | да |  | `npc` | 31 |
| `painting.xml` | 30 | `BlockTexturesFromXML.CreateBlockTextures` |  | да |  | `paints` | 626 |
| `physicsbodies.xml` | 124 | `PhysicsBodiesFromXml.Load` |  | да |  | `bodies` | 2508 |
| `progression.xml` | 379 | `ProgressionFromXml.Load` |  | да | да | `progression` | 3189 |
| `qualityinfo.xml` | 1 | `QualityInfoFromXml.CreateQualityInfo` |  | да |  | `qualityinfo` | 8 |
| `quests.xml` | 158 | `QuestsFromXml.CreateQuests` |  | да |  | `quests` | 2261 |
| `recipes.xml` | 270 | `LoadRecipes` |  | да | да | `recipes` | 3494 |
| `rwgmixer.xml` | 30 | `WorldGenerationFromXml.Load` | да | нет |  | `rwgmixer` | 514 |
| `sandbox_overrides.xml` | 5 | `SandboxOverridesFromXml.CreateOverrides` | да | да |  | `sandbox_overrides` | 1 |
| `shapes.xml` | 1336 | `ShapesFromXml.LoadShapes` |  | да | да | `shapes` | 20591 |
| `signs.xml` | 65 | `SignDataManager.LoadDefaultLibrary` |  | нет |  | `signs` | 395 |
| `sounds.xml` | 1506 | `SoundsFromXml.CreateSounds` |  | да |  | `Sounds` | 29546 |
| `spawning.xml` | 25 | `LoadSpawning` |  | нет |  | `spawning` | 344 |
| `subtitles.xml` | 204 | `SoundsFromXml.LoadSubtitleXML` | да | нет |  | `Subtitles` | 1341 |
| `toolbelt.xml` | 1 | `ToolbeltFromXml.Load` |  | да |  | `toolbelt` | 3 |
| `traders.xml` | 65 | `LoadTraders` |  | да | да | `traders` | 1211 |
| `twitch.xml` | 439 | `TwitchActionsFromXml.CreateTwitchActions` |  | да | да | `twitch` | 7282 |
| `twitch_events.xml` | 22 | `TwitchActionsFromXml.CreateTwitchEvents` |  | да | да | `twitch_events` | 50 |
| `ui_display.xml` | 107 | `LoadUIDisplayInfo` |  | да | да | `ui_display_info` | 903 |
| `utilityai.xml` | 5 | `UAIFromXml.Load` |  | да |  | `utility_ai` | 75 |
| `vehicles.xml` | 32 | `VehiclesFromXml.Load` |  | да | да | `vehicles` | 569 |
| `videos.xml` | 1 | `VideoFromXML.CreateVideos` | да | нет |  | `Videos` | 1 |
| `weathersurvival.xml` | 1 | `LoadWeather` |  | да |  | `weathersurvival` | 2 |
| `worldglobal.xml` | 1 | `WorldGlobalFromXml.Load` |  | да | да | `worldglobal` | 16 |

Порядок загрузки (`xmlsToLoad`, важно для зависимостей): `events` → `materials` → `physicsbodies` → `painting` → `shapes` → `blocks` → `progression` → `buffs` → `misc` → `toolbelt` → `items` → `item_modifiers` → `entityclasses` → `qualityinfo` → `sounds` → `recipes` → `blockplaceholders` → `loot` → `entitygroups` → `utilityai` → `vehicles` → `rwgmixer` → `weathersurvival` → `archetypes` → `challenges` → `quests` → `traders` → `npc` → `dialogs` → `ui_display` → `nav_objects` → `gamestages` → `gameevents` → `twitch` → `twitch_events` → `dmscontent` → `XUi_Common/styles` → `XUi_Common/templates` → `XUi_InGame/styles` → `XUi_InGame/templates` → `XUi_InGame/windows` → `XUi_InGame/xui` → `biomes` → `worldglobal` → `spawning` → `loadingscreen` → `subtitles` → `videos` → `signs` → `sandbox_overrides`

Другие файлы `Config/`: `Localization.csv` (тексты, грузится `Localization.LoadPatchDictionaries`), `BlockUpdates.csv`, `OversizedConversionTargets.txt`, `Stealth.txt`, **`XML.txt`** (встроенная документация игры, см. ниже).

### XML.txt — оглавление по строкам (Config/XML.txt, 3145 строк, кодировка не UTF-8 — читать как latin-1/`grep -a`)

- строка 88: File: BLOCKS.XML
- строка 183: Use of "Extends" in blocks.xml:
- строка 353: Farming / Harvest yield of farmed crops.
- строка 387: Trees growing to variable sizes depending on the soil.
- строка 420: Upgrade and hit sounds
- строка 430: Upgrade and hit sounds from textures
- строка 444: Transparent / cutout meshes and frame blocks
- строка 457: Global UV for dummies (A16)
- строка 520: Blocks and light and plants.
- строка 538: Textures and the map.
- строка 548: Block default placement:  Place + HandleFace
- строка 555: Upgrading and downgrading to random block targets.
- строка 572: (A17) SortOrder / Sort Order on the Creative menu.
- строка 932: <property name="EconomicValue" value="xxx" />  (integer)
- строка 1015: File: LOOT.XML
- строка 1066: Optional attributes of a lootcontainer:
- строка 1116: File: ITEMS.XML
- строка 1207: UMA Slots
- строка 1347: Weather survival / temperature rebalance
- строка 1439: Items can be excluded from underwater use.
- строка 1564: (Weapon) Degradation rate:
- строка 1603: Ballistic weapons with bullet drop.
- строка 1636: File: RECIPES.XML
- строка 1661: File: PROGRESSION.XML
- строка 1702: File: BUFFS.XML
- строка 1771: Icons usable for buffs:
- строка 1979: File: BIOMES.XML
- строка 2006: Icons for blocks and items:
- строка 2018: Armor value templates:
- строка 2117: File: SOUNDS.XML
- строка 2155: File: ENTITYCLASSES.XML
- строка 2198: Wandering Hordes / Gamestage
- строка 2221: Imposters / Distant POI
- строка 2242: Sleepers
- строка 2395: (A17) ISS - Integrated Survival System
- строка 2399: (A17) Weapons / mods
- строка 2427: (A17) Computational order for generating damage:
- строка 2434: GENERAL computational order for determining effects and their magnitude, order of operations (OOO)
- строка 2510: (A17) Screen effects and particles
- строка 2682: <!-- Template for adding a new shape to main building blocks
- (без номера при поиске: «How armor works in A19», «(A17) Stealth», «(A17) Falling block…» — искать grep-ом по заголовку)


## `Music.xml`

Динамическая музыка (DynamicMusic).

- Корневой тег `root`; размер 18 KB; пример записей: LocationRoot
- Классы: `DynamicMusic`
- Заметки: Грузится не через xmlsToLoad, а подсистемой DynamicMusic.
- Теги (количество): `placement`×162, `instrument_ID`×54, `layer`×9, `configuration`×4, `threat_level`×3, `configurations`×2, `root`×1, `property`×1, `music_groups`×1, `group`×1
- Атрибуты по тегам:
  - `placement`: value(162), location(162)
  - `instrument_ID`: id(54), name(54), AudioSource(54), Volume(23)
  - `layer`: name(9), values(5)
  - `configuration`: id(4)
  - `threat_level`: name(3), tempo(1), sig-hi(1), sig-lo(1)
  - `group`: id(1), sample-rate(1), hyperbar-length(1)

**Словарь `<property name=…>` (1 имён; имя ×кол-во → читает)**

- `LocationRoot` ×1

## `XUi_Common/styles.xml`

XUi стили (общие для меню и игры).

- Загрузчик: `XUiFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `styles`; размер 22 KB; пример записей: listentry.background_old, listentry.background, listentry.border, outline
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `style_entry`×353, `style`×58, `styles`×1, `global`×1
- Атрибуты по тегам:
  - `style_entry`: name(353), value(353)
  - `style`: name(53), type(44)

## `XUi_Common/templates.xml`

XUi шаблоны (общие).

- Загрузчик: `XUiFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `templates`; размер 78 KB; пример записей: —
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `sprite`×103, `rect`×84, `label`×45, `button`×15, `boxbg`×11, `textfield`×10, `grid`×9, `texture`×8, `iconbutton`×7, `pager`×6, `gamepad_icon`×5, `panel`×5, `labeledbutton`×3, `table`×3, `window`×3, `fullscreencollider`×3, `boxshadow_new`×3, `simplebutton`×3
- Атрибуты по тегам:
  - `sprite`: name(99), depth(98), color(88), sprite(83), type(79), pos(51), pivot(49), fillcenter(48), width(40), height(37), globalopacitymod(24), foregroundlayer(22), style(19), visible(12)
  - `rect`: name(62), height(53), pos(50), depth(48), width(45), controller(29), visible(29), padding(12), gamepad_selectable(8), on_press(7), snap(7), enabled(6), use_selection_box(5), sound(5)
  - `label`: pos(43), pivot(37), depth(35), width(32), name(31), justify(31), font_size(30), text(26), height(24), text_key(23), color(18), upper_case(13), overflow(10), effect(9)
  - `button`: name(15), sprite(15), pos(13), pivot(13), depth(12), style(10), width(10), height(10), sound(10), tooltip_key(9), disabledcolor(7), visible(7), gamepad_selectable(6), defaultcolor(6)
  - `boxbg`: backcolor(11), bordercolor(10), bordersprite(9), depth(2), backsprite(2), globalopacitymod(2), borderleft(1), borderright(1), bordertop(1), borderbottom(1)
  - `textfield`: depth(10), pos(10), height(10), name(9), width(9), character_limit(6), validation(5), clear_button(4), backgroundcolor(3), active_text_color(2), on_hover(2), use_selection_box(2), enabled(2), tooltip_key(2)
  - `grid`: rows(9), pos(9), cell_height(9), repeat_content(9), arrangement(9), name(7), cols(7), cell_width(7), depth(4), width(4), height(2)
  - `texture`: depth(8), name(8), pos(8), width(8), height(8), on_drag(5), on_press(5), pivot(3), color(3), gamepad_selectable(1), visible(1)
  - `iconbutton`: width(7), height(7), tooltip_key(7), depth(6), pos(6), visible(6), name(6), sprite(6), color_default(4), sound_on_click(3), pivot(2), selectable(2), selected(2), color_hovered(2)
  - `pager`: pos(6), contents_parent(6), name(5), width(3), height(3), depth(1), show_max_page(1), separator(1), primary_pager(1)

## `XUi_InGame/styles.xml`

XUi стили игры.

- Загрузчик: `XUiFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `styles`; размер 0 KB; пример записей: —
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `styles`×1, `global`×1

## `XUi_InGame/templates.xml`

XUi шаблоны игры.

- Загрузчик: `XUiFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `templates`; размер 107 KB; пример записей: —
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `sprite`×320, `label`×156, `rect`×139, `button`×13, `filledsprite`×11, `texture`×7, `grid`×3, `textfield`×3, `gamepad_icon`×2, `challenge_entry`×2, `weather_challenge_entry`×2, `player_stats_entry`×2, `templates`×1, `recipe_entry`×1, `item_action_entry`×1, `skill_action_entry`×1, `ingredient_header`×1, `ingredient_row`×1
- Атрибуты по тегам:
  - `sprite`: depth(297), name(273), color(272), type(232), pos(227), height(216), sprite(208), width(207), fillcenter(102), visible(71), foregroundlayer(69), style(52), pivot(45), globalopacitymod(20)
  - `label`: depth(156), pos(154), text(140), font_size(137), justify(132), width(120), height(101), pivot(99), name(87), color(70), text_key(29), effect(23), visible(21), style(8)
  - `rect`: height(118), width(103), controller(74), pos(51), depth(50), style(49), name(37), sound(28), sound_play_on_hover(26), visible(23), disabled_font_color(17), enabled_font_color(15), disabled_color(14), row_color(10)
  - `button`: name(13), depth(13), sprite(13), pivot(12), sound(12), style(11), pos(10), color(6), tooltip(5), visible(3), use_selection_box(3), disabledcolor(3), width(2), height(2)
  - `filledsprite`: depth(11), name(11), color(11), type(11), width(9), fill(7), globalopacitymod(7), height(7), pos(7), fillcenter(4), sprite(3), visible(3), fillspritepad(2)
  - `texture`: depth(7), name(7), material(7), size(7), width(4), height(4), pos(4), pivot(4), globalopacitymod(4)
  - `grid`: depth(3), pos(3), cols(3), cell_width(3), cell_height(3), repeat_content(3), arrangement(3), name(2), rows(2), width(2), height(2), controller(2)
  - `textfield`: name(3), depth(3), pos(3), width(3), height(3), font_size(3), on_hover(3), character_limit(3), validation(3), pivot(1)
  - `gamepad_icon`: depth(2), name(2), size(2), pos(2), pivot(2), visible(1)
  - `challenge_entry`: name(1)

## `XUi_InGame/windows.xml`

XUi окна/HUD/инвентарь/крафт/тултипы игры: `<window name><…rect/sprite/label/…controller="…">`.

- Загрузчик: `XUiFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `windows`; размер 466 KB; пример записей: HUDLeftStatBars, windowTargetBar, windowEntering, windowDeathBar, windowGroupBars, HUDRightStatBars
- Классы: `XUiFromXml` (XUiFromXml.cs:12), `XUiWindowGroup` (XUiWindowGroup.cs:4), `XUiController` (XUiController.cs:8)
- Заметки: Привязки `{binding}` вычисляются в `GetBindingValueInternal` контроллера (см. 03_SUBSYSTEMS §UI). Патч мода лежит по тому же относительному пути: `Mods/<Мод>/Config/XUi_InGame/windows.xml` (XPath-операции как у остальных XML; проверено по XUi.PatchAndLoadXuiXml). Такой мод считается «config mod» (Mod.GameConfigMod).
- Теги (количество): `sprite`×985, `rect`×802, `label`×620, `grid`×188, `button`×142, `window`×133, `simplebutton`×124, `headerbg`×92, `textfield`×71, `category_icon_creative_filter`×60, `boxbg`×60, `sign_editor_cbx`×57, `togglebutton`×46, `player_stats_entry`×38, `combobox`×36, `pager`×34, `table`×22, `boxcaption`×21
- Атрибуты по тегам:
  - `sprite`: depth(902), name(759), color(743), sprite(673), type(633), pos(587), height(501), width(435), fillcenter(331), style(180), pivot(131), foregroundlayer(74), visible(62), globalopacitymod(51)
  - `rect`: height(590), pos(533), name(466), depth(451), width(333), visible(109), controller(107), padding(38), style(28), tab_key(19), clear_searchtext_on_open(10), on_scroll(9), disablefallthrough(9), selectable(9)
  - `label`: width(476), pos(374), text(365), depth(347), justify(334), text_key(317), height(267), font_size(241), name(167), pivot(141), color(139), style(134), overflow(113), force_input_style(102)
  - `grid`: cell_height(185), cell_width(179), rows(170), cols(164), pos(156), repeat_content(152), name(122), arrangement(117), depth(88), width(85), controller(80), height(60), visible(24), hide_inactive(16)
  - `button`: sprite(142), name(136), pivot(122), sound(113), pos(103), depth(102), style(101), tooltip_key(80), tooltip(47), defaultcolor(45), collider_scale(30), width(28), visible(27), height(27)
  - `window`: name(133), width(121), height(121), controller(114), cursor_area(106), panel(67), anchor(61), pos(52), depth(24), normal_color(10), style(4), hidden_entries_with_paging(4), visible(4), defaultcolor(2)
  - `simplebutton`: name(124), height(122), depth(119), width(117), caption_key(94), pos(65), font_size(52), parse_actions(32), visible(17), tooltip_key(14), enabled(11), caption(10), pivot(9), gamepad_selectable(6)
  - `headerbg`: globalopacitymod(1), backcolor(1)
  - `textfield`: name(71), width(71), height(71), depth(62), pos(61), character_limit(26), validation(21), clear_button(20), close_group_on_tab(18), search_field(16), virtual_keyboard_prompt(15), focus_on_open(10), open_vk_on_open(7), font_size(6)
  - `category_icon_creative_filter`: filtertype(60), filtertext(60), spritename(60), displayname_key(53), categoryname(5)

## `XUi_InGame/xui.xml`

Регистрация window groups/окон игры.

- Загрузчик: `XUiFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `xui`; размер 17 KB; пример записей: crafting, character, cosmetics, combine, workstation_campfire, workstation_forge
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `window`×187, `window_group`×87, `xui`×1
- Атрибуты по тегам:
  - `window`: name(187)
  - `window_group`: name(87), defaultselected(55), controller(31), close_compass_on_open(29), open_backpack_on_open(18), actionset(18), always_update(2), left_panel_valign_top(2)
  - `xui`: scale(1), stackpanel_scale(1)

## `XUi_Menu/styles.xml`

XUi стили главного меню.

- Корневой тег `styles`; размер 0 KB; пример записей: header.name, *
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `style`×2, `style_entry`×2, `styles`×1, `global`×1
- Атрибуты по тегам:
  - `style`: name(2), type(1)
  - `style_entry`: name(2), value(2)

## `XUi_Menu/templates.xml`

XUi шаблоны меню.

- Корневой тег `templates`; размер 74 KB; пример записей: headerbutton
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `rect`×107, `label`×87, `sprite`×71, `options_tabbutton`×11, `combobox`×10, `textfield`×9, `list_header_caption`×9, `list_header_column`×8, `options_combo`×6, `list_header_icon`×6, `labeledbutton`×5, `gamepad_icon`×5, `texture`×5, `grid`×4, `iconbutton`×4, `list_header_column_sortable`×4, `button`×3, `pagingheader_button`×2
- Атрибуты по тегам:
  - `rect`: pos(70), width(67), name(55), height(53), visible(40), depth(28), controller(28), padding(26), style(12), sound(10), on_doubleclick(6), disabled_font_color(6), enabled_font_color(6), display_names(4)
  - `label`: pivot(86), font_size(85), justify(76), color(73), depth(68), pos(65), name(65), text(61), height(48), width(39), text_key(25), visible(13), upper_case(12), style(12)
  - `sprite`: name(69), depth(64), sprite(51), color(50), type(47), pos(41), pivot(36), width(35), fillcenter(35), globalopacitymod(26), height(22), style(19), anchor_bottom(8), anchor_top(8)
  - `options_tabbutton`: name(10)
  - `combobox`: name(10), type(10), width(10), height(10), value_wrap(9), pos(8), value_min(7), value_max(7), localization_prefix(6), value_increment(6), format_string(6), tooltip_key(6), border_color(6), reverse_list(5)
  - `textfield`: name(9), depth(9), tooltip_key(9), bordercolor(8), pos(7), width(7), character_limit(6), on_scroll(6), validation(4), clear_button(4), height(2), password_field(2), pivot(1)
  - `list_header_caption`: name(9), text_key(9)
  - `list_header_column`: name(8)
  - `options_combo`: name_localization_prefix(6), tooltip_key(6), preview(6), applies_after(6), option_controller(6), prefname(6), apply_immediately(6), apply_defaults(6), pos(6), visible(6), enabled(6), value_wrap(6), localization_prefix(6), name(5)
  - `list_header_icon`: pos(6), name(6), sprite(6), on_hover(4), tooltip_key(4)

## `XUi_Menu/windows.xml`

XUi окна главного меню (патчи модов в Config/XUi_Menu/ не считаются config-модом).

- Корневой тег `windows`; размер 227 KB; пример записей: popupMenu, toolTip, saveIndicator, exitingGame, windowCharacterPreview, GamepadCallouts
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `rect`×401, `label`×204, `window`×64, `grid`×62, `labeledbutton`×62, `combobox`×59, `sprite`×55, `boxbg`×46, `options_combo_bool`×42, `options_combo_float`×41, `labeledglyphbutton`×38, `options_combo_intindex`×30, `scrollview`×29, `browsergameoptioncombined`×29, `gameoption`×28, `browsergameoptionsandbox`×26, `fullscreencollider`×23, `gamepad_icon`×23
- Атрибуты по тегам:
  - `rect`: height(211), name(208), pos(159), depth(107), width(107), controller(73), visible(65), padding(52), tab_key(33), on_scroll(33), gamepad_selectable(30), snap(30), anchor_bottom(18), anchor_top(18)
  - `label`: font_size(165), pos(153), justify(153), width(146), height(143), pivot(136), text_key(134), depth(133), color(118), style(80), name(73), text(66), tooltip_key(61), overflow(30)
  - `window`: name(64), anchor(63), width(61), height(61), pos(61), controller(56), depth(51), cursor_area(43), lock_navigation(16), prompt_sound(1), windows_to_open_globally(1), browse_sound(1), spawn_sound(1), actionset(1)
  - `grid`: cell_height(62), arrangement(60), cols(49), pos(42), repeat_content(41), rows(33), cell_width(28), name(17), depth(15), width(8), height(3), controller(2), visible(2), pivot(2)
  - `labeledbutton`: name(62), width(62), pos(60), caption_key(58), font_size(50), height(48), upper_case(46), depth(28), enabled(21), visible(12), caption(5), nav_down(3), platform(2), text(1)
  - `combobox`: name(59), width(59), height(59), type(59), pos(57), value_wrap(40), localization_prefix(35), border_color(21), font_size(12), tooltip_key(9), values(3), enabled(2), enabled_color(2), value_min(2)
  - `sprite`: color(54), sprite(53), name(48), depth(42), type(40), pos(36), height(34), width(33), fillcenter(30), pivot(20), globalopacitymod(16), visible(7), anchor_left(7), anchor_right(7)
  - `boxbg`: backcolor(43), bordersprite(43), bordercolor(43), depth(5), borderleft(1), borderright(1), bordertop(1), borderbottom(1), backsprite(1)
  - `options_combo_bool`: name_localization_prefix(42), name(42), prefname(42), localization_prefix(42), apply_defaults(9), apply_immediately(5), visible(5), enabled(3), applies_after(3), platform(3), width(2), invert(2), tooltip_key(1)
  - `options_combo_float`: name_localization_prefix(41), name(41), prefname(41), value_max(29), value_min(26), value_increment(16), apply_immediately(11), format_string(11), enabled(4), apply_defaults(4), visible(3), type(1), value_wrap(1)

## `XUi_Menu/xui.xml`

Регистрация window groups меню.

- Корневой тег `xui`; размер 7 KB; пример записей: toolTip, popupMenu, saveIndicator, exitingGame, customCharacterSystem, CalloutGroup
- Классы: `XUiFromXml` (XUiFromXml.cs:12)
- Теги (количество): `window`×70, `window_group`×62, `xui`×1
- Атрибуты по тегам:
  - `window`: name(70)
  - `window_group`: name(62), defaultselected(21), actionset(12), controller(7)
  - `xui`: scale(1), stackpanel_scale(1)

## `archetypes.xml`

SDCS-архетипы внешности персонажей (опционален).

- Загрузчик: `LoadSDCSArchetypes`; cleanup: `null`; startup=True, send_to_clients=True, hot_reload=False
- Корневой тег `archetypes`; размер 17 KB; пример записей: BaseMale, BaseFemale, Clark, Ricky Bobby, Hank, Jesse
- Классы: `SDCSArchetypesFromXml` (SDCSArchetypesFromXml.cs:5)
- Теги (количество): `equipment`×96, `archetype`×34, `archetypes`×1
- Атрибуты по тегам:
  - `equipment`: transform_name(96), prefab(96), excludes(96)
  - `archetype`: name(34), male(34), race(34), variant(34), eye_color(34), hair_color(32), hair(29), mustache(11), beard(8), chops(7)

## `biomes.xml`

Биомы, слои террейна, декорации, погода, частицы, звуки.

- Загрузчик: `LoadBiomes`; cleanup: `WorldBiomes.CleanupStatic`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `worldgeneration`; размер 104 KB; пример записей: —
- Классы: `LoadBiomes`, `BiomeDefinition` (BiomeDefinition.cs:6), `WorldBiomes` (WorldBiomes.cs:7)
- Заметки: XML.txt: 1979–2005.
- Теги (количество): `decoration`×691, `layer`×166, `CloudThickness`×59, `resource`×58, `weather`×55, `Temperature`×54, `Precipitation`×54, `Fog`×54, `Wind`×54, `decal`×48, `decorations`×38, `layers`×37, `spectrum`×36, `subbiome`×32, `blockontop`×14, `property`×10, `biomemap`×10, `biome`×6
- Атрибуты по тегам:
  - `decoration`: type(691), prob(691), blockname(588), rotatemax(457), name(103), checkresource(20), onslopes(20)
  - `layer`: depth(166), blockname(166)
  - `CloudThickness`: prob(35), range(33), min(26), max(26)
  - `resource`: blockname(58), prob(58), rwgGenerationType(58)
  - `weather`: name(54), prob(54), buff(24), duration(17), delay(5)
  - `Temperature`: range(45), min(9), max(9), prob(9)
  - `Precipitation`: range(28), min(26), max(26), prob(25)
  - `Fog`: range(28), min(26), max(26), prob(25)
  - `Wind`: range(28), min(26), max(26), prob(25)
  - `decal`: texture(48), face(48), prob(48)

**Словарь `<property name=…>` (6 имён; имя ×кол-во → читает)**

- `Spectrum` ×2
- `Temperature` ×2 → WeatherManager
- `AmbientSound` ×2
- `ParticleEffect` ×2
- `class=Foggy` ×1
- `class=Rainy` ×1

## `blockplaceholders.xml`

Плейсхолдеры блоков: случайный/биомный выбор реального блока при генерации (terrStoneHelper и т.п.).

- Загрузчик: `BlockPlaceholdersFromXml.Load`; cleanup: `BlockPlaceholderMap.Cleanup`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `blockplaceholders`; размер 168 KB; пример записей: terrStoneHelper, terrOreStoneIronRandom, terrOreStoneLeadRandom, terrOreStoneCoalRandom, terrOreStonePotassiumRandom, terrOreStoneOilRandom
- Классы: `BlockPlaceholdersFromXml` (BlockPlaceholdersFromXml.cs:5), `BlockPlaceholderMap` (BlockPlaceholderMap.cs:6)
- Теги (количество): `block`×2453, `placeholder`×466, `blockplaceholders`×1
- Атрибуты по тегам:
  - `block`: name(2453), prob(1731), biome(192), randomrotation(180), sandboxoption(24), questtag(8)
  - `placeholder`: name(466)

## `blocks.xml`

Блоки. `<block name="...">` + `<property>`; `Class` → `Block*`, `Shape` → `BlockShape*`, `Place` → `BlockPlacement*`, `Material` → materials.xml, `Extends`, `<drop event=… name=… count prob …>`, `<effect_group>` (для блоков с эффектами), `<property class="Composite">`-фичи → TEFeature*. Самый большой файл (3.6 МБ).

- Загрузчик: `LoadBlocks`; cleanup: `CleanupBlocks`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `blocks`; размер 3618 KB; пример записей: air, terrStone, terrainFiller, terrainFillerAdaptive, terrBedrock, terrDirt
- Классы: `Block` (Block.cs:8), `BlocksFromXml` (BlocksFromXml.cs:8), `BlockValue` (BlockValue.cs:4), `MaterialBlock` (MaterialBlock.cs:3), `BlockShape` (BlockShape.cs:4)
- Заметки: XML.txt: 88–1015 (самая подробная часть, включая Extends 183, UV 457, Place 548, Sort order 572). Блоки получают числовой id при загрузке; id↔name маппинг хранится в сейвах (Block.nameIdMapping), поэтому удаление/переупорядочивание блоков ломает старые сохранения. Reload в игре разрешён.
- Теги (количество): `property`×51721, `block`×6643, `drop`×3624, `dropextendsoff`×226, `blocks`×1
- Атрибуты по тегам:
  - `block`: name(6643), param1(11), shapes(9), hide_helper_in_creative(1)
  - `drop`: event(3624), count(3624), name(3108), tag(1835), prob(794), tool_category(501), stick_chance(465)
  - `blocks`: defaultDescriptionKey(1)

**Словарь `<property name=…>` (330 имён; имя ×кол-во → читает)**

- `SortOrder2` ×6368 → Block.PropCreativeSort2
- `Extends` ×5907 → BlocksFromXml, ShapesFromXml, ItemModificationsFromXml
- `CustomIconTint` ×3749 → Block.PropCustomIconTint
- `CustomIcon` ×3442 → Block.PropCustomIcon
- `TintColor` ×3320 → Block.PropTintColor
- `Model` ×3299 → BlockShapeModelEntity, BlocksFromXml, BlockLight
- `CreativeMode` ×2888 → Block.PropCreativeMode
- `FilterTags` ×1249 → Block.PropFilterTag
- `SortOrder1` ×1242 → Block.PropCreativeSort1
- `ModelOffset` ×987 → BlockShapeModelEntity, BlockShapeNew, BlockShapeInfo
- `Material` ×861 → ProfilerCaptureUtils, BlocksFromXml, ShapesFromXml
- `Shape` ×859 → BlocksFromXml, PropNameConsts, BlockNode
- `MultiBlockDim` ×823 → Block.PropMultiBlockDim
- `WaterFlow` ×795 → WaterClippingUtils.PropWaterFlow
- `class=CompositeFeatures` ×738
- `DescriptionKey` ×680 → Block.PropDescriptionKey
- `ItemTypeIcon` ×655 → Block.PropItemTypeIcon
- `Class` ×643 → EntityClass.PropClass, WorldCreationData.PropWorldEnvironment_Class
- `DowngradeBlock` ×524 → Block.PropDowngradeBlock
- `Tags` ×518 → Block.PropTag
- `class=TEFeatureStorage` ×450
- `LootList` ×449 → EntityClass.PropLootList, TEFeatureStorage.PropLootList
- `Place` ×442 → BlocksFromXml
- `DisplayType` ×425 → Block.PropDisplayType
- `Collide` ×418 → BlocksFromXml
- `class=RepairItems` ×391
- `DisplayInfo` ×379 → Block
- `ImposterExchange` ×367 → Block, ShapesFromXml, TextureLabels
- `EconomicValue` ×364 → Block.PropEconomicValue
- `MaxDamage` ×318 → Block.PropMaxDamage
- `Group` ×317 → Block.PropGroupName
- `IsTerrainDecoration` ×307 → Block.PropIsTerrainDecoration
- `StabilitySupport` ×301 → BlocksFromXml, MaterialsFromXml, XUiM_ItemStack
- `Path` ×292 → BlocksFromXml
- `Texture` ×254 → ProfilerCaptureUtils, NGuiWdwDebugPanels, ShapesFromXml
- `IndexName` ×225 → Block.PropIndexName
- `LightOpacity` ×198 → Block.PropLightOpacity
- `ImposterDontBlock` ×179 → Block
- `class=TEFeatureCanvas` ×178
- `resourceForgedIron` ×171
- `SoundPickup` ×159 → Block.PropSoundPickup
- `SoundPlace` ×159 → Block.PropSoundPlace
- `class=TEFeatureDoor` ×157
- `Stacknumber` ×126 → BlocksFromXml, ItemModificationsFromXml, ItemClassesFromXml
- `resourceWood` ×118
- `OnlySimpleRotations` ×111 → Block
- `HandleFace` ×105 → Block
- `PassThroughDamage` ×102 → Block
- `DowngradeFX` ×101 → Block
- `SellableToTrader` ×99 → Block.PropSellableToTrader
- `OpenSound` ×97 → TEFeatureCombine.PropOpenSound, TEFeatureDoor.PropOpenSound
- `CloseSound` ×97 → TEFeatureCombine.PropCloseSound, TEFeatureDoor.PropCloseSound
- `OversizedBounds` ×96 → Block.PropOversizedBounds
- `BlockTag` ×95 → BlocksFromXml
- `UseGlobalUV` ×94 → ShapesFromXml, TextureLabels
- `BigDecorationRadius` ×88 → Block.PropBigDecorationRadius
- `GndAlign` ×87 → Block.PropGndAlign
- `MeshDamage` ×84 → BlockShapeModelEntity.PropDamagedMesh
- `class=TEFeatureLockable` ×83
- `AllowAllRotations` ×81 → Block.PropAllowAllRotations
- `ExplosionAffected` ×80 → Block.PropExplosionAffected
- `ShowModelOnFall` ×80 → Block.PropShowModelOnFall
- `ImposterExclude` ×77 → Block
- `StartDamage` ×72 → Block.PropStartDamage
- `class=UpgradeBlock` ×70
- `ToBlock` ×70 → Block.PropUpgradeBlockToBlock
- `LODCullScale` ×67 → BlockShapeModelEntity
- `SelectAlternates` ×66 → Block, ShapesFromXml
- `PlaceAltBlockValue` ×66 → Block.PropPlaceAltBlockValue
- `PlacementDistance` ×64 → Block.PropPlacementDistance
- `ItemCount` ×63 → Block.PropUpgradeBlockItemCount
- `CanDecorateOnSlopes` ×63 → Block.PropCanDecorateOnSlopes
- `DestroyFX` ×63 → Block
- `Item` ×62 → ItemActionRepair, Explosion, ExplosionDamageArea
- `UpgradeHitCount` ×62 → ItemActionRepair
- `resourceScrapIron` ×57
- `class=PlantGrowing` ×57
- `class=Explosion` ×57
- `resourceElectricParts` ×56
- `ParticleIndex` ×56 → ExplosionData.PropParticleIndex
- `EconomicBundleSize` ×54 → Block.PropEconomicBundleSize
- `UnlockedBy` ×51 → Block.PropUnlockedBy
- `ParticleOnDeath` ×50 → Block.PropParticleOnDeath
- `class=TEFeatureExplodable` ×49
- `FuelValue` ×48 → Block.PropFuelValue
- `Next` ×46 → BlockPlantGrowing.PropNext
- `TakeDelay` ×46 → BlockInfo.PropTakeDelay, BlockCollector.PropTakeDelay
- `Stage2Health` ×43 → Block.PropStage2Health
- `ParticleName` ×41 → BlockParticle
- `ParticleOffset` ×41 → BlockParticle
- `Mesh` ×40 → EntityClass.PropMesh
- `Weight` ×38 → Block.PropWeight
- `StartSound` ×38 → BlockHazard.PropStartSound, EntitySpawnerClass.PropStartSound
- `StopSound` ×38 → BlockHazard.PropStopSound
- `class=RepairItemsMeshDamage` ×38
- `UpgradeSound` ×37 → Block
- `DamageBuffs` ×36 → BlockHazard.PropDamageBuffs
- `DamageOffset` ×36 → BlockHazard.PropDamageOffset
- `DamageSize` ×36 → BlockHazard.PropDamageSize
- `SecondaryBuffs` ×36 → BlockHazard.PropSecondaryBuffs
- `SecondaryOffset` ×36 → BlockHazard.PropSecondaryOffset
- `SecondarySize` ×36 → BlockHazard.PropSecondarySize
- `TerrainAlignment` ×35 → Block.PropTerrainAlignment
- `IsDecoration` ×33 → Block.PropIsDecoration
- `EntityDamage` ×32 → ExplosionData.PropEntityDamage
- `MapColor` ×31 → Block.PropMapColor
- `resourceScrapPolymers` ×31
- `resourceMechanicalParts` ×31
- `resourceForgedSteel` ×29
- `VehicleHitScale` ×29 → Block.PropVehicleHitScale
- `BlockDamage` ×28 → ExplosionData.PropBlockDamage
- `RadiusBlocks` ×28 → ExplosionData.PropRadiusBlocks
- `CanMobsSpawnOn` ×27 → Block.PropCanMobsSpawnOn
- `RadiusEntities` ×27 → ExplosionData.PropRadiusEntities
- `TraderStageTemplate` ×26 → Block.PropTraderStageTemplate
- `AllowedRotations` ×25 → Block
- `CanPlayersSpawnOn` ×24 → Block.PropCanPlayersSpawnOn
- `Light` ×23 → BlocksFromXml, RenderTextureSystem
- `IsReplaceRandom` ×23 → Block.PropIsReplaceRandom
- `resourceCloth` ×22
- `CanPickup` ×22 → Block.PropCanPickup
- `FertileLevel` ×22 → BlockPlantGrowing.PropFertileLevel
- `SpawnGroup` ×22 → BlockSleeper.PropSpawnGroup
- `IgnoreLightsOff` ×20 → BlockLight
- `DestroyOnEvent` ×19 → BlockGameEvent.PropDestroyOnEvent
- `ActivationDistance` ×16 → Block.PropActivationDistance
- `LockedSound` ×16 → TEFeatureDoor.PropLockedSound
- `RequiredPower` ×14 → BlockPowered, PowerConsumerSingle, PowerConsumer
- `TriggerDelay` ×14 → BlockMine.PropTriggerDelay, BlockTrapDoor.PropTriggerDelay
- `TriggerSound` ×14 → BlockMine.PropTriggerSound, BlockTrapDoor.PropTriggerSound
- `PlaceAsRandomRotation` ×14 → Block
- `TriggeredEvent` ×14 → BlockGameEvent.PropOnTriggeredEvent
- `resourceScrapBrass` ×12
- `Pose` ×12 → BlockSleeper.PropPose
- `resourceCobblestones` ×11
- `FallDamage` ×11 → Block.PropFallDamage
- `LootStageMod` ×11 → TEFeatureStorage.PropLootStageMod
- `LootStageBonus` ×11 → TEFeatureStorage.PropLootStageBonus
- `resourceMetalPipe` ×11
- `HeatMapStrength` ×11 → Block.PropHeatMapStrength
- `HeatMapTime` ×11
- `ActiveRadiusEffects` ×10 → Block.PropRadiusEffect
- `TerrainIndex` ×9 → BlocksFromXml
- `UiBackgroundTexture` ×9 → Block
- `class=TEFeatureSignable` ×9
- `FontSize` ×9 → TEFeatureSignable
- `LineCount` ×9 → TEFeatureSignable
- `LineWidth` ×9 → TEFeatureSignable
- `LineSpacing` ×9 → TEFeatureSignable
- `ActivateSound` ×9 → BlockActivateSingle.PropActivateSound, BlockActivateSwitch.PropActivateSound
- `Damage` ×9 → Block.PropDamage
- `TraderID` ×9 → BlockVendingMachine.PropTraderID
- `IsTemporaryBlock` ×9 → Block.PropIsTemporaryBlock
- `NoScrapping` ×8 → Block.PropNoScrapping
- `class=TEFeatureLockPickable` ×8
- `LockPickTime` ×8 → TEFeatureLockPickable.PropLockPickTime
- `LockPickItem` ×8 → TEFeatureLockPickable.PropLockPickItem
- `LockPickBreakChance` ×8 → TEFeatureLockPickable.PropLockPickBreakChance
- `Censor` ×8 → EntityClass.PropCensor
- `HeatMapFrequency` ×8
- `DamageType` ×8 → BlockDamage.PropDamageType, ExplosionData.PropDamageType
- `LookIdentity` ×8 → BlockSleeper.PropLookIdentity
- `LPHardnessScale` ×7 → Block.PropLPScale
- `resourceClayLump` ×7
- `SingleUse` ×7 → BlockActivateSwitch.PropSingleUse
- `BuffsWhenWalkedOn` ×7 → Block.PropBuffsWhenWalkedOn
- `WorkstationIcon` ×7 → WorkstationData
- `Count` ×6 → Block.PropCount
- `HarvestOverdamage` ×6 → Block.PropHarvestOverdamage
- `class=Workstation` ×6
- `Modules` ×6 → TileEntityWorkstation
- `CanBlocksReplace` ×6 → Block.PropCanBlocksReplace
- `resourceConcreteMix` ×5
- `BurstFireRate` ×5 → TileEntityPoweredRangedTrap, AutoTurretFireController, DroneWeapons
- `AmmoItem` ×5 → BlockRanged, AutoTurretFireController, BlockLauncher
- `HonkOpenType` ×5 → TEFeatureDoor.PropHonkOpenType
- `LightLevelGrow` ×5 → BlockPlantGrowing.PropLightLevelGrow
- `LightLevelStay` ×5 → BlockPlantGrowing.PropLightLevelStay
- `IsPlant` ×4 → Block.PropIsPlant
- `resourceLeather` ×4
- `IsQuestLoot` ×4 → TEFeatureStorage.PropIsQuestLoot
- `ActivatedAnimBool` ×4 → BlockActivateSingle.PropActivatedAnimBool
- `ActivatedAnimTrigger` ×4 → BlockActivateSingle.PropActivatedAnimTrigger
- `ActivatedAnimState` ×4 → BlockActivateSingle.PropActivatedAnimState
- `resourceYuccaFibers` ×4
- `CraftIcon` ×4 → WorkstationData
- `CraftActionName` ×4 → WorkstationData
- `CraftSound` ×4 → WorkstationData
- `CraftCompleteSound` ×4 → WorkstationData
- `ImposterExcludeAndStop` ×4 → Block
- `Damage_received` ×4 → BlockPoweredTrap.PropDamageReceived, ElectricWireController.PropDamageReceived
- `FallOver` ×4 → BlockModelTree
- `ActivateEvent` ×4 → EntityClass.PropOnActivateEvent, BlockGameEvent.PropOnActivateEvent
- `resourceCrushedSand` ×3
- `GrowthRate` ×3 → BlockPlantGrowing.PropGrowthRate
- `IsRandom` ×3 → BlockPlantGrowing.PropIsRandom
- `IsDistantDecoration` ×3 → Block.PropDistantDecoration
- `SlotItem` ×3 → BlockPowerSource
- `MaxPower` ×3 → PowerGenerator, PowerBatteryBank
- `OutputPerStack` ×3 → PowerSource, BlockPowerSource
- `Buff` ×3 → ExplosionData.PropBuff
- `MaxDistance` ×3 → MotionSensorController, AutoTurretFireController, DroneWeapons
- `RaySpread` ×3 → AutoTurretFireController, DroneWeapons, MachineGunWeapon
- `BurstRoundCount` ×3 → AutoTurretFireController, DroneWeapons, MachineGunWeapon
- `OvershootTime` ×3 → AutoTurretFireController, MiniTurretFireController
- `ParticlesMuzzleFire` ×3 → AutoTurretFireController, MiniTurretFireController, ItemActionData
- `FireSound` ×3 → AutoTurretFireController, MiniTurretFireController
- `InfoType` ×3 → BlockInfo.PropInfoType
- `RuntimeSwitch` ×3 → BlockLight, BlockPoweredLight
- `CollectorType` ×3 → BlockCollector.PropCollectorType
- `ItemIconBackdrop` ×3 → BlockCollector.PropItemIconBackdrop
- `ItemBackgroundColor` ×3 → BlockCollector.PropItemBackgroundColor
- `LootLabelKey` ×3 → BlockCollector.PropLootLabelKey
- `RestrictSubmergedPlacement` ×3 → BlocksFromXml
- `FuelTypes` ×3 → BlockCollector.PropFuelTypes
- `OutputTypes` ×3 → BlockCollector.PropOutputTypes
- `Outputs` ×3 → BlockCollector.PropOutputs
- `ModTransformEnableNames` ×3 → BlockCollector.PropModTransformEnableNames
- `ModTypes` ×3 → BlockCollector.PropModTypes
- `RequiredMods` ×3 → BlockCollector.PropRequiredMods
- `RequiredModsOnly` ×3 → BlockCollector.PropRequiredModsOnly
- `EmptyText` ×3 → BlockCollector.PropEmptyText
- `HasItem1Text` ×3 → BlockCollector.PropHasItem1Text
- `HasItem2Text` ×3 → BlockCollector.PropHasItem2Text
- `FuelTitleText` ×3 → BlockCollector.PropFuelTitleText
- `FuelTitleSprite` ×3 → BlockCollector.PropFuelTitleSprite
- `FuelTitleSpriteAtlas` ×3 → BlockCollector.PropFuelTitleSpriteAtlas
- `FuelTypesSprites` ×3 → BlockCollector.PropFuelTypesSprites
- `CraftingAreaRecipes` ×3 → XUiM_Recipes
- `resourceSpring` ×3
- `SoundHitAdditional` ×3 → Block.PropSoundHitAdditional
- `StabilityIgnore` ×3 → BlocksFromXml
- `DisableCover` ×3 → Block.PropDisableCover
- `glassBulletproofBlockVariantHelper` ×2
- `resourceRockSmall` ×2
- `MeltTimePerUnit` ×2 → ItemClass.PropMeltTimePerUnit
- `YawRange` ×2 → MotionSensorController, AutoTurretFireController, MiniTurretFireController
- `PitchRange` ×2 → MotionSensorController, AutoTurretFireController, MiniTurretFireController
- `PlaySound` ×2 → BlockLauncher, BlockSpeaker
- `DamageReceived` ×2 → ElectricWireController, SpinningBladeTrapBladeController
- `RunningSound` ×2 → BlockCollector.PropRunningSound
- `class=DamageBonus` ×2
- `wood` ×2
- `earth` ×2
- `stone` ×2 → StepSound
- `metal` ×2 → EntityVehicle, JunkSledgeFireController, SpinningBladeTrapBladeController
- `ModTransformDisableNames` ×2 → BlockCollector.PropModTransformDisableNames
- `OutputGridHeight` ×2 → BlockCollector.PropOutputGridHeight
- `WaterClipPlane` ×2 → WaterClippingUtils.PropWaterClipPlane
- `DropMeshfile` ×2 → ItemModificationsFromXml, ItemClassesFromXml
- `MirrorSibling` ×2 → Block, ShapesFromXml
- `CopyPaintOnDowngrade` ×2 → Block
- `DowngradeEvent` ×2 → Block.PropBlockDowngradeEvent
- `DestroyedEvent` ×2 → Block.PropBlockDestroyedEvent
- `ActivateTime` ×2 → BlockGameEvent.PropActivateTime, BlockQuestActivate.PropActivateTime
- `ExcludeWalkType` ×2 → BlockSleeper.PropExcludeWalkType
- `resourceSnowBall` ×1
- `class=TEFeatureLandClaim` ×1
- `class=TEFeatureAreaRepair` ×1
- `resourcePaper` ×1
- `Powered` ×1
- `MaxFuel` ×1 → PowerGenerator
- `OutputPerFuel` ×1 → PowerGenerator
- `InputPerTick` ×1 → PowerBatteryBank
- `ChargePerInput` ×1 → PowerBatteryBank
- `OutputPerCharge` ×1 → PowerBatteryBank
- `TriggerType` ×1
- `PoweredType` ×1 → BlockPowered
- `BuffChance` ×1 → ItemActionData, Parser
- `EndSound` ×1 → PowerConsumer
- `ShowTargeting` ×1 → TileEntityPoweredRangedTrap
- `BreakingPercentage` ×1 → ElectricWireController, SpinningBladeTrapController
- `BrokenPercentage` ×1 → ElectricWireController, SpinningBladeTrapBladeController, BlockElectricWire
- `ImpactSound` ×1 → SpinningBladeTrapBladeController
- `RunningSoundBreaking` ×1 → BlockBladeTrap, SpinningBladeTrapController
- `RunningSoundBroken` ×1 → BlockBladeTrap, SpinningBladeTrapController
- `TurnSpeed` ×1 → AutoTurretYawLerp, AutoTurretPitchLerp
- `CooldownTime` ×1 → AutoTurretFireController, DroneWeapons, MachineGunWeapon
- `FallAsleepTime` ×1 → MotionSensorController, AutoTurretFireController, MiniTurretFireController
- `WakeUpTime` ×1 → AutoTurretFireController, MiniTurretFireController
- `head` ×1 → ItemAction, CharacterConstructUtils, AvatarZombieController
- `glass` ×1 → RenderDisplacedCube
- `TargetingSound` ×1 → AutoTurretFireController, MiniTurretFireController
- `IdleSound` ×1 → AutoTurretFireController
- `OverheatSound` ×1 → AutoTurretFireController, MiniTurretFireController
- `WakeUpSound` ×1 → AutoTurretFireController, MiniTurretFireController
- `IgnoreKeystoneOverlay` ×1 → Block.PropIgnoreKeystoneOverlay
- `RayCount` ×1 → AutoTurretFireController, DroneWeapons, MachineGunWeapon
- `resourceCoal` ×1
- `SymType` ×1 → BlockShapeModelEntity
- `ShapeMinBB` ×1 → BlocksFromXml
- `Density` ×1 → BlocksFromXml
- `CloseEvent` ×1 → BlockCollector.PropCloseEvent
- `CatalystTypes` ×1 → BlockCollector.PropCatalystTypes
- `CatalystMultiplier` ×1 → BlockCollector.PropCatalystMultiplier
- `CatalystRequirements` ×1 → BlockCollector.PropCatalystRequirements
- `CatalystConvert` ×1 → BlockCollector.PropCatalystConvert
- `CatalystGridHeight` ×1 → BlockCollector.PropCatalystGridHeight
- `CatalystTitleText` ×1 → BlockCollector.PropCatalystTitleText
- `CatalystTitleSprite` ×1 → BlockCollector.PropCatalystTitleSprite
- `CatalystTitleSpriteAtlas` ×1 → BlockCollector.PropCatalystTitleSpriteAtlas
- `CatalystTypesSprites` ×1 → BlockCollector.PropCatalystTypesSprites
- `FuelGridHeight` ×1 → BlockCollector.PropFuelGridHeight
- `InputMaterials` ×1 → TileEntityWorkstation
- `ToolNames` ×1 → BlockWorkstation
- `class=TEFeatureCombine` ×1
- `CombineCompleteSound` ×1 → TEFeatureCombine.PropCombineCompleteSound
- `class=TEFeaturePickup` ×1
- `WorkstationWindow` ×1 → WorkstationData
- `IsDrawBridge` ×1 → TEFeatureDoor.PropIsDrawBridge
- `water` ×1 → BlockLiquidSource, MinEventActionModifyStats, MinEventActionModifyStat
- `LockPickDowngradeBlock` ×1 → TEFeatureLockPickable.PropLockpickDowngradeBlock
- `IsJammed` ×1 → TEFeatureStorage.PropIsJammed
- `SlopeMax` ×1 → Block.PropSlopeMax
- `CraftingIngredientTime` ×1 → ItemClass.PropCraftTimeValue
- `ValidQuestTags` ×1 → BlockQuestActivate.PropQuestTags
- `SpawnMode` ×1 → BlockSleeper.PropSpawnMode
- `SpawnClass` ×1 → BlockSpawnEntity
- `StabilityFull` ×1 → BlocksFromXml
- `RefundOnUnload` ×1 → Block.PropRefundOnUnload
- `SendDamageUpdate` ×1 → BlockGameEvent.PropSendDamageUpdate
- `IgnoreHeatMap` ×1 → ExplosionData.PropIgnoreHeatMap
- `NoImmunity` ×1 → BlockMine.PropNoImmunity
- `DamageEvent` ×1 → BlockGameEvent.PropOnDamageEvent
- `CustomCommandName1` ×1
- `CustomCommandIcon1` ×1
- `CustomCommandEvent1` ×1
- `CustomCommandName2` ×1
- `CustomCommandIcon2` ×1
- `CustomCommandEvent2` ×1

## `buffs.xml`

Баффы/дебаффы. `<buff name icon … >` с `<duration>`, `<stack_type>`, `<display_value>`, `<effect_group>` (passive_effect, triggered_effect), `<update_rate>`, `<tags>` и т.д.

- Загрузчик: `BuffsFromXml.CreateBuffs`; cleanup: `BuffManager.Cleanup`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `buffs`; размер 1013 KB; пример записей: testBuff, buffClickMe, god, buffShowAIDisabled, buffShowAnimationDisabled, buffShowDetachCameraEnabled
- Классы: `BuffClass` (BuffClass.cs:5), `BuffsFromXml` (BuffsFromXml.cs:6), `BuffManager` (BuffManager.cs:1), `BuffValue` (BuffValue.cs:4), `EntityBuffs` (EntityBuffs.cs:7)
- Заметки: XML.txt: 1702–1978 (buffs), иконки 1771. Баффы живут на сущности (EntityBuffs); эффекты бафа попадают в `EffectManager.GetValue` как последний источник (после прогрессии/снаряжения). Reload в игре разрешён (BuffsFromXml.Reload).
- Теги (количество): `triggered_effect`×3246, `requirement`×1722, `effect_group`×1171, `passive_effect`×881, `buff`×484, `stack_type`×411, `duration`×398, `display_value`×239, `damage_type`×105, `display_value_format`×87, `display_value_key`×67, `tags`×62, `update_rate`×55, `requirement_group`×40, `damage_source`×3, `buffs`×1
- Атрибуты по тегам:
  - `triggered_effect`: trigger(3246), action(3246), cvar(1708), value(1401), operation(1400), buff(879), sound(209), play_in_head(127), effect_name(93), intensity(93), fade(89), particle(86), parent_transform(82), stat(52)
  - `effect_group`: name(183)
  - `passive_effect`: name(881), operation(881), value(881), tags(319), duration(237), level(3)
  - `buff`: name(484), icon(388), name_key(370), description_key(307), icon_color(304), hidden(126), tooltip_key(92), remove_on_death(73), icon_blink(55), description(12), showonhud(11), required_game_stat(5), allow_in_editor(1)
  - `stack_type`: value(411)
  - `duration`: value(398)
  - `display_value`: value(239)
  - `damage_type`: value(105)
  - `display_value_format`: value(87)
  - `display_value_key`: value(67)

## `challenges.xml`

Челленджи (задания-ачивки): категории, группы, `<challenge name><objective type=…>`, награды.

- Загрузчик: `ChallengesFromXml.CreateChallenges`; cleanup: `CleanupChallenges`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `challenges`; размер 86 KB; пример записей: Basics, Advanced, Biome Progression, Twitch, Basics, Homesteading
- Классы: `Challenge` (Challenges/Challenge.cs:11), `ChallengesFromXml` (ChallengesFromXml.cs:7)
- Заметки: Эффекты челленджей участвуют в EffectManager.GetValue.
- Теги (количество): `objective`×202, `challenge`×175, `challenge_group`×19, `challenge_category`×4, `effect_group`×2, `passive_effect`×2, `challenges`×1
- Атрибуты по тегам:
  - `objective`: type(202), count(186), item(98), block_tag(30), entity_tags(24), target_name_key(24), entity_names(22), biome(20), block(16), track_distance(14), override_tracker_index(13), killer_has_bufftag(12), objective_type(10), debuff(8)
  - `challenge`: name(175), title_key(175), icon(175), group(175), short_description_key(175), description_key(175), reward_text_key(128), reward_event(128), harvest_required(44), hint(21), prerequisite_hint(7), redeem_always(2)
  - `challenge_group`: category(19), name(19), title_key(19), reward_text_key(19), reward_event(16), hidden_by(15), link_challenges(8), objective_text_key(4), is_intro(1)
  - `challenge_category`: name(4), title_key(4), icon(4), show_type(2), display_key(1)
  - `passive_effect`: name(2), operation(2), value(2)
  - `challenges`: default_reward(1), default_reward_text_key(1)

## `dialogs.xml`

Диалоги NPC: `<dialog><statement><response_entry/>` + действия/требования (DialogAction*/DialogRequirement*).

- Загрузчик: `DialogFromXml.Load`; cleanup: `Dialog.Cleanup`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `dialogs`; размер 19 KB; пример записей: trader, traderTest, junkDrone
- Классы: `Dialog` (Dialog.cs:3), `DialogFromXml` (DialogFromXml.cs:5)
- Теги (количество): `response_entry`×84, `response`×57, `quest_entry`×54, `requirement`×46, `statement`×27, `action`×17, `dialog`×3, `dialogs`×1
- Атрибуты по тегам:
  - `response_entry`: id(84), uniqueid(30)
  - `response`: id(57), text(57), nextstatementid(38)
  - `quest_entry`: listindex(54), tier(42), type(12), id(7)
  - `statement`: id(27), text(27), nextstatementid(18)
  - `action`: type(17), id(17)
  - `dialog`: id(3), startstatementid(3)

## `dmscontent.xml`

Контент Dynamic Mesh System.

- Загрузчик: `DMSContentFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `root`; размер 8 KB; пример записей: —
- Классы: `DMSContentFromXml` (DMSContentFromXml.cs:7)
- Теги (количество): `layer`×75, `configuration`×13, `content`×7, `section`×4, `root`×1, `contents`×1, `configurations`×1
- Атрибуты по тегам:
  - `layer`: key(57), value(53), name(18), num(18), contentType(18), clipAdapterType(18), loopOnly(6), lo(4), hi(4)
  - `configuration`: type(13), sections(13)
  - `content`: type(7), name(7), source(7), section(7), path(7)
  - `section`: name(4), samples(4), source(4)

## `entityclasses.xml`

Сущности (зомби, животные, игроки, транспорт, дроны, ловушки). `<entity_class name Extends?>` + `<property>`: `Class`, `ModelType`, `Mesh`, `AITask-N`, `AITarget-N`, `LootListOnDeath`, `LootDropProb`, `SoundXxx`, `<effect_group>`, `<drop event name count prob>`.

- Загрузчик: `EntityClassesFromXml.LoadMain`; cleanup: `EntityClass.Cleanup`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `entity_classes`; размер 406 KB; пример записей: radiated, charged, infernal, playerMale
- Классы: `EntityClass` (EntityClass.cs:6), `EntityClassesFromXml` (EntityClassesFromXml.cs:6), `EntityFactory` (EntityFactory.cs:6), `EntityAlive` (EntityAlive.cs:13), `EAIManager` (EAIManager.cs:7)
- Заметки: XML.txt: 2155–2433 (спавн/сон/ИИ). Свойства читаются в `EntityClass.Init` (ключи Prop*) и в самой сущности (EntityAlive.CopyPropertiesFromEntityClass).
- Теги (количество): `property`×3910, `entity_class`×293, `passive_effect`×268, `effect_group`×170, `triggered_effect`×115, `drop`×111, `requirement`×24, `color`×3, `item`×3, `entity_classes`×1, `replace_properties`×1, `replace_passive_effect`×1, `array`×1
- Атрибуты по тегам:
  - `entity_class`: name(293), extends(259)
  - `passive_effect`: name(268), operation(268), value(268), tags(62), invert_tag_check(2), match_all_tags(1)
  - `effect_group`: name(161)
  - `triggered_effect`: trigger(115), action(115), target(72), cvar(66), operation(62), value(62), buff(45), particle(4), parent_transform(2)
  - `drop`: event(111), name(111), count(111), tag(92), tool_category(19)
  - `color`: name(3), value(3)
  - `item`: type(3), max(3)

**Словарь `<property name=…>` (322 имён; имя ×кол-во → читает)**

- `UserSpawnType` ×238 → EntityClass.PropUserSpawnType
- `Mesh` ×195 → EntityClass.PropMesh
- `Tags` ×188 → EntityClass.PropTags
- `ExperienceGain` ×152 → EntityClass.PropExperienceGain
- `PreviousTier` ×143 → EntityClass.PropPreviousTierZombie
- `HandItem` ×120 → EntityClass.PropHandItem
- `LootDropProb` ×95 → EntityClass.PropLootDropProb
- `LootList` ×95 → EntityClass.PropLootList
- `PainResistPerHit` ×82 → EntityClass.PropPainResistPerHit
- `MatColor` ×79 → EntityClass.PropMatColor
- `MoveSpeedAggro` ×78 → EntityClass.PropMoveSpeedAggro
- `LootDropEntityClass` ×78 → EntityClass.PropLootDropEntityClass
- `DismemberMultiplierHead` ×71 → EntityClass.PropDismemberMultiplierHead
- `DismemberMultiplierLegs` ×71 → EntityClass.PropDismemberMultiplierLegs
- `DismemberMultiplierArms` ×67 → EntityClass.PropDismemberMultiplierArms
- `ModelType` ×63 → EntityClass.PropModelType
- `Prefab` ×56 → EntityClass.PropPrefab
- `MoveSpeedPattern` ×50 → EntityClass.PropMoveSpeedPattern
- `SoundHurt` ×48 → EntityClass.PropSoundHurt
- `SoundDeath` ×48 → EntityClass.PropSoundDeath
- `Mass` ×45 → EntityClass.PropMass
- `SoundRandom` ×44 → EntityClass.PropSoundRandom
- `SoundAlert` ×41 → EntityClass.PropSoundAlert
- `SoundAttack` ×40 → EntityClass.PropSoundAttack
- `Class` ×39 → EntityClass.PropClass
- `SoundSense` ×38 → EntityClass.PropSoundSense
- `AltMats` ×38 → EntityClass.PropAltMats
- `WalkType` ×37 → EntityClass.PropWalkType
- `DismemberTag_L_HeadGore` ×37 → DismembermentManager
- `JumpMaxDistance` ×37 → EntityClass.PropJumpMaxDistance
- `DismemberTag_L_LeftUpperArmGore` ×36 → DismembermentManager
- `DismemberTag_L_LeftLowerArmGore` ×36 → DismembermentManager
- `DismemberTag_L_RightUpperArmGore` ×36 → DismembermentManager
- `DismemberTag_L_RightLowerArmGore` ×36 → DismembermentManager
- `DismemberTag_L_LeftUpperLegGore` ×35 → DismembermentManager
- `DismemberTag_L_LeftLowerLegGore` ×35 → DismembermentManager
- `DismemberTag_L_RightUpperLegGore` ×35 → DismembermentManager
- `DismemberTag_L_RightLowerLegGore` ×35 → DismembermentManager
- `SoundStepType` ×35 → EntityClass.PropSoundStepType
- `Faction` ×33 → EntityAlive
- `IsEnemyEntity` ×32 → EntityClass.PropIsEnemyEntity
- `RootMotion` ×32 → EntityClass.PropRootMotion
- `HasDeathAnim` ×31 → EntityClass.PropHasDeathAnim
- `Censor` ×31 → EntityClass.PropCensor
- `Parent` ×30 → EntityClass.PropParent
- `NavObject` ×29 → EntityClass.PropNavObject
- `SizeScale` ×28 → EntityClass.PropSizeScale
- `TimeStayAfterDeath` ×27 → EntityClass.PropTimeStayAfterDeath
- `PhysicsBody` ×25 → EntityClass.PropPhysicsBody
- `MoveSpeed` ×21 → EntityClass.PropMoveSpeed
- `MapIcon` ×18 → EntityClass.PropMapIcon
- `AvatarController` ×17 → EntityClass.PropAvatarController
- `HasRagdoll` ×17 → EntityClass.PropHasRagdoll
- `PrefabCombined` ×17 → EntityClass.PropPrefabCombined
- `SurfaceCategory` ×16 → ItemActionAttack.PropSurfaceCategory
- `TrackerIcon` ×16 → EntityClass.PropTrackerIcon
- `DanceType` ×16 → EntityClass.PropDanceType
- `AIPathCostScale` ×15 → EntityClass.PropAIPathCostScale
- `AITask-1` ×15
- `Weight` ×14 → EntityClass.PropWeight
- `MoveSpeedPanic` ×14 → EntityClass.PropMoveSpeedPanic
- `DeadBodyHitPoints` ×14 → EntityClass
- `class=Explosion` ×13
- `AITarget-1` ×13
- `EntityFlags` ×12 → EntityClass.PropEntityFlags
- `SightRange` ×12 → EntityClass.PropSightRange
- `AITask` ×11 → EAIManager
- `ParticleIndex` ×11 → ExplosionData.PropParticleIndex
- `RotateToGround` ×11 → EntityClass.PropRotateToGround
- `AITask-2` ×11
- `AITask-3` ×11
- `AITask-4` ×11
- `BlockDamage` ×10 → ExplosionData.PropBlockDamage
- `EntityDamage` ×10 → ExplosionData.PropEntityDamage
- `SoundGiveUp` ×10 → EntityClass.PropSoundGiveUp
- `MaxTurnSpeed` ×9 → EntityClass.PropMaxTurnSpeed
- `RadiusBlocks` ×9 → ExplosionData.PropRadiusBlocks
- `RadiusEntities` ×9 → ExplosionData.PropRadiusEntities
- `AITarget-2` ×9
- `AITarget-3` ×9
- `AITarget-4` ×9
- `ParticleOnDeath` ×8 → EntityClass.PropParticleOnDeath
- `LookAtAngle` ×8 → EntityClass.PropLookAtAngle
- `AITask-5` ×8
- `NPCID` ×8 → EntityClass.PropNPCID
- `AINoiseSeekDist` ×7 → EntityClass.PropAINoiseSeekDist
- `AITask-6` ×7
- `AITask-7` ×7
- `IgnoreTrigger` ×7 → EntitySpawnerClass.PropIgnoreTrigger
- `EntityType` ×6 → EntityClass.PropEntityType
- `CanClimbLadders` ×6 → EntityClass.PropCanClimbLadders
- `Immunity` ×6 → EntityClass.PropImmunity
- `AISeeOffset` ×6 → EntityClass.PropAISeeOffset
- `RagdollOnDeathChance` ×5 → EntityClass.PropRagdollOnDeathChance
- `MaxViewAngle` ×5 → EntityClass.PropMaxViewAngle
- `AITask-8` ×5
- `LegsExplosionDamageMultiplier` ×4 → EntityClass.PropLegsExplosionDamageMultiplier
- `ArmsExplosionDamageMultiplier` ×4 → EntityClass.PropArmsExplosionDamageMultiplier
- `HeadExplosionDamageMultiplier` ×4 → EntityClass.PropHeadExplosionDamageMultiplier
- `ChestExplosionDamageMultiplier` ×4 → EntityClass.PropChestExplosionDamageMultiplier
- `SoundRandomTime` ×4 → EntityClass.PropSoundRandomTime
- `AIFeralSense` ×4 → EntityClass.PropAIFeralSense
- `AITarget` ×4 → EAIManager
- `LegCrawlerThreshold` ×4 → EntityClass.PropLegCrawlerThreshold
- `KnockdownProneDamageThreshold` ×4 → EntityClass.PropKnockdownProneDamageThreshold
- `KnockdownKneelDamageThreshold` ×4 → EntityClass.PropKnockdownKneelDamageThreshold
- `SwimSpeed` ×4 → EntityClass.PropSwimSpeed
- `SwimStrokeRate` ×4 → EntityClass.PropSwimStrokeRate
- `SightLightThreshold` ×4 → EntityClass.PropSightLightThreshold
- `CanBigHead` ×4 → EntityClass.PropCanBigHead
- `AITarget-5` ×4
- `PushFactor` ×3 → EntityClass.PropPushFactor
- `SoundHurtSmall` ×3 → EntityClass.PropSoundHurtSmall
- `SoundStamina` ×3 → EntityClass.PropSoundStamina
- `SoundDrownPain` ×3 → EntityClass.PropSoundDrownPain
- `SoundWaterSurface` ×3 → EntityClass.PropSoundWaterSurface
- `SoundDrownDeath` ×3 → EntityClass.PropSoundDrownDeath
- `SoundJump` ×3 → EntityClass.PropSoundJump
- `SoundLandSoft` ×3
- `SoundLandHard` ×3
- `SoundPlayerLandThump` ×3 → EntityClass.PropSoundPlayerLandThump
- `CompassIcon` ×3 → EntityClass.PropCompassIcon
- `CompassUpIcon` ×3 → EntityClass.PropCompassUpIcon
- `CompassDownIcon` ×3 → EntityClass.PropCompassDownIcon
- `SoundAlertTime` ×3 → EntityClass.PropSoundAlertTime
- `AttackTimeoutDay` ×3 → EntityClass.PropAttackTimeoutDay
- `AttackTimeoutNight` ×3 → EntityClass.PropAttackTimeoutNight
- `SleeperNoiseToSense` ×3 → EntityClass.PropSleeperNoiseToSense
- `SleeperNoiseToSenseSoundChance` ×3 → EntityClass.PropSleeperNoiseToSenseSoundChance
- `SleeperNoiseToWake` ×3 → EntityClass.PropSleeperNoiseToWake
- `SleeperSightToSenseMin` ×3 → EntityClass.PropSleeperSightToSenseMin
- `SleeperSightToSenseMax` ×3 → EntityClass.PropSleeperSightToSenseMax
- `SleeperSightToWakeMin` ×3 → EntityClass.PropSleeperSightToWakeMin
- `SleeperSightToWakeMax` ×3 → EntityClass.PropSleeperSightToWakeMax
- `NavObjectHeadOffset` ×3 → EntityClass.PropNavObjectHeadOffset
- `RightHandJointName` ×3 → EntityClass.PropRightHandJointName
- `LegCrippleThreshold` ×3
- `JumpDelay` ×3 → EntityClass.PropJumpDelay
- `SwimOffset` ×3 → EntityClass.PropSwimOffset
- `MaxDistance` ×3 → MotionSensorController, AutoTurretFireController, DroneWeapons
- `RaySpread` ×3 → AutoTurretFireController, DroneWeapons, MachineGunWeapon
- `BurstRoundCount` ×3 → AutoTurretFireController, DroneWeapons, MachineGunWeapon
- `BurstFireRate` ×3 → TileEntityPoweredRangedTrap, AutoTurretFireController, DroneWeapons
- `CooldownTime` ×3 → AutoTurretFireController, DroneWeapons, MachineGunWeapon
- `ScoreAdded` ×3 → EntityHomerunGoal
- `CrouchYOffsetFP` ×2 → EntityClass.PropCrouchYOffsetFP
- `IsMale` ×2 → EntityClass.PropIsMale
- `Buffs` ×2 → EntityClass.PropBuffs
- `CrouchType` ×2 → EntityClass.PropCrouchType
- `SoundSleeperSense` ×2 → EntityClass.PropSoundSleeperSense
- `SoundSleeperBackToSleep` ×2 → EntityClass.PropSoundSleeperSnore
- `Ragdoll` ×2 → EModelSDCS
- `KnockdownProneStunDuration` ×2 → EntityClass.PropKnockdownProneStunDuration
- `KnockdownProneRefillRate` ×2 → EntityClass.PropKnockdownProneRefillRate
- `KnockdownKneelStunDuration` ×2 → EntityClass.PropKnockdownKneelStunDuration
- `KnockdownKneelRefillRate` ×2 → EntityClass.PropKnockdownKneelRefillRate
- `HandItemCrawler` ×2 → EntityClass.PropHandItemCrawler
- `MoveSpeedRand` ×2 → EntityClass.PropMoveSpeedRand
- `SoundExplodeWarn` ×2 → EntityClass.PropSoundExplodeWarn
- `class=DamageBonus` ×2
- `earth` ×2
- `ExplodeHealthThreshold` ×2 → EntityClass.PropExplodeHealthThreshold
- `IsAnimalEntity` ×2 → EntityClass.PropIsAnimalEntity
- `AIGroupCircle` ×2 → EntityClass.PropAIGroupCircle
- `WakeUpTime` ×2 → AutoTurretFireController, MiniTurretFireController
- `FallAsleepTime` ×2 → MotionSensorController, AutoTurretFireController, MiniTurretFireController
- `YawRange` ×2 → MotionSensorController, AutoTurretFireController, MiniTurretFireController
- `PitchRange` ×2 → MotionSensorController, AutoTurretFireController, MiniTurretFireController
- `TurnSpeed` ×2 → AutoTurretYawLerp, AutoTurretPitchLerp
- `OvershootTime` ×2 → AutoTurretFireController, MiniTurretFireController
- `MaxOwnerDistance` ×2
- `TargetingSound` ×2 → AutoTurretFireController, MiniTurretFireController
- `OverheatSound` ×2 → AutoTurretFireController, MiniTurretFireController
- `WakeUpSound` ×2 → AutoTurretFireController, MiniTurretFireController
- `FireSound` ×2 → AutoTurretFireController, MiniTurretFireController
- `ParticlesMuzzleFire` ×2 → AutoTurretFireController, MiniTurretFireController, ItemActionData
- `Size` ×2 → NguiWdwTerrainEditor, EntityHomerunGoal
- `chargedMoveSpeedPattern` ×1
- `infernalMoveSpeedPattern` ×1
- `xpSlim01` ×1
- `xpSlim02` ×1
- `xpSlim03` ×1
- `xpSlim04` ×1
- `xpNormal01` ×1
- `xpNormal02` ×1
- `xpNormal03` ×1
- `xpStrong00` ×1
- `xpStrong01` ×1
- `xpStrong02` ×1
- `xpStrong03` ×1
- `xpSlimFeral01` ×1
- `xpSlimFeral02` ×1
- `xpSlimFeral03` ×1
- `xpNormalFeral01` ×1
- `xpNormalFeral02` ×1
- `xpNormalFeral03` ×1
- `xpStrongFeral00` ×1
- `xpStrongFeral01` ×1
- `xpStrongFeral02` ×1
- `xpStrongFeral03` ×1
- `xpSlimRadiated01` ×1
- `xpSlimRadiated02` ×1
- `xpSlimRadiated03` ×1
- `xpNormalRadiated01` ×1
- `xpNormalRadiated02` ×1
- `xpNormalRadiated03` ×1
- `xpStrongRadiated01` ×1
- `xpStrongRadiated02` ×1
- `xpStrongRadiated03` ×1
- `xpSlimCharged01` ×1
- `xpSlimCharged02` ×1
- `xpSlimCharged03` ×1
- `xpNormalCharged01` ×1
- `xpNormalCharged02` ×1
- `xpNormalCharged03` ×1
- `xpStrongCharged01` ×1
- `xpStrongCharged02` ×1
- `xpStrongCharged03` ×1
- `xpSlimInfernal01` ×1
- `xpSlimInfernal02` ×1
- `xpSlimInfernal03` ×1
- `xpNormalInfernal01` ×1
- `xpNormalInfernal02` ×1
- `xpNormalInfernal03` ×1
- `xpStrongInfernal01` ×1
- `xpStrongInfernal02` ×1
- `xpStrongInfernal03` ×1
- `xpStrongInfernal04` ×1
- `healthSlim` ×1
- `healthSlimFeral` ×1
- `healthSlimRadiated` ×1
- `healthSlimCharged` ×1
- `healthSlimInfernal` ×1
- `healthNormal` ×1
- `healthNormalFeral` ×1
- `healthNormalRadiated` ×1
- `healthNormalCharged` ×1
- `healthNormalInfernal` ×1
- `healthUtilityWorker` ×1
- `healthUtilityWorkerFeral` ×1
- `healthUtilityWorkerRadiated` ×1
- `healthUtilityWorkerCharged` ×1
- `healthUtilityWorkerInfernal` ×1
- `healthSturdy` ×1
- `healthSturdyFeral` ×1
- `healthSturdyRadiated` ×1
- `healthSturdyCharged` ×1
- `healthSturdyInfernal` ×1
- `healthTough` ×1
- `healthToughFeral` ×1
- `healthToughRadiated` ×1
- `healthToughCharged` ×1
- `healthToughInfernal` ×1
- `healthBrute` ×1
- `healthBruteFeral` ×1
- `healthBruteRadiated` ×1
- `healthBruteCharged` ×1
- `healthBruteInfernal` ×1
- `healthStrong` ×1
- `healthStrongFeral` ×1
- `healthStrongRadiated` ×1
- `healthStrongCharged` ×1
- `healthStrongInfernal` ×1
- `healthFit` ×1
- `healthFitFeral` ×1
- `healthFitRadiated` ×1
- `healthFitCharged` ×1
- `healthFitInfernal` ×1
- `healthWightFeral` ×1
- `healthWightRadiated` ×1
- `healthWightCharged` ×1
- `healthWightInfernal` ×1
- `healthScreamer` ×1
- `healthScreamerFeral` ×1
- `healthScreamerRadiated` ×1
- `healthScreamerCharged` ×1
- `healthScreamerInfernal` ×1
- `healthDemo` ×1
- `healthCrawler` ×1
- `healthCrawlerFeral` ×1
- `LocalAvatarController` ×1 → EntityClass.PropLocalAvatarController
- `DropInventoryBlock` ×1 → EntityClass.PropDropInventoryBlock
- `class=ItemsOnEnterGame` ×1
- `GameModeSurvival` ×1
- `GameModeSurvivalSP` ×1
- `GameModeSurvivalMP` ×1
- `MaxBagSize` ×1 → EntityClass.PropMaxBagSize
- `class=FallLandBehavior` ×1
- `1None` ×1
- `1Land` ×1
- `1LandLow` ×1
- `1Stumble` ×1
- `LowLand` ×1
- `LowStumble` ×1
- `MidStumble` ×1
- `MidStumbleAndRage` ×1
- `MidLandHard` ×1
- `MidLandHardAndRage` ×1
- `HighStumbleAndRage` ×1
- `class=DestroyBlockBehavior` ×1
- `None` ×1 → AvatarZombieController, InControlExtensions, AvatarBanditController
- `Stumble` ×1
- `LegCrippleScale` ×1 → EntityClass.PropLegCrippleScale
- `SoundSpawn` ×1 → EntityClass.PropSoundSpawn
- `CanClimbVertical` ×1 → EntityClass.PropCanClimbVertical
- `StompsSpikes` ×1 → EntityClass.PropStompsSpikes
- `ExplodeDelay` ×1 → EntityClass.PropExplodeDelay
- `SoundTick` ×1 → EntityClass.PropSoundTick
- `SoundDistressed` ×1 → EntityClass.PropSoundDistressed
- `PickupItem` ×1 → EntityClass.PropPickupItem
- `PickupStressCVar` ×1 → EntityClass.PropPickupStressCvar
- `PickupStressBuff` ×1 → EntityClass.PropPickupStressBuff
- `AITask-9` ×1
- `MoveSpeedNight` ×1 → EntityClass.PropMoveSpeedNight
- `MaxHealth` ×1 → EntityClass.PropMaxHealth
- `SoundParachuteOpen` ×1
- `SoundLanding` ×1 → EntityClass.PropSoundLand
- `HideInSpawnMenu` ×1 → EntityClass.PropHideInSpawnMenu
- `RayCount` ×1 → AutoTurretFireController, DroneWeapons, MachineGunWeapon
- `IdleSound` ×1 → AutoTurretFireController
- `Archetype` ×1 → EntityClass.PropArchetype
- `IsMoving` ×1 → EntityHomerunGoal, AvatarController

## `entitygroups.xml`

Группы сущностей для спавнеров (`<entitygroup name><e n prob>`), используются spawning.xml, gamestages.xml, квестами, game events.

- Загрузчик: `EntityGroupsFromXml.LoadEntityGroups`; cleanup: `EntityGroups.Cleanup`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `entitygroups`; размер 1035 KB; пример записей: ZombiesAll, ZombiesNight, ZombiesDowntown, ZombiesForestDowntown, ZombiesForestDowntownNight, ZombiesBurntForest
- Классы: `EntityGroupsFromXml` (EntityGroupsFromXml.cs:7), `EntityGroups` (EntityGroups.cs:3)
- Теги (количество): `e`×26734, `entitygroup`×1875, `entitygroups`×1
- Атрибуты по тегам:
  - `e`: n(26734), p(9596)
  - `entitygroup`: name(1875)

## `events.xml`

Календарные события (Хэллоуин и т.п.): имя, base_date, смещения.

- Загрузчик: `EventsFromXml.Load`; cleanup: `EventsFromXml.Cleanup`; startup=True, send_to_clients=True, hot_reload=False
- Корневой тег `events`; размер 2 KB; пример записей: easter, christmas, halloween, thanksgiving
- Классы: `EventsFromXml` (EventsFromXml.cs:7)
- Заметки: Подробное описание атрибутов — комментарий в начале файла.
- Теги (количество): `event`×4, `events`×1
- Атрибуты по тегам:
  - `event`: name(4), base_date(2), start_offset(2), start_date(2), duration(2), end_offset(1), end_date(1)

## `gameevents.xml`

Game events: последовательности действий (`<action_sequence name><action class=…>`) — используются Twitch, квестами, консолью `gameevent`.

- Загрузчик: `GameEventsFromXml.CreateGameEvents`; cleanup: `CleanupGameEvents`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `gameevents`; размер 542 KB; пример записей: twitch_actions, twitch_votes, admin, poi, game_first_spawn, game_on_death_none
- Классы: `GameEventManager` (GameEventManager.cs:8), `GameEventActionSequence` (GameEventActionSequence.cs:6), `GameEventsFromXml` (GameEventsFromXml.cs:9)
- Заметки: Действия: `GameEvent.SequenceActions.Action*` (см. 02_REGISTRIES §X).
- Теги (количество): `property`×3145, `variable`×2774, `action_sequence`×896, `action`×818, `requirement`×130, `loop`×14, `decision`×7, `category`×4, `wait`×2, `gameevents`×1
- Атрибуты по тегам:
  - `variable`: name(2774), value(2774)
  - `action_sequence`: name(896), template(675)
  - `action`: class(818)
  - `loop`: class(14)
  - `decision`: class(7)
  - `category`: name(4), display_name(4), icon(4)
  - `wait`: class(2)
  - `gameevents`: max_entities(1)

**Словарь `<property name=…>` (197 имён; имя ×кол-во → читает)**

- `phase` ×594 → BaseQuestAction.PropPhase, BaseObjective.PropPhase
- `target_group` ×230 → RequirementGroupLiveCount.PropTargetGroup, ActionRespawnEntity.PropTargetGroup
- `sound` ×213 → ActionPlaySound.PropSound, ActionBeltTooltip.PropSound
- `category` ×117 → QuestClass.PropCategory, GameEventActionSequence.PropCategory
- `buff_name` ×93 → RequirementHasBuff.PropBuffName, ActionAddBuff.PropBuffName
- `operation` ×90 → BaseOperationLootEntryRequirement.PropOperation, BaseOperationRequirement.PropOperation
- `action_type` ×81 → GameEventActionSequence.PropActionType
- `time` ×78 → ObjectiveTime.PropTime, ActionTwitchStartCooldown.PropTime
- `group_name` ×74 → QuestClass.PropGroupName, ActionAddClosestEntityToGroup.PropGroupName
- `spawn_count` ×74 → ActionBaseSpawn.PropSpawnCount
- `entity_names` ×73 → ObjectiveEntityKill.PropEntityNames, ActionBaseSpawn.PropEntityNames
- `max_distance` ×63 → RequirementNearbyEntities.PropMaxDistance, ActionAddClosestEntityToGroup.PropMaxDistance
- `inside_head` ×60 → ActionPlaySound.PropInsideHead
- `allow_user_trigger` ×54 → GameEventActionSequence.PropAllowUserTrigger
- `safe_spawn` ×47 → ActionGetNearbyPoint.PropSpawnInSafe, ActionBaseSpawn.PropSpawnInSafe
- `air_spawn` ×43 → ActionGetNearbyPoint.PropSpawnInAir, ActionBaseSpawn.PropSpawnInAir
- `spawn_type` ×43 → ActionBaseSpawn.PropSpawnType
- `game_stage` ×37 → RequirementGamestage.PropGamestage
- `invert` ×35 → BaseRequirement.PropInvert, BaseTwitchRequirement.PropInvert
- `value` ×32 → BaseQuestAction.PropValue, BaseReward.PropValue
- `add_to_group` ×32 → ActionRespawnEntity.PropAddToGroup, ActionRespawnEntities.PropAddToGroup
- `target_type` ×28 → GameEventActionSequence.PropTargetType, ActionGetNearbyPoint.PropTargetType
- `allow_while_dead` ×28 → GameEventActionSequence.PropAllowWhileDead
- `min_distance` ×25 → ActionGetNearbyPoint.PropMinDistance, ActionRandomTeleport.PropMinDistance
- `quest` ×22 → RewardQuest.PropQuest, RequirementOnQuest.PropQuest
- `entity_tags` ×22 → RequirementHasEntityTag.PropTag, RequirementHasSpawnedEntities.PropTag
- `notify` ×21 → ActionAddQuest.PropNotify
- `min_offset` ×21 → ActionBaseBlockAction.PropMinOffset
- `max_offset` ×21 → ActionBaseBlockAction.PropMaxOffset
- `twitch_negative` ×21 → ActionAddClosestEntityToGroup.PropTwitchNegative, ActionAddPartyToGroup.PropTwitchNegative
- `refund_inactivity` ×20 → GameEventActionSequence.PropRefundInactivity
- `stat` ×18 → ActionModifyEntityStat.PropStat
- `screen_effect` ×18 → ActionSetScreenEffect.PropScreenEffect
- `intensity` ×18 → ActionSetScreenEffect.PropIntensity
- `fade_time` ×18 → ActionSetScreenEffect.PropFadeTime
- `speed_percent` ×17 → ActionRageZombies.PropSpeedPercent
- `add_buffs` ×17 → ActionSpawnEntity.PropAddBuffs
- `delay` ×17 → BaseQuestAction.PropDelay, ActionRespawnEntity.PropDelay
- `duration` ×17 → ActionSetEventFlag.PropDuration, ActionAddBuff.PropDuration
- `text` ×15 → ActionAddChatMessage.PropText, ActionTwitchSendChannelMessage.PropText
- `items_location` ×15 → ActionBaseItemAction.PropItemLocation, ActionSetItemSlots.PropItemLocation
- `ignore_multiplier` ×15 → ActionBaseSpawn.PropIgnoreSpawnMultiplier
- `party_addition` ×13 → ActionBaseSpawn.PropPartyAddition
- `check_already_exists` ×12 → ActionPauseBuff.PropCheckAlreadyExists, ActionAddBuff.PropCheckAlreadyExists
- `block_to` ×12 → ActionBlockReplace.PropBlockTo
- `buff_tags` ×12 → RequirementHasBuffByTag.PropBuffTags, ActionPauseBuff.PropBuffTags
- `block_tags` ×11 → ActionFillArea.PropBlockTags, ActionExplodeTarget.PropBlockTags
- `safe_allowed` ×11 → ActionBaseBlockAction.PropSafeAllowed
- `cvar` ×10 → QuestActionSetCVar.PropCVar, RequirementCVar.PropCvar
- `event_flag` ×10 → ActionSetEventFlag.PropEventFlag
- `enable` ×10 → ActionSetEventFlag.PropEnable
- `target_position` ×9 → ActionTeleport.PropTargetPosition
- `var_name` ×9 → RequirementVarString.PropVarName, RequirementVarFloat.PropVarName
- `min_loop_count` ×9
- `max_loop_count` ×9
- `removes_buff` ×8 → ActionAddBuff.PropRemovesBuff, ActionAddRandomBuff.PropRemovesBuff
- `xp_amount` ×8 → ActionAddXPDeficit.PropXPAmount, ActionAddXP.PropXPAmount
- `min_max` ×8 → RequirementRandomRoll.PropMinMax
- `entity_group` ×8 → ActionBaseSpawn.PropEntityGroup
- `is_aggressive` ×8 → ActionBaseSpawn.PropIsAggressive
- `can_disable` ×8 → ActionPlaySound.PropCanDisable
- `target_is_owner` ×8 → RequirementNearbyEntities.PropTargetIsOwner, ActionAddClosestEntityToGroup.PropTargetIsOwner
- `allow_terrain` ×7 → ActionBaseBlockAction.PropAllowTerrain
- `new_name` ×7 → ActionDestroySafeZone.PropNewName, ActionBaseContainersAction.PropNewName
- `phase_on_despawn` ×7 → ActionWaitForDead.PropPhaseOnDespawn
- `offset_type` ×7 → ActionTeleport.PropOffsetType
- `is_percent` ×6 → ActionAddItemDurability.PropIsPercent, ActionModifyEntityStat.PropIsPercent
- `added_items` ×6 → ActionAddItems.PropAddItems
- `added_item_counts` ×6 → ActionAddItems.PropAddItemCounts
- `count` ×6 → ObjectiveCraft.PropCount, ObjectiveStatAwarded.PropNeededCount
- `amount` ×6 → ActionTwitchAddPoints.PropAmount, ActionAddItemDurability.PropAmount
- `time_preset` ×6 → ActionTimeChange.PropTimePreset
- `phase_on_complete` ×6 → BaseAction.PropPhaseOnComplete
- `spacing` ×6 → ActionBaseBlockAction.PropSpacing
- `random_chance` ×6 → ActionBaseBlockAction.PropRandomChance
- `time_alive` ×6 → ActionBlockReplaceAttack.PropTimeAlive
- `option` ×5 → RequirementSandboxFloat.PropSandboxOption, RequirementSandboxInt.PropSandboxOption
- `behind_player` ×5 → ActionPlaySound.PropBehindPlayer
- `clear_position_on_complete` ×5 → ActionBaseSpawn.PropClearPositionOnComplete
- `minion_group_name` ×5 → ActionSetupBossGroup.PropMinionGroupName
- `boss_group_name` ×5 → ActionSetupBossGroup.PropBossGroupName
- `boss_icon1` ×5 → ActionSetupBossGroup.PropBossIcon1
- `objective_type` ×5 → ActionTwitchChallengeAction.PropObjectiveType
- `objective_param` ×5 → ActionTwitchChallengeAction.PropObjectiveParam
- `inner_offset` ×5 → ActionBaseBlockAction.PropInnerOffset
- `remove_sound` ×5 → ActionBlockReplaceAttack.PropRemoveSound
- `weather_group` ×5 → ActionSetWeather.PropWeatherGroup
- `exclude_tags` ×4 → ActionRemoveDeathBuffs.PropExcludeTags, ActionBaseBlockAction.PropExcludeTags
- `reset_skills` ×4 → ActionResetPlayerData.PropResetSkills
- `reset_books` ×4 → ActionResetPlayerData.PropRemoveBooks
- `reset_crafting` ×4 → ActionResetPlayerData.PropRemoveCrafting
- `reset_levels` ×4 → ActionResetPlayerData.PropResetLevels
- `remove_landclaims` ×4 → ActionResetPlayerData.PropRemoveLandClaims
- `remove_bedroll` ×4 → ActionResetPlayerData.PropRemoveSleepingBag
- `remove_challenges` ×4 → ActionResetPlayerData.PropRemoveChallenges
- `text_key` ×4 → ActionAddChatMessage.PropTextKey, ActionTwitchSendChannelMessage.PropTextKey
- `single_choice` ×4 → ActionBaseSpawn.PropSingleChoice, ActionReplaceEntities.PropSingleChoice
- `exclude_target` ×4 → ActionAddClosestEntityToGroup.PropExcludeTarget, ActionAddPartyToGroup.PropExcludeTarget
- `items_tags` ×4 → ActionBaseItemAction.PropItemTag, ActionReplaceItemsContainers.PropItemTag
- `state` ×4 → ActionPauseBuff.PropPauseState
- `targeting_type` ×4 → ActionBaseContainersAction.PropTargetingType
- `respawn_sound` ×4 → ActionRespawnEntity.PropRespawnSound, ActionRespawnEntities.PropRespawnSound
- `remove_discovery` ×3 → ActionResetMap.PropRemoveDiscovery
- `remove_waypoints` ×3 → ActionResetMap.PropRemoveWaypoints
- `remove_quests` ×3 → ActionResetPlayerData.PropRemoveQuests
- `remove_backpack` ×3 → ActionResetPlayerData.PropRemoveBackpack
- `reset_stats` ×3 → ActionResetPlayerData.PropResetStats
- `items` ×3 → ActionSetItemSlots.PropItems
- `item_counts` ×3 → ActionSetItemSlots.PropItemCounts
- `set_open` ×3 → ActionBlockDoorState.PropSetOpenState
- `spawn_sound` ×3 → ActionBaseSpawn.PropSpawnSound
- `pull_sound` ×3 → ActionPullEntities.PropPullSound
- `include_outputs` ×3 → ActionEmptyContainers.PropIncludeOutputs, ActionReplaceItemsContainers.PropIncludeOutputs
- `fill_type` ×3 → ActionFillArea.PropFillType, ActionFillSafeZone.PropFillType
- `group_type` ×3 → ActionUpdateBossGroup.PropGroupType, ActionSetupBossGroup.PropGroupType
- `entity_state` ×3 → RequirementNearbyEntities.PropEntityState, ActionAddEntitiesToGroup.PropEntityState
- `health_state` ×3 → ActionBlockHealth.PropHealthState
- `reward_level_1` ×3
- `reward_level_2` ×3
- `reward_level_3` ×3
- `reward_level_4` ×3
- `reward_level_5` ×3
- `reward_event_1` ×3
- `reward_event_2` ×3
- `reward_event_3` ×3
- `reward_event_4` ×3
- `reward_event_5` ×3
- `slot_numbers` ×2 → ActionSetItemSlots.PropSlotNumbers
- `reset_type` ×2 → ActionResetRegions.PropResetType
- `window` ×2 → ActionCloseWindow.PropWindow, ActionShowWindow.PropWindow
- `skill_points` ×2 → ActionAddSkillPoints.PropSkillPoints
- `enable_lights` ×2 → ActionPOISetLightState.PropEnabled
- `index_block_name` ×2 → ActionPOISetLightState.PropIndexBlockName
- `blast_power` ×2 → ActionExplodeTarget.PropBlastPower, ActionExplodePosition.PropBlastPower
- `block_damage` ×2 → ActionExplodeTarget.PropBlockDamage, ActionExplodePosition.PropBlockDamage
- `block_radius` ×2 → ActionExplodeTarget.PropBlockRadius, ActionExplodePosition.PropBlockRadius
- `entity_damage` ×2 → ActionExplodeTarget.PropEntityDamage, ActionExplodePosition.PropEntityDamage
- `entity_radius` ×2 → ActionExplodeTarget.PropEntityRadius, ActionExplodePosition.PropEntityRadius
- `replaced_by_item` ×2 → ActionReplaceItems.PropReplacedByItem, ActionDropItems.PropReplacedByItem
- `return_items` ×2 → ActionRemoveVehicles.PropReturnItems
- `target_only` ×2 → RequirementHasSpawnedEntities.PropTargetOnly, ActionAddSpawnedEntitiesToGroup.PropTargetOnly
- `destruction_type` ×2 → ActionDestroySafeZone.PropDestructionType
- `exclude_block_tags` ×2 → ActionFillArea.PropExcludeBlockTags
- `point_type` ×2 → ActionTwitchAddPoints.PropPointType, TwitchAction.PropPointTypes
- `recipient_type` ×2 → ActionTwitchAddPoints.PropRecipientType
- `award_text` ×2 → ActionTwitchAddPoints.PropAwardText
- `replace_buff` ×2 → ActionReplaceBuff.PropReplaceBuffName
- `replace_with_buff` ×2 → ActionReplaceBuff.PropReplaceWithBuffName
- `drop_sound` ×2 → ActionDropHeldItem.PropDropSound, ActionDropItems.PropDropSound
- `setting_type` ×2 → ActionSetFuel.PropFuelSettingType
- `empty_only` ×2 → ActionBlockReplace.PropEmptyOnly
- `refund_on_remove` ×2 → ActionBlockReplaceAttack.PropRefundOnRemove
- `raycast_offset` ×2 → ActionBaseSpawn.PropRaycastOffset
- `block_name` ×2 → RequirementIsBlock.PropBlockName
- `challenges` ×1 → ActionCompleteChallenge.PropChallengeID
- `force_redeem` ×1 → ActionCompleteChallenge.PropForceRedeem
- `day` ×1 → ActionSetDayTime.PropDay
- `hours` ×1 → ActionSetDayTime.PropHours, ActionSetStorm.PropTime
- `minutes` ×1 → ActionSetDayTime.PropMinutes
- `modify_type` ×1 → ActionModifyProgression.PropModifyType
- `progression_names` ×1 → ActionModifyProgression.PropProgressionNames
- `values` ×1 → ActionModifyProgression.PropValues
- `levels` ×1 → ActionAddPlayerLevel.PropNewLevel
- `y_height` ×1 → ActionAddEntitiesToGroup.PropYHeight
- `trader_only` ×1 → ActionBlockDoorState.PropTraderOnly
- `override_name` ×1 → ActionSpawnContainer.PropOverrideName
- `override_loot_list` ×1 → ActionSpawnContainer.PropOverrideLootList
- `alt_vision_buff_name` ×1 → ActionAddBuff.PropAltVisionBuffName
- `is_negative` ×1 → ActionAddItemDurability.PropIsNegative
- `exclude_buff` ×1 → ActionAddSpawnedEntitiesToGroup.PropExcludeBuff
- `teleport_to_group` ×1 → ActionTeleportToTarget.PropTeleportToGroup
- `include_vehicle` ×1
- `despawn` ×1 → ActionRemoveSpawnedBlocks.PropDespawn
- `include_inputs` ×1 → ActionEmptyContainers.PropIncludeInputs
- `include_fuel` ×1 → ActionEmptyContainers.PropIncludeFuel
- `include_tools` ×1 → ActionEmptyContainers.PropIncludeTools
- `block` ×1 → ObjectiveFetchFromTreasure.PropBlock, ObjectiveTreasureChest.PropBlock
- `replace_all` ×1 → ActionFillArea.PropReplaceAll
- `max_density` ×1 → ActionFillArea.PropMaxDensity
- `search_type` ×1 → ActionTwitchAddActionCooldown.PropSearchType
- `buff_names` ×1 → ActionAddRandomBuff.PropBuffName
- `is_multi` ×1 → ActionRespawnEntities.PropIsMulti
- `sequence_link` ×1 → ActionAddBuff.PropSequenceLink
- `ignore_refund` ×1 → BaseAction.PropIgnoreRefund
- `single_instance` ×1 → GameEventActionSequence.PropSingleInstance
- `special_type` ×1 → ActionTeleportToSpecial.PropSpecialType
- `teleport_delay` ×1 → ActionBaseTeleport.PropTeleportDelay, ActionTeleportToSpecial.PropTeleportDelay
- `return_fuel` ×1 → ActionRemoveVehicles.PropReturnFuel
- `return_vehicle_type` ×1 → ActionRemoveVehicles.PropIncludeVehicle
- `health_amount` ×1 → ActionBlockHealth.PropHealthAmount
- `max_count` ×1 → ActionBaseBlockAction.PropMaxCount
- `include_twitch_active` ×1
- `direction` ×1 → ActionPushEntity.PropDirection
- `distance` ×1 → ObjectiveRandomGoto.PropDistance, ObjectiveGoto.PropDistance
- `play_sound` ×1 → ActionTwitchEndCooldown.PropPlaySound
- `exclude_position` ×1
- `animation_trigger` ×1 → ActionBlockAnimateBlock.PropAnimationTrigger

## `gamestages.xml`

Стадии игры для спавнеров (орды, POI): `<spawner name><gamestage stage><spawn group num maxAlive delay/>`. Не отправляется клиентам.

- Загрузчик: `GameStagesFromXml.Load`; cleanup: `CleanupGamestages`; startup=False, send_to_clients=False, hot_reload=False
- Корневой тег `gamestages`; размер 301 KB; пример записей: 1GroupGenericZombie, 2GroupAbandonedHouse, 2GroupBikerBar, 2GroupGhostTown, 2GroupHospital
- Классы: `GameStagesFromXml` (GameStagesFromXml.cs:5), `GameStageDefinition` (GameStageDefinition.cs:5)
- Заметки: Подробный комментарий в начале самого файла.
- Теги (количество): `spawn`×2450, `gamestage`×1771, `spawner`×211, `group`×206, `gamestages`×1, `config`×1
- Атрибуты по тегам:
  - `spawn`: group(2450), maxAlive(2123), duration(2119), num(2118), interval(660)
  - `gamestage`: stage(1771)
  - `spawner`: name(211)
  - `group`: name(206), spawner(206)
  - `config`: daysAliveChangeWhenKilled(1), difficultyBonus(1), startingWeight(1), diminishingReturns(1), lootBonusEvery(1), lootBonusMaxCount(1), lootBonusScale(1), lootWanderingBonusEvery(1), lootWanderingBonusScale(1)

## `item_modifiers.xml`

Моды предметов (оружейные/броневые модификации, косметика). `<item_modifier name installable_tags modifier_tags blocked_tags type=attachment|modifier|cosmetic …>` с теми же `<property>`/`<effect_group>`; грузится ПОСЛЕ items (WorldStaticData.LoadItemModifiers → ItemModificationsFromXml → LateInitItems).

- Загрузчик: `LoadItemModifiers`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `item_modifiers`; размер 158 KB; пример записей: modGeneralMaster, modGunBarrelExtender, modGunMuzzleBrake, modGunSoundSuppressorSilencer, modGunLaserSight, modGunFlashlight
- Классы: `ItemModificationsFromXml` (ItemModificationsFromXml.cs:8), `ItemClassModifier` (ItemClassModifier.cs:4), `ItemValue` (ItemValue.cs:8)
- Заметки: Эффекты мода применяются через `ItemValue.ModifyValue` (мод — часть ItemValue.Modifications). `installable_tags`/`blocked_tags` проверяются в слотах мод-UI (XUiC_ItemPartStack/AssembleWindow). `Extends=modGeneralMaster` и param1 — как в items.
- Теги (количество): `property`×937, `passive_effect`×177, `effect_group`×167, `triggered_effect`×153, `requirement`×152, `item_property_overrides`×139, `item_modifier`×107, `display_value`×54, `item_modifiers`×1
- Атрибуты по тегам:
  - `passive_effect`: name(177), operation(177), value(177), tier(43), tags(29), tag(7)
  - `effect_group`: tiered(91), name(25)
  - `triggered_effect`: trigger(153), action(153), cvar(67), operation(65), value(65), target(50), buff(31), parent_transform(25), active(21), transform_path(19), prefab(14), sound(13), play_in_head(13), part(13)
  - `item_property_overrides`: name(139)
  - `item_modifier`: name(107), type(105), installable_tags(104), modifier_tags(100), blocked_tags(83), cosmetic_install_chance(10), rarity(4), icon(1)
  - `display_value`: name(54), value(54), tier(43)

**Словарь `<property name=…>` (55 имён; имя ×кол-во → читает)**

- `Extends` ×106 → BlocksFromXml, ShapesFromXml, ItemModificationsFromXml
- `TraderStageTemplate` ×86 → ItemClass.PropTraderStageTemplate
- `UnlockedBy` ×75 → ItemClass.PropUnlockedBy
- `DisplayType` ×46 → ItemClass.PropDisplayType
- `ScopeCameraOffset` ×43 → ItemActionZoom
- `ScopeOffset` ×42 → ItemActionRanged
- `ScopeScale` ×41 → ItemActionRanged
- `Material` ×40 → ProfilerCaptureUtils, BlocksFromXml, ShapesFromXml
- `CustomIcon` ×36 → ItemClass.PropCustomIcon
- `ShowQuality` ×35 → ItemClass.PropShowQuality
- `QualityMin` ×34 → ItemClass.PropQualityMin
- `SideOffset` ×26 → ItemActionRanged
- `SideScale` ×26 → ItemActionRanged
- `FlameEffect` ×25
- `CustomIconTint` ×24 → ItemClass.PropCustomIconTint
- `EconomicValue` ×19 → ItemClass.PropEconomicValue
- `zoomTriggerEffectPullDualsense` ×18 → ItemActionZoom
- `zoomTriggerEffectShootDualsense` ×18 → ItemActionZoom
- `zoomTriggerEffectPullXb` ×18 → ItemActionZoom
- `Sound_start` ×16 → ItemAction, ItemActionRanged
- `CreativeMode` ×13 → ItemClass.PropCreativeMode
- `DescriptionKey` ×13 → ItemClass.PropDescriptionKey
- `BarrelOffset` ×12 → ItemActionRanged
- `SoundPickup` ×11 → ItemClass.PropSoundPickup
- `SoundPlace` ×11 → ItemClass.PropSoundPlace
- `Sound_loop` ×11 → ItemActionRanged
- `BarrelScale` ×11 → ItemActionRanged
- `Meshfile` ×10 → ItemClass, ItemModificationsFromXml, QuestsFromXml
- `Weight` ×10 → ItemClass.PropWeight
- `TintColor` ×9 → Block.PropTintColor
- `Sound_end` ×6 → ItemActionRanged, ItemActionAttack
- `SideRotation` ×6 → ItemActionRanged
- `CrosshairOnAim` ×4 → ItemClass.PropCrosshairOnAim
- `Zoom_max_out` ×4 → ItemActionZoom
- `Zoom_max_in` ×4 → ItemActionZoom
- `LightValue` ×3 → ItemClass.PropLightValue
- `Zoom_overlay` ×3 → ItemActionZoom
- `ScopeRotation` ×2 → ItemActionRanged
- `MaxModsAllowed` ×2 → ItemClass.PropMaxModsAllowed
- `SoundWeaponUseBark` ×2 → DroneWeapons, Weapon
- `AITask` ×2 → EAIManager
- `Tags` ×1 → ItemClass.PropTags
- `Stacknumber` ×1 → BlocksFromXml, ItemModificationsFromXml, ItemClassesFromXml
- `HoldType` ×1 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `DropMeshfile` ×1 → ItemModificationsFromXml, ItemClassesFromXml
- `Group` ×1 → ItemClass.PropGroupName
- `Damage_type` ×1 → ItemActionAttack, ItemActionDynamic
- `LightSource` ×1 → ItemClass.PropLightSource
- `ActivateObject` ×1 → ItemClass.PropActivateObject
- `AlwaysActive` ×1 → ItemClass.PropAlwaysActive
- `MatEmission` ×1 → ItemClass.PropMatEmission
- `HealActionTime` ×1 → DroneWeapons, HealBeamWeapon
- `HealDamageThreshold` ×1 → DroneWeapons, HealBeamWeapon
- `SoundWeaponCharged` ×1 → DroneWeapons, Weapon
- `AITarget` ×1 → EAIManager

## `items.xml`

Предметы. Корень `<items>`, элемент `<item name="...">`: свойства `<property name value [param1]>`, действия `<property class="Action0|Action1…">` (+`Class`=ItemAction*), эффекты `<effect_group>`, 3.5: `<stats>` со статами экземпляра (GSStat). Блоки автоматически получают предметы-двойники (ItemClassesFromXml.CreateItemsFromBlocks), поэтому предмет для блока в items.xml не нужен.

- Загрузчик: `LoadItems`; cleanup: `ItemClass.Cleanup`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `items`; размер 2124 KB; пример записей: meleeToolRepairT0StoneAxe, meleeToolRepairT0TazasStoneAxe, meleeToolRepairT1ClawHammer, meleeToolRepairT3Nailgun, meleeToolAxeT1IronFireaxe, meleeToolAxeT2SteelAxe
- Классы: `ItemClass` (ItemClass.cs:12), `ItemClassesFromXml` (ItemClassesFromXml.cs:8), `ItemValue` (ItemValue.cs:8), `ItemStack` (ItemStack.cs:4), `ItemAction` (ItemAction.cs:7), `ItemClassBlock` (ItemClassBlock.cs:6), `ItemClassArmor` (ItemClassArmor.cs:3)
- Заметки: Свойство `Extends` (+`param1` = список исключаемых свойств) копирует свойства родителя, затем поверх накладываются свои (код: сначала разобраны все свои property, потом `CopyFrom(parent)` и `CopyFrom(own)`), `CreativeMode` не наследуется никогда. XML.txt всё же советует ставить Extends первым — соблюдайте. `Class` предмета — `Type.GetType` без префикса (полное имя класса). Числовые id присваиваются кодом (ItemClass.assignId*, блоки занимают id < Block.ItemsStartHere), в XML id нет. Горячая перезагрузка: `reload` разрешён (WorldStaticData.ReloadItems). XML.txt: строки 1116–1635 (items), 2018+ (armor), 2434+ (OOO).
- Теги (количество): `property`×16570, `passive_effect`×3036, `triggered_effect`×2382, `stat`×2256, `requirement`×1490, `item`×1450, `effect_group`×1061, `display_value`×418, `stats`×60, `requirement_group`×24, `Property`×4, `items`×1
- Атрибуты по тегам:
  - `passive_effect`: name(3036), operation(3036), value(3036), tags(2027), tier(633), level(4), match_all_tags(1)
  - `triggered_effect`: trigger(2382), action(2382), cvar(956), operation(927), value(927), progression_name(497), level(497), buff(326), exp(297), target(251), show_message(183), sound(175), play_in_head(163), fireOneBuff(50)
  - `stat`: name(2256), value(2256)
  - `item`: name(1450)
  - `effect_group`: tiered(736), name(398)
  - `display_value`: name(418), value(418), tier(67), tags(1), operation(1), level(1)
  - `requirement_group`: op(24)
  - `Property`: name(4), value(4)

**Словарь `<property name=…>` (285 имён; имя ×кол-во → читает)**

- `Extends` ×1172 → BlocksFromXml, ShapesFromXml, ItemModificationsFromXml
- `CreativeMode` ×846 → ItemClass.PropCreativeMode
- `class=Action0` ×760
- `CustomIcon` ×743 → ItemClass.PropCustomIcon
- `Tags` ×564 → ItemClass.PropTags
- `Create_item` ×555 → ItemActionOpenBundle, ItemActionEat, ItemActionUseOther
- `CustomIconTint` ×545 → ItemClass.PropCustomIconTint
- `SoundPickup` ×523 → ItemClass.PropSoundPickup
- `SoundPlace` ×523 → ItemClass.PropSoundPlace
- `Create_item_count` ×499 → ItemActionOpenBundle, ItemActionEat, ItemActionUseOther
- `DescriptionKey` ×442 → ItemClass.PropDescriptionKey
- `EconomicValue` ×353 → ItemClass.PropEconomicValue
- `Group` ×324 → ItemClass.PropGroupName
- `DisplayType` ×323 → ItemClass.PropDisplayType
- `Meshfile` ×314 → ItemClass, ItemModificationsFromXml, QuestsFromXml
- `Material` ×312 → ProfilerCaptureUtils, BlocksFromXml, ShapesFromXml
- `HoldType` ×302 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `Class` ×292 → EntityClass.PropClass, WorldCreationData.PropWorldEnvironment_Class
- `Random_item` ×266 → ItemActionOpenBundle
- `Random_item_count` ×266 → ItemActionOpenBundle
- `Random_count` ×266 → ItemActionOpenBundle
- `Stacknumber` ×254 → BlocksFromXml, ItemModificationsFromXml, ItemClassesFromXml
- `Unlocks` ×226 → ItemClass.PropUnlocks
- `Sound_start` ×218 → ItemAction, ItemActionRanged
- `DropMeshfile` ×212 → ItemModificationsFromXml, ItemClassesFromXml
- `EquipSlot` ×210 → ItemClassArmor.PropEquipSlot
- `ArmorGroup` ×188 → ItemClassArmor.PropArmorGroup
- `class=SDCS` ×188
- `Prefab` ×188 → EntityClass.PropPrefab, WorldCreationData.PropWorldEnvironment_Prefab
- `TransformName` ×188 → ItemClass, CharacterConfigurator, SDCSGearXmlCatalog
- `Excludes` ×187 → ItemClass, CharacterConfigurator, SDCSGearXmlCatalog
- `Delay` ×177 → ItemAction, ItemActionRanged, GameObjectPool
- `TraderStageTemplate` ×171 → ItemClass.PropTraderStageTemplate
- `UnlockedBy` ×168 → ItemClass.PropUnlockedBy
- `ItemTypeIcon` ×138 → ItemClass.PropItemTypeIcon
- `class=Action1` ×126
- `Weight` ×113 → ItemClass.PropWeight
- `Unique_random_only` ×112 → ItemActionOpenBundle
- `TintColor` ×90 → Block.PropTintColor
- `ShowQuality` ×81 → ItemClass.PropShowQuality
- `EconomicBundleSize` ×75 → ItemClass.PropEconomicBundleSize
- `ScrapTimeOverride` ×73 → ItemClass.PropScrapTimeOverride
- `Override0` ×68
- `SoundUnholster` ×67 → ItemClass.PropSoundUnholster
- `HairMaskType` ×67 → ItemClass, CharacterConfigurator, SDCSGearXmlCatalog
- `RepairTools` ×65 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `SoundHolster` ×65 → ItemClass.PropSoundHolster
- `DegradationBreaksAfter` ×64 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `DamageBlock` ×63 → ItemActionThrownWeapon, ItemActionAttack, ItemActionData
- `DamageEntity` ×61 → ItemActionThrownWeapon, ItemActionAttack, ItemActionData
- `Sphere` ×60 → ItemActionAttack, ItemActionDynamic, ActionDestroySafeZone
- `CraftingIngredientTime` ×60 → ItemClass.PropCraftTimeValue
- `class=ToolCategory` ×59
- `PreviousTechItem` ×55 → ItemClass.PropPreviousItemType
- `RepairExpMultiplier` ×54 → ItemClass.PropRepairExpMultiplier
- `harvestingTools` ×51
- `SoundJammed` ×50 → ItemClass.PropSoundJammed
- `GrazeStart` ×48 → ItemActionDynamic
- `GrazeEnd` ×48 → ItemActionDynamic
- `SwingDegrees` ×48 → ItemActionDynamic
- `SwingAngle` ×48 → ItemActionDynamic
- `UseGrazingHits` ×48 → ItemActionDynamic
- `Range` ×48 → ItemActionAttack, ItemActionDynamic, ItemActionData
- `SellableToTrader` ×47 → ItemClass.PropSellableToTrader
- `Magazine_items` ×46 → ItemActionAttack
- `Sound_end` ×39 → ItemActionRanged, ItemActionAttack
- `triggerEffectTriggerPullDualsense` ×39 → ItemActionRanged
- `Sound_empty` ×37 → ItemActionAttack
- `SoundDestroy` ×36 → ItemClass.PropSoundDestroy
- `Use_jar_refund` ×36 → ItemActionEat
- `class=HitSounds` ×34
- `class=GrazeSounds` ×34
- `triggerEffectTriggerPullXbox` ×33 → ItemActionRanged
- `SmellUse` ×33 → ItemActionEat
- `UsePowerAttackAnimation` ×31 → ItemActionDynamic
- `Sound_reload` ×30 → ItemActionAttack
- `CrosshairUpAfterShot` ×29 → ItemClass.PropCrosshairUpAfterShot
- `Sound_repeat` ×28 → ItemActionAttack
- `Particles_muzzle_fire` ×26 → ItemActionAttack
- `class=Explosion` ×26
- `FacialHairMaskType` ×26 → ItemClass, CharacterConfigurator, SDCSGearXmlCatalog
- `Hitmask_override` ×25 → ItemActionThrownWeapon, ItemActionAttack, ItemActionDynamic
- `AutoReload` ×25 → ItemActionRanged
- `CrosshairOnAim` ×25 → ItemClass.PropCrosshairOnAim
- `Zoom_max_out` ×25 → ItemActionZoom
- `Zoom_max_in` ×25 → ItemActionZoom
- `ParticleIndex` ×23 → ExplosionData.PropParticleIndex
- `class=DamageBonus` ×21
- `Sound_Sight_In` ×20 → ItemClass.PropSoundSightIn
- `Sound_Sight_Out` ×20 → ItemClass.PropSoundSightOut
- `triggerEffectShootDualsense` ×18 → ItemActionRanged
- `triggerEffectShootXbox` ×18 → ItemActionRanged
- `Butcher` ×17
- `LightValue` ×17 → ItemClass.PropLightValue
- `Sound_loop` ×17 → ItemActionRanged
- `earth` ×17
- `Gravity` ×17 → ItemActionThrownWeapon, ItemActionProjectile, SandboxOptionManager
- `QuestGiven` ×17 → ItemActionQuest
- `triggerEffectTriggerShootDualsense` ×16
- `LightSource` ×16 → ItemClass.PropLightSource
- `Infinite_ammo` ×16 → ItemActionAttack
- `HandMeshfile` ×16 → ItemClass, ItemModificationsFromXml, ItemClassesFromXml
- `LifeTime` ×16 → ItemActionThrownWeapon, ItemActionProjectile, ItemActionData
- `RadiusBlocks` ×16 → ExplosionData.PropRadiusBlocks
- `RadiusEntities` ×16 → ExplosionData.PropRadiusEntities
- `Reload_time` ×15 → ItemActionAttack
- `triggerEffectTriggerShootXbox` ×15
- `Damage_type` ×15 → ItemActionAttack, ItemActionDynamic
- `ActivateObject` ×15 → ItemClass.PropActivateObject
- `FlyTime` ×15 → ItemActionThrownWeapon, ItemActionProjectile, ItemActionData
- `water` ×15 → BlockLiquidSource, MinEventActionModifyStats, MinEventActionModifyStat
- `SightsCameraOffset` ×14 → ItemActionZoom
- `Buff` ×14 → ExplosionData.PropBuff
- `EntityDamage` ×14 → ExplosionData.PropEntityDamage
- `BlockDamage` ×14 → ExplosionData.PropBlockDamage
- `Attachments` ×13 → ItemActionZoom, ItemActionDataZoom
- `ScopeOffset` ×13 → ItemActionRanged
- `SideOffset` ×13 → ItemActionRanged
- `BarrelOffset` ×13 → ItemActionRanged
- `AttachmentFlashlight` ×12
- `zoomTriggerEffectPullDualsense` ×11 → ItemActionZoom
- `zoomTriggerEffectPullXb` ×11 → ItemActionZoom
- `Velocity` ×11 → ItemActionThrownWeapon, ItemActionProjectile, ItemActionData
- `MeltTimePerUnit` ×11 → ItemClass.PropMeltTimePerUnit
- `FuelValue` ×11 → ItemClass.PropFuelValue
- `IsCosmetic` ×11 → ItemClassArmor.PropIsCosmetic
- `RepairAmount` ×11 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `Max_strain_time` ×10 → ItemActionThrowAway, ItemActionCatapult
- `DropScale` ×9 → EntityItem, ItemData, Parser
- `zoomTriggerEffectTriggerPullDualsense` ×9
- `zoomTriggerEffectTriggerPullXbox` ×9
- `HarvestLength` ×8 → ItemActionDynamic
- `CollisionRadius` ×8 → ItemActionThrownWeapon, ItemActionProjectile, ItemActionData
- `IsSticky` ×8 → ItemClass.PropIsSticky
- `ReplaceByTag` ×8 → ItemClassArmor.PropReplaceByTag
- `Sound_warning` ×7 → ItemActionVomit
- `AnimType` ×7 → ItemActionSpawnEntity, ItemActionVomit
- `wood` ×7
- `StickyOffset` ×7 → ItemModificationsFromXml, ItemClassesFromXml
- `Throw_strength_default` ×7 → ItemActionThrowAway
- `ThrowableDecoy` ×7 → ItemClass.PropThrowableDecoy
- `RepairTime` ×7 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `IsHorizontalSwing` ×6 → ItemActionDynamic
- `Degradation` ×6 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `WarningMax` ×6 → ItemActionVomit
- `FuseTime` ×6 → ItemClassTimeBomb, ItemData, Parser
- `StickPercent` ×6 → EntityItem
- `Throw_strength_max` ×6 → ItemActionThrowAway
- `SoundImpactHit` ×6 → ItemClass.PropSoundImpactHit
- `SoundImpactGraze` ×6 → ItemClass.PropSoundImpactGraze
- `ReplaceResourceUnit` ×6 → ItemClass.PropReplaceResourceUnit
- `Single_magazine_usage` ×5 → ItemActionAttack
- `SpreadVerticalOffset` ×5 → ItemActionRanged
- `WarningDelay` ×5 → ItemActionVomit
- `stone` ×5 → StepSound
- `metal` ×5 → EntityVehicle, JunkSledgeFireController, SpinningBladeTrapBladeController
- `UsableUnderwater` ×5 → ItemClass.PropUsableUnderwater
- `class=Attributes` ×5
- `Vehicle` ×5 → ItemActionSpawnVehicle
- `PromptTitle` ×5 → ItemActionEat
- `PromptDescription` ×5 → ItemActionEat
- `Sound_in_head` ×5 → ItemAction
- `Consume` ×5 → ItemActionOpenLootBundle, ItemActionOpenBundle, ItemActionEat
- `Particles_muzzle_smoke` ×4 → ItemActionAttack
- `StickyColliderUp` ×4 → ItemClassesFromXml
- `StickyColliderRadius` ×4 → ItemClassesFromXml
- `StickyColliderLength` ×4 → ItemClassesFromXml
- `BlastPower` ×4 → ExplosionData.PropBlastPower
- `ActivationTransformToHide` ×4 → ItemClassTimeBomb
- `KeepOnDeath` ×4 → ItemClassArmor.PropKeepOnDeath
- `TrackerIndexName` ×4 → ItemClass.PropTrackerIndexName
- `UseAnimation` ×4 → ItemAction
- `NoScrapping` ×4 → ItemClass.PropNoScrapping
- `TraderQualityMod` ×4 → ItemClass
- `QualityMin` ×4 → ItemClass.PropQualityMin
- `Repair_amount` ×3 → ItemActionRepair
- `Upgrade_hit_offset` ×3 → ItemActionRepair
- `Allowed_upgrade_items` ×3 → ItemActionRepair
- `UseMeleeCrosshair` ×3 → ItemActionRanged
- `SupportHarvesting` ×3 → ItemActionRanged
- `Disassemble` ×3
- `Particle_harvesting` ×3 → ItemAction
- `HarvestHitEffectOn` ×3 → ItemActionDynamic
- `UsePowerAttackTriggers` ×3 → ItemActionDynamic
- `Canhold` ×3 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `Sound_draw` ×3 → ItemActionCatapult
- `Sound_cancel` ×3 → ItemActionCatapult
- `Turret` ×3 → ItemActionSpawnTurret
- `PreviewSize` ×3 → ItemActionSpawnTurret
- `Candrop` ×3 → ItemModificationsFromXml, ItemClassesFromXml, ItemData
- `FusePrimeOnActivate` ×3 → ItemClassTimeBomb
- `VehicleSize` ×3 → ItemActionSpawnVehicle
- `Change_item_to` ×3 → ItemActionDumpWater.PropChangeItemTo
- `DegradationMax` ×3
- `SoundIdle` ×2 → ItemClass.PropSoundIdle
- `HasReloadAnim` ×2 → ItemClass.PropHasReloadAnim
- `bullet_material` ×2 → ItemActionRanged
- `Sound_impact_volume_scale|metal` ×2
- `Sound_impact_volume_scale|organic` ×2
- `Sound_impact_volume_scale|stone` ×2
- `Sound_impact_volume_scale|wood` ×2
- `AlwaysActive` ×2 → ItemClass.PropAlwaysActive
- `Blockname` ×2 → ItemActionPlaceAsBlock, ItemActionData, Parser
- `RemoveTexture` ×2 → ItemActionTextureBlock
- `DefaultTextureID` ×2 → ItemActionTextureBlock
- `ExplodeOnHit` ×2 → ItemClassTimeBomb
- `WaterCapacity` ×2 → ItemClassWaterContainer.PropWaterCapacity
- `DistractionTags` ×2 → ItemClass.PropDistractionTags
- `EconomicSellScale` ×2 → ItemClass.PropEconomicSellScale
- `Mode` ×2 → ItemActionTerrainTool
- `Instantiate_on_load` ×1
- `Repair_action_sound` ×1 → ItemActionRepair
- `Upgrade_action_sound` ×1 → ItemActionRepair
- `DamageType` ×1 → BlockDamage.PropDamageType, ExplosionData.PropDamageType
- `WireOffset` ×1 → ItemActionConnectPower, TileEntityPowered
- `Show_ammo_force` ×1 → ItemActionAttack
- `RapidTrigger` ×1 → ItemActionRanged
- `ScopeCameraOffset` ×1 → ItemActionZoom
- `Bullet_material` ×1
- `RequiredPower` ×1 → BlockPowered, PowerConsumerSingle, PowerConsumer
- `IgnoreKeystoneSound` ×1 → ItemClass.PropIgnoreKeystoneSound
- `CanPlaceInAir` ×1 → ItemActionSpawnTurret
- `Block_range` ×1 → ItemActionAttack
- `class=Action2` ×1
- `BlocksAllowed` ×1 → ItemActionEat
- `Description` ×1 → ItemActionLearnRecipe, ItemAction, ItemActionGainSkill
- `AnimWait` ×1 → ItemActionSpawnEntity
- `SoundWarn` ×1 → ItemActionSpawnEntity
- `SoundAttack` ×1 → EntityClass.PropSoundAttack
- `Entity` ×1 → EntityDrone, ItemActionSpawnEntity, Entity
- `EntityOffset` ×1 → ItemActionSpawnEntity
- `DeadTime` ×1 → ItemActionProjectile
- `GetQualityFromWeapon` ×1 → ItemClass.PropGetQualityFromWeapon
- `BlockTags` ×1 → ExplosionData.PropBlockTags
- `tags` ×1 → RequirementInPOI.PropPOITags
- `SoundStick` ×1 → ItemClass.PropSoundStick
- `SoundTick` ×1 → ItemClass.PropSoundTick
- `ActivationEmissive` ×1 → ItemClassTimeBomb
- `Duration` ×1 → ExplosionData.PropDuration
- `HoldingItemHidden` ×1 → ItemClass.PropHoldingItemHidden
- `Smell` ×1 → ItemClass.PropSmell
- `ReduceWater` ×1 → ItemActionCollectWater
- `InitialFillRatio` ×1 → ItemClassWaterContainer.PropInitFillRatio
- `AltItemTypeIcon` ×1 → ItemClass.PropAltItemTypeIcon
- `ActionExpBonusMultiplier` ×1 → ItemAction
- `LootExpValue` ×1 → ItemClass.PropLootExpValue
- `VehicleNoise` ×1
- `VehicleMaxSpeed` ×1
- `VehicleAcceleration` ×1
- `VehicleMetersPerLiter` ×1
- `VehicleIdleSecondsPerLiter` ×1
- `VehicleStartDelayInSeconds` ×1
- `VehicleStartChance` ×1
- `VehicleTankSize` ×1
- `VehicleFuelItem` ×1
- `BatteryMaxLoadInVolts` ×1
- `BatteryDischargeTimeInMinutes` ×1
- `RestrictedMove` ×1 → ItemClass.PropRestrictedMove
- `FreakoutTime` ×1 → ItemClassHeldEntity.PropFreakoutTime
- `SneakModifier` ×1 → ItemClassHeldEntity.PropSneakModifier
- `RunModifier` ×1 → ItemClassHeldEntity.PropRunModifier
- `DecayModifier` ×1 → ItemClassHeldEntity.PropDecayModifier
- `PickupStressCVar` ×1 → ItemClassHeldEntity.PropPickupStressCvar
- `PickedUpEntityName` ×1 → ItemClassHeldEntity.PropPickedUpEntityName
- `PickedUpAltEntityName` ×1 → ItemClassHeldEntity.PropPickedUpAltEntityName
- `PickupSound` ×1 → ItemClassHeldEntity.PropPickupSound
- `DropSound` ×1 → ItemClassHeldEntity.PropDropSound
- `DropSoundMaxStress` ×1 → ItemClassHeldEntity.PropDropSoundMaxStress
- `StressSound` ×1 → ItemClassHeldEntity.PropStressSound
- `MaxStressSound` ×1 → ItemClassHeldEntity.PropMaxStressSound
- `DropEntityBuff` ×1 → ItemClassHeldEntity.PropDropEntityBuff
- `PickupPlayerBuff` ×1 → ItemClassHeldEntity.PropPickupPlayerBuff
- `ZombieHordeGS` ×1 → ItemClassWildChicken.PropZombieHordeGS
- `AngryChickenGS` ×1 → ItemClassWildChicken.PropAngryChickenGS
- `MurderChickensGS` ×1 → ItemClassWildChicken.PropMurderChickensGS
- `FullStressDropStress` ×1 → ItemClassHeldEntity.PropFullStressDropStress
- `ResourceUnit` ×1 → ItemClass.PropResourceUnit
- `UserHidden` ×1 → ItemData, Parser
- `IsQuestItem` ×1 → ItemClass.PropQuestItem
- `LootList` ×1 → EntityClass.PropLootList, TEFeatureStorage.PropLootList
- `AllowUnEquip` ×1 → ItemClassArmor.PropAllowUnEquip
- `AutoEquip` ×1 → ItemClassArmor.PropAutoEquip
- `CopyBlock` ×1 → ItemActionReplaceBlock
- `Waterproof` ×1 → ItemClass.PropWaterproof
- `Encumbrance` ×1 → ItemClass.PropEncumbrance

## `loadingscreen.xml`

Тексты/картинки экрана загрузки.

- Загрузчик: `XUiC_LoadingScreen.LoadXml`; cleanup: `null`; startup=True, send_to_clients=False, hot_reload=True
- Корневой тег `doc`; размер 1 KB; пример записей: —
- Классы: `XUiC_LoadingScreen` (XUiC_LoadingScreen.cs:9)
- Заметки: Файлы `Config/loadingscreen.xml`, `Config/Localization.csv` и папка `Config/XUi_Menu/` НЕ делают мод «config mod» (Mod.DetectContents), любые другие файлы в Config — делают (влияет на флаг ModdedConfig сервера).
- Теги (количество): `tip`×40, `tex`×4, `doc`×1, `backgrounds`×1, `tips`×1
- Атрибуты по тегам:
  - `tip`: key(40)
  - `tex`: file(4)

## `loot.xml`

Лут. `<lootcontainers>`: `<loot_settings>`, `<lootprobtemplates>`, `<lootgroup name><item name count prob [group=…]/>`, `<lootcontainer id|name size count …>`. Свои требования лута (`LootEntryRequirement*`), не RequirementBase.

- Загрузчик: `LoadLoot`; cleanup: `LootContainer.Cleanup`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `lootcontainers`; размер 502 KB; пример записей: —
- Классы: `LootContainer` (LootContainer.cs:6), `LootManager` (LootManager.cs:3), `LootFromXml` (LootFromXml.cs:7), `LootEntry` (LootContainer.cs:63), `LootGroup` (LootContainer.cs:20), `LootEntryRequirement`
- Заметки: XML.txt: 1015–1115. Мешки с зомби/игроков: `entityclasses.xml` (`LootListOnDeath`/`LootDropProb`) → `EntityLootContainer`; контейнеры-блоки: свойство блока `LootList`. См. 03_SUBSYSTEMS §Лут.
- Теги (количество): `item`×4660, `lootgroup`×1016, `loot`×890, `lootcontainer`×339, `qualitytemplate`×213, `requirement`×82, `lootprobtemplate`×20, `lootqualitytemplate`×18, `lootqualitytemplates`×11, `conditional`×7, `if`×7, `lootcontainers`×1, `loot_settings`×1, `lootprobtemplates`×1
- Атрибуты по тегам:
  - `item`: name(2848), group(1812), loot_prob_template(1540), count(1452), tags(432), force_prob(183), random_durability(123), loot_stage_count_mod(84), buffs(63), prob(22), mods(5), mod_chance(5)
  - `lootgroup`: name(1016), count(469), abundance_type(67), loot_quality_template(65)
  - `loot`: prob(890), quality(698), level(192)
  - `lootcontainer`: name(339), size(339), sound_open(339), sound_close(339), loot_quality_template(339), count(302), destroy_on_close(233), open_time(190), ignore_loot_abundance(138), unmodified_lootstage(138), unique_item(1)
  - `qualitytemplate`: level(213), default_quality(213)
  - `lootprobtemplate`: name(20)
  - `lootqualitytemplate`: name(18)
  - `conditional`: evaluator(7)
  - `if`: cond(7)

## `materials.xml`

Материалы блоков (твёрдость, звуки, частицы, сопротивление взрыву, урон).

- Загрузчик: `LoadMaterials`; cleanup: `MaterialBlock.Cleanup`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `materials`; размер 72 KB; пример записей: Mair, MbarbedFence, MbarbedWire, MtrapSpikesWood, MtrapSpikesIron, Mwater
- Классы: `MaterialBlock` (MaterialBlock.cs:3)
- Заметки: Загружается раньше blocks; `id` материала ссылается из `Material` блока. XML.txt: комментарий в начале materials.xml.
- Теги (количество): `property`×1268, `material`×166, `materials`×1
- Атрибуты по тегам:
  - `material`: id(166)

**Словарь `<property name=…>` (23 имён; имя ×кол-во → читает)**

- `surface_category` ×165 → MaterialsFromXml
- `damage_category` ×164 → MaterialsFromXml
- `Experience` ×164 → MaterialsFromXml
- `forge_category` ×122 → MaterialsFromXml
- `Hardness` ×107 → MaterialsFromXml
- `stability_glue` ×107 → MaterialsFromXml
- `Mass` ×107 → EntityClass.PropMass
- `stepsound` ×106 → MaterialsFromXml
- `MaxDamage` ×106 → Block.PropMaxDamage
- `explosionresistance` ×24 → MaterialsFromXml
- `StabilitySupport` ×23 → BlocksFromXml, MaterialsFromXml, XUiM_ItemStack
- `lightopacity` ×18 → MaterialsFromXml
- `particle_category` ×13 → MaterialsFromXml
- `fertile_level` ×10 → MaterialsFromXml
- `particle_destroy_category` ×10 → MaterialsFromXml
- `movement_factor` ×7 → MaterialsFromXml
- `plant` ×6 → MaterialsFromXml
- `collidable` ×4 → MaterialsFromXml
- `liquid` ×1 → MaterialsFromXml
- `ground_cover` ×1 → MaterialsFromXml
- `CanDestroy` ×1 → MaterialsFromXml
- `MaxIncomingDamage` ×1 → MaterialsFromXml
- `IgnoreDamageFromTag` ×1 → MaterialsFromXml

## `misc.xml`

Разное: типы удержания оружия (carry types), ItemInfo, анимации задержки (AnimationDelayData).

- Загрузчик: `LoadMisc`; cleanup: `AnimationDelayData.Cleanup`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `iteminfo`; размер 13 KB; пример записей: —
- Классы: `MiscFromXml` (MiscFromXml.cs:6), `AnimationDelayData` (AnimationDelayData.cs:3)
- Теги (количество): `hold`×86, `trigger_effect`×20, `iteminfo`×1, `animation`×1, `trigger_effects`×1
- Атрибуты по тегам:
  - `hold`: id(86), carry(86), ray_cast(86), unholster(86), holster(85), two_handed(68), ray_cast_moving(1)
  - `trigger_effect`: name(20), strength(13), type_ds(12), type_xb(8), startPosition(5), endPosition(5), position(5), amplitude(3), frequency(3), strengths(2), startStrength(2), endStrength(2)

## `nav_objects.xml`

Навигационные объекты: иконки карты/компаса (`nav_object_class` с `requirement_type`, `map_settings`, `compass_settings`).

- Загрузчик: `NavObjectClassesFromXml.Load`; cleanup: `NavObjectClass.Reset`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `nav_object_classes`; размер 58 KB; пример записей: player, ally, party, spear, vending_machine, supply_drop
- Классы: `NavObjectClassesFromXml` (NavObjectClassesFromXml.cs:6), `NavObjectClass` (NavObjectClass.cs:4)
- Теги (количество): `property`×826, `nav_object_class`×73, `onscreen_settings`×67, `compass_settings`×34, `map_settings`×27, `inactive_map_settings`×8, `inactive_compass_settings`×6, `nav_object_classes`×1
- Атрибуты по тегам:
  - `nav_object_class`: name(73), extends(21)

**Словарь `<property name=…>` (30 имён; имя ×кол-во → читает)**

- `sprite_name` ×119 → NavObjectSettings
- `color` ×117 → BindingNcalcFunctions, QualityInfoFromXml, EntityClassesFromXml
- `min_distance` ×109 → ActionGetNearbyPoint.PropMinDistance, ActionRandomTeleport.PropMinDistance
- `max_distance` ×96 → RequirementNearbyEntities.PropMaxDistance, ActionAddClosestEntityToGroup.PropMaxDistance
- `has_pulse` ×92 → NavObjectSettings
- `offset` ×49 → NavObjectSettings, SignData, BulgeWarp
- `requirement_type` ×36 → NavObjectClass
- `icon_clamped` ×31 → NavObjectCompassSettings
- `text_type` ×26 → NavObjectScreenSettings
- `max_scale_distance` ×25 → NavObjectCompassSettings
- `use_head_offset` ×18 → NavObjectScreenSettings
- `use_override_icon` ×16 → NavObjectClass
- `sprite_size` ×14 → NavObjectScreenSettings
- `sprite_fill_type` ×14 → NavObjectScreenSettings
- `sprite_fill_name` ×14 → NavObjectScreenSettings
- `sprite_fill_color` ×14 → NavObjectScreenSettings
- `show_offscreen` ×9 → NavObjectScreenSettings
- `up_sprite_name` ×4 → NavObjectCompassSettings
- `down_sprite_name` ×4 → NavObjectCompassSettings
- `show_distance` ×3
- `use_rotation` ×2 → NavObjectMapSettings
- `adjust_center` ×2 → NavObjectMapSettings
- `hot_zone_sprite` ×2 → NavObjectCompassSettings
- `hot_zone_color` ×2 → NavObjectCompassSettings
- `hot_zone_type` ×2 → NavObjectCompassSettings
- `font_size` ×2 → NavObjectScreenSettings
- `depth_offset` ×1 → NavObjectCompassSettings
- `min_fade_percent` ×1 → NavObjectCompassSettings
- `tag` ×1 → DialogFromXml, NavObjectClass, RecipesFromXml
- `requirement_name` ×1 → NavObjectClass

## `npc.xml`

NPC-информация (`<npc_info id name faction trader_id dialog_id …>`).

- Загрузчик: `LoadNpc`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `npc`; размер 3 KB; пример записей: Traitor Joel, Trader Jen, Trader Bob, Trader Hugh, Traitor Rekt, Trader Test
- Классы: `NPCInfo` (NPCInfo.cs:4), `NPCsFromXml` (NPCsFromXml.cs:6)
- Теги (количество): `relationship`×15, `npc_info`×7, `faction`×7, `npc`×1, `factions`×1
- Атрибуты по тегам:
  - `relationship`: name(15), value(15)
  - `npc_info`: id(7), name(7), name_key(7), faction(7), portrait(7), greeting_type(7), stance(7), voice_set(7), trader_id(7), dialog_id(7), localization_id(6), quest_list(6), quest_faction(5), dms_section_type(5)
  - `faction`: name(7)

## `painting.xml`

Краски/текстуры блоков (группы текстур, цена покраски).

- Загрузчик: `BlockTexturesFromXML.CreateBlockTextures`; cleanup: `BlockTextureData.Cleanup`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `paints`; размер 30 KB; пример записей: txName_Delete, txName_Brick, txName_Concrete, txName_Tile_floor5, txName_heat_vent_industrial, txName_Gravel
- Классы: `BlockTexturesFromXML` (BlockTexturesFromXML.cs:5), `BlockTextureData` (BlockTextureData.cs:1)
- Заметки: XML.txt 538 «Textures and the map».
- Теги (количество): `property`×469, `paint`×156, `paints`×1
- Атрибуты по тегам:
  - `paint`: id(156), name(156)

**Словарь `<property name=…>` (5 имён; имя ×кол-во → читает)**

- `TextureId` ×156 → BlockTexturesFromXML
- `Group` ×156 → ItemClass.PropGroupName, Block.PropGroupName
- `PaintCost` ×155 → BlockTexturesFromXML
- `Hidden` ×1 → BlockTexturesFromXML
- `SortIndex` ×1 → BlockTexturesFromXML

## `physicsbodies.xml`

Физические тела/ragdoll-коллайдеры персонажей.

- Загрузчик: `PhysicsBodiesFromXml.Load`; cleanup: `PhysicsBodyLayout.Reset`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `bodies`; размер 124 KB; пример записей: Player, PlayerSDCS, zombieUMA, Stag, rabbit, pig
- Классы: `PhysicsBodiesFromXml` (PhysicsBodiesFromXml.cs:6)
- Теги (количество): `property`×2260, `collider`×226, `body`×21, `bodies`×1
- Атрибуты по тегам:
  - `body`: name(21)

**Словарь `<property name=…>` (10 имён; имя ×кол-во → читает)**

- `tag` ×226 → DialogFromXml, NavObjectClass, RecipesFromXml
- `path` ×226 → VideoFromXML, PhysicsBodyColliderConfiguration, SingleClip
- `collisionLayer` ×226 → PhysicsBodyColliderConfiguration
- `ragdollLayer` ×226 → PhysicsBodyColliderConfiguration
- `collisionScale` ×226 → PhysicsBodyColliderConfiguration
- `ragdollScale` ×226 → PhysicsBodyColliderConfiguration
- `collisionOffset` ×226 → PhysicsBodyColliderConfiguration
- `ragdollOffset` ×226 → PhysicsBodyColliderConfiguration
- `type` ×226 → EntityClass, SaveDataSlot, DynamicPrefabDecorator
- `flags` ×226 → EAIRunawayFromEntity, EAISetNearestCorpseAsTarget, PhysicsBodyColliderConfiguration

## `progression.xml`

Прогрессия: уровни, атрибуты, навыки, перки, книги и т.д. `<level>`, `<attributes>`/`<attribute>`, `<skills>`, `<perks>`/`<perk>`, `<level_requirements>`, `<effect_group>` у перка по уровням.

- Загрузчик: `ProgressionFromXml.Load`; cleanup: `Progression.Cleanup`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `progression`; размер 379 KB; пример записей: —
- Классы: `Progression` (Progression.cs:10), `ProgressionClass` (ProgressionClass.cs:4), `ProgressionValue` (ProgressionValue.cs:4), `ProgressionFromXml` (ProgressionFromXml.cs:5)
- Заметки: XML.txt: 1661–1701. Эффекты перков — часть `EffectManager.GetValue` (источник «progression»).
- Теги (количество): `requirement`×892, `passive_effect`×639, `effect_group`×352, `effect_description`×328, `level_requirements`×301, `triggered_effect`×215, `book`×152, `display_entry`×90, `unlock_entry`×90, `perk`×57, `crafting_skill`×24, `book_group`×19, `skill`×16, `attribute`×8, `progression`×1, `level`×1, `attributes`×1, `skills`×1
- Атрибуты по тегам:
  - `passive_effect`: name(639), operation(639), value(639), level(634), tags(549)
  - `effect_group`: name(7)
  - `effect_description`: level(328), desc_key(328), long_desc_key(328), desc_base(1)
  - `level_requirements`: level(301)
  - `triggered_effect`: trigger(215), action(215), operation(100), value(100), target(99), buff(97), cvar(71), target_tags(31), stat(30), delay(18), sound(11), duration(6), force(6), play_in_head(6)
  - `book`: name(152), parent(152), max_level(152), base_skill_point_cost(152), desc_key(152), long_desc_key(152), name_key(46)
  - `display_entry`: unlock_level(90), item(50), icon(40), name_key(40), has_quality(40)
  - `unlock_entry`: item(90), unlock_tier(90), recipes(4)
  - `perk`: name(57), parent(57), name_key(57), desc_key(57), icon(57), override_cost(7), max_level(6)
  - `crafting_skill`: name(24), max_level(24), parent(24), name_key(24), desc_key(24), long_desc_key(24), icon(24)

## `qualityinfo.xml`

Цвета качества предметов (Q0–Q6).

- Загрузчик: `QualityInfoFromXml.CreateQualityInfo`; cleanup: `QualityInfo.Cleanup`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `qualityinfo`; размер 0 KB; пример записей: —
- Классы: `QualityInfoFromXml` (QualityInfoFromXml.cs:6), `QualityInfo` (QualityInfo.cs:3)
- Теги (количество): `quality`×7, `qualityinfo`×1
- Атрибуты по тегам:
  - `quality`: key(7), color(7)

## `quests.xml`

Квесты. `<quest id name_key …>` с `<objective type=…>`, `<reward type=…>`, `<action>`, `<requirement>`, `<criteria>`; формат описан комментарием в начале файла.

- Загрузчик: `QuestsFromXml.CreateQuests`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `quests`; размер 158 KB; пример записей: quest_whiteRiverCitizen1, challengegroup_reward_homesteading, challengegroup_reward_advanced_survival, challengegroup_reward_crafting, challengegroup_reward_trader_quests, challengegroup_reward_harvesting
- Классы: `QuestClass` (QuestClass.cs:7), `QuestsFromXml` (QuestsFromXml.cs:7)
- Теги (количество): `property`×858, `reward`×724, `variable`×298, `quest`×230, `objective`×117, `action`×16, `quest_list`×6, `quest_tier_reward`×6, `quest_item`×2, `quests`×1, `event`×1, `quest_items`×1, `quest_tier_rewards`×1
- Атрибуты по тегам:
  - `reward`: type(724), value(682), id(634), ischosen(580), isfixed(124)
  - `variable`: name(298), value(298)
  - `quest`: id(230), template(67), cvar(4)
  - `objective`: type(117), phase(8), value(6), id(1)
  - `action`: type(16)
  - `quest_list`: id(6)
  - `quest_tier_reward`: tier(6)
  - `quest_item`: id(2), name(2), description_key(2), icon(2), icon_color(2)
  - `quests`: max_quest_tier(1), starter_quest(1)
  - `event`: type(1)

**Словарь `<property name=…>` (73 имён; имя ×кол-во → читает)**

- `phase` ×120 → BaseQuestAction.PropPhase, BaseObjective.PropPhase
- `nav_object` ×89 → ObjectiveModifierTrackBlocks.PropNavObjectName, BaseObjective.PropNavObject
- `completion_key` ×40 → QuestClass.PropCompleteKey
- `name_key` ×32 → QuestClass.PropNameKey
- `subtitle_key` ×32 → QuestClass.PropSubtitleKey
- `description_key` ×32 → QuestClass.PropDescriptionKey, TwitchVote.PropDescriptionKey
- `icon` ×32 → QuestClass.PropIcon, TwitchVoteType.PropIcon
- `category_key` ×32 → QuestClass.PropCategoryKey
- `completiontype` ×31 → QuestClass.PropCompletionType
- `repeatable` ×31 → QuestClass.PropRepeatable
- `reward_choices_count` ×30 → QuestClass.PropRewardChoicesCount
- `difficulty_tier` ×23 → QuestClass.PropDifficultyTier
- `offer_key` ×23 → QuestClass.PropOfferKey
- `statement_key` ×22 → QuestClass.PropStatementKey
- `response_key` ×22 → QuestClass.PropResponseKey
- `extra_tags` ×19 → QuestClass.PropExtraTags
- `radius` ×15 → ObjectiveStayWithin.PropRadius, ObjectivePOIStayWithin.PropRadius
- `shareable` ×14 → QuestClass.PropShareable
- `login_rally_reset` ×14 → QuestClass.PropLoginRallyReset
- `rally_marker_type` ×13 → ObjectiveRallyPoint.PropRallyMarkerType
- `biome_filter_type` ×12 → ObjectiveRandomGoto.PropBiomeFilterType, ObjectiveGoto.PropBiomeFilterType
- `distance` ×11 → ObjectiveRandomGoto.PropDistance, ObjectiveGoto.PropDistance
- `quest_item_ID` ×8 → ObjectiveModifierSupplyBox.PropQuestItemID, ObjectiveFetchFromTreasure.PropQuestItemID
- `item_count` ×8 → ObjectiveModifierSupplyBox.PropItemCount, ObjectiveFetchFromTreasure.PropItemCount
- `add_to_tier_complete` ×7 → QuestClass.PropAddsToTierComplete
- `unique_key` ×7 → QuestClass.PropUniqueKey
- `biome_filter` ×7 → ObjectiveRandomGoto.PropBiomeFilter, ObjectiveGoto.PropBiomeFilter
- `group_name_key` ×6 → QuestClass.PropGroupNameKey
- `quest_hints` ×6 → QuestClass.PropQuestHints
- `filter_tags` ×6 → QuestClass.PropFilterTags
- `default_container` ×6 → ObjectiveBaseFetchContainer.PropDefaultContainer
- `quest_type` ×6 → QuestClass.PropQuestType
- `message` ×5 → RewardShowMessageWindow.PropMessage, QuestActionShowMessageWindow.PropMessage
- `title` ×5 → RewardShowMessageWindow.PropTitle, QuestActionShowMessageWindow.PropTitle
- `block` ×5 → ObjectiveFetchFromTreasure.PropBlock, ObjectiveTreasureChest.PropBlock
- `quest_hint_requirement` ×5 → QuestClass.PropQuestHintRequirement
- `return_to_quest_giver` ×5 → QuestClass.PropReturnToQuestGiver
- `location_tag` ×5 → ObjectiveGoto.PropLocation
- `location_name` ×5 → ObjectiveGoto.PropLocationName
- `default_radius` ×3 → ObjectiveTreasureChest.PropDefaultRadius
- `direct_nav_object` ×3 → ObjectiveTreasureChest.PropDirectNavObject
- `blocks_per_reduction` ×3 → ObjectiveTreasureChest.PropBlocksPerReduction
- `radius_reduction_sound` ×3 → ObjectiveTreasureChest.PropRadiusReductionSound
- `explosion_event` ×3 → ObjectiveTreasureChest.PropExplosionEvent
- `spawn_multiplier` ×3 → QuestClass.PropSpawnMultiplier
- `gamestage_mod` ×3 → QuestClass.PropQuestGameStageMod
- `gamestage_bonus` ×3 → QuestClass.PropQuestGameStageBonus
- `complete_event` ×3 → ObjectivePOIBlockActivate.PropEventComplete
- `gamestage_list` ×3 → QuestActionSpawnGSEnemy.PropGameStageID
- `count` ×3 → ObjectiveCraft.PropCount, ObjectiveStatAwarded.PropNeededCount
- `cvar` ×2 → QuestActionSetCVar.PropCVar, RequirementCVar.PropCvar
- `value` ×2 → BaseQuestAction.PropValue, BaseReward.PropValue
- `poi_tier` ×2 → ObjectiveRandomPOIGoto.PropPOITier
- `allowed_start_hour` ×2 → ObjectiveRallyPoint.PropAllowedStartTime, TwitchVoteType.PropAllowedStartHour
- `allowed_end_hour` ×2 → ObjectiveRallyPoint.PropAllowedEndTime, TwitchVoteType.PropAllowedEndHour
- `block_index` ×2 → ObjectivePOIBlockActivate.PropBlockName, ObjectivePOIBlockUpgrade.PropBlockName
- `completion_distance` ×2 → ObjectiveRandomGoto.PropCompletionDistance
- `start_mode` ×2 → ObjectiveRallyPoint.PropRallyStartMode
- `activate_event` ×2 → ObjectiveRallyPoint.PropActivateEvent
- `container_type` ×2 → ObjectiveTreasureChest.PropContainerType
- `use_nearby` ×2 → ObjectiveTreasureChest.PropUseNearby
- `delay` ×1 → BaseQuestAction.PropDelay, ActionRespawnEntity.PropDelay
- `allow_current_poi` ×1 → ObjectiveGoto.PropAllowCurrentPOI
- `use_closest` ×1 → ObjectiveInteractWithNPC.PropUseClosest
- `allow_remove` ×1 → QuestClass.PropAllowRemove
- `alt_block` ×1 → ObjectiveFetchFromTreasure.PropAltBlock, ObjectiveTreasureChest.PropAltBlock
- `max_quest_count` ×1 → QuestClass.PropMaxQuestCount
- `single_quest` ×1 → QuestClass.PropSingleQuest
- `always_allow` ×1 → QuestClass.PropAlwaysAllow
- `on_complete` ×1 → BaseQuestAction.PropOnComplete
- `chance` ×1 → QuestEvent.PropChance
- `fetch_mode` ×1 → ObjectiveFetchFromContainer.PropFetchMode
- `difficulty` ×1 → QuestClass.PropDifficulty

## `recipes.xml`

Рецепты крафта. `<recipe name count craft_area craft_time tags always_unlocked …>`+`<ingredient name count/>`, `<wildcard_forge_category/>`, `<effect_group>`.

- Загрузчик: `LoadRecipes`; cleanup: `CraftingManager.ClearAllRecipes`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `recipes`; размер 270 KB; пример записей: resourceScrapPolymers, resourceElectricParts, resourceMechanicalParts, resourceBrokenGlass, resourceCloth, resourceLeather
- Классы: `Recipe` (Recipe.cs:3), `CraftingManager` (CraftingManager.cs:5), `RecipesFromXml` (RecipesFromXml.cs:6)
- Заметки: XML.txt: 1636–1660. Рецепт привязан к имени предмета-результата; несколько рецептов на один предмет разрешены (`CraftingManager.GetRecipes(name)`). Reload в игре разрешён.
- Теги (количество): `ingredient`×2017, `recipe`×633, `passive_effect`×576, `effect_group`×234, `wildcard_forge_category`×33, `recipes`×1
- Атрибуты по тегам:
  - `ingredient`: name(2017), count(2017)
  - `recipe`: name(633), count(633), tags(628), craft_area(438), craft_time(134), is_trackable(60), craft_tool(53), always_unlocked(39), tooltip(33), material_based(33), craft_exp_gain(15), use_ingredient_modifier(6)
  - `passive_effect`: name(576), operation(576), level(576), value(576), tags(576)

## `rwgmixer.xml`

Генерация мира RWG: размеры карт, кластеры биомов/гор, настройки. Только при старте, не рассылается клиентам.

- Загрузчик: `WorldGenerationFromXml.Load`; cleanup: `WorldGenerationFromXml.Cleanup`; startup=True, send_to_clients=False, hot_reload=False
- Корневой тег `rwgmixer`; размер 30 KB; пример записей: tiny, small, medium, large, wilderness, oldwest
- Классы: `WorldGenerationFromXml` (WorldGenerationEngineFinal/WorldGenerationFromXml.cs:9), `WorldGenerationEngineFinal`
- Теги (количество): `property`×365, `prefab_spawn_adjust`×114, `township`×11, `district`×11, `streettile`×8, `world`×4, `rwgmixer`×1
- Атрибуты по тегам:
  - `prefab_spawn_adjust`: partial_name(114), biomeTags(111), min_count(7), bias(7), max_count(6)
  - `township`: name(11)
  - `district`: name(11)
  - `streettile`: name(8)
  - `world`: name(4)

**Словарь `<property name=…>` (44 имён; имя ×кол-во → читает)**

- `count` ×68 → ObjectiveCraft.PropCount, ObjectiveStatAwarded.PropNeededCount
- `scale` ×40 → MinEventActionSetScale, XUiFromXml, DismembermentManager
- `tiles` ×36 → TownPlanner
- `clusters` ×24 → WorldBuilder
- `use_biome_mask` ×16 → WorldBuilder
- `preview_color` ×11 → WorldGenerationFromXml
- `required_township` ×10 → WorldGenerationFromXml
- `spawn_weight` ×10 → WorldGenerationFromXml
- `distance` ×9 → ObjectiveRandomGoto.PropDistance, ObjectiveGoto.PropDistance
- `biomes` ×9 → RequirementInBiome.PropBiome
- `outskirt_district` ×8 → WorldGenerationFromXml
- `mintiles` ×8 → WorldGenerationFromXml
- `maxtiles` ×8 → WorldGenerationFromXml
- `world_size` ×4 → WorldGenerationFromXml
- `class=plains` ×4
- `class=hills` ×4
- `class=forest_mountains` ×4
- `class=burntForest_mountains` ×4
- `class=desert_mountains` ×4
- `biome_mask_min` ×4 → WorldBuilder
- `class=mountains` ×4
- `class=lakes` ×4
- `class=rivers` ×4
- `class=craters` ×4
- `class=canyons` ×4
- `class=oldwest` ×4
- `class=forest_countrytown` ×4
- `class=bforest_countrytown` ×4
- `class=bforest_town` ×4
- `class=countrytown` ×4
- `class=town` ×4
- `class=city` ×4
- `class=wasteland_city` ×4
- `class=citybig` ×4
- `class=roadside` ×4
- `class=wilderness` ×4
- `class=forest_wilderness` ×4
- `class=wasteland_wilderness` ×4
- `spawn_trader` ×2 → WorldGenerationFromXml
- `spawn_custom_size_prefabs` ×2 → WorldGenerationFromXml
- `spawn_gateway` ×1 → WorldGenerationFromXml
- `avoided_neighbor_districts` ×1 → WorldGenerationFromXml
- `tag` ×1 → DialogFromXml, NavObjectClass, RecipesFromXml
- `prefab_name` ×1 → HasAttachedPrefab, SDCSDataUtils, MinEventActionRemovePrefabFromEntity

## `sandbox_overrides.xml`

Переопределения песочничных опций (SandboxOptions).

- Загрузчик: `SandboxOverridesFromXml.CreateOverrides`; cleanup: `null`; startup=True, send_to_clients=True, hot_reload=False
- Корневой тег `sandbox_overrides`; размер 5 KB; пример записей: —
- Классы: `SandboxOverridesFromXml` (SandboxOverridesFromXml.cs:6), `SandboxOptionManager` (SandboxOptions/SandboxOptionManager.cs:13)
- Теги (количество): `sandbox_overrides`×1

## `shapes.xml`

Формы блоков (меши, ротации, collision), автоформы (auto shapes) для строительных блоков.

- Загрузчик: `ShapesFromXml.LoadShapes`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `shapes`; размер 1336 KB; пример записей: cube, cubeFrame, cubeHalfInsideCorner, cubeThreeQuarter, cube1mHole
- Классы: `BlockShape` (BlockShape.cs:4), `ShapesFromXml` (ShapesFromXml.cs:8)
- Заметки: XML.txt: 2682+ (шаблон новой формы). Reload в игре разрешён.
- Теги (количество): `property`×18054, `shape`×2263, `drop`×258, `category`×14, `shapes`×1, `categories`×1
- Атрибуты по тегам:
  - `shape`: name(2263), tag(63)
  - `drop`: event(258), count(258), name(55), tag(55), prob(55)
  - `category`: name(14), icon(14), order(14)

**Словарь `<property name=…>` (43 имён; имя ×кол-во → читает)**

- `Model` ×2263 → BlockShapeModelEntity, BlocksFromXml, BlockLight
- `CustomIcon` ×2263 → ItemClass.PropCustomIcon, Block.PropCustomIcon
- `ShapeCategories` ×2263 → Block.PropPlaceShapeCategories
- `WaterFlow` ×1903 → WaterClippingUtils.PropWaterFlow
- `UseGlobalUV` ×1050 → ShapesFromXml, TextureLabels
- `WaterClipPlane` ×860 → WaterClippingUtils.PropWaterClipPlane
- `Collide` ×829 → BlocksFromXml
- `ShapeAltTexture` ×790 → ShapesFromXml, TextureLabels
- `ImposterExchange` ×689 → Block, ShapesFromXml, TextureLabels
- `LightOpacity` ×632 → Block.PropLightOpacity
- `MirrorSibling` ×630 → Block, ShapesFromXml
- `Place` ×597 → BlocksFromXml
- `ImposterExclude` ×550 → Block
- `ImposterDontBlock` ×424 → Block
- `Path` ×356 → BlocksFromXml
- `MaterialHitpointMultiplier` ×309 → ShapesFromXml
- `class=UpgradeBlock` ×214
- `ItemCount` ×214 → Block.PropUpgradeBlockItemCount
- `ToBlock` ×155 → Block.PropUpgradeBlockToBlock
- `Item` ×155 → ItemActionRepair, Explosion, ExplosionDamageArea
- `UpgradeHitCount` ×155 → ItemActionRepair
- `DowngradeFX` ×98 → Block
- `CopyPaintOnDowngrade` ×98 → Block
- `DowngradeBlock` ×90 → Block.PropDowngradeBlock
- `ShapeMenu` ×63
- `MultiBlockDim` ×60 → Block.PropMultiBlockDim
- `StabilitySupport` ×55 → BlocksFromXml, MaterialsFromXml, XUiM_ItemStack
- `ShowModelOnFall` ×55 → Block.PropShowModelOnFall
- `CanBlocksReplace` ×55 → Block.PropCanBlocksReplace
- `CreativeMode` ×30 → ItemClass.PropCreativeMode, Block.PropCreativeMode
- `DisplayType` ×29 → ItemClass.PropDisplayType, Block.PropDisplayType
- `VehicleHitScale` ×26 → Block.PropVehicleHitScale
- `HandleFace` ×24 → Block
- `ModelOffset` ×23 → BlockShapeModelEntity, BlockShapeNew, BlockShapeInfo
- `ImposterExcludeAndStop` ×20 → Block
- `AllowAllRotations` ×8 → Block.PropAllowAllRotations
- `Class` ×8 → EntityClass.PropClass, WorldCreationData.PropWorldEnvironment_Class
- `Imposter` ×3
- `IsTerrainDecoration` ×3 → Block.PropIsTerrainDecoration
- `DestroyFX` ×2 → Block
- `Mesh` ×1 → EntityClass.PropMesh
- `BlockTag` ×1 → BlocksFromXml
- `AllowedRotations` ×1 → Block

## `signs.xml`

Библиотека вывесок (SignDataManager).

- Загрузчик: `SignDataManager.LoadDefaultLibrary`; cleanup: `null`; startup=False, send_to_clients=False, hot_reload=False
- Корневой тег `signs`; размер 65 KB; пример записей: Default Sign, Poopy Pants, Buy-N-Go, DP Gas, Gonuts Donuts, Bad & Ugly
- Классы: `SignDataManager` (SignDataManager.cs:13)
- Теги (количество): `layer`×285, `warp`×101, `sign`×8, `signs`×1
- Атрибуты по тегам:
  - `layer`: type(285), pos(285), rot(285), scale(285), color(285), mode(285), softness(221), dilate(221), sides(164), smoothness(164), starify(164), font(45), text(45), direction(45)
  - `warp`: type(101), rotation(60), offset(48), amount(42), width(33), radius(31), frequency(22), strength(21), sides(5), offsetScale(5), distance(2), exponent(2)
  - `sign`: guid(8), name(8), modified(8)
  - `signs`: version(1)

## `sounds.xml`

Звуки: `<SoundDataNode name>` → клипы, дистанции, громкость, группировка.

- Загрузчик: `SoundsFromXml.CreateSounds`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `Sounds`; размер 1506 KB; пример записей: crawlerstepbush, crawlerstepcloth, crawlerstepdirt, crawlerstepfern, crawlerstepgrass
- Классы: `SoundsFromXml` (SoundsFromXml.cs:8), `Manager` (Audio/Manager.cs:8)
- Заметки: Имена звуков используются во многих XML (Sound_*, `sound=`).
- Теги (количество): `AudioClip`×7954, `SoundDataNode`×2554, `MaxVoices`×2554, `MaxRepeatRate`×2554, `AudioSource`×2552, `LocalCrouchVolumeScale`×2538, `CrouchNoiseScale`×2538, `NoiseScale`×2538, `Noise`×1305, `LowestPitch`×656, `HighestPitch`×656, `maxVoicesPerEntity`×258, `runningvolumescale`×244, `Priority`×210, `Channel`×204, `NetworkAudioSource`×91, `MaxVoicesPerEntity`×48, `Source`×40
- Атрибуты по тегам:
  - `AudioClip`: ClipName(7954), Subtitle(1896), AltSound(301), profanity(182), Loop(87), AudioSourceName(5)
  - `SoundDataNode`: name(2554)
  - `MaxVoices`: value(2554)
  - `MaxRepeatRate`: value(2554)
  - `AudioSource`: name(2552)
  - `LocalCrouchVolumeScale`: value(2538)
  - `CrouchNoiseScale`: value(2538)
  - `NoiseScale`: value(2538)
  - `Noise`: ID(1305), time(1305), noise(1304), muffled_when_crouched(1172), heat_map_strength(347), heat_map_time(347), volume(1)
  - `LowestPitch`: name(656)

## `spawning.xml`

Биомный спавн: по биому/времени/тегам POI: `<biome name><spawn id maxcount respawndelay time entitygroup tags notags type>`. Не отправляется клиентам.

- Загрузчик: `LoadSpawning`; cleanup: `CleanupSpawning`; startup=False, send_to_clients=False, hot_reload=False
- Корневой тег `spawning`; размер 25 KB; пример записей: pine_forest, burnt_forest, desert, snow, wasteland, Dog_Sm_Territorial
- Классы: `LoadSpawning`, `BiomeSpawnEntityGroupList` (BiomeSpawnEntityGroupList.cs:3), `SpawnManagerBiomes` (SpawnManagerBiomes.cs:4)
- Теги (количество): `property`×227, `spawn`×57, `entityspawner`×27, `day`×27, `biome`×5, `spawning`×1
- Атрибуты по тегам:
  - `spawn`: id(57), maxcount(57), respawndelay(57), time(57), entitygroup(57), notags(24), tags(20), type(19)
  - `entityspawner`: name(27), dynamic(4), wrapMode(4)
  - `day`: value(27)
  - `biome`: name(5)

**Словарь `<property name=…>` (10 имён; имя ×кол-во → читает)**

- `ResetToday` ×27 → EntitySpawnerClass.PropResetToday
- `EntityGroupName` ×27 → EntitySpawnerClass.PropEntityGroupName
- `TotalAlive` ×27 → EntitySpawnerClass.PropTotalAlive
- `TotalPerWave` ×27 → EntitySpawnerClass.PropTotalPerWave
- `DelayBetweenSpawns` ×26 → EntitySpawnerClass.PropDelayBetweenSpawns
- `Time` ×23 → EntitySpawnerClass.PropTime
- `DaysToRespawnIfPlayerLeft` ×23 → EntitySpawnerClass.PropDaysToRespawnIfPlayerLeft
- `AttackPlayerAtOnce` ×23 → EntitySpawnerClass.PropAttackPlayerAtOnce
- `Territorial` ×12 → EntitySpawnerClass.PropTerritorial
- `TerritorialRange` ×12 → EntitySpawnerClass.PropTerritorialRange

## `subtitles.xml`

Субтитры к звукам/видео. Клиент-only.

- Загрузчик: `SoundsFromXml.LoadSubtitleXML`; cleanup: `null`; startup=True, send_to_clients=False, hot_reload=False
- Корневой тег `Subtitles`; размер 204 KB; пример записей: trader_hugh_firstgreet_01, trader_hugh_firstgreet_02, trader_hugh_firstgreet_03, trader_hugh_greeting_01, trader_hugh_greeting_02
- Классы: `SoundsFromXml` (SoundsFromXml.cs:8)
- Теги (количество): `Subtitle`×1336, `Color`×3, `Subtitles`×1, `SpeakerColors`×1
- Атрибуты по тегам:
  - `Subtitle`: name(1336), speakerLocId(1336), speakerColor(1336), contentLocId(1336)
  - `Color`: name(3), value(3)

## `toolbelt.xml`

Раскладка панели быстрого доступа (слотов на панель/страниц).

- Загрузчик: `ToolbeltFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `toolbelt`; размер 0 KB; пример записей: —
- Классы: `ToolbeltFromXml` (ToolbeltFromXml.cs:5)
- Теги (количество): `toolbelt`×1, `editorconfig`×1, `slots`×1
- Атрибуты по тегам:
  - `slots`: slot_per_bar(1), bar_per_page(1), page_count(1)

## `traders.xml`

Торговцы: наценки, `traderstage_template`, `<trader name id>` со списками лута/ассортимента.

- Загрузчик: `LoadTraders`; cleanup: `TraderInfo.Cleanup`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `traders`; размер 65 KB; пример записей: 1, 6, 2, 7
- Классы: `TraderInfo` (TraderInfo.cs:5), `TradersFromXml` (TradersFromXml.cs:6)
- Теги (количество): `item`×972, `entry`×117, `trader_item_group`×58, `traderstage_template`×37, `trader_items`×14, `trader_info`×10, `traders`×1, `traderstage_templates`×1, `trader_item_groups`×1
- Атрибуты по тегам:
  - `item`: name(774), count(469), group(198), quality(130), unique_only(84), prob(51)
  - `entry`: min(117), max(117), quality(117)
  - `trader_item_group`: name(58), count(13)
  - `traderstage_template`: name(37)
  - `trader_items`: count(12)
  - `trader_info`: id(10), reset_interval(10), open_time(6), close_time(6), override_buy_markup(4), allow_sell(4), override_sell_markup(2), is_vending(2), player_owned(1), rentable(1), rent_cost(1), rent_time(1)
  - `traders`: buy_markup(1), sell_markdown(1), quality_mod(1), currency_item(1), quest_tier_mod(1)

## `twitch.xml`

Twitch: действия/голосования (`<twitch_action>`, `<twitch_vote>`, пресеты, очереди).

- Загрузчик: `TwitchActionsFromXml.CreateTwitchActions`; cleanup: `CleanupTwitch`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `twitch`; размер 439 KB; пример записей: none, casual, standard, hardcore, bits_only, Commands
- Классы: `TwitchAction` (Twitch/TwitchAction.cs:8), `TwitchVote` (Twitch/TwitchVote.cs:6), `TwitchActionsFromXml` (TwitchActionsFromXml.cs:6)
- Теги (количество): `property`×6113, `cooldown_addition`×381, `action`×352, `vote_entry`×339, `random_group`×23, `cooldown_entry`×17, `requirement`×13, `tip`×11, `category`×10, `vote_type`×6, `actions_preset`×5, `cooldown_preset`×5, `votes_preset`×4, `cooldown_modifier`×2, `twitch`×1
- Атрибуты по тегам:
  - `cooldown_addition`: name(381), time(381), is_action(17)
  - `action`: name(352), extends(211)
  - `vote_entry`: name(339), extends(326)
  - `random_group`: name(23), random_count(23)
  - `cooldown_entry`: cooldown_max(17), end(14), cooldown_time(14), start(14)
  - `tip`: name(11)
  - `category`: name(10), display_name(10), icon(9), show_command_list(1), always_show_in_menu(1)
  - `vote_type`: name(6)
  - `actions_preset`: name(5), title_key(5), description_key(4), is_empty(1), description(1), default(1), allow_point_generation(1), enabled(1), use_helper_reward(1), show_new_commands(1)

**Словарь `<property name=…>` (75 имён; имя ×кол-во → читает)**

- `event_name` ×671 → RequirementEventActive.PropEventName, TwitchVote.PropEventName
- `start_gamestage` ×540 → TwitchVote.PropStartGameStage, TwitchAction.PropStartGameStage
- `title_key` ×399 → TwitchVoteType.PropTitleKey, TwitchVote.PropTitleKey
- `description_key` ×388 → QuestClass.PropDescriptionKey, TwitchVote.PropDescriptionKey
- `command` ×346 → TwitchAction.PropCommand
- `command_key` ×346 → TwitchAction.PropCommandKey
- `default_cost` ×319 → TwitchAction.PropDefaultCost
- `cooldown` ×287 → TwitchAction.PropCooldown
- `title_var_key` ×276 → TwitchVote.PropTitleVarKey
- `group` ×227 → TwitchVoteType.PropGroup, TwitchVote.PropGroup
- `presets` ×214 → TwitchVoteType.PropPresets, TwitchVote.PropPresets
- `end_gamestage` ×214 → TwitchVote.PropEndGameStage
- `point_type` ×181 → ActionTwitchAddPoints.PropPointType, TwitchAction.PropPointTypes
- `display_var_key` ×167 → TwitchVote.PropDisplayVarKey
- `category` ×146 → QuestClass.PropCategory, GameEventActionSequence.PropCategory
- `is_positive` ×122 → TwitchAction.PropIsPositive
- `cooldown_blocked` ×120 → TwitchAction.PropCooldownBlocked
- `special_requirement` ×96 → TwitchAction.PropSpecialRequirement
- `random_group` ×89 → TwitchAction.PropRandomGroup
- `title` ×85 → RewardShowMessageWindow.PropTitle, QuestActionShowMessageWindow.PropTitle
- `play_bit_sound` ×83 → TwitchAction.PropPlayBitSound
- `twitch_notify` ×83 → TwitchAction.PropTwitchNotify
- `only_show_in_preset` ×83 → TwitchAction.PropOnlyShowInPreset
- `display_category` ×60 → TwitchAction.PropDisplayCategory
- `enabled` ×44 → TwitchVoteType.PropEnabled, TwitchVote.PropEnabled
- `cooldown_add_amount` ×44 → TwitchAction.PropCooldownAddAmount
- `vote_type` ×44 → ObjectiveTwitchVote.PropVoteType, ActionTwitchStartVote.PropVoteType
- `title_format_key` ×37 → TwitchVote.PropTitleFormatKey
- `add_cooldown` ×35 → TwitchAction.PropAddCooldown
- `vote_cooldown_add` ×33 → TwitchAction.PropVoteCooldownAddition
- `waiting_blocked` ×29 → TwitchAction.PropWaitingBlocked
- `title_color` ×29 → TwitchVote.PropTitleColor
- `streamer_only` ×24 → TwitchAction.PropStreamerOnly
- `min_respawn_count` ×24 → TwitchAction.PropMinRespawnCount
- `max_respawn_count` ×24 → TwitchAction.PropMaxRespawnCount
- `display_type` ×19 → TwitchVote.PropDisplayType
- `display` ×18 → TwitchVote.PropDisplay
- `line1_desc` ×13 → TwitchVote.PropVoteLine1
- `line2_desc` ×13 → TwitchVote.PropVoteLine2
- `ignore_discount` ×10 → TwitchAction.PropIgnoreDiscount
- `description_format_key` ×9 → TwitchVote.PropDescriptionFormatKey
- `display_format_key` ×9 → TwitchVote.PropDisplayFormatKey
- `display_key` ×8 → TwitchVote.PropDisplayKey
- `buff_name` ×7 → RequirementHasBuff.PropBuffName, ActionAddBuff.PropBuffName
- `invert` ×7 → BaseRequirement.PropInvert, BaseTwitchRequirement.PropInvert
- `vote_tip` ×7 → TwitchVote.PropVoteTip
- `show_in_action_list` ×6 → TwitchAction.PropShowInActionList
- `sandbox_option` ×6 → TwitchRequirementSandboxFloat.PropSandbox, TwitchRequirementSandboxBool.PropSandbox
- `hide_action` ×6 → BaseTwitchRequirement.PropHidesAction
- `delay_notify` ×6 → TwitchAction.PropDelayNotify
- `icon` ×6 → QuestClass.PropIcon, TwitchVoteType.PropIcon
- `line1_desc_key` ×6 → TwitchVote.PropVoteLine1Key
- `name` ×5 → QuestClass.PropName, RequirementInPOI.PropPOINames
- `replaces` ×4 → TwitchAction.PropReplaces
- `max_times_per_day` ×4 → TwitchVoteType.PropMaxTimesPerDay, TwitchVote.PropMaxTimesPerDay
- `operation` ×3 → BaseOperationLootEntryRequirement.PropOperation, BaseOperationRequirement.PropOperation
- `value` ×3 → BaseQuestAction.PropValue, BaseReward.PropValue
- `start_cooldown` ×3 → CooldownPreset.PropStartCooldown
- `death_cooldown` ×3 → CooldownPreset.PropDeathCooldown
- `bm_start_offset` ×3 → CooldownPreset.PropBMStartOffset
- `bm_end_offset` ×3 → CooldownPreset.PropBMEndOffset
- `cooldown_type` ×2 → CooldownPreset.PropCooldownType
- `blood_moon_allowed` ×2 → TwitchVoteType.PropBloodMoonAllowed
- `action_lockout` ×2 → TwitchVoteType.PropActionLockout
- `is_crate` ×1
- `update_rate` ×1 → BuffsFromXml
- `is_default` ×1 → CooldownPreset.PropIsDefault
- `use_mystery` ×1 → TwitchVoteType.PropUseMystery
- `allowed_start_hour` ×1 → ObjectiveRallyPoint.PropAllowedStartTime, TwitchVoteType.PropAllowedStartHour
- `allowed_end_hour` ×1 → ObjectiveRallyPoint.PropAllowedEndTime, TwitchVoteType.PropAllowedEndHour
- `blood_moon_day` ×1 → TwitchVoteType.PropBloodMoonDay
- `cooldown_on_end` ×1 → TwitchVoteType.PropCooldownOnEnd
- `is_boss` ×1 → TwitchVoteType.PropIsBoss
- `allowed_with_actions` ×1 → TwitchVoteType.PropAllowedWithActions
- `vote_choice_count` ×1 → TwitchVoteType.PropVoteChoiceCount

## `twitch_events.xml`

Twitch-события (подписки, рейды и т.п.) и их пресеты.

- Загрузчик: `TwitchActionsFromXml.CreateTwitchEvents`; cleanup: `CleanupTwitchEvents`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `twitch_events`; размер 22 KB; пример записей: none, casual, standard, hardcore
- Классы: `TwitchActionsFromXml` (TwitchActionsFromXml.cs:6)
- Теги (количество): `gift_sub_event`×20, `raid_event`×11, `sub_event`×8, `events_preset`×4, `channel_point_event`×3, `hype_train_event`×3, `twitch_events`×1
- Атрибуты по тегам:
  - `gift_sub_event`: event_title(20), event_title_key(20), event_name(20), start_amount(20), safe_allowed(20), vote_allowed(20), presets(20), pimp_pot_add(20), end_amount(17), cooldown_allowed(13)
  - `raid_event`: event_title(11), event_title_key(11), event_name(11), start_amount(11), safe_allowed(11), vote_allowed(11), presets(11), pimp_pot_add(11), end_amount(8), cooldown_allowed(7)
  - `sub_event`: event_title(8), event_title_key(8), event_name(8), start_amount(8), sub_tier(8), safe_allowed(8), cooldown_allowed(8), vote_allowed(8), presets(8), pimp_pot_add(8)
  - `events_preset`: name(4), title_key(4), description_key(3), is_empty(1), default(1)
  - `channel_point_event`: channel_point_title(3), channel_point_title_key(3), event_title(3), event_title_key(3), presets(3), event_name(2), safe_allowed(2), vote_allowed(2), cost(2), global_cooldown(2), max_per_user_per_stream(2), starting_cooldown_allowed(1), pp_add_amount(1), cooldown_add(1)
  - `hype_train_event`: event_title(3), event_title_key(3), event_name(3), start_amount(3), safe_allowed(3), vote_allowed(3), reward_amount(3), reward_type(3), presets(3)

## `ui_display.xml`

Как показывать характеристики в окне информации о предмете: `item_display_info display_type → display_entry name (passive-имя) title_key tags …`.

- Загрузчик: `LoadUIDisplayInfo`; cleanup: `UIDisplayInfoManager.Reset`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `ui_display_info`; размер 107 KB; пример записей: —
- Классы: `UIDisplayInfoManager` (UIDisplayInfoManager.cs:3), `UIDisplayInfoFromXml` (UIDisplayInfoFromXml.cs:5)
- Заметки: Чтобы новая стата/пассивка появилась в тултипе, её нужно добавить сюда (+ локализация). Reload разрешён.
- Теги (количество): `display_entry`×627, `item_display_info`×223, `crafting_category`×31, `trader_category`×10, `crafting_category_list`×7, `ui_display_info`×1, `item_display`×1, `character_stat_display`×1, `crafting_category_display`×1, `trader_category_display`×1
- Атрибуты по тегам:
  - `display_entry`: name(627), title_key(627), display_type(346), display_leading_plus(148), tags(147), negative_preferred(60), show_inverted(13)
  - `item_display_info`: display_type(223), display_group(223), extends(65)
  - `crafting_category`: name(31), icon(31), display_name(31)
  - `trader_category`: name(10), icon(10), display_name(10)
  - `crafting_category_list`: display_type(7)

## `utilityai.xml`

Utility AI (UAI): решения/задачи/соображения для NPC/дронов.

- Загрузчик: `UAIFromXml.Load`; cleanup: `UAIFromXml.Cleanup`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `utility_ai`; размер 5 KB; пример записей: —
- Классы: `UAIFromXml` (UAIFromXml.cs:8), `UAIBase` (UAI/UAIBase.cs:6)
- Заметки: Описание в комментарии в начале файла.
- Теги (количество): `consideration`×39, `action`×15, `task`×15, `ai_package`×4, `utility_ai`×1, `ai_packages`×1
- Атрибуты по тегам:
  - `consideration`: class(39), max(24), flip_y(18), min(14), type(11)
  - `action`: name(15), weight(15), distance(1)
  - `task`: class(15), run(7), action_index(4), max_distance(2)
  - `ai_package`: name(4)

## `vehicles.xml`

Транспорт: `<vehicle name>` с `<property>` (двигатель, передачи, топливо) и частями `class=VP*`.

- Загрузчик: `VehiclesFromXml.Load`; cleanup: `Vehicle.Cleanup`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `vehicles`; размер 32 KB; пример записей: vehicleGyrocopter, vehicleJokeblimp, vehicleBicycle, vehicleMinibike, vehicleMotorcycle, vehicleTruck4x4
- Классы: `Vehicle` (Vehicle.cs:6), `VehiclesFromXml` (VehiclesFromXml.cs:6), `VehiclePart` (VehiclePart.cs:5)
- Заметки: Комментарий в начале файла объясняет передачи/RPM.
- Теги (количество): `property`×562, `vehicle`×6, `vehicles`×1
- Атрибуты по тегам:
  - `vehicle`: name(6)

**Словарь `<property name=…>` (118 имён; имя ×кол-во → читает)**

- `class` ×48 → EAISetNearestEntityAsTarget, GameEventsFromXml, UAIFromXml
- `mod` ×24 → Vehicle, VehiclePart
- `modT` ×23 → VPHeadlight, VehiclePart
- `position` ×14 → SpawnNearFriendsListEntryController, CamPositionsListEntryController, DynamicPrefabDecorator
- `rotation` ×14 → DynamicPrefabDecorator, XUiView, SpawnPointManager
- `exit` ×14 → EntityVehicle, TelnetConnection
- `pose` ×13 → Vehicle
- `transform` ×13 → EntityVehicle, VehiclePart
- `torqueScale_motor_brake` ×13 → EntityVehicle
- `tireTransform` ×10 → EntityVehicle
- `paint` ×8 → BlockTexturesFromXML, VehiclePart
- `trigger` ×8 → BlockGameEvent, MinEventActionBase, BlockLight
- `type` ×8 → EntityClass, SaveDataSlot, DynamicPrefabDecorator
- `cameraDistance` ×6 → Vehicle
- `cameraTurnRate` ×6 → Vehicle
- `steerRate` ×6 → Vehicle
- `steerCenteringRate` ×6 → Vehicle
- `tiltAngleMax` ×6 → Vehicle
- `tiltThreshold` ×6 → Vehicle
- `tiltDampening` ×6 → Vehicle
- `tiltDampenThreshold` ×6 → Vehicle
- `tiltUpForce` ×6 → Vehicle
- `upAngleMax` ×6 → Vehicle
- `upForce` ×6 → Vehicle
- `motorTorque_turbo` ×6 → Vehicle
- `velocityMax_turbo` ×6 → Vehicle
- `brakeTorque` ×6 → Vehicle
- `unstickForce` ×6 → Vehicle
- `hornSound` ×6 → Vehicle
- `honkEvent` ×6 → Vehicle
- `class=handlebars` ×6
- `IKHandLPosition` ×6
- `IKHandLRotation` ×6
- `IKHandRPosition` ×6
- `IKHandRRotation` ×6
- `class=seat0` ×6
- `force` ×6 → EntityVehicle, MinEventActionRagdoll
- `class=storage` ×6
- `waterDrag_y_velScale_velMaxScale` ×5 → Vehicle
- `recipeName` ×5 → Vehicle
- `class=chassis` ×5
- `class=engine` ×5
- `particleDamaged` ×5 → VPEngine, VPPedals
- `particleBroken` ×5 → VPEngine, VPPedals
- `fuelKmPerL` ×5 → VPEngine
- `gear1` ×5
- `sound_start` ×5 → VPEngine
- `sound_shut_off` ×5 → VPEngine
- `sound_no_fuel_shut_off` ×5 → VPEngine
- `class=fuelTank` ×5
- `capacity` ×5 → VPFuelTank, ConcurrentHashSet, HashSetLong
- `class=wheel0` ×5
- `class=wheel1` ×5
- `class=headlight` ×5
- `bright` ×5 → VPHeadlight
- `modOnT` ×5 → VPHeadlight
- `modMatEmissive` ×5 → VPHeadlight
- `particleOn` ×4 → VPEngine
- `foodDrain` ×4 → VPEngine
- `class=seat1` ×4
- `wheelPtlScale` ×4 → Vehicle
- `steerAngle` ×4 → VPSteering
- `tireSuspensionPercent` ×4 → EntityVehicle
- `modRBT` ×3 → VehiclePart
- `modHideT` ×3 → VehiclePart
- `matT` ×3 → VPHeadlight
- `matEmissive` ×3 → VPHeadlight
- `hopForce` ×3 → Vehicle
- `tailEmissive` ×3 → VPHeadlight
- `steerMaxAngle` ×2 → VPSteering
- `rpmAccel_min_max` ×2 → EntityVehicle
- `rpmMax` ×2 → EntityVehicle
- `rpmDrag` ×2 → EntityVehicle
- `axis` ×2 → EntityVehicle
- `class=wheel2` ×2
- `class=armor` ×2
- `TODOmodRBT` ×2
- `mesh` ×2 → SimpleMeshFile, SimpleMeshDataArray, DynamicMeshData
- `steerAngleMax` ×2 → Vehicle
- `bounceSound` ×2 → EntityVehicle
- `slideSound` ×2 → EntityVehicle
- `gear2` ×2
- `gear3` ×2
- `gear4` ×2
- `steerTransform` ×2 → EntityVehicle
- `airDrag_velScale_angVelScale` ×1 → Vehicle
- `waterLift_y_depth_force` ×1 → Vehicle
- `modHideRBT` ×1
- `class=motor0` ×1
- `class=motor1` ×1
- `engine` ×1 → EntityVehicle, Vehicle
- `engineOffPer` ×1 → EntityVehicle
- `turbo` ×1 → EntityVehicle
- `class=force0` ×1
- `ceiling` ×1 → EntityVehicle
- `class=force1` ×1
- `class=force2` ×1
- `class=force3` ×1
- `class=force4` ×1
- `class=force5` ×1
- `class=fuelsaver` ×1
- `waterY_VelMaxScale` ×1
- `particle_transform` ×1 → Vehicle
- `part_damage_reduction` ×1
- `class=pedals` ×1
- `IKFootLPosition` ×1
- `IKFootLRotation` ×1
- `IKFootRPosition` ×1
- `IKFootRRotation` ×1
- `pedalSound` ×1 → VPPedals
- `staminaDrain` ×1 → VPPedals
- `class=seat2` ×1
- `class=seat3` ×1
- `class=seat4` ×1
- `modRot` ×1 → VehiclePart
- `class=seat5` ×1
- `class=wheel3` ×1
- `class=plow` ×1

## `videos.xml`

Видео (туториал/кат-сцены).

- Загрузчик: `VideoFromXML.CreateVideos`; cleanup: `null`; startup=True, send_to_clients=False, hot_reload=False
- Корневой тег `Videos`; размер 0 KB; пример записей: —
- Классы: `VideoFromXML` (VideoFromXML.cs:4)
- Теги (количество): `Videos`×1

## `weathersurvival.xml`

Погодное выживание: температура по высоте и пр.

- Загрузчик: `LoadWeather`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=False
- Корневой тег `weathersurvival`; размер 0 KB; пример записей: —
- Классы: `LoadWeather`, `WeatherManager` (WeatherManager.cs:7)
- Теги (количество): `weathersurvival`×1, `TemperatureHeight`×1
- Атрибуты по тегам:
  - `TemperatureHeight`: height(1), addDegrees(1)

## `worldglobal.xml`

Глобальные настройки мира/окружения (освещение, туман, небо). Reload разрешён.

- Загрузчик: `WorldGlobalFromXml.Load`; cleanup: `null`; startup=False, send_to_clients=True, hot_reload=True
- Корневой тег `worldglobal`; размер 0 KB; пример записей: —
- Классы: `WorldGlobalFromXml` (WorldGlobalFromXml.cs:5)
- Теги (количество): `property`×14, `worldglobal`×1, `environment`×1

**Словарь `<property name=…>` (14 имён; имя ×кол-во → читает)**

- `ambientEquatorScale` ×1 → WorldEnvironment
- `ambientGroundScale` ×1 → WorldEnvironment
- `ambientSkyScale` ×1 → WorldEnvironment
- `ambientSkyDesat` ×1 → WorldEnvironment
- `ambientMoon` ×1 → WorldEnvironment
- `ambientInsideSpeed` ×1 → WorldEnvironment
- `ambientInsideThreshold` ×1 → WorldEnvironment
- `ambientInsideEquatorScale` ×1 → WorldEnvironment
- `ambientInsideGroundScale` ×1 → WorldEnvironment
- `ambientInsideSkyScale` ×1 → WorldEnvironment
- `fogPower` ×1 → WorldEnvironment
- `fogWater` ×1 → WorldEnvironment
- `fogWaterColor` ×1 → WorldEnvironment
- `test` ×1 → WorldEnvironment
