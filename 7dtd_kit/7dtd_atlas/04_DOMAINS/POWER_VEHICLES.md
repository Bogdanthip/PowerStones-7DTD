# Домен POWER_VEHICLES: Электросеть, транспорт, дроны

Типов (с вложенными): 73; верхнего уровня: 47; файлов: 47; строк кода ≈ 10325.

Колонки: тип · вид · база · `файл:строка` (относительно `src/`) · LOC · роль. «роль» — курируемое описание (если есть), иначе автогенерация по имени/базе/публичным методам.

## Ключевые классы домена

- **Vehicle** (`Vehicle.cs:6`, 844 LOC) — Параметры/состояние транспорта (vehicles.xml, VP*-части)
- **DroneWeapons** (`DroneWeapons.cs:7`, 840 LOC) — Оружие дрона
- **WireNode** (`WireNode.cs:5`, 767 LOC) — Узел провода электросети
- **PowerManager** (`PowerManager.cs:6`, 355 LOC) — Менеджер электросети (PowerItem, провода, источники/потребители)
- **VehiclePart** (`VehiclePart.cs:5`, 244 LOC) — База частей транспорта

## Все типы

| Тип | Вид | База | Файл:строка | LOC | Роль |
|---|---|---|---|---|---|
| DroneBeamParticle | class | MonoBehaviour | DroneBeamParticle.cs:4 | 55 | методы: SetDisplayTime |
| DroneLightManager | class | MonoBehaviour | DroneLightManager.cs:4 | 89 | методы: InitMaterials, DisableMaterials |
| DroneLightManager.LightEffect | class |  | DroneLightManager.cs:6 | 9 |  |
| DroneManager | class |  | DroneManager.cs:9 | 725 | методы: Init, AddTrackedDrone, RemoveTrackedDrone, TriggerSave, Update |
| DroneRunningLight | class | MonoBehaviour | DroneRunningLight.cs:6 | 159 |  |
| DroneRunningLightMan | class |  | DroneRunningLightMan.cs:4 | 23 | методы: AddLight, QueueLight |
| DroneWeapons | class |  | DroneWeapons.cs:7 | 840 | Оружие дрона |
| DroneWeapons.HealBeamWeapon | class | Weapon, (_entity) | DroneWeapons.cs:249 | 291 | методы: Init, SetModProps, Equip, Fire, canFire |
| DroneWeapons.HealBeamWeapon.HealItemType | enum |  | DroneWeapons.cs:252 | 9 | enum (5): None, AloeCream, Bandage, MedicalBandage, FirstAidKit |
| DroneWeapons.MachineGunWeapon | class | Weapon, (_entity) | DroneWeapons.cs:583 | 183 | методы: Init, Update, Fire |
| DroneWeapons.NetPackageDroneParticleEffect | class | NetPackage | DroneWeapons.cs:767 | 75 | сетевой пакет DroneParticleEffect |
| DroneWeapons.NetPackageDroneParticleEffect.cActionType | enum |  | DroneWeapons.cs:770 | 5 | enum (2): Attack, Heal |
| DroneWeapons.StunBeamWeapon | class | Weapon | DroneWeapons.cs:541 | 41 | методы: Init, Fire |
| DroneWeapons.Weapon | class |  | DroneWeapons.cs:10 | 238 | методы: Init, Update, SetModProps, canFire, Fire |
| ElectricWireController | class | MonoBehaviour | ElectricWireController.cs:5 | 343 | методы: Init, DamageSelf |
| IPowered | interface |  | IPowered.cs:4 | 32 | интерфейс: GetParent, GetPowerItem, DrawWires, RemoveWires |
| IPowerSystemCamera | interface |  | IPowerSystemCamera.cs:3 | 34 | интерфейс: SetPitch, SetYaw, GetPitch, GetYaw |
| IWireNode | interface |  | IWireNode.cs:3 | 40 | интерфейс: GetStartPosition, GetStartPositionOffset, SetStartPosition, SetStartPositionOffset |
| PowerBatteryBank | class | PowerSource | PowerBatteryBank.cs:3 | 273 | методы: CanParent, Update, HandleSendPower, HandlePowerReceived, PowerChildren |
| PowerConsumer | class | PowerItem | PowerConsumer.cs:3 | 57 | методы: HandlePowerUpdate, SetValuesFromBlock |
| PowerConsumerSingle | class | PowerItem | PowerConsumerSingle.cs:1 | 34 | методы: HandlePowerUpdate, SetValuesFromBlock |
| PowerConsumerToggle | class | PowerConsumer | PowerConsumerToggle.cs:3 | 81 | методы: HandlePowerUpdate, HandlePowerReceived, read, write |
| PowerElectricWireRelay | class | PowerConsumer | PowerElectricWireRelay.cs:1 | 4 |  |
| PowerGenerator | class | PowerSource | PowerGenerator.cs:1 | 68 | методы: read, write, SetValuesFromBlock |
| PowerItem | class |  | PowerItem.cs:4 | 257 | методы: CanParent, AddTileEntity, RemoveTileEntity, GetRoot, read |
| PowerItem.PowerItemTypes | enum |  | PowerItem.cs:6 | 15 | enum (12): None, Consumer, ConsumerToggle, Trigger, Timer, Generator… |
| PowerManager | class |  | PowerManager.cs:6 | 355 | Менеджер электросети (PowerItem, провода, источники/потребители) |
| PowerPressurePlate | class | PowerTrigger | PowerPressurePlate.cs:3 | 52 |  |
| PowerRangedTrap | class | PowerConsumer | PowerRangedTrap.cs:3 | 111 | методы: TryStackItem, AddItem, SetSlots, read, write |
| PowerRangedTrap.TargetTypes | enum |  | PowerRangedTrap.cs:5 | 9 | enum (5): None, Self, Allies, Strangers, Zombies |
| PowerSolarPanel | class | PowerSource | PowerSolarPanel.cs:3 | 149 | методы: HandleSendPower, read, write |
| PowerSource | class | PowerItem | PowerSource.cs:4 | 225 | методы: Refresh, CanParent, read, write, Update |
| PowerTimerRelay | class | PowerTrigger | PowerTimerRelay.cs:4 | 175 | методы: PowerChildren, CachedUpdateCall, HandlePowerReceived, HandlePowerUpdate, read |
| PowerTrigger | class | PowerConsumer | PowerTrigger.cs:5 | 504 | методы: PowerChildren, HandlePowerReceived, HandlePowerUpdate, SetTriggeredByParent, CachedUpdateCall |
| PowerTrigger.TargetTypes | enum |  | PowerTrigger.cs:50 | 9 | enum (5): None, Self, Allies, Strangers, Zombies |
| PowerTrigger.TriggerPowerDelayTypes | enum |  | PowerTrigger.cs:16 | 9 | enum (6): Instant, OneSecond, TwoSecond, ThreeSecond, FourSecond, FiveSecond |
| PowerTrigger.TriggerPowerDurationTypes | enum |  | PowerTrigger.cs:26 | 23 | enum (20): Always, Triggered, OneSecond, TwoSecond, ThreeSecond, FourSecond… |
| PowerTrigger.TriggerTypes | enum |  | PowerTrigger.cs:7 | 8 | enum (5): Switch, PressurePlate, TimerRelay, Motion, TripWire |
| PowerTripWireRelay | class | PowerTrigger | PowerTripWireRelay.cs:1 | 4 |  |
| TriggerEffectDualsense | class |  | TriggerEffects/TriggerEffectDualsense.cs:3 | 72 | методы: SetLightbar |
| TriggerEffectDualsenseParsers | class |  | TriggerEffectDualsenseParsers.cs:4 | 228 | методы: ParseWeaponEffects, ParseStrength, ParseStartEndPosition, ParseStartEndStrengths, ParsePosition |
| TriggerEffectDualsensePC | class |  | TriggerEffects/TriggerEffectDualsensePC.cs:6 | 305 |  |
| TriggerEffectDualsensePC.APIState | enum |  | TriggerEffects/TriggerEffectDualsensePC.cs:8 | 6 | enum (3): UnInit, OK, Error |
| TriggerEffectManager | class | IDisposable | TriggerEffectManager.cs:10 | 734 | методы: Init, EnableVibration, SetEnabled, Update, SetGamepadTriggerEffectOff |
| TriggerEffectManager.ControllerTriggerEffect | struct |  | TriggerEffectManager.cs:73 | 6 |  |
| TriggerEffectManager.EffectDualsense | enum |  | TriggerEffectManager.cs:19 | 12 | enum (9): Off, WeaponSingle, WeaponMultipoint, FeedbackSingle, VibrationSingle, FeedbackSlope… |
| TriggerEffectManager.EffectXbox | enum |  | TriggerEffectManager.cs:49 | 8 | enum (5): Off, FeedbackSingle, VibrationSingle, FeedbackSlope, VibrationSlope |
| TriggerEffectManager.GamepadTrigger | enum |  | TriggerEffectManager.cs:13 | 5 | enum (2): LeftTrigger, RightTrigger |
| TriggerEffectManager.TriggerEffectDS | struct |  | TriggerEffectManager.cs:32 | 16 |  |
| TriggerEffectManager.TriggerEffectXB | struct |  | TriggerEffectManager.cs:58 | 14 |  |
| TriggerEffectXboxParsers | class |  | TriggerEffectXboxParsers.cs:4 | 127 | методы: ParseStrength, ParseStartEndPosition, ParseStartEndStrength, ParseAmplitude |
| TriggerManager | class |  | TriggerManager.cs:6 | 285 | методы: AddPrefabData, RefreshTriggers, Trigger, TriggerBlocks, TriggerBlocks |
| TriggerVolume | class |  | TriggerVolume.cs:6 | 155 | методы: Create, AddToPrefabInstance, Reset, HasAnyTriggers, CheckTouching |
| Vehicle | class |  | Vehicle.cs:6 | 844 | Параметры/состояние транспорта (vehicles.xml, VP*-части) |
| Vehicle.Event | enum |  | Vehicle.cs:8 | 9 | enum (6): Start, Started, Stop, Stopped, SimulationUpdate, HealthChanged |
| VehicleManager | class |  | VehicleManager.cs:9 | 411 | методы: Init, AddTrackedVehicle, RemoveTrackedVehicle, Update, PhysicsWakeNear |
| VehiclePart | class |  | VehiclePart.cs:5 | 244 | База частей транспорта |
| VehiclePart.Event | enum |  | VehiclePart.cs:8 | 7 | enum (4): Broken, LightsOn, FuelEmpty, FuelRemove |
| VPChassis | class | VehiclePart | VPChassis.cs:3 | 4 |  |
| VPEngine | class | VehiclePart | VPEngine.cs:6 | 550 | методы: SetProperties, InitPrefabConnections, Update, HandleEvent, HandleEvent |
| VPEngine.Gear | class |  | VPEngine.cs:9 | 25 |  |
| VPEngine.SoundRange | class |  | VPEngine.cs:35 | 21 |  |
| VPFuelTank | class | VehiclePart | VPFuelTank.cs:3 | 94 | методы: SetProperties, HandleEvent, IsBroken, GetFuelLevel, GetMaxFuelLevel |
| VPHeadlight | class | VehiclePart | VPHeadlight.cs:5 | 262 | методы: InitPrefabConnections, SetProperties, SetMods, HandleEvent, Update |
| VPPedals | class | VehiclePart | VPPedals.cs:4 | 186 | методы: InitPrefabConnections, SetProperties, Update, HandleEvent |
| VPSeat | class | VehiclePart | VPSeat.cs:4 | 11 | методы: InitPrefabConnections |
| VPSteering | class | VehiclePart | VPSteering.cs:4 | 41 | методы: InitPrefabConnections, Update |
| VPStorage | class | VehiclePart | VPStorage.cs:3 | 4 |  |
| VPWheel | class | VehiclePart | VPWheel.cs:3 | 7 | методы: InitPrefabConnections |
| WireFrameSphere | class | MonoBehaviour | WireFrameSphere.cs:5 | 87 | методы: KillWF |
| WireManager | class |  | WireManager.cs:4 | 218 | методы: Init, ReturnToPool, GetWireNodeFromPool, AddActiveWire, RemoveActiveWire |
| WireNode | class | MonoBehaviour, IWireNode | WireNode.cs:5 | 767 | Узел провода электросети |
| WireNode.ShockSpot | struct |  | WireNode.cs:7 | 11 |  |
