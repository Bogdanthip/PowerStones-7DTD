using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("Player Join Server")]
public class PlayerJoinServerEventData : BaseEventData
{
	[JsonProperty(PropertyName = "character_gender")]
	[Description("Gender either male or female")]
	public string CharacterGender;

	public override string EventType => "player_join_server";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "server_join_ts")]
	[DateTimeFormat]
	[Description("Whenever the player joins the server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerJoinTimestamp { get; set; }

	[JsonProperty(PropertyName = "online_players")]
	[Description("Number of players on the server (inclusive)")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? OnlinePlayers { get; set; }

	[JsonProperty(PropertyName = "server_join_source")]
	[Description("How the player joined the server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerJoinSource { get; set; }

	[JsonProperty(PropertyName = "local_mods")]
	[Description("List of active mods with name, display name and description. Limited to the first 100")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public object LocalMods { get; set; }

	[JsonProperty(PropertyName = "has_modified_xml_files")]
	[Description("Are the hashes different than the stock file hashes?")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool? HasModifiedXML { get; set; }

	[JsonProperty(PropertyName = "elapsed_player_time")]
	[Description("Cumulative seconds that the player has previously played on the server")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public uint? ElapsedPlayerTime { get; set; }

	[JsonProperty(PropertyName = "in_game_days")]
	[Description("Seconds with at least one player online on this specific save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? InGameDays { get; set; }

	[JsonProperty(PropertyName = "character_level")]
	[Description("Current level of the character")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? CharacterLevel { get; set; }

	[JsonProperty(PropertyName = "total_deaths")]
	[Description("Total number of deaths this player suffered")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? TotalDeaths { get; set; }

	[JsonProperty(PropertyName = "personal_game_stage_modified")]
	[Description("Current gamestage of the player taking into account biomes and quest modifiers")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public float? PersonalGameStageModified { get; set; }

	[JsonProperty(PropertyName = "personal_game_stage_unmodified")]
	[Description("Current gamestage of the player")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public float? PersonalGameStageUnmodified { get; set; }

	[JsonProperty(PropertyName = "game_stages_json")]
	[Description("Breakdown of the variables used in the gamestage modified calculation")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public object GameStagesJson { get; set; }

	[JsonProperty(PropertyName = "total_mods")]
	[Description("Total number of active mods")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int? TotalMods { get; set; }

	[JsonProperty(PropertyName = "model_name")]
	[Description("Name of the character model used by the player")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ModelName { get; set; }
}
