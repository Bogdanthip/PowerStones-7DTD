# Домен MESH_RENDER: Меши, динамические меши, шейдеры, постэффекты, графика

Типов (с вложенными): 263; верхнего уровня: 138; файлов: 138; строк кода ≈ 41083.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| BlendshapeTestSceneTools | class | MonoBehaviour | BlendshapeTestSceneTools.cs:4 | 81 |  |
| CanvasRotationMode | enum | byte | CanvasRotationMode.cs:1 | 7 | enum (4): None, Rot90, Rot180, Rot270 |
| ClothFix | class | MonoBehaviour | ClothFix.cs:4 | 30 |  |
| CVertexWeight | class |  | CVertexWeight.cs:3 | 16 |  |
| DeferredNightVisionEffect | class | MonoBehaviour | DeferredNightVisionEffect.cs:4 | 118 | методы: UpdateShaderValues, ReloadShaders |
| DeletedSignStore | class |  | DeletedSignStore.cs:5 | 267 | методы: IsDeleted, Add, Remove, PruneExistingSigns, Load |
| DistantChunk | class |  | DistantChunk.cs:5 | 1415 | методы: ResetDistantChunkSameResLevel, Cleanup, ResetEdgeToOwnResLevel, ResetEdgeToNextResLevel, ActivateObject |
| DistantChunk.WaterMesh | class |  | DistantChunk.cs:7 | 33 | методы: Init |
| DistantChunkBasicMesh | class |  | DistantChunkBasicMesh.cs:3 | 16 |  |
| DistantChunkMap | class |  | DistantChunkMap.cs:5 | 949 | методы: SetChunkTrigger, FindOutsideFromChunk, UpdatePlayerPos, ComputeChunkPos, ComputeChunkPos |
| DistantChunkMapInfo | class |  | DistantChunkMapInfo.cs:3 | 76 |  |
| DistantChunkPosData | class |  | DistantChunkPosData.cs:3 | 10 |  |
| DistantTerrain | class |  | DistantTerrain.cs:8 | 1279 | методы: Init, Cleanup, Configure, UpdateTerrain, RedrawTerrain |
| DistantTerrain.ChunkStateHelper | class |  | DistantTerrain.cs:20 | 15 |  |
| DistantTerrain.PlayerPosHelper | class |  | DistantTerrain.cs:10 | 9 |  |
| DistantTerrainConstants | class |  | DistantTerrainConstants.cs:1 | 14 |  |
| DistantTerrainQuadTree | class |  | DistantTerrainQuadTree.cs:5 | 313 | методы: AddChunk, AddElement, GetElement, GetAllElementFromLevelId, GetNodeFromLevelId |
| DMSUpdateConditions | struct |  | DMSUpdateConditions.cs:1 | 52 |  |
| DyMeshData | class |  | DyMeshData.cs:5 | 132 | методы: Reset, ResetMeshLayer, ResetMesh, ResetTerrainMesh, ResetOpaqueMesh |
| DyMeshRegionLoadRequest | class |  | DyMeshRegionLoadRequest.cs:6 | 269 | методы: Create, CreateMeshSync, CreateMeshCoroutine, CreateOpaqueMesh, CreateOpaqueMeshSync |
| DynamicMeshBlockSwap | class |  | DynamicMeshBlockSwap.cs:5 | 80 | методы: IsValidBlock, Init |
| DynamicMeshBuilderManager | class |  | DynamicMeshBuilderManager.cs:4 | 282 | методы: GetOrCreate, StartThreads, MainThreadRunJobs, SetNewLimit, StopThreads |
| DynamicMeshBuilderStatus | enum |  | DynamicMeshBuilderStatus.cs:1 | 13 | enum (10): Ready, StartingExport, StartingGeneration, StartingRegionRegen, StartingPreview, Running… |
| DynamicMeshChunkData | class |  | DynamicMeshChunkData.cs:6 | 598 | методы: GetNeighbourData, SetNeighbourData, Copy, LoadFromStream, RecordCounts |
| DynamicMeshChunkData.ChunkNeighbourData | class |  | DynamicMeshChunkData.cs:8 | 106 | методы: Clear, SetData, Copy, Write, Read |
| DynamicMeshChunkDataStorage | class |  | DynamicMeshChunkDataStorage.cs:7 | 484 | методы: ClearQueues, IsReadyThreaded, IsUpdating, MarkAsUpdating, MarkAsUpdated |
| DynamicMeshChunkDataWrapper | class |  | DynamicMeshChunkDataWrapper.cs:4 | 181 | методы: Reset, IsReadyForRelease, Path, RawPath, Exists |
| DynamicMeshChunkProcessor | class |  | DynamicMeshChunkProcessor.cs:7 | 906 | методы: IsChunkLoaded, AddNewItem, AddRegenerateRegion, AddItemForMeshPreview, AddItemForMeshGeneration |
| DynamicMeshClientConnection | class |  | DynamicMeshClientConnection.cs:7 | 110 | методы: AddToQueue, RequestChunk, UpdateItemsToSend, UpdateItemsToSend |
| DynamicMeshContainer | class |  | DynamicMeshContainer.cs:3 | 18 | методы: ToDebugLocation, GetGameObject |
| DynamicMeshData | class |  | DynamicMeshData.cs:5 | 170 | методы: GetByteLengthString, Path, Exists, GetLock, ReleaseLock |
| DynamicMeshDataQueue | class |  | DynamicMeshDataQueue.cs:8 | 728 | методы: GetQueueType, GetFromPool, Clone, ClearQueues, LoadItem |
| DynamicMeshFile | class |  | DynamicMeshFile.cs:12 | 2074 | методы: CleanUp, GetBoundsFromVerts, GetBoundsFromVerts, GetBoundsFromVerts, GetBoundsFromVertsJustY |
| DynamicMeshItem | class | DynamicMeshContainer, IEquatable<DynamicMeshItem> | DynamicMeshItem.cs:8 | 497 | методы: GetGameObject, AddToMeshPool, GetItemMeshRendererFromPool, GetRegionMeshRendererFromPool, GetTerrainMeshRendererFromPool |
| DynamicMeshLoadResult | enum |  | DynamicMeshLoadResult.cs:1 | 6 | enum (3): Ok, WrongSize, Error |
| DynamicMeshManager | class | MonoBehaviour | DynamicMeshManager.cs:12 | 2344 | методы: ForceOrphanChecks, CheckForOrphans, EnabledChanged, AddObjectForDestruction, AddRegionLoadMeshes |
| DynamicMeshManager.DisabledImposterChunkManager | class | IDisposable | DynamicMeshManager.cs:14 | 93 | методы: Update, DisableShaderKeyword, Dispose |
| DynamicMeshPrefabPreviewThread | class |  | DynamicMeshPrefabPreviewThread.cs:7 | 140 | методы: StartThread, StopThread, AddChunk, ClearChunks, CleanUp |
| DynamicMeshRegion | class | DynamicMeshContainer | DynamicMeshRegion.cs:8 | 916 | методы: AddToLoadingQueue, RemoveFromLoadingQueue, GetGameObject, IsInBuffer, IsInBuffer |
| DynamicMeshRegionBuilder | class |  | DynamicMeshRegionBuilder.cs:4 | 80 | методы: AddNewItem, RequestStop, StartThread |
| DynamicMeshRegionDataStorage | class |  | DynamicMeshRegionDataStorage.cs:7 | 250 | методы: ClearQueues, AddSaveRequest, CleanUpAndSave, ClearLock, GetWrapper |
| DynamicMeshRegionDataWrapper | class |  | DynamicMeshRegionDataWrapper.cs:4 | 159 | методы: Reset, IsReadyForRelease, Path, RawPath, Exists |
| DynamicMeshServer | class |  | DynamicMeshServer.cs:7 | 239 | методы: OnClientConnect, OnClientDisconnect, CleanUp, SendToAllClients, SyncRelease |
| DynamicMeshServerStatus | enum |  | DynamicMeshServerStatus.cs:1 | 6 | enum (3): None, WaitForLoad, ClientMessageSent |
| DynamicMeshServerType | enum |  | DynamicMeshServerType.cs:1 | 5 | enum (2): Mesh, Chunk |
| DynamicMeshServerUpdates | class |  | DynamicMeshServerUpdates.cs:4 | 110 | методы: AddToPool, GetFromPool, GetKey, WriteAir, WriteLayer |
| DynamicMeshSettings | class |  | DynamicMeshSettings.cs:4 | 133 | методы: LogSettings, Validate |
| DynamicMeshStates | enum | short | DynamicMeshStates.cs:3 | 16 | enum (12): None, ThreadUpdating, SaveRequired, LoadRequired, UnloadMark1, UnloadMark2… |
| DynamicMeshSyncRequest | class |  | DynamicMeshSyncRequest.cs:3 | 63 | методы: Create, Create, TryGetData |
| DynamicMeshThread | class |  | DynamicMeshThread.cs:9 | 891 | методы: AddChunkGameObject, RemoveChunkGameObject, CleanUp, AddChunkUpdateFromServer, AddRegionChunk |
| DynamicMeshThread.ThreadRegion | class |  | DynamicMeshThread.cs:11 | 87 | методы: AddLoadedChunk, RemoveLoadedChunk, CopyLoadedChunks, ToWorldPosition, ToDebugLocation |
| DynamicMeshUnity | class |  | DynamicMeshUnity.cs:9 | 380 | методы: RoundChunk, RoundChunk, GetItemPath, GetChunkPositionFromWorldPosition, GetChunkPositionFromWorldPosition |
| DynamicMeshUpdateData | class |  | DynamicMeshUpdateData.cs:1 | 19 | методы: ToDebugLocation |
| DynamicMeshVoxel | class |  | DynamicMeshVoxel.cs:8 | 108 | методы: QefToFile, ToDebugLocation, GetByteLength, GetByteLength, FindRecursive |
| DynamicMeshVoxelLoad | class |  | DynamicMeshVoxelLoad.cs:7 | 155 | методы: DisposeMeshes, CreateMeshCoroutine, CopyTerrain, Create |
| DynamicMeshVoxelRegionLoad | class |  | DynamicMeshVoxelRegionLoad.cs:10 | 615 | методы: Create, CreateMeshCoroutine, copyToMesh, LoadRegionFromFile, ReadTerrainMesh |
| DynamicUIAtlas | class | UIAtlas | DynamicUIAtlas.cs:7 | 124 | методы: Awake, LoadAdditionalSprites, ResetAtlas, Compress, Create |
| DynamicUIAtlasAssigner | class | MonoBehaviour | DynamicUIAtlasAssigner.cs:4 | 67 |  |
| DynamicUIAtlasTools | class |  | DynamicUIAtlasTools.cs:7 | 238 | методы: Prebake, AddSprites, GetMaxElementsWithSize, ReadPrebakedAtlasDescriptor, ReadPrebakedAtlasTexture |
| GorePrefab | class | RootTransformRefEntity | GorePrefab.cs:3 | 26 |  |
| GroundWaterBounds | struct |  | GroundWaterBounds.cs:3 | 18 |  |
| GroundWaterHeightMap | class |  | GroundWaterHeightMap.cs:1 | 71 | методы: TryInit, TryGetWaterHeightAt |
| HeightMap | class | IDisposable | HeightMap.cs:4 | 101 | методы: Dispose, GetAt, getInterpolatedHeight, GetAt, CalcOffset |
| ImageEffect_TurretView | class | MonoBehaviour | ImageEffect_TurretView.cs:3 | 11 |  |
| ImageEffectManager | class | MonoBehaviour | ImageEffectManager.cs:6 | 498 | методы: GetNumEffects, GetEffectName, DisableEffectGroup, SetEffect_Slow, SetEffect |
| ImageEffectManager.Effect | class |  | ImageEffectManager.cs:10 | 103 | методы: UpdateMaterial, SetFloat, GetMaterial |
| ImageEffectManager.EffectGroup | class |  | ImageEffectManager.cs:114 | 33 | методы: GetNumEffects, GetEffectName |
| IMarchingCubes | interface |  | IMarchingCubes.cs:3 | 4 | интерфейс: Polygonize |
| IMeshGenerator | interface |  | IMeshGenerator.cs:1 | 6 | интерфейс: IsLayerEmpty, IsLayerEmpty |
| ImposterCanvas | class |  | ImposterCanvas.cs:3 | 95 | методы: Clone, Write, Read |
| ImposterSignFactory | class |  | ImposterSignFactory.cs:3 | 82 | методы: Create, Destroy |
| ISignRenderingDataUpdateListener | interface |  | ISignRenderingDataUpdateListener.cs:1 | 6 | интерфейс: HandleRenderingDataUpdate, HandleSignDataRemoved |
| JPGEncoder | class |  | JPGEncoder.cs:7 | 750 | методы: GetBytes |
| JPGEncoder.BitmapData | class |  | JPGEncoder.cs:46 | 24 | методы: GetPixelColor |
| JPGEncoder.BitString | struct |  | JPGEncoder.cs:38 | 7 |  |
| JPGEncoder.ByteArray | class |  | JPGEncoder.cs:9 | 28 | методы: WriteByte, GetAllBytes |
| MarchingCubes | class | IMarchingCubes | MarchingCubes.cs:3 | 20 | методы: Polygonize, GetDecorationOffsetY |
| MeshCalculations | class |  | MeshCalculations.cs:6 | 570 | методы: CalculateMeshTangents, CalculateMeshTangents, CalculateMeshTangents, RecalculateNormals, RecalculateNormals |
| MeshCalculations.VertexEntry | struct |  | MeshCalculations.cs:51 | 9 |  |
| MeshCalculations.VertexKey | struct |  | MeshCalculations.cs:8 | 42 | методы: Equals, GetHashCode |
| MeshDataLayout | struct |  | MeshDataLayout.cs:1 | 28 |  |
| MeshDataManager | class |  | MeshDataManager.cs:11 | 649 | методы: Init, LateUpdate, Add, StartBatches |
| MeshDataManager.JobBatch | class | IDisposable | MeshDataManager.cs:13 | 113 | методы: Start, TryApplyAndDispose, Dispose |
| MeshDataManager.JobState | class | IDisposable | MeshDataManager.cs:127 | 251 | методы: Dispose, Start, PostApply |
| MeshDataUtils | class |  | MeshDataUtils.cs:8 | 171 | методы: CopyInterleaved, SetAttributes, SetSubmesh, RecalculateBounds, ApplyMeshDataCompression |
| MeshDescription | class |  | MeshDescription.cs:6 | 855 | методы: Init, ReloadTextureArrays, IsSplatmap, UseSplatmap, SetDebugStabilityShader |
| MeshDescription.EnumRenderMode | enum |  | MeshDescription.cs:9 | 8 | enum (5): Default, Opaque, Cutout, Fade, Transparent |
| MeshDescription.ETextureType | enum |  | MeshDescription.cs:18 | 7 | enum (3): Diffuse, Normal, Specular |
| MeshDescriptionCollection | class | MonoBehaviour | MeshDescriptionCollection.cs:5 | 105 | методы: Init, UnloadTextureArrays, LoadTextureArrays, LoadTextureArraysForQuality, SetTextureArraysFilter |
| MeshGenerator | class | IMeshGenerator | MeshGenerator.cs:6 | 1255 | методы: GenerateMesh, GenerateMesh, IsLayerEmpty, IsLayerEmpty, SwizzleCopy |
| MeshGenerator.DrawSideParams | struct |  | MeshGenerator.cs:8 | 25 |  |
| MeshGeneratorMC2 | class | MeshGenerator | MeshGeneratorMC2.cs:4 | 1181 | методы: IsLayerEmpty |
| MeshGeneratorPrefab | class | MeshGenerator | MeshGeneratorPrefab.cs:3 | 646 | методы: GenerateMeshOffset, GenerateMeshNoTerrain, GenerateMeshTerrainOnly |
| MeshLists | class |  | MeshLists.cs:4 | 64 | методы: GetList, ReturnList, Reset |
| MeshLodOptimization | class |  | MeshLodOptimization.cs:4 | 113 | методы: Apply, RemoveLod1 |
| MeshLodOptimization.EditorCloneCache | class |  | MeshLodOptimization.cs:6 | 35 | методы: CacheClone |
| MeshMorph | class | ScriptableObject | MeshMorph.cs:4 | 51 | методы: Init, GetMorphedSkinnedMesh, IsInstance |
| MeshMorphMatrix | class | ScriptableObject | MeshMorphMatrix.cs:4 | 84 |  |
| MeshMorphMatrix.MeshData | struct |  | MeshMorphMatrix.cs:21 | 21 |  |
| MeshMorphMatrix.MeshMorphMatrixType | enum |  | MeshMorphMatrix.cs:7 | 5 | enum (2): Hair, Headgear |
| MeshMorphMatrix.MorphTarget | struct |  | MeshMorphMatrix.cs:13 | 7 |  |
| MeshOptimizer | class |  | MeshOptimizer.cs:5 | 1020 | методы: Optimize |
| MeshOptimizer.Edge | struct |  | MeshOptimizer.cs:7 | 23 |  |
| MeshOptimizer.Tri | struct |  | MeshOptimizer.cs:31 | 19 |  |
| MeshOptimizer.Vertex | struct |  | MeshOptimizer.cs:51 | 29 |  |
| MeshTiming | class |  | MeshTiming.cs:3 | 44 | методы: Details, GetTime, Reset |
| MeshUnsafeCopyHelper | class |  | MeshUnsafeCopyHelper.cs:4 | 54 | методы: CopyVertices, CopyUV, CopyUV2, CopyUV3, CopyUV4 |
| MicroSplatKeywords | class | ScriptableObject | MicroSplatKeywords.cs:4 | 27 | методы: IsKeywordEnabled, EnableKeyword, DisableKeyword |
| MicroSplatObject | class | MonoBehaviour | MicroSplatObject.cs:4 | 228 | методы: GetBounds, GetBlendMatInstance, RevisionFromMat, SyncAll |
| MicroSplatObject.DescriptorFormat | enum |  | MicroSplatObject.cs:7 | 5 | enum (2): RGBAHalf, RGBAFloat |
| MicroSplatProceduralTextureConfig | class | ScriptableObject | MicroSplatProceduralTextureConfig.cs:5 | 439 | методы: ResetToDefault, GetHeightGradientTexture, GetHeightHSVTexture, GetSlopeGradientTexture, GetSlopeHSVTexture |
| MicroSplatProceduralTextureConfig.HSVCurve | class |  | MicroSplatProceduralTextureConfig.cs:120 | 9 |  |
| MicroSplatProceduralTextureConfig.Layer | class |  | MicroSplatProceduralTextureConfig.cs:18 | 101 | методы: Copy |
| MicroSplatProceduralTextureConfig.Layer.CurveMode | enum |  | MicroSplatProceduralTextureConfig.cs:31 | 8 | enum (5): Curve, BoostFilter, HighPass, LowPass, CutFilter |
| MicroSplatProceduralTextureConfig.Layer.Filter | class |  | MicroSplatProceduralTextureConfig.cs:21 | 9 |  |
| MicroSplatProceduralTextureConfig.TableSize | enum |  | MicroSplatProceduralTextureConfig.cs:7 | 10 | enum (7): k64, k128, k256, k512, k1024, k2048… |
| MicroSplatPropData | class | ScriptableObject | MicroSplatPropData.cs:4 | 270 | методы: GetValue, SetValue, SetValue, SetValue, SetValue |
| MicroSplatPropData.PerTexColor | enum |  | MicroSplatPropData.cs:12 | 5 | enum (2): Tint, SSSRTint |
| MicroSplatPropData.PerTexFloat | enum |  | MicroSplatPropData.cs:18 | 51 | enum (48): InterpolationContrast, NormalStrength, Smoothness, AO, Metallic, Brightness… |
| MicroSplatPropData.PerTexVector2 | enum |  | MicroSplatPropData.cs:6 | 5 | enum (2): SplatUVScale, SplatUVOffset |
| MicroSplatTerrain | class | MicroSplatObject | MicroSplatTerrain.cs:5 | 160 | методы: Sync, GetBounds, SyncAll |
| MicroSplatTerrain.MaterialSync | delegate |  | MicroSplatTerrain.cs:12 | 1 | delegate: public delegate void MaterialSync(Material m) |
| MicroSplatTerrain.MaterialSyncAll | delegate |  | MicroSplatTerrain.cs:10 | 1 | delegate: public delegate void MaterialSyncAll() |
| ParticleChildSpawner | class | MonoBehaviour | ParticleChildSpawner.cs:4 | 88 |  |
| ParticleChildSpawner.Data | struct |  | ParticleChildSpawner.cs:6 | 11 |  |
| ParticleEffect | class |  | ParticleEffect.cs:7 | 433 | методы: Init, LoadResources, LoadAsset, ToId, GetDynamicTransform |
| ParticleEffect.Attachment | enum | byte | ParticleEffect.cs:9 | 6 | enum (3): None, Head, Pelvis |
| ParticleEffect.EntityData | struct |  | ParticleEffect.cs:16 | 6 |  |
| ParticleLifetimeSwitch | class | MonoBehaviour | ParticleLifetimeSwitch.cs:4 | 66 |  |
| ParticleSystemSpawnRateLimiter | class | MonoBehaviour | ParticleSystemSpawnRateLimiter.cs:5 | 170 |  |
| ParticleSystemSpawnRateLimiter.EmissionRateData | class |  | ParticleSystemSpawnRateLimiter.cs:7 | 21 |  |
| ParticleType | enum | byte | ParticleType.cs:1 | 4 | enum (1): Dynamic |
| PNG2TGA | class |  | PNG2TGA.cs:5 | 384 | методы: Process, Process2, Process3, Save, Save2 |
| PNG2TGA.Vector2Int | struct |  | PNG2TGA.cs:7 | 17 |  |
| Polarizer | class | MonoBehaviour | Polarizer.cs:4 | 44 | методы: SetDebugView, GetDebugView, OnPreRender, OnPostRender |
| Polarizer.ViewEnums | enum |  | Polarizer.cs:6 | 7 | enum (4): None, Normals, Albedo, Specular |
| ReflectiveWater | class | MonoBehaviour | ReflectiveWater.cs:5 | 307 |  |
| ReflectiveWater.WaterMode | enum |  | ReflectiveWater.cs:7 | 6 | enum (3): Simple, Reflective, Refractive |
| RenderBlock | class |  | RenderBlock.cs:3 | 6 | методы: renderBlock |
| RenderCubeType | enum |  | RenderCubeType.cs:1 | 13 | enum (10): None, FaceN, FaceS, FaceE, FaceW, FaceTop… |
| RenderDisplacedCube | class |  | RenderDisplacedCube.cs:6 | 713 | методы: Cleanup, Update |
| RenderItem | class | MonoBehaviour | RenderItem.cs:3 | 3 |  |
| RenderTextureSystem | class |  | RenderTextureSystem.cs:3 | 200 | методы: Create, SetTarget, SetTargetNoCopy, SetOrtho, RotateTarget |
| ScreenEffects | class | MonoBehaviour | ScreenEffects.cs:8 | 296 | методы: ResetEffects, SetScreenEffect, DisableScreenEffects, DisableScreenEffect |
| ScreenEffects.ScreenEffect | class | PostProcessEffectSubRenderer | ScreenEffects.cs:10 | 22 | методы: Render |
| ScreenEffectsProxy | class | PostProcessEffectSettings | ScreenEffectsProxy.cs:4 | 17 | методы: IsEnabledAndSupported |
| ScreenEffectsProxyRenderer | class | PostProcessEffectRendererProxy<ScreenEffectsProxy> | ScreenEffectsProxyRenderer.cs:4 | 10 | методы: AddSubRenderersTo |
| ShaderGlobalsHelper | class | MonoBehaviour | ShaderGlobalsHelper.cs:3 | 53 |  |
| SignBakeRequest | struct | IComparable<SignBakeRequest> | SignBakeRequest.cs:3 | 20 | методы: CompareTo |
| SignCanvas | class | MonoBehaviour, ISignRenderingDataUpdateListener | SignCanvas.cs:6 | 333 | методы: Initialize, SetTexture, GetWorldPosition, RefreshRenderers, PatchRenderingData |
| SignCanvas.CanvasState | class |  | SignCanvas.cs:14 | 40 | методы: Clone, Write, Read |
| SignCanvas.SignBlendMode | enum |  | SignCanvas.cs:8 | 5 | enum (2): Cutout, AlphaBlend |
| SignComplexityInfo | struct |  | SignComplexityInfo.cs:3 | 30 | методы: TryGetLayerComplexityInfo |
| SignData | class |  | SignData.cs:9 | 1882 | методы: Duplicate, CloneLayersFrom, Write, Read, WriteXml |
| SignData.ArcWarp | class | SignWarp | SignData.cs:571 | 68 | методы: Clone, WriteXml |
| SignData.BulgeWarp | class | SignWarp | SignData.cs:303 | 60 | методы: Clone, WriteXml |
| SignData.DefaultSignData | class |  | SignData.cs:1534 | 33 |  |
| SignData.GridWarp | class | SignWarp | SignData.cs:725 | 99 | методы: Clone, WriteXml |
| SignData.GridWarp.Mode | enum |  | SignData.cs:727 | 6 | enum (3): Column, Rectangle, Hex |
| SignData.GroupSignLayer | class | SignLayer | SignData.cs:1008 | 166 | методы: Clone, WriteXml |
| SignData.GroupSignLayer.ColorMode | enum | byte | SignData.cs:1018 | 6 | enum (3): Multiply, Blend, Override |
| SignData.GroupSignLayer.OffsetTarget | enum | byte | SignData.cs:1010 | 7 | enum (4): All, Shapes, Text, Noise |
| SignData.KaleidoWarp | class | SignWarp | SignData.cs:433 | 76 | методы: Clone, WriteXml |
| SignData.NoiseSignLayer | class | SignLayer | SignData.cs:1423 | 103 | методы: Clone, WriteXml |
| SignData.PerspectiveWarp | class | SignWarp | SignData.cs:510 | 60 | методы: Clone, WriteXml |
| SignData.PolygonSignLayer | class | SignLayer | SignData.cs:1280 | 142 | методы: Clone, WriteXml |
| SignData.PolygonSignLayer.ShapeMode | enum | byte | SignData.cs:1282 | 7 | enum (4): Normal, Invert, Line, Ripple |
| SignData.SignLayer | class |  | SignData.cs:825 | 182 | методы: Clone, Write, Read, LayerFromXml, WriteXml |
| SignData.SignLayer.LayerType | enum | byte | SignData.cs:827 | 7 | enum (4): Group, Text, Polygon, Noise |
| SignData.SignRenderSettings | struct |  | SignData.cs:106 | 52 | методы: WriteXml, ReadXml, Write, Read |
| SignData.SignRenderSettings.Mode | enum | byte | SignData.cs:108 | 7 | enum (4): ColorOnly, ColorAndMask, MaskOnly, PunchOut |
| SignData.SignSharing | enum | byte | SignData.cs:1527 | 6 | enum (3): Private, Selectable, Copyable |
| SignData.SignTransform | struct | IEquatable<SignTransform> | SignData.cs:11 | 94 | методы: Equals, Equals, GetHashCode, WriteXml, ReadXml |
| SignData.SignWarp | class |  | SignData.cs:159 | 82 | методы: Clone, WriteXml, Write, Read, WarpFromXml |
| SignData.SignWarp.WarpType | enum | byte | SignData.cs:161 | 11 | enum (8): Skew, Bulge, Twirl, Kaleido, Perspective, Arc… |
| SignData.SkewWarp | class | SignWarp | SignData.cs:242 | 60 | методы: Clone, WriteXml |
| SignData.StretchWarp | class | SignWarp | SignData.cs:640 | 84 | методы: Clone, WriteXml |
| SignData.TextSignLayer | class | SignLayer | SignData.cs:1175 | 104 | методы: Clone, WriteXml |
| SignData.TwirlWarp | class | SignWarp | SignData.cs:364 | 68 | методы: Clone, WriteXml |
| SignDataManager | class |  | SignDataManager.cs:13 | 2410 |  |
| SignDataManager.ArcWarp | struct |  | SignDataManager.cs:390 | 9 |  |
| SignDataManager.BulgeWarp | struct |  | SignDataManager.cs:354 | 7 |  |
| SignDataManager.CharAtlasData | class |  | SignDataManager.cs:430 | 19 |  |
| SignDataManager.CharLayer | struct |  | SignDataManager.cs:302 | 17 |  |
| SignDataManager.CircleLayer | struct |  | SignDataManager.cs:268 | 13 |  |
| SignDataManager.ColorOperation | struct |  | SignDataManager.cs:520 | 31 | методы: EvaluateColor |
| SignDataManager.GridWarp | struct |  | SignDataManager.cs:414 | 15 |  |
| SignDataManager.GroupOffsets | struct |  | SignDataManager.cs:552 | 43 | методы: WithOffsets |
| SignDataManager.IIntermediateDataWrapper | interface |  | SignDataManager.cs:596 | 9 | интерфейс: UpdateBuffer, ApplyToMaterial, ClearStagingList |
| SignDataManager.IntermediateDataWrapper | class | IIntermediateDataWrapper | SignDataManager.cs:606 | 77 | методы: UpdateBuffer, ApplyToMaterial, ClearStagingList |
| SignDataManager.KaleidoWarp | struct |  | SignDataManager.cs:372 | 9 |  |
| SignDataManager.LayerDescriptor | struct |  | SignDataManager.cs:260 | 7 |  |
| SignDataManager.LayerTypeID | enum |  | SignDataManager.cs:236 | 23 | enum (19): UvClear, UvPop, UvPush, MaskBegin, MaskFlipPhase, MaskEnd… |
| SignDataManager.NoiseLayer | struct |  | SignDataManager.cs:320 | 15 |  |
| SignDataManager.PerspectiveWarp | struct |  | SignDataManager.cs:382 | 7 |  |
| SignDataManager.PlayerSignLibraryState | class |  | SignDataManager.cs:686 | 13 |  |
| SignDataManager.PlayerSignWriteRequest | class |  | SignDataManager.cs:700 | 7 |  |
| SignDataManager.PolygonLayer | struct |  | SignDataManager.cs:282 | 19 |  |
| SignDataManager.RenderingDataPatcher | delegate |  | SignDataManager.cs:684 | 1 | delegate: public delegate void RenderingDataPatcher(MaterialPropertyBlock mpb) |
| SignDataManager.RuntimeRenderingInfo | struct |  | SignDataManager.cs:15 | 7 |  |
| SignDataManager.SignFontData | class |  | SignDataManager.cs:450 | 69 | методы: TryGetCharAtlasData |
| SignDataManager.SignRenderingData | class | IDisposable | SignDataManager.cs:23 | 131 | методы: Dispose, Reset, DisposeBuffers |
| SignDataManager.SkewWarp | struct |  | SignDataManager.cs:346 | 7 |  |
| SignDataManager.StretchWarp | struct |  | SignDataManager.cs:400 | 13 |  |
| SignDataManager.TransformWarp | struct |  | SignDataManager.cs:336 | 9 |  |
| SignDataManager.TwirlWarp | struct |  | SignDataManager.cs:362 | 9 |  |
| SignDataManager.UpdateListenerMap | class |  | SignDataManager.cs:155 | 80 | методы: RegisterListener, DeregisterListener, GetListeners, GetIds, Clear |
| SignFontConfiguration | class | ScriptableObject | SignFontConfiguration.cs:6 | 13 |  |
| SignFontConfiguration.FontInfo | class |  | SignFontConfiguration.cs:9 | 7 |  |
| SignLibrary | class |  | SignLibrary.cs:6 | 83 | методы: WriteXml, ReadXml |
| SignLibraryMigrations | class |  | SignLibraryMigrations.cs:5 | 81 | методы: Migrate, CanMigrate |
| SignLibraryMigrations.MigrationFunc | delegate |  | SignLibraryMigrations.cs:7 | 1 | delegate: public delegate XElement MigrationFunc(XElement root) |
| SignPrioritizer | class |  | SignPrioritizer.cs:6 | 338 | методы: Clear, RebuildRequests, GetGroupSignId, ApplyToGroupCanvases, WriteGroupInfo |
| SignPrioritizer.CanvasRef | struct |  | SignPrioritizer.cs:22 | 9 |  |
| SignPrioritizer.Group | struct |  | SignPrioritizer.cs:8 | 13 |  |
| SignRenderer | class | MonoBehaviour | SignRenderer.cs:5 | 147 | методы: SetRenderParameters |
| SignShaderIDs | class |  | SignShaderIDs.cs:3 | 56 |  |
| SignStoreIO | class |  | SignStoreIO.cs:6 | 123 | методы: BeginImage, FinalizeImage, WriteWithBackup, TryReadAllBytes, TryValidateHeader |
| SignTextureExporter | class |  | SignTextureExporter.cs:5 | 122 | методы: Cleanup, ExportSignToTexture |
| SignTextureManager | class |  | SignTextureManager.cs:10 | 449 | методы: SetQuality, SetTileSize, SetTileSizeForCurrentQuality, SetShowProgress, Initialize |
| SignTextureManager.SignTextureQuality | enum |  | SignTextureManager.cs:12 | 9 | enum (6): Lowest, Low, Medium, High, Ultra, Infinite |
| SignTextureManager.TierSpec | struct |  | SignTextureManager.cs:22 | 17 |  |
| SignTextureStore | class |  | SignTextureStore.cs:7 | 516 | методы: RebuildPools, BeginFrameMarkAllNotInUse, Has, MarkInUse, Get |
| SignTextureStore.Entry | class |  | SignTextureStore.cs:71 | 7 |  |
| SignTextureStore.Pool | class |  | SignTextureStore.cs:9 | 61 | методы: DestroyTexturesAndClear, TryRemove, Add, TryUnpool |
| SignTextureStore.RtOwner | struct |  | SignTextureStore.cs:79 | 7 |  |
| SignUIStyle | enum | byte | SignUIStyle.cs:1 | 13 | enum (10): Standard, MainCanvas, LayerSelectHighlight, LayerHoverHighlight, LayerThumbnail, LayerThumbnailInvalid… |
| SpeedTreeLODController | class | MonoBehaviour | SpeedTreeLODController.cs:5 | 45 |  |
| SpeedTreeWindHistoryBufferManager | class |  | SpeedTreeWindHistoryBufferManager.cs:5 | 321 | методы: TryRegisterActiveRenderer, DeregisterActiveRenderer, Update |
| SpeedTreeWindHistoryBufferManager.SharedMaterialGroup | class |  | SpeedTreeWindHistoryBufferManager.cs:7 | 78 | методы: MergeMaterials, RegisterActiveRenderer, DeregisterActiveRenderer, Update |
| SpotlightController | class | MonoBehaviour, IPowerSystemCamera | SpotlightController.cs:4 | 229 | методы: Init, SetPitch, SetYaw, GetPitch, GetYaw |
| SunShaftsEffect | class | PostProcessEffectSettings | SunShaftsEffect.cs:5 | 119 | методы: IsEnabledAndSupported, GetSunSettings |
| SunShaftsEffect.ShaderParameter | class | ParameterOverride<Shader> | SunShaftsEffect.cs:43 | 4 |  |
| SunShaftsEffect.ShaftsScreenBlendMode | enum |  | SunShaftsEffect.cs:27 | 5 | enum (2): Screen, Add |
| SunShaftsEffect.ShaftsScreenBlendModeParameter | class | ParameterOverride<ShaftsScreenBlendMode> | SunShaftsEffect.cs:38 | 4 |  |
| SunShaftsEffect.SunSettings | struct |  | SunShaftsEffect.cs:9 | 10 |  |
| SunShaftsEffect.SunShaftsResolution | enum |  | SunShaftsEffect.cs:20 | 6 | enum (3): Low, Normal, High |
| SunShaftsEffect.SunShaftsResolutionParameter | class | ParameterOverride<SunShaftsResolution> | SunShaftsEffect.cs:33 | 4 |  |
| SunShaftsEffectRenderer | class | PostProcessEffectRenderer<SunShaftsEffect> | SunShaftsEffectRenderer.cs:6 | 124 | методы: Init, Release, DrawBorder, Render |
| TextureContainer | class | MonoBehaviour | TextureContainer.cs:3 | 4 |  |
| TextureDynamicLoader | class | MonoBehaviour | TextureDynamicLoader.cs:5 | 323 | методы: IsHiResTextureLoaded, SetHiResTexture, SetLoResTexture, SaveTexture |
| TextureFullArray | struct | IEquatable<TextureFullArray> | TextureFullArray.cs:3 | 110 | методы: Fill, Read, Write, Equals, Equals |
| TextureLoadingManager | class | MonoBehaviour | TextureLoadingManager.cs:5 | 136 | методы: Cleanup, LoadTexture, UnloadTexture, GetHiResTextureCount |
| TextureLoadingManager.AsyncLoadInfo | struct |  | TextureLoadingManager.cs:7 | 13 |  |
| TextureLoadingManager.TextureInfo | class |  | TextureLoadingManager.cs:21 | 9 |  |
| TextureScale | class |  | TextureScale.cs:4 | 164 | методы: Point, Bilinear |
| TextureScale.ThreadData | class |  | TextureScale.cs:6 | 12 |  |
| TexturesSkybox | class |  | TexturesSkybox.cs:1 | 13 | методы: LoadSkybox |
| TextureUtils | class |  | TextureUtils.cs:10 | 495 | методы: CopyTexturePart, FillTexture, PointScale, BilinearScale, PointScaleNoAlloc |
| TextureUtils.ColorARGB32 | struct |  | TextureUtils.cs:21 | 10 |  |
| TextureUtils.ColorBGRA32 | struct |  | TextureUtils.cs:32 | 10 |  |
| TextureUtils.ColorRGB24 | struct |  | TextureUtils.cs:12 | 8 |  |
| TGALoader | class |  | TGALoader.cs:5 | 240 | методы: LoadTGA, LoadTGA, LoadTGAAsArray, LoadTGAAsArrayThreaded |
| UMACharacterBodyAnimator | class | BodyAnimator | UMACharacterBodyAnimator.cs:4 | 159 | методы: SetDrunk, StartDeathAnimation, Update, LateUpdate |
| UnityDistantTerrain | class |  | UnityDistantTerrain.cs:4 | 885 | методы: Init, Cleanup, FrameUpdate, OnChunkUpdate, UpdateChunks |
| UnityDistantTerrain.Config | struct |  | UnityDistantTerrain.cs:6 | 20 |  |
| UnityDistantTerrain.TerrainAndWater | class |  | UnityDistantTerrain.cs:27 | 7 |  |
| UnityDistantTerrain.VoxeChunkInfo | class |  | UnityDistantTerrain.cs:35 | 22 | методы: IsEmpty |
| UnityDistantTerrainTest | class |  | UnityDistantTerrainTest.cs:3 | 104 | методы: Create, LoadTerrain, LoadTerrainHeightTiles, FrameUpdate, OnChunkVisible |
| UnityDistantTerrainWaterPlane | class |  | UnityDistantTerrainWaterPlane.cs:6 | 223 | методы: createDynamicWaterPlane_Step1, createDynamicWaterPlane_Step2, Cleanup |
| UnityDistantTerrainWaterPlane.DynamicMeshData | class |  | UnityDistantTerrainWaterPlane.cs:34 | 68 | методы: Clear, AddQuad |
| UnityDistantTerrainWaterPlane.FixedMeshData | class |  | UnityDistantTerrainWaterPlane.cs:8 | 25 |  |
| VertexDistortion | class |  | VertexDistortion.cs:1 | 15 |  |
