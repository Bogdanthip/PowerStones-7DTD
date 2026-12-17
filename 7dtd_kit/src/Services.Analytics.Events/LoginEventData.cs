using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;

namespace Services.Analytics.Events;

[EventTitle("Login")]
public class LoginEventData : BaseEventData
{
	public override string EventType => "login";

	[JsonProperty(PropertyName = "session_start_ts")]
	[DateTimeFormat]
	[Description("the timestamp in UTC when the session was launched")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string SessionStartTimeStamp { get; set; }

	[JsonProperty(PropertyName = "country_code", NullValueHandling = NullValueHandling.Include)]
	[Description("The country that the game session was initiated from. Converted From IP Address")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string CountryCode { get; }

	[JsonProperty(PropertyName = "ip")]
	[IpToCountryTransform("$.ip")]
	[DropTransform("$.ip")]
	[EventAdditionalProperty]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string IP { get; set; }

	[JsonProperty(PropertyName = "crossplay_enabled")]
	[Description("Was crossplay enabled when the player launched the game")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool CrossplayEnabled { get; set; }

	[JsonProperty(PropertyName = "is_first_launch_eos")]
	[Description("A flag to identify first session based on EOS")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool? IsFirstLaunchEos { get; set; }

	[JsonProperty(PropertyName = "is_new_login")]
	[Description("Is false if the session became stale")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool IsNewLogin { get; set; }
}
