# Домен THIRD_PARTY: Сторонние библиотеки внутри сборки (не мод-цель)

Типов (с вложенными): 163; верхнего уровня: 137; файлов: 137; строк кода ≈ 15612.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| ArrayValue | class |  | CoverClippingTool/ArrayValue.cs:6 | 27 | методы: Clone |
| BlockSettings | class |  | CoverClippingTool/BlockSettings.cs:6 | 18 | методы: ResetToDefault |
| BlockShapeInfo | class |  | CoverClippingTool/BlockShapeInfo.cs:10 | 326 | форма блока Shape="Info" |
| Box2F | struct |  | SharpEXR.AttributeTypes/Box2F.cs:3 | 19 | методы: ToString |
| Box2I | struct |  | SharpEXR.AttributeTypes/Box2I.cs:3 | 19 | методы: ToString |
| Channel | class |  | SharpEXR/Channel.cs:3 | 38 | методы: ToString |
| ChannelConfiguration | enum |  | SharpEXR/ChannelConfiguration.cs:3 | 5 | enum (2): BGR, RGB |
| ChannelList | class | IEnumerable<Channel>, IEnumerable | SharpEXR/ChannelList.cs:6 | 70 | методы: Read, GetEnumerator |
| CharacterGroundingReport | struct |  | KinematicCharacterController/CharacterGroundingReport.cs:5 | 30 | методы: CopyFrom |
| CharacterTransientGroundingReport | struct |  | KinematicCharacterController/CharacterTransientGroundingReport.cs:5 | 24 | методы: CopyFrom |
| Check | class |  | UniLinq/Check.cs:5 | 207 | методы: Source, Source1AndSource2, SourceAndFuncAndSelector, SourceAndFunc, SourceAndSelector |
| Chromaticities | struct |  | SharpEXR.AttributeTypes/Chromaticities.cs:3 | 18 |  |
| ConcurrentHashSet | class | IReadOnlyCollection<T>, IEnumerable<T> | ConcurrentCollections/ConcurrentHashSet.cs:10 | 588 | методы: Add, Clear, Contains, TryRemove, GetEnumerator |
| ConcurrentHashSet.Node | class |  | ConcurrentCollections/ConcurrentHashSet.cs:30 | 16 |  |
| ConcurrentHashSet.Tables | class |  | ConcurrentCollections/ConcurrentHashSet.cs:13 | 16 |  |
| ContactShadows | class | MonoBehaviour | PostEffects/ContactShadows.cs:7 | 229 |  |
| CoverMaskBlockPlacer | class | MonoBehaviour | CoverClippingTool/CoverMaskBlockPlacer.cs:6 | 26 | методы: UpdateSelectedMultiBlock |
| CurvatureMapGenerator | class |  | JBooth.MicroSplat/CurvatureMapGenerator.cs:5 | 261 | методы: CreateMap |
| DataSource | enum |  | CoverClippingTool/DataSource.cs:3 | 5 | enum (2): Block, Shape |
| Enumerable | class |  | UniLinq/Enumerable.cs:7 | 3058 | методы: Aggregate, Aggregate, Aggregate, All, Any |
| Enumerable.Fallback | enum |  | UniLinq/Enumerable.cs:9 | 6 | enum (2): Default, Throw |
| EnvMap | enum |  | SharpEXR.AttributeTypes/EnvMap.cs:3 | 5 | enum (2): LatLong, Cube |
| EXRAttribute | class |  | SharpEXR/EXRAttribute.cs:7 | 262 | методы: Read, ToString, Read |
| EXRCompression | enum |  | SharpEXR/EXRCompression.cs:3 | 11 | enum (8): None, RLE, ZIPS, ZIP, PIZ, PXR24… |
| EXRFile | class |  | SharpEXR/EXRFile.cs:8 | 197 | методы: Read, GetScanLinesPerBlock, GetBytesPerPixel, GetBitsPerPixel, FromFile |
| EXRFormatException | class | Exception | SharpEXR/EXRFormatException.cs:5 | 16 |  |
| EXRHeader | class |  | SharpEXR/EXRHeader.cs:6 | 128 | методы: Read, TryGetAttribute |
| EXRPart | class |  | SharpEXR/EXRPart.cs:10 | 727 | методы: GetHalfs, GetHalfs, GetHalfs, GetFloats, GetFloats |
| EXRReader | class | IDisposable, IEXRReader | SharpEXR/EXRReader.cs:7 | 131 | методы: ReadByte, ReadInt32, ReadUInt32, ReadHalf, ReadSingle |
| EXRVersion | struct |  | SharpEXR/EXRVersion.cs:3 | 81 |  |
| EXRVersionFlags | enum |  | SharpEXR/EXRVersionFlags.cs:5 | 8 | enum (4): IsSinglePartTiled, LongNames, NonImageParts, MultiPart |
| Extensions | class |  | Assets.DuckType.Jiggle/Extensions.cs:6 | 49 | методы: Append, FromToRotation, Scale, Inverse, GetOrthogonalVectors |
| Gamma | class |  | SharpEXR.ColorSpace/Gamma.cs:5 | 114 | методы: Expand, Compress, Expand, Compress, Expand |
| GammaEncoding | enum |  | SharpEXR/GammaEncoding.cs:3 | 6 | enum (3): Linear, Gamma, sRGB |
| GlitterLight | class | MonoBehaviour | JBooth.MicroSplat/GlitterLight.cs:6 | 31 |  |
| Grouping | class | IGrouping<K, T>, IEnumerable<T> | UniLinq/Grouping.cs:6 | 38 | методы: GetEnumerator |
| Half | struct | IComparable, IFormattable | SharpEXR/Half.cs:7 | 605 | методы: Negate, Add, Subtract, Multiply, Divide |
| HalfHelper | class |  | SharpEXR/HalfHelper.cs:5 | 200 | методы: HalfToSingle, SingleToHalf, Negate, Abs, IsNaN |
| HashSetLong | class | ICollection<long>, IEnumerable<long> | System.Collections.Generic/HashSetLong.cs:7 | 852 | методы: CopyTo, CopyTo, CopyTo, Add, Clear |
| HashSetLong.Enumerator | struct | IEnumerator<long>, IEnumerator | System.Collections.Generic/HashSetLong.cs:58 | 88 | методы: MoveNext, Dispose |
| HashSetLong.HashSetEqualityComparer | class | IEqualityComparer<HashSetLong> | System.Collections.Generic/HashSetLong.cs:19 | 38 | методы: Equals, GetHashCode |
| HashSetLong.Link | struct |  | System.Collections.Generic/HashSetLong.cs:11 | 7 |  |
| HashSetLong.PrimeHelper | class |  | System.Collections.Generic/HashSetLong.cs:147 | 55 | методы: ToPrime |
| HitStabilityReport | struct |  | KinematicCharacterController/HitStabilityReport.cs:5 | 26 |  |
| ICharacterController | interface |  | KinematicCharacterController/ICharacterController.cs:5 | 26 | интерфейс: UpdateRotation, UpdateVelocity, BeforeCharacterUpdate, PostGroundingUpdate |
| IEXRReader | interface | IDisposable | SharpEXR/IEXRReader.cs:5 | 26 | интерфейс: ReadByte, ReadInt32, ReadUInt32, ReadHalf |
| IGrouping | interface | IEnumerable<TElement>, IEnumerable | UniLinq/IGrouping.cs:6 | 4 | интерфейс |
| ILinkFile | interface | IDisposable | mumblelib/ILinkFile.cs:6 | 26 | интерфейс: Tick |
| ILookup | interface | IEnumerable<IGrouping<TKey, TElement>>, IEnumerable | UniLinq/ILookup.cs:6 | 8 | интерфейс: Contains |
| ImageDestFormat | enum |  | SharpEXR/ImageDestFormat.cs:3 | 21 | enum (18): RGB8, RGBA8, PremultipliedRGBA8, RGB16, RGBA16, PremultipliedRGBA16… |
| ImageSourceFormat | enum |  | SharpEXR/ImageSourceFormat.cs:3 | 7 | enum (4): SingleRGBA, HalfRGBA, SingleRGB, HalfRGB |
| IMoverController | interface |  | KinematicCharacterController/IMoverController.cs:5 | 4 | интерфейс: UpdateMovement |
| IOrderedEnumerable | interface | IEnumerable<TElement>, IEnumerable | UniLinq/IOrderedEnumerable.cs:7 | 4 | интерфейс: CreateOrderedEnumerable |
| Jiggle | class | MonoBehaviour | Assets.DuckType.Jiggle/Jiggle.cs:7 | 286 | методы: ScheduledUpdate, DebugString |
| JiggleScheduler | class |  | Assets.DuckType.Jiggle/JiggleScheduler.cs:7 | 80 | методы: Register, Deregister, Update, FixedUpdate |
| KeyCode | struct |  | SharpEXR.AttributeTypes/KeyCode.cs:3 | 16 |  |
| KinematicCharacterMotor | class | MonoBehaviour | KinematicCharacterController/KinematicCharacterMotor.cs:6 | 1629 | методы: HandleRemoveComponent, ValidateData, SetCapsuleCollisionsActivation, SetMovementCollisionsSolvingActivation, SetGroundSolvingActivation |
| KinematicCharacterMotorState | struct |  | KinematicCharacterController/KinematicCharacterMotorState.cs:6 | 21 |  |
| KinematicCharacterSystem | class | MonoBehaviour | KinematicCharacterController/KinematicCharacterSystem.cs:7 | 206 | методы: EnsureCreation, GetInstance, SetCharacterMotorsCapacity, RegisterCharacterMotor, UnregisterCharacterMotor |
| LevelMode | enum |  | SharpEXR/LevelMode.cs:3 | 6 | enum (3): One, Mipmap, Ripmap |
| LineOrder | enum |  | SharpEXR/LineOrder.cs:3 | 6 | enum (3): IncreasingY, DecreasingY, RandomY |
| LinkFileManager | class |  | mumblelib/LinkFileManager.cs:5 | 13 | методы: Open |
| Lookup | class | IEnumerable<IGrouping<TKey, TElement>>, IEnumerable | UniLinq/Lookup.cs:7 | 89 | методы: ApplyResultSelector, Contains, GetEnumerator |
| M33F | struct |  | SharpEXR.AttributeTypes/M33F.cs:3 | 17 |  |
| M44F | struct |  | SharpEXR.AttributeTypes/M44F.cs:3 | 24 |  |
| MicroSplatProceduralTextureUtil | class |  | JBooth.MicroSplat/MicroSplatProceduralTextureUtil.cs:5 | 181 | методы: Sample |
| MicroSplatProceduralTextureUtil.Int4 | struct |  | JBooth.MicroSplat/MicroSplatProceduralTextureUtil.cs:14 | 10 |  |
| MicroSplatProceduralTextureUtil.NoiseUVMode | enum |  | JBooth.MicroSplat/MicroSplatProceduralTextureUtil.cs:7 | 6 | enum (3): UV, World, Triplanar |
| MicroSplatRuntimeUtil | class |  | JBooth.MicroSplat/MicroSplatRuntimeUtil.cs:5 | 28 | методы: UnityUVScaleToUVScale, UVScaleToUnityUVScale |
| MovementSweepState | enum |  | KinematicCharacterController/MovementSweepState.cs:3 | 7 | enum (4): Initial, AfterFirstHit, FoundBlockingCrease, FoundBlockingCorner |
| NetworkError | enum |  | UnityEngine.Networking/NetworkError.cs:3 | 16 | enum (13): Ok, WrongHost, WrongConnection, WrongChannel, NoResources, BadMessage… |
| NGSS_Directional | class | MonoBehaviour | PI.NGSS/NGSS_Directional.cs:7 | 494 |  |
| NGSS_Directional.ShadowMapResolution | enum |  | PI.NGSS/NGSS_Directional.cs:11 | 10 | enum (7): UseQualitySettings, VeryLow, Low, Med, High, Ultra… |
| NGSS_FrustumShadows | class | MonoBehaviour | PI.NGSS/NGSS_FrustumShadows.cs:7 | 413 |  |
| NGSS_FrustumShadows_7DTD | class | MonoBehaviour | PI.NGSS/NGSS_FrustumShadows_7DTD.cs:7 | 417 |  |
| NGSS_Local | class | MonoBehaviour | PI.NGSS/NGSS_Local.cs:7 | 122 |  |
| NoiseTextureSet | class | ScriptableObject | PostEffects/NoiseTextureSet.cs:5 | 16 | методы: GetTexture, GetTexture |
| OffsetTable | class | IEnumerable<uint>, IEnumerable | SharpEXR/OffsetTable.cs:6 | 35 | методы: Read, GetEnumerator |
| OrderedEnumerable | class | IOrderedEnumerable<TElement>, IEnumerable<TElement> | UniLinq/OrderedEnumerable.cs:7 | 33 | методы: GetEnumerator, CreateContext, CreateOrderedEnumerable |
| OrderedSequence | class | OrderedEnumerable<TElement> | UniLinq/OrderedSequence.cs:6 | 52 | методы: GetEnumerator, CreateContext |
| OverlapResult | struct |  | KinematicCharacterController/OverlapResult.cs:5 | 6 |  |
| ParallelReaderCreationDelegate | delegate |  | SharpEXR/ParallelReaderCreationDelegate.cs:3 | 1 | delegate: public delegate IEXRReader ParallelReaderCreationDelegate() |
| PartType | enum |  | SharpEXR/PartType.cs:3 | 7 | enum (4): ScanLine, Tiled, DeepScanLine, DeepTile |
| PhysicsMover | class | MonoBehaviour | KinematicCharacterController/PhysicsMover.cs:6 | 173 | методы: ValidateData, SetPosition, SetRotation, SetPositionAndRotation, VelocityUpdate |
| PhysicsMoverState | struct |  | KinematicCharacterController/PhysicsMoverState.cs:6 | 11 |  |
| PixelType | enum |  | SharpEXR/PixelType.cs:3 | 6 | enum (3): UInt, Half, Float |
| PositionXmlAttribute | class | XmlAttribute, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlAttribute.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlCDataSection | class | XmlCDataSection, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlCDataSection.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlComment | class | XmlComment, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlComment.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlDeclaration | class | XmlDeclaration, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlDeclaration.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlDocument | class | XmlDocument | ICSharpCode.WpfDesign.XamlDom/PositionXmlDocument.cs:7 | 133 | методы: CreateElement, CreateAttribute, CreateCDataSection, CreateComment, CreateDocumentFragment |
| PositionXmlDocumentFragment | class | XmlDocumentFragment, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlDocumentFragment.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlDocumentType | class | XmlDocumentType, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlDocumentType.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlElement | class | XmlElement, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlElement.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlEntityReference | class | XmlEntityReference, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlEntityReference.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlImplementation | class | XmlImplementation | ICSharpCode.WpfDesign.XamlDom/PositionXmlImplementation.cs:5 | 7 | методы: CreateDocument |
| PositionXmlProcessingInstruction | class | XmlProcessingInstruction, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlProcessingInstruction.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlSignificantWhitespace | class | XmlSignificantWhitespace, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlSignificantWhitespace.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlText | class | XmlText, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlText.cs:5 | 32 | методы: HasLineInfo |
| PositionXmlWhitespace | class | XmlWhitespace, IXmlLineInfo | ICSharpCode.WpfDesign.XamlDom/PositionXmlWhitespace.cs:5 | 32 | методы: HasLineInfo |
| ProceduralAnimation | class | MonoBehaviour | Assets.DuckType.Jiggle/ProceduralAnimation.cs:6 | 54 |  |
| PropertyValue | struct |  | CoverClippingTool/PropertyValue.cs:5 | 11 | методы: Clone |
| QuickSort | class |  | UniLinq/QuickSort.cs:6 | 56 | методы: Sort |
| Rational | struct |  | SharpEXR.AttributeTypes/Rational.cs:3 | 13 | методы: ToString |
| ReadOnlyAttribute | class | PropertyAttribute | KinematicCharacterController/ReadOnlyAttribute.cs:5 | 3 |  |
| Renderable | struct |  | CoverClippingTool/Renderable.cs:5 | 8 |  |
| RigidbodyInteractionType | enum |  | KinematicCharacterController/RigidbodyInteractionType.cs:3 | 6 | enum (3): None, Kinematic, SimulatedDynamic |
| RigidbodyProjectionHit | struct |  | KinematicCharacterController/RigidbodyProjectionHit.cs:5 | 12 |  |
| RLE | class |  | SharpEXR.Compression/RLE.cs:3 | 45 | методы: Uncompress, MemSet |
| RoundingMode | enum |  | SharpEXR/RoundingMode.cs:3 | 5 | enum (2): Down, Up |
| SdfBinary | class | SdfTag | SDF/SdfBinary.cs:5 | 15 | методы: WritePayload |
| SdfBool | class | SdfTag | SDF/SdfBool.cs:5 | 14 | методы: WritePayload |
| SdfByteArray | class | SdfTag | SDF/SdfByteArray.cs:5 | 15 | методы: WritePayload |
| SdfData | class |  | SDF/SdfData.cs:6 | 110 | методы: Add, Remove, GetInt, GetFloat, GetString |
| SdfFile | class |  | SDF/SdfFile.cs:7 | 160 | методы: Load, Save, Set, Set, Set |
| SdfFloat | class | SdfTag | SDF/SdfFloat.cs:5 | 14 | методы: WritePayload |
| SdfInt | class | SdfTag | SDF/SdfInt.cs:5 | 14 | методы: WritePayload |
| SdfReader | class |  | SDF/SdfReader.cs:6 | 66 | методы: Read |
| SdfString | class | SdfTag | SDF/SdfString.cs:5 | 19 | методы: WritePayload |
| SdfTag | class |  | SDF/SdfTag.cs:5 | 18 | методы: WritePayload |
| SdfTagType | enum |  | SDF/SdfTagType.cs:3 | 12 | enum (9): Unknown, End, Int, String, Bool, ByteArray… |
| SdfWriter | class |  | SDF/SdfWriter.cs:6 | 17 | методы: Write |
| SelectedBlockInfo | struct |  | CoverClippingTool/SelectedBlockInfo.cs:7 | 33 |  |
| ShapeData | class |  | CoverClippingTool/ShapeData.cs:6 | 29 | методы: Clone |
| ShapeDataSet | class |  | CoverClippingTool/ShapeDataSet.cs:7 | 11 |  |
| ShapeReference | struct |  | CoverClippingTool/ShapeReference.cs:5 | 7 |  |
| ShapeSettings | class | IEquatable<ShapeSettings> | WaterClippingTool/ShapeSettings.cs:6 | 63 | методы: ResetToDefault, CopyFrom, Equals |
| SkinToneTable | class | ScriptableObject | SDCS/SkinToneTable.cs:7 | 91 | методы: TryGetTone, IsTintable |
| SkinToneTable.RaceSkinTones | class |  | SDCS/SkinToneTable.cs:10 | 9 |  |
| SortContext | class | IComparer<int> | UniLinq/SortContext.cs:5 | 20 | методы: Initialize, Compare |
| SortDirection | enum |  | UniLinq/SortDirection.cs:3 | 6 | enum (2): Ascending, Descending |
| SortSequenceContext | class | SortContext<TElement> | UniLinq/SortSequenceContext.cs:6 | 50 | методы: Initialize, Compare |
| StepHandlingMethod | enum |  | KinematicCharacterController/StepHandlingMethod.cs:3 | 6 | enum (3): None, Standard, Extra |
| TextureArrayConfig | class | ScriptableObject | JBooth.MicroSplat/TextureArrayConfig.cs:7 | 366 | методы: IsScatter, IsDecal, FindConfig |
| TextureArrayConfig.AllTextureChannel | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:11 | 8 | enum (5): R, G, B, A, Custom |
| TextureArrayConfig.ClusterMode | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:97 | 6 | enum (3): None, TwoVariations, ThreeVariations |
| TextureArrayConfig.Compression | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:28 | 10 | enum (7): AutomaticCompressed, ForceDXT, ForcePVR, ForceETC2, ForceASTC, ForceCrunch… |
| TextureArrayConfig.PackingMode | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:78 | 5 | enum (2): Fastest, Quality |
| TextureArrayConfig.PBRWorkflow | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:72 | 5 | enum (2): Metallic, Specular |
| TextureArrayConfig.PlatformTextureOverride | class |  | JBooth.MicroSplat/TextureArrayConfig.cs:126 | 5 |  |
| TextureArrayConfig.SourceTextureSize | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:84 | 6 | enum (3): Unchanged, k32, k256 |
| TextureArrayConfig.TextureArrayGroup | class |  | JBooth.MicroSplat/TextureArrayConfig.cs:104 | 21 |  |
| TextureArrayConfig.TextureArraySettings | class |  | JBooth.MicroSplat/TextureArrayConfig.cs:51 | 20 |  |
| TextureArrayConfig.TextureChannel | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:20 | 7 | enum (4): R, G, B, A |
| TextureArrayConfig.TextureEntry | class |  | JBooth.MicroSplat/TextureArrayConfig.cs:132 | 105 | методы: Reset, HasTextures |
| TextureArrayConfig.TextureMode | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:91 | 5 | enum (2): Basic, PBR |
| TextureArrayConfig.TextureSize | enum |  | JBooth.MicroSplat/TextureArrayConfig.cs:39 | 11 | enum (8): k4096, k2048, k1024, k512, k256, k128… |
| TileDesc | struct |  | SharpEXR.AttributeTypes/TileDesc.cs:3 | 25 | методы: ToString |
| TimeCode | struct |  | SharpEXR.AttributeTypes/TimeCode.cs:3 | 6 |  |
| tMat3x3 | struct |  | SharpEXR.ColorSpace/tMat3x3.cs:3 | 132 | методы: SetCol, Invert |
| tVec2 | struct |  | SharpEXR.ColorSpace/tVec2.cs:3 | 6 |  |
| tVec3 | struct |  | SharpEXR.ColorSpace/tVec3.cs:3 | 8 |  |
| UnixLinkFile | class | ILinkFile, IDisposable | mumblelib/UnixLinkFile.cs:8 | 237 | методы: Tick, Dispose |
| UnixLinkFile.LinuxLinkMemory | struct |  | mumblelib/UnixLinkFile.cs:11 | 29 |  |
| Util | class |  | mumblelib/Util.cs:8 | 23 | методы: SetVector3, SetString, SetContext |
| V2F | struct |  | SharpEXR.AttributeTypes/V2F.cs:3 | 15 | методы: ToString |
| V2I | struct |  | SharpEXR.AttributeTypes/V2I.cs:3 | 15 | методы: ToString |
| V3F | struct |  | SharpEXR.AttributeTypes/V3F.cs:3 | 19 | методы: ToString |
| V3I | struct |  | SharpEXR.AttributeTypes/V3I.cs:3 | 19 | методы: ToString |
| WaterClippingPlanePlacer | class | MonoBehaviour | WaterClippingTool/WaterClippingPlanePlacer.cs:5 | 15 | методы: GetPlane |
| WindowsLinkFile | class | ILinkFile, IDisposable | mumblelib/WindowsLinkFile.cs:9 | 173 | методы: Tick, Dispose |
| WindowsLinkFile.WindowsLinkMemory | struct |  | mumblelib/WindowsLinkFile.cs:12 | 29 |  |
| XYZ | class |  | SharpEXR.ColorSpace/XYZ.cs:5 | 34 | методы: CalcColorSpaceConversion_RGB_to_XYZ, CalcColorSpaceConversion_RGB_to_XYZ |
