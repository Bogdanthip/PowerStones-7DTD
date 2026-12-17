# Домен ITEMS: Предметы: ItemClass, ItemValue, ItemStack, ItemAction, инвентарь, экипировка, рецепты, крафт

Типов (с вложенными): 201; верхнего уровня: 123; файлов: 123; строк кода ≈ 28390.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **ItemClass** (`ItemClass.cs:12`, 2495 LOC) — Определение предмета (items.xml): Properties(DynamicProperties), Actions[], Effects, Stacknumber, Tags, GetIconTint(ItemValue) [virtual], GetItemName/Description, статические list/nameToItem (GetItem(name), GetForId), GSStatsParseXml
- **ItemValue** (`ItemValue.cs:8`, 1706 LOC) — Экземпляр предмета: type, Quality, UseTimes (износ), Modifications[], CosmeticMods[], Metadata (SetMetadata/TryGetMetadata/RemoveMetaData — сохраняется в Write/Read), Stats[] (3.5), ModifyValue/FireEvent
- **ItemActionRanged** (`ItemActionRanged.cs:8`, 1670 LOC) — Стрельба: магазин, перезарядка, разброс, патроны (Magazine_items), прицеливание
- **ItemActionAttack** (`ItemActionAttack.cs:6`, 1130 LOC) — База атакующих действий (урон, DamageType, попадание, onSelfAttackedOther/onSelfDamagedOther)
- **Equipment** (`Equipment.cs:10`, 1092 LOC) — Экипировка (слоты брони, косметика); ModifyValue/FireEvent — источник для EffectManager
- **Inventory** (`Inventory.cs:11`, 859 LOC) — Панель быстрого доступа игрока/сущности: holdingItem*, SetSelectedSlot, GetItem*, ModifyValue
- **ItemAction** (`ItemAction.cs:7`, 546 LOC) — База действий предмета (Action0/1/2): ExecuteAction, OnHoldingUpdate, CreateModifierData, ReadFrom(DynamicProperties)
- **ItemStack** (`ItemStack.cs:4`, 411 LOC) — Стек: ItemValue + count; Clone/Read/Write, CanStack, IsEmpty
- **CraftingManager** (`CraftingManager.cs:5`, 333 LOC) — Реестр рецептов, разблокировка/избранное, ClearAllRecipes, GetRecipes(name)
- **Recipe** (`Recipe.cs:3`, 314 LOC) — Рецепт (ingredients, craftingArea, craftingTime, tags, Effects)
- **ItemActionMelee** (`ItemActionMelee.cs:5`, 275 LOC) — Ближний бой: ExecuteAction, hitTheTarget, выносливость
- **ItemClassBlock** (`ItemClassBlock.cs:6`, 236 LOC) — ItemClass-обёртка для блока (создаётся для каждого блока автоматически)
- **TypedMetadataValue** (`TypedMetadataValue.cs:1`, 140 LOC) — Значение метаданных ItemValue (тип + значение, сериализуется)
- **QualityInfo** (`QualityInfo.cs:3`, 123 LOC) — Цвета/настройки качества (qualityinfo.xml)
- **ItemClassModifier** (`ItemClassModifier.cs:4`, 112 LOC) — Мод предмета (item_modifiers.xml): installable/blocked/modifier tags, type
- **WorkstationData** (`WorkstationData.cs:1`, 96 LOC) — Данные верстака (слоты, вид крафта)
- **ItemClassArmor** (`ItemClassArmor.cs:3`, 75 LOC) — Предмет-броня (слоты экипировки, KeepOnDeath, CanEquip)
- **ItemActionData** (`ItemActionData.cs:3`, 47 LOC) — Рантайм-данные ItemAction (не путать с XMLData.Item.ItemActionData — это парсер)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BackpackCraftingOptions | enum |  | BackpackCraftingOptions.cs:1 | 7 | enum (4): Disabled, Enabled, BasicsOnly, WorkbenchOnly |
| Bag | class | InventoryBase | Bag.cs:4 | 326 | методы: Write, Read, ReadInto, Clear, Resize |
| BaseItemActionEntry | class |  | BaseItemActionEntry.cs:3 | 75 | методы: RefreshEnabled, OnActivated, OnDisabledActivate, OnTimerCompleted, DisableEvents |
| BaseItemActionEntry.GamepadShortCut | enum |  | BaseItemActionEntry.cs:6 | 9 | enum (6): DPadUp, DPadLeft, DPadRight, DPadDown, None, Max |
| BodyFit | class |  | GearVariants/BodyFit.cs:5 | 9 |  |
| CraftingCategoryDisplayEntry | class |  | CraftingCategoryDisplayEntry.cs:1 | 8 |  |
| CraftingData | class |  | CraftingData.cs:1 | 84 | методы: Write, Read, ReadLegacy |
| CraftingData.BreakdownType | enum |  | CraftingData.cs:3 | 6 | enum (3): None, Part, Recipe |
| CraftingManager | class |  | CraftingManager.cs:5 | 333 | Реестр рецептов, разблокировка/избранное, ClearAllRecipes, GetRecipes(name) |
| CraftingManager.OnRecipeUnlocked | delegate |  | CraftingManager.cs:7 | 1 | delegate: public delegate void OnRecipeUnlocked(string recipeName) |
| CraftingManager.RecipeLockTypes | enum |  | CraftingManager.cs:9 | 8 | enum (4): None, Item, Skill, Quest |
| CreativeActionEntryFavorite | class | BaseItemActionEntry | CreativeActionEntryFavorite.cs:3 | 26 | методы: OnActivated |
| DynamicItemState | enum | byte | DynamicItemState.cs:1 | 11 | enum (8): Waiting, UpdateRequired, Empty, LoadRequested, Loading, Loaded… |
| Equipment | class |  | Equipment.cs:10 | 1092 | Экипировка (слоты брони, косметика); ModifyValue/FireEvent — источник для EffectManager |
| Equipment.ArmorGroupInfo | class |  | Equipment.cs:12 | 7 |  |
| Equipment_CosmeticUnlocked | delegate |  | Equipment_CosmeticUnlocked.cs:1 | 1 | delegate: public delegate void Equipment_CosmeticUnlocked(string itemName) |
| EquipmentSlotExtensions | class |  | EquipmentSlotExtensions.cs:3 | 24 | методы: SlotType |
| EquipmentSlotGroups | enum |  | EquipmentSlotGroups.cs:1 | 6 | enum (3): Head, UpperBody, LowerBody |
| EquipmentSlots | enum |  | EquipmentSlots.cs:1 | 18 | enum (15): Head, Chest, Hands, Feet, BiomeBadge, BiomeBadge2… |
| EquipmentSlotType | enum |  | EquipmentSlotType.cs:1 | 7 | enum (4): None, Armor, BiomeGear, Clothing |
| GearFitEntry | class |  | GearVariants/GearFitEntry.cs:6 | 9 |  |
| GearFitMatrixSO | class | ScriptableObject | GearVariants/GearFitMatrixSO.cs:8 | 400 | методы: GetVariantOrEmpty, GetFits, FitCount, SetFit, SetFitMany |
| GearFitMatrixSO.CopyMode | enum |  | GearVariants/GearFitMatrixSO.cs:23 | 5 | enum (2): Replace, Merge |
| GearFitMatrixSO.CopyResult | struct |  | GearVariants/GearFitMatrixSO.cs:29 | 10 |  |
| GearFitMatrixSO.GearPart | enum |  | GearVariants/GearFitMatrixSO.cs:10 | 6 | enum (3): Head, Hands, Feet |
| GearFitMatrixSO.Gender | enum |  | GearVariants/GearFitMatrixSO.cs:17 | 5 | enum (2): Male, Female |
| GearFitNaming | class |  | GearVariants/GearFitNaming.cs:5 | 43 | методы: MeshName, VariantOf |
| GearVariantMatrixSO | class | ScriptableObject | GearVariants/GearVariantMatrixSO.cs:7 | 275 | методы: GetVariantOrEmpty, TryGetVariant, EnsureShapes |
| GearVariantMatrixSO.GearPart | enum |  | GearVariants/GearVariantMatrixSO.cs:9 | 6 | enum (3): Head, Hands, Feet |
| GearVariantMatrixSO.Sex | enum |  | GearVariants/GearVariantMatrixSO.cs:16 | 5 | enum (2): Male, Female |
| GenderFitTables | class |  | GearVariants/GenderFitTables.cs:6 | 61 | методы: GetTable, IsKnownGear, InvalidateIndexes, EnsureRegistry |
| IInventory | interface |  | IInventory.cs:1 | 8 | интерфейс: AddItem, TryStackItem, HasItem |
| IItemDataDragSource | interface |  | IItemDataDragSource.cs:1 | 4 | интерфейс: DragSourceGetPrice |
| IItemStackController | interface |  | IItemStackController.cs:1 | 24 | интерфейс: ForceRefreshItemStack, HandleMoveToPreferredLocation |
| IItemStackGridHolder | interface | IHasWorldAddress | IItemStackGridHolder.cs:1 | 6 | интерфейс: GetItemStackGridKey, GetItemStackGrid |
| InvBaseItem | class |  | InvBaseItem.cs:5 | 38 |  |
| InvBaseItem.Slot | enum |  | InvBaseItem.cs:8 | 12 | enum (9): None, Weapon, Shield, Body, Shoulders, Bracers… |
| InvDatabase | class | MonoBehaviour | InvDatabase.cs:5 | 116 | методы: FindByID, FindByName, FindItemID |
| Inventory | class | InventoryBase | Inventory.cs:11 | 859 | Панель быстрого доступа игрока/сущности: holdingItem*, SetSelectedSlot, GetItem*, ModifyValue |
| InventoryBase | class | IInventory | InventoryBase.cs:3 | 15 | методы: AddItem, HasItem, TryStackItem, PerformActionOnSlots |
| InvEquipment | class | MonoBehaviour | InvEquipment.cs:4 | 138 | методы: Replace, Equip, Unequip, Unequip, HasEquipped |
| InvGameItem | class |  | InvGameItem.cs:5 | 208 | методы: CalculateStats |
| InvGameItem.Quality | enum |  | InvGameItem.cs:8 | 16 | enum (13): Broken, Cursed, Damaged, Worn, Sturdy, Polished… |
| InvStat | class |  | InvStat.cs:3 | 145 | методы: GetName, GetDescription, CompareArmor, CompareWeapon |
| InvStat.Identifier | enum |  | InvStat.cs:6 | 13 | enum (10): Strength, Constitution, Agility, Intelligence, Damage, Crit… |
| InvStat.Modifier | enum |  | InvStat.cs:20 | 5 | enum (2): Added, Percent |
| ItemAction | class | XMLData.Item.ItemActionData | ItemAction.cs:7 | 546 | База действий предмета (Action0/1/2): ExecuteAction, OnHoldingUpdate, CreateModifierData, ReadFrom(DynamicProperties) |
| ItemAction.CanRepairValues | enum |  | ItemAction.cs:17 | 6 | enum (3): Allowed, NoLongerRepairable, DurabilityWouldBeReduced |
| ItemAction.RepairTypes | enum |  | ItemAction.cs:9 | 7 | enum (4): None, RepairOnly, CombineOnly, Both |
| ItemActionActivate | class | ItemAction | ItemActionActivate.cs:5 | 41 | ItemAction Class="Activate" |
| ItemActionAttachment | class | ItemAction | ItemActionAttachment.cs:3 | 7 | ItemAction Class="Attachment" |
| ItemActionAttack | class | ItemAction | ItemActionAttack.cs:6 | 1130 | База атакующих действий (урон, DamageType, попадание, onSelfAttackedOther/onSelfDamagedOther) |
| ItemActionAttack.AttackHitInfo | class |  | ItemActionAttack.cs:22 | 38 |  |
| ItemActionAttack.Bonuses | struct |  | ItemActionAttack.cs:15 | 6 |  |
| ItemActionAttack.EnumAttackMode | enum |  | ItemActionAttack.cs:61 | 7 | enum (4): RealNoHarvesting, RealAndHarvesting, RealNoHarvestingOrEffects, Simulate |
| ItemActionAttack.EnumAttackType | enum |  | ItemActionAttack.cs:8 | 6 | enum (3): Melee, Projectile, Missile |
| ItemActionAttack.RadialContextItem | class | XUiC_Radial.RadialContextAbs | ItemActionAttack.cs:69 | 10 |  |
| ItemActionAttackData | class | ItemActionData | ItemActionAttackData.cs:3 | 13 | ItemAction Class="AttackData" |
| ItemActionAttackData.HitDelegate | delegate |  | ItemActionAttackData.cs:6 | 1 | delegate: public delegate WorldRayHitInfo HitDelegate(out float damageScale) |
| ItemActionBailLiquid | class | ItemAction | ItemActionBailLiquid.cs:4 | 59 | ItemAction Class="BailLiquid" |
| ItemActionBailLiquid.MyInventoryData | class | ItemActionAttackData | ItemActionBailLiquid.cs:7 | 10 |  |
| ItemActionCancel | class | ItemAction | ItemActionCancel.cs:3 | 15 | ItemAction Class="Cancel" |
| ItemActionCatapult | class | ItemActionLauncher | ItemActionCatapult.cs:5 | 226 | ItemAction Class="Catapult" |
| ItemActionCatapult.ItemActionDataCatapult | class | ItemActionDataLauncher | ItemActionCatapult.cs:8 | 16 | ItemAction Class="DataCatapult" |
| ItemActionCollectWater | class | ItemAction | ItemActionCollectWater.cs:5 | 121 | ItemAction Class="CollectWater" |
| ItemActionCollectWater.CollectWaterActionData | class | ItemActionAttackData | ItemActionCollectWater.cs:8 | 12 |  |
| ItemActionConnectPower | class | ItemAction | ItemActionConnectPower.cs:5 | 524 | ItemAction Class="ConnectPower" |
| ItemActionConnectPower.ConnectPowerData | class | ItemActionAttackData | ItemActionConnectPower.cs:8 | 21 |  |
| ItemActionData | class |  | ItemActionData.cs:3 | 47 | Рантайм-данные ItemAction (не путать с XMLData.Item.ItemActionData — это парсер) |
| ItemActionDisconnectPower | class | ItemAction | ItemActionDisconnectPower.cs:4 | 132 | ItemAction Class="DisconnectPower" |
| ItemActionDisconnectPower.MyInventoryData | class | ItemActionAttackData | ItemActionDisconnectPower.cs:7 | 10 |  |
| ItemActionDumpWater | class | ItemAction | ItemActionDumpWater.cs:4 | 165 | ItemAction Class="DumpWater" |
| ItemActionDumpWater.DumpWaterActionData | class | ItemActionAttackData | ItemActionDumpWater.cs:7 | 10 |  |
| ItemActionDynamic | class | ItemAction | ItemActionDynamic.cs:7 | 872 | ItemAction Class="Dynamic" |
| ItemActionDynamic.ItemActionDynamicData | class | ItemActionAttackData | ItemActionDynamic.cs:10 | 35 | ItemAction Class="DynamicData" |
| ItemActionDynamicMelee | class | ItemActionDynamic | ItemActionDynamicMelee.cs:6 | 429 | ItemAction Class="DynamicMelee" |
| ItemActionDynamicMelee.ItemActionDynamicMeleeData | class | ItemActionDynamicData, (_invData, _indexInEntityOfAction) | ItemActionDynamicMelee.cs:9 | 10 | ItemAction Class="DynamicMeleeData" |
| ItemActionEat | class | ItemAction | ItemActionEat.cs:8 | 333 | ItemAction Class="Eat" |
| ItemActionEat.MyInventoryData | class | ItemActionAttackData | ItemActionEat.cs:11 | 14 |  |
| ItemActionEntryAssemble | class | BaseItemActionEntry | ItemActionEntryAssemble.cs:3 | 147 | ItemAction Class="EntryAssemble" |
| ItemActionEntryCombine | class | BaseItemActionEntry | ItemActionEntryCombine.cs:3 | 34 | ItemAction Class="EntryCombine" |
| ItemActionEntryCraft | class | BaseItemActionEntry | ItemActionEntryCraft.cs:5 | 290 | ItemAction Class="EntryCraft" |
| ItemActionEntryCraft.StateTypes | enum |  | ItemActionEntryCraft.cs:8 | 9 | enum (5): Normal, RecipeLocked, NotEnoughMaterials, WrongWorkStation, Other |
| ItemActionEntryDrop | class | BaseItemActionEntry | ItemActionEntryDrop.cs:4 | 29 | ItemAction Class="EntryDrop" |
| ItemActionEntryEquip | class | BaseItemActionEntry | ItemActionEntryEquip.cs:3 | 51 | ItemAction Class="EntryEquip" |
| ItemActionEntryFavorite | class | BaseItemActionEntry | ItemActionEntryFavorite.cs:3 | 29 | ItemAction Class="EntryFavorite" |
| ItemActionEntryMarkdown | class | BaseItemActionEntry | ItemActionEntryMarkdown.cs:5 | 34 | ItemAction Class="EntryMarkdown" |
| ItemActionEntryMarkup | class | BaseItemActionEntry | ItemActionEntryMarkup.cs:5 | 34 | ItemAction Class="EntryMarkup" |
| ItemActionEntryPurchase | class | BaseItemActionEntry | ItemActionEntryPurchase.cs:6 | 195 | ItemAction Class="EntryPurchase" |
| ItemActionEntryRecipes | class | BaseItemActionEntry | ItemActionEntryRecipes.cs:4 | 40 | ItemAction Class="EntryRecipes" |
| ItemActionEntryRepair | class | BaseItemActionEntry | ItemActionEntryRepair.cs:6 | 240 | ItemAction Class="EntryRepair" |
| ItemActionEntryRepair.StateTypes | enum |  | ItemActionEntryRepair.cs:9 | 9 | enum (5): Normal, RecipeLocked, NotEnoughMaterials, NoLongerRepairable, DurabilityWouldBeReduced |
| ItemActionEntryResetPrice | class | BaseItemActionEntry | ItemActionEntryResetPrice.cs:5 | 33 | ItemAction Class="EntryResetPrice" |
| ItemActionEntryScrap | class | BaseItemActionEntry, (_controller, "lblContextActionScrap",  | ItemActionEntryScrap.cs:6 | 171 | ItemAction Class="EntryScrap" |
| ItemActionEntrySell | class | BaseItemActionEntry | ItemActionEntrySell.cs:6 | 264 | ItemAction Class="EntrySell" |
| ItemActionEntrySell.StateTypes | enum |  | ItemActionEntrySell.cs:9 | 10 | enum (6): Normal, ItemNotSellable, ItemNotSellableVending, PriceTooLow, NotEnoughItems, NotBundleSize |
| ItemActionEntryShowChallenge | class | BaseItemActionEntry | ItemActionEntryShowChallenge.cs:3 | 26 | ItemAction Class="EntryShowChallenge" |
| ItemActionEntryShowCosmetics | class | BaseItemActionEntry | ItemActionEntryShowCosmetics.cs:3 | 21 | ItemAction Class="EntryShowCosmetics" |
| ItemActionEntryShowPerk | class | BaseItemActionEntry | ItemActionEntryShowPerk.cs:4 | 58 | ItemAction Class="EntryShowPerk" |
| ItemActionEntryTake | class | BaseItemActionEntry | ItemActionEntryTake.cs:3 | 62 | ItemAction Class="EntryTake" |
| ItemActionEntryTrackRecipe | class | BaseItemActionEntry | ItemActionEntryTrackRecipe.cs:3 | 36 | ItemAction Class="EntryTrackRecipe" |
| ItemActionEntryUse | class | BaseItemActionEntry | ItemActionEntryUse.cs:4 | 380 | ItemAction Class="EntryUse" |
| ItemActionEntryUse.ConsumeType | enum |  | ItemActionEntryUse.cs:16 | 10 | enum (7): None, Eat, Drink, Heal, Read, Quest… |
| ItemActionEntryUse.StateTypes | enum |  | ItemActionEntryUse.cs:7 | 8 | enum (4): Normal, RecipeKnown, SkillRequirementsNotMet, SkillKnown |
| ItemActionEntryWear | class | BaseItemActionEntry | ItemActionEntryWear.cs:3 | 15 | ItemAction Class="EntryWear" |
| ItemActionExchangeBlock | class | ItemAction | ItemActionExchangeBlock.cs:5 | 56 | ItemAction Class="ExchangeBlock" |
| ItemActionExchangeItem | class | ItemAction | ItemActionExchangeItem.cs:6 | 123 | ItemAction Class="ExchangeItem" |
| ItemActionFiringState | enum |  | ItemActionFiringState.cs:1 | 6 | enum (3): Off, Start, Loop |
| ItemActionGainSkill | class | ItemAction | ItemActionGainSkill.cs:6 | 133 | ItemAction Class="GainSkill" |
| ItemActionGainSkill.MyInventoryData | class | ItemActionAttackData | ItemActionGainSkill.cs:9 | 10 |  |
| ItemActionLauncher | class | ItemActionRanged | ItemActionLauncher.cs:7 | 229 | ItemAction Class="Launcher" |
| ItemActionLauncher.ItemActionDataLauncher | class | ItemActionDataRanged | ItemActionLauncher.cs:10 | 17 | ItemAction Class="DataLauncher" |
| ItemActionLearnRecipe | class | ItemAction | ItemActionLearnRecipe.cs:6 | 134 | ItemAction Class="LearnRecipe" |
| ItemActionLearnRecipe.MyInventoryData | class | ItemActionAttackData | ItemActionLearnRecipe.cs:9 | 10 |  |
| ItemActionMakeFertile | class | ItemActionMelee | ItemActionMakeFertile.cs:6 | 84 | ItemAction Class="MakeFertile" |
| ItemActionMelee | class | ItemActionAttack | ItemActionMelee.cs:5 | 275 | Ближний бой: ExecuteAction, hitTheTarget, выносливость |
| ItemActionMelee.InventoryDataMelee | class | ItemActionAttackData | ItemActionMelee.cs:8 | 16 |  |
| ItemActionOpenBundle | class | ItemAction | ItemActionOpenBundle.cs:6 | 319 | ItemAction Class="OpenBundle" |
| ItemActionOpenBundle.MyInventoryData | class | ItemActionAttackData | ItemActionOpenBundle.cs:9 | 10 |  |
| ItemActionOpenLootBundle | class | ItemAction | ItemActionOpenLootBundle.cs:6 | 149 | ItemAction Class="OpenLootBundle" |
| ItemActionOpenLootBundle.MyInventoryData | class | ItemActionAttackData | ItemActionOpenLootBundle.cs:9 | 10 |  |
| ItemActionPlaceAsBlock | class | ItemAction | ItemActionPlaceAsBlock.cs:7 | 152 | ItemAction Class="PlaceAsBlock" |
| ItemActionProjectile | class | ItemActionAttack | ItemActionProjectile.cs:3 | 34 | ItemAction Class="Projectile" |
| ItemActionQuest | class | ItemAction | ItemActionQuest.cs:5 | 178 | ItemAction Class="Quest" |
| ItemActionQuest.MyInventoryData | class | ItemActionAttackData | ItemActionQuest.cs:8 | 10 |  |
| ItemActionRanged | class | ItemActionAttack | ItemActionRanged.cs:8 | 1670 | Стрельба: магазин, перезарядка, разброс, патроны (Magazine_items), прицеливание |
| ItemActionRanged.ItemActionDataRanged | class | ItemActionAttackData | ItemActionRanged.cs:11 | 158 | ItemAction Class="DataRanged" |
| ItemActionRanged.ReloadFlags | enum |  | ItemActionRanged.cs:170 | 14 | enum (10): None, InvalidItem, AlreadyReloading, PendingInventoryActions, Jammed, OutOfAmmo… |
| ItemActionRepair | class | ItemActionAttack | ItemActionRepair.cs:6 | 598 | ItemAction Class="Repair" |
| ItemActionRepair.EnumRepairType | enum |  | ItemActionRepair.cs:9 | 7 | enum (3): None, Repair, Upgrade |
| ItemActionRepair.InventoryDataRepair | class | ItemActionAttackData, (_invData, _indexInEntityOfAction) | ItemActionRepair.cs:17 | 21 |  |
| ItemActionReplaceBlock | class | ItemActionRanged | ItemActionReplaceBlock.cs:7 | 365 | ItemAction Class="ReplaceBlock" |
| ItemActionReplaceBlock.EnumReplaceMode | enum |  | ItemActionReplaceBlock.cs:10 | 5 | enum (2): SingleBlock, AllIdenticalBlocks |
| ItemActionReplaceBlock.EnumReplacePaintMode | enum |  | ItemActionReplaceBlock.cs:16 | 7 | enum (4): KeepCurrentPaint, RemoveCurrentPaint, UseNewPaint, ReplaceWithAirBlocks |
| ItemActionReplaceBlock.ItemActionReplaceBlockData | class | ItemActionDataRanged | ItemActionReplaceBlock.cs:24 | 33 | ItemAction Class="ReplaceBlockData" |
| ItemActionSpawnEntity | class | ItemAction | ItemActionSpawnEntity.cs:4 | 138 | ItemAction Class="SpawnEntity" |
| ItemActionSpawnEntity.ItemActionDataSpawnEntity | class | ItemActionAttackData | ItemActionSpawnEntity.cs:7 | 20 | ItemAction Class="DataSpawnEntity" |
| ItemActionSpawnEntity.ItemActionDataSpawnEntity.State | enum |  | ItemActionSpawnEntity.cs:10 | 7 | enum (4): None, Anim, Spawn, End |
| ItemActionSpawnTurret | class | ItemAction | ItemActionSpawnTurret.cs:6 | 356 | ItemAction Class="SpawnTurret" |
| ItemActionSpawnTurret.ItemActionDataSpawnTurret | class | ItemActionAttackData | ItemActionSpawnTurret.cs:9 | 20 | ItemAction Class="DataSpawnTurret" |
| ItemActionSpawnVehicle | class | ItemAction | ItemActionSpawnVehicle.cs:7 | 305 | ItemAction Class="SpawnVehicle" |
| ItemActionSpawnVehicle.ItemActionDataSpawnVehicle | class | ItemActionAttackData | ItemActionSpawnVehicle.cs:10 | 16 | ItemAction Class="DataSpawnVehicle" |
| ItemActionTerrainTool | class | ItemActionRanged | ItemActionTerrainTool.cs:5 | 643 | ItemAction Class="TerrainTool" |
| ItemActionTerrainTool.EnumMode | enum |  | ItemActionTerrainTool.cs:8 | 5 | enum (2): Grow, Shrink |
| ItemActionTerrainTool.MyInventoryData | class | ItemActionDataRanged, (_invData, _indexInEntityOfAction) | ItemActionTerrainTool.cs:14 | 11 |  |
| ItemActionTextureBlock | class | ItemActionRanged | ItemActionTextureBlock.cs:10 | 931 | ItemAction Class="TextureBlock" |
| ItemActionTextureBlock.ChannelMask | struct |  | ItemActionTextureBlock.cs:21 | 23 | методы: IncludesChannel, ToggleChannel, SetExclusiveChannel |
| ItemActionTextureBlock.EnumPaintMode | enum |  | ItemActionTextureBlock.cs:13 | 7 | enum (4): Single, Multiple, Spray, Fill |
| ItemActionTextureBlock.EPaintResult | enum |  | ItemActionTextureBlock.cs:62 | 8 | enum (4): CanNotPaint, Painted, SamePaint, NoPaintAvailable |
| ItemActionTextureBlock.ItemActionTextureBlockData | class | ItemActionDataRanged, (_invData, _indexInEntityOfAction) | ItemActionTextureBlock.cs:45 | 16 | ItemAction Class="TextureBlockData" |
| ItemActionThrowAway | class | ItemAction | ItemActionThrowAway.cs:5 | 253 | ItemAction Class="ThrowAway" |
| ItemActionThrowAway.MyInventoryData | class | ItemActionData | ItemActionThrowAway.cs:8 | 21 |  |
| ItemActionThrownWeapon | class | ItemActionThrowAway | ItemActionThrownWeapon.cs:5 | 254 | ItemAction Class="ThrownWeapon" |
| ItemActionUseOther | class | ItemAction | ItemActionUseOther.cs:6 | 282 | ItemAction Class="UseOther" |
| ItemActionUseOther.FeedInventoryData | class | ItemActionAttackData | ItemActionUseOther.cs:9 | 13 |  |
| ItemActionVomit | class | ItemActionLauncher | ItemActionVomit.cs:4 | 171 | ItemAction Class="Vomit" |
| ItemActionVomit.ItemActionDataVomit | class | ItemActionDataLauncher | ItemActionVomit.cs:7 | 17 | ItemAction Class="DataVomit" |
| ItemActionZoom | class | ItemAction | ItemActionZoom.cs:7 | 478 | ItemAction Class="Zoom" |
| ItemActionZoom.ItemActionDataZoom | class | ItemActionData | ItemActionZoom.cs:10 | 51 | ItemAction Class="DataZoom" |
| ItemClass | class | ItemData | ItemClass.cs:12 | 2495 | Определение предмета (items.xml): Properties(DynamicProperties), Actions[], Effects, Stacknumber, Tags, GetIconTint(ItemValue) [virtual], GetItemName/Description, статиче |
| ItemClass.EnumCrosshairType | enum |  | ItemClass.cs:15 | 15 | enum (12): None, Plus, Crosshair, CrosshairOnAiming, Damage, Upgrade… |
| ItemClass.FilterItem | delegate |  | ItemClass.cs:40 | 1 | delegate: public delegate bool FilterItem(ItemClass _class, Block _block) |
| ItemClass.GSStat | struct |  | ItemClass.cs:42 | 12 |  |
| ItemClass.ItemTechTypes | enum |  | ItemClass.cs:31 | 8 | enum (5): None, T0, T1, T2, T3 |
| ItemClassArmor | class | ItemClass | ItemClassArmor.cs:3 | 75 | Предмет-броня (слоты экипировки, KeepOnDeath, CanEquip) |
| ItemClassBlock | class | ItemClass | ItemClassBlock.cs:6 | 236 | ItemClass-обёртка для блока (создаётся для каждого блока автоматически) |
| ItemClassHeldEntity | class | ItemClass | ItemClassHeldEntity.cs:6 | 516 | методы: Init, PlayStressSound, OnPlacedAsCatalyst, CanMoveToSlot, OnHoldingUpdate |
| ItemClassModifier | class | ItemClass | ItemClassModifier.cs:4 | 112 | Мод предмета (item_modifiers.xml): installable/blocked/modifier tags, type |
| ItemClassModifier.ModifierTypes | enum |  | ItemClassModifier.cs:7 | 5 | enum (2): Mod, Attachment |
| ItemClassQuest | class | ItemClass | ItemClassQuest.cs:3 | 43 | методы: CanDrop, CanStack, KeepOnDeath, Cleanup, CanPlaceInContainer |
| ItemClassTimeBomb | class | ItemClass | ItemClassTimeBomb.cs:4 | 266 | методы: Init, StartHolding, OnHoldingItemActivated, OnHoldingUpdate, OnHoldingReset |
| ItemClassTorch | class | ItemClass | ItemClassTorch.cs:4 | 108 | методы: StartHolding, StopHolding, OnConvertToBlockValue, GetFocusType, OnHoldingUpdate |
| ItemClassWaterContainer | class | ItemClass | ItemClassWaterContainer.cs:4 | 35 | методы: Init, GetInitialMetadata |
| ItemClassWildChicken | class | ItemClassHeldEntity | ItemClassWildChicken.cs:4 | 105 | методы: Init |
| ItemClassWildChicken.FullStressEvents | enum |  | ItemClassWildChicken.cs:6 | 10 | enum (7): None, Random, DropChicken, AngryChicken, SpawnZombieHorde, SpawnMurderChickens… |
| ItemDisplayEntry | class |  | ItemDisplayEntry.cs:3 | 6 |  |
| ItemInventoryData | class |  | ItemInventoryData.cs:5 | 322 | методы: Create, SetStack, Rebuild, EnsureActionData, Teardown |
| ItemInventoryData.SoundPlayType | enum |  | ItemInventoryData.cs:7 | 6 | enum (3): None, IdleReady, Idle |
| ItemStack | class |  | ItemStack.cs:4 | 411 | Стек: ItemValue + count; Clone/Read/Write, CanStack, IsEmpty |
| ItemStack.EnumDragType | enum |  | ItemStack.cs:6 | 7 | enum (4): DragTypeStart, DragTypeAdd, DragTypeExchange, DragTypeOther |
| ItemStackExtensions | class |  | ItemStackExtensions.cs:1 | 28 | методы: GetArrayHashCode, ClearItemStackArray |
| ItemStackGrid | class |  | ItemStackGrid.cs:4 | 670 | методы: GetAddress, Create, OnSlotChanged, Touch, CopyFrom |
| ItemStackGrid.Address | struct |  | ItemStackGrid.cs:6 | 22 | методы: Resolve, Write, Read |
| ItemValue | class | IEquatable<ItemValue> | ItemValue.cs:8 | 1706 | Экземпляр предмета: type, Quality, UseTimes (износ), Modifications[], CosmeticMods[], Metadata (SetMetadata/TryGetMetadata/RemoveMetaData — сохраняется в Write/Read), Sta |
| ItemValue.Stat | struct |  | ItemValue.cs:10 | 9 |  |
| ItemValueExtensions | class |  | ItemValueExtensions.cs:1 | 27 | методы: CloneItemValueArray, ClearItemValueArray |
| ItemWorldData | class |  | ItemWorldData.cs:1 | 18 |  |
| PartFitTable | class |  | GearVariants/PartFitTable.cs:7 | 69 | методы: InvalidateIndex, Find, GetVariantOrEmpty |
| ProjectileManager | class |  | ProjectileManager.cs:4 | 263 | методы: Update, Cleanup, AddProjectileItem, RemoveProjectile, GetProjectile |
| QualityInfo | class |  | QualityInfo.cs:3 | 123 | Цвета/настройки качества (qualityinfo.xml) |
| Recipe | class |  | Recipe.cs:3 | 314 | Рецепт (ingredients, craftingArea, craftingTime, tags, Effects) |
| RecipeQueueItem | class |  | RecipeQueueItem.cs:3 | 148 | методы: Write, Read, ReadLegacy, Clear |
| RecipeUnlockData | class |  | RecipeUnlockData.cs:4 | 241 | методы: Init, GetName, GetIcon, GetLevel, GetIconAtlas |
| RecipeUnlockData.UnlockTypes | enum |  | RecipeUnlockData.cs:6 | 11 | enum (8): None, Perk, Book, Skill, Schematic, ChallengeGroup… |
| ServiceActionEntryRent | class | BaseItemActionEntry | ServiceActionEntryRent.cs:3 | 41 | методы: RefreshEnabled, OnDisabledActivate, OnActivated |
| SexGearTables | class |  | GearVariants/SexGearTables.cs:7 | 74 | методы: GetTable, EnsureShapes, ApplyUnifiedReorder |
| StringTable2D | class |  | GearVariants/StringTable2D.cs:6 | 161 | методы: EnsureShapeSymmetric, Get, Set, ClampValuesToValidOptions, ApplyReorder |
| StringTable2D.Row | class |  | GearVariants/StringTable2D.cs:9 | 9 |  |
| TypedMetadataValue | class |  | TypedMetadataValue.cs:1 | 140 | Значение метаданных ItemValue (тип + значение, сериализуется) |
| TypedMetadataValue.TypeTag | enum |  | TypedMetadataValue.cs:3 | 7 | enum (4): None, Float, Integer, String |
| WorkstationData | class |  | WorkstationData.cs:1 | 96 | Данные верстака (слоты, вид крафта) |
