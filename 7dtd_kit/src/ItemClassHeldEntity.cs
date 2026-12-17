using System.Collections;
using System.Collections.Generic;
using Audio;
using UnityEngine;

public class ItemClassHeldEntity : ItemClass
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cMaxFreakLevel = 10;

	[PublicizedFrom(EAccessModifier.Protected)]
	public float RunModifier = 3f;

	[PublicizedFrom(EAccessModifier.Protected)]
	public float SneakModifier = -0.1f;

	[PublicizedFrom(EAccessModifier.Protected)]
	public float DecayModifier = 1f;

	[PublicizedFrom(EAccessModifier.Protected)]
	public float FreakoutTime = 5000f;

	[PublicizedFrom(EAccessModifier.Protected)]
	public int StressMaxLevel = 10;

	[PublicizedFrom(EAccessModifier.Protected)]
	public string PickupPlayerBuff;

	[PublicizedFrom(EAccessModifier.Protected)]
	public string PickedUpEntityName;

	[PublicizedFrom(EAccessModifier.Protected)]
	public string PickedUpAltEntityName;

	[PublicizedFrom(EAccessModifier.Protected)]
	public string PickupSound = "chickenpickupdrop";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string DropSound = "chickenpickupdrop";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string DropSoundMaxStress = "chickenpickupdrop";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string StressSound = "";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string MaxStressSound = "";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string PickupStressTimer = "stressTimer";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string DropEntityBuff;

	[PublicizedFrom(EAccessModifier.Protected)]
	public string FullStressEvent = "";

	[PublicizedFrom(EAccessModifier.Protected)]
	public float FullStressDropStress = 40000f;

	public static string CVarEntityStress = "%stressAmount";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropFreakoutTime = "FreakoutTime";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropStressMaxLevel = "StressMaxLevel";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropSneakModifier = "SneakModifier";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropRunModifier = "RunModifier";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropDecayModifier = "DecayModifier";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropPickedUpEntityName = "PickedUpEntityName";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropPickedUpAltEntityName = "PickedUpAltEntityName";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropPickupStressCvar = "PickupStressCVar";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropPickupSound = "PickupSound";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropDropSound = "DropSound";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropDropSoundMaxStress = "DropSoundMaxStress";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropStressSound = "StressSound";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropMaxStressSound = "MaxStressSound";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropPickupPlayerBuff = "PickupPlayerBuff";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropDropEntityBuff = "DropEntityBuff";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropFullStressEvent = "FullStressEvent";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropFullStressDropStress = "FullStressDropStress";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropEntityStressCVar = "EntityStressCVar";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string CVarLastHeldEntitySlot = "_lastHeldEntitySlot";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string CVarIsFullStress = ".isFullStress";

	[PublicizedFrom(EAccessModifier.Protected)]
	public string CVarUseAltVersion = ".UseAltEntity";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string CVarLastDroppedEntityId = "_lastDroppedEntityId";

	[PublicizedFrom(EAccessModifier.Private)]
	public Color darkerRed = new Color32(100, 0, 0, byte.MaxValue);

	public override void Init()
	{
		base.Init();
		Properties.ParseFloat(PropFreakoutTime, ref FreakoutTime);
		Properties.ParseInt(PropStressMaxLevel, ref StressMaxLevel);
		Properties.ParseFloat(PropSneakModifier, ref SneakModifier);
		Properties.ParseFloat(PropRunModifier, ref RunModifier);
		Properties.ParseFloat(PropDecayModifier, ref DecayModifier);
		Properties.ParseFloat(PropFullStressDropStress, ref FullStressDropStress);
		Properties.ParseString(PropPickupPlayerBuff, ref PickupPlayerBuff);
		Properties.ParseString(PropPickedUpEntityName, ref PickedUpEntityName);
		Properties.ParseString(PropPickedUpAltEntityName, ref PickedUpAltEntityName);
		Properties.ParseString(PropPickupSound, ref PickupSound);
		Properties.ParseString(PropDropSound, ref DropSound);
		Properties.ParseString(PropDropSoundMaxStress, ref DropSoundMaxStress);
		Properties.ParseString(PropStressSound, ref StressSound);
		Properties.ParseString(PropMaxStressSound, ref MaxStressSound);
		Properties.ParseString(PropDropEntityBuff, ref DropEntityBuff);
		Properties.ParseString(PropFullStressEvent, ref FullStressEvent);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isMaxStress()
	{
		return GameManager.Instance.World.GetPrimaryPlayer().GetCVar(CVarEntityStress) >= 100f;
	}

	public void PlayStressSound()
	{
		if (isMaxStress())
		{
			Manager.PlayInsidePlayerHead(MaxStressSound);
		}
		else
		{
			Manager.PlayInsidePlayerHead(StressSound);
		}
	}

	public override void OnPlacedAsCatalyst(ItemInventoryData _data)
	{
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		primaryPlayer.SetCVar(CVarLastHeldEntitySlot, -1f);
		removeBuff(primaryPlayer);
		primaryPlayer.MountEvent.RemoveListener(handleMountEvent);
	}

	public override bool CanMoveToSlot(XUiC_ItemStack.StackLocationTypes locationType, int slot)
	{
		bool flag = true;
		if (locationType == XUiC_ItemStack.StackLocationTypes.ToolBelt)
		{
			EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
			if (primaryPlayer != null)
			{
				flag = flag && primaryPlayer.inventory.holdingItemIdx == slot;
			}
		}
		return flag;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public EntityPlayerLocal getLocalPlayer(ItemInventoryData _data)
	{
		EntityPlayerLocal entityPlayerLocal = GameManager.Instance.World.GetPrimaryPlayer();
		if (entityPlayerLocal != null && entityPlayerLocal != _data.holdingEntity)
		{
			entityPlayerLocal = null;
		}
		return entityPlayerLocal;
	}

	public override void OnHoldingUpdate(ItemInventoryData _data)
	{
		base.OnHoldingUpdate(_data);
		EntityPlayerLocal localPlayer = getLocalPlayer(_data);
		if (localPlayer != null)
		{
			updateTimer(localPlayer, 50f, ignoreMove: false);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool HandleFullStress(EntityPlayerLocal epl)
	{
		if (FullStressEvent != "")
		{
			GameEventManager.Current.HandleAction(FullStressEvent, null, epl, twitchActivated: false);
		}
		return false;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public void updateTimer(EntityPlayerLocal epl, float deltaTime, bool ignoreMove)
	{
		float cVar = epl.GetCVar(PickupStressTimer);
		int num = (int)(cVar / FreakoutTime);
		bool num2 = epl.moveDirection.magnitude > 0.001f || (!epl.onGround && !epl.IsOnLadder());
		float num3 = 10f * FreakoutTime;
		if (num2 && !ignoreMove)
		{
			if (epl.MovementRunning)
			{
				deltaTime *= RunModifier;
			}
			else if (epl.Crouching)
			{
				deltaTime *= SneakModifier;
			}
			cVar += deltaTime;
		}
		else
		{
			cVar = Utils.FastMin(cVar, num3 + 500f);
			cVar -= deltaTime * DecayModifier;
		}
		cVar = Mathf.Max(0f, cVar);
		float time = Time.time;
		int num4 = (int)(cVar / FreakoutTime);
		if (num < num4)
		{
			num4 = Mathf.Min(num4, 10);
			if (num4 == 10 && HandleFullStress(epl))
			{
				epl.SetCVar(PickupStressTimer, FullStressDropStress);
				Inventory inventory = epl.inventory;
				inventory.SetItem(inventory.holdingItemIdx, ItemStack.Empty);
				DropEntity(forceFullStress: true);
				removeBuff(epl);
			}
			cVar = Mathf.Max(0f, Mathf.Min(cVar, num3));
			epl.emodel.avatarController.StartAnimationUse();
			Transform rightHandTransform = epl.emodel.GetRightHandTransform();
			if (rightHandTransform != null)
			{
				ParticleSystem[] componentsInChildren = rightHandTransform.GetComponentsInChildren<ParticleSystem>();
				if (componentsInChildren != null)
				{
					ParticleSystem[] array = componentsInChildren;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Play();
					}
				}
			}
		}
		epl.SetCVar(PickupStressTimer, cVar);
		epl.SetCVar(CVarEntityStress, (int)((float)num4 * 100f / 10f));
		float num5 = cVar % FreakoutTime / FreakoutTime;
		float num6 = 1f - num5;
		Color color = Color.red * num5 + Color.green * num6;
		if (cVar >= num3)
		{
			float num7 = Mathf.PingPong(time, 0.5f);
			LocalPlayerUI.GetUIForPrimaryPlayer().xui.BuffPopoutList.SetBuffBarLengthAndColor(PickupPlayerBuff, 1f, Color.Lerp(Color.red, darkerRed, num7 * 2f));
		}
		else
		{
			LocalPlayerUI.GetUIForPrimaryPlayer().xui.BuffPopoutList.SetBuffBarLengthAndColor(PickupPlayerBuff, num5, color);
		}
		epl.emodel.avatarController.SetStress(cVar / num3);
		epl.emodel.avatarController.GetRightHandTransform();
	}

	public override void StartHolding(ItemInventoryData _data, Transform _modelTransform)
	{
		base.StartHolding(_data, _modelTransform);
		EntityPlayerLocal localPlayer = getLocalPlayer(_data);
		if (localPlayer != null)
		{
			Manager.PlayInsidePlayerHead(PickupSound);
			localPlayer.SetCVar(CVarLastHeldEntitySlot, _data.slotIdx);
			localPlayer.MountEvent.AddListener(handleMountEvent);
			if (!localPlayer.Buffs.HasCustomVar(CVarEntityStress))
			{
				localPlayer.SetCVar(CVarEntityStress, 0f);
			}
			if (!localPlayer.Buffs.HasCustomVar(CVarLastDroppedEntityId))
			{
				localPlayer.SetCVar(CVarLastDroppedEntityId, -1f);
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public void addBuff(EntityPlayerLocal epl)
	{
		if (!hasBuff(epl))
		{
			epl.Buffs.AddBuff(PickupPlayerBuff);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public void removeBuff(EntityPlayerLocal epl)
	{
		if (hasBuff(epl))
		{
			epl.Buffs.RemoveBuff(PickupPlayerBuff);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public bool hasBuff(EntityPlayerLocal epl)
	{
		return epl.Buffs.HasBuff(PickupPlayerBuff);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void handleMountEvent(bool mounted)
	{
		if (mounted)
		{
			Inventory inventory = GameManager.Instance.World.GetPrimaryPlayer().inventory;
			if (inventory.holdingItem == this)
			{
				DropEntity();
				inventory.SetItem(inventory.holdingItemIdx, ItemStack.Empty);
			}
		}
	}

	public void DropEntity(bool forceFullStress = false)
	{
		XUiC_DragAndDropWindow dragAndDropWindow = LocalPlayerUI.GetUIForPrimaryPlayer().xui.DragAndDropWindow;
		if (dragAndDropWindow.CurrentStack.itemValue.ItemClass != this)
		{
			dragAndDropWindow.SetCurrentStack(ItemStack.Empty);
		}
		if (forceFullStress || isMaxStress())
		{
			Manager.PlayInsidePlayerHead(DropSoundMaxStress);
		}
		else
		{
			Manager.PlayInsidePlayerHead(DropSound);
		}
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		primaryPlayer.SetCVar(CVarLastHeldEntitySlot, -1f);
		primaryPlayer.MountEvent.RemoveListener(handleMountEvent);
		bool flag = primaryPlayer.GetCVar(CVarUseAltVersion) == 1f;
		primaryPlayer.SetCVar(CVarUseAltVersion, 0f);
		int id = EntityClass.GetId(flag ? PickedUpAltEntityName : PickedUpEntityName);
		Vector3 transformPos = primaryPlayer.position + primaryPlayer.transform.forward * 0.5f;
		transformPos.y += 0.5f;
		cleanupWaypoints(primaryPlayer);
		EntityCreationData entityCreationData = EntityFactory.SetupEntityCreationData(id, -1, transformPos, primaryPlayer.rotation);
		entityCreationData.stressAmount = primaryPlayer.GetCVar(PickupStressTimer);
		primaryPlayer.SetCVar(CVarLastDroppedEntityId, entityCreationData.id);
		primaryPlayer.Buffs.RemoveBuff(PickupPlayerBuff);
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			entitySpawned(GameManager.Instance.SpawnEntityServer(entityCreationData));
		}
		else
		{
			primaryPlayer.RequestToSpawnEntityServer(entityCreationData, entitySpawned, blocksCollect: true);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void entitySpawned(Entity requestedEntity)
	{
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		if (!(primaryPlayer != null))
		{
			return;
		}
		EntityAlive entityAlive = requestedEntity as EntityAlive;
		if (entityAlive != null)
		{
			primaryPlayer.MinEventContext.Other = entityAlive;
			primaryPlayer.FireEvent(MinEventTypes.onSelfDroppedOther);
			if (entityAlive is EntityAnimal entityAnimal)
			{
				entityAnimal.SetDistressed(_isDistressed: true, 2f, 5f, primaryPlayer.entityId);
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public string getItemValueName(ItemValue itemValue)
	{
		string result = null;
		ItemClass itemClass = itemValue.ItemClass;
		if (itemClass != null)
		{
			result = itemClass.Name;
		}
		return result;
	}

	public override void StopHolding(ItemInventoryData _data, Transform _modelTransform)
	{
		base.StopHolding(_data, _modelTransform);
		EntityPlayerLocal localPlayer = getLocalPlayer(_data);
		if (!(localPlayer != null))
		{
			return;
		}
		int num = (int)localPlayer.GetCVar(CVarLastHeldEntitySlot);
		if (num < 0)
		{
			return;
		}
		XUiC_DragAndDropWindow dragAndDropWindow = LocalPlayerUI.GetUIForPrimaryPlayer().xui.DragAndDropWindow;
		if (localPlayer.inventory.holdingItemIdx == num)
		{
			if (string.Compare(getItemValueName(dragAndDropWindow.CurrentStack.itemValue), GetItemName()) == 0 && dragAndDropWindow.LastStack.itemValue.ItemClass != null)
			{
				dragAndDropWindow.SetCurrentStack(ItemStack.Empty);
				DropEntity();
				waitForBuff(localPlayer);
			}
		}
		else
		{
			DropEntity();
			localPlayer.inventory.SetItem(num, ItemStack.Empty);
			waitForBuff(localPlayer);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void cleanupWaypoints(EntityPlayerLocal epl)
	{
		List<Waypoint> list = new List<Waypoint>();
		foreach (Waypoint item in epl.Waypoints.Collection.list)
		{
			if (item.lastKnownPositionEntityType == eLastKnownPositionEntityType.Animal)
			{
				list.Add(item);
			}
		}
		foreach (Waypoint item2 in list)
		{
			epl.Waypoints.Collection.Remove(item2);
			NavObjectManager.Instance.UnRegisterNavObject(item2.navObject);
		}
		EntityAlive entityAlive = GameManager.Instance.World.GetEntity((int)epl.GetCVar(CVarLastDroppedEntityId)) as EntityAlive;
		if (entityAlive != null)
		{
			entityAlive.ClearDistressed();
		}
		epl.SetCVar(CVarLastDroppedEntityId, -1f);
	}

	public static void CheckSpawnValues(EntityPlayerLocal epl)
	{
		cleanupWaypoints(epl);
	}

	public static void CleanupOnPlayerRemove(EntityPlayerLocal epl)
	{
		cleanupWaypoints(epl);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public void waitForBuff(EntityPlayerLocal epl)
	{
		if (epl != null && hasBuff(epl))
		{
			GameManager.Instance.StartCoroutine(waitForBuffCoroutine());
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public IEnumerator waitForBuffCoroutine()
	{
		while (true)
		{
			EntityPlayerLocal entityPlayerLocal = GameManager.Instance?.World?.GetPrimaryPlayer();
			if (entityPlayerLocal != null)
			{
				if (entityPlayerLocal.GetCVar(CVarLastHeldEntitySlot) >= 0f)
				{
					break;
				}
				updateTimer(entityPlayerLocal, Time.deltaTime * 1000f, ignoreMove: true);
				if (entityPlayerLocal.GetCVar(PickupStressTimer) <= 0f)
				{
					removeBuff(entityPlayerLocal);
					break;
				}
			}
			yield return null;
		}
	}
}
