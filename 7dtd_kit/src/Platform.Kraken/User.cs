using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using BhvrAnalyticsServices.Interfaces;
using BhvrKraken.Services;
using Platform.Kraken.LoginTicketProviders;
using Services;
using Services.Analytics.GameLog;
using UnityEngine;

namespace Platform.Kraken;

public class User : IUserClient
{
	[PublicizedFrom(EAccessModifier.Private)]
	public IPlatform _owner;

	[PublicizedFrom(EAccessModifier.Private)]
	public UserIdentifierKraken _platformIdentifier;

	[PublicizedFrom(EAccessModifier.Private)]
	public const float PlatformLoginTimeoutSeconds = 30f;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<EPlatformIdentifier, IKrakenLoginTicketProvider> LoginTicketProvidersByPlatform = new Dictionary<EPlatformIdentifier, IKrakenLoginTicketProvider>
	{
		{
			EPlatformIdentifier.Steam,
			new SteamLoginTicketProvider()
		},
		{
			EPlatformIdentifier.PSN,
			new PsnLoginTicketProvider()
		},
		{
			EPlatformIdentifier.XBL,
			new XblLoginTicketProvider()
		}
	};

	[field: PublicizedFrom(EAccessModifier.Private)]
	public EUserStatus UserStatus
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = EUserStatus.NotAttempted;

	public PlatformUserIdentifierAbs PlatformUserId => _platformIdentifier;

