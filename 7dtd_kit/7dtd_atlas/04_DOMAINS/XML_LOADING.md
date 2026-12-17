# Домен XML_LOADING: Парсеры XML (*FromXml), WorldStaticData, XmlFile, DynamicProperties

Типов (с вложенными): 122; верхнего уровня: 90; файлов: 90; строк кода ≈ 21048.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **XUiFromXml** (`XUiFromXml.cs:12`, 1212 LOC) — Парсер XUi XML: резолв controller="X" → XUiC_X (префикс XUiC_), биндинги {…}, стили/шаблоны
- **DynamicProperties** (`DynamicProperties.cs:13`, 1125 LOC) — Словарь <property name value [param1]> + <property class=…> (вложенные); GetString/GetInt/GetFloat/GetBool/Contains/GetParam1, CopyFrom — основа ItemClass/Block/EntityClass.Properties
- **WorldStaticData** (`WorldStaticData.cs:14`, 1007 LOC) — ГЛАВНЫЙ загрузчик статических данных: таблица xmlsToLoad (50 XML → загрузчик), Init, LoadAllXmlsCo, рассылка/приём XML клиентам, горячая перезагрузка
- **BlocksFromXml** (`BlocksFromXml.cs:8`, 601 LOC) — Парсер blocks.xml (CreateBlock: Class/Place/Shape, Extends, drops)
- **LootFromXml** (`LootFromXml.cs:7`, 477 LOC) — Парсер loot.xml (+LootEntryRequirement*)
- **ProgressionFromXml** (`ProgressionFromXml.cs:5`, 414 LOC) — Парсер progression.xml
- **ItemClassesFromXml** (`ItemClassesFromXml.cs:8`, 385 LOC) — Парсер items.xml (parseItem: Extends, Class, property, ActionN, effect_group, stats) + CreateItemsFromBlocks
- **ItemModificationsFromXml** (`ItemModificationsFromXml.cs:8`, 283 LOC) — Парсер item_modifiers.xml
- **XmlFile** (`XmlFile.cs:13`, 246 LOC) — Обёртка загруженного XML-документа (имя, XmlDocument, патчи)
- **DictionarySave** (`DictionarySave.cs:6`, 213 LOC) — Словарь с сохранением в поток (утилита сейвов)
- **EntityClassesFromXml** (`EntityClassesFromXml.cs:6`, 176 LOC) — Парсер entityclasses.xml
- **BuffsFromXml** (`BuffsFromXml.cs:6`, 169 LOC) — Парсер buffs.xml → BuffClass

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AIDirectorEventsFromXml | class | MonoBehaviour | AIDirectorEventsFromXml.cs:3 | 12 | парсер XML |
| ArmorData | class | IXMLData | XMLData.Item/ArmorData.cs:11 | 238 | методы: GetDisplayValues |
| ArmorData.Parser | class |  | XMLData.Item/ArmorData.cs:14 | 154 | методы: Parse |
| AttributesData | class | IXMLData | XMLData.Item/AttributesData.cs:11 | 340 | методы: GetDisplayValues |
| AttributesData.Parser | class |  | XMLData.Item/AttributesData.cs:14 | 211 | методы: Parse |
| BiomeSpawningFromXml | class |  | BiomeSpawningFromXml.cs:5 | 79 | парсер XML |
| BlockNode | class |  | XMLEditing/BlockNode.cs:8 | 151 | методы: AddChild, TryGetPropertyParent, TryGetModelOffset, ShapeSupportsModelOffset |
| BlockNode.ElementInfo | class |  | XMLEditing/BlockNode.cs:21 | 11 |  |
| BlockNode.ModelOffsetType | enum |  | XMLEditing/BlockNode.cs:10 | 10 | enum (7): None, Explicit, ShapeNew, ShapeModelEntity, ShapeExt3dModel, ShapeOther… |
| BlockNodeMap | class | IEnumerable<KeyValuePair<string, BlockNode>>, IEnumerable | XMLEditing/BlockNodeMap.cs:9 | 118 | методы: GetEnumerator, TryGetValue, PopulateFromFile, PopulateFromRoot, Refresh |
| BlockPlaceholdersFromXml | class |  | BlockPlaceholdersFromXml.cs:5 | 69 |  |
| BlocksFromXml | class |  | BlocksFromXml.cs:8 | 601 | Парсер blocks.xml (CreateBlock: Class/Place/Shape, Extends, drops) |
| BlockTexturesFromXML | class |  | BlockTexturesFromXML.cs:5 | 50 |  |
| boolParser | class |  | XMLData.Parsers/boolParser.cs:5 | 24 | методы: Parse, Unparse |
| BuffsFromXml | class |  | BuffsFromXml.cs:6 | 169 | Парсер buffs.xml → BuffClass |
| ChallengesFromXml | class |  | ChallengesFromXml.cs:7 | 186 |  |
| ColorMappingData | class | IXMLData | XMLData/ColorMappingData.cs:7 | 22 |  |
| ColorMappingsFromXml | class | MonoBehaviour | ColorMappingsFromXml.cs:7 | 30 | парсер XML |
| ColorParser | class |  | XMLData.Parsers/ColorParser.cs:7 | 44 | методы: Parse, Unparse |
| DamageBonusData | class | IXMLData | XMLData.Item/DamageBonusData.cs:11 | 476 | методы: GetDisplayValues |
| DamageBonusData.Parser | class |  | XMLData.Item/DamageBonusData.cs:14 | 287 | методы: Parse |
| DataItem | class | IDataItem | DataItem.cs:4 | 95 | методы: ToString, Equals, GetHashCode |
| DataItem.OnChangeDelegate | delegate |  | DataItem.cs:6 | 1 | delegate: public delegate void OnChangeDelegate(T _oldValue, T _newValue) |
| DialogFromXml | class |  | DialogFromXml.cs:5 | 290 |  |
| DictionarySave | class | IMemoryPackable<DictionarySave<T1, T2>>, IMemoryPackFormatte | DictionarySave.cs:6 | 213 | Словарь с сохранением в поток (утилита сейвов) |
| DictionarySave.DictionaryRemoveCallback | delegate |  | DictionarySave.cs:9 | 1 | delegate: public delegate void DictionaryRemoveCallback(T1 _o) |
| DictionarySave.DictionarySaveFormatter | class | MemoryPackFormatter<DictionarySave<T1, T2>> | DictionarySave.cs:11 | 16 | методы: Serialize, Deserialize |
| DMSContentFromXml | class |  | DMSContentFromXml.cs:7 | 68 |  |
| doubleParser | class |  | XMLData.Parsers/doubleParser.cs:5 | 16 | методы: Parse, Unparse |
| DynamicProperties | class | IMemoryPackable<DynamicProperties>, IMemoryPackFormatterRegi | DynamicProperties.cs:13 | 1125 | Словарь <property name value [param1]> + <property class=…> (вложенные); GetString/GetInt/GetFloat/GetBool/Contains/GetParam1, CopyFrom — основа ItemClass/Block/EntityCla |
| DynamicProperties.DynamicPropertiesFormatter | class | MemoryPackFormatter<DynamicProperties> | DynamicProperties.cs:16 | 16 | методы: Serialize, Deserialize |
| EItemGroup | enum |  | XMLData.Item/EItemGroup.cs:3 | 6 | enum (3): Misc, Resources, Weapons |
| EntityClassesFromXml | class |  | EntityClassesFromXml.cs:6 | 176 | Парсер entityclasses.xml |
| EntityGroupsFromXml | class |  | EntityGroupsFromXml.cs:7 | 132 |  |
| EntitySpawnerClassesFromXml | class |  | EntitySpawnerClassesFromXml.cs:4 | 58 | парсер XML |
| EnumParser | class |  | XMLData.Parsers/EnumParser.cs:5 | 12 | методы: Parse, Unparse |
| EPartType | enum |  | XMLData.Item/EPartType.cs:3 | 8 | enum (5): None, Stock, Receiver, Pump, Barrel |
| EventsFromXml | class |  | EventsFromXml.cs:7 | 275 |  |
| EventsFromXml.EventDefinition | struct |  | EventsFromXml.cs:9 | 28 |  |
| EventsFromXml.SpecialDateDelegate | delegate |  | EventsFromXml.cs:38 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate DateTime SpecialDateDelegate(str |
| ExplosionData | class | IXMLData | XMLData.Item/ExplosionData.cs:11 | 238 | методы: GetDisplayValues |
| ExplosionData.Parser | class |  | XMLData.Item/ExplosionData.cs:14 | 154 | методы: Parse |
| floatParser | class |  | XMLData.Parsers/floatParser.cs:5 | 16 | методы: Parse, Unparse |
| GameEventsFromXml | class |  | GameEventsFromXml.cs:9 | 488 |  |
| GameStagesFromXml | class |  | GameStagesFromXml.cs:5 | 165 |  |
| GameStagesFromXml.Group | struct |  | GameStagesFromXml.cs:7 | 9 |  |
| IDataItem | interface |  | IDataItem.cs:1 | 6 | интерфейс: ToString |
| IncorrectAttributeOccurrenceException | class | XmlParserException | XMLData.Exceptions/IncorrectAttributeOccurrenceException.cs:3 | 7 |  |
| intParser | class |  | XMLData.Parsers/intParser.cs:3 | 12 | методы: Parse, Unparse |
| InvalidValueException | class | XmlParserException | XMLData.Exceptions/InvalidValueException.cs:5 | 12 |  |
| ItemActionData | class | IXMLData | XMLData.Item/ItemActionData.cs:11 | 2988 | ItemAction Class="Data" |
| ItemActionData.Parser | class |  | XMLData.Item/ItemActionData.cs:14 | 1680 | методы: Parse |
| ItemClassesFromXml | class |  | ItemClassesFromXml.cs:8 | 385 | Парсер items.xml (parseItem: Extends, Class, property, ActionN, effect_group, stats) + CreateItemsFromBlocks |
| ItemData | class | IXMLParserBase, IXMLData | XMLData.Item/ItemData.cs:13 | 1383 | методы: GetDisplayValues |
| ItemData.DataItemArrayAction | class |  | XMLData.Item/ItemData.cs:54 | 37 |  |
| ItemData.DataItemArrayRepairTools | class |  | XMLData.Item/ItemData.cs:16 | 37 |  |
| ItemData.Parser | class |  | XMLData.Item/ItemData.cs:92 | 1037 | методы: Parse, ParseXml |
| ItemModificationsFromXml | class |  | ItemModificationsFromXml.cs:8 | 283 | Парсер item_modifiers.xml |
| IXMLData | interface |  | XMLData/IXMLData.cs:3 | 3 | интерфейс |
| IXMLParserBase | interface |  | XMLData/IXMLParserBase.cs:3 | 3 | интерфейс |
| LootFromXml | class |  | LootFromXml.cs:7 | 477 | Парсер loot.xml (+LootEntryRequirement*) |
| MassFormatter | class | ValueFormatter<float> | XMLData.Formatters/MassFormatter.cs:3 | 7 | методы: FormatValue |
| MaterialBlockParser | class |  | XMLData.Parsers/MaterialBlockParser.cs:3 | 12 | методы: Parse, Unparse |
| MaterialsFromXml | class |  | MaterialsFromXml.cs:6 | 151 | парсер XML |
| MiscFromXml | class |  | MiscFromXml.cs:6 | 298 | парсер XML |
| MissingAttributeException | class | XmlParserException | XMLData.Exceptions/MissingAttributeException.cs:3 | 7 |  |
| MusicDataFromXml | class |  | MusicDataFromXml.cs:7 | 103 | парсер XML |
| NavObjectClassesFromXml | class |  | NavObjectClassesFromXml.cs:6 | 174 |  |
| NPCsFromXml | class |  | NPCsFromXml.cs:6 | 197 | парсер XML |
| OversizedConversionUtils | class |  | XMLEditing/OversizedConversionUtils.cs:9 | 436 | методы: AutoApplyOversizedConversion, ApplyOversizedConversion, ConvertBlocksToOversized, FindMultiBlockDimRootNodes |
| OversizedConversionUtils.ConversionDebugInfo | class |  | XMLEditing/OversizedConversionUtils.cs:11 | 98 | методы: Reset, Log, CountsToString, OnBlockModified, OnBaseBlockConverted |
| OversizedConversionUtils.ConversionDebugInfo.OffsetCounts | class |  | XMLEditing/OversizedConversionUtils.cs:13 | 20 |  |
| ParserUtils | class |  | XMLData/ParserUtils.cs:9 | 140 | методы: TryParseFloat, TryParseDouble, ParseBoolAttribute, ParseStringAttribute, ParseStringAttribute |
| ParserUtils.ConverterDelegate | delegate |  | XMLData/ParserUtils.cs:11 | 1 | delegate: public delegate bool ConverterDelegate<T>(string _in, out T _out) |
| PartsData | class | IXMLData | XMLData.Item/PartsData.cs:10 | 208 | методы: GetDisplayValues |
| PartsData.Parser | class |  | XMLData.Item/PartsData.cs:13 | 139 | методы: Parse |
| PhysicsBodiesFromXml | class |  | PhysicsBodiesFromXml.cs:6 | 36 |  |
| PreviewData | class | IXMLData | XMLData.Item/PreviewData.cs:11 | 214 | методы: GetDisplayValues |
| PreviewData.Parser | class |  | XMLData.Item/PreviewData.cs:13 | 161 | методы: Parse |
| ProgressionFromXml | class |  | ProgressionFromXml.cs:5 | 414 | Парсер progression.xml |
| PropNameConsts | class |  | XMLEditing/PropNameConsts.cs:3 | 12 |  |
| QualityInfoFromXml | class | MonoBehaviour | QualityInfoFromXml.cs:6 | 29 |  |
| QuestsFromXml | class |  | QuestsFromXml.cs:7 | 623 |  |
| Range | class |  | XMLData/Range.cs:3 | 27 | методы: ToString |
| RecipesFromXml | class |  | RecipesFromXml.cs:6 | 194 | парсер XML |
| RedefinedElementException | class | XmlParserException | XMLData.Exceptions/RedefinedElementException.cs:3 | 7 |  |
| SandboxOverridesFromXml | class |  | SandboxOverridesFromXml.cs:6 | 43 |  |
| SDCSArchetypesFromXml | class |  | SDCSArchetypesFromXml.cs:5 | 147 | парсер XML |
| ShapesFromXml | class |  | ShapesFromXml.cs:8 | 467 |  |
| ShapesFromXml.EDebugLevel | enum |  | ShapesFromXml.cs:102 | 6 | enum (3): Off, Normal, Verbose |
| ShapesFromXml.ShapeCategory | class | IComparable<ShapeCategory>, IEquatable<ShapeCategory> | ShapesFromXml.cs:10 | 91 | методы: Equals, Equals, GetHashCode, CompareTo, CompareTo |
| ShapesFromXml.TextureLabels | struct |  | ShapesFromXml.cs:109 | 10 |  |
| SoundsFromXml | class |  | SoundsFromXml.cs:8 | 248 |  |
| stringParser | class |  | XMLData.Parsers/stringParser.cs:3 | 12 | методы: Parse, Unparse |
| ToolbeltFromXml | class |  | ToolbeltFromXml.cs:5 | 64 |  |
| TradersFromXml | class |  | TradersFromXml.cs:6 | 385 | парсер XML |
| TwitchActionsFromXml | class |  | TwitchActionsFromXml.cs:6 | 1204 |  |
| UAIFromXml | class |  | UAIFromXml.cs:8 | 129 |  |
| UIDisplayInfoFromXml | class |  | UIDisplayInfoFromXml.cs:5 | 188 | парсер XML |
| UMAData | class | IXMLData | XMLData.Item/UMAData.cs:10 | 271 | методы: GetDisplayValues |
| UMAData.Parser | class |  | XMLData.Item/UMAData.cs:12 | 173 | методы: Parse |
| UnexpectedElementException | class | XmlParserException | XMLData.Exceptions/UnexpectedElementException.cs:3 | 7 |  |
| ValueFormatter | class |  | XMLData.Formatters/ValueFormatter.cs:3 | 9 | методы: FormatValue |
| Vector2Parser | class |  | XMLData.Parsers/Vector2Parser.cs:5 | 12 | методы: Parse, Unparse |
| Vector3Parser | class |  | XMLData.Parsers/Vector3Parser.cs:5 | 12 | методы: Parse, Unparse |
| VehiclesFromXml | class |  | VehiclesFromXml.cs:6 | 32 |  |
| VideoFromXML | class |  | VideoFromXML.cs:4 | 44 |  |
| WeatherSurvivalParametersFromXml | class |  | WeatherSurvivalParametersFromXml.cs:5 | 31 | парсер XML |
| WorldGlobalFromXml | class |  | WorldGlobalFromXml.cs:5 | 27 |  |
| WorldStaticData | class |  | WorldStaticData.cs:14 | 1007 | ГЛАВНЫЙ загрузчик статических данных: таблица xmlsToLoad (50 XML → загрузчик), Init, LoadAllXmlsCo, рассылка/приём XML клиентам, горячая перезагрузка |
| WorldStaticData.EClientFileState | enum |  | WorldStaticData.cs:16 | 7 | enum (3): None, Received, LoadLocal |
| WorldStaticData.ProgressDelegate | delegate |  | WorldStaticData.cs:77 | 1 | delegate: public delegate void ProgressDelegate(string _progressText, float _percentage) |
| WorldStaticData.XmlLoadInfo | class |  | WorldStaticData.cs:24 | 52 | методы: XmlFileExists |
| XmlExtensions | class |  | XmlExtensions.cs:7 | 211 | методы: GetElementString, GetXPath, GetXPath, HasAttribute, GetAttribute |
| XmlFile | class |  | XmlFile.cs:13 | 246 | Обёртка загруженного XML-документа (имя, XmlDocument, патчи) |
| XmlParserAttribute | class | Attribute | XMLData/XmlParserAttribute.cs:5 | 4 |  |
| XmlParserException | class | Exception | XMLData.Exceptions/XmlParserException.cs:5 | 29 | методы: ToString |
| XMLUtils | class |  | XMLEditing/XMLUtils.cs:12 | 169 | методы: LoadXDocument, SetArray, SetProperty, IsChildOf, SaveXDocument |
| XUiFromXml | class |  | XUiFromXml.cs:12 | 1212 | Парсер XUi XML: резолв controller="X" → XUiC_X (префикс XUiC_), биндинги {…}, стили/шаблоны |
| XUiFromXml.DebugLevel | enum |  | XUiFromXml.cs:14 | 6 | enum (3): Off, Warning, Verbose |
| XUiFromXml.StyleData | class |  | XUiFromXml.cs:21 | 12 |  |
| XUiFromXml.StyleEntryData | class |  | XUiFromXml.cs:34 | 27 |  |
