using System.Collections.Generic;
using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("Player State Event")]
public class PlayerStateEventData : BaseEventData
{
	public enum triggerReasons
	{
		ServerStartState,
		ConditionAquired,
		ConditionRemoved,
		ConditionReset,
		PlayerDeath
	}

	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
	public struct ActiveConditionData
	{
		[JsonProperty(PropertyName = "condition_name")]
		[field: PublicizedFrom(EAccessModifier.Private)]
		public string ConditionName { get; set; }
	}

	[JsonProperty(PropertyName = "state_ts")]
	[Description("time of evetn trigger")]
	[DateTimeFormat]
	public string StateTimestamp;

	[JsonProperty(PropertyName = "elapsed_time")]
	[Description("cumulative number of seconds online on this server at the time of trigger")]
	public int ElapsedTime;

	[JsonProperty(PropertyName = "trigger_reason")]
	[Description("Reason for trigger change")]
	public string TriggerReason;

	[JsonProperty(PropertyName = "trigger_source")]
	[Description("What is the source of the condition")]
	public string TriggerSource;

	[JsonProperty(PropertyName = "conditions_added")]
	[Description("usualy the one condition added from a Conditon Acquired trigger")]
	public object ConditionsAdded;

	[JsonProperty(PropertyName = "conditions_removed")]
	[Description("usualy the one conditions added from a Condition Acquired trigger")]
	public object ConditionsRemoved;

	[JsonProperty(PropertyName = "active_conditions")]
	[Description("A tally of all conditions currently active. (included those from conditions_added) ")]
	public IEnumerable<ActiveConditionData> ActiveConditions;

	public override string EventType => "player_state";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }
}
