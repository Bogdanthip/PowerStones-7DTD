using System;
using BhvrAnalyticsServices.Interfaces;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions;

[Preserve]
public class ActionAddSkillPoints : ActionBaseClientAction
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public string skillPointsText = "";

	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropSkillPoints = "skill_points";

	public override void OnClientPerform(Entity target)
	{
		if (!(target is EntityPlayer entityPlayer))
		{
			return;
		}
		int intValue = GameEventManager.GetIntValue(entityPlayer, skillPointsText, 1);
		if (intValue > 0)
		{
			int skillPoints = entityPlayer.Progression.SkillPoints;
			entityPlayer.Progression.SkillPoints += intValue;
			if (!Helper.IsEditingOrPlaytesting())
			{
				PlayerSkillPointEventData analyticsEventData = new PlayerSkillPointEventData
				{
					ServerId = Helper.GetServerId(),
					SaveId = Helper.GetSaveId(),
					TransactionTimestamp = DateTime.UtcNow.ToString("O"),
					ElapsedTime = (int)(entityPlayer.totalTimePlayed * 60f),
					PlayerLevel = entityPlayer.Progression.Level,
					InGameDays = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime),
					TransactionType = "Earn",
					Amount = entityPlayer.Progression.SkillPoints - skillPoints,
					BalanceBefore = skillPoints,
					BalanceAfter = entityPlayer.Progression.SkillPoints,
					TotalSpent = entityPlayer.Progression.GetAllTimeSkillPointSpent(),
					SPSource = Owner?.Name,
					SPTarget = null,
					SPTargetDetail = null,
					SPTargerLevel = null
				};
				ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(analyticsEventData);
			}
		}
	}

	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(PropSkillPoints, ref skillPointsText);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override BaseAction CloneChildSettings()
	{
		return new ActionAddSkillPoints
		{
			skillPointsText = skillPointsText
		};
	}
}
