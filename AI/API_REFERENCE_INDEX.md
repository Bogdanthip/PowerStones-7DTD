# Автоматический индекс типов и методов C#

> Сгенерирован при импорте по фактическим объявлениям. Это навигационный список, не полная документация сигнатур и семантики. Для точного контракта открывайте указанную строку в Source/.

## `Source/Commands/Commands.cs`
**Типы:** `class ConsoleCmdStoneBag` (L9), `class ConsoleCmdStoneGive` (L43), `class ConsoleCmdStoneStats` (L83), `class ConsoleCmdStoneInfo` (L141), `class ConsoleCmdStoneFx` (L178), `class ConsoleCmdStudyFeedback` (L210), `class ConsoleCmdStoneDebug` (L223), `class ConsoleCmdStoneTest` (L238), `class ConsoleCmdStoneScan` (L304), `class ConsoleCmdStoneType` (L332)
**Методы/свойства с вызовом:** `Run` (L14), `Spawn` (L33), `Run` (L48), `Run` (L88), `Run` (L146), `Run` (L183), `Run` (L215), `Run` (L228), `Run` (L248), `RoundTrip` (L269), `Verify` (L283), `Run` (L309), `Run` (L337)

## `Source/Commands/PsCommand.cs`
**Типы:** `class PsCommand` (L9)
**Методы/свойства с вызовом:** `Run` (L13), `getCommands` (L15), `getDescription` (L16), `getHelp` (L17), `Execute` (L19), `Out` (L30), `IsRemote` (L38), `LocalPlayer` (L44), `SenderPlayer` (L49), `Give` (L59), `StacksOf` (L76), `Describe` (L111)

## `Source/Generation/StoneBuffPools.cs`
**Типы:** `class StoneBuffPools` (L9)
**Методы/свойства с вызовом:** `S` (L71), `M` (L74), `L` (L77), `F` (L81), `Add` (L84), `ForSize` (L95), `TryGet` (L105)

## `Source/Generation/StoneConfig.cs`
**Типы:** `class StoneConfig` (L10)
**Методы/свойства с вызовом:** `SelfCheck` (L106), `LoPermille` (L134), `HiPermille` (L139), `ItemNameFor` (L144)

## `Source/Generation/StoneItemFactory.cs`
**Типы:** `class StoneItemFactory` (L11)
**Методы/свойства с вызовом:** `CreateRandom` (L13), `Create` (L18), `Create` (L23), `CreateStack` (L29), `GetDisplayName` (L49), `TryGetTint` (L56)

## `Source/Generation/StoneMetadata.cs`
**Типы:** `class ItemMeta` (L16), `class StoneMetadata` (L77)
**Методы/свойства с вызовом:** `SetInt` (L18), `SetString` (L19), `Set` (L21), `Get` (L41), `Unwrap` (L51), `GetInt` (L63), `GetString` (L69), `Write` (L89), `IsStone` (L103), `TryRead` (L113), `TryReadUncached` (L123), `Snapshot` (L166), `SerializeBuffs` (L171), `DeserializeBuffs` (L185), `FormatValue` (L207)

## `Source/Generation/StoneRoller.cs`
**Типы:** `class StoneRng` (L7), `class StoneRoller` (L31)
**Методы/свойства с вызовом:** `Roll` (L45), `RollSize` (L61), `RollStars` (L83), `BuffCount` (L121), `RollBuffs` (L129), `ValueWindow` (L176), `RollValue` (L191), `RollColor` (L205), `HsvToRgb` (L213), `ToByte` (L229), `CategoryWeight` (L237), `BuildBaseWeights` (L247)

## `Source/Generation/StoneText.cs`
**Типы:** `class StoneText` (L9)
**Методы/свойства с вызовом:** `Label` (L43), `FormatBuff` (L49), `SizeName` (L60), `DisplayName` (L71), `DisplayName` (L79), `Color` (L86), `DisplayNameColored` (L89), `BuffLinesColored` (L95), `BuffLines` (L111)

