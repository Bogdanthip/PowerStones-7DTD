using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("CosmeticUsage")]
public class CosmeticUsageEventData : BaseEventData
{
	[JsonProperty(PropertyName = "character_gender")]
	[Description("Gender either male or female")]
	public string CharacterGender;

	public override string EventType => "cosmetic_usage";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server, null if not in one")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "cosmetic_change_ts")]
	[Description("The moment when the player equipped the item.")]
	[DateTimeFormat]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string CosmeticChangeTimestamp { get; set; }

	[JsonProperty(PropertyName = "slot")]
	[Description("The slot where the equipment goes.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string Slot { get; set; }

	[JsonProperty(PropertyName = "cosmetic_name")]
	[Description("The name of the item (truncated to the first 50 characters)")]
	[JsonConverter(typeof(TruncateStringSerializerConverter))]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string CosmeticName { get; set; }

	[JsonProperty(PropertyName = "set_name")]
	[Description("If the item is part of a set, we would like to know the set name.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SetName { get; set; }

	[JsonProperty(PropertyName = "model_name")]
	[Description("Name of the character model used by the player")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ModelName { get; set; }
}
