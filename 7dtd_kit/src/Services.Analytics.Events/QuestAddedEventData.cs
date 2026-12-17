using System;
using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("QuestAdded")]
public class QuestAddedEventData : BaseEventData
{
	public struct OfferedQuest
	{
		public string quest_id;

		public int quest_tier;

		public float distance;
	}

	public static FastTags<TagGroup.Global> IgnoreDistanceTags = FastTags<TagGroup.Global>.GetTag("tiercomplete");

	[JsonProperty(PropertyName = "quest_added_ts")]
	[Description("The timestamp when the quest was added to the quest log.")]
	[DateTimeFormat]
	public string QuestAddedTimestamp;

	public override string EventType => "quest_added";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Server identity")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Save/world identity")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "add_source")]
	[Description("How the player acquired this new quest.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string AddSource { get; set; }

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

	[JsonProperty(PropertyName = "quest_tags")]
	[Description("The quest’s associated tags")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public IEnumerable<string> QuestTags { get; set; }

	[JsonProperty(PropertyName = "is_shareable")]
	[Description("Boolean field indicating that the quest is shareable with party members.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool IsShareable { get; set; }

	[JsonProperty(PropertyName = "completion_type")]
	[Description("the type of completion such as turn in to trader, or auto complete.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string CompletionType { get; set; }

	[JsonProperty(PropertyName = "quest_giver_entity_id")]
	[Description("ID of the trader giving the quest\n\nNULL for challenges and treasure.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestGiverEntityId { get; set; }

	[JsonProperty(PropertyName = "quest_owner_provider_id")]
	[KrakenIdTransform("$.quest_owner_provider_id")]
	[Description("data_provider_user_id of the player who acquired the quest")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string QuestOwnerProviderId { get; set; }

	[JsonProperty(PropertyName = "trader_quest_tier")]
	[Description("The current tier level of that trader. NULL for non trader quests.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? TraderQuestTier { get; set; }

	[JsonProperty(PropertyName = "offered_quests")]
	[Description("Trader's quest list at the moment of selection, their tier and their distance")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public IEnumerable<OfferedQuest> OfferedQuests { get; set; }

	[JsonProperty(PropertyName = "quest_distance")]
	[Description("the distance of the quest at the time of adding it in the journal in meters. Mainly for trader quests.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public float? QuestDistance { get; set; }

	[JsonProperty(PropertyName = "poi_assigned")]
	[Description("the name of the associated POI")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PoiAssigned { get; set; }

	[JsonProperty(PropertyName = "objective_count")]
	[Description("The number of objectives within the quest.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int ObjectiveCount { get; set; }

	[JsonProperty(PropertyName = "active_quest_count")]
	[Description("The number of quests currently in the player's journal that are not completed or failed.\n\nExcludes the currently added quest")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int ActiveQuestCount { get; set; }

	[JsonProperty(PropertyName = "total_completed_quest_count")]
	[Description("The total quests in the journal that have been completed.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int TotalCompletedQuestCount { get; set; }

	[JsonProperty(PropertyName = "total_quest_count")]
	[Description("The total quests in the journal, including greyed-out quests already completed or failed.\n\nExcludes the currently added quest")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int TotalQuestCount { get; set; }

	public string QuestSourceToString(Quest.QuestSource source)
	{
		return source switch
		{
			Quest.QuestSource.Debug => "debug", 
			Quest.QuestSource.ChallengeSystem => "challenge_system", 
			Quest.QuestSource.QuestSystem => "quest_system", 
			Quest.QuestSource.TreasureMap => "treasure_map_item", 
			Quest.QuestSource.Trader => "trader_list", 
			Quest.QuestSource.PartyShare => "party_share", 
			Quest.QuestSource.Load => "load", 
			_ => throw new ArgumentOutOfRangeException("source", source, null), 
		};
	}
}
