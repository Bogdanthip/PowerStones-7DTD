using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("Challenge Claimed")]
public class ChallengeClaimedEventData : BaseEventData
{
	public override string EventType => "challenge_claimed";

	[JsonProperty(PropertyName = "server_id")]
	[Description("Id of the connected server, null if not in one")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ServerId { get; set; }

	[JsonProperty(PropertyName = "save_id")]
	[Description("Unique Id of the world save")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SaveId { get; set; }

	[JsonProperty(PropertyName = "challenge_claimed_ts")]
	[Description("Timestamp of when the challenged was claimed")]
	[DateTimeFormat]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChallengeClaimedTimeStamp { get; set; }

	[JsonProperty(PropertyName = "elapsed_time")]
	[Description("Cumulative number of seconds online on this server at the time the challenge was claimed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public uint ElapsedTime { get; set; }

	[JsonProperty(PropertyName = "player_level")]
	[Description("Level of the player when challenge claimed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int PlayerLevel { get; set; }

	[JsonProperty(PropertyName = "personal_game_stage")]
	[Description("Personal Game Stage of the player when challenge claimed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public int PersonalGameStage { get; set; }

	[JsonProperty(PropertyName = "challenge_name")]
	[Description("Name of the challenge claimed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChallengeName { get; set; }

	[JsonProperty(PropertyName = "challenge_group")]
	[Description("Group of the challenge claimed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChallengeGroup { get; set; }

	[JsonProperty(PropertyName = "is_challenge_group_complete")]
	[Description("Group of the challenge claimed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool IsChallengeGroupComplete { get; set; }

	[JsonProperty(PropertyName = "challenge_category")]
	[Description("Category of the challenge claimed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ChallengeCategory { get; set; }

	[JsonProperty(PropertyName = "reward_event")]
	[Description("Reward Event of the challenge claimed")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string RewardEvent { get; set; }

	[JsonProperty(PropertyName = "player_location")]
	[Description("Location of the player at the time of completion")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string PlayerLocation { get; set; }
}
