using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveInteractWithNPC : BaseObjective
{
	public static string PropUseClosest = "use_closest";

	[PublicizedFrom(EAccessModifier.Private)]
	public bool useClosest;

	[PublicizedFrom(EAccessModifier.Private)]
	public EntityNPC interactedEntity;

	public override bool PlayObjectiveComplete => false;

	public override void SetupObjective()
	{
	}

	public override void SetupDisplay()
	{
		Description = Localization.Get("ObjectiveTalkToTrader_keyword");
		StatusText = "";
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.NPCInteract += Current_NPCInteract;
		if (!useClosest)
		{
			return;
		}
		List<Entity> entitiesInBounds = GameManager.Instance.World.GetEntitiesInBounds(null, new Bounds(OwnerQuest.Position, new Vector3(50f, 50f, 50f)));
		for (int i = 0; i < entitiesInBounds.Count; i++)
		{
			if (entitiesInBounds[i] is EntityNPC)
			{
				OwnerQuest.SetPositionData(Quest.PositionDataTypes.QuestGiver, entitiesInBounds[i].position);
				OwnerQuest.QuestGiverID = entitiesInBounds[i].entityId;
				OwnerQuest.QuestFaction = ((EntityNPC)entitiesInBounds[i]).NPCInfo.QuestFaction;
				OwnerQuest.RallyMarkerActivated = true;
				OwnerQuest.HandleMapObject(Quest.PositionDataTypes.QuestGiver, NavObjectName);
				break;
			}
		}
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.NPCInteract -= Current_NPCInteract;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_NPCInteract(EntityNPC npc)
	{
		if ((!OwnerQuest.QuestClass.ReturnToQuestGiver || OwnerQuest.QuestGiverID == -1 || OwnerQuest.CheckIsQuestGiver(npc.entityId)) && OwnerQuest.CheckRequirements())
		{
			if (OwnerQuest.QuestFaction == 0)
			{
				OwnerQuest.QuestFaction = npc.NPCInfo.QuestFaction;
			}
			interactedEntity = npc;
			CurrentValue = 1;
			Refresh();
		}
	}

	public override void Refresh()
	{
		if (!Complete)
		{
			bool complete = CurrentValue == 1;
			Complete = complete;
			if (Complete)
			{
				OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, PlayObjectiveComplete);
			}
		}
	}

	public override BaseObjective Clone()
	{
		ObjectiveInteractWithNPC objectiveInteractWithNPC = new ObjectiveInteractWithNPC();
		CopyValues(objectiveInteractWithNPC);
		objectiveInteractWithNPC.useClosest = useClosest;
		return objectiveInteractWithNPC;
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(PropUseClosest))
		{
			useClosest = StringParsers.ParseBool(properties.Values[PropUseClosest]);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("interacted_npc", interactedEntity.npcID);
	}
}
