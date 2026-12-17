using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveRepair : BaseObjective
{
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	[PublicizedFrom(EAccessModifier.Private)]
	public int repairCount;

	public override ObjectiveValueTypes ObjectiveValueType => ObjectiveValueTypes.Number;

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveRepair_keyword");
		expectedItem = ItemClass.GetItem(ID);
		expectedItemClass = ItemClass.GetItemClass(ID);
		repairCount = Convert.ToInt32(Value);
	}

	public override void SetupDisplay()
	{
		Description = string.Format(keyword, expectedItemClass.GetLocalizedItemName());
		StatusText = $"{CurrentValue}/{repairCount}";
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.RepairItem += Current_RepairItem;
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.RepairItem -= Current_RepairItem;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_RepairItem(ItemValue itemValue)
	{
		if (!Complete && itemValue.type == expectedItem.type && OwnerQuest.CheckRequirements())
		{
			CurrentValue++;
			Refresh();
		}
	}

	public override void Refresh()
	{
		if (!Complete)
		{
			Complete = CurrentValue >= repairCount;
			if (Complete)
			{
				OwnerQuest.RefreshQuestCompletion();
			}
		}
	}

	public override BaseObjective Clone()
	{
		ObjectiveRepair objectiveRepair = new ObjectiveRepair();
		CopyValues(objectiveRepair);
		return objectiveRepair;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("expected_item_id", expectedItem.ItemClass.Name);
		parameters.Add("count", repairCount);
	}
}
