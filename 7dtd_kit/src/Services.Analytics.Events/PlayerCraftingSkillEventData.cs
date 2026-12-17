using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("CraftingSkillEvent")]
public class PlayerCraftingSkillEventData : BaseEventData
{
	public override string EventType => "player_crafting_skill_progression";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "transaction_ts")]
	[DateTimeFormat]
	[Description("Whenever the player uses or gain the server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string TransactionTimestamp { get; set; }

	[JsonProperty(PropertyName = "elapsed_time")]
	[Description("Cumulative number of seconds online on this server at the time of trigger")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int ElapsedTime { get; set; }

	[JsonProperty(PropertyName = "player_level")]
	[Description("The current level of the player after transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int PlayerLevel { get; set; }

	[JsonProperty(PropertyName = "in_game_days")]
	[Description("The current in-game days of the world at the time of the transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int InGameDays { get; set; }

	[JsonProperty(PropertyName = "crafting_skill")]
	[Description("The crafting skill track being levelled up")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string CraftingSkill { get; set; }

	[JsonProperty(PropertyName = "source_type")]
	[Description("The crafting skill track being levelled up")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SourceType { get; set; }

	[JsonProperty(PropertyName = "skill_level_before")]
	[Description("The current in-game days of the world at the time of the transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int SkillLevelBefore { get; set; }

	[JsonProperty(PropertyName = "skill_level_after")]
	[Description("The current in-game days of the world at the time of the transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int SkillLevelAfter { get; set; }
}