	public KrakenAuthService AuthService
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ((Api)_owner.Api).AuthService;
		}
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public EUserPerms Permissions { get; }

	public event Action<IPlatform> UserLoggedIn;

	public event UserBlocksChangedCallback UserBlocksChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	public void Init(IPlatform owner)
	{
		_owner = owner;
		PlatformManager.NativePlatform.User.UserLoggedIn -= OnNativePlatformUserLoggedIn;
		PlatformManager.NativePlatform.User.UserLoggedIn += OnNativePlatformUserLoggedIn;
	}

	public void Login(LoginUserCallback callback)
	{
		IKrakenLoginTicketProvider value;
		if (PlatformManager.NativePlatform.User.UserStatus != EUserStatus.LoggedIn)
		{
			SendKrakenAuthGameLog("User not logged in on native platform", SdtdErrorCodes.PlatformError);
		}
		else if (LoginTicketProvidersByPlatform.TryGetValue(PlatformManager.NativePlatform.PlatformIdentifier, out value))
		{
			value.RetrieveAuthTicket([PublicizedFrom(EAccessModifier.Private)] (bool bSuccess, KrakenAuthService.LoginData loginData, KrakenAuthService.AuthCredentialType credentialType) =>
			{
				if (!bSuccess)
				{
					SendKrakenAuthGameLog("Failed to get login ticket", SdtdErrorCodes.LoginTicketRetrievalError);
				}
				else
				{
					AuthService.AuthComplete -= OnKrakenLoginComplete;
					AuthService.AuthComplete += OnKrakenLoginComplete;
					AuthService.Login(loginData, credentialType);
				}
			});
		}
		else
		{
			SendKrakenAuthGameLog($"Unsupported login ticket platform {PlatformManager.NativePlatform.PlatformIdentifier}", SdtdErrorCodes.KrakenUnsupportedPlatformError);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnKrakenLoginComplete(bool success, Exception? exception)
	{
		AuthService.AuthComplete -= OnKrakenLoginComplete;
		UserStatus = ((!success) ? EUserStatus.OfflineMode : EUserStatus.LoggedIn);
		IAnalyticsService analyticsService = ServiceProvider.Instance.Get<IAnalyticsService>();
		PlatformLoginsEventData data = new PlatformLoginsEventData(PlatformManager.NativePlatform, PlatformManager.MultiPlatform, PlatformManager.CrossplatformPlatform, PlatformManager.BackendPlatform);
		analyticsService.LogGameLogEvent(data);
		if (UserStatus != EUserStatus.LoggedIn)
		{
			SendKrakenAuthGameLog("Kraken Auth Failed " + exception?.Message, SdtdErrorCodes.KrakenAuthServiceError);
			return;
		}
		_platformIdentifier = new UserIdentifierKraken(AuthService.Id);
		ServiceProvider.Instance.Get<IAnalyticsService>().UserId = AuthService.Id;
		UserLoggedIn?.Invoke(_owner);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool CanAttemptLogin()
	{
		switch (UserStatus)
		{
		case EUserStatus.LoggedIn:
		case EUserStatus.PermanentError:
			return false;
		case EUserStatus.OfflineMode:
			return true;
		default:
			return true;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void SendKrakenAuthGameLog(string message, SdtdErrorCodes? errorCode = null)
	{
		ServiceProvider.Instance.Get<IAnalyticsService>().LogGameLogEvent(new KrakenAuthEventData
		{
			BasePath = AuthService?.BasePath,
			Message = message,
			ErrorCode = errorCode
		});
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnNativePlatformUserLoggedIn(IPlatform platform)
	{
		PlatformManager.NativePlatform.User.UserLoggedIn -= OnNativePlatformUserLoggedIn;
		try
		{
			WaitForPlatformLoginAsync();
		}
		catch (Exception e)
		{
			Log.Exception(e, "Failed to start fetching platform overrides:", "Kraken", SdtdErrorCodes.KrakenError);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public async Task WaitForPlatformLoginAsync()
	{
		IUserClient platformUser = PlatformManager.MultiPlatform.User;
		float startTime = Time.realtimeSinceStartup;
		while (platformUser.UserStatus == EUserStatus.NotAttempted)
		{
			if (Time.realtimeSinceStartup - startTime > 30f)
			{
				ThreadManager.AddSingleTaskMainThread("Kraken OnPlatformOverridesLoaded", [PublicizedFrom(EAccessModifier.Private)] () =>
				{
					Log.Out("[KrakenAuth] Took too long, forcing now");
					Log.Warning($"[Kraken] Platform login did not finish within {30f}s, using default platform overrides");
					OnPlatformOverridesLoaded(TitleStorageOverridesManager.TSOverrides.DefaultInstance);
				});
				return;
			}
			await Task.Delay(TimeSpan.FromSeconds(1.0));
		}
		ThreadManager.AddSingleTaskMainThread("Kraken TitleStorageOverridesManager", [PublicizedFrom(EAccessModifier.Private)] () =>
		{
			try
			{
				TitleStorageOverridesManager.Instance.FetchFromSource(OnPlatformOverridesLoaded);
			}
			catch (Exception e)
			{
				Log.Exception(e, "Failed to fetch platform overrides:", "Kraken", SdtdErrorCodes.KrakenError);
			}
		});
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnPlatformOverridesLoaded(TitleStorageOverridesManager.TSOverrides overrides)
	{
		try
		{
			if (CanAttemptLogin())
			{
				bool flag = overrides.KrakenEnabled;
				if (HasKrakenEnablementOverride(out var bKrakenEnabled))
				{
					flag = bKrakenEnabled;
				}
				if (flag)
				{
					Log.Out("Attempting Kraken Login");
					Login(null);
				}
				else
				{
					string message = "Kraken is disabled";
					SendKrakenAuthGameLog(message, SdtdErrorCodes.KrakenDisabled);
				}
			}
		}
		catch (Exception e)
		{
			Log.Exception(e, "Failed to handle platform overrides:", "Kraken", SdtdErrorCodes.KrakenError);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool HasKrakenEnablementOverride(out bool bKrakenEnabled)
	{
		string launchArgument = GameUtils.GetLaunchArgument("TSKrakenEnabledOverride");
		if (launchArgument != null && StringParsers.TryParseBool(launchArgument, out var _result))
		{
			bKrakenEnabled = _result;
			return true;
		}
		bKrakenEnabled = false;
		return false;
	}

	public void PlayOffline(LoginUserCallback callback)
	{
		throw new NotImplementedException();
	}

	public void StartAdvertisePlaying(GameServerInfo serverInfo)
	{
		throw new NotImplementedException();
	}

	public void StopAdvertisePlaying()
	{
		throw new NotImplementedException();
	}

	public void GetLoginTicket(Action<bool, byte[], string> callback)
	{
		throw new NotImplementedException();
	}

	public void GetLoginTicketForWebApi(string identity, Action<bool, byte[], string> _callback)
	{
		throw new NotImplementedException();
	}

	public string GetFriendName(PlatformUserIdentifierAbs playerId)
	{
		throw new NotImplementedException();
	}

	public bool IsFriend(PlatformUserIdentifierAbs playerId)
	{
		throw new NotImplementedException();
	}

	public string GetPermissionDenyReason(EUserPerms perms)
	{
		throw new NotImplementedException();
	}

	public IEnumerator ResolvePermissions(EUserPerms perms, bool canPrompt, CoroutineCancellationToken cancellationToken = null)
	{
		throw new NotImplementedException();
	}

	public IEnumerator ResolveUserBlocks(IReadOnlyList<IPlatformUserBlockedResults> results)
	{
		throw new NotImplementedException();
	}

	public void Destroy()
	{
		UserLoggedIn = null;
		UserStatus = EUserStatus.NotAttempted;
		_platformIdentifier = null;
		_owner = null;
	}
}
