# Домен TILE_ENTITIES: TileEntity*, TEFeature*, составные тайл-энтити

Типов (с вложенными): 48; верхнего уровня: 35; файлов: 35; строк кода ≈ 11760.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **TileEntityCollector** (`TileEntityCollector.cs:7`, 1406 LOC) — Коллектор (блок-сборщик ресурсов с модами convert/count/speed/modify/cost/expand, топливо/катализатор; UI: XUiC_DewCollector*)
- **TileEntityWorkstation** (`TileEntityWorkstation.cs:4`, 1384 LOC) — Верстак (input/output/fuel/tool слоты, таймеры крафта)
- **TileEntityComposite** (`TileEntityComposite.cs:7`, 651 LOC) — Тайл-энтити из набора TEFeature* (блоки с Class=Composite)
- **TEFeatureStorage** (`TEFeatureStorage.cs:8`, 621 LOC) — Фича хранилища контейнера-блока (LootList, размер, открытие)
- **TileEntity** (`TileEntity.cs:6`, 453 LOC) — База тайл-энтити (данные блока в чанке): Read/Write, UpdateTick, Clone; подклассы Workstation/Collector/Light/Powered/VendingMachine/Sleeper/Composite
- **TEFeatureAbs** (`TEFeatureAbs.cs:6`, 311 LOC) — База фичи составного тайл-энтити (Storage/Lockable/Door/Pickup/…)

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| ITileEntity | interface | ILockTarget, IHasWorldAddress | ITileEntity.cs:4 | 22 | интерфейс: SetUserAccessing, IsUserAccessing, SetModified, GetChunk |
| ITileEntityChangedListener | interface |  | ITileEntityChangedListener.cs:1 | 4 | интерфейс: OnTileEntityChanged |
| ITileEntityFeature | interface |  | ITileEntityFeature.cs:3 | 52 | интерфейс: Init, CopyFrom, OnRemove, OnLoad |
| ITileEntitySignable | interface | ITileEntity, ILockTarget | ITileEntitySignable.cs:1 | 10 | интерфейс: SetText, SetText, GetAuthoredText, CanRenderString |
| TEFeatureAbs | class | ITileEntityFeature, ITileEntity | TEFeatureAbs.cs:6 | 311 | База фичи составного тайл-энтити (Storage/Lockable/Door/Pickup/…) |
| TEFeatureAreaRepair | class | TEFeatureAbs | TEFeatureAreaRepair.cs:7 | 219 | фича составного TileEntity `AreaRepair` |
| TEFeatureCanvas | class | TEFeatureAbs, IFeatureSavedInPrefab | TEFeatureCanvas.cs:5 | 326 | фича составного TileEntity `Canvas` |
| TEFeatureCombine | class | TEFeatureAbs, IFeatureSavedInPrefab | TEFeatureCombine.cs:6 | 103 | фича составного TileEntity `Combine` |
| TEFeatureDoor | class | TEFeatureAbs, IFeatureTriggerCapability | TEFeatureDoor.cs:8 | 581 | фича составного TileEntity `Door` |
| TEFeatureDoor.HonkOpenTypes | enum |  | TEFeatureDoor.cs:11 | 10 | enum (6): None, Trader, TraderOuter, LandClaim, Both, All |
| TEFeatureExplodable | class | TEFeatureAbs, IFeatureTriggerCapability | TEFeatureExplodable.cs:5 | 97 | фича составного TileEntity `Explodable` |
| TEFeatureLandClaim | class | TEFeatureAbs | TEFeatureLandClaim.cs:6 | 281 | фича составного TileEntity `LandClaim` |
| TEFeatureLockable | class | TEFeatureAbs, ILockable | TEFeatureLockable.cs:8 | 281 | фича составного TileEntity `Lockable` |
| TEFeatureLockPickable | class | TEFeatureAbs, IFeatureTriggerCapability | TEFeatureLockPickable.cs:7 | 320 | фича составного TileEntity `LockPickable` |
| TEFeaturePickup | class | TEFeatureAbs, IFeatureSavedInPrefab | TEFeaturePickup.cs:4 | 77 | фича составного TileEntity `Pickup` |
| TEFeatureSignable | class | TEFeatureAbs, ITileEntitySignable | TEFeatureSignable.cs:6 | 302 | фича составного TileEntity `Signable` |
| TEFeatureStorage | class | TEFeatureAbs, IInventory | TEFeatureStorage.cs:8 | 621 | Фича хранилища контейнера-блока (LootList, размер, открытие) |
| TEFeatureStorage.AlternateLootEntry | struct |  | TEFeatureStorage.cs:11 | 6 |  |
| TileEntity | class | ITileEntity, ILockTarget | TileEntity.cs:6 | 453 | База тайл-энтити (данные блока в чанке): Read/Write, UpdateTick, Clone; подклассы Workstation/Collector/Light/Powered/VendingMachine/Sleeper/Composite |
| TileEntityCollector | class | TileEntity, IInventory | TileEntityCollector.cs:7 | 1406 | Коллектор (блок-сборщик ресурсов с модами convert/count/speed/modify/cost/expand, топливо/катализатор; UI: XUiC_DewCollector*) |
| TileEntityCollector.FillData | class |  | TileEntityCollector.cs:9 | 15 |  |
| TileEntityComposite | class | TileEntity | TileEntityComposite.cs:7 | 651 | Тайл-энтити из набора TEFeature* (блоки с Class=Composite) |
| TileEntityComposite.EBlockCommandOrder | enum |  | TileEntityComposite.cs:10 | 6 | enum (3): First, Normal, Last |
| TileEntityCompositeData | class |  | TileEntityCompositeData.cs:4 | 203 | методы: Cleanup, ParseBlock, GetFeatureIndex, GetFeatureIndex, GetFeatureIndex |
| TileEntityCompositeData.MemStringEqualityComparer | class | IEqualityComparer<ReadOnlyMemory<char>> | TileEntityCompositeData.cs:6 | 19 | методы: GetHashCode, Equals |
| TileEntityExtensions | class |  | TileEntityExtensions.cs:1 | 34 | методы: GetSelfOrFeature, TryGetSelfOrFeature |
| TileEntityFeatureData | class |  | TileEntityFeatureData.cs:4 | 56 | методы: InstantiateModule |
| TileEntityFeatureData.FeatureDataSorterByName | class | IComparer<TileEntityFeatureData> | TileEntityFeatureData.cs:6 | 26 | методы: Compare |
| TileEntityForge | class | TileEntity | TileEntityForge.cs:4 | 608 | методы: CanOperate, UpdateTick, GetFuelLeft, IsActive, GetInputWeight |
| TileEntityLegacyUtils | class |  | TileEntityLegacyUtils.cs:4 | 496 | методы: TryReadLegacyType, MigrateLegacyMetadata, ReadLegacyLootIntoBag, ReadLegacyTileEntityTraderData |
| TileEntityLegacyUtils.LegacyLootContainerData | struct |  | TileEntityLegacyUtils.cs:17 | 25 |  |
| TileEntityLegacyUtils.LegacyState | struct |  | TileEntityLegacyUtils.cs:6 | 10 |  |
| TileEntityLight | class | TileEntity, (_chunk) | TileEntityLight.cs:3 | 113 | методы: GetTileEntityType, Clone, CopyFrom, read, write |
| TileEntityPowered | class | TileEntity, IPowered | TileEntityPowered.cs:6 | 604 | методы: GetParent, HasParent, GetPowerItem, OnReadComplete, read |
| TileEntityPoweredBlock | class | TileEntityPowered, (_chunk) | TileEntityPoweredBlock.cs:1 | 152 | методы: UpdateTick, Activate, ActivateOnce, OnRemove, OnUnload |
| TileEntityPoweredMeleeTrap | class | TileEntityPoweredBlock, (_chunk) | TileEntityPoweredMeleeTrap.cs:1 | 93 | методы: GetTileEntityType, IsOwner, GetOwner, SetOwner, OnSetLocalChunkPosition |
| TileEntityPoweredRangedTrap | class | TileEntityPoweredBlock | TileEntityPoweredRangedTrap.cs:4 | 454 | методы: IsOwner, GetOwner, SetOwner, OnSetLocalChunkPosition, read |
| TileEntityPoweredRangedTrap.ClientAmmoData | class |  | TileEntityPoweredRangedTrap.cs:6 | 18 |  |
| TileEntityPoweredTrigger | class | TileEntityPowered | TileEntityPoweredTrigger.cs:1 | 408 | методы: IsOwner, GetOwner, SetOwner, Activate, read |
| TileEntityPoweredTrigger.ClientTriggerData | class |  | TileEntityPoweredTrigger.cs:3 | 14 |  |
| TileEntityPowerSource | class | TileEntityPowered | TileEntityPowerSource.cs:4 | 428 | методы: IsOwner, GetOwner, SetOwner, Clone, Activate |
| TileEntityPowerSource.ClientPowerData | class |  | TileEntityPowerSource.cs:6 | 28 |  |
| TileEntitySleeper | class | TileEntity | TileEntitySleeper.cs:1 | 129 | методы: Clone, CopyFrom, GetTileEntityType, SetPriorityMultiplier, GetPriorityMultiplier |
| TileEntityType | enum | byte | TileEntityType.cs:1 | 26 | enum (23): None, Collector, VendingMachine, Forge, Campfire, Workstation… |
| TileEntityVendingMachine | class | TileEntity, ILockable | TileEntityVendingMachine.cs:5 | 455 | методы: Clone, CanRent, IsLocked, SetLocked, SetOwner |
| TileEntityVendingMachine.RentResult | enum |  | TileEntityVendingMachine.cs:7 | 7 | enum (4): Allowed, AlreadyRented, AlreadyRentingVM, NotEnoughMoney |
| TileEntityWorkstation | class | TileEntity | TileEntityWorkstation.cs:4 | 1384 | Верстак (input/output/fuel/tool слоты, таймеры крафта) |
| TileEntityWorkstation.Module | enum |  | TileEntityWorkstation.cs:6 | 10 | enum (6): Tools, Input, Output, Fuel, Material_Input, Count |
