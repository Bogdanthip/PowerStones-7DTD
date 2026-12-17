using System;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using BhvrAnalyticsServices;
using BhvrAnalyticsServices.Interfaces;
using BhvrAnalyticsServices.Services;
using BhvrKraken.Services;
using BhvrKraken.Services.Config;
using BhvrKraken.Services.Util;
using Platform;
using SandboxOptions;
using Services;
using Services.Analytics;
using Services.Analytics.GameLog;
using UnityEngine;

public class GameEntrypoint : MonoBehaviour
{
	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool s_entrypointEntered;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool s_entrypointFinished;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public static MicroStopwatch s_profileTotal;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public static MicroStopwatch s_profileSection;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public static string s_profileIdentifier;

	[field: NonSerialized]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public static bool EntrypointSuccess
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		if (!s_entrypointEntered)
		{
			Log.Error("[GameEntrypoint] Blocking initialization in Awake!");
		}
		ThreadManager.RunCoroutineSync(EntrypointCoroutine());
	}

	public static bool FirstFrameInit()
	{
		BacktraceUtils.InitializeBacktrace();
		Cursor.visible = false;
		ThreadManager.SetMainThreadRef(Thread.CurrentThread);
		PlatformOptimizations.Init();
		if (HasPrefCollisions())
		{
			return false;
		}
		GamePrefs.InitPropertyDeclarations();
		if (!GameStartupHelper.Instance.InitCommandLine())
		{
			return false;
		}
		if (!string.IsNullOrEmpty(LaunchPrefs.RunAutomation.Value))
		{
			AutomationRunner.InitialiseLogging();
		}
		GameIO.InitializeUserDataPaths(LaunchPrefs.UserDataFolder.Value);
		if (!PlatformApplicationManager.Init())
		{
			return false;
		}
		if (!PlatformManager.Init())
		{
			return false;
		}
		ServiceProvider.Init();
		BhvrAnalyticsServices.LogLevel _result = BhvrAnalyticsServices.LogLevel.None;
		string launchArgument = GameUtils.GetLaunchArgument("analyticsLogLevel");
		if (launchArgument != null)
		{
			EnumUtils.TryParse<BhvrAnalyticsServices.LogLevel>(launchArgument, out _result, _ignoreCase: true);
		}
		ServiceProvider.Instance.Register(typeof(IAnalyticsService), AnalyticsServiceFactory.CreateAnalyticsService(AnalyticsServiceFactory.LoadServiceConfiguration(Helper.IsDevConfig()), EventTypes.VersionDictionary, _result, Constants.cVersionInformation.LongString));
		ServiceProvider.Instance.Get<IAnalyticsService>().StartService();
		Services.Analytics.GameLog.Utils.EnableGameLogs();
		ServiceProvider.Instance.Register(typeof(KrakenHealthService), KrakenServicesFactory.CreateKrakenService<KrakenHealthService>(Helper.IsDevConfig() ? KrakenServicesEnvSettings.Load().DevelopmentConfiguration : KrakenServicesEnvSettings.Load().ReleaseConfiguration));
		Application.targetFrameRate = (int)PlatformApplicationManager.Application.GetCurrentRefreshRate().value;
		return true;
	}

	public static IEnumerator EntrypointCoroutine()
	{
		if (s_entrypointEntered)
		{
			while (!s_entrypointFinished)
			{
				yield return null;
			}
			yield break;
		}
		s_entrypointEntered = true;
		try
		{
			if (FirstFrameInit())
			{
				yield return EntrypointCoroutineInternal();
			}
		}
		finally
		{
			s_entrypointFinished = true;
			if (!EntrypointSuccess)
			{
				Log.Error("[GameEntrypoint] Failed initializing core systems, shutting down");
				Application.Quit();
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static IEnumerator EntrypointCoroutineInternal()
	{
		yield return SaveDataUtils.InitStaticCoroutine();
		yield return null;
		GameOptionsReset.Init();
		RoamingPrefs.Init();
		RoamingPrefs.Store?.Apply();
		GamePrefs.InitPrefs();
		SandboxOptionManager.Current.Init();
		GamePrefs.SetupSandboxReferences();
		GameStats.SetupSandboxReferences();
		if (GameStartupHelper.Instance.InitGamePrefs())
		{
			PlatformManager.MultiPlatform.UserDataRoaming.ValidateRoamingMode();
			yield return null;
			try
			{
				Localization.Init();
			}
			catch (Exception ex)
			{
				Log.Exception(ex, $"[GameEntrypoint] Failed initializing localization: {ex.GetType()}", "Game", SdtdErrorCodes.LocalizationInitError);
				yield break;
			}
			PerformKrakenHealthCheck();
			ProfileSDF.InitializeStatics();
			Archetype.InitializeStatics();
			EntrypointSuccess = true;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void PerformKrakenHealthCheck()
	{
		KrakenHealthService healthService = ServiceProvider.Instance.Get<KrakenHealthService>();
		KrakenHealthService krakenHealthService = healthService;
		if (krakenHealthService == null || krakenHealthService.ServiceConfiguration?.IsKrakenHealthcheckEnabled != true)
		{
			string text = "[GameEntrypoint] Skipping Healthcheck, Local HealthCheck Service is not available";
			Log.Warning(text);
			LogHealthCheck(success: false, text);
			return;
		}
		ServiceProvider.Instance.Get<KrakenHealthService>().IsHealthy().ContinueWith([PublicizedFrom(EAccessModifier.Internal)] (Task<bool?> healthcheckTask) =>
		{
			ThreadManager.AddSingleTaskMainThread("KrakenHealthCheck", [PublicizedFrom(EAccessModifier.Internal)] () =>
			{
				OnKrakenHealthCheckCompleted(healthcheckTask, healthService);
			});
		});
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void OnKrakenHealthCheckCompleted(Task<bool?> healthcheckTask, KrakenHealthService healthService)
	{
		bool success = false;
		BhvrKraken.Services.Util.LogLevel severity = BhvrKraken.Services.Util.LogLevel.None;
		string text;
		try
		{
			if (healthcheckTask.IsCanceled || healthcheckTask.IsFaulted)
			{
				text = $"[GameEntrypoint][{SdtdErrorCodes.KrakenHealthServiceError}] Kraken Health check failed with exception: {healthcheckTask.Exception?.Message}";
				severity = BhvrKraken.Services.Util.LogLevel.Error;
			}
			else if (healthcheckTask.Result ?? false)
			{
				success = true;
				text = "[GameEntrypoint] Kraken Health check complete, service is up and running";
				severity = BhvrKraken.Services.Util.LogLevel.Info;
			}
			else
			{
				text = "[GameEntrypoint] Kraken Health check failed, service is unavailable or not healthy";
				severity = BhvrKraken.Services.Util.LogLevel.Warning;
			}
		}
		catch (Exception ex)
		{
			text = $"[GameEntrypoint] Perform Health Check threw an exception when checking the result \n {ex}:{ex.Message}\nStackTrace:{ex.StackTrace}";
			Log.Warning(text);
		}
		healthService.LogInternalMessage(text, severity);
		LogHealthCheck(success, text);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void LogHealthCheck(bool success, string message)
	{
		LoggerData data = new LoggerData("[KrakenHealthService]", success ? ((SdtdErrorCodes?)null) : new SdtdErrorCodes?(SdtdErrorCodes.KrakenHealthServiceError));
		Services.Analytics.GameLog.LoggerEventData data2 = new Services.Analytics.GameLog.LoggerEventData(message, null, (success ? BhvrKraken.Services.Util.LogLevel.Info : BhvrKraken.Services.Util.LogLevel.Warning).ToString(), in data);
		ServiceProvider.Instance.Get<IAnalyticsService>().LogGameLogEvent(data2);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool HasPrefCollisions()
	{
		foreach (string item in EnumUtils.Names<EnumGamePrefs>())
		{
			if (LaunchPrefs.All.TryGetValue(item, out var value))
			{
				Log.Error("Name collision between LaunchPref '" + value.Name + "' and GamePref '" + item + "'.");
				return true;
			}
		}
		return false;
	}

	[Conditional("NEVER_DEFINED")]
	public static void ProfileSection(string identifier)
	{
		if (s_profileTotal == null)
		{
			s_profileTotal = new MicroStopwatch(_bStart: true);
		}
		if (s_profileSection == null)
		{
			s_profileSection = new MicroStopwatch(_bStart: true);
		}
		s_profileIdentifier = identifier;
	}

	[Conditional("PROFILE_GAME_ENTRYPOINT")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ProfileSectionEnd()
	{
		if (s_profileIdentifier != null)
		{
			Log.Out($"[GameEntrypoint: Profile] Section {s_profileIdentifier} {s_profileSection.Elapsed.TotalMilliseconds:F3} ms");
			s_profileSection.Restart();
			s_profileIdentifier = null;
		}
	}

	[Conditional("PROFILE_GAME_ENTRYPOINT")]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ProfileEnd()
	{
		if (s_profileTotal != null)
		{
			Log.Out($"[GameEntrypoint: Profile] TOTAL {s_profileTotal.Elapsed.TotalMilliseconds:F3} ms");
			s_profileTotal = null;
		}
	}
}
