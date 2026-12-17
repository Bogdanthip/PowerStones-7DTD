using System.Collections.Generic;
using Platform.LAN;
using Platform.Shared;
using UnityEngine.Scripting;

namespace Platform.Local;

[Preserve]
[PlatformFactory(EPlatformIdentifier.Local)]
public class Factory : AbsPlatform
{
	public override void CreateInstances()
	{
		Api = new Api();
		if (!AsServerOnly)
		{
			User = new User();
			LocalServerDetect localServerDetect = new LocalServerDetect();
			ServerListInterfaces = new List<IServerListInterface>
			{
				localServerDetect,
				new FavoriteServers(),
				new LANServerList()
			};
			ServerLookupInterface = localServerDetect;
			Utils = new Platform.Shared.Utils();
			Input = new PlayerInputManager();
			RemoteFileStorage = new RemoteFileStorage();
			EntitlementValidators = new List<IEntitlementValidator>
			{
				new DownloadableContentValidator()
			};
		}
	}
}
