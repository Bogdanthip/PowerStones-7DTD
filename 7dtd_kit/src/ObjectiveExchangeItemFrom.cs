using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveExchangeItemFrom : BaseObjective
{
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	[PublicizedFrom(EAccessModifier.Private)]
	public int exchangeCount;

	public override ObjectiveValueTypes ObjectiveValueType => ObjectiveValueTypes.Number;

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveExchangeItemFrom_keyword");
		expectedItem = ItemClass.GetItem(ID);
		expectedItemClass = ItemClass.GetItemClass(ID);
		exchangeCount = Convert.ToInt32(Value);
	}

	public override void SetupDisplay()
	{
		Description = string.Format(keyword, expectedItemClass.GetLocalizedItemName());
		StatusText = $"{CurrentValue}/{exchangeCount}";
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.ExchangeFromItem += Current_ExchangeItem;
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.ExchangeFromItem -= Current_ExchangeItem;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_ExchangeItem(ItemStack itemStack)
	{
		if (!Complete && itemStack.itemValue.type == expectedItem.type && OwnerQuest.CheckRequirements())
		{
			CurrentValue += (byte)itemStack.count;
			Refresh();
		}
	}

	public override void Refresh()
	{
		if (!Complete)
		{
			Complete = CurrentValue >= exchangeCount;
			if (Complete)
			{
				OwnerQuest.RefreshQuestCompletion();
			}
		}
	}

	public override BaseObjective Clone()
	{
		ObjectiveExchangeItemFrom objectiveExchangeItemFrom = new ObjectiveExchangeItemFrom();
		CopyValues(objectiveExchangeItemFrom);
		return objectiveExchangeItemFrom;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("expected_item_id", expectedItem.ItemClass.Name);
		parameters.Add("count", exchangeCount);
	}
}
