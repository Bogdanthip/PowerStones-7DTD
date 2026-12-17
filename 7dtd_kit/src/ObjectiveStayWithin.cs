using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ObjectiveStayWithin : BaseObjective
{
	[PublicizedFrom(EAccessModifier.Private)]
	public float maxDistance = 50f;

	[PublicizedFrom(EAccessModifier.Private)]
	public float currentDistance;

	[PublicizedFrom(EAccessModifier.Private)]
	public string displayDistance = "0 km";

	public static string PropRadius = "radius";

	[PublicizedFrom(EAccessModifier.Private)]
	public bool positionSetup;

	public override ObjectiveValueTypes ObjectiveValueType => ObjectiveValueTypes.Distance;

	public override bool UpdateUI => ObjectiveState != ObjectiveStates.Failed;

	public override string StatusText
	{
		get
		{
			if (OwnerQuest.CurrentState == Quest.QuestState.InProgress)
			{
				if (currentDistance < maxDistance)
				{
					return ValueDisplayFormatters.Distance(currentDistance) + "/" + displayDistance;
				}
				ObjectiveState = ObjectiveStates.Failed;
				return Localization.Get("failed");
			}
			if (OwnerQuest.CurrentState == Quest.QuestState.NotStarted)
			{
				return displayDistance;
			}
			if (ObjectiveState == ObjectiveStates.Failed)
			{
				return Localization.Get("failed");
			}
			return Localization.Get("completed");
		}
	}

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveStayWithin_keyword");
	}

	public override void SetupDisplay()
	{
		Description = keyword;
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.AddObjectiveToBeUpdated(this);
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.RemoveObjectiveToBeUpdated(this);
		if (OwnerQuest == OwnerQuest.OwnerJournal.ActiveQuest || OwnerQuest.OwnerJournal.ActiveQuest == null)
		{
			QuestEventManager.Current.QuestBounds = default;
		}
	}

	public override void Refresh()
	{
		SetupDisplay();
		if (ObjectiveState != ObjectiveStates.NotStarted || OwnerQuest.CurrentState != Quest.QuestState.InProgress)
		{
			Complete = OwnerQuest.CurrentState != Quest.QuestState.Failed;
		}
	}

	public override void Read(PooledBinaryReader _br)
	{
	}

	public override void Write(PooledBinaryWriter _bw)
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyValues(BaseObjective objective)
	{
		base.CopyValues(objective);
		ObjectiveStayWithin objectiveStayWithin = (ObjectiveStayWithin)objective;
		objectiveStayWithin.maxDistance = maxDistance;
		objectiveStayWithin.displayDistance = displayDistance;
	}

	public override BaseObjective Clone()
	{
		ObjectiveStayWithin objectiveStayWithin = new ObjectiveStayWithin();
		CopyValues(objectiveStayWithin);
		return objectiveStayWithin;
	}

	public override void Update(float updateTime)
	{
		Vector3 position = OwnerQuest.OwnerJournal.OwnerPlayer.position;
		Vector3 pos = OwnerQuest.Position;
		if (!positionSetup)
		{
			if (OwnerQuest.GetPositionData(out pos, Quest.PositionDataTypes.Location))
			{
				OwnerQuest.Position = pos;
				QuestEventManager.Current.QuestBounds = new Rect(pos.x, pos.z, maxDistance, maxDistance);
				positionSetup = true;
			}
			else if (OwnerQuest.GetPositionData(out pos, Quest.PositionDataTypes.POIPosition))
			{
				OwnerQuest.Position = pos;
				QuestEventManager.Current.QuestBounds = new Rect(pos.x, pos.z, maxDistance, maxDistance);
				positionSetup = true;
			}
		}
		position.y = 0f;
		pos.y = 0f;
		currentDistance = (position - pos).magnitude;
		float num = currentDistance / maxDistance;
		if (num > 1f)
		{
			Complete = false;
			ObjectiveState = ObjectiveStates.Failed;
			OwnerQuest.CloseQuest(Quest.QuestState.Failed);
		}
		else if (num > 0.75f)
		{
			ObjectiveState = ObjectiveStates.Warning;
		}
		else
		{
			ObjectiveState = ObjectiveStates.Complete;
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(PropRadius))
		{
			maxDistance = StringParsers.ParseFloat(properties.Values[PropRadius]);
			displayDistance = ValueDisplayFormatters.Distance(maxDistance);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("max_distance", maxDistance);
	}
}
