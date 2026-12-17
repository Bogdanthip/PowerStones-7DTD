using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("SkillPointEvent")]
public class PlayerSkillPointEventData : BaseEventData
{
	[JsonProperty(PropertyName = "player_level")]
	[Description("The current level of the player after transaction")]
	public int PlayerLevel;

	public override string EventType => "player_skill_points";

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

	[JsonProperty(PropertyName = "in_game_days")]
	[Description("The current in-game days of the world at the time of the transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int InGameDays { get; set; }

	[JsonProperty(PropertyName = "transaction_type")]
	[Description("The type of the transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string TransactionType { get; set; }

	[JsonProperty(PropertyName = "amount")]
	[Description("The amount of skill points involved in this transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int Amount { get; set; }

	[JsonProperty(PropertyName = "balance_before")]
	[Description("the balance before the transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int BalanceBefore { get; set; }

	[JsonProperty(PropertyName = "balance_after")]
	[Description("the balance after the transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int BalanceAfter { get; set; }

	[JsonProperty(PropertyName = "total_spent")]
	[Description("The total skill points spent on the character after the transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int TotalSpent { get; set; }

	[JsonProperty(PropertyName = "sp_source")]
	[Description("What moved the skill points")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SPSource { get; set; }

	[JsonProperty(PropertyName = "sp_target")]
	[Description("Where the player spent skill points")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SPTarget { get; set; }

	[JsonProperty(PropertyName = "sp_target_detail")]
	[Description("The specific cause of this skill point change")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SPTargetDetail { get; set; }

	[JsonProperty(PropertyName = "sp_target_level")]
	[Description("The level of the source after spending the points.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? SPTargerLevel { get; set; }
}
