using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("QuestRemoved")]
public class QuestRemovedEventData : BaseEventData
{
	public override string EventType => "quest_removed";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Server identity")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Save/world identity")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "quest_removed_ts")]
	[Description("The timestamp when the quest was removed from the quest log.")]
	[DateTimeFormat]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestRemovedTimestamp { get; set; }

	[JsonProperty(PropertyName = "remove_reason")]
	[Description("How the player removed this new quest from their quest journal.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string RemoveReason { get; set; }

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
}
