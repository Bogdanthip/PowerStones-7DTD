using System.Collections.Generic;
using Platform.Shared;
using UnityEngine.Scripting;

namespace Platform.EOS;

[Preserve]
[PlatformFactory(EPlatformIdentifier.EOS)]
public class Factory : AbsPlatform
{
	public override string NetworkProtocolName
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return "EosNetworking";
		}
	}

	public override void CreateInstances()
	{
		EosBindingsUnityEditor.Init();
		Api = new Api();
		AuthenticationServer = new AuthServer();
		ServerListAnnouncer = new SessionsHost();
		IAntiCheatServer antiCheatServer2;
		if (!GameManager.IsDedicatedServer)
		{
			IAntiCheatServer antiCheatServer = new AntiCheatServerP2P();
			antiCheatServer2 = antiCheatServer;
		}
		else
		{
			IAntiCheatServer antiCheatServer = new AntiCheatServer();
			antiCheatServer2 = antiCheatServer;
		}
		AntiCheatServer = antiCheatServer2;
		if (!AsServerOnly && !GameManager.IsDedicatedServer)
		{
			User = new User();
			AuthenticationClient = new AuthClient();
			AntiCheatClient = new AntiCheatClientManager();
			PlayerReporting = new PlayerReporting();
			SessionsClient sessionsClient = new SessionsClient();
			ServerListInterfaces = new List<IServerListInterface>
			{
				sessionsClient,
				new FavoriteServers()
			};
			ServerLookupInterface = sessionsClient;
			PartyVoice = new Voice();
			RemotePlayerFileStorage = new RemotePlayerFileStorage();
			IdMappingService = new EosUserIdMapper((Api)Api, (User)User);
			UserDetailsService = new UserDetailsServiceEos();
		}
		else
		{
			UserServer = new UserServer();
		}
		if (!AsServerOnly)
		{
			RemoteFileStorage = new RemoteFileStorage();
		}
		AntiCheatCommon.Init();
	}

	public override bool HasNetworkingEnabled(IList<string> _disabledProtocolNames)
	{
		if (!GameManager.IsDedicatedServer && base.HasNetworkingEnabled(_disabledProtocolNames) && PlatformManager.NativePlatform.User.UserStatus == EUserStatus.LoggedIn && PlatformManager.NativePlatform.User.Permissions.HasMultiplayer())
		{
			return ((User)User)?.Permissions.HasMultiplayer() ?? false;
		}
		return false;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override IPlatformNetworkServer instantiateNetworkServer(ProtocolManager _protocolManager)
	{
		return new NetworkServerEos(this, _protocolManager);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override IPlatformNetworkClient instantiateNetworkClient(ProtocolManager _protocolManager)
	{
		return new NetworkClientEos(this, _protocolManager);
	}

	public override void Destroy()
	{
		base.Destroy();
		EosBindingsUnityEditor.Shutdown();
	}
}
