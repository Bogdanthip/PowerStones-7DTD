# Домен MISC_UNITY_HELPERS: Мелкие Unity-хелперы, отладка, тестовые скрипты

Типов (с вложенными): 95; верхнего уровня: 77; файлов: 76; строк кода ≈ 9352.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AttachmentTestSceneTools | class | MonoBehaviour | AttachmentTestSceneTools.cs:5 | 94 |  |
| AutoTurretController | class | MonoBehaviour, IPowerSystemCamera | AutoTurretController.cs:4 | 228 | методы: OnDestroy, Init, SetConeVisible, SetLaserVisible, SetPitch |
| AutoTurretFireController | class | MonoBehaviour | AutoTurretFireController.cs:6 | 1100 | методы: Init, OnDestroy, PlayerFire, Fire, OnPoweredOff |
| AutoTurretFireController.TurretEntitySorter | class | IComparer<Entity> | AutoTurretFireController.cs:16 | 37 | методы: Compare, DistanceSqr |
| AutoTurretFireController.TurretState | enum |  | AutoTurretFireController.cs:8 | 7 | enum (3): Asleep, Awake, Overheated |
| AutoTurretPitchLerp | class | MonoBehaviour | AutoTurretPitchLerp.cs:4 | 55 | методы: Init, SetPitch, UpdatePitch |
| AutoTurretYawLerp | class | MonoBehaviour | AutoTurretYawLerp.cs:4 | 63 | методы: Init, SetYaw, UpdateYaw |
| AuxBoneTracker | class | MonoBehaviour | AuxBoneTracker.cs:4 | 4 |  |
| Blinking | class | LightState | Blinking.cs:6 | 45 |  |
| CharacterClickHandler | class | MonoBehaviour | CharacterClickHandler.cs:3 | 9 | методы: HandleClick |
| CharacterControllerAbstract | class |  | CharacterControllerAbstract.cs:3 | 46 | методы: Enable, SetStepOffset, GetStepOffset, SetSize, SetCenter |
| CharacterControllerKinematic | class | CharacterControllerAbstract | CharacterControllerKinematic.cs:5 | 135 | методы: Enable, SetStepOffset, GetStepOffset, SetSize, SetCenter |
| CharacterGazeController | class | MonoBehaviour | CharacterGazeController.cs:5 | 392 | методы: SnapNextUpdate |
| CharacterMatrixOverride | class | MonoBehaviour | CharacterMatrixOverride.cs:5 | 110 | методы: Init |
| CharacterMatrixOverride.RendererSettings | class |  | CharacterMatrixOverride.cs:7 | 7 |  |
| CharacterShaderLODControl | class | MonoBehaviour | CharacterShaderLODControl.cs:5 | 41 |  |
| CloneToTransform | class | MonoBehaviour | CloneToTransform.cs:4 | 178 |  |
| ColliderHitCallForward | class | MonoBehaviour | ColliderHitCallForward.cs:3 | 12 | методы: OnControllerColliderHit |
| Colliders | class |  | Colliders.cs:3 | 66 | методы: Trace, TraceAll |
| ControllerDebugLabel | class | MonoBehaviour | ControllerDebugLabel.cs:8 | 219 | методы: AddDebugProvider, RemoveDebugProvider |
| ControllerDebugMacros | class | MonoBehaviour | ControllerDebugMacros.cs:8 | 406 | методы: AddDebugMacro, AddDebugMacro, RemoveDebugMacro |
| ControllerDebugMacros.DebugDirection | enum |  | ControllerDebugMacros.cs:10 | 6 | enum (3): Up, Down, Neutral |
| DebugDrawNormals | class | MonoBehaviour | DebugDrawNormals.cs:5 | 120 |  |
| DebugDrawNormals.Data | class |  | DebugDrawNormals.cs:8 | 9 |  |
| DebugLines | class | MonoBehaviour | DebugLines.cs:5 | 167 | методы: Create, Create, CreateAttached, AddPoint, AddCube |
| DebugWrapper | class |  | DebugWrapper.cs:5 | 289 |  |
| DebugWrapper.DummyScope | class | IDisposable | DebugWrapper.cs:7 | 14 | методы: Dispose |
| DebugWrapper.Enumerator | class | IEnumerator, IDisposable | DebugWrapper.cs:147 | 33 | методы: Dispose, MoveNext, Reset |
| DebugWrapper.Enumerator | class | IEnumerator<T>, IEnumerator | DebugWrapper.cs:181 | 42 | методы: Dispose, MoveNext, Reset |
| DebugWrapper.ReadScope | class | IDisposable | DebugWrapper.cs:22 | 53 | методы: Dispose |
| DebugWrapper.ReadWriteScope | class | IDisposable | DebugWrapper.cs:76 | 70 | методы: Dispose |
| DebugWrapperException | class | Exception | DebugWrapperException.cs:3 | 16 |  |
| DropdownArrowButtons | class | MonoBehaviour | DropdownArrowButtons.cs:5 | 8 |  |
| EAutoShapeType | enum |  | EAutoShapeType.cs:1 | 6 | enum (3): None, Helper, Shape |
| EnumColliderEnabledFlags | enum |  | EnumColliderEnabledFlags.cs:3 | 8 | enum (4): Disabled, Collision, Ragdoll, All |
| EnumColliderMode | enum |  | EnumColliderMode.cs:1 | 7 | enum (4): Disabled, Collision, Ragdoll, RagdollDead |
| EnumColliderType | enum |  | EnumColliderType.cs:3 | 8 | enum (4): None, Normal, Detail, All |
| EnumerableDebugWrapper | class | EnumerableDebugWrapper, IEnumerable<T> | EnumerableDebugWrapper.cs:4 | 21 | методы: GetEnumerator |
| EnumerableDebugWrapper | class | DebugWrapper, IEnumerable | EnumerableDebugWrapper.cs:25 | 21 | методы: GetEnumerator |
| ExampleDragDropItem | class | UIDragDropItem | ExampleDragDropItem.cs:3 | 28 |  |
| ExampleDragDropSurface | class | MonoBehaviour | ExampleDragDropSurface.cs:3 | 5 |  |
| EyeAdv_AutoDilation | class | MonoBehaviour | EyeAdv_AutoDilation.cs:4 | 83 |  |
| EyeLidController | class | MonoBehaviour | EyeLidController.cs:4 | 133 |  |
| EyeLidController.BlinkState | enum |  | EyeLidController.cs:6 | 7 | enum (3): Open, Closing, Opening |
| FeatherFlutter | class | MonoBehaviour | FeatherFlutter.cs:4 | 72 |  |
| Fluctuating | class | LightState | Fluctuating.cs:5 | 197 |  |
| IBodyColliderInstance | interface |  | IBodyColliderInstance.cs:3 | 8 | интерфейс |
| LagPosition | class | MonoBehaviour | LagPosition.cs:4 | 75 | методы: OnRepositionEnd, ResetPosition |
| LagRotation | class | MonoBehaviour | LagRotation.cs:4 | 52 | методы: OnRepositionEnd |
| LookAtTarget | class | MonoBehaviour | LookAtTarget.cs:4 | 33 |  |
| NGuiPanelFade | class | MonoBehaviour | NGuiPanelFade.cs:4 | 131 | методы: StartFadeOut |
| NGuiUIFollowTarget | class | MonoBehaviour | NGuiUIFollowTarget.cs:4 | 89 |  |
| NGuiWdwDebugPanels | class | MonoBehaviour | NGuiWdwDebugPanels.cs:9 | 1435 | методы: ToggleDisplay, ShowGeneralData, showDebugPanel_FocusedBlock, showDebugPanel_FocusedBlock, SetActivePanels |
| NGuiWdwDebugPanels.EDebugDataType | enum |  | NGuiWdwDebugPanels.cs:11 | 6 | enum (2): Off, General |
| NGuiWdwDebugPanels.EGuiState | enum |  | NGuiWdwDebugPanels.cs:28 | 7 | enum (3): CalcSize, Draw, Count |
| NGuiWdwDebugPanels.EPerformanceDisplayType | enum |  | NGuiWdwDebugPanels.cs:18 | 9 | enum (5): Off, Fps, FpsAndHeat, FpsAndFpsGraph, FpsAndNetGraphs |
| NGuiWdwDebugPanels.PanelDefinition | class |  | NGuiWdwDebugPanels.cs:36 | 22 |  |
| OpenURLOnClick | class | MonoBehaviour | OpenURLOnClick.cs:3 | 16 |  |
| PanWithMouse | class | MonoBehaviour | PanWithMouse.cs:4 | 43 |  |
| PerspectivePixelPerfect | class | MonoBehaviour | PerspectivePixelPerfect.cs:4 | 20 |  |
| PhysicsBodyBoxCollider | class | PhysicsBodyColliderBase | PhysicsBodyBoxCollider.cs:3 | 69 |  |
| PhysicsBodyCapsuleCollider | class | PhysicsBodyColliderBase | PhysicsBodyCapsuleCollider.cs:3 | 76 |  |
| PhysicsBodyColliderBase | class | IBodyColliderInstance | PhysicsBodyColliderBase.cs:5 | 61 | методы: WriteToXML |
| PhysicsBodyColliderConfiguration | class |  | PhysicsBodyColliderConfiguration.cs:6 | 138 | методы: Write, Read |
| PhysicsBodyInstance | class |  | PhysicsBodyInstance.cs:4 | 101 | методы: BindColliders, SetColliderMode, GetTransformForColliderTag |
| PhysicsBodyLayout | class |  | PhysicsBodyLayout.cs:6 | 106 | методы: New, Rename, Remove, Find, Reset |
| PhysicsBodyNullCollider | class | PhysicsBodyColliderBase | PhysicsBodyNullCollider.cs:3 | 14 |  |
| PhysicsBodySphereCollider | class | PhysicsBodyColliderBase | PhysicsBodySphereCollider.cs:3 | 69 |  |
| PropTransform | struct | IEquatable<PropTransform> | PropTransform.cs:4 | 70 | методы: Read, Write, ToString, Equals, Equals |
| Pulsing | class | LightState | Pulsing.cs:5 | 9 |  |
| ReadProceduralTextureExample | class | MonoBehaviour | ReadProceduralTextureExample.cs:5 | 63 |  |
| ReleaseAssetsOnDestroy | class | MonoBehaviour | ReleaseAssetsOnDestroy.cs:5 | 29 | методы: AddAssetHandle, CopyTo |
| RemoveSelfLater | class | MonoBehaviour | RemoveSelfLater.cs:4 | 17 |  |
| RootTransformRef | class | MonoBehaviour | RootTransformRef.cs:3 | 4 |  |
| RootTransformRefEntity | class | RootTransformRef | RootTransformRefEntity.cs:3 | 61 | методы: AddIfEntity, FindEntityUpwards, GunOpen, GunClose, GunRemoveRound |
| RootTransformRefParent | class | RootTransformRef | RootTransformRefParent.cs:3 | 37 | методы: FindRoot |
| Rotate | class | MonoBehaviour | ShinyScreenSpaceRaytracedReflections/Rotate.cs:5 | 12 |  |
| RotateObject | class | MonoBehaviour | RotateObject.cs:3 | 21 |  |
| SetShadowMapAsGlobalTexture | class | MonoBehaviour | SetShadowMapAsGlobalTexture.cs:5 | 48 |  |
| SkinningTestSceneTools | class | MonoBehaviour | SkinningTestSceneTools.cs:4 | 89 |  |
| SmartTextMesh | class | MonoBehaviour | SmartTextMesh.cs:5 | 226 | методы: Start, CanRenderString, WrapTextToWidth |
| Spin | class | MonoBehaviour | Spin.cs:4 | 54 | методы: ApplyDelta |
| SpinningBladeTrapBladeController | class | MonoBehaviour | SpinningBladeTrapBladeController.cs:6 | 192 | методы: Init |
| SpinningBladeTrapController | class | MonoBehaviour | SpinningBladeTrapController.cs:5 | 480 | методы: Init, DamageSelf, StopAllSounds, Cleanup |
| SpinningBladeTrapController.BladeTrapStates | enum |  | SpinningBladeTrapController.cs:7 | 11 | enum (7): IsOff, RandomWaitToStart, IsStarting, IsOn, IsOnPartlyBroken, IsOnBroken… |
| SpinWithMouse | class | MonoBehaviour | SpinWithMouse.cs:4 | 31 |  |
| TextEllipsisAnimator | class |  | TextEllipsisAnimator.cs:4 | 298 | методы: GetNextAnimatedString, SetBaseString |
| TextEllipsisAnimator.AnimationMode | enum |  | TextEllipsisAnimator.cs:6 | 6 | enum (3): Off, Final, All |
| TransformDebug | class | MonoBehaviour | TransformDebug.cs:8 | 262 | методы: SetEnabled, ApplyRemoteSetting, Test |
| TransformDebug.TransformState | class |  | TransformDebug.cs:10 | 26 | методы: Update |
| TurnTable | class | MonoBehaviour | TurnTable.cs:3 | 25 |  |
| UpdateLight | class | MonoBehaviour | UpdateLight.cs:5 | 180 | методы: AddRendererNameToIgnore, SetTintColorForItem, SetTintColor, SetTintColor, Reset |
| UpdateLightOnAllMaterials | class | UpdateLight | UpdateLightOnAllMaterials.cs:1 | 22 |  |
| UpdateLightOnChunkMesh | class | MonoBehaviour | UpdateLightOnChunkMesh.cs:4 | 122 | методы: SetChunkMesh, Reset |
| UpdateLightOnPlayers | class | UpdateLight | UpdateLightOnPlayers.cs:4 | 72 | методы: ForceUpdate |
