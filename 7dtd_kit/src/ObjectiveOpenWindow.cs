using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveOpenWindow : BaseObjective
{
	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveOpenWindow_keyword");
	}

	public override void SetupDisplay()
	{
		_ = CurrentValue;
		Description = string.Format(keyword, ID);
		StatusText = "";
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.WindowChanged += Current_WindowOpened;
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.WindowChanged -= Current_WindowOpened;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_WindowOpened(string windowName)
	{
		if (windowName.EqualsCaseInsensitive(ID) && OwnerQuest.CheckRequirements())
		{
			CurrentValue = 1;
			Refresh();
		}
	}

	public override void Refresh()
	{
		bool complete = CurrentValue == 1;
		Complete = complete;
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
		ObjectiveOpenWindow objectiveOpenWindow = new ObjectiveOpenWindow();
		CopyValues(objectiveOpenWindow);
		return objectiveOpenWindow;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("window_name", ID);
	}
}
