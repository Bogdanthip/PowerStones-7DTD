using Newtonsoft.Json;
using Platform;

namespace Services.Analytics.GameLog;

public class PlatformLoginsEventData : BaseEventData
{
	public override string EventType => "PlatformLoginsEvent";

	[JsonProperty(PropertyName = "nativePlatformLoginResult")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public PlatformLoginResult NativePlatformLoginResult { get; set; }

	[JsonProperty(PropertyName = "multiPlatformLoginResult")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public PlatformLoginResult MultiPlatformLoginResult { get; set; }

	[JsonProperty(PropertyName = "crossPlatformLoginResult")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public PlatformLoginResult CrossPlatformLoginResult { get; set; }

	[JsonProperty(PropertyName = "backendPlatformLoginResult")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public PlatformLoginResult BackendPlatformLoginResult { get; set; }

	public PlatformLoginsEventData(IPlatform nativePlatform, IPlatform multiPlatform, IPlatform crossPlatform, IPlatform backendPlatform)
	{
		NativePlatformLoginResult = CreatePlatformLoginResult(nativePlatform);
		MultiPlatformLoginResult = CreatePlatformLoginResult(multiPlatform);
		CrossPlatformLoginResult = CreatePlatformLoginResult(crossPlatform);
		BackendPlatformLoginResult = CreatePlatformLoginResult(backendPlatform);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public PlatformLoginResult CreatePlatformLoginResult(IPlatform nativePlatform)
	{
		return new PlatformLoginResult
		{
			PlatformId = (nativePlatform?.PlatformIdentifier ?? EPlatformIdentifier.None),
			LoginStatus = (nativePlatform?.User?.UserStatus ?? EUserStatus.NotAttempted)
		};
	}
}
