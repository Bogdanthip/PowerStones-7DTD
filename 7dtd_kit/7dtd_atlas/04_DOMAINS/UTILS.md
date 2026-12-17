# Домен UTILS: Утилиты: строки, коллекции, математика, IO, потоки, пулы, логирование

Типов (с вложенными): 286; верхнего уровня: 201; файлов: 195; строк кода ≈ 31490.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AesEncryptAndMac | class | IEncryptionModule | AesEncryptAndMac.cs:5 | 112 | методы: EncryptStream, DecryptStream |
| Array3DWithOffset | class |  | Array3DWithOffset.cs:3 | 63 | методы: GetIndex, Contains |
| ArrayDynamicFast | class |  | ArrayDynamicFast.cs:3 | 77 | методы: Contains, Clear, Add |
| ArrayListMP | class |  | ArrayListMP.cs:3 | 123 | методы: Add, Clear, ToArray, AddRange, AddRange |
| ArrayWithOffset | class |  | ArrayWithOffset.cs:1 | 79 | методы: Contains, CopyInto |
| ArrayWithOffsetSparse | class |  | ArrayWithOffsetSparse.cs:3 | 58 | методы: Contains |
| AtomicActionDelegate | delegate |  | AtomicActionDelegate.cs:1 | 1 | delegate: public delegate void AtomicActionDelegate() |
| AtomicCounter | class |  | AtomicCounter.cs:3 | 17 | методы: Increment, Decrement |
| AtomicSafeHandleScope | struct | IDisposable | AtomicSafeHandleScope.cs:4 | 7 | методы: Dispose |
| AutoBindCache | class |  | AutoBindCache.cs:6 | 401 | методы: BindComponents, BindEvents |
| AutoBindCache.AutoBindTypeCache | class |  | AutoBindCache.cs:237 | 133 | методы: BindComponents, BindEvents |
| AutoBindCache.BindComponentInfo | class |  | AutoBindCache.cs:8 | 161 | методы: Bind |
| AutoBindCache.BindComponentInfo.EFieldXuiType | enum |  | AutoBindCache.cs:11 | 5 | enum (2): Controller, View |
| AutoBindCache.BindComponentInfo.EMultiplicity | enum |  | AutoBindCache.cs:17 | 5 | enum (2): Single, Array |
| AutoBindCache.BindEventInfo | class |  | AutoBindCache.cs:170 | 66 | методы: Bind |
| BackedArrayHandleMode | enum |  | BackedArrayHandleMode.cs:1 | 5 | enum (2): ReadOnly, ReadWrite |
| BackedArrayHandleModeExtensions | class |  | BackedArrayHandleModeExtensions.cs:3 | 22 | методы: CanRead, CanWrite |
| BackedArrays | class |  | BackedArrays.cs:3 | 33 | методы: Create, CreateSingleView |
| BackedArraySingleView | class | IBackedArrayView<T>, IDisposable | BackedArraySingleView.cs:6 | 242 | методы: Dispose, ThrowIfDisposed, ThrowIfCannotWrite, Flush, GetDefaultViewLength |
| BackedArraySingleView.View | class | IDisposable | BackedArraySingleView.cs:8 | 97 | методы: Cache, Dispose |
| BacktraceUtils | class |  | BacktraceUtils.cs:14 | 813 | методы: InitializeBacktrace, BacktraceUserLoggedIn, SendBugReport, SendErrorReport, TryCreateSaveArchive |
| BacktraceUtils.SaveArchiveResult | enum |  | BacktraceUtils.cs:16 | 6 | enum (3): FailureToArchive, Success, MissingRegions |
| BiDictionary | class |  | BiDictionary.cs:4 | 62 | методы: Add, ContainsKey, ContainsValue, TryGetByKey, TryGetByValue |
| BinaryReaderExtensions | class |  | BinaryReaderExtensions.cs:4 | 25 | методы: TryReadAllBytes, TryReadAllBytes |
| BitConverterLE | class |  | BitConverterLE.cs:3 | 111 | методы: GetBytes, GetBytes, ToSingle, ToDouble |
| BitsUsedEvent | class |  | BitsUsedEvent.cs:3 | 34 |  |
| BucketHashSetList | class |  | BucketHashSetList.cs:3 | 112 | методы: Add, Add, Contains, Remove, Clear |
| ByteLengthUtils | class |  | ByteLengthUtils.cs:3 | 19 | методы: GetBinaryWriterLength |
| CachedMeshData | class |  | CachedMeshData.cs:4 | 18 | методы: ApproximatelyEquals |
| CachedStringFormatter | class |  | CachedStringFormatter.cs:4 | 40 | методы: Format, Format |
| CachedStringFormatter | class |  | CachedStringFormatter.cs:44 | 51 | методы: Format, Format |
| CachedStringFormatter | class |  | CachedStringFormatter.cs:95 | 62 | методы: Format, Format |
| CachedStringFormatter | class |  | CachedStringFormatter.cs:157 | 73 | методы: Format, Format |
| CachedStringFormatter | class |  | CachedStringFormatter.cs:230 | 84 | методы: Format, Format |
| CachedStringFormatterFloat | class | CachedStringFormatter<float> | CachedStringFormatterFloat.cs:3 | 18 |  |
| CachedStringFormatterInt | class | CachedStringFormatter<int> | CachedStringFormatterInt.cs:3 | 13 |  |
| CachedStringFormatterXuiRgbaColor | class | CachedStringFormatter<Color32> | CachedStringFormatterXuiRgbaColor.cs:4 | 14 |  |
| CaseInsensitiveStringDictionary | class | Dictionary<string, TValue> | CaseInsensitiveStringDictionary.cs:4 | 35 |  |
| CharacterColliderHelper | class | MonoBehaviour | CharacterColliderHelper.cs:3 | 4 |  |
| CharacterConstructUtils | class |  | CharacterConstructUtils.cs:10 | 1127 | методы: Stitch, MatchRigs, Find, CreateViz, DestroyViz |
| CollectionDebugWrapper | class | EnumerableDebugWrapper<T>, ICollection<T> | CollectionDebugWrapper.cs:4 | 60 | методы: Add, Clear, Contains, CopyTo, Remove |
| CollectWaterUtils | class |  | CollectWaterUtils.cs:4 | 96 | методы: CollectWater |
| CollectWaterUtils.WaterPoint | struct |  | CollectWaterUtils.cs:6 | 17 |  |
| Color32EqualityComparer | class | IEqualityComparer<Color32> | Color32EqualityComparer.cs:4 | 23 | методы: Equals, GetHashCode |
| ColorSpectrum | class |  | ColorSpectrum.cs:4 | 99 | методы: FromTexture, GetValue, Exists |
| ColorSwatchApplicator | class | MonoBehaviour | ColorSwatchApplicator.cs:3 | 53 | методы: ApplyColorSwatch |
| CoroutineCancellationToken | class |  | CoroutineCancellationToken.cs:1 | 15 | методы: Cancel, IsCancelled |
| CWeightList | class |  | CWeightList.cs:4 | 12 |  |
| DChunkSquareMeshPool | class |  | DChunkSquareMeshPool.cs:4 | 66 | методы: GetObject, ReturnObject |
| DecoUtils | class |  | DecoUtils.cs:4 | 230 | методы: IsBigDeco, GetDecoRadius, CanPlaceDeco, CanPlaceDeco, HasDecoAllowed |
| DecoUtils.DecoAllowedTest | delegate |  | DecoUtils.cs:6 | 1 | delegate: public delegate bool DecoAllowedTest(EnumDecoAllowed decoAllowed) |
| DelegateGetTerrainHeight | delegate |  | DelegateGetTerrainHeight.cs:1 | 1 | delegate: public delegate float DelegateGetTerrainHeight(float x, float y, float z) |
| DictionaryAddEventHandler | delegate |  | DictionaryAddEventHandler.cs:1 | 1 | delegate: public delegate void DictionaryAddEventHandler<TKey, TValue>(object sender, DictionaryChan |
| DictionaryChangedEventArgs | class | EventArgs | DictionaryChangedEventArgs.cs:3 | 18 |  |
| DictionaryDebugWrapper | class | CollectionDebugWrapper<KeyValuePair<TKey, TValue>>, IDiction | DictionaryDebugWrapper.cs:4 | 79 | методы: Add, ContainsKey, Remove, TryGetValue |
| DictionaryEntryModifiedEventHandler | delegate |  | DictionaryEntryModifiedEventHandler.cs:1 | 1 | delegate: public delegate void DictionaryEntryModifiedEventHandler<TKey, TValue>(object sender, Dict |
| DictionaryExtension | class |  | DictionaryExtension.cs:5 | 97 | методы: RemoveAll, RemoveAll, CopyTo, CopyKeysTo, CopyKeysTo |
| DictionaryKeyList | class |  | DictionaryKeyList.cs:3 | 33 | методы: Add, Remove, Replace, Clear |
| DictionaryKeyValueList | class |  | DictionaryKeyValueList.cs:3 | 42 | методы: Add, Set, Remove, Clear |
| DictionaryLinkedList | class |  | DictionaryLinkedList.cs:3 | 56 | методы: Add, Set, Remove, Clear |
| DictionaryList | class |  | DictionaryList.cs:3 | 60 | методы: Add, Set, Remove, Get, Clear |
| DictionaryNameId | class |  | DictionaryNameId.cs:3 | 50 | методы: Add, Contains, Get, Get |
| DictionaryNameIdMapping | class |  | DictionaryNameIdMapping.cs:1 | 33 | методы: Add, Clear, FindId |
| DictionaryRemoveEventHandler | delegate |  | DictionaryRemoveEventHandler.cs:1 | 1 | delegate: public delegate void DictionaryRemoveEventHandler<TKey, TValue>(object sender, DictionaryC |
| DictionaryUpdatedValueEventHandler | delegate |  | DictionaryUpdatedValueEventHandler.cs:1 | 1 | delegate: public delegate void DictionaryUpdatedValueEventHandler<TKey, TValue>(object sender, Dicti |
| DynamicObjectPool | class |  | DynamicObjectPool.cs:3 | 128 | методы: AllocateBlock, Allocate, Allocate, Free, Free |
| DynamicPropertiesCache | class |  | DynamicPropertiesCache.cs:8 | 132 | методы: Cleanup, Store, Cache, Stats |
| EnumBodyPartHitExtensions | class |  | EnumBodyPartHitExtensions.cs:3 | 100 | методы: IsNone, IsArm, IsLeg, IsLeftLeg, IsRightLeg |
| EnumBoxCache | class |  | EnumBoxCache.cs:3 | 23 | методы: GetBoxed |
| EnumDamageSourceExtensions | class |  | EnumDamageSourceExtensions.cs:1 | 7 | методы: AffectedByArmor |
| EnumDecoAllowedExtensions | class |  | EnumDecoAllowedExtensions.cs:4 | 124 | методы: GetSlope, WithSlope, GetSize, WithSize, AllowBigDeco |
| EnumDictionary | class | Dictionary<TKey, TValue> | EnumDictionary.cs:4 | 35 |  |
| EnumEntityStunTypeExtensions | class |  | EnumEntityStunTypeExtensions.cs:3 | 8 | методы: CanMove |
| EnumExtensions | class |  | EnumExtensions.cs:5 | 8 | методы: GetDocumentation |
| EnumUtils | class |  | EnumUtils.cs:6 | 312 | методы: ToStringCached, Ordinal, TryFromOrdinal, Parse, Parse |
| EnumUtils.EnumInfoCache | class |  | EnumUtils.cs:8 | 163 | методы: GetName, Parse, TryParse, HasName |
| EventPrefabs | class |  | EventPrefabs.cs:5 | 166 | методы: GetPrefabs, GetPrefabsSerialized, TryPlaceAt, Remove, Save |
| EventPrefabsClient | class |  | EventPrefabsClient.cs:1 | 59 | методы: TryAdd, Remove |
| EventSubClient | class |  | EventSubClient.cs:12 | 210 | методы: Connect, Disconnect, Cleanup |
| EventSubMessage | class |  | EventSubMessage.cs:5 | 13 |  |
| EventSubMetadata | class |  | EventSubMetadata.cs:4 | 18 |  |
| ExtensionChunkDatabase | class | DatabaseWithFixedDS<long, byte[]> | ExtensionChunkDatabase.cs:3 | 47 |  |
| Extensions | class |  | Extensions.cs:8 | 590 | методы: FindInChildren, FindTagInChildren, FindInChilds, GetComponentInChildren, GetComponentInChildren |
| FastEnumConverter | class |  | FastEnumConverter.cs:4 | 13 | методы: ToInt |
| FastEnumIntEqualityComparer | class | IEqualityComparer<TEnum> | FastEnumIntEqualityComparer.cs:4 | 18 | методы: Equals, GetHashCode |
| FastWireNode | class | MonoBehaviour, IWireNode | FastWireNode.cs:5 | 414 | методы: Awake, BuildMesh, SetWireColor, SetPulseSpeed, SetPulseColor |
| FileBackedArray | class | IBackedArray<T>, IDisposable | FileBackedArray.cs:11 | 441 | методы: Dispose, ThrowIfDisposed, GetMemory, GetReadOnlyMemory, GetMemoryUnsafe |
| FileBackedArray.FileBackedArrayHandle | class | IBackedArrayHandle, IDisposable | FileBackedArray.cs:58 | 207 | методы: Dispose, ThrowIfDisposed, ThrowIfCannotWrite, Flush, GetMemory |
| FileBackedArray.FileBackedArrayMemoryManager | class | MemoryManager<T> | FileBackedArray.cs:16 | 41 | методы: GetSpan, Pin, Unpin |
| FileBackedArray.OnWrittenHandler | delegate |  | FileBackedArray.cs:13 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate void OnWrittenHandler(int start, |
| FileBackedDecoOccupiedMap | class | IDisposable | FileBackedDecoOccupiedMap.cs:5 | 151 | методы: Get, CopyDecoChunkRow, Dispose, SaveAsTexture |
| FireControllerUtils | class |  | FireControllerUtils.cs:1 | 18 | методы: SpawnParticleEffect |
| FloatRange | struct |  | FloatRange.cs:1 | 25 | методы: IsSet, Random, ToString |
| GCUtils | class |  | GCUtils.cs:7 | 53 | методы: UnloadAndCollectStart, UnloadAndCollectCo, WaitForIdle |
| GeometryUtils | class |  | GeometryUtils.cs:3 | 107 | методы: IntersectRayTriangle, NearestPointOnLine, NearestPointOnEdgeLoop, RotatePlaneAroundPoint, RotateRectAboutY |
| GeometryUtils.Triangle | struct |  | GeometryUtils.cs:5 | 10 |  |
| HairColorSwatch | class | ScriptableObject | HairColorSwatch.cs:3 | 83 | методы: ApplyToMaterial, ApplySwatchToGameObject |
| HashSetList | class |  | HashSetList.cs:3 | 28 | методы: Add, Remove, Clear |
| HeightMapUtils | class |  | HeightMapUtils.cs:6 | 608 | методы: TryGetHeightDataFromResources, GetHeightDataFromWorld, GetHeightDataFromImageFile, ConvertDTMToHeightData, ConvertDTMToHeightData |
| HSBColor | struct |  | HSBColor.cs:4 | 190 | методы: FromColor, ToColor, ToColor, ToString, Lerp |
| HsvColor | struct |  | HsvColor.cs:1 | 56 | методы: ToString |
| HSVUtil | class |  | HSVUtil.cs:4 | 102 | методы: ConvertRgbToHsv, ConvertRgbToHsv, ConvertHsvToRgb |
| IBackedArray | interface | IDisposable | IBackedArray.cs:3 | 16 | интерфейс: GetMemory, GetReadOnlyMemory, GetMemoryUnsafe, GetReadOnlyMemoryUnsafe |
| IBackedArrayHandle | interface | IDisposable | IBackedArrayHandle.cs:3 | 6 | интерфейс: Flush |
| IBackedArrayView | interface | IDisposable | IBackedArrayView.cs:3 | 10 | интерфейс: Flush |
| IBinaryReaderOrWriter | interface |  | IBinaryReaderOrWriter.cs:4 | 36 | интерфейс: ReadWrite, ReadWrite, ReadWrite, ReadWrite |
| IEnumerableExtensions | class |  | IEnumerableExtensions.cs:6 | 21 | методы: IsEmpty, Join |
| ILaunchPrefExtensions | class |  | ILaunchPrefExtensions.cs:3 | 23 | методы: ToCommandLine, ToCommandLine, ToCommandLine |
| IMemoryPoolableObject | interface |  | IMemoryPoolableObject.cs:1 | 6 | интерфейс: Reset, Cleanup |
| InControlExtensions | class |  | InControlExtensions.cs:7 | 300 | методы: GetBindingString, GetGamepadSourceString, GetBlankDPadSourceString, TryLocalizeButtonName, UnbindBindingsOfType |
| IncrementalHashExtensions | class |  | IncrementalHashExtensions.cs:5 | 81 | методы: AppendDataNoAlloc, AppendDataNoAlloc, AppendDataNoAlloc, AppendDataNoAlloc, AppendDataNoAlloc |
| INeighborBlockCache | interface |  | INeighborBlockCache.cs:1 | 20 | интерфейс: Init, Clear, GetChunk, GetNeighborChunk |
| IntHashMap | class |  | IntHashMap.cs:3 | 193 | методы: lookup, containsItem, addKey, removeObject, clearMap |
| IntHashMapEntry | class |  | IntHashMapEntry.cs:1 | 60 | методы: getHash, getValue, equals, hashCode, toString |
| IntRange | struct |  | IntRange.cs:1 | 37 | методы: IsSet, Random, RandomInclusive, ToString |
| IOnAnimatorIKCallback | interface |  | IOnAnimatorIKCallback.cs:1 | 4 | интерфейс: OnAnimatorIK |
| IOnPostRender | interface |  | IOnPostRender.cs:1 | 4 | интерфейс: OnPostRender |
| IOUtils | class |  | IOUtils.cs:7 | 81 | методы: CalcHashSync, CalcHashCoroutine, CalcCrcCoroutine, HashUint |
| IRegionFileChunkSnapshotUtil | interface |  | IRegionFileChunkSnapshotUtil.cs:1 | 12 | интерфейс: TakeSnapshot, WriteSnapshot, LoadChunk, Free |
| IRegionFileDebugUtil | interface |  | IRegionFileDebugUtil.cs:1 | 4 | интерфейс: GetLocationString |
| IThreadingSemantics | interface |  | IThreadingSemantics.cs:3 | 8 | интерфейс: Synchronize, Synchronize, InterlockedAdd |
| LabelUrlUtils | class |  | LabelUrlUtils.cs:4 | 199 | методы: RegisterLabelUrlHandler, HandleLabelUrlClick, HandleLabelUrlHover, BuildUrlFunctionString, BuildUrlFunctionString |
| LabelUrlUtils.HandleTextClickUrlDelegate | delegate |  | LabelUrlUtils.cs:14 | 1 | delegate: public delegate void HandleTextClickUrlDelegate(XUiView _sender, string _sourceUrl, Dictio |
| LabelUrlUtils.HandleTextHoverUrlDelegate | delegate |  | LabelUrlUtils.cs:16 | 1 | delegate: public delegate void HandleTextHoverUrlDelegate(XUiView _sender, string _sourceUrl, Dictio |
| LabelUrlUtils.SHandlerData | struct |  | LabelUrlUtils.cs:6 | 7 |  |
| LandClaimBoundsHelper | class |  | LandClaimBoundsHelper.cs:5 | 142 | методы: RemoveBoundsHelper, GetBoundsHelper, InitHelpers, CleanupHelpers |
| LandClaimBoundsHelper.BoundsHelperEntry | class |  | LandClaimBoundsHelper.cs:7 | 24 | методы: Remove |
| LastAccessHelper | class |  | LastAccessHelper.cs:3 | 67 | методы: CreateScope |
| LastAccessHelper.Scope | struct | IDisposable | LastAccessHelper.cs:5 | 17 | методы: Dispose |
| LayerStackInfo | struct |  | LayerStackInfo.cs:1 | 8 |  |
| LinkedDictionary | class | IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TV | LinkedDictionary.cs:6 | 329 | методы: GetEnumerator, Clear, Add, Remove, ContainsKey |
| LinkedDictionary.KeyCollection | struct | ICollection<TKey>, IEnumerable<TKey> | LinkedDictionary.cs:8 | 70 | методы: GetEnumerator, Add, Clear, Contains, CopyTo |
| LinkedDictionary.ValueCollection | struct | ICollection<TValue>, IEnumerable<TValue> | LinkedDictionary.cs:79 | 77 | методы: GetEnumerator, Add, Clear, Contains, CopyTo |
| ListDebugWrapper | class | CollectionDebugWrapper<T>, IList<T> | ListDebugWrapper.cs:4 | 63 | методы: IndexOf, Insert, RemoveAt |
| ListExtensions | class |  | ListExtensions.cs:6 | 24 | методы: GetInternalArray |
| ListExtensions.ArrayAccessor | class |  | ListExtensions.cs:8 | 16 |  |
| LoosePool | class |  | LoosePool.cs:4 | 164 | методы: Alloc, Free, FreeAll, GetCount, GetTotalItems |
| ManualTaskScheduler | class | TaskScheduler, IDisposable | ManualTaskScheduler.cs:7 | 123 | методы: Dispose, ProcessTasks |
| ManyToManyDictionary | class |  | ManyToManyDictionary.cs:5 | 277 | методы: Clear, Add, Contains, ContainsKey, ContainsValue |
| ManyToManyDictionary.Entry | class |  | ManyToManyDictionary.cs:7 | 35 | методы: GetHashCode, Equals |
| ManyToManyDictionary.KeysView | class | IReadOnlyCollection<TKey>, IEnumerable<TKey> | ManyToManyDictionary.cs:71 | 27 | методы: GetEnumerator |
| ManyToManyDictionary.ValuesView | class | IReadOnlyCollection<TValue>, IEnumerable<TValue> | ManyToManyDictionary.cs:43 | 27 | методы: GetEnumerator |
| MathUtils | class |  | MathUtils.cs:4 | 194 | методы: Clamp, Lerp, Min, Min, Min |
| MemoryBackedArray | class | IBackedArray<T>, IDisposable | MemoryBackedArray.cs:5 | 316 | методы: Dispose, ThrowIfDisposed, GetMemory, GetReadOnlyMemory, GetMemoryUnsafe |
| MemoryBackedArray.MemoryBackedArrayHandle | class | IBackedArrayHandle, IDisposable | MemoryBackedArray.cs:7 | 21 | методы: Dispose, Flush |
| MemoryBackedArray.MemoryBackedArrayUnsafeHandle | class | IBackedArrayHandle, IDisposable | MemoryBackedArray.cs:29 | 75 | методы: Dispose, ThrowIfDisposed, ThrowIfCannotWrite, Flush |
| MemoryBackedArray.MemoryBackedArrayView | class | IBackedArrayView<T>, IDisposable | MemoryBackedArray.cs:105 | 87 | методы: Dispose, ThrowIfDisposed, ThrowIfCannotWrite, Flush |
| MemoryPooledArray | class |  | MemoryPooledArray.cs:4 | 141 | методы: Alloc, Grow, Grow, Free, FreeAll |
| MemoryPooledArraySizes | class |  | MemoryPooledArraySizes.cs:1 | 8 |  |
| MemoryPooledObject | class |  | MemoryPooledObject.cs:3 | 149 | методы: SetCapacity, AllocSync, Alloc, FreeSync, FreeSync |
| MemoryPools | class |  | MemoryPools.cs:6 | 149 | методы: InitStatic, Cleanup, GetDebugInfo, GetDebugInfoEx, GetDebugInfoArrays |
| MemoryTracker | class |  | MemoryTracker.cs:9 | 481 | методы: New, Delete, SetEstimationFunction, Dump, DebugOnGui |
| MemoryTracker.Allocation | struct |  | MemoryTracker.cs:24 | 15 | методы: GetOwnedBytes |
| MemoryTracker.AllocationsForType | class |  | MemoryTracker.cs:40 | 30 | методы: ClearDeadAllocations |
| MemoryTracker.AllocationsForType.Summary | struct |  | MemoryTracker.cs:42 | 8 |  |
| MemoryTracker.EstimatedMemoryContext | struct |  | MemoryTracker.cs:11 | 10 |  |
| MemoryTracker.EstimateOwnedBytes | delegate |  | MemoryTracker.cs:22 | 1 | delegate: public delegate int EstimateOwnedBytes(object obj) |
| NoThreadingSemantics | class | IThreadingSemantics | NoThreadingSemantics.cs:3 | 18 | методы: Synchronize, Synchronize, InterlockedAdd |
| ObservableDictionary | class | IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TV | ObservableDictionary.cs:5 | 253 | методы: Add, Remove, ContainsKey, TryGetValue, Add |
| ObservableDictionary.EChangeType | enum |  | ObservableDictionary.cs:7 | 6 | enum (3): Added, Removed, Updated |
| OneToManyDictionary | class |  | OneToManyDictionary.cs:6 | 227 | методы: Add, ContainsKey, ContainsValue, TryGetByKey, TryGetByKey |
| OneToManyDictionary.Entry | class |  | OneToManyDictionary.cs:8 | 35 | методы: GetHashCode, Equals |
| OneToManyDictionary.ValuesView | class | IReadOnlyCollection<TValue>, IEnumerable<TValue> | OneToManyDictionary.cs:44 | 27 | методы: GetEnumerator |
| OneToOneDictionary | class |  | OneToOneDictionary.cs:5 | 156 | методы: Add, RemoveByKey, RemoveByValue, TryGetByKey, TryGetByValue |
| OneToOneDictionary.Entry | class |  | OneToOneDictionary.cs:7 | 35 | методы: GetHashCode, Equals |
| OptimizedList | class |  | OptimizedList.cs:4 | 246 | методы: Last, Add, Add, AddSafe, AddSafe |
| OversizedBlockUtils | class |  | OversizedBlockUtils.cs:5 | 115 | методы: GetLocalStabilityBounds, GetWorldAlignedBoundsExtents, GetBlockWorldToLocalMatrix, IsBlockCenterWithinBounds, EnumerateOverlappingCells |
| PackedBoolArray | class |  | PackedBoolArray.cs:4 | 185 | методы: Clone, CopyFrom, Write, Write, Write |
| ParsingMethodCache | class |  | ParsingMethodCache.cs:5 | 528 | методы: RegisterCustomParsingMethod, TryGetParsingDelegate, TryParseDirect, TryGetTypeConverterFromString, TryGetTypeConverterFromType |
| ParsingMethodCache.ParsingMethodData | class |  | ParsingMethodCache.cs:7 | 94 | методы: TryGetDelegateForSourceType |
| ParsingMethodCache.ParsingMethodTypeCache | class |  | ParsingMethodCache.cs:102 | 76 | методы: TryGetParsingDelegate |
| ParsingMethodCache.RawConverterFromStringDelegate | delegate |  | ParsingMethodCache.cs:179 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate bool RawConverterFromStringDeleg |
| ParsingMethodCache.RawConverterTypeToTypeDelegate | delegate |  | ParsingMethodCache.cs:182 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate bool RawConverterTypeToTypeDeleg |
| PerlinNoise | class |  | PerlinNoise.cs:4 | 177 | методы: Noise01, Noise, Noise, FBM, Lerp |
| PinnedBuffer | class | IDisposable | PinnedBuffer.cs:5 | 45 | методы: Create, Dispose |
| PinnedBuffer | class | PinnedBuffer | PinnedBuffer.cs:50 | 138 | методы: Dispose, AsRef, AsBytes, AsSpan, AsReadOnlySpan |
| PinnedBuffer.Ownership | enum |  | PinnedBuffer.cs:7 | 6 | enum (3): Pin, Clone, Steal |
| PinnedBufferRef | struct |  | PinnedBufferRef.cs:5 | 42 | методы: AsSpan, AsReadOnlySpan, AsBytes, CreateNativeArray |
| PList | class | List<T> | PList.cs:5 | 60 | методы: Write, Read, MarkToRemove, RemoveAllMarked |
| PooledBinaryReader | class | BinaryReader, IBinaryReaderOrWriter | PooledBinaryReader.cs:8 | 668 | методы: SetBaseStream, PeekChar, Read, ReadBoolean, ReadByte |
| PooledBinaryReader.StreamReadSizeMarker | struct |  | PooledBinaryReader.cs:10 | 6 |  |
| PooledBinaryWriter | class | BinaryWriter, IBinaryReaderOrWriter | PooledBinaryWriter.cs:8 | 534 | методы: SetBaseStream, Flush, Seek, Write, Write |
| PooledBinaryWriter.EMarkerSize | enum |  | PooledBinaryWriter.cs:10 | 6 | enum (3): UInt8, UInt16, UInt32 |
| PooledBinaryWriter.StreamWriteSizeMarker | struct |  | PooledBinaryWriter.cs:17 | 6 |  |
| PooledExpandableMemoryStream | class | MemoryStream, IMemoryPoolableObject | PooledExpandableMemoryStream.cs:4 | 27 | методы: Close, Reset, Cleanup |
| PooledMemoryStream | class | MemoryStream, IMemoryPoolableObject | PooledMemoryStream.cs:3 | 18 | методы: Reset, Cleanup |
| ProfilerCaptureUtils | class |  | ProfilerCaptureUtils.cs:3 | 30 | методы: CreateMemoryProfiler |
| ProfilerGameUtils | class |  | ProfilerGameUtils.cs:4 | 85 | методы: TryGetFlyingPlayer, WaitForSingleChunkToLoad, WaitForSingleChunkToLoad, WaitForChunksAroundObserverToLoad |
| ProfilerUtils | class |  | ProfilerUtils.cs:11 | 185 | методы: GetAvailableMetricsCsv, AppendLastValue, AreMipMapsStreamed, AreMipMapsStreamed, CalculateTextureSizeBytes |
| RandomPositionGenerator | class |  | RandomPositionGenerator.cs:4 | 219 | методы: CalcAround, CalcTowards, CalcAway, CalcInDir, CalcNear |
| ReaderWriterLockSlimExtensions | class |  | ReaderWriterLockSlimExtensions.cs:4 | 68 | методы: ReadLockScope, WriteLockScope, UpgradableReadLockScope |
| ReaderWriterLockSlimExtensions.ReadScope | struct | IDisposable | ReaderWriterLockSlimExtensions.cs:6 | 16 | методы: Dispose |
| ReaderWriterLockSlimExtensions.UpgradeableReadScope | struct | IDisposable | ReaderWriterLockSlimExtensions.cs:40 | 16 | методы: Dispose |
| ReaderWriterLockSlimExtensions.WriteScope | struct | IDisposable | ReaderWriterLockSlimExtensions.cs:23 | 16 | методы: Dispose |
| ReadOnlyDictionaryWrapper | class | IReadOnlyDictionary<TKey, TValueOut>, IEnumerable<KeyValuePa | ReadOnlyDictionaryWrapper.cs:4 | 53 | методы: GetEnumerator, ContainsKey, TryGetValue |
| ReadOnlyListWrapper | class | IReadOnlyList<TOut>, IEnumerable<TOut> | ReadOnlyListWrapper.cs:4 | 25 | методы: GetEnumerator |
| RefCountedBuffer | class | IDisposable | RefCountedBuffer.cs:3 | 205 | методы: Dispose, CreateRef, CreateFromExisting, CreateFromExisting, CreatePooled |
| RefCountedBuffer.SharedBuffer | class | IDisposable | RefCountedBuffer.cs:5 | 109 | методы: Dispose, Increment, Decrement, CreateRef |
| ReferenceEqualityComparer | class | IEqualityComparer | ReferenceEqualityComparer.cs:5 | 35 |  |
| ReferenceEqualityComparer | class | IEqualityComparer<T> | ReferenceEqualityComparer.cs:40 | 35 |  |
| RingBuffer | class |  | RingBuffer.cs:1 | 75 | методы: Add, Clear, SetToLast, Peek, GetPrev |
| SDCSDataUtils | class |  | SDCSDataUtils.cs:6 | 428 | методы: SetupData, GetRaceList, GetVariantList, GetHairNames, GetEyeColorNames |
| SDCSDataUtils.GenderKey | struct |  | SDCSDataUtils.cs:24 | 6 |  |
| SDCSDataUtils.HairColorData | struct |  | SDCSDataUtils.cs:8 | 8 |  |
| SDCSDataUtils.HairData | struct |  | SDCSDataUtils.cs:17 | 6 |  |
| SDCSDataUtils.HairTypes | enum |  | SDCSDataUtils.cs:31 | 7 | enum (4): Hair, Mustache, Chops, Beard |
| SDCSUtils | class |  | SDCSUtils.cs:11 | 1833 | методы: Stitch, MatchRigs, Find, CreateVizTP, CreateVizFP |
| SDCSUtils.AssetRefs | class |  | SDCSUtils.cs:96 | 39 | методы: AddAssetHandle, ReleaseAssets, LogAssets |
| SDCSUtils.SlotAllowedBonesCache | class |  | SDCSUtils.cs:59 | 36 | методы: Set, TryGet, Remove, Clear |
| SDCSUtils.SlotData | class |  | SDCSUtils.cs:13 | 19 |  |
| SDCSUtils.SlotData.HairMaskTypes | enum |  | SDCSUtils.cs:15 | 6 | enum (3): Full, Hat, None |
| SDCSUtils.TransformCatalog | class | Dictionary<string, Transform> | SDCSUtils.cs:33 | 25 |  |
| SdDirectory | class |  | SdDirectory.cs:6 | 265 | методы: CreateDirectory, GetLastWriteTime, GetLastWriteTimeUtc, Exists, GetFiles |
| SdDirectoryInfo | class | SdFileSystemInfo | SdDirectoryInfo.cs:6 | 288 | методы: CreateSubdirectory, Create, GetFiles, GetFiles, GetFiles |
| SdDirectoryInfoExtensions | class |  | SdDirectoryInfoExtensions.cs:4 | 8 | методы: IsDirEmpty |
| SdEncoding | class |  | SdEncoding.cs:3 | 4 |  |
| SdFile | class |  | SdFile.cs:6 | 545 | методы: OpenText, CreateText, AppendText, Copy, Copy |
| SdFileInfo | class | SdFileSystemInfo | SdFileInfo.cs:3 | 211 | методы: OpenText, CreateText, AppendText, CopyTo, CopyTo |
| SdFileSystemInfo | class |  | SdFileSystemInfo.cs:4 | 77 | методы: Delete, Refresh |
| SdXDocument | class |  | SdXDocument.cs:4 | 8 | методы: Load |
| SdXDocumentExtensions | class |  | SdXDocumentExtensions.cs:4 | 8 | методы: SdSave |
| SdXmlDocumentExtensions | class |  | SdXmlDocumentExtensions.cs:4 | 14 | методы: SdLoad, SdSave |
| SetColorPickerColor | class | MonoBehaviour | SetColorPickerColor.cs:4 | 19 | методы: SetToCurrent |
| SimpleBitStream | class |  | SimpleBitStream.cs:4 | 111 | методы: Reset, Add, GetNext, GetNextOffset, Write |
| SimplexNoise | class |  | SimplexNoise.cs:1 | 123 | методы: noise |
| SingleThreadTaskScheduler | class | TaskScheduler, IDisposable | SingleThreadTaskScheduler.cs:8 | 235 | методы: Dispose, ExecuteNoWait, ExecuteNoWait, ExecuteAndWait, ExecuteAndWait |
| SizeUtils | class |  | SizeUtils.cs:3 | 132 | методы: FormatSize, FormatSize, FormatSize, FormatSize |
| SkinnedCollisionHelper | class | MonoBehaviour | SkinnedCollisionHelper.cs:4 | 110 |  |
| SmartArray | class |  | SmartArray.cs:3 | 91 | методы: clear, write, read, get, set |
| SpanUtils | class |  | SpanUtils.cs:5 | 167 | методы: GetHashCode, ConcatAccLength, ConcatCopyThenSlice, Concat, Concat |
| SpeedTreeMotionVectorHelper | class | MonoBehaviour | SpeedTreeMotionVectorHelper.cs:4 | 27 | методы: Init |
| StackSortUtil | class |  | StackSortUtil.cs:4 | 132 | методы: CombineAndSortStacks, SortStacks, IsIgnoredSlot |
| Stat | class |  | Stat.cs:3 | 306 | методы: Tick, ResetValue, CopyFrom, Write, Read |
| Stat.StatTypes | enum |  | Stat.cs:5 | 8 | enum (5): Health, Stamina, Food, Water, CoreTemp |
| StreamModeRead | enum |  | StreamModeRead.cs:1 | 6 | enum (3): Persistency, FromServer, FromClient |
| StreamModeWrite | enum |  | StreamModeWrite.cs:1 | 6 | enum (3): Persistency, ToServer, ToClient |
| StreamUtils | class |  | StreamUtils.cs:5 | 427 | методы: ReadInt64, Write, ReadInt32, ReadInt32, Write |
| StringParsers | class |  | StringParsers.cs:8 | 2167 | методы: ParseSInt8, ParseUInt8, TryParseSInt8, TryParseUInt8, TryParseSInt8 |
| StringParsers.EFloatParseState | enum |  | StringParsers.cs:25 | 11 | enum (7): SignOrIntegralDigit, IntegralDigit, DecimalDigit, ExponentialTest, ExponentialSignOrDigit, ExponentialDigit… |
| StringParsers.SeparatorPositions | struct |  | StringParsers.cs:12 | 12 |  |
| StringParsersTests | class |  | StringParsersTests.cs:6 | 433 | методы: RunTests |
| StringParsersTests.ParseFunc | delegate |  | StringParsersTests.cs:8 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate T ParseFunc<T>(string _in) |
| StringParsersTests.TestClassBase | class |  | StringParsersTests.cs:14 | 48 | методы: RunTests, GetResults |
| StringParsersTests.TestClassParse | class | TestClassBase<TOut> | StringParsersTests.cs:63 | 59 | методы: RunTests |
| StringParsersTests.TestClassTryParse | class | TestClassBase<TOut> | StringParsersTests.cs:123 | 40 | методы: RunTests |
| StringParsersTests.TryParseFunc | delegate |  | StringParsersTests.cs:11 | 2 | delegate: [PublicizedFrom(EAccessModifier.Private)] public delegate bool TryParseFunc<T>(string _in, |
| StringSpan | struct |  | StringSpan.cs:5 | 520 | методы: AsSpan, ToString, Slice, Slice, Equals |
| StringSpan.CharSplitEnumerator | struct |  | StringSpan.cs:7 | 61 | методы: GetEnumerator, MoveNext |
| StringSpan.SeparatorSplitAnyEnumerator | struct |  | StringSpan.cs:198 | 90 | методы: GetEnumerator, MoveNext |
| StringSpan.StringSplitEnumerator | struct |  | StringSpan.cs:69 | 69 | методы: GetEnumerator, MoveNext |
| StringSpan.WhitespaceSplitEnumerator | struct |  | StringSpan.cs:139 | 58 | методы: GetEnumerator, MoveNext |
| StringSpanDictionary | class | IDictionary<string, T>, ICollection<KeyValuePair<string, T>> | StringSpanDictionary.cs:4 | 259 | методы: Add, ContainsKey, Remove, TryGetValue, GetEnumerator |
| StringUtils | class |  | StringUtils.cs:4 | 49 | методы: ToLowerWithUserLocale, ToUpperWithUserLocale |
| Tags | class |  | Tags.cs:1 | 118 |  |
| TaskManager | class |  | TaskManager.cs:4 | 145 | методы: Init, Destroy, Update, CreateGroup, CreateGroup |
| TaskManager.Task | class |  | TaskManager.cs:23 | 20 |  |
| TaskManager.TaskGroup | class |  | TaskManager.cs:6 | 16 |  |
| ThreadContainer | class |  | ThreadContainer.cs:1 | 55 | методы: Init, ThreadExtraWork, MainExtraWork, Clear |
| ThreadContainerPool | class |  | ThreadContainerPool.cs:4 | 62 | методы: GetObject, ReturnObject |
| ThreadedFileWriterQueue | class |  | ThreadedFileWriterQueue.cs:4 | 67 | методы: Write |
| ThreadInfoParam | class |  | ThreadInfoParam.cs:1 | 149 | методы: Init, ClearAll |
| ThreadInfoParamPool | class |  | ThreadInfoParamPool.cs:4 | 103 | методы: GetObject, GetObjectBig, ReturnObject |
| ThreadManager | class |  | ThreadManager.cs:10 | 567 | методы: ReleaseTaskInfo, StartThread, StartThread, AddSingleTask, AddSingleTaskMainThread |
| ThreadManager.ExitCallbackTask | delegate |  | ThreadManager.cs:111 | 1 | delegate: public delegate void ExitCallbackTask(TaskInfo _ti, Exception _e) |
| ThreadManager.ExitCallbackThread | delegate |  | ThreadManager.cs:109 | 1 | delegate: public delegate void ExitCallbackThread(ThreadInfo _ti, Exception _e) |
| ThreadManager.MainThreadTaskFunctionDelegate | delegate |  | ThreadManager.cs:107 | 1 | delegate: public delegate void MainThreadTaskFunctionDelegate(object _parameter) |
| ThreadManager.MainThreadTaskInfo | struct |  | ThreadManager.cs:90 | 8 |  |
| ThreadManager.TaskFunctionDelegate | delegate |  | ThreadManager.cs:105 | 1 | delegate: public delegate void TaskFunctionDelegate(TaskInfo _taskInfo) |
| ThreadManager.TaskInfo | class |  | ThreadManager.cs:64 | 25 | методы: WaitForEnd |
| ThreadManager.ThreadFunctionDelegate | delegate |  | ThreadManager.cs:103 | 1 | delegate: public delegate void ThreadFunctionDelegate(ThreadInfo _threadInfo) |
| ThreadManager.ThreadFunctionEndDelegate | delegate |  | ThreadManager.cs:101 | 1 | delegate: public delegate void ThreadFunctionEndDelegate(ThreadInfo _threadInfo, bool _exitForExcept |
| ThreadManager.ThreadFunctionLoopDelegate | delegate |  | ThreadManager.cs:99 | 1 | delegate: public delegate int ThreadFunctionLoopDelegate(ThreadInfo _threadInfo) |
| ThreadManager.ThreadInfo | class |  | ThreadManager.cs:12 | 51 | методы: RequestTermination, TerminationRequested, HasTerminated, WaitForEnd |
| ThreadProcessing | class |  | ThreadProcessing.cs:3 | 128 | методы: Init, RemoveTreatedElement, CancelThread, CancelThreadAndWaitFinished, IsThreadFinished |
| ThreadProcessingPool | class |  | ThreadProcessingPool.cs:4 | 61 | методы: GetObject, ReturnObject |
| ThreadSafeSemantics | class | IThreadingSemantics | ThreadSafeSemantics.cs:4 | 36 | методы: Synchronize, InterlockedAdd, Synchronize |
| TList | class | ICollection<T>, IEnumerable<T> | TList.cs:7 | 721 | методы: GetEnumerator, Dispose, Add, AddRange, AddIfNotExist |
| TQueue | class | ICollection, IEnumerable | TQueue.cs:6 | 250 | методы: GetEnumerator, CopyTo, CopyTo, Enqueue, Dequeue |
| UnsafeBitArraySetIndicesEnumerator | struct | IEnumerator<int>, IEnumerator | UnsafeBitArraySetIndicesEnumerator.cs:6 | 106 | методы: MoveNext, Reset, Dispose |
| UnsafeFixedBuffer | struct | IDisposable | UnsafeFixedBuffer.cs:6 | 75 | методы: AddThreadSafe, Clear, AsNativeArray, Dispose, CalculateOwnedBytes |
| UnsafeFixedBuffer.Data | struct |  | UnsafeFixedBuffer.cs:8 | 7 |  |
| UtilList | class |  | UtilList.cs:4 | 190 | методы: Clear, Add, Peek, Dequeue, RemoveNFirst |
| Utils | class |  | Utils.cs:16 | 1956 | методы: InitStatic, GetChildPath, SetTagsRecursively, SetTagsIfNoneRecursively, SetTagsIfMatchRecursively |
| Utils.EnumHitDirection | enum | byte | Utils.cs:18 | 9 | enum (6): Front, Back, Left, Right, Explosion, None |
| Utils.ERestartAntiCheatMode | enum |  | Utils.cs:28 | 6 | enum (3): KeepAntiCheatMode, ForceOff, ForceOn |
| ZipFileExtensionsSd | class |  | ZipFileExtensionsSd.cs:5 | 115 | методы: CreateFromDirectory, CreateEntryFromFile, AddSearchPattern |
