using System;
using System.Collections.Generic;
using Platform.LAN;
using Platform.Shared;
using Twitch;
using UnityEngine;
using UnityEngine.Scripting;

namespace Platform.XBL;

[Preserve]
[PlatformFactory(EPlatformIdentifier.XBL)]
public class Factory : AbsPlatform
{
	public override void CreateInstances()
	{
		if (!AsServerOnly)
		{
			IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
			if (crossplatformPlatform == null || crossplatformPlatform.PlatformIdentifier != EPlatformIdentifier.EOS)
			{
				Application.Quit(1);
				throw new Exception("[XBL] This platform requires EOS as cross platform provider");
			}
		}
		Api = new Api();
		Utils = new Utils();
		if (!AsServerOnly)
		{
			XblXuidMapper.Enable();
			User = new User();
			SaveGameProvider = new SaveGameProviderGameCore(4294967296L);
			UserDataRoaming = Platform.Shared.UserDataRoaming.OptionalSaveRoaming;
			ApplicationState = new ApplicationStateController();
			AchievementManager = new AchievementManager();
			Input = new PlayerInputManager();
			TextCensor = new TextCensor();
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
			ServerListInterfaces = new List<IServerListInterface>
			{
				new ServerListFriendsMultiplayerActivity(),
				new LANServerList()
			};
		}
	}
}
