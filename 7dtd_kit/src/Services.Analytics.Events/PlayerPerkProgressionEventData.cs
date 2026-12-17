using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("PerkProgressionEvent")]
public class PlayerPerkProgressionEventData : BaseEventData
{
	public enum changeTypes
	{
		Learn,
		Unlearn
	}

	[JsonProperty(PropertyName = "in_game_days")]
	[Description("The current in-game days of the world at the time of the transaction")]
	public int InGameDays;

	public override string EventType => "player_perk_progression";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "progression_event_ts")]
	[DateTimeFormat]
	[Description("Time of event trigger")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ProgressionEventTS { get; set; }

	[JsonProperty(PropertyName = "elapsed_time")]
	[Description("Cumulative number of seconds online on this server at the time of trigger")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int ElapsedTime { get; set; }

	[JsonProperty(PropertyName = "player_level")]
	[Description("The current level of the player after transaction")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int PlayerLevel { get; set; }

	[JsonProperty(PropertyName = "perk_section")]
	[Description("Highest Grouping. Refer to the tabs of the UI: Attribute name or General for the gear icon or Book for the book perks.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PerkSection { get; set; }

	[JsonProperty(PropertyName = "perk_sub_section")]
	[Description("The second grouping if available. Set name for books, the section separator for skill perks")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PerkSubSection { get; set; }

	[JsonProperty(PropertyName = "perk_parent")]
	[Description("Sub category of the perk track")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PerkParent { get; set; }

	[JsonProperty(PropertyName = "perk_name")]
	[Description("Specific ID of the perk")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PerkName { get; set; }

	[JsonProperty(PropertyName = "change_type")]
	[Description("The change happening to that perk")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChangeType { get; set; }

	[JsonProperty(PropertyName = "change_source")]
	[Description("What caused the change.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChangeSource { get; set; }
}