## `Source/Generation/StoneTypes.cs`
**Типы:** `enum StoneSize` (L7), `enum BuffCategory` (L15), `enum BuffKind` (L23), `class BuffDef` (L34), `struct StoneBuff` (L68), `struct StoneRgb` (L88), `class StoneRoll` (L111)
**Методы/свойства с вызовом:** `ToValue` (L64), `ToHex` (L93), `TryParseHex` (L98)

## `Source/Patches/CombatPatches.cs`
**Типы:** `class DamagePatch` (L14), `class KillPatch` (L128), `class AmmoPatch` (L156)
**Методы/свойства с вызовом:** `Install` (L26), `PrefixInt` (L53), `PrefixVoid` (L60), `Handle` (L66), `AttackerId` (L116), `Install` (L130), `Prefix` (L141), `Install` (L162), `Prefix` (L185)

## `Source/Patches/Hooks.cs`
**Типы:** `class PowerStonesMod` (L11), `class Hooks` (L28)
**Методы/свойства с вызовом:** `InitMod` (L13), `Ok` (L36), `StatusLine` (L42), `Install` (L49), `Register` (L70), `Patch` (L74), `Declared` (L93), `PatchTick` (L103), `TickPostfix` (L111), `Chance` (L121), `RecordAttacker` (L131), `KillerOf` (L140), `TotalsFor` (L150)

## `Source/Patches/LootPatches.cs`
**Типы:** `class StoneState` (L10), `class LootPatch` (L57), `class LootState` (L59), `class BagDropPatch` (L180)
**Методы/свойства с вызовом:** `ItemName` (L20), `IsStoneBase` (L34), `IsStoneId` (L51), `Install` (L67), `Prefix` (L85), `Postfix` (L126), `Fill` (L133), `Install` (L182), `Prefix` (L195), `Postfix` (L222)

## `Source/Patches/VisualPatches.cs`
**Типы:** `class VisualPatch` (L11)
**Методы/свойства с вызовом:** `InstallTint` (L15), `TintPostfix` (L31), `InstallStringGetters` (L51), `InstallName` (L71), `InstallDescription` (L76), `InstallBindings` (L87), `ItemFieldsOf` (L110), `StoneItemFromController` (L127), `Is` (L141), `BindingPostfix` (L143), `LogBinding` (L197), `RollFrom` (L203), `NamePostfix` (L218), `DescriptionPostfix` (L228)

## `Source/Runtime/Armor.cs`
**Типы:** `class EquippedStone` (L10), `class Armor` (L20)
**Методы/свойства с вызовом:** `EquipmentSlots` (L27), `Dump` (L81), `ModsOf` (L105), `SetMod` (L122), `IsEmpty` (L132), `IsBroken` (L137), `Scan` (L144), `TotalsOf` (L169), `Eject` (L190), `GiveToPlayer` (L216), `DropAtFeet` (L228)

## `Source/Runtime/Core.cs`
**Типы:** `class PsLog` (L11), `class Refl` (L38), `class G` (L252)
**Методы/свойства с вызовом:** `Info` (L17), `Warn` (L26), `Error` (L27), `Trace` (L28), `WarnOnce` (L31), `MethodsNamed` (L48), `FindMember` (L63), `TypeByName` (L83), `TryGet` (L100), `Get` (L117), `GetFirst` (L122), `TrySet` (L132), `Coerce` (L153), `Accepts` (L162), `TryCall` (L176), `Call` (L220), `CallBool` (L225), `ToInt` (L231), `ToFloat` (L237), `IsA` (L243), `GameManager` (L254), `World` (L259), `PrimaryPlayer` (L264), `Entity` (L270), `EntityId` (L276), `Position` (L281), `IsPlayer` (L287), `IsLocalPlayer` (L288), `IsZombie` (L289), `IsDead` (L290)

