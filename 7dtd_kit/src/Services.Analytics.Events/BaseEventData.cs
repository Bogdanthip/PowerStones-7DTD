using System.ComponentModel;
using BhvrAnalyticsServices.Attributes;
using BhvrAnalyticsServices.Interfaces;
using Newtonsoft.Json;
using Platform;
using UnityEngine;

namespace Services.Analytics.Events;

[JsonObject(MemberSerialization.OptIn, ItemNullValueHandling = NullValueHandling.Ignore)]
public abstract class BaseEventData : IAnalyticsEventData
{
	public abstract string EventType { get; }

	[JsonProperty(PropertyName = "provider_user_id")]
	[Description("The unique player identifier based on the provider_id (anonymized)")]
	[KrakenIdTransform("$.provider_user_id")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string ProviderUserId { get; } = PlatformManager.NativePlatform?.User?.PlatformUserId?.ReadablePlatformUserIdentifier;

	[JsonProperty(PropertyName = "session_build")]
	[Description("The name of the build used for the game session initiated (patch/CL number)")]
	public string SessionBuild
	{
		get
		{
			int build = Constants.cVersionInformation.Build;
			return build.ToString();
		}
	}

	[JsonProperty(PropertyName = "game_version")]
	[Description("The name of the game version (Major.Minor.Hotfix)")]
	public string GameVersion => Constants.cVersionInformation.ShortString;

	[JsonProperty(PropertyName = "easy_anti_cheat_enabled")]
	[Description("TRUE if the player launched with EAC activated")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool EasyAntiCheatEnabled { get; } = PlatformManager.MultiPlatform?.AntiCheatClient?.ClientAntiCheatEnabled() == true;

	[JsonProperty(PropertyName = "steam_branch_name")]
	[Description("The name of the steam branch")]
	public string SteamBranchName => PlatformManager.NativePlatform?.Utils?.GetStoreBranchName() ?? "none";

	[JsonProperty(PropertyName = "platform")]
	[Description("The platform that the game session was initiated on.")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string Platform { get; } = Application.platform.ToString();

	[JsonProperty(PropertyName = "provider")]
	[Description("Provider Used to launch the game (Steam, XBL, PSN)")]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public string Provider { get; } = PlatformManager.NativePlatform?.PlatformIdentifier.ToString() ?? "Unknown";

	[PublicizedFrom(EAccessModifier.Protected)]
	public BaseEventData()
	{
	}
}
