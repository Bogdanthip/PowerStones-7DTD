using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveStatAwarded : BaseObjective
{
	[PublicizedFrom(EAccessModifier.Private)]
	public string statName = "";

	[PublicizedFrom(EAccessModifier.Private)]
	public string statText = "";

	[PublicizedFrom(EAccessModifier.Private)]
	public int neededCount;

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropStatName = "stat_name";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropStatText = "stat_text";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropStatTextKey = "stat_text_key";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropNeededCount = "count";

	public override ObjectiveValueTypes ObjectiveValueType => ObjectiveValueTypes.Number;

	public override void SetupObjective()
	{
		keyword = statText;
		neededCount = Convert.ToInt32(Value);
	}

	public override void SetupDisplay()
	{
		Description = statText;
		StatusText = $"{CurrentValue}/{neededCount}";
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.QuestAwardCredit += Current_QuestAwardCredit;
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.QuestAwardCredit -= Current_QuestAwardCredit;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_QuestAwardCredit(string stat, int awardCount)
	{
		if (!Complete && statName.EqualsCaseInsensitive(stat))
		{
			CurrentValue += (byte)awardCount;
			if (CurrentValue >= neededCount)
			{
				Refresh();
			}
		}
	}

	public override void Refresh()
	{
		if (CurrentValue > neededCount)
		{
			CurrentValue = (byte)neededCount;
		}
		Complete = CurrentValue >= neededCount;
		if (Complete)
		{
			OwnerQuest.RefreshQuestCompletion();
		}
	}

	public override void RemoveObjectives()
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyValues(BaseObjective objective)
	{
		base.CopyValues(objective);
		ObjectiveStatAwarded objectiveStatAwarded = (ObjectiveStatAwarded)objective;
		objectiveStatAwarded.statName = statName;
		objectiveStatAwarded.statText = statText;
	}

	public override BaseObjective Clone()
	{
		ObjectiveStatAwarded objectiveStatAwarded = new ObjectiveStatAwarded();
		CopyValues(objectiveStatAwarded);
		return objectiveStatAwarded;
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		string optionalValue = "";
		properties.ParseString(PropStatName, ref statName);
		properties.ParseString(PropStatText, ref statText);
		if (properties.Contains(PropNeededCount))
		{
			int optionalValue2 = 0;
			properties.ParseInt(PropNeededCount, ref optionalValue2);
			Value = optionalValue2.ToString();
		}
		properties.ParseString(PropStatTextKey, ref optionalValue);
		if (optionalValue != "")
		{
			statText = Localization.Get(optionalValue);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("stat_name", statName);
	}
}
