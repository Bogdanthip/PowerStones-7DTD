using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("Challenge Completed")]
public class ChallengeCompletedEventData : BaseEventData
{
	public override string EventType => "challenge_completed";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server, null if not in one")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "challenge_completed_ts")]
	[Description("Timestamp of when the challenged was completed")]
	[DateTimeFormat]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChallengeCompletedTimeStamp { get; set; }

	[JsonProperty(PropertyName = "elapsed_time")]
	[Description("Cumulative number of seconds online on this server at the time the challenge was completed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public uint ElapsedTime { get; set; }

	[JsonProperty(PropertyName = "player_level")]
	[Description("Level of the player when challenge completed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int PlayerLevel { get; set; }

	[JsonProperty(PropertyName = "personal_game_stage")]
	[Description("Personal Game Stage of the player when challenge completed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int PersonalGameStage { get; set; }

	[JsonProperty(PropertyName = "challenge_name")]
	[Description("Name of the challenge completed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChallengeName { get; set; }

	[JsonProperty(PropertyName = "challenge_group")]
	[Description("Group of the challenge completed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChallengeGroup { get; set; }

	[JsonProperty(PropertyName = "challenge_category")]
	[Description("Category of the challenge completed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChallengeCategory { get; set; }

	[JsonProperty(PropertyName = "is_forced_completion")]
	[Description("If the challenge was force completed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool IsForcedCompletion { get; set; }

	[JsonProperty(PropertyName = "player_location")]
	[Description("Location of the player at the time of completion")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PlayerLocation { get; set; }
}
