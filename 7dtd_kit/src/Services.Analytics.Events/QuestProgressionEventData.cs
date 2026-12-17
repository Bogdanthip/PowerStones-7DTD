using System;
using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("QuestProgression")]
public class QuestProgressionEventData : BaseEventData
{
	public override string EventType => "quest_progression";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Server identity")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Save/world identity")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "quest_progression_ts")]
	[Description("the timestamp when the quest progressed to the next phase.")]
	[DateTimeFormat]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestProgressionTimestamp { get; set; }

	[JsonProperty(PropertyName = "quest_instance_id")]
	[Description("Primary join key — unique per accepted instance; identical across quest_started → quest_progression → quest_reward.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestInstanceId { get; set; }

	[JsonProperty(PropertyName = "quest_id")]
	[Description("Quest ID.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestId { get; set; }

	[JsonProperty(PropertyName = "quest_name")]
	[Description("English localization of the quest name.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestName { get; set; }

	[JsonProperty(PropertyName = "quest_group")]
	[Description("The quest group (will most likely be used when story mode gets more fleshed out).")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestGroup { get; set; }

	[JsonProperty(PropertyName = "quest_category")]
	[Description("The category of the quest.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestCategory { get; set; }

	[JsonProperty(PropertyName = "quest_tier")]
	[Description("Quest difficulty tier.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? QuestTier { get; set; }

	[JsonProperty(PropertyName = "quest_owner_provider_id")]
	[KrakenIdTransform("$.quest_owner_provider_id")]
	[Description("data_provider_user_id of the player who owns the quest")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestOwnerProviderId { get; set; }

	[JsonProperty(PropertyName = "progress_type")]
	[Description("The type of progress the player makes.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ProgressType { get; set; }

	[JsonProperty(PropertyName = "objective_type")]
	[Description("A quest’s subtask being progressed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ObjectiveType { get; set; }

	[JsonProperty(PropertyName = "objective_parameters")]
	[Description("the subtask’s additional parameters such as the state (complete or failed),  the objective’s phase, the location, and more.\n\nlocation corresponds to the location of the objective or the location of the POI if not applicable.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public object ObjectiveParameters { get; set; }

	public QuestProgressionEventData(BaseObjective objective)
	{
		PersistentPlayerData persistentPlayerData = GameManager.Instance.persistentPlayers.GetPlayerDataFromEntityID(objective.OwnerQuest.SharedOwnerID) ?? objective.OwnerQuest.OwnerJournal.OwnerPlayer.PersistentPlayerData;
		ServerId = Helper.GetServerId();
		SaveId = Helper.GetSaveId();
		QuestProgressionTimestamp = DateTime.UtcNow.ToString("O");
		QuestInstanceId = objective.OwnerQuest.QuestUniqueId;
		QuestId = objective.OwnerQuest.ID;
		QuestName = objective.OwnerQuest.QuestClass.Properties.Values.GetValueOrDefault(QuestClass.PropNameKey);
		QuestGroup = objective.OwnerQuest.QuestClass.Properties.Values.GetValueOrDefault(QuestClass.PropGroupNameKey);
		QuestCategory = objective.OwnerQuest.QuestClass.Properties.Values.GetValueOrDefault(QuestClass.PropCategoryKey);
		QuestTier = ((objective.OwnerQuest.QuestClass.DifficultyTier != 0) ? new int?(objective.OwnerQuest.QuestClass.DifficultyTier) : ((int?)null));
		QuestOwnerProviderId = persistentPlayerData.NativeId.ReadablePlatformUserIdentifier;
		ProgressType = (objective.Complete ? "Complete" : "Failed");
		ObjectiveType = objective.GetType().Name;
		ObjectiveParameters = objective.ToParametersDictionary();
	}

	public QuestProgressionEventData()
	{
	}
}
