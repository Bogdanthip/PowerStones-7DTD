using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ObjectivePOIBlockActivate : BaseObjective
{
	[PublicizedFrom(EAccessModifier.Private)]
	public string localizedName = "";

	[PublicizedFrom(EAccessModifier.Private)]
	public int neededCount = -1;

	[PublicizedFrom(EAccessModifier.Private)]
	public string completeEvent = "";

	[PublicizedFrom(EAccessModifier.Private)]
	public List<Vector3i> activateList;

	public static string PropBlockName = "block_index";

	public static string PropEventComplete = "complete_event";

	[PublicizedFrom(EAccessModifier.Private)]
	public new float updateTime;

	public override ObjectiveValueTypes ObjectiveValueType => ObjectiveValueTypes.Number;

	public override bool UpdateUI => ObjectiveState != ObjectiveStates.Failed;

	public override void SetupQuestTag()
	{
		OwnerQuest.AddQuestTag(QuestEventManager.restorePowerTag);
	}

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveRestorePower_keyword");
		OwnerQuest.AddQuestTag(QuestEventManager.restorePowerTag);
	}

	public override void SetupDisplay()
	{
		Description = keyword;
		if (neededCount == -1)
		{
			StatusText = "";
		}
		else
		{
			StatusText = $"{CurrentValue}/{neededCount}";
		}
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.AddObjectiveToBeUpdated(this);
		QuestEventManager.Current.BlockDestroy -= Current_BlockDestroy;
		QuestEventManager.Current.BlockDestroy += Current_BlockDestroy;
		QuestEventManager.Current.BlockActivate -= Current_BlockActivate;
		QuestEventManager.Current.BlockActivate += Current_BlockActivate;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_BlockDestroy(Block block, Vector3i blockPos)
	{
		if (activateList != null && activateList.Contains(blockPos))
		{
			OwnerQuest.CloseQuest(Quest.QuestState.Failed);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_BlockActivate(string blockname, Vector3i blockPos)
	{
		if (activateList == null || Complete)
		{
			return;
		}
		NavObjectManager.Instance.UnRegisterNavObjectByPosition(blockPos.ToVector3() + Vector3.one * 0.5f, NavObjectName);
		if (activateList.Contains(blockPos))
		{
			Block blockByName = Block.GetBlockByName(blockname);
			if ((ID == null || ID == "" || ID.EqualsCaseInsensitive(blockByName.IndexName)) && OwnerQuest.CheckRequirements())
			{
				CurrentValue++;
				activateList.Remove(blockPos);
				Refresh();
			}
		}
	}

	public void AddActivatedBlock(Vector3i blockPos)
	{
		NavObjectManager.Instance.UnRegisterNavObjectByPosition(blockPos.ToVector3() + Vector3.one * 0.5f, NavObjectName);
		CurrentValue++;
		activateList.Remove(blockPos);
	}

	public override void RemoveHooks()
	{
		QuestEventManager current = QuestEventManager.Current;
		current.RemoveObjectiveToBeUpdated(this);
		current.BlockActivate -= Current_BlockActivate;
		current.BlockDestroy -= Current_BlockDestroy;
		ClearNavObjects();
		if (OwnerQuest != null && OwnerQuest.RallyMarkerActivated)
		{
			current.ActiveQuestBlocks.Clear();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void ClearNavObjects()
	{
		if (activateList != null)
		{
			for (int i = 0; i < activateList.Count; i++)
			{
				NavObjectManager.Instance.UnRegisterNavObjectByPosition(activateList[i].ToVector3() + Vector3.one * 0.5f, NavObjectName);
			}
			activateList.Clear();
		}
	}

	public override void Refresh()
	{
		if (neededCount == -1)
		{
			return;
		}
		if (CurrentValue > neededCount)
		{
			CurrentValue = (byte)neededCount;
		}
		if (Complete)
		{
			return;
		}
		Complete = CurrentValue >= neededCount;
		if (Complete)
		{
			OwnerQuest.RefreshQuestCompletion();
			HandleRemoveHooks();
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				QuestEventManager.Current.FinishManagedQuest(OwnerQuest.QuestCode, OwnerQuest.OwnerJournal.OwnerPlayer);
				return;
			}
			Vector3 pos = Vector3.zero;
			OwnerQuest.GetPositionData(out pos, Quest.PositionDataTypes.POIPosition);
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.FinishManagedQuest, OwnerQuest.OwnerJournal.OwnerPlayer.entityId, pos, OwnerQuest.QuestCode));
		}
	}

	public override void Update(float deltaTime)
	{
		if (!(Time.time > updateTime))
		{
			return;
		}
		updateTime = Time.time + 1f;
		if (neededCount != -1)
		{
			return;
		}
		Vector3 pos = Vector3.zero;
		OwnerQuest.GetPositionData(out pos, Quest.PositionDataTypes.POIPosition);
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (OwnerQuest.SharedOwnerID == -1)
			{
				activateList = new List<Vector3i>();
				QuestEventManager.Current.SetupActivateForMP(OwnerQuest.OwnerJournal.OwnerPlayer.entityId, OwnerQuest.QuestCode, completeEvent, activateList, GameManager.Instance.World, pos, ID, OwnerQuest.GetSharedWithIDList());
				SetupActivationList(pos, activateList);
			}
		}
		else if (OwnerQuest.SharedOwnerID == -1)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.SetupRestorePower, OwnerQuest.OwnerJournal.OwnerPlayer.entityId, OwnerQuest.QuestCode, completeEvent, pos, ID, OwnerQuest.GetSharedWithIDList()));
		}
		else if (QuestEventManager.Current.ActiveQuestBlocks != null && QuestEventManager.Current.ActiveQuestBlocks.Count > 0)
		{
			SetupActivationList(pos, QuestEventManager.Current.ActiveQuestBlocks);
		}
	}

	public override bool SetupActivationList(Vector3 prefabPos, List<Vector3i> newActivateList)
	{
		Vector3 pos = Vector3.zero;
		OwnerQuest.GetPositionData(out pos, Quest.PositionDataTypes.POIPosition);
		if (pos.x != prefabPos.x && pos.z != prefabPos.z)
		{
			return false;
		}
		CurrentValue = 0;
		neededCount = newActivateList.Count;
		byte b = 0;
		for (int i = 0; i < newActivateList.Count; i++)
		{
			NavObjectManager.Instance.RegisterNavObject(NavObjectName, newActivateList[i].ToVector3() + Vector3.one * 0.5f);
		}
		CurrentValue = b;
		QuestEventManager.Current.ActiveQuestBlocks = newActivateList;
		activateList = newActivateList;
		Refresh();
		SetupDisplay();
		return true;
	}

	public override BaseObjective Clone()
	{
		ObjectivePOIBlockActivate objectivePOIBlockActivate = new ObjectivePOIBlockActivate();
		CopyValues(objectivePOIBlockActivate);
		objectivePOIBlockActivate.completeEvent = completeEvent;
		objectivePOIBlockActivate.neededCount = neededCount;
		objectivePOIBlockActivate.activateList = activateList;
		return objectivePOIBlockActivate;
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(PropBlockName))
		{
			ID = properties.Values[PropBlockName];
		}
		properties.ParseString(PropEventComplete, ref completeEvent);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("block_id", ID);
		parameters.Add("count", neededCount);
	}
}
