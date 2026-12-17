using System.Collections.Generic;
using Platform.LAN;
using Twitch;
using UnityEngine.Scripting;

namespace Platform.Steam;

[Preserve]
[PlatformFactory(EPlatformIdentifier.Steam)]
public class Factory : AbsPlatform
{
	public override string NetworkProtocolName
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return "SteamNetworking";
		}
	}

	public override void CreateInstances()
	{
		Api = new Api();
		User = new User();
		AuthenticationServer = new AuthenticationServer();
		ServerListAnnouncer = new MasterServerAnnouncer();
		LobbyHost = new LobbyHost();
		MultiplayerInvitationDialog = new MultiplayerInvitationDialogSteam();
		Utils = new Utils();
		if (!AsServerOnly && !GameManager.IsDedicatedServer)
		{
			AchievementManager = new AchievementManager();
			RichPresence = new RichPresence();
			InviteListeners = new List<IJoinSessionGameInviteListener>
			{
				new JoinSessionGameInviteListener(),
				DiscordInviteListener.ListenerInstance
			};
			EntitlementValidators = new List<IEntitlementValidator>
			{
				new DownloadableContentValidator(),
				new TwitchEntitlementManager()
			};
			AuthenticationClient = new AuthenticationClient();
			ServerListInterfaces = new List<IServerListInterface>
			{
				new LobbyListInternet(),
				new LobbyListFriends(),
				new LANServerList()
			};
			if (PlatformManager.CrossplatformPlatform == null)
			{
				ServerListInterfaces.Add(new MasterServerList(EServerRelationType.Internet));
				ServerListInterfaces.Add(new MasterServerList(EServerRelationType.LAN));
				ServerListInterfaces.Add(new MasterServerList(EServerRelationType.Friends));
				ServerListInterfaces.Add(new MasterServerList(EServerRelationType.Favorites));
				ServerListInterfaces.Add(new MasterServerList(EServerRelationType.History));
			}
			VirtualKeyboard = new VirtualKeyboard();
		}
		if (!AsServerOnly)
		{
			Input = new PlayerInputManager();
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override IPlatformNetworkServer instantiateNetworkServer(ProtocolManager _protocolManager)
	{
		return new NetworkServerSteam(this, _protocolManager);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override IPlatformNetworkClient instantiateNetworkClient(ProtocolManager _protocolManager)
	{
		return new NetworkClientSteam(this, _protocolManager);
	}
}
