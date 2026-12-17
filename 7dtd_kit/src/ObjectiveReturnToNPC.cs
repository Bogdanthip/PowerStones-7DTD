using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveReturnToNPC : ObjectiveRandomGoto
{
	public override bool PlayObjectiveComplete => false;

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveReturnToTrader_keyword") + ((OwnerQuest.CurrentState == Quest.QuestState.NotStarted) ? "" : ":");
		completeWithinRange = false;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetupIcon()
	{
		icon = "ui_game_symbol_quest";
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override Vector3 GetPosition()
	{
		if (OwnerQuest.GetPositionData(out position, Quest.PositionDataTypes.QuestGiver))
		{
			OwnerQuest.Position = position;
			positionSet = true;
			OwnerQuest.HandleMapObject(Quest.PositionDataTypes.QuestGiver, NavObjectName);
			CurrentValue = 2;
			return position;
		}
		CurrentValue = 3;
		Complete = true;
		OwnerQuest.RefreshQuestCompletion();
		positionSet = true;
		QuestEventManager.Current.RemoveObjectiveToBeUpdated(this);
		HiddenObjective = true;
		OwnerQuest.RemoveMapObject();
		return Vector3.zero;
	}

	public override void OnStart()
	{
		base.OnStart();
		if (OwnerQuest.QuestClass.AddsToTierComplete)
		{
			OwnerQuest.OwnerJournal.HandleQuestCompleteToday(OwnerQuest);
		}
	}

	public override BaseObjective Clone()
	{
		ObjectiveReturnToNPC objectiveReturnToNPC = new ObjectiveReturnToNPC();
		CopyValues(objectiveReturnToNPC);
		return objectiveReturnToNPC;
	}
}
