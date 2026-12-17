using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveScrap : BaseObjective
{
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	[PublicizedFrom(EAccessModifier.Private)]
	public int scrapCount;

	public override ObjectiveValueTypes ObjectiveValueType => ObjectiveValueTypes.Number;

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveScrap_keyword");
		expectedItem = ItemClass.GetItem(ID);
		expectedItemClass = ItemClass.GetItemClass(ID);
		scrapCount = Convert.ToInt32(Value);
	}

	public override void SetupDisplay()
	{
		Description = string.Format(keyword, expectedItemClass.GetLocalizedItemName());
		StatusText = $"{CurrentValue}/{scrapCount}";
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.ScrapItem += Current_ScrapItem;
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.ScrapItem -= Current_ScrapItem;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_ScrapItem(ItemStack stack)
	{
		if (!Complete && stack.itemValue.type == expectedItem.type && OwnerQuest.CheckRequirements())
		{
			CurrentValue += (byte)stack.count;
			Refresh();
		}
	}

	public override void Refresh()
	{
		if (!Complete)
		{
			Complete = CurrentValue >= scrapCount;
			if (Complete)
			{
				OwnerQuest.RefreshQuestCompletion();
			}
		}
	}

	public override BaseObjective Clone()
	{
		ObjectiveScrap objectiveScrap = new ObjectiveScrap();
		CopyValues(objectiveScrap);
		return objectiveScrap;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("expected_item_id", expectedItem.ItemClass.Name);
		parameters.Add("count", scrapCount);
	}
}
