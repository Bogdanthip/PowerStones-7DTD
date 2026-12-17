using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("Heartbeat")]
public class HeartbeatEventData : BaseEventData
{
	[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
	public readonly struct ContextDataType(bool inEditingMode, bool isPlayTesting, bool inWorld, bool inMenu, bool isPaused, string menuType)
	{
		public readonly bool InEditingMode = inEditingMode;

		public readonly bool IsPlayTesting = isPlayTesting;

		public readonly bool InWorld = inWorld;

		public readonly bool IsPaused = isPaused;

		public readonly bool InMenu = inMenu;

		public readonly string MenuType = menuType;
	}

	[JsonProperty(PropertyName = "context_data")]
	[Description("The context surounding the heartbeat")]
	public ContextDataType ContextData;

	public override string EventType => "heartbeat";

	[JsonProperty(PropertyName = "heartbeat_ts")]
	[Description("Timestamp of the heartbeat. Sent every 5 minutes after login")]
	[DateTimeFormat]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string HeartbeatTimestamp { get; set; }

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server, null if not in one")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "player_count")]
	[Description("The player count of the active zero, null when no server or 0 when not a dedicated server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? PlayerCount { get; set; }
}
