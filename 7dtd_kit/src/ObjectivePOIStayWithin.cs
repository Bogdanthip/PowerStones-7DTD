using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ObjectivePOIStayWithin : BaseObjective
{
	public static string PropRadius = "radius";

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 position;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool positionSet;

	[PublicizedFrom(EAccessModifier.Private)]
	public Rect outerRect;

	[PublicizedFrom(EAccessModifier.Private)]
	public Rect innerRect;

	[PublicizedFrom(EAccessModifier.Private)]
	public float offset;

	[PublicizedFrom(EAccessModifier.Private)]
	public GameObject prefabBounds;

	[PublicizedFrom(EAccessModifier.Private)]
	public GameObject goBounds;

	public override ObjectiveValueTypes ObjectiveValueType => ObjectiveValueTypes.Boolean;

	public override bool UpdateUI => ObjectiveState != ObjectiveStates.Failed;

	public override bool useUpdateLoop
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return true;
		}
	}

	public override bool ShowInQuestLog => false;

	public override void SetupObjective()
	{
		keyword = Localization.Get("ObjectiveStayWithin_keyword");
	}

	public override void SetupDisplay()
	{
		Description = $"{keyword}";
	}

	public override void AddHooks()
	{
		QuestEventManager.Current.AddObjectiveToBeUpdated(this);
	}

	public override void RemoveHooks()
	{
		QuestEventManager.Current.RemoveObjectiveToBeUpdated(this);
		if (OwnerQuest == OwnerQuest.OwnerJournal.ActiveQuest)
		{
			QuestEventManager.Current.QuestBounds = default;
		}
		if (goBounds != null)
		{
			Object.Destroy(goBounds);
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

	public override BaseObjective Clone()
	{
		ObjectivePOIStayWithin objectivePOIStayWithin = new ObjectivePOIStayWithin();
		CopyValues(objectivePOIStayWithin);
		return objectivePOIStayWithin;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyValues(BaseObjective objective)
	{
		base.CopyValues(objective);
		ObjectivePOIStayWithin objectivePOIStayWithin = (ObjectivePOIStayWithin)objective;
		objectivePOIStayWithin.outerRect = outerRect;
		objectivePOIStayWithin.innerRect = innerRect;
		objectivePOIStayWithin.offset = offset;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public GameObject CreateBoundsViewer()
	{
		if (prefabBounds == null)
		{
			prefabBounds = Resources.Load<GameObject>("Prefabs/prefabPOIBounds");
		}
		GameObject gameObject = Object.Instantiate(prefabBounds);
		gameObject.name = "QuestBounds";
		return gameObject;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 GetPosition()
	{
		if (OwnerQuest.GetPositionData(out position, Quest.PositionDataTypes.POIPosition) && OwnerQuest.GetPositionData(out var pos, Quest.PositionDataTypes.POISize))
		{
			PrefabInstance prefabAtPosition = GameManager.Instance.GetDynamicPrefabDecorator().GetPrefabAtPosition(position);
			if (prefabAtPosition != null)
			{
				OwnerQuest.Position = position;
				positionSet = true;
				outerRect = new Rect(position.x - offset, position.z - offset, pos.x + offset * 2f, pos.z + offset * 2f);
				innerRect = new Rect(position.x, position.z, pos.x, pos.z);
				float rotationAngle = prefabAtPosition.RotationAngle;
				outerRect = GeometryUtils.RotateRectAboutY(outerRect, rotationAngle);
				innerRect = GeometryUtils.RotateRectAboutY(innerRect, rotationAngle);
				QuestEventManager.Current.QuestBounds = outerRect;
				if (goBounds == null)
				{
					goBounds = CreateBoundsViewer();
				}
				goBounds.GetComponent<POIBoundsHelper>().SetPosition(new Vector3(outerRect.center.x, OwnerQuest.OwnerJournal.OwnerPlayer.position.y, outerRect.center.y) - Origin.position, new Vector3(outerRect.width, 200f, outerRect.height));
				CurrentValue = 2;
				return position;
			}
		}
		return Vector3.zero;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateState_NeedSetup()
	{
		_ = GetPosition() != Vector3.zero;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateState_Update()
	{
		if (!positionSet)
		{
			GetPosition();
			return;
		}
		Vector3 point = OwnerQuest.OwnerJournal.OwnerPlayer.position;
		_ = OwnerQuest.Position;
		point.y = point.z;
		if (!outerRect.Contains(point))
		{
			Complete = false;
			ObjectiveState = ObjectiveStates.Failed;
			OwnerQuest.CloseQuest(Quest.QuestState.Failed);
		}
		else if (innerRect.Contains(point))
		{
			ObjectiveState = ObjectiveStates.Complete;
		}
		else
		{
			ObjectiveState = ObjectiveStates.Warning;
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(PropRadius))
		{
			offset = StringParsers.ParseSInt32(properties.Values[PropRadius]);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("position", position.ToString());
		parameters.Add("radius", offset);
	}
}
