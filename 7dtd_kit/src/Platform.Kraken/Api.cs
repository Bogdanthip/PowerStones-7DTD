using System;
using BhvrKraken.Services;
using BhvrKraken.Services.Config;
using Services.Analytics;

namespace Platform.Kraken;

public class Api : IPlatformApi
{
	[PublicizedFrom(EAccessModifier.Private)]
	public IPlatform _owner;

	public KrakenAuthService AuthService;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public EApiStatus ClientApiStatus
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = EApiStatus.Uninitialized;

	public event Action ClientApiInitialized;

	public void Init(IPlatform owner)
	{
		_owner = owner;
	}

	public bool InitClientApis()
	{
		if (ClientApiStatus == EApiStatus.Ok)
		{
			return true;
		}
		AuthService = KrakenServicesFactory.CreateKrakenService<KrakenAuthService>(Helper.IsDevConfig() ? KrakenServicesEnvSettings.Load().DevelopmentConfiguration : KrakenServicesEnvSettings.Load().ReleaseConfiguration);
		if (AuthService.ServiceStatus != KrakenServiceStatus.Ok)
		{
			ClientApiStatus = EApiStatus.PermanentError;
			return false;
		}
		ClientApiStatus = EApiStatus.Ok;
		ClientApiInitialized?.Invoke();
		return true;
	}

	public bool InitServerApis()
	{
		throw new NotImplementedException();
	}

	public void ServerApiLoaded()
	{
		throw new NotImplementedException();
	}

	public void Update()
	{
		throw new NotImplementedException();
	}

	public void Destroy()
	{
		AuthService?.Shutdown();
		AuthService = null;
	}

	public float GetScreenBoundsValueFromSystem()
	{
		throw new NotImplementedException();
	}
}
