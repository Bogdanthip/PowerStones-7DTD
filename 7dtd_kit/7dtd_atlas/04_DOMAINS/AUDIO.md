# Домен AUDIO: Звук и динамическая музыка

Типов (с вложенными): 150; верхнего уровня: 136; файлов: 133; строк кода ≈ 10852.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| AbstractConfiguration | class | IConfiguration | DynamicMusic/AbstractConfiguration.cs:9 | 59 | методы: CountFor, CreateWrapper, ParseFromXml, Get, GetBufferSize |
| AbstractDayTimeTracker | class | AbstractFilter, IFilter<SectionType> | DynamicMusic/AbstractDayTimeTracker.cs:5 | 38 |  |
| AbstractDayTimeTracker.DayPeriodType | enum | byte | DynamicMusic/AbstractDayTimeTracker.cs:7 | 9 | enum (5): Morning, Day, Night, Dusk, Dawn |
| AbstractFilter | class | IFilter<SectionType> | DynamicMusic/AbstractFilter.cs:6 | 9 | методы: Filter |
| AbstractMusicTimeTracker | class | AbstractFilter, IFilter<SectionType> | DynamicMusic/AbstractMusicTimeTracker.cs:5 | 25 |  |
| Adventure | class | LayeredSection<FixedLayerMixer> | DynamicMusic/Adventure.cs:8 | 23 |  |
| AmbientAudioController | class | IGamePrefsChangedListener | AmbientAudioController.cs:4 | 52 | методы: SetAmbientVolume, OnGamePrefChanged |
| AudioBiome | class |  | AudioBiome.cs:3 | 71 | методы: Add, TransitionFrom, TransitionTo, Pause, UnPause |
| AudioGamepadRumbleSource | class |  | AudioGamepadRumbleSource.cs:3 | 44 | методы: SetAudioSource, GetSample, Clear |
| AudioMixerManager | class | MonoBehaviour | AudioMixerManager.cs:6 | 76 | методы: Update |
| AudioMixerManager.SnapshotController | class |  | AudioMixerManager.cs:8 | 7 |  |
| AudioObject | class |  | AudioObject.cs:9 | 620 | методы: Init, SetValue, SetBiomeVolume, Pause, UnPause |
| AudioObject.PlayOrder | enum |  | AudioObject.cs:28 | 6 | enum (3): Random, FirstToLast, ByValue |
| AudioObject.Trigger | enum |  | AudioObject.cs:12 | 15 | enum (12): Rain, Snow, Thunder, TimeOfDay, Dusk, Dawn… |
| AudioPlayer | class | MonoBehaviour | AudioPlayer.cs:5 | 142 | методы: Play, OnEnable, OnDisable, OnDestroy |
| AudioSourceLifetimeSwitch | class | MonoBehaviour | AudioSourceLifetimeSwitch.cs:4 | 64 |  |
| AudioTrigger | class |  | AudioTrigger.cs:4 | 59 | методы: Add, Update, SetVolume, Pause, UnPause |
| BackgroundMusicMono | class | SingletonMonoBehaviour<BackgroundMusicMono> | BackgroundMusicMono.cs:5 | 134 |  |
| BackgroundMusicMono.MusicTrack | enum |  | BackgroundMusicMono.cs:7 | 7 | enum (3): None, BackgroundMusic, CreditsSong |
| BackgroundMusicMono.MusicTrackState | class |  | BackgroundMusicMono.cs:15 | 12 |  |
| Bloodmoon | class | LayeredSection<BloodmoonLayerMixer> | DynamicMusic/Bloodmoon.cs:8 | 23 |  |
| BloodmoonClipSet | class | LayeredContent | DynamicMusic/BloodmoonClipSet.cs:7 | 20 | методы: GetSample, ParseFromXml |
| BloodmoonConfiguration | class | AbstractConfiguration, IConfiguration<LayerState> | DynamicMusic/BloodmoonConfiguration.cs:8 | 51 | методы: CountFor, ParseFromXml |
| BloodmoonLayerMixer | class | LayerMixer<BloodmoonConfiguration> | DynamicMusic/BloodmoonLayerMixer.cs:11 | 66 | методы: Load |
| Client | class | IDisposable | Audio/Client.cs:6 | 37 | методы: Dispose, Play, Play, Stop, Stop |
| ClipAdapter | class | IClipAdapter | DynamicMusic/ClipAdapter.cs:10 | 79 | методы: GetSample, Load, LoadImmediate, Unload, ParseXml |
| ClipPairAdapter | class | IClipAdapter | DynamicMusic/ClipPairAdapter.cs:8 | 57 | методы: GetSample, Load, LoadImmediate, Unload, ParseXml |
| ClipSet | class | LayeredContent | DynamicMusic/ClipSet.cs:7 | 24 | методы: GetSample, ParseFromXml |
| ClipSourceMap | class |  | Audio/ClipSourceMap.cs:3 | 18 |  |
| ClipUtils | class |  | MusicUtils/ClipUtils.cs:7 | 41 | методы: LoadClipImmediate, LoadClipFrom, StripClip |
| Combat | class | LayeredSection<CombatLayerMixer> | DynamicMusic/Combat.cs:8 | 13 |  |
| CombatLayerMixer | class | FixedLayerMixer | DynamicMusic/CombatLayerMixer.cs:7 | 18 | методы: Load |
| Conductor | class | IUpdatable, ICleanable | DynamicMusic/Conductor.cs:10 | 316 | методы: Init, PreloadRoutine, Update, OnPauseGame, OnUnPauseGame |
| ConfigSet | class | EnumDictionary<ThreatLevelLegacyType, ThreatLevelConfig> | DynamicMusic.Legacy.ObjectModel/ConfigSet.cs:6 | 12 | методы: Cleanup |
| Configuration | class | AbstractConfiguration, IFiniteConfiguration | DynamicMusic/Configuration.cs:8 | 47 | методы: CountFor, ParseFromXml |
| Content | class |  | DynamicMusic/Content.cs:10 | 58 | методы: Load, Unload, CreateWrapper, ParseFromXml |
| ContentLoader | class |  | DynamicMusic/ContentLoader.cs:7 | 51 | методы: Start, Cleanup |
| ContentPlayer | class | IPlayable | DynamicMusic/ContentPlayer.cs:3 | 70 | методы: Init, Play, Pause, UnPause, Stop |
| ContentQueue | class |  | DynamicMusic/ContentQueue.cs:8 | 47 | методы: Next, Clear |
| Curve | class |  | MusicUtils/Curve.cs:3 | 24 | методы: GetMixerValue |
| DayTimeTracker | class | AbstractDayTimeTracker, INotifiableFilter<MusicActionType, S | DynamicMusic/DayTimeTracker.cs:7 | 123 | методы: ToString, Filter, Notify |
| DMSConstants | class |  | MusicUtils/DMSConstants.cs:6 | 78 |  |
| DynamicMusicManager | class | IGamePrefsChangedListener | DynamicMusicManager.cs:5 | 321 | методы: Init, Tick, CleanUpDynamicMembers, Cleanup, Event |
| DynamicMusicSystemPassArbiter | struct | IPassArbiter, IGamePrefsChangedListener | DynamicMusic/DynamicMusicSystemPassArbiter.cs:5 | 70 | методы: OnGamePrefChanged, OnPause, OnUnPause |
| EnvironmentAudioManager | class | MonoBehaviour, IGamePrefsChangedListener | EnvironmentAudioManager.cs:6 | 529 | методы: DestroyInstance, CreateNewInstance, Pause, UnPause, TriggerThunder |
| ExponentialCurve | class | LinearCurve | MusicUtils/ExponentialCurve.cs:5 | 32 | методы: GetMixerValue |
| Factory | class |  | DynamicMusic.Factories/Factory.cs:6 | 55 | методы: CreateConductor, CreateSectionSelector, CreateThreatLevel, CreatePlayerTracker, CreateDayTimeTracker |
| FileCleanupUtils | class |  | MusicUtils/FileCleanupUtils.cs:5 | 17 | методы: CleanUpAllWaveFiles, CleanUpWaveFile |
| FixedConfiguration | class | AbstractConfiguration, IConfiguration<FixedConfigurationLaye | DynamicMusic/FixedConfiguration.cs:8 | 51 | методы: CountFor, ParseFromXml |
| FixedConfigurationLayerData | class | ICountable | DynamicMusic/FixedConfigurationLayerData.cs:7 | 17 | методы: Add |
| FixedLayerMixer | class | LayerMixer<FixedConfiguration> | DynamicMusic/FixedLayerMixer.cs:10 | 109 | методы: Load |
| FrequencyLimiter | class | AbstractFilter, IMultiNotifiableFilter | DynamicMusic/FrequencyLimiter.cs:8 | 93 | методы: Filter, Notify, Notify, OnGamePrefChanged |
| FrequencyManager | class |  | DynamicMusic.Legacy/FrequencyManager.cs:5 | 221 | методы: Init, Tick, OnPlayerFirstSpawned, StartCoolDown, OnPause |
| Handle | class |  | Audio/Handle.cs:5 | 85 | методы: SetPitch, SetVolume, Stop, ClipLength, IsPlaying |
| ICleanable | interface |  | DynamicMusic/ICleanable.cs:3 | 4 | интерфейс: CleanUp |
| IClipAdapter | interface |  | DynamicMusic/IClipAdapter.cs:7 | 16 | интерфейс: GetSample, Load, LoadImmediate, Unload |
| IConfigurable | interface |  | DynamicMusic/IConfigurable.cs:6 | 4 | интерфейс: SetConfiguration |
| IConfiguration | interface |  | DynamicMusic/IConfiguration.cs:7 | 8 | интерфейс: CountFor, ParseFromXml |
| IConfiguration | interface | IConfiguration | DynamicMusic/IConfiguration.cs:15 | 4 | интерфейс |
| ICountable | interface |  | DynamicMusic/ICountable.cs:3 | 4 | интерфейс |
| IFadeable | interface |  | DynamicMusic/IFadeable.cs:3 | 6 | интерфейс: FadeIn, FadeOut |
| IFilter | interface |  | DynamicMusic/IFilter.cs:5 | 4 | интерфейс: Filter |
| IFiniteConfiguration | interface | IConfiguration<IList<PlacementType>>, IConfiguration | DynamicMusic/IFiniteConfiguration.cs:6 | 3 | интерфейс |
| IGuarantor | interface |  | DynamicMusic/IGuarantor.cs:3 | 4 | интерфейс |
| ILayerable | interface |  | DynamicMusic/ILayerable.cs:5 | 4 | интерфейс: SetLayer |
| ILayerMixer | interface |  | DynamicMusic/ILayerMixer.cs:6 | 10 | интерфейс: Load, Unload |
| IMultiNotifiableFilter | interface | INotifiable, INotifiableFilter<MusicActionType, SectionType> | DynamicMusic/IMultiNotifiableFilter.cs:5 | 3 | интерфейс |
| INotifiable | interface |  | DynamicMusic/INotifiable.cs:3 | 4 | интерфейс: Notify |
| INotifiable | interface |  | DynamicMusic/INotifiable.cs:7 | 4 | интерфейс: Notify |
| INotifiableFilter | interface | INotifiable, IFilter<T> | DynamicMusic/INotifiableFilter.cs:3 | 3 | интерфейс |
| INotifiableFilter | interface | INotifiable<T1>, IFilter<T2> | DynamicMusic/INotifiableFilter.cs:6 | 3 | интерфейс |
| INotifiableSelector | interface | INotifiable<T1>, ISelector<T2> | DynamicMusic/INotifiableSelector.cs:3 | 4 | интерфейс |
| InstrumentID | class | Dictionary<PlacementType, string> | DynamicMusic.Legacy.ObjectModel/InstrumentID.cs:7 | 158 | методы: Load, Unload |
| InstrumentID.LoadFinishedAction | delegate |  | DynamicMusic.Legacy.ObjectModel/InstrumentID.cs:9 | 1 | delegate: public delegate void LoadFinishedAction() |
| IntensityType | enum |  | MusicUtils.Enums/IntensityType.cs:3 | 5 | enum (2): lo, hi |
| IPassArbiter | interface |  | DynamicMusic/IPassArbiter.cs:3 | 4 | интерфейс |
| IPauseable | interface |  | DynamicMusic/IPauseable.cs:3 | 6 | интерфейс: OnPause, OnUnPause |
| IPlayable | interface |  | DynamicMusic/IPlayable.cs:3 | 22 | интерфейс: Init, Play, Pause, UnPause |
| IPlayArbiter | interface |  | DynamicMusic/IPlayArbiter.cs:3 | 4 | интерфейс |
| IResettable | interface |  | DynamicMusic/IResettable.cs:3 | 4 | интерфейс: Reset |
| ISection | interface | IPlayable, IFadeable | DynamicMusic/ISection.cs:5 | 6 | интерфейс |
| ISectionLayer | interface | IPlayable, ILayerable | DynamicMusic/ISectionLayer.cs:5 | 4 | интерфейс: SetParentSection |
| ISectionSelector | interface | INotifiable<MusicActionType>, ISelector<SectionType> | DynamicMusic/ISectionSelector.cs:5 | 3 | интерфейс |
| ISelector | interface |  | DynamicMusic/ISelector.cs:3 | 4 | интерфейс: Select |
| ITester | interface |  | DynamicMusic.Tests/ITester.cs:3 | 4 | интерфейс: RunTest |
| IThreatLevel | interface |  | DynamicMusic/IThreatLevel.cs:5 | 6 | интерфейс |
| IThreatLevelTracker | interface | ICleanable | DynamicMusic/IThreatLevelTracker.cs:3 | 6 | интерфейс: Update |
| IUpdatable | interface |  | DynamicMusic/IUpdatable.cs:3 | 4 | интерфейс: Update |
| Layer | class | Dictionary<int, InstrumentID> | DynamicMusic.Legacy.ObjectModel/Layer.cs:7 | 45 | методы: GetInstrumentID, PopulateQueue |
| LayerConfig | class | Dictionary<byte, PlacementType> | DynamicMusic.Legacy.ObjectModel/LayerConfig.cs:6 | 3 |  |
| LayeredContent | class | Content | DynamicMusic/LayeredContent.cs:12 | 138 | методы: GetSample, Load, LoadImmediate, Unload, ParseFromXml |
| LayeredSection | class | Section, ISection | DynamicMusic/LayeredSection.cs:9 | 108 | методы: Init, PreloadRoutine |
| LayerMixer | class | ILayerMixer | DynamicMusic/LayerMixer.cs:9 | 44 | методы: Load, Unload |
| LayerParams | class |  | DynamicMusic/LayerParams.cs:3 | 12 |  |
| LayerReserve | class |  | DynamicMusic.Legacy/LayerReserve.cs:6 | 48 | методы: Tick, AddLoad |
| LayerState | class | ICountable | DynamicMusic/LayerState.cs:6 | 11 |  |
| LayerStateType | enum |  | MusicUtils.Enums/LayerStateType.cs:3 | 6 | enum (3): disabled, lo, hi |
| LayerStreamer | class |  | DynamicMusic.Legacy/LayerStreamer.cs:7 | 161 | методы: Create, Cleanup, Play, Pause, UnPause |
| LayerType | enum | byte | MusicUtils.Enums/LayerType.cs:3 | 9 | enum (6): Primary, PrimaryPairable1, PrimarySupporting, Secondary, LongEffects, ShortEffects |
| LinearCurve | class | Curve | MusicUtils/LinearCurve.cs:3 | 18 | методы: GetMixerValue |
| LogarithmicCurve | class | LinearCurve | MusicUtils/LogarithmicCurve.cs:5 | 32 | методы: GetMixerValue |
| LoopingPair | struct |  | Audio/LoopingPair.cs:3 | 6 |  |
| Manager | class | IDisposable | Audio/Manager.cs:8 | 2505 | методы: Init, OriginChanged, AddSoundToIgnoreDistanceCheckList, IgnoresDistanceCheck, Reset |
| Manager.AudioSourceData | struct |  | Audio/Manager.cs:54 | 4 |  |
| Manager.Channels | struct |  | Audio/Manager.cs:36 | 9 |  |
| Manager.DopplerItem | struct |  | Audio/Manager.cs:46 | 7 |  |
| Manager.NearAndFarGO | struct |  | Audio/Manager.cs:28 | 7 |  |
| Manager.SequenceGOs | struct |  | Audio/Manager.cs:10 | 17 |  |
| Manager.SequenceStopper | class |  | Audio/Manager.cs:59 | 12 |  |
| MixerController | class | IGamePrefsChangedListener | DynamicMusic/MixerController.cs:6 | 72 | методы: Init, Update, OnGamePrefChanged, SetDynamicMusicVolume, OnSnapshotTransition |
| MumblePositionalAudio | class | SingletonMonoBehaviour<MumblePositionalAudio> | MumblePositionalAudio.cs:5 | 172 | методы: Init, Destroy, ReinitShm, SetPlayer, printUiVersion |
| MusicActionType | enum | byte | MusicUtils.Enums/MusicActionType.cs:3 | 9 | enum (6): Play, Pause, UnPause, Stop, FadeIn, FadeOut |
| MusicGroup | class | EnumDictionary<ThreatLevelLegacyType, ThreatLevel> | DynamicMusic.Legacy.ObjectModel/MusicGroup.cs:6 | 30 | методы: InitStatic, Cleanup |
| MusicTimeTracker | class | AbstractMusicTimeTracker, IMultiNotifiableFilter | DynamicMusic/MusicTimeTracker.cs:8 | 109 | методы: OnGamePrefChanged, Cleanup, Filter, Notify, Notify |
| NetPackageAudio | class | NetPackageEntityTargeted | Audio/NetPackageAudio.cs:6 | 165 | сетевой пакет Audio |
| NoiseData | class |  | Audio/NoiseData.cs:3 | 21 |  |
| Pair | struct |  | MusicUtils/Pair.cs:5 | 6 |  |
| PlacementType | enum | byte | MusicUtils.Enums/PlacementType.cs:3 | 7 | enum (4): None, Begin, Loop, End |
| PlayAndCleanup | class |  | Audio/PlayAndCleanup.cs:6 | 108 |  |
| PlayerTracker | class | AbstractFilter, IFilter<SectionType> | DynamicMusic/PlayerTracker.cs:7 | 155 | методы: Filter, ToString |
| Section | class | ContentPlayer, ISection | DynamicMusic/Section.cs:9 | 225 | методы: Init, Play, Pause, UnPause, Stop |
| SectionSelector | class | ISectionSelector, INotifiable<MusicActionType> | DynamicMusic/SectionSelector.cs:9 | 51 | методы: Select, Notify |
| SectionTest | class |  | DynamicMusic/SectionTest.cs:5 | 6 | методы: Run |
| SectionType | enum | byte | MusicUtils.Enums/SectionType.cs:3 | 15 | enum (12): None, HomeDay, HomeNight, Exploration, Suspense, Combat… |
| Server | class | IDisposable | Audio/Server.cs:7 | 98 | методы: Play, Play, Stop, Stop, AttachLocalPlayer |
| SignalProcessing | class |  | MusicUtils/SignalProcessing.cs:5 | 90 |  |
| SingleClip | class | Content | DynamicMusic/SingleClip.cs:9 | 38 | методы: Unload, Load, ParseFromXml |
| SingleClipPlayer | class | Section, ISection | DynamicMusic/SingleClipPlayer.cs:7 | 49 | методы: Init |
| Song | class | SingleClipPlayer, ISection | DynamicMusic/Song.cs:8 | 17 |  |
| SourceGameObjectPair | struct |  | Audio/SourceGameObjectPair.cs:5 | 6 |  |
| StepSound | class |  | StepSound.cs:1 | 16 | методы: FromString |
| StrAudioClip | class |  | Audio/StrAudioClip.cs:3 | 214 |  |
| StreamerMaster | class |  | DynamicMusic.Legacy/StreamerMaster.cs:6 | 139 | методы: Create, Init, Tick, Play, Pause |
| SubtitleData | class |  | Audio/SubtitleData.cs:3 | 10 |  |
| SubtitleSpeakerColor | class |  | Audio/SubtitleSpeakerColor.cs:3 | 6 |  |
| Theme | class | SingleClipPlayer, ISection | DynamicMusic/Theme.cs:8 | 22 |  |
| ThreatLevel | struct | IThreatLevel | DynamicMusic/ThreatLevel.cs:6 | 49 |  |
| ThreatLevel | class | EnumDictionary<LayerType, Layer> | DynamicMusic.Legacy.ObjectModel/ThreatLevel.cs:5 | 15 |  |
| ThreatLevelConfig | class | Dictionary<LayerType, LayerConfig> | DynamicMusic.Legacy.ObjectModel/ThreatLevelConfig.cs:6 | 3 |  |
| ThreatLevelConstants | class |  | MusicUtils/ThreatLevelConstants.cs:3 | 12 |  |
| ThreatLevelLegacyType | enum | byte | MusicUtils.Enums/ThreatLevelLegacyType.cs:3 | 8 | enum (5): None, Exploration, Suspense, CombatReady, Combat |
| ThreatLevelStreamer | class |  | DynamicMusic.Legacy/ThreatLevelStreamer.cs:8 | 154 | методы: Create, Create, Cleanup, Play, Pause |
| ThreatLevelTracker | class |  | DynamicMusic.Legacy/ThreatLevelTracker.cs:7 | 223 | методы: Init, Tick, Event |
| ThreatLevelType | enum | byte | MusicUtils.Enums/ThreatLevelType.cs:3 | 6 | enum (3): Safe, Spooked, Panicked |
| ThreatLevelUtility | class |  | DynamicMusic/ThreatLevelUtility.cs:8 | 144 | методы: GetThreatLevelOn |
| TrackerTests | class |  | DynamicMusic/TrackerTests.cs:9 | 126 | методы: Run |
| TransitionManager | class | IGamePrefsChangedListener | DynamicMusic.Legacy/TransitionManager.cs:7 | 107 | методы: Init, Tick, SetDynamicMusicVolume, ApplyPauseFilter, RemovePauseFilter |
| VoiceHelpers | class |  | VoiceHelpers.cs:5 | 204 | методы: PushToTalkPressed, PushToTalkWasPressed, LocalPlayerTalking, GetPlayerVoiceState, GetPlayerDiscordVoiceState |
| XmlData | class |  | Audio/XmlData.cs:6 | 178 | методы: CanAddANewVoice, GetClipList, GetRandomClip, AddAltClipSourceMap |
| XmlData.Channel | enum |  | Audio/XmlData.cs:8 | 5 | enum (2): Mouth, Environment |
