# Домен BLOCKS: Блоки, формы, материалы, плейсмент

Типов (с вложенными): 177; верхнего уровня: 138; файлов: 138; строк кода ≈ 26853.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **Block** (`Block.cs:8`, 3924 LOC) — База блоков (blocks.xml): Properties, Shape, Material, OnBlock* колбэки (placed/removed/damaged/activated), GetBlockName, drops, HasTag; статика Block.list/nameToBlock
- **BlockShapeNew** (`BlockShapeNew.cs:8`, 2407 LOC) — Основная форма блоков из shapes.xml (2400 строк)
- **BlockValue** (`BlockValue.cs:4`, 449 LOC) — Значение блока в чанке (type, rotation, meta, damage, parent/child…) — struct
- **BlockPlacement** (`BlockPlacement.cs:3`, 339 LOC) — Логика поворота/размещения блока при установке
- **BlockShape** (`BlockShape.cs:4`, 266 LOC) — База формы блока (меш/коллайдер/ротации)
- **MaterialBlock** (`MaterialBlock.cs:3`, 125 LOC) — Материал блока (materials.xml): твёрдость, звуки, частицы

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| Block | class |  | Block.cs:8 | 3924 | База блоков (blocks.xml): Properties, Shape, Material, OnBlock* колбэки (placed/removed/damaged/activated), GetBlockName, drops, HasTag; статика Block.list/nameToBlock |
| Block.DestroyedResult | enum |  | Block.cs:248 | 7 | enum (4): None, Keep, Downgrade, Remove |
| Block.EnumDisplayInfo | enum |  | Block.cs:240 | 7 | enum (4): None, Name, Description, Custom |
| Block.MultiBlockArray | class |  | Block.cs:37 | 185 | методы: GetBlockBounds, Get, GetParentPos, AddChilds, RemoveChilds |
| Block.SItemDropProb | struct |  | Block.cs:11 | 18 |  |
| Block.SItemNameCount | struct |  | Block.cs:30 | 6 |  |
| Block.TextureInfo | struct |  | Block.cs:223 | 9 |  |
| Block.UVMode | enum | byte | Block.cs:233 | 6 | enum (3): Default, Global, Local |
| BlockActivate | class | Block | BlockActivate.cs:5 | 91 | блок Class="Activate" (база Block) |
| BlockActivateSingle | class | Block | BlockActivateSingle.cs:5 | 226 | блок Class="ActivateSingle" (база Block) |
| BlockActivateSwitch | class | Block | BlockActivateSwitch.cs:6 | 215 | блок Class="ActivateSwitch" (база Block) |
| BlockActivationCommand | struct |  | BlockActivationCommand.cs:4 | 18 |  |
| BlockBarbed | class | BlockDamage | BlockBarbed.cs:3 | 21 | блок Class="Barbed" (база BlockDamage) |
| BlockBatteryBank | class | BlockPowerSource | BlockBatteryBank.cs:3 | 22 | блок Class="BatteryBank" (база BlockPowerSource) |
| BlockBladeTrap | class | BlockPoweredTrap | BlockBladeTrap.cs:4 | 81 | блок Class="BladeTrap" (база BlockPoweredTrap) |
| BlockCactus | class | BlockDamage | BlockCactus.cs:5 | 27 | блок Class="Cactus" (база BlockDamage) |
| BlockCampfire | class | BlockWorkstation | BlockCampfire.cs:3 | 4 | блок Class="Campfire" (база BlockWorkstation) |
| BlockChangeInfo | class |  | BlockChangeInfo.cs:3 | 166 | методы: Read, Write |
| BlockChangeInfo.Flags | enum | byte | BlockChangeInfo.cs:5 | 11 | enum (6): ChangeBlockValue, ChangeDamage, ChangeDensity, ForceDensity, UpdateLight, ChangeTexture |
| BlockCollector | class | Block | BlockCollector.cs:6 | 820 | блок Class="Collector" (база Block) |
| BlockCollector.CatalystConvert | class |  | BlockCollector.cs:17 | 24 | методы: Convert |
| BlockCollector.CollectorTypes | enum |  | BlockCollector.cs:9 | 7 | enum (3): DewCollector, Apiary, ChickenCoop |
| BlockCollector.FuelType | class |  | BlockCollector.cs:42 | 17 |  |
| BlockCollector.ModEffectTypes | enum |  | BlockCollector.cs:115 | 9 | enum (6): Type, Speed, Count, Modify, Expand, Cost |
| BlockCollector.OutputType | class |  | BlockCollector.cs:60 | 54 |  |
| BlockCompositeTileEntity | class | Block | BlockCompositeTileEntity.cs:6 | 434 | блок Class="CompositeTileEntity" (база Block) |
| BlockDamage | class | Block | BlockDamage.cs:5 | 103 | блок Class="Damage" (база Block) |
| BlockDeadgrass | class | Block | BlockDeadgrass.cs:3 | 28 | блок Class="Deadgrass" (база Block) |
| BlockElectricWire | class | BlockPowered | BlockElectricWire.cs:5 | 85 | блок Class="ElectricWire" (база BlockPowered) |
| BlockEntityData | class |  | BlockEntityData.cs:5 | 122 | методы: GetRenderers, Cleanup, SetMaterialColor, SetMaterialValue, SetMaterialColor |
| BlockFace | enum | byte | BlockFace.cs:1 | 11 | enum (8): Top, Bottom, North, West, South, East… |
| BlockFaceFlag | enum |  | BlockFaceFlag.cs:3 | 14 | enum (10): None, Top, Bottom, North, West, South… |
| BlockFaceFlags | class |  | BlockFaceFlags.cs:4 | 219 | методы: RotateFlags, ToBlockFace, FromBlockFace, OppositeFace, NearestFaceForDirection |
| BlockFaces | class |  | BlockFaces.cs:4 | 97 | методы: CharToFace, RotateFace, GetNormal |
| BlockForge | class | BlockWorkstation | BlockForge.cs:4 | 68 | блок Class="Forge" (база BlockWorkstation) |
| BlockGameEvent | class | Block | BlockGameEvent.cs:5 | 197 | блок Class="GameEvent" (база Block) |
| BlockGenerator | class | BlockPowerSource | BlockGenerator.cs:3 | 24 | блок Class="Generator" (база BlockPowerSource) |
| BlockHay | class | Block | BlockHay.cs:5 | 27 | блок Class="Hay" (база Block) |
| BlockHazard | class | BlockParticle | BlockHazard.cs:6 | 347 | блок Class="Hazard" (база BlockParticle) |
| BlockHighlighter | class |  | BlockHighlighter.cs:3 | 48 | методы: AddBlock, Cleanup |
| BlockInfo | class | Block | BlockInfo.cs:4 | 70 | блок Class="Info" (база Block) |
| BlockInfo.InformationTypes | enum |  | BlockInfo.cs:7 | 6 | enum (3): Time, Day, TimeAndDay |
| BlockingQueue | class |  | BlockingQueue.cs:4 | 58 | методы: Enqueue, Dequeue, HasData, Close, Clear |
| BlockJumpPad | class | Block | BlockJumpPad.cs:3 | 13 | блок Class="JumpPad" (база Block) |
| BlockLadder | class | Block | BlockLadder.cs:3 | 22 | блок Class="Ladder" (база Block) |
| BlockLauncher | class | BlockPowered | BlockLauncher.cs:6 | 284 | блок Class="Launcher" (база BlockPowered) |
| BlockLight | class | Block | BlockLight.cs:5 | 293 | блок Class="Light" (база Block) |
| BlockLimitTracker | class |  | BlockLimitTracker.cs:6 | 250 | методы: Init, CanAddBlock, TryAddTrackedBlock, TryRemoveOrReplaceBlock, ServerUpdateClients |
| BlockLiquidSource | class | Block | BlockLiquidSource.cs:3 | 148 | блок Class="LiquidSource" (база Block) |
| BlockLiquidv2 | class | Block | BlockLiquidv2.cs:5 | 884 | блок Class="Liquidv2" (база Block) |
| BlockLiquidv2.FlowDirection | enum |  | BlockLiquidv2.cs:15 | 8 | enum (5): None, North, East, South, West |
| BlockLiquidv2.UpdateID | enum |  | BlockLiquidv2.cs:8 | 6 | enum (3): Sleep, Evaporate, Awake |
| BlockMaskRules | class |  | BlockMaskRules.cs:3 | 129 | методы: AddRule, GetOutput |
| BlockMine | class | Block | BlockMine.cs:4 | 136 | блок Class="Mine" (база Block) |
| BlockModelTree | class | BlockPlantGrowing | BlockModelTree.cs:5 | 216 | блок Class="ModelTree" (база BlockPlantGrowing) |
| BlockMotionSensor | class | BlockPowered | BlockMotionSensor.cs:5 | 218 | блок Class="MotionSensor" (база BlockPowered) |
| BlockMusic | class | Block | BlockMusic.cs:3 | 11 | блок Class="Music" (база Block) |
| BlockParticle | class | Block | BlockParticle.cs:5 | 195 | блок Class="Particle" (база Block) |
| BlockPlaceholderMap | class |  | BlockPlaceholderMap.cs:6 | 286 | методы: InitStatic, Cleanup, AddPlaceholder, AddQuestResetPlaceholder, AdjustData |
| BlockPlaceholderMap.PlaceholderTarget | struct |  | BlockPlaceholderMap.cs:9 | 50 |  |
| BlockPlaceholderMap.QuestPlaceholderEntry | struct |  | BlockPlaceholderMap.cs:60 | 7 |  |
| BlockPlacement | class |  | BlockPlacement.cs:3 | 339 | Логика поворота/размещения блока при установке |
| BlockPlacement.EnumPlacement | enum |  | BlockPlacement.cs:5 | 5 | enum (2): Voxel, Free |
| BlockPlacement.EnumRotationMode | enum |  | BlockPlacement.cs:11 | 7 | enum (4): ToFace, Simple, Advanced, Auto |
| BlockPlacement.Result | struct |  | BlockPlacement.cs:19 | 19 |  |
| BlockPlacementDoor | class | BlockPlacementTowardsPlacerInverted | BlockPlacementDoor.cs:4 | 59 | размещение Place="Door" |
| BlockPlacementDrawBridge | class | BlockPlacementTowardsPlacer | BlockPlacementDrawBridge.cs:3 | 21 | размещение Place="DrawBridge" |
| BlockPlacementPineLeaves | class | BlockPlacement | BlockPlacementPineLeaves.cs:4 | 14 | размещение Place="PineLeaves" |
| BlockPlacementPlate | class | BlockPlacement | BlockPlacementPlate.cs:4 | 32 | размещение Place="Plate" |
| BlockPlacementSpotlight | class | BlockPlacement | BlockPlacementSpotlight.cs:4 | 32 | размещение Place="Spotlight" |
| BlockPlacementTorch | class | BlockPlacement | BlockPlacementTorch.cs:4 | 29 | размещение Place="Torch" |
| BlockPlacementTowardsPlacer | class | BlockPlacement | BlockPlacementTowardsPlacer.cs:4 | 32 | размещение Place="TowardsPlacer" |
| BlockPlacementTowardsPlacer90 | class | BlockPlacement | BlockPlacementTowardsPlacer90.cs:4 | 32 | размещение Place="TowardsPlacer90" |
| BlockPlacementTowardsPlacerInverted | class | BlockPlacement | BlockPlacementTowardsPlacerInverted.cs:4 | 32 | размещение Place="TowardsPlacerInverted" |
| BlockPlant | class | Block | BlockPlant.cs:3 | 84 | блок Class="Plant" (база Block) |
| BlockPlantGrowing | class | BlockPlant | BlockPlantGrowing.cs:5 | 338 | блок Class="PlantGrowing" (база BlockPlant) |
| BlockPowered | class | Block | BlockPowered.cs:5 | 164 | блок Class="Powered" (база Block) |
| BlockPoweredDoor | class | BlockPowered | BlockPoweredDoor.cs:5 | 286 | блок Class="PoweredDoor" (база BlockPowered) |
| BlockPoweredLight | class | BlockPowered | BlockPoweredLight.cs:4 | 179 | блок Class="PoweredLight" (база BlockPowered) |
| BlockPoweredTrap | class | BlockPowered | BlockPoweredTrap.cs:5 | 199 | блок Class="PoweredTrap" (база BlockPowered) |
| BlockPowerSource | class | Block | BlockPowerSource.cs:7 | 349 | блок Class="PowerSource" (база Block) |
| BlockPressurePlate | class | BlockPowered | BlockPressurePlate.cs:3 | 163 | блок Class="PressurePlate" (база BlockPowered) |
| BlockProjectileMoveScript | class | ProjectileMoveScript | BlockProjectileMoveScript.cs:3 | 83 | методы: GetProjectileDamageEntity |
| BlockQuestActivate | class | Block | BlockQuestActivate.cs:7 | 292 | блок Class="QuestActivate" (база Block) |
| BlockRadiusEffect | struct |  | BlockRadiusEffect.cs:1 | 6 |  |
| BlockRallyMarker | class | Block | BlockRallyMarker.cs:3 | 78 | блок Class="RallyMarker" (база Block) |
| BlockRanged | class | BlockPowered | BlockRanged.cs:3 | 247 | блок Class="Ranged" (база BlockPowered) |
| BlockRule | class |  | BlockRule.cs:1 | 16 |  |
| BlockShape | class |  | BlockShape.cs:4 | 266 | База формы блока (меш/коллайдер/ротации) |
| BlockShape.MeshPurpose | enum |  | BlockShape.cs:6 | 9 | enum (6): World, Drop, Hold, Local, Preview, SimplifiedCollisionOnly |
| BlockShapeBillboardAbstract | class | BlockShape | BlockShapeBillboardAbstract.cs:4 | 32 | форма блока Shape="BillboardAbstract" |
| BlockShapeBillboardComplex | class | BlockShapeBillboardAbstract | BlockShapeBillboardComplex.cs:4 | 32 | форма блока Shape="BillboardComplex" |
| BlockShapeBillboardCross | class | BlockShapeBillboardAbstract | BlockShapeBillboardCross.cs:4 | 60 | форма блока Shape="BillboardCross" |
| BlockShapeBillboardDiagonal | class | BlockShapeBillboardAbstract | BlockShapeBillboardDiagonal.cs:4 | 47 | форма блока Shape="BillboardDiagonal" |
| BlockShapeBillboardPlant | class | BlockShapeBillboardRotatedAbstract | BlockShapeBillboardPlant.cs:6 | 282 | форма блока Shape="BillboardPlant" |
| BlockShapeBillboardPlant.RenderData | struct |  | BlockShapeBillboardPlant.cs:9 | 16 |  |
| BlockShapeBillboardRotatedAbstract | class | BlockShapeRotatedAbstract | BlockShapeBillboardRotatedAbstract.cs:1 | 53 | форма блока Shape="BillboardRotatedAbstract" |
| BlockShapeCube | class | BlockShape | BlockShapeCube.cs:5 | 126 | форма блока Shape="Cube" |
| BlockShapeDistantDeco | class | BlockShapeModelEntity | BlockShapeDistantDeco.cs:4 | 66 | форма блока Shape="DistantDeco" |
| BlockShapeDistantDecoTree | class | BlockShapeDistantDeco | BlockShapeDistantDecoTree.cs:4 | 42 | форма блока Shape="DistantDecoTree" |
| BlockShapeGrass | class | BlockShapeBillboardAbstract | BlockShapeGrass.cs:4 | 71 | форма блока Shape="Grass" |
| BlockShapeGrassShort | class | BlockShapeGrass | BlockShapeGrassShort.cs:4 | 52 | форма блока Shape="GrassShort" |
| BlockShapeInvisible | class | BlockShape | BlockShapeInvisible.cs:4 | 29 | форма блока Shape="Invisible" |
| BlockShapeModelEntity | class | BlockShapeInvisible | BlockShapeModelEntity.cs:9 | 692 | форма блока Shape="ModelEntity" |
| BlockShapeModelEntity.DamageState | struct |  | BlockShapeModelEntity.cs:12 | 7 |  |
| BlockShapeNew | class | BlockShape | BlockShapeNew.cs:8 | 2407 | Основная форма блоков из shapes.xml (2400 строк) |
| BlockShapeNew.EnumFaceOcclusionInfo | enum |  | BlockShapeNew.cs:11 | 12 | enum (9): None, Part, Full, Remove, Continuous, RemoveIfAny… |
| BlockShapeNew.MeshData | class |  | BlockShapeNew.cs:58 | 22 |  |
| BlockShapeNew.MeshData.Arrays | class |  | BlockShapeNew.cs:61 | 10 |  |
| BlockShapeNew.MySimpleMesh | class |  | BlockShapeNew.cs:24 | 33 | методы: GetHashCode |
| BlockShapeNew.PlaneAxis | enum |  | BlockShapeNew.cs:113 | 7 | enum (3): X, Y, Z |
| BlockShapeNew.PlanePick | struct |  | BlockShapeNew.cs:121 | 7 |  |
| BlockShapeNew.ThreadData | struct |  | BlockShapeNew.cs:81 | 31 | методы: Init |
| BlockShapeRotatedAbstract | class | BlockShape | BlockShapeRotatedAbstract.cs:4 | 169 | форма блока Shape="RotatedAbstract" |
| BlockShapeTerrain | class | BlockShapeCube | BlockShapeTerrain.cs:4 | 79 | форма блока Shape="Terrain" |
| BlockShapeWater | class | BlockShapeCube | BlockShapeWater.cs:4 | 35 | форма блока Shape="Water" |
| BlockSiblingRemove | class | Block | BlockSiblingRemove.cs:4 | 62 | блок Class="SiblingRemove" (база Block) |
| BlockSign | class | Block | BlockSign.cs:4 | 85 | блок Class="Sign" (база Block) |
| BlockSleeper | class | Block | BlockSleeper.cs:5 | 111 | блок Class="Sleeper" (база Block) |
| BlockSleeper.eMode | enum |  | BlockSleeper.cs:8 | 6 | enum (3): Normal, Bandit, Infested |
| BlockSleepingBag | class | BlockSiblingRemove | BlockSleepingBag.cs:5 | 97 | блок Class="SleepingBag" (база BlockSiblingRemove) |
| BlockSolarPanel | class | BlockPowerSource | BlockSolarPanel.cs:4 | 52 | блок Class="SolarPanel" (база BlockPowerSource) |
| BlockSpawnEntity | class | Block | BlockSpawnEntity.cs:6 | 154 | блок Class="SpawnEntity" (база Block) |
| BlockSpeaker | class | BlockPowered | BlockSpeaker.cs:5 | 84 | блок Class="Speaker" (база BlockPowered) |
| BlockSpeakerTrader | class | Block | BlockSpeakerTrader.cs:4 | 68 | блок Class="SpeakerTrader" (база Block) |
| BlockSpikes | class | BlockDamage | BlockSpikes.cs:5 | 69 | блок Class="Spikes" (база BlockDamage) |
| BlockSpotlight | class | BlockPowered | BlockSpotlight.cs:5 | 278 | блок Class="Spotlight" (база BlockPowered) |
| BlockStairs | class | Block | BlockStairs.cs:3 | 21 | блок Class="Stairs" (база Block) |
| BlockSwitch | class | BlockPowered | BlockSwitch.cs:5 | 190 | блок Class="Switch" (база BlockPowered) |
| BlockSwitchController | class | MonoBehaviour | BlockSwitchController.cs:4 | 68 | методы: SetState |
| BlockSwitchSingleController | class | MonoBehaviour | BlockSwitchSingleController.cs:4 | 42 | методы: SetState |
| BlockTags | enum |  | BlockTags.cs:1 | 11 | enum (8): None, GrowablePlant, Door, Window, TreeTrunk, Gore… |
| BlockTallgrass | class | BlockPlant | BlockTallgrass.cs:3 | 37 | блок Class="Tallgrass" (база BlockPlant) |
| BlockTextureData | class |  | BlockTextureData.cs:1 | 64 | методы: InitStatic, Init, Cleanup, GetDataByTextureID, GetLocked |
| BlockTimerRelay | class | BlockPowered | BlockTimerRelay.cs:3 | 94 | блок Class="TimerRelay" (база BlockPowered) |
| BlockTNT | class | Block | BlockTNT.cs:4 | 36 | блок Class="TNT" (база Block) |
| BlockTools | class |  | BlockTools.cs:5 | 614 | методы: PlaceTerrain, PaintTerrain, RemoveTerrain, CubeRPC, CubeWaterRPC |
| BlockTools.Brush | class |  | BlockTools.cs:7 | 150 | методы: GetCubesInBrush |
| BlockTools.Brush.BrushShape | enum |  | BlockTools.cs:9 | 5 | enum (2): Sphere, Cube |
| BlockToolSelection | class | ISelectionBoxCallback, IBlockTool | BlockToolSelection.cs:8 | 1224 | методы: CheckSpecialKeys, RotateFocusedBlock, CheckKeys, ConsumeScrollWheel, ExecuteUseAction |
| BlockToolTerrainAdjust | class | IBlockTool | BlockToolTerrainAdjust.cs:4 | 108 | методы: CheckSpecialKeys, CheckKeys, ConsumeScrollWheel, GetDebugOutput, ExecuteAttackAction |
| BlockToolTerrainPaint | class | IBlockTool | BlockToolTerrainPaint.cs:4 | 101 | методы: CheckSpecialKeys, CheckKeys, ConsumeScrollWheel, GetDebugOutput, ExecuteAttackAction |
| BlockToolTerrainSmoothing | class | IBlockTool | BlockToolTerrainSmoothing.cs:3 | 379 | методы: CheckSpecialKeys, CheckKeys, ConsumeScrollWheel, GetDebugOutput, ExecuteAttackAction |
| BlockTorch | class | BlockParticle | BlockTorch.cs:4 | 25 | блок Class="Torch" (база BlockParticle) |
| BlockTorchHeatMap | class | BlockTorch | BlockTorchHeatMap.cs:4 | 53 | блок Class="TorchHeatMap" (база BlockTorch) |
| BlockTracker | class |  | BlockTracker.cs:3 | 77 | методы: TryAddBlock, RemoveBlock, CanAdd, Clear, Read |
| BlockTrapDoor | class | Block | BlockTrapDoor.cs:6 | 130 | блок Class="TrapDoor" (база Block) |
| BlockTrigger | class |  | BlockTrigger.cs:4 | 347 | методы: Refresh, Read, Write, Clone, CopyFrom |
| BlockTrigger.TriggeredStates | enum |  | BlockTrigger.cs:6 | 6 | enum (3): NotTriggered, NeedsTriggered, HasTriggered |
| BlockTriggerDowngrade | class | Block | BlockTriggerDowngrade.cs:4 | 99 | блок Class="TriggerDowngrade" (база Block) |
| BlockTripWire | class | BlockPowered | BlockTripWire.cs:3 | 99 | блок Class="TripWire" (база BlockPowered) |
| BlockTrunk | class | Block | BlockTrunk.cs:3 | 4 | блок Class="Trunk" (база Block) |
| BlockTrunkTip | class | BlockDamage | BlockTrunkTip.cs:3 | 8 | блок Class="TrunkTip" (база BlockDamage) |
| BlockUtilityNavIcon | class |  | BlockUtilityNavIcon.cs:4 | 72 | методы: UpdateNavIcon, RemoveNavObject |
| BlockUVCoordinates | class |  | BlockUVCoordinates.cs:3 | 27 |  |
| BlockValue | struct | IEquatable<BlockValue> | BlockValue.cs:4 | 449 | Значение блока в чанке (type, rotation, meta, damage, parent/child…) — struct |
| BlockValueRef | struct | IEquatable<BlockValueRef> | BlockValueRef.cs:4 | 202 | методы: TryGetBlockPos, TryGetPropRef, ToVector3, ToVector3Center, ToVector3CenterXZ |
| BlockValueRefType | enum | byte | BlockValueRefType.cs:1 | 6 | enum (3): None, Block, Prop |
| BlockValueV3 | struct |  | BlockValueV3.cs:3 | 330 | методы: ConvertOldRawData, GetTypeMasked |
| BlockVendingMachine | class | Block | BlockVendingMachine.cs:6 | 251 | блок Class="VendingMachine" (база Block) |
| BlockWorkstation | class | BlockParticle | BlockWorkstation.cs:4 | 250 | блок Class="Workstation" (база BlockParticle) |
| ChunkBlockChannel | class |  | ChunkBlockChannel.cs:4 | 524 | методы: calcOffset, GetSet, Set, Get, GetByte |
| ChunkBlockClearData | class | ChunkCustomData | ChunkBlockClearData.cs:3 | 25 | методы: OnRemove |
| ChunkBlockLayer | class | IMemoryPoolableObject | ChunkBlockLayer.cs:6 | 661 | методы: GetTempBufSize, GetAt, GetAt, GetIdAt, GetIdAt |
| ChunkBlockLayer.LoopBlocksDelegate | delegate |  | ChunkBlockLayer.cs:8 | 1 | delegate: public delegate void LoopBlocksDelegate(int x, int y, int z, BlockValue bv) |
| ChunkBlockLayerLegacy | class | IMemoryPoolableObject | ChunkBlockLayerLegacy.cs:4 | 315 | методы: GetAt, SetAt, GetStabilityAt, SetStabilityAt, Reset |
| EBlockRotationClasses | enum |  | EBlockRotationClasses.cs:3 | 13 | enum (9): None, Basic90, Headfirst, Sideways, Basic45, Basic90And45… |
| IBlockAccess | interface |  | IBlockAccess.cs:3 | 58 | интерфейс: GetBlock, GetBlock, GetBlock, GetProp |
| IBlockTool | interface |  | IBlockTool.cs:3 | 14 | интерфейс: CheckKeys, CheckSpecialKeys, ConsumeScrollWheel, ExecuteAttackAction |
| MaterialBlock | class |  | MaterialBlock.cs:3 | 125 | Материал блока (materials.xml): твёрдость, звуки, частицы |
| TextureAtlas | class |  | TextureAtlas.cs:3 | 54 | методы: LoadTextureAtlas, Cleanup |
| TextureAtlasBlocks | class | TextureAtlas | TextureAtlasBlocks.cs:7 | 162 | методы: LoadTextureAtlas, Cleanup |
| TextureAtlasBlocks.BlocksTexture | class |  | TextureAtlasBlocks.cs:44 | 36 | методы: ToString |
| TextureAtlasBlocks.BlockUVRect | struct |  | TextureAtlasBlocks.cs:17 | 26 | методы: ToString |
| TextureAtlasBlocks.WrapMode | enum |  | TextureAtlasBlocks.cs:10 | 6 | enum (3): Mirror, Wrap, TransparentEdges |
| TextureAtlasExternalModels | class | TextureAtlas | TextureAtlasExternalModels.cs:6 | 34 | методы: LoadTextureAtlas |
| TextureAtlasTerrain | class | TextureAtlasBlocks | TextureAtlasTerrain.cs:5 | 92 | методы: LoadTextureAtlas, Cleanup |
