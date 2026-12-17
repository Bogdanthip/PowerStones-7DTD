using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BhvrAnalyticsServices.Interfaces;
using Platform;
using Platform.EOS;
using SandboxOptions;
using Services.Analytics.Events;
using Steamworks;
using UnityEngine;

namespace Services.Analytics;

public static class Helper
{
	public enum GenderType
	{
		Male,
		Female
	}

	public const int ModCountLimit = 100;

	[PublicizedFrom(EAccessModifier.Private)]
	public const string TestingPrefix = "testing_";

	public const int MinIntervalStatusUpdate = 60;

	[PublicizedFrom(EAccessModifier.Private)]
	public const float BackendLoginTimeoutSeconds = 60f;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly WaitForSecondsRealtime WaitForOneSecondRealtime = new WaitForSecondsRealtime(1f);

	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<BuffValue, DateTime> DictionaryStatusTime = new Dictionary<BuffValue, DateTime>();

	public static bool IsBuffEventValidOrNew(BuffValue buffV)
	{
		if (!DictionaryStatusTime.TryGetValue(buffV, out var value))
		{
			return true;
		}
		return (DateTime.UtcNow - value).TotalSeconds >= 60.0;
	}

	public static void SetUseDateTimeForBuff(BuffValue buffV, DateTime time)
	{
		DictionaryStatusTime[buffV] = time;
	}

	public static string GetServerId()
	{
		string text = SingletonMonoBehaviour<ConnectionManager>.Instance.CurrentGameServerInfoServerOrClient?.GetValue(GameInfoString.UniqueId);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	public static string GetSaveId()
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
		{
			if (!(GameManager.Instance != null))
			{
				return null;
			}
			return GameManager.Instance.World?.Guid;
		}
		return GamePrefs.GetString(EnumGamePrefs.GameGuidClient);
	}

	public static int? GetServerPlayerCount()
	{
		World world = GameManager.Instance.World;
		if (world == null)
		{
			return null;
		}
		if (GameManager.IsDedicatedServer)
		{
			return world.Players.dict.Values.Count;
		}
		if (world.Players.dict.Values.Count <= 0)
		{
			return null;
		}
		return world.Players.dict.Values.Count;
	}

	public static bool IsDevConfig()
	{
		if (!GameManager.IsDedicatedServer && PlatformManager.NativePlatform.PlatformIdentifier == EPlatformIdentifier.Steam)
		{
			try
			{
				if (SteamApps.GetCurrentBetaName(out var pchName, 128) && pchName.StartsWith("testing_", StringComparison.Ordinal))
				{
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				Log.Out($"[Analytics] Failed to find current Steam Branch\n{ex}\n{ex.Message}");
			}
		}
		return false;
	}

	public static string GetSaveID()
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
		{
			return GameManager.Instance.World?.Guid;
		}
		return GamePrefs.GetString(EnumGamePrefs.GameGuidClient);
	}

	public static IList<Mod> GetTruncatedLoadedMods(int modCountLimit)
	{
		return ModManager.GetLoadedMods().GetRange(0, Math.Min(ModManager.GetLoadedMods().Count, modCountLimit));
	}

	public static Dictionary<string, string> GetSandboxSettingsDelta(SandboxOptionPreset preset)
	{
		return preset.PresetValues.ToDictionary([PublicizedFrom(EAccessModifier.Internal)] (KeyValuePair<global::SandboxOptions.SandboxOptions, int> kvp) => SandboxOptionManager.Current.SandboxOptionsDict[kvp.Key].OptionName, [PublicizedFrom(EAccessModifier.Internal)] (KeyValuePair<global::SandboxOptions.SandboxOptions, int> kvp) => SandboxOptionManager.Current.SandboxOptionsDict[kvp.Key].GetValueTextFromIndex(kvp.Value, "english"));
	}

	public static bool IsEditingOrPlaytesting()
	{
		if (!GameManager.Instance.IsEditMode())
		{
			return GameUtils.IsPlaytesting();
		}
		return true;
	}

	public static IEnumerator LoginEventAnalyticCoroutine(bool isNewLogin)
	{
		float startTime = Time.realtimeSinceStartup;
		while (true)
		{
			IPlatform backendPlatform = PlatformManager.BackendPlatform;
			if (backendPlatform == null || backendPlatform.Api?.ClientApiStatus != EApiStatus.Ok || PlatformManager.BackendPlatform.User.UserStatus != EUserStatus.NotAttempted || Time.realtimeSinceStartup - startTime > 60f)
			{
				break;
			}
			yield return WaitForOneSecondRealtime;
		}
		LoginEventData loginEventData = new LoginEventData();
		loginEventData.SessionStartTimeStamp = DateTime.UtcNow.ToString("O");
		loginEventData.CrossplayEnabled = GamePrefs.GetBool(EnumGamePrefs.OptionsCrossplay);
		LoginEventData loginEventData2 = loginEventData;
		loginEventData2.IsFirstLaunchEos = EosHelpers.UserAccountState switch
		{
			EUserAccountState.Unknown => (bool?)null, 
			EUserAccountState.NewUser => true, 
			_ => false, 
		};
		loginEventData.IsNewLogin = isNewLogin;
		LoginEventData analyticsEventData = loginEventData;
		IAnalyticsService analyticsService = ServiceProvider.Instance.Get<IAnalyticsService>();
		analyticsService.LogEvent(analyticsEventData);
		SingletonMonoBehaviour<ConnectionManager>.Instance.BeginHeartbeat(analyticsService.Configuration.HeartbeatInSeconds);
		if (isNewLogin)
		{
			analyticsService.LogEvent(new HardwareInfoEventData());
			if (PlatformManager.NativePlatform.Api.ClientApiStatus != EApiStatus.Ok)
			{
				PlatformManager.NativePlatform.Api.ClientApiInitialized += OnClientApiInitialized;
			}
			else
			{
				GameManager.Instance.StartCoroutine(LogDlcEntitlementsAnalytic());
			}
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		static void OnClientApiInitialized()
		{
			PlatformManager.NativePlatform.Api.ClientApiInitialized -= OnClientApiInitialized;
			GameManager.Instance.StartCoroutine(LogDlcEntitlementsAnalytic());
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static IEnumerator LogDlcEntitlementsAnalytic()
	{
		while (EntitlementManager.Instance.IsFetchingEntitlements())
		{
			yield return null;
		}
		List<DlcOwnershipEventData.EntitlementData> list = (from entitlement in EnumUtils.Values<EntitlementSetEnum>()
			where entitlement != EntitlementSetEnum.None
			where EntitlementManager.Instance.HasEntitlement(entitlement)
			select new DlcOwnershipEventData.EntitlementData
			{
				Name = entitlement.ToStringCached(),
				ID = EntitlementManager.Instance.GetEntitlementSetId(entitlement),
				AcquiredDate = EntitlementManager.Instance.GetAcquiredDate(entitlement)?.ToUniversalTime().ToString("o")
			}).ToList();
		ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(new DlcOwnershipEventData
		{
			DlcOwned = ((list.Count > 0) ? list : null),
			IsFamilyShare = PlatformManager.NativePlatform?.Utils?.IsFamilyShare()
		});
	}
}
