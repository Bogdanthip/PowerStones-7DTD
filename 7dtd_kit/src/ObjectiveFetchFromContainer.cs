using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveFetchFromContainer : ObjectiveBaseFetchContainer
{
	public enum FetchModeTypes
	{
		Standard,
		Hidden
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3 position;

	public string nearbyKeyword = "";

	public static string PropFetchMode = "fetch_mode";

	public FetchModeTypes FetchMode;

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i lootContainerPos;

	public override ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			if (CurrentValue != 3)
			{
				return ObjectiveValueTypes.Distance;
			}
			return ObjectiveValueTypes.Boolean;
		}
	}

	public override bool UpdateUI
	{
		get
		{
			if (ObjectiveState != ObjectiveStates.Failed)
			{
				return CurrentValue != 3;
			}
			return false;
		}
	}

	public override string StatusText
	{
		get
		{
			if (OwnerQuest.CurrentState == Quest.QuestState.InProgress)
			{
				if (FetchMode != FetchModeTypes.Standard && !(distance >= 10f))
				{
					return nearbyKeyword;
				}
				return ValueDisplayFormatters.Distance(distance);
			}
			if (OwnerQuest.CurrentState == Quest.QuestState.NotStarted)
			{
				return "";
			}
			if (ObjectiveState == ObjectiveStates.Failed)
			{
				return Localization.Get("failed");
			}
			return Localization.Get("completed");
		}
	}

	public override void SetupQuestTag()
	{
		OwnerQuest.AddQuestTag((FetchMode == FetchModeTypes.Standard) ? QuestEventManager.fetchTag : FastTags<TagGroup.Global>.Parse("hidden_cache"));
	}

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveFetchContainer_keyword");
		if (expectedItemClass == null)
		{
			SetupExpectedItem();
		}
		OwnerQuest.AddQuestTag((FetchMode == FetchModeTypes.Standard) ? QuestEventManager.fetchTag : FastTags<TagGroup.Global>.Parse("hidden_cache"));
	}

	public override void SetupDisplay()
	{
		Description = string.Format(keyword, expectedItemClass.GetLocalizedItemName());
		StatusText = "";
		nearbyKeyword = Localization.Get("ObjectiveNearby_keyword");
	}

	public override void HandleFailed()
	{
		base.HandleFailed();
		OwnerQuest.RemovePositionData((FetchMode == FetchModeTypes.Standard) ? Quest.PositionDataTypes.FetchContainer : Quest.PositionDataTypes.HiddenCache);
		OwnerQuest.RemoveMapObject();
	}

	public override void AddHooks()
	{
		CurrentValue = 0;
		QuestEventManager.Current.AddObjectiveToBeUpdated(this);
		LocalPlayerUI.GetUIForPlayer(OwnerQuest.OwnerJournal.OwnerPlayer);
		XUiM_PlayerInventory playerInventory = LocalPlayerUI.GetUIForPlayer(OwnerQuest.OwnerJournal.OwnerPlayer).xui.PlayerInventory;
		playerInventory.Backpack.OnBackpackItemsChangedInternal += Backpack_OnBackpackItemsChangedInternal;
		playerInventory.Toolbelt.OnToolbeltItemsChangedInternal += Toolbelt_OnToolbeltItemsChangedInternal;
		QuestEventManager.Current.ContainerOpened += Current_ContainerOpened;
		QuestEventManager.Current.ContainerClosed += Current_ContainerClosed;
	}

	public override void RemoveObjectives()
	{
		QuestEventManager.Current.ContainerOpened -= Current_ContainerOpened;
		QuestEventManager.Current.ContainerClosed -= Current_ContainerClosed;
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.RemoveObjectiveToBeUpdated(this);
		XUiM_PlayerInventory playerInventory = LocalPlayerUI.GetUIForPlayer(OwnerQuest.OwnerJournal.OwnerPlayer).xui.PlayerInventory;
		if (playerInventory != null)
		{
			playerInventory.Backpack.OnBackpackItemsChangedInternal -= Backpack_OnBackpackItemsChangedInternal;
			playerInventory.Toolbelt.OnToolbeltItemsChangedInternal -= Toolbelt_OnToolbeltItemsChangedInternal;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Backpack_OnBackpackItemsChangedInternal()
	{
		LocalPlayerUI uIForPlayer = LocalPlayerUI.GetUIForPlayer(OwnerQuest.OwnerJournal.OwnerPlayer);
		if (!Complete && uIForPlayer.xui.PlayerInventory != null)
		{
			Refresh();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Toolbelt_OnToolbeltItemsChangedInternal()
	{
		LocalPlayerUI uIForPlayer = LocalPlayerUI.GetUIForPlayer(OwnerQuest.OwnerJournal.OwnerPlayer);
		if (!Complete && uIForPlayer.xui.PlayerInventory != null)
		{
			Refresh();
		}
	}

	public override void SetPosition(Quest.PositionDataTypes dataType, Vector3i position)
	{
		if (Phase == OwnerQuest.CurrentPhase && ((FetchMode == FetchModeTypes.Standard) ? 5 : 6) == (int)dataType)
		{
			FinalizePoint(position);
		}
	}

	public override void ResetObjective()
	{
		base.ResetObjective();
		Quest.PositionDataTypes dataType = ((FetchMode == FetchModeTypes.Standard) ? Quest.PositionDataTypes.FetchContainer : Quest.PositionDataTypes.HiddenCache);
		OwnerQuest.RemovePositionData(dataType);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 GetPosition()
	{
		Quest.PositionDataTypes dataType = ((FetchMode == FetchModeTypes.Standard) ? Quest.PositionDataTypes.FetchContainer : Quest.PositionDataTypes.HiddenCache);
		if (OwnerQuest.GetPositionData(out position, dataType))
		{
			OwnerQuest.HandleMapObject(dataType, NavObjectName);
			CurrentValue = 2;
			return position;
		}
		Vector3 pos = Vector3.zero;
		OwnerQuest.GetPositionData(out pos, Quest.PositionDataTypes.POIPosition);
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (OwnerQuest.SharedOwnerID == -1)
			{
				QuestEventManager.Current.SetupFetchForMP(OwnerQuest.OwnerJournal.OwnerPlayer.entityId, pos, FetchMode, OwnerQuest.GetSharedWithIDList());
			}
			CurrentValue = 2;
		}
		else
		{
			if (OwnerQuest.SharedOwnerID == -1)
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.SetupFetch, OwnerQuest.OwnerJournal.OwnerPlayer.entityId, pos, FetchMode, OwnerQuest.GetSharedWithIDList()));
			}
			CurrentValue = 1;
		}
		return Vector3.zero;
	}

	public void FinalizePoint(Vector3i containerPos)
	{
		Quest.PositionDataTypes dataType = ((FetchMode == FetchModeTypes.Standard) ? Quest.PositionDataTypes.FetchContainer : Quest.PositionDataTypes.HiddenCache);
		position = containerPos.ToVector3();
		OwnerQuest.SetPositionData(dataType, position);
		lootContainerPos = containerPos;
		OwnerQuest.HandleMapObject(dataType, NavObjectName);
		CurrentValue = 2;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_ContainerOpened(Vector3i containerLocation, TEFeatureStorage lootTE, bool firstTimeTouched)
	{
		if (GetItemCount() < 1 && containerLocation == lootContainerPos && lootTE != null && !lootTE.HasItem(expectedItem))
		{
			lootTE.AddItem(new ItemStack(expectedItem, 1));
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_ContainerClosed(Vector3i containerLocation, TEFeatureStorage lootTE)
	{
		if (containerLocation == lootContainerPos && lootTE != null)
		{
			lootTE.RemoveItem(expectedItem);
			lootTE.SetModified();
		}
	}

	public override void Refresh()
	{
		if (Complete)
		{
			return;
		}
		currentCount = GetItemCount();
		if (currentCount != 0)
		{
			SetupDisplay();
			CurrentValue = 3;
			Complete = OwnerQuest.CheckRequirements();
			if (Complete)
			{
				OwnerQuest.RemovePositionData((FetchMode == FetchModeTypes.Standard) ? Quest.PositionDataTypes.FetchContainer : Quest.PositionDataTypes.HiddenCache);
				OwnerQuest.RemoveMapObject();
				OwnerQuest.RefreshQuestCompletion();
				RemoveHooks();
			}
		}
	}

	public override BaseObjective Clone()
	{
		ObjectiveFetchFromContainer objectiveFetchFromContainer = new ObjectiveFetchFromContainer();
		CopyValues(objectiveFetchFromContainer);
		return objectiveFetchFromContainer;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyValues(BaseObjective objective)
	{
		base.CopyValues(objective);
		ObjectiveFetchFromContainer objectiveFetchFromContainer = (ObjectiveFetchFromContainer)objective;
		objectiveFetchFromContainer.FetchMode = FetchMode;
		objectiveFetchFromContainer.defaultContainer = defaultContainer;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateState_NeedSetup()
	{
		GetPosition();
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateState_Update()
	{
		EntityPlayerLocal ownerPlayer = OwnerQuest.OwnerJournal.OwnerPlayer;
		position.y = 0f;
		Vector3 a = ownerPlayer.position;
		a.y = 0f;
		distance = Vector3.Distance(a, position);
		if (world == null)
		{
			world = GameManager.Instance.World;
		}
		if (distance < 5f)
		{
			BlockValue block = world.GetBlock(lootContainerPos);
			if (block.Block.IndexName == null || !block.Block.IndexName.EqualsCaseInsensitive("fetchcontainer"))
			{
				world.SetBlockRPC(lootContainerPos, Block.GetBlockValue(defaultContainer));
			}
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(PropFetchMode))
		{
			FetchMode = EnumUtils.Parse<FetchModeTypes>(properties.Values[PropFetchMode]);
		}
	}
}