## `Source/Runtime/Runtime.cs`
**Типы:** `class Runtime` (L9), `class StudyFeedback` (L158), `class NewLife` (L181), `class PlaceholderSweep` (L296)
**Методы/свойства с вызовом:** `Tick` (L28), `ResetSession` (L62), `SetCVar` (L75), `GetCVar` (L82), `WriteCVar` (L89), `SyncStats` (L102), `TrackLevel` (L131), `Request` (L163), `Reset` (L164), `Tick` (L167), `ResetSession` (L198), `OnCooldown` (L202), `TryActivate` (L211), `Housekeeping` (L234), `MaxHealth` (L246), `SetHealth` (L254), `EnsureAlive` (L263), `PlaySound` (L268), `Run` (L300), `ReadRoll` (L332)

## `Source/Runtime/Totals.cs`
**Типы:** `class StatChannels` (L14), `class StoneTotals` (L44)
**Методы/свойства с вызовом:** `CVar` (L29), `Cap` (L32), `Get` (L57), `From` (L67), `AddCh` (L80), `Add` (L85), `Clamp` (L108), `SameAs` (L117), `ToString` (L125)

---

## Справочник API базовой игры: `7dtd_kit/`

Этот документ выше индексирует типы и методы **самого PowerStones** из `Source/`. Он не является индексом всей базовой игры. Для анализа API 7 Days to Die используйте отдельный справочник в корне репозитория.

### Точка входа

1. `7dtd_kit/README.md` — состав набора и его заявленная версия.
2. `7dtd_kit/FINDINGS.md` — собранные наблюдения и известные ограничения.
3. `7dtd_kit/00_ATLAS.md` — основной маршрутизатор: задача → нужный раздел атласа → точные файлы/классы.
4. `7dtd_kit/7dtd_atlas/` — подробные тематические заметки и индексы.
5. `7dtd_kit/src/` — декомпилированные C#-файлы.
6. `7dtd_kit/Config/` — XML/CSV и конфигурационные данные базовой игры.

### Основные навигационные файлы

- `7dtd_kit/7dtd_atlas/01_XML_CONFIG.md` — игровые XML и их загрузчики/потребители.
- `7dtd_kit/7dtd_atlas/02_REGISTRIES.md` — реестры, допустимые имена и связанные механизмы.
- `7dtd_kit/7dtd_atlas/03_SUBSYSTEMS.md` — подсистемы и цепочки выполнения.
- `7dtd_kit/7dtd_atlas/04_DOMAINS/` — тематические разделы по системам игры.
- `7dtd_kit/7dtd_atlas/05_ENUMS.md` — перечисления.
- `7dtd_kit/7dtd_atlas/06_KEY_API.md` — ключевые сигнатуры.
- `7dtd_kit/7dtd_atlas/07_CONSOLE_COMMANDS.md` — консольные команды.
- `7dtd_kit/7dtd_atlas/INDEX_types.tsv` — индекс типов.
- `7dtd_kit/7dtd_atlas/INDEX_members.tsv` — индекс членов и сигнатур.
- `7dtd_kit/7dtd_atlas/INDEX_xml_names.tsv` — индекс имён XML.

### Правила использования

- Сначала проверяйте, не решена ли задача уже в `Source/` и `Mod/`.
- Используйте атлас для навигации и открывайте конкретный файл/диапазон строк, а не сканируйте весь справочник наугад.
- Для дублирующихся имён типов сверяйте namespace и путь файла в индексе.
- Учитывайте, что декомпилированный код может отображать publicized-члены; проверяйте исходную доступность по полям индекса/атласа, не делая вывод только по ключевому слову `public`.
- Согласно `7dtd_kit/README.md`, набор помечен как 7 Days to Die 3.50 (build 16). Перед использованием сигнатур подтвердите, что целевой build владельца совпадает.
- В ответах указывайте путь и строку/член, на которых основан вывод. Отдельно обозначайте, что проверено только по коду, а что запускалось в игре.
- Репозиторий сейчас публичный, поэтому справочник читаем по той же ссылке, но публичная доступность не является подтверждением прав на повторное использование или распространение материалов игры.

