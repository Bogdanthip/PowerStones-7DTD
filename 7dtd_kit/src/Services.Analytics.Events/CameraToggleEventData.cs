using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("CameraToggle")]
public class CameraToggleEventData : BaseEventData
{
	[JsonProperty(PropertyName = "biome_name")]
	[Description("Name of the biome where they are")]
	public string BiomeName;

	[JsonProperty(PropertyName = "poi_id")]
	[Description("POI ID, NULL if not in a POI")]
	public string PoiId;

	[JsonProperty(PropertyName = "poi_name")]
	[Description("POI name if in a poi, NULL otherwise. Use the loc key to avoid issues caused by Mods.")]
	public string PoiName;

	[JsonProperty(PropertyName = "camera_change_ts")]
	[Description("The timestamp when they changed the camera type.")]
	[DateTimeFormat]
	public string CameraChangeTimestamp;

	[JsonProperty(PropertyName = "camera_type")]
	[Description("The camera type being enabled")]
	public string CameraType;

	public override string EventType => "camera_toggle";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server, null if not in one")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "elapsed_time")]
	[Description("Cumulative number of seconds online on this server at the time of trigger")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public uint ElapsedTime { get; set; }

	[JsonProperty(PropertyName = "player_loc")]
	[Description("The coordinates of the player' location at the time of changing cam type.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PlayerLocation { get; set; }

	[JsonProperty(PropertyName = "biome_id")]
	[Description("Id of the biome where they are")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string BiomeId { get; set; }
}
