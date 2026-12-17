using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveSpendSkillPoints : BaseObjective
{
	[PublicizedFrom(EAccessModifier.Private)]
	public int pointCount;

	public override ObjectiveValueTypes ObjectiveValueType => ObjectiveValueTypes.Number;

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveSpendSkillPoints_keyword");
		pointCount = Convert.ToInt32(Value);
	}

	public override void SetupDisplay()
	{
		Description = string.Format(keyword, (ID != null) ? ID : "Any");
		StatusText = $"{CurrentValue}/{pointCount}";
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.SkillPointSpent += Current_SkillPointSpent;
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.SkillPointSpent -= Current_SkillPointSpent;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_SkillPointSpent(string skillName)
	{
		if (!Complete)
		{
			if ((ID == null || skillName.EqualsCaseInsensitive(ID)) && OwnerQuest.CheckRequirements())
			{
				CurrentValue++;
			}
			Refresh();
		}
	}

	public override void Refresh()
	{
		if (CurrentValue > pointCount)
		{
			CurrentValue = (byte)pointCount;
		}
		Complete = CurrentValue >= pointCount;
		if (Complete)
		{
			OwnerQuest.RefreshQuestCompletion();
		}
	}

	public override void RemoveObjectives()
	{
	}

	public override BaseObjective Clone()
	{
		ObjectiveSpendSkillPoints objectiveSpendSkillPoints = new ObjectiveSpendSkillPoints();
		CopyValues(objectiveSpendSkillPoints);
		return objectiveSpendSkillPoints;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("count", pointCount);
	}
}
